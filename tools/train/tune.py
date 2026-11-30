"""Tune the rule bot's parameters with headless matches, on PC (default) or in the game.

Cross-entropy method over Bot.PARAMS (mods/offline/lua/Offline/Bot.lua):
each generation samples candidates, plays every candidate against a fixed baseline
on the same seeds with sides swapped, keeps the best and refits the distribution.

  python tools/train/tune.py --level 3 --gens 6 --pop 8 --seeds 4
  python tools/train/tune.py --level 3 --opponent native --seeds 6      # vs original AI (candidate is player 0)
  python tools/train/tune.py --eval runs/<run>/best.json --seeds 20      # just evaluate
  python tools/train/tune.py ... --apply                                 # write best into Offline/BotParams.lua

Backends:
  --backend pc      (default) C# battle core + C# rule bot (port/BattleBot), one worker process per core (--jobs)
  --backend device  the game on the emulator: needs a dev build (tools/deploy.sh) sitting on the main screen

Both merge Offline/BotParams.lua the same way, so "shipped" means the same bot on both.
"""
import argparse
import json
import math
import os
import random
import sys
import time

sys.path.insert(0, os.path.dirname(__file__))
from device import Device  # noqa: E402
from pc import PC  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
PARAMS_LUA = os.path.join(ROOT, "mods", "offline", "lua", "Offline", "BotParams.lua")
RUNS = os.path.join(os.path.dirname(__file__), "runs")

# name: (default, low, high, integer)   defaults mirror Bot.PARAMS / Bot.LEVELS[3]
SPACE = {
    "heroMul": (2.2, 1.0, 4.0, False),
    "heroProd": (1000, 400, 2000, True),
    "heroSaveRatio": (1.5, 1.0, 3.0, False),
    "counterGain": (2.0, 0.0, 4.0, False),
    "upgradeMinCount": (4, 2, 8, True),
    "upgradeCrowd": (0.15, 0.0, 0.5, False),
    "lateRound": (12, 6, 20, True),
    "lateMagic": (1.12, 0.9, 1.4, False),
    "lateTank": (1.1, 0.9, 1.4, False),
    "earlyRound": (3, 1, 6, True),
    "earlyCheap": (1.15, 0.9, 1.5, False),
    "tacticCycle": (560, 520, 900, True),
    "holdTime": (60, 20, 150, True),
    "tacticMinCount": (4, 2, 8, True),
    "zhushouAt": (0.6, 0.2, 0.9, False),
    "reserve": (40, 0, 200, True),
}
KEYS = sorted(SPACE)


def shipped_params(level):
    """Params currently in Offline/BotParams.lua for this level ({} if none)."""
    if not os.path.exists(PARAMS_LUA):
        return {}
    text = open(PARAMS_LUA, encoding="utf-8").read()
    cur = json.loads(text.split("--[[json" + chr(10), 1)[1].split(chr(10) + "]]", 1)[0])
    return cur.get(str(level), {})


def defaults():
    return {k: SPACE[k][0] for k in KEYS}


def to_unit(params):
    return [(params.get(k, SPACE[k][0]) - SPACE[k][1]) / (SPACE[k][2] - SPACE[k][1]) for k in KEYS]


def from_unit(u):
    out = {}
    for k, x in zip(KEYS, u):
        d, lo, hi, integer = SPACE[k]
        v = lo + min(1.0, max(0.0, x)) * (hi - lo)
        out[k] = int(round(v)) if integer else round(v, 4)
    return out


def matches_for(cand, args, seeds, tag):
    """Candidate vs baseline on each seed; vs rule baseline both sides are played."""
    ms = []
    # the game merges BotParams overrides first; candidates always send every key
    base = {"level": args.baseline_level, "params": args.baseline_params}
    me = {"level": args.level, "params": cand}
    for s in seeds:
        common = {"cfg": args.cfg, "seed": s, "maxFrames": args.max_frames}
        if args.opponent == "native":
            ms.append(dict(common, bots={"0": me}, controller="native", aiGold=args.ai_gold, tag=[tag, s, 0]))
        else:
            ms.append(dict(common, bots={"0": me, "1": base}, tag=[tag, s, 0]))
            ms.append(dict(common, bots={"0": base, "1": me}, tag=[tag, s, 1]))
    return ms


def score_of(res):
    """1 = candidate won, 0 = lost, 0.5 = no result."""
    side = res["tag"][2]
    lg = res.get("loserGroup")
    if res.get("error") or not lg:
        return 0.5
    loser_pid = int(lg) - 1
    return 1.0 if loser_pid != side else 0.0


def wilson(k, n, z=1.96):
    if n == 0:
        return (0, 1)
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (round(c - h, 3), round(c + h, 3))


def evaluate(dev, cands, args, seeds, log):
    ms = []
    for i, c in enumerate(cands):
        ms += matches_for(c, args, seeds, i)
    t0 = time.time()
    res = dev.run(ms, timeout=args.timeout,
                  progress=lambda st: print(f"  {st['done']}/{st['total']} matches", end="\r", flush=True))
    dt = time.time() - t0
    frames = sum(r.get("frames", 0) for r in res)
    timeouts = sum(1 for r in res if not r.get("error") and not r.get("loserGroup"))
    errors = sum(1 for r in res if r.get("error") or any(b.get("errors") for b in (r.get("bots") or [])))
    print(f"  {len(res)} matches in {dt:.0f}s ({frames / max(1, dt):.0f} steps/s), "
          f"{timeouts} without a winner, {errors} with errors        ")
    scores = [[] for _ in cands]
    for r in res:
        scores[r["tag"][0]].append(score_of(r))
        log.write(json.dumps({"t": "match", **{k: v for k, v in r.items() if k != "sim"}}) + "\n")
    return [sum(s) / max(1, len(s)) for s in scores], scores


def write_params_lua(level, params):
    cur = {}
    if os.path.exists(PARAMS_LUA):
        cur = json.loads(open(PARAMS_LUA, encoding="utf-8").read().split("--[[json\n", 1)[1].split("\n]]", 1)[0])
    cur[str(level)] = params
    body = ",\n".join(
        f"    [{lv}] = {{ " + ", ".join(f"{k} = {json.dumps(v)}" for k, v in sorted(p.items())) + " }"
        for lv, p in sorted(cur.items(), key=lambda kv: int(kv[0])))
    text = ("-- 规则机器人调好的参数（tools/train/tune.py --apply 生成，按难度档覆盖 Bot.PARAMS）\n"
            "--[[json\n" + json.dumps(cur, ensure_ascii=False, sort_keys=True) + "\n]]\n"
            "return {\n" + body + "\n}\n")
    open(PARAMS_LUA, "w", encoding="utf-8", newline="\n").write(text)
    print("wrote", PARAMS_LUA)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--level", type=int, default=3)
    ap.add_argument("--cfg", type=int, default=40007)
    ap.add_argument("--opponent", choices=["rule", "native"], default="rule")
    ap.add_argument("--ai-gold", type=int, default=3)
    ap.add_argument("--gens", type=int, default=6)
    ap.add_argument("--pop", type=int, default=8)
    ap.add_argument("--elite", type=int, default=3)
    ap.add_argument("--seeds", type=int, default=4)
    ap.add_argument("--sigma", type=float, default=0.15)
    ap.add_argument("--max-frames", type=int, default=12000)
    ap.add_argument("--timeout", type=int, default=6 * 3600)
    ap.add_argument("--backend", choices=["pc", "device"], default="pc")
    ap.add_argument("--jobs", type=int, help="pc backend: worker processes (default: CPU count)")
    ap.add_argument("--serial", help="device backend: adb serial")
    ap.add_argument("--eval", help="evaluate a params JSON file instead of tuning "
                    "('shipped' = Offline/BotParams.lua, 'defaults' = Bot.PARAMS defaults)")
    ap.add_argument("--baseline-level", type=int, help="opponent level for rule matches (default: --level)")
    ap.add_argument("--baseline", default="shipped",
                    help="opponent params: 'shipped' (BotParams.lua), 'defaults', or a JSON file")
    ap.add_argument("--apply", action="store_true", help="write the result into Offline/BotParams.lua")
    ap.add_argument("--rng", type=int, default=1)
    args = ap.parse_args()
    args.baseline_level = args.baseline_level or args.level

    def load_params(spec, level):
        if spec == "shipped":
            return {}            # the game applies BotParams.lua itself
        if spec == "defaults":
            return defaults()
        return json.load(open(spec, encoding="utf-8"))

    # baseline: what the game ships now, so re-tuning can't regress the shipped bot
    args.baseline_params = load_params(args.baseline, args.baseline_level)
    rnd = random.Random(args.rng)
    dev = PC(args.jobs) if args.backend == "pc" else Device(args.serial)
    os.makedirs(RUNS, exist_ok=True)
    run_dir = os.path.join(RUNS, time.strftime("%Y%m%d_%H%M%S"))
    os.makedirs(run_dir)
    log = open(os.path.join(run_dir, "log.jsonl"), "a", encoding="utf-8")
    log.write(json.dumps({"t": "args", **{k: v for k, v in vars(args).items()}}) + "\n")

    if args.eval:
        params = load_params(args.eval, args.level)
        seeds = [rnd.randrange(1, 2_000_000_000) for _ in range(args.seeds)]
        means, scores = evaluate(dev, [params], args, seeds, log)
        k, n = sum(scores[0]), len(scores[0])
        print(f"win rate {means[0]:.3f} over {n} games, 95% CI {wilson(k, n)}")
        if args.apply and args.eval not in ("shipped",):
            write_params_lua(args.level, params)
        return

    # start from the shipped params (falls back to defaults for missing keys)
    mean = to_unit(shipped_params(args.level))
    sigma = [args.sigma] * len(KEYS)
    best = (None, -1)
    for g in range(args.gens):
        seeds = [rnd.randrange(1, 2_000_000_000) for _ in range(args.seeds)]
        units = [mean[:]] + [[m + rnd.gauss(0, s) for m, s in zip(mean, sigma)] for _ in range(args.pop - 1)]
        cands = [from_unit(u) for u in units]
        print(f"gen {g + 1}/{args.gens}: {len(cands)} candidates x {len(seeds)} seeds")
        means, _ = evaluate(dev, cands, args, seeds, log)
        order = sorted(range(len(cands)), key=lambda i: -means[i])
        for i in order:
            log.write(json.dumps({"t": "cand", "gen": g, "score": means[i], "params": cands[i]}) + "\n")
        print("  scores:", " ".join(f"{means[i]:.2f}" for i in order))
        elite = [to_unit(cands[i]) for i in order[:args.elite]]
        mean = [sum(e[j] for e in elite) / len(elite) for j in range(len(KEYS))]
        sigma = [max(0.03, math.sqrt(sum((e[j] - mean[j]) ** 2 for e in elite) / len(elite)) + 0.02)
                 for j in range(len(KEYS))]
        if means[order[0]] > best[1]:
            best = (cands[order[0]], means[order[0]])
        json.dump({"params": from_unit(mean), "best": best[0], "best_score": best[1]},
                  open(os.path.join(run_dir, "state.json"), "w"), indent=1)
        log.flush()

    final = from_unit(mean)
    json.dump(final, open(os.path.join(run_dir, "best.json"), "w"), indent=1)
    print("final mean params:", final)
    print(f"(selection scores are optimistic; re-check with --eval {os.path.relpath(run_dir, os.getcwd())}/best.json --seeds 20)")
    if args.apply:
        write_params_lua(args.level, final)


if __name__ == "__main__":
    main()
