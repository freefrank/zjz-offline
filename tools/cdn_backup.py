"""Mirror the game's hotfix CDN to a local folder.

Usage: python tools/cdn_backup.py [version] [variant] [platform] [host]
  version  defaults to the one reported by check_update ("-" = default)
  variant  defaults to filesNew64 (also: files, filesNew)
  platform defaults to android (also: ios, windows)
  host     defaults to the one reported by check_update

Resumable: files whose MD5 already matches are skipped.
"""
import hashlib
import json
import os
import sys
import time
import urllib.request
from concurrent.futures import ThreadPoolExecutor, as_completed

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "cdn_backup")
CHECK_URL = ("http://ftf.platform.dayukeji.com/check_update?&gameVer={ver}"
             "&plat=android&channel=300007&deviceUID=0")
UA = {"User-Agent": "UnityPlayer/2018 (UnityWebRequest/1.0)"}


def fetch(url, timeout=60):
    req = urllib.request.Request(url, headers=UA)
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.read()


def md5(path):
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    args = sys.argv[1:] + [None] * 4
    variant = args[1] or "filesNew64"
    plat = args[2] or "android"
    info = json.loads(fetch(CHECK_URL.format(ver="1.0.0.22011401")))
    host = args[3] or info["data"]["host"]
    ver = info["data"]["ver"] if args[0] in (None, "-") else args[0]
    base = f"http://{host}/hotfix/2501/{ver}/{plat}/{variant}/"
    out = os.path.join(ROOT, host, "hotfix", "2501", ver, plat, variant)
    os.makedirs(out, exist_ok=True)
    with open(os.path.join(ROOT, "check_update.json"), "w", encoding="utf-8") as f:
        json.dump(info, f, ensure_ascii=False, indent=2)

    manifest = fetch(base + "files.txt")
    with open(os.path.join(out, "files.txt"), "wb") as f:
        f.write(manifest)
    entries = []
    for line in manifest.decode("utf-8").splitlines():
        parts = line.strip().split("|")
        if len(parts) >= 3:
            entries.append((parts[0], parts[1].lower(), int(parts[2])))
    total = sum(e[2] for e in entries)
    print(f"{base}\n{len(entries)} files, {total / 1048576:.1f} MB", flush=True)

    kept = set()
    failed_txt = os.path.join(out, "_failed.txt")
    if os.path.exists(failed_txt):
        for line in open(failed_txt, encoding="utf-8"):
            if "kept-mismatch" in line:
                kept.add(line.split("	")[0])

    def job(entry):
        name, want, size = entry
        dst = os.path.join(out, *name.split("/"))
        if os.path.exists(dst) and (md5(dst) == want or name in kept):
            return name, "skip", size
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        url = base + urllib.request.quote(name)
        last = None
        data = None
        for attempt in range(5):
            try:
                data = fetch(url)
                got = hashlib.md5(data).hexdigest()
                if got != want:
                    last = f"md5 {got} != {want}"
                    if attempt < 2:
                        time.sleep(2 * (attempt + 1))
                        continue
                    # CDN copy differs from its own manifest: keep what is served
                    with open(dst, "wb") as f:
                        f.write(data)
                    return name, f"FAIL kept-mismatch {last}", size
                tmp = dst + ".part"
                with open(tmp, "wb") as f:
                    f.write(data)
                os.replace(tmp, dst)
                return name, "ok", size
            except Exception as e:  # noqa: BLE001
                last = repr(e)
                time.sleep(2 * (attempt + 1))
        return name, f"FAIL {last}", size

    done = 0
    failed = []
    with ThreadPoolExecutor(max_workers=8) as pool:
        futs = [pool.submit(job, e) for e in entries]
        for i, fut in enumerate(as_completed(futs), 1):
            name, status, size = fut.result()
            done += size
            if status.startswith("FAIL"):
                failed.append((name, status))
                print(f"{name}: {status}", flush=True)
            if i % 200 == 0 or i == len(entries):
                print(f"[{i}/{len(entries)}] {done / 1048576:.0f}/{total / 1048576:.0f} MB",
                      flush=True)
    with open(os.path.join(out, "_failed.txt"), "w", encoding="utf-8") as f:
        f.writelines(f"{n}\t{s}\n" for n, s in failed)
    print(f"finished, {len(failed)} failed", flush=True)
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
