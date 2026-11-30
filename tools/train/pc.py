"""Run headless matches on PC with the C# battle core and the C# rule bot (port/BattleBot).

Same interface as device.Device: run(matches, timeout, progress) -> results in job order.
Matches use the Offline/Train.lua job format; results have Sim.Match's fields.
`BattleCli batch` runs one worker process per core (Battle has static fields, so one battle per process at a time).
"""
import json
import os
import subprocess
import threading
import time

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
PROJECT = os.path.join(ROOT, "port", "BattleCli")
OUT = os.path.join(PROJECT, "bin", "Release", "net10.0")
EXE = os.path.join(OUT, "BattleCli.exe" if os.name == "nt" else "BattleCli")


class PC:
    def __init__(self, jobs=None, build=True):
        self.jobs = jobs or os.cpu_count() or 1
        if build:
            subprocess.run(["dotnet", "build", PROJECT, "-c", "Release", "-v", "q", "-nologo"], check=True,
                           stdout=subprocess.DEVNULL)
        if not os.path.exists(EXE):
            raise FileNotFoundError(EXE)

    def run(self, matches, timeout=6 * 3600, progress=None, **_):
        p = subprocess.Popen([EXE, "batch", "-", "-j", str(self.jobs)], stdin=subprocess.PIPE,
                             stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, encoding="utf-8")
        timer = threading.Timer(timeout, p.kill)
        timer.start()
        try:
            p.stdin.write(json.dumps({"matches": matches}))
            p.stdin.close()
            results = [None] * len(matches)
            done = 0
            for line in p.stdout:
                r = json.loads(line)
                results[r.pop("i")] = r
                done += 1
                if progress:
                    progress({"done": done, "total": len(matches)})
            p.wait()
        finally:
            timer.cancel()
        missing = [i for i, r in enumerate(results) if r is None]
        if missing:
            raise RuntimeError(f"{len(missing)} matches without a result (timeout {timeout}s or a worker crashed)")
        return results


if __name__ == "__main__":
    import sys
    n = int(sys.argv[1]) if len(sys.argv) > 1 else 16
    ms = [{"cfg": 40007, "seed": 1000 + i, "bots": {"0": {"level": 3, "params": {}}}, "controller": "native",
           "aiGold": 3, "tag": [0, 1000 + i, 0]} for i in range(n)]
    t0 = time.time()
    res = PC().run(ms)
    dt = time.time() - t0
    print(f"{n} matches in {dt:.1f}s ({n / dt:.1f}/s), frames {sum(r.get('frames', 0) for r in res)}")
