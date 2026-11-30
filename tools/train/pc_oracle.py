"""Turn a PC match (C# bot, with trace) into a battle record, replay it on the device with Offline/Oracle.lua,
and pull the oracle so `BattleCli replay` can find the first frame where the C# core and the phone differ
given exactly the same inputs. Isolates core divergences from bot-decision differences.

  python tools/train/pc_oracle.py --seed 695425565                 # rule bot level 3 vs native AI
  python tools/train/pc_oracle.py --seed 123 --p1 4                # level 3 vs level 4
Writes <oracle dir>/pc_<seed>.json (large; default C:/Users/freefrank/tools/zjz-oracle or $ZJZ_ORACLE_DIR, outside the
synced repo) and runs the replay check. The temporary battle record on the device is removed afterwards.
"""
import argparse
import json
import os
import subprocess
import sys
import time

sys.path.insert(0, os.path.dirname(__file__))
from device import Device  # noqa: E402
from pc import EXE, PC  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FILES = "/sdcard/Android/data/com.dygame.fight/files"


def to_input(pid, a):
    f, kind, slot, ident, branch = a
    if kind == "card":
        return {"f": f, "p": pid, "t": "msg", "a": {"e": 17}}
    if kind == "bot_skill":
        return {"f": f, "p": pid, "t": kind, "a": {"id": ident}}
    if kind == "bot_gold":
        return {"f": f, "p": pid, "t": kind, "a": {"v": ident}}
    if kind == "bot_upgrade":
        return {"f": f, "p": pid, "t": kind, "a": {"slot": slot, "branch": branch, "id": ident}}
    return {"f": f, "p": pid, "t": kind, "a": {"slot": slot, "id": ident}}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--seed", type=int, required=True)
    ap.add_argument("--cfg", type=int, default=40007)
    ap.add_argument("--p0", type=int, default=3)
    ap.add_argument("--p1", default="native")
    ap.add_argument("--serial")
    ap.add_argument("--out-dir", default=os.environ.get("ZJZ_ORACLE_DIR", "C:/Users/freefrank/tools/zjz-oracle"))
    args = ap.parse_args()

    m = {"cfg": args.cfg, "seed": args.seed, "maxFrames": 12000, "trace": True,
         "bots": {"0": {"level": args.p0, "params": {}}}, "controller": "native", "aiGold": 3}
    if args.p1 != "native":
        m["bots"]["1"] = {"level": int(args.p1), "params": {}}
    PC().run([m])  # build
    res = json.loads(subprocess.run([EXE, "batch", "-", "-j", "1"], input=json.dumps([m]), capture_output=True,
                                    text=True, check=True).stdout.splitlines()[0])
    acts = []
    for b in res["bots"]:
        for i, a in enumerate(b["trace"]):
            acts.append((a[0], b["pid"], i, to_input(b["pid"], a)))
    acts.sort(key=lambda x: x[:3])
    inputs = [x[3] for x in acts]

    lists = subprocess.run([EXE, "botdata"], capture_output=True, text=True, check=True).stdout.split()
    buildings, skills = json.loads(lists[0]), json.loads(lists[1])
    rule = args.p1 != "native"
    rec_id = f"pc_{args.seed}"
    rec = {
        "header": {"seed": args.seed, "cfg": args.cfg, "gameMode": 1, "playerID": 0,
                   "players": [{"uid": 10001, "king": 101, "runes": "", "buildings": buildings, "skills": skills},
                               {"uid": 2, "king": 101, "runes": "", "controller": "rule" if rule else "native",
                                "gold": 3, "strategy": 1}]},
        "inputs": inputs, "events": [], "result": {"frames": res["frames"]},
    }
    dev = Device(args.serial)
    dev.push_json(rec, f"{FILES}/replays/{rec_id}.json")
    oracle = f"{FILES}/oracle/{rec_id}.json"
    dev.shell(f"rm -f {oracle}")
    # Oracle.Dump writes the file in one go at the end; wait until it exists and stops growing
    code = f'OfflineServer.Oracle.Dump("{rec_id}")'
    subprocess.run(dev.base + ["exec-in", "sh", "-c", f"cat > '{FILES}/offline_cmd.lua'"], input=code.encode(), check=True)
    last = -1
    for _ in range(900):
        time.sleep(2)
        out = dev.shell(f"stat -c %s {oracle} 2>/dev/null").strip()
        if out.isdigit() and int(out) > 0 and int(out) == last:
            break
        last = int(out) if out.isdigit() else -1
    else:
        raise TimeoutError("no oracle from the device")
    dev.shell(f"rm -f {FILES}/replays/{rec_id}.json")
    print("pc:", res["frames"], "frames, loserGroup", res["loserGroup"])
    dst = os.path.join(args.out_dir, rec_id + ".json")
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    with open(dst, "wb") as f:
        subprocess.run(dev.base + ["exec-out", "cat", f"{FILES}/oracle/{rec_id}.json"], stdout=f, check=True)
    dev.shell(f"rm -f {oracle}")
    print("oracle:", dst, os.path.getsize(dst), "bytes")
    subprocess.run([EXE, "replay", dst])


if __name__ == "__main__":
    main()
