"""Disassemble IL2CPP methods (arm64) with call targets and literals resolved.

Usage: python tools/re/il2cpp_dis.py <libil2cpp.so> <script.json> <name-substring | 0xaddr> [...]
"""
import bisect
import json
import struct
import sys

from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs


def load(so_path, script_path):
    data = open(so_path, "rb").read()
    sj = json.load(open(script_path, encoding="utf-8"))
    methods = sorted((m["Address"], m["Name"]) for m in sj["ScriptMethod"])
    addrs = [a for a, _ in methods]
    names = {a: n for a, n in methods}
    syms = {}
    for s in sj.get("ScriptString", []):
        syms[s["Address"]] = '"' + s["Value"][:80] + '"'
    for s in sj.get("ScriptMetadata", []):
        syms[s["Address"]] = s["Name"]
    for s in sj.get("ScriptMetadataMethod", []):
        syms[s["Address"]] = "&" + s["Name"]
    # program headers: map vaddr -> file offset (PT_LOAD)
    phoff = struct.unpack_from("<Q", data, 0x20)[0]
    phentsize, phnum = struct.unpack_from("<HH", data, 0x36)
    loads = []
    for i in range(phnum):
        p = phoff + i * phentsize
        ptype, _, off, vaddr, _, filesz = struct.unpack_from("<IIQQQQ", data, p)
        if ptype == 1:
            loads.append((vaddr, off, filesz))
    # R_AARCH64_RELATIVE: GOT slots that point at metadata usages
    shoff = struct.unpack_from("<Q", data, 0x28)[0]
    shentsize, shnum = struct.unpack_from("<HH", data, 0x3a)
    for i in range(shnum):
        sh = struct.unpack_from("<IIQQQQIIQQ", data, shoff + i * shentsize)
        if sh[1] == 4:
            for j in range(0, sh[5], 24):
                r_off, r_info, r_add = struct.unpack_from("<QQq", data, sh[4] + j)
                if (r_info & 0xffffffff) == 1027 and r_add in syms and r_off not in syms:
                    syms[r_off] = syms[r_add]
    return data, addrs, names, syms, loads


def v2o(loads, va):
    for vaddr, off, sz in loads:
        if vaddr <= va < vaddr + sz:
            return va - vaddr + off
    return None


def dis(ctx, start, maxlen=4000):
    data, addrs, names, syms, loads = ctx
    i = bisect.bisect_right(addrs, start)
    end = addrs[i] if i < len(addrs) else start + maxlen
    end = min(end, start + maxlen)
    off = v2o(loads, start)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    adrp = {}
    print(f"== {names.get(start, hex(start))} @ {start:#x} ({end - start} bytes)")
    for ins in md.disasm(data[off: off + (end - start)], start):
        note = ""
        ops = ins.op_str
        if ins.mnemonic in ("bl", "b") and ops.startswith("#"):
            t = int(ops[1:], 16)
            j = bisect.bisect_right(addrs, t) - 1
            if j >= 0:
                note = names[addrs[j]] + ("" if addrs[j] == t else f"+{t - addrs[j]:#x}")
        if ins.mnemonic == "adrp":
            reg, imm = ops.split(", ")
            adrp[reg] = int(imm[1:], 16)
        elif ins.mnemonic in ("ldr", "add") and "#" in ops:
            parts = [p.strip() for p in ops.replace("[", "").replace("]", "").split(",")]
            if len(parts) >= 3 and parts[1] in adrp:
                try:
                    va = adrp[parts[1]] + int(parts[2].lstrip("#"), 16)
                    if va in syms:
                        note = syms[va]
                except ValueError:
                    pass
        print(f"  {ins.address:#x}: {ins.mnemonic:6} {ops}" + (f"    ; {note}" if note else ""))


def main():
    ctx = load(sys.argv[1], sys.argv[2])
    _, addrs, names, _, _ = ctx
    for q in sys.argv[3:]:
        if q.startswith("0x"):
            dis(ctx, int(q, 16))
            continue
        hits = [a for a in addrs if q in names[a]]
        for a in hits[:6]:
            dis(ctx, a)


if __name__ == "__main__":
    main()
