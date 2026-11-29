"""Pull battle records from the emulator/phone and print a summary.

Usage:
  python tools/replays.py pull            # adb pull files/replays -> data/replays
  python tools/replays.py stats [dir]     # summary per mode/difficulty, top units by win rate
"""
import collections
import glob
import json
import os
import subprocess
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
LOCAL = os.path.join(ROOT, "data", "replays")
REMOTE = "/sdcard/Android/data/com.dygame.fight/files/replays"


def pull():
    os.makedirs(LOCAL, exist_ok=True)
    env = dict(os.environ, MSYS_NO_PATHCONV="1")
    subprocess.run(["adb", "pull", REMOTE + "/.", LOCAL], check=True, env=env)
    print("saved to", LOCAL)


def load(d):
    for f in sorted(glob.glob(os.path.join(d, "*.json"))):
        try:
            yield json.load(open(f, encoding="utf-8"))
        except Exception as e:  # noqa: BLE001
            print("skip", f, e)


def stats(d):
    games = list(load(d))
    print(f"{len(games)} records in {d}")
    by_mode = collections.defaultdict(lambda: [0, 0])
    unit_use = collections.Counter()
    unit_win = collections.Counter()
    for g in games:
        h, res = g["header"], g.get("result", {})
        key = f'{h.get("mode")}/{h.get("cfg")}/{h["players"][1].get("controller", "native") if isinstance(h["players"], list) else ""}'
        by_mode[key][0] += 1
        by_mode[key][1] += 1 if res.get("win") else 0
        for inp in g.get("inputs", []):
            if inp["t"] in ("build", "bot_build") and inp["a"].get("id"):
                me = inp["p"] == h.get("playerID", 0)
                won = res.get("win") if me else not res.get("win")
                unit_use[inp["a"]["id"]] += 1
                unit_win[inp["a"]["id"]] += 1 if won else 0
    print("\nmode/cfg/opponent  games  player-win%")
    for k, (n, w) in sorted(by_mode.items()):
        print(f"  {k:30} {n:5}  {100 * w / n:5.1f}")
    print("\nmost built units (id, uses, win%)")
    for uid, n in unit_use.most_common(20):
        print(f"  {uid}  {n:4}  {100 * unit_win[uid] / n:5.1f}")


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "stats"
    if cmd == "pull":
        pull()
    else:
        stats(sys.argv[2] if len(sys.argv) > 2 else LOCAL)
