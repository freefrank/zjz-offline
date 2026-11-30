"""Play the same headless matches in the game (Lua bot + phone battle core) and on PC (C# bot + C# core), compare.

  python tools/train/compare.py --seeds 20                  # rule bot (level 3) vs native AI, plus level 3 vs level 4
  python tools/train/compare.py --seeds 40 --no-rule --no-trace

Per match: winner (loserGroup), frames and, with traces, every bot action (frame, kind, slot, id, branch).
Needs the dev build on the emulator (tools/deploy.sh), sitting on the main screen.
"""
import argparse
import json
import os
import random
import sys
import time

sys.path.insert(0, os.path.dirname(__file__))
from device import Device  # noqa: E402
from pc import PC  # noqa: E402


def norm_trace(bots):
    out = {}
    for i, b in enumerate(bots or []):
        pid = b.get("pid", i)
        out[pid] = [tuple(x) for x in (b.get("trace") or [])]
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--seeds", type=int, default=20)
    ap.add_argument("--rng", type=int, default=7)
    ap.add_argument("--cfg", type=int, default=40007)
    ap.add_argument("--level", type=int, default=3)
    ap.add_argument("--vs-level", type=int, default=4)
    ap.add_argument("--no-rule", action="store_true", help="skip the rule vs rule matches")
    ap.add_argument("--no-trace", action="store_true")
    ap.add_argument("--serial")
    ap.add_argument("--out", help="write both result lists here (JSON)")
    args = ap.parse_args()

    rnd = random.Random(args.rng)
    seeds = [rnd.randrange(1, 2_000_000_000) for _ in range(args.seeds)]
    ms = []
    for s in seeds:
        base = {"cfg": args.cfg, "seed": s, "maxFrames": 12000, "trace": not args.no_trace}
        ms.append(dict(base, bots={"0": {"level": args.level, "params": {}}}, controller="native", aiGold=3,
                       tag=["native", s]))
        if not args.no_rule:
            ms.append(dict(base, bots={"0": {"level": args.level, "params": {}}, "1": {"level": args.vs_level, "params": {}}},
                           tag=["rule", s]))

    t0 = time.time()
    pc = PC().run(ms)
    t_pc = time.time() - t0
    print(f"pc: {len(ms)} matches in {t_pc:.1f}s")
    t0 = time.time()
    dev = Device(args.serial).run(ms, timeout=6 * 3600,
                                  progress=lambda st: print(f"  device {st['done']}/{st['total']}", end="\r", flush=True))
    t_dev = time.time() - t0
    print(f"device: {len(ms)} matches in {t_dev:.1f}s        ")
    if args.out:
        json.dump({"matches": ms, "pc": pc, "device": dev}, open(args.out, "w"), indent=0)

    same_result = same_trace = 0
    wins = {"pc": {}, "device": {}}
    for m, a, b in zip(ms, pc, dev):
        kind = m["tag"][0]
        for name, r in (("pc", a), ("device", b)):
            w = wins[name].setdefault(kind, [0, 0])
            if r.get("loserGroup"):
                w[0] += int(r["loserGroup"]) == 2       # player 0 (the level-N bot) won
            w[1] += 1
        ra = (a.get("loserGroup"), a.get("frames"))
        rb = (b.get("loserGroup"), b.get("frames"))
        ok = ra == rb
        same_result += ok
        ta, tb = norm_trace(a.get("bots")), norm_trace(b.get("bots"))
        tok = ta == tb
        same_trace += tok
        if not ok or not tok or a.get("error") or b.get("error"):
            print(f"{kind} seed {m['seed']}: pc {ra} device {rb}", a.get("error") or "", b.get("error") or "")
            for pid in sorted(set(ta) | set(tb)):
                xa, xb = ta.get(pid, []), tb.get(pid, [])
                k = next((i for i in range(min(len(xa), len(xb))) if xa[i] != xb[i]), min(len(xa), len(xb)))
                if k < max(len(xa), len(xb)):
                    print(f"   p{pid} action #{k}: pc {xa[k] if k < len(xa) else None} device {xb[k] if k < len(xb) else None}"
                          f" ({len(xa)} vs {len(xb)} actions)")
    n = len(ms)
    print(f"same winner+frames: {same_result}/{n}; same action trace: {same_trace}/{n}")
    for kind in wins["pc"]:
        print(f"{kind}: player-0 wins pc {wins['pc'][kind][0]}/{wins['pc'][kind][1]}, "
              f"device {wins['device'][kind][0]}/{wins['device'][kind][1]}")
    print(f"time: pc {t_pc:.1f}s, device {t_dev:.1f}s ({t_dev / max(t_pc, 1e-6):.0f}x)")


if __name__ == "__main__":
    main()
