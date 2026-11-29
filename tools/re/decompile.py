"""Decompile IL2CPP battle methods with Ghidra headless (no auto-analysis).

  python -P tools/re/decompile.py prep                 # header + targets.json under data/re/ghidra
  python -P tools/re/decompile.py import               # create the Ghidra project, apply names/types
  python -P tools/re/decompile.py run [prefix ...]     # decompile methods by name prefix (default BattleManager.)
                                                       # -> data/re/decomp/<Class>.c

Needs GHIDRA (default C:/Users/freefrank/tools/ghidra_12.2_PUBLIC), data/re/libil2cpp.so and the
Il2CppDumper output in data/re/dump/. The project lives outside the repo (GHIDRA_PROJ).
"""
import bisect
import collections
import json
import os
import re
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from il2cpp_dis import load, v2o  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
RE = os.path.join(ROOT, "data", "re")
SO = os.path.join(RE, "libil2cpp.so")
DUMP = os.path.join(RE, "dump")
WORK = os.path.join(RE, "ghidra")
OUT = os.path.join(RE, "decomp")
GHIDRA = os.environ.get("GHIDRA", r"C:\Users\freefrank\tools\ghidra_12.2_PUBLIC")
PROJ = os.environ.get("GHIDRA_PROJ", r"C:\Users\freefrank\tools\ghidra-proj")
PROJ_NAME = "zjz"
BATTLE = "BattleManager."
EXTRA = ("MsgDef.", "Priority_Queue.", "DicExtMethod$$", "MsgFormat.")


def headless(*args):
    env = dict(os.environ, GHIDRA_HEADLESS_MAXMEM=os.environ.get("GHIDRA_HEADLESS_MAXMEM", "24G"))
    cmd = [os.path.join(GHIDRA, "support", "analyzeHeadless.bat"), PROJ, PROJ_NAME, *args,
           "-scriptPath", os.path.join(HERE, "ghidra"), "-max-cpu", "14"]
    print(" ".join(cmd), flush=True)
    subprocess.run(cmd, env=env, check=True)


def sanitize(s):
    return re.sub(r"\s+", "_", s)


def prep():
    os.makedirs(WORK, exist_ok=True)
    hdr = os.path.join(WORK, "il2cpp_ghidra.h")
    if not os.path.exists(hdr):
        text = open(os.path.join(DUMP, "il2cpp.h"), encoding="utf-8").read()
        text = re.sub(r": (\w+) {", r"{\n \1 super;", text)
        pre = ("typedef unsigned __int8 uint8_t;\ntypedef unsigned __int16 uint16_t;\n"
               "typedef unsigned __int32 uint32_t;\ntypedef unsigned __int64 uint64_t;\n"
               "typedef __int8 int8_t;\ntypedef __int16 int16_t;\ntypedef __int32 int32_t;\n"
               "typedef __int64 int64_t;\ntypedef __int64 intptr_t;\ntypedef __int64 uintptr_t;\n"
               "typedef unsigned __int64 size_t;\ntypedef _Bool bool;\n")
        open(hdr, "w", encoding="utf-8").write(pre + text)
    sj = json.load(open(os.path.join(DUMP, "script.json"), encoding="utf-8"))
    by_addr = {m["Address"]: m for m in sj["ScriptMethod"]}
    data, addrs, names, syms, loads = load(SO, os.path.join(DUMP, "script.json"))
    from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs
    sys.path.insert(0, HERE)
    from fp_audit import plt_symbols
    plt = plt_symbols(data)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    want = set()
    unnamed = collections.Counter()
    for k, a in enumerate(addrs):
        n = names[a]
        if not (n.startswith(BATTLE) or n.startswith(EXTRA)):
            continue
        want.add(a)
        end = addrs[k + 1] if k + 1 < len(addrs) else a + 4000
        if end - a > 200000:
            continue
        off = v2o(loads, a)
        for ins in md.disasm(data[off: off + (end - a)], a):
            if ins.mnemonic in ("bl", "b") and ins.op_str.startswith("#"):
                t = int(ins.op_str[1:], 16)
                if t in by_addr:
                    want.add(t)
                elif ins.mnemonic == "bl" and t not in plt:
                    unnamed[t] += 1
    funcs = []
    for a in sorted(want):
        m = by_addr[a]
        funcs.append({"a": a, "n": sanitize(m["Name"]), "s": m.get("Signature")})
    for a, n in plt.items():
        funcs.append({"a": a, "n": "plt_" + n, "s": None})
    # most-called unnamed helpers (il2cpp runtime): named rt_<addr> so the pseudo-C is greppable
    for a, c in unnamed.most_common(400):
        funcs.append({"a": a, "n": f"rt_{a:x}", "s": None})
    labels = []
    for s in sj["ScriptMetadata"]:
        labels.append({"a": s["Address"], "n": sanitize(s["Name"]), "t": s.get("Signature")})
    for s in sj["ScriptMetadataMethod"]:
        labels.append({"a": s["Address"], "n": "MI_" + sanitize(s["Name"]), "t": None})
    strings = {}
    for s in sj["ScriptString"]:
        labels.append({"a": s["Address"], "n": f"StrLit_{s['Address']:x}", "t": None})
        strings[f"{s['Address']:x}"] = s["Value"]
    json.dump({"functions": funcs, "labels": labels}, open(os.path.join(WORK, "targets.json"), "w"))
    json.dump(strings, open(os.path.join(WORK, "strings.json"), "w", encoding="utf-8"), ensure_ascii=False)
    print(f"targets: {len(funcs)} functions ({len(plt)} plt, {min(400, len(unnamed))} runtime helpers), "
          f"{len(labels)} labels")
    print("top unnamed helpers:", [(hex(a), c) for a, c in unnamed.most_common(12)])


def do_import():
    os.makedirs(PROJ, exist_ok=True)
    headless("-import", SO, "-noanalysis", "-overwrite",
             "-postScript", "Il2cppSetup.java", os.path.join(WORK, "il2cpp_ghidra.h"), os.path.join(WORK, "targets.json"))


def run(prefixes, only=None):
    sj = json.load(open(os.path.join(DUMP, "script.json"), encoding="utf-8"))
    sel = [m for m in sj["ScriptMethod"]
           if any(m["Name"].startswith(p) for p in prefixes) and (not only or m["Name"] in only)]
    alias = collections.defaultdict(list)          # shared generic code: one address, many names
    for m in sel:
        alias[m["Address"]].append(m["Name"])
    rv = os.path.join(WORK, "rvas.txt")
    open(rv, "w").write("\n".join(str(a) for a in alias) + "\n")
    jl = os.path.join(WORK, "decomp.jsonl")
    headless("-process", "libil2cpp.so", "-noanalysis", "-readOnly",
             "-postScript", "DecompileList.java", rv, jl)
    strings = json.load(open(os.path.join(WORK, "strings.json"), encoding="utf-8"))
    per = collections.defaultdict(list)
    seen = set()
    for line in open(jl, encoding="utf-8"):
        o = json.loads(line)
        if o["a"] in seen:
            continue
        seen.add(o["a"])
        c = (o.get("c") or f"/* decompile failed: {o.get('err')} */\n").replace("\r", "")
        c = re.sub(r"StrLit_([0-9a-f]+)", lambda m: "STR(" + json.dumps(strings.get(m.group(1), "?"), ensure_ascii=False) + ")", c)
        if o.get("fp"):
            c = c.rstrip("\n") + ("\n/* FP-ORDER: exact association of chained float + and * (the C text above may"
                                  " drop parentheses of a right operand). Follow this grouping:\n"
                                  + o["fp"].replace("*/", "* /") + "*/\n")
        names = alias.get(o["a"], [o["n"]])
        n = names[0]
        if len(names) > 1:
            c = "/* same code also serves: " + ", ".join(names[1:]) + " */\n" + c
        per[n.split("$$")[0]].append((o["a"], n, c))
    os.makedirs(OUT, exist_ok=True)
    for cls, items in per.items():
        fn = re.sub(r"[<>:\"/\\|?*, ]", "_", cls) + ".c"
        with open(os.path.join(OUT, fn), "w", encoding="utf-8", newline="\n") as f:
            for a, n, c in sorted(items):
                f.write(f"// ==== {n} @ 0x{a:x}\n{c}\n")
    print(f"wrote {sum(len(v) for v in per.values())} methods in {len(per)} classes to {OUT}")


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "prep"
    if cmd == "prep":
        prep()
    elif cmd == "import":
        do_import()
    elif cmd == "run":
        args = sys.argv[2:]
        only = None
        if args and args[0] == "--only":
            only = set(args[1].split(","))
            args = args[2:]
        run(args or [BATTLE], only)
