"""Talk to the in-game training loop (mods/offline/lua/Offline/Train.lua) over adb.

The game must be a dev build (Sim.lua / Train.lua present) sitting on the main screen.
A job is a list of headless matches; results come back as JSON.
"""
import json
import os
import subprocess
import time
import uuid

DEVICE_DIR = "/sdcard/Android/data/com.dygame.fight/files/train"


class Device:
    def __init__(self, serial=None, adb="adb"):
        self.base = [adb] + (["-s", serial] if serial else [])

    def _run(self, *args, check=True, text=True):
        return subprocess.run(self.base + list(args), capture_output=True, text=text, check=check)

    def shell(self, cmd, check=False):
        return self._run("shell", cmd, check=check).stdout

    def push_json(self, obj, remote):
        # adb push into the app's own folders fails on chown; stream through the shell instead
        data = json.dumps(obj).encode("utf-8")
        subprocess.run(self.base + ["exec-in", "sh", "-c", f"cat > '{remote}'"], input=data, check=True)

    def read_json(self, remote):
        out = self._run("exec-out", "cat", remote, check=False, text=False).stdout
        if not out:
            return None
        try:
            return json.loads(out.decode("utf-8"))
        except ValueError:
            return None

    def submit(self, matches, job_id=None):
        job_id = job_id or time.strftime("%H%M%S_") + uuid.uuid4().hex[:6]
        self.shell(f"mkdir -p {DEVICE_DIR}")
        # write under a temp name then move, so the game never reads a half-written job
        self.push_json({"id": job_id, "matches": matches}, f"{DEVICE_DIR}/job.json.part")
        self.shell(f"mv {DEVICE_DIR}/job.json.part {DEVICE_DIR}/job.json")
        return job_id

    def wait(self, job_id, timeout=3600, poll=3.0, progress=None):
        path = f"{DEVICE_DIR}/{job_id}.out.json"
        t0 = time.time()
        last = -1
        while time.time() - t0 < timeout:
            st = self.read_json(path)
            if st:
                if st.get("error"):
                    raise RuntimeError(f"job {job_id}: {st['error']}")
                if progress and st.get("done") != last:
                    last = st.get("done")
                    progress(st)
                if not st.get("running", True):
                    self.shell(f"rm -f {path}")
                    return st["results"]
            time.sleep(poll)
        raise TimeoutError(f"job {job_id} not finished after {timeout}s")

    def run(self, matches, **kw):
        return self.wait(self.submit(matches), **kw)
