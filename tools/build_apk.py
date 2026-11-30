"""Build the all-in-one offline APK.

Inputs
  com.dygame.fight-1.5.8-62.apk        original APK (repo root)
  device_baseline/luaframework/        runtime resources at the latest hot-update version
  mods/offline/lua/                    offline-server Lua overlay
  port/BattleNative/out/android/libzjzbattle.so   C# battle core (tools/port/build_native.sh android)

Output
  dist/zjz-offline[-release].apk          full APK, signed with a debug key (uninstall the original first)
  dist/zjz-offline[-release]-update.apk   --lite: update APK without asset1/asset2.zip (about 85 MB);
                                          installs on top of a full install with the same RES_VERSION

Usage: python tools/build_apk.py [--release] [--lite]   (--release drops the dev console)
"""
import hashlib
import os
import shutil
import subprocess
import sys
import zipfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
SRC_APK = os.path.join(ROOT, "com.dygame.fight-1.5.8-62.apk")
BASELINE = os.path.join(ROOT, "device_baseline", "luaframework")
MODS = os.path.join(ROOT, "mods", "offline", "lua")
DIST = os.path.join(ROOT, "dist")
SIGNER = os.path.join(ROOT, "tools", "bin", "uber-apk-signer-1.3.0.jar")
# Resource version written to assets/version.txt. On start the client deletes luaframework/ and unpacks
# asset1/asset2.zip again only when this is greater than the unpacked luaframework/version.txt
# (GameManager._CheckLocalResVersion; compareVersionString: '.' -> ' ', then a culture string compare).
# Code changes do not need that: Offline/Boot.lua copies the Lua carried in assets/zjz/ (see below).
# Bump it only when the unpacked resources change. It must stay above 1.0.0.26102301 (the original
# game's last version, so leftover files from the original game are replaced) and above
# 1.0.0.26102301.000201 (v0.2.1, the last build without Boot.lua).
RES_VERSION = "1.0.0.26102301.000300"
# Update APKs (--lite) write "0" instead: never greater than an unpacked version, so the client never
# deletes luaframework/ for them. With RES_VERSION, an update APK installed over an older version wiped
# the unpacked files and had no zips to unpack again (start hangs at 正在校验游戏版本 with
# 无法连接到更新服务器, because luaframework/c.j is gone).
LITE_RES_VERSION = "0"


def release_label():
    """v<x.y.z> from the release tag (CI) or the newest CHANGELOG release, "+" when Unreleased is on top."""
    import re
    tag = os.environ.get("TAG", "")
    if re.fullmatch(r"v\d+\.\d+\.\d+", tag):
        return tag
    unreleased = False
    for line in open(os.path.join(ROOT, "CHANGELOG.md"), encoding="utf-8"):
        if line.startswith("## Unreleased"):
            unreleased = True
        m = re.match(r"## (v\d+\.\d+\.\d+)", line)
        if m:
            return m.group(1) + ("+" if unreleased else "")
    return "dev"


NATIVE_LIB = os.path.join(ROOT, "port", "BattleNative", "out", "android", "libzjzbattle.so")
NATIVE_LIB_PATH = "lib/arm64-v8a/libzjzbattle.so"

RELEASE = "--release" in sys.argv
# update APK: no asset1/asset2.zip (installs on top of a full install with the same RES_VERSION)
LITE = "--lite" in sys.argv
# dev / training modules left out of release builds
DEV_ONLY = {"DevConsole.lua", "Eval.lua", "Sim.lua", "Train.lua", "Oracle.lua", "PortCheck.lua"}

sys.path.insert(0, os.path.dirname(__file__))
from patch_metadata import patch as patch_metadata  # noqa: E402

METADATA = "assets/bin/Data/Managed/Metadata/global-metadata.dat"
# 更新检查改为读取随包解压出来的本地文件，服务器关闭后也能启动
LOCAL_CHECK_FILE = "c.j"
METADATA_PATCHES = {
    "http://{4}/check_update?&gameVer={0}&plat={1}&channel={2}&deviceUID={3}":
        "file:///sdcard/Android/data/com.dygame.fight/files/luaframework/" + LOCAL_CHECK_FILE,
}
LOCAL_CHECK_JSON = (
    '{"errorCode":0,"data":{"ver":"","host":"127.0.0.1"},"game_entrance":{'
    '"http_server_ip":"127.0.0.1","http_server_port":10000,"is_open_gift_code":false,'
    '"account_entrance":"http://127.0.0.1/account_login",'
    '"game_server_ip":"127.0.0.1","game_server_port":10008,'
    '"server_list":[{"game_server_ip":"127.0.0.1","game_server_port":10008}],'
    '"new_server_list":[{"game_server_ip":"127.0.0.1","game_server_port":10008,"area":1,"delay":0}],'
    '"max_delay":20}}'
).encode()


def md5_bytes(b):
    return hashlib.md5(b).hexdigest()


def baseline_files():
    out = {}
    for dp, _, fns in os.walk(BASELINE):
        for fn in fns:
            full = os.path.join(dp, fn)
            rel = os.path.relpath(full, BASELINE).replace(os.sep, "/")
            if rel == "version.txt":      # written by the client after extraction
                continue
            out[rel] = full
    return out


def mod_files():
    out = {}
    for dp, _, fns in os.walk(MODS):
        for fn in fns:
            if RELEASE and fn in DEV_ONLY:
                continue
            full = os.path.join(dp, fn)
            rel = "lua/" + os.path.relpath(full, MODS).replace(os.sep, "/")
            out[rel] = full
    return out


def build_inner(src_apk, name, assign, data_for, out_path):
    """Rewrite one inner asset zip keeping entry order/compression where possible."""
    with zipfile.ZipFile(src_apk.open(name)) as orig, \
            zipfile.ZipFile(out_path, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as dst:
        written = set()
        for info in orig.infolist():
            fn = info.filename
            if fn.endswith("/"):
                dst.writestr(info, b"")
                written.add(fn)
                continue
            data = data_for(fn)
            if data is None:
                data = orig.read(info)
            zi = zipfile.ZipInfo(fn, date_time=info.date_time)
            zi.compress_type = info.compress_type
            dst.writestr(zi, data)
            written.add(fn)
        for fn in sorted(assign):
            if fn in written:
                continue
            # make sure parent directory entries exist
            parts = fn.split("/")[:-1]
            for i in range(1, len(parts) + 1):
                d = "/".join(parts[:i]) + "/"
                if d not in written:
                    dst.writestr(zipfile.ZipInfo(d), b"")
                    written.add(d)
            dst.writestr(zipfile.ZipInfo(fn), data_for(fn))
            written.add(fn)
    return written


def main():
    native_lib = os.environ.get("ZJZ_NATIVE_LIB", NATIVE_LIB)
    if not os.path.isfile(native_lib):
        sys.exit(f"missing {native_lib}: build it with tools/port/build_native.sh android")
    os.makedirs(DIST, exist_ok=True)
    tmp = os.path.join(DIST, "_build")
    shutil.rmtree(tmp, ignore_errors=True)
    os.makedirs(tmp)

    base = baseline_files()
    mods = mod_files()
    print(f"baseline files: {len(base)}, mod files: {len(mods)}")

    # files.txt: refresh md5/size of modded Lua so the client sees them as current
    files_txt = open(base["files.txt"], encoding="utf-8").read().splitlines()
    index = {l.split("|")[0]: i for i, l in enumerate(files_txt) if "|" in l}
    for rel, full in sorted(mods.items()):   # sorted: same bytes on every OS
        b = open(full, "rb").read()
        line = f"{rel}|{md5_bytes(b)}|{len(b)}|0"
        if rel in index:
            files_txt[index[rel]] = line
        else:
            files_txt.append(line)
    files_txt_bytes = ("\n".join(files_txt) + "\n").encode("utf-8")

    def data_for(fn):
        if fn == LOCAL_CHECK_FILE:
            return LOCAL_CHECK_JSON
        if fn == "files.txt":
            return files_txt_bytes
        if fn in mods:
            return open(mods[fn], "rb").read()
        if fn in base:
            return open(base[fn], "rb").read()
        return None

    src = zipfile.ZipFile(SRC_APK)
    with zipfile.ZipFile(src.open("assets/asset1.zip")) as a1:
        in_a1 = {i.filename for i in a1.infolist()}
    # everything not already in asset1 goes to asset2
    a2_assign = {fn for fn in set(base) | set(mods) | {LOCAL_CHECK_FILE} if fn not in in_a1}
    a1_out = os.path.join(tmp, "asset1.zip")
    a2_out = os.path.join(tmp, "asset2.zip")
    if not LITE:
        print("building asset1.zip ...", flush=True)
        build_inner(src, "assets/asset1.zip", set(), data_for, a1_out)
        print("building asset2.zip ...", flush=True)
        build_inner(src, "assets/asset2.zip", a2_assign, data_for, a2_out)

    # assets/zjz/: the offline Lua, stored uncompressed, plus code.txt. Offline/Boot.lua compares code.txt
    # with luaframework/zjz_code.txt on every start and copies the files when it differs.
    h = hashlib.sha256()
    for rel in sorted(mods):
        h.update(rel.encode() + b"\0" + open(mods[rel], "rb").read() + b"\0")
    code = f"{release_label()} {h.hexdigest()[:12]}"
    print(f"code {code}, resources {LITE_RES_VERSION + ' (update APK)' if LITE else RES_VERSION}", flush=True)

    unsigned = os.path.join(tmp, "zjz-offline-unsigned.apk")
    print("building apk ...", flush=True)
    with zipfile.ZipFile(unsigned, "w") as out:
        for info in src.infolist():
            fn = info.filename
            if fn.startswith("META-INF/") and fn.upper().endswith((".SF", ".RSA", ".DSA", ".EC", ".MF")):
                continue
            zi = zipfile.ZipInfo(fn, date_time=info.date_time)
            zi.compress_type = info.compress_type
            zi.external_attr = info.external_attr
            if fn in ("assets/asset1.zip", "assets/asset2.zip") and LITE:
                continue
            if fn == "assets/asset1.zip":
                out.write(a1_out, fn, compress_type=zipfile.ZIP_STORED)
            elif fn == "assets/asset2.zip":
                out.write(a2_out, fn, compress_type=zipfile.ZIP_STORED)
            elif fn == METADATA:
                out.writestr(zi, patch_metadata(src.read(info), METADATA_PATCHES))
            elif fn == "assets/version.txt":
                out.writestr(zi, (LITE_RES_VERSION if LITE else RES_VERSION).encode())
            else:
                out.writestr(zi, src.read(info))
        # C# battle core (port/BattleNative, NativeAOT): extracted next to libil2cpp.so, Offline/Port.lua ffi.load()s it
        zi = zipfile.ZipInfo(NATIVE_LIB_PATH, date_time=(2026, 11, 29, 0, 0, 0))
        zi.compress_type = zipfile.ZIP_DEFLATED
        zi.external_attr = 0o644 << 16
        out.writestr(zi, open(native_lib, "rb").read())
        for rel in ["code.txt"] + sorted(mods):
            zi = zipfile.ZipInfo("assets/zjz/" + rel, date_time=(2026, 11, 29, 0, 0, 0))
            zi.compress_type = zipfile.ZIP_STORED
            zi.external_attr = 0o644 << 16
            out.writestr(zi, code.encode() if rel == "code.txt" else open(mods[rel], "rb").read())

    print("signing ...", flush=True)
    subprocess.run(["java", "-jar", SIGNER, "-a", unsigned, "-o", tmp, "--allowResign"], check=True)
    signed = [f for f in os.listdir(tmp) if f.endswith("-aligned-debugSigned.apk")][0]
    final = os.path.join(DIST, "zjz-offline" + ("-release" if RELEASE else "") + ("-update" if LITE else "") + ".apk")
    shutil.move(os.path.join(tmp, signed), final)
    shutil.rmtree(tmp, ignore_errors=True)
    print(f"done: {final} ({os.path.getsize(final) / 1048576:.0f} MB)")


if __name__ == "__main__":
    main()
