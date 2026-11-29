"""Audit floating-point behaviour of the battle code in libil2cpp.so (arm64).

Answers "can a port be bit-exact?": which libm functions the battle methods call
(through the PLT), which managed Math/Mathf helpers they call, and how many fused
multiply-add instructions the compiler emitted (those round differently from a*b+c).

Usage: python -P tools/re/fp_audit.py <libil2cpp.so> <script.json> [name-prefix ...]
       default prefix: BattleManager.
"""
import bisect
import collections
import struct
import sys
import os

sys.path.insert(0, os.path.dirname(__file__))
from il2cpp_dis import load, v2o  # noqa: E402
from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs  # noqa: E402

FUSED = {"fmadd", "fmsub", "fnmadd", "fnmsub", "fmla", "fmls"}


def plt_symbols(data):
    """Map PLT stub address -> imported symbol name (via .rela.plt + .dynsym + .dynstr)."""
    shoff = struct.unpack_from("<Q", data, 0x28)[0]
    shentsize, shnum, shstrndx = struct.unpack_from("<HHH", data, 0x3a)
    secs = []
    for i in range(shnum):
        secs.append(struct.unpack_from("<IIQQQQIIQQ", data, shoff + i * shentsize))
    names_off = secs[shstrndx][4]

    def sname(s):
        o = names_off + s[0]
        return data[o:data.index(b"\0", o)].decode()

    by = {sname(s): s for s in secs}
    dynsym, dynstr, relaplt, plt = by.get(".dynsym"), by.get(".dynstr"), by.get(".rela.plt"), by.get(".plt")
    if not (dynsym and dynstr and relaplt and plt):
        return {}

    def symname(idx):
        st_name = struct.unpack_from("<I", data, dynsym[4] + idx * 24)[0]
        o = dynstr[4] + st_name
        return data[o:data.index(b"\0", o)].decode()

    got2name = {}
    for j in range(0, relaplt[5], 24):
        r_off, r_info, _ = struct.unpack_from("<QQq", data, relaplt[4] + j)
        got2name[r_off] = symname(r_info >> 32)
    # each PLT stub: adrp x16, page; ldr x17, [x16, #off]; add; br x17  (16 bytes, after a 32-byte header)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    out = {}
    base, size, off = plt[3], plt[5], plt[4]
    for stub in range(base + 32, base + size, 16):
        ins = list(md.disasm(data[off + (stub - base): off + (stub - base) + 16], stub))
        if len(ins) < 2 or ins[0].mnemonic != "adrp":
            continue
        page = int(ins[0].op_str.split("#")[1], 16)
        imm = ins[1].op_str.split("#")
        if len(imm) < 2:
            continue
        got = page + int(imm[1].rstrip("]"), 16)
        if got in got2name:
            out[stub] = got2name[got]
    return out


def main():
    so, sj = sys.argv[1], sys.argv[2]
    prefixes = sys.argv[3:] or ["BattleManager."]
    ctx = load(so, sj)
    data, addrs, names, syms, loads = ctx
    plt = plt_symbols(data)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    libm = collections.Counter()
    managed = collections.Counter()
    fused = collections.Counter()
    fused_methods = collections.Counter()
    fsqrt = 0
    nmeth = 0
    for k, a in enumerate(addrs):
        n = names[a]
        if not any(n.startswith(p) for p in prefixes):
            continue
        end = addrs[k + 1] if k + 1 < len(addrs) else a + 4000
        if end - a > 200000:
            continue
        nmeth += 1
        off = v2o(loads, a)
        for ins in md.disasm(data[off: off + (end - a)], a):
            m = ins.mnemonic
            if m in FUSED:
                fused[m] += 1
                fused_methods[n] += 1
            elif m == "fsqrt":
                fsqrt += 1
            elif m in ("bl", "b") and ins.op_str.startswith("#"):
                t = int(ins.op_str[1:], 16)
                if t in plt:
                    libm[plt[t]] += 1
                else:
                    j = bisect.bisect_right(addrs, t) - 1
                    if j >= 0 and addrs[j] == t:
                        tn = names[t]
                        if "Mathf$$" in tn or "System.Math$$" in tn or "MathF$$" in tn:
                            managed[tn] += 1
    print(f"methods scanned: {nmeth} (prefixes {prefixes})")
    print(f"fsqrt (exact, IEEE): {fsqrt}")
    print("fused multiply-add instructions:", dict(fused), f"in {len(fused_methods)} methods")
    for n, c in fused_methods.most_common(15):
        print(f"   {c:4d}  {n}")
    print("libm / imported calls:")
    for n, c in libm.most_common():
        print(f"   {c:5d}  {n}")
    print("managed Math/Mathf calls:")
    for n, c in managed.most_common(30):
        print(f"   {c:5d}  {n}")


if __name__ == "__main__":
    main()
