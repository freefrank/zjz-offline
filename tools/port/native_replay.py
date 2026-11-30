"""Replay phone oracles through libzjzbattle.so (the NativeAOT battle core) and compare every logic event.

    python tools/port/native_replay.py <libzjzbattle.so> <oracle.json> [...] [--config data/re/config] [--reset]

Runs on Linux x64 with the linux-x64 build (tools/port/build_native.sh linux-x64), e.g. inside the build image.
Uses the same C ABI as the game (Offline/Port.lua): zjz_set_config, zjz_begin, zjz_input, zjz_step, zjz_events.
All oracles run back to back in one load of the library (as the game does across battles); --reset also
re-feeds the configs and calls zjz_reset_configs between battles.
Oracle format: Offline/Oracle.lua (users, inputs, events [f, type, id, i1, f2, x, y, z, s], seed, cfg, ...).
"""
import ctypes
import json
import os
import struct
import sys
import time


class EventRec(ctypes.Structure):
    _fields_ = [("type", ctypes.c_int), ("id", ctypes.c_int), ("iArg1", ctypes.c_int), ("fArg2", ctypes.c_float),
                ("hasPos", ctypes.c_int), ("x", ctypes.c_float), ("y", ctypes.c_float), ("z", ctypes.c_float),
                ("sOff", ctypes.c_int), ("sLen", ctypes.c_int)]


def load(path):
    lib = ctypes.CDLL(os.path.abspath(path))
    B = ctypes.c_char_p
    I = ctypes.c_int
    lib.zjz_version.restype = I
    lib.zjz_last_error.restype = ctypes.c_char_p
    lib.zjz_result.restype = ctypes.c_char_p
    lib.zjz_set_config.argtypes = [B, I, B, I]
    lib.zjz_begin.argtypes = [B, I]
    lib.zjz_input.argtypes = [B, I]
    lib.zjz_query.argtypes = [B, I]
    lib.zjz_step.argtypes = [ctypes.c_float]
    lib.zjz_events.restype = ctypes.POINTER(EventRec)
    lib.zjz_strings.restype = ctypes.c_void_p
    lib.zjz_selftest.argtypes = [I]
    return lib


def call(fn, s):
    b = s.encode("utf-8")
    return fn(b, len(b))


def f32(v):
    return struct.unpack("f", struct.pack("f", float(v)))[0]


def norm_oracle(e):
    """[f, type, id, i1, f2, x, y, z, s] -> comparable tuple (floats as float32 values, null kept as None)"""
    def num(v):
        return None if v is None else f32(v)
    return (int(e[1]), int(e[2]), int(e[3]), num(e[4]), num(e[5]), num(e[6]), num(e[7]),
            None if len(e) < 9 or e[8] is None else str(e[8]))


def mine(r, pool):
    s = None
    if r.sLen >= 0:
        s = ctypes.string_at(pool + r.sOff, r.sLen).decode("utf-8") if r.sLen else ""
    x, y, z = (r.x, r.y, r.z) if r.hasPos else (None, None, None)
    return (r.type, r.id, r.iArg1, r.fArg2, x, y, z, s)


def same(a, b):
    for u, v in zip(a, b):
        if u is None or v is None:
            # oracle writes a null pos as null coordinates; the string fields may be "" vs null
            if not ((u is None and v is None) or (u in ("", None) and v in ("", None))):
                return False
        elif isinstance(u, float) or isinstance(v, float):
            if struct.pack("f", u) != struct.pack("f", v):
                return False
        elif u != v:
            return False
    return True


def feed_configs(lib, cfg_dir):
    n = 0
    for fn in sorted(os.listdir(cfg_dir)):
        if fn.endswith(".json"):
            with open(os.path.join(cfg_dir, fn), encoding="utf-8") as f:
                t = f.read().encode("utf-8")
            n_ = fn.encode()
            if lib.zjz_set_config(n_, len(n_), t, len(t)) != 0:
                raise SystemExit("set_config failed: " + lib.zjz_last_error().decode())
            n += 1
    return n


def run(lib, path):
    o = json.load(open(path, encoding="utf-8"))
    head = {k: o[k] for k in ("seed", "ai", "cfg", "gameMode")}
    head["users"] = o["users"]
    if call(lib.zjz_begin, json.dumps(head)) != 0:
        raise SystemExit("begin failed: " + lib.zjz_last_error().decode())
    inputs, oev = o["inputs"], o["events"]
    frames, interval = o["frames"], o["interval"]
    nxt = ei = 0
    bad = None
    t0 = time.time()
    f = 0
    while f < frames:
        while nxt < len(inputs) and inputs[nxt]["f"] <= f:
            r = call(lib.zjz_input, json.dumps(inputs[nxt]))
            if r < 0:
                raise SystemExit(f"input {inputs[nxt]} failed: {lib.zjz_last_error().decode()}")
            nxt += 1
        n = lib.zjz_step(interval)
        if n < 0:
            raise SystemExit(f"step f{f} failed: " + lib.zjz_last_error().decode())
        evs = lib.zjz_events()
        pool = lib.zjz_strings() or 0
        for i in range(n):
            m = mine(evs[i], pool)
            if ei >= len(oev):
                if bad is None:
                    bad = f"event #{ei} f{f}: extra in native: {m}"
            elif bad is None and (oev[ei][0] != f or not same(norm_oracle(oev[ei]), m)):
                bad = f"event #{ei}: phone f{oev[ei][0]} {norm_oracle(oev[ei])}\n            native f{f} {m}"
            ei += 1
        f += 1
        call(lib.zjz_query, '{"q":"battle"}')
        st = json.loads(lib.zjz_result())
        if st["ended"]:
            break
        if bad:
            break
    sec = time.time() - t0
    ok = bad is None and ei == len(oev) and f == frames and st["winner"] == o["winner"]
    name = os.path.splitext(os.path.basename(path))[0]
    print(f"{name}: {'IDENTICAL' if ok else 'DIVERGED'} frames {f}/{frames}, events {ei}/{len(oev)}, "
          f"winner native {st['winner']} phone {o['winner']}, {f / max(sec, 1e-6):.0f} steps/s")
    if bad:
        print("  " + bad)
    return ok


def main():
    args = sys.argv[1:]
    cfg = "data/re/config"
    reset = False
    if "--config" in args:
        i = args.index("--config")
        cfg = args[i + 1]
        del args[i:i + 2]
    if "--reset" in args:
        args.remove("--reset")
        reset = True
    lib = load(args[0])
    print("abi", lib.zjz_version(), "selftest", [lib.zjz_selftest(k) for k in (1, 2, 3)])
    print("configs", feed_configs(lib, cfg))
    rc = 0
    for p in args[1:]:
        if reset:
            feed_configs(lib, cfg)
            print("  reset", lib.zjz_reset_configs(), "config singletons")
        rc |= 0 if run(lib, p) else 1
    return rc


if __name__ == "__main__":
    sys.exit(main())
