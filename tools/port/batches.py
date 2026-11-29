"""Split the battle-core translation into agent-sized batches.

  python tools/port/batches.py [--kb 110]

Scope: every method reachable from the client/Lua entry points (data/re/reach_methods.json), plus
all methods of compiler-generated helper classes (closures, iterators) and private methods of
reachable classes (clang often inlined them, so they may not look reachable).
Each batch is a set of RVAs; their pseudo-C comes from data/re/clean, their C# skeleton from
port/BattleCore. Writes port/work/batches.json and port/work/rva_index.json.
"""
import collections
import json
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RE = os.path.join(ROOT, "data", "re")
CLEAN = os.path.join(RE, "clean")
CORE = os.path.join(ROOT, "port", "BattleCore")
WORK = os.path.join(ROOT, "port", "work")
KB = int(sys.argv[sys.argv.index("--kb") + 1]) if "--kb" in sys.argv else 110


def parse_clean():
    out = {}                                   # rva -> (script name, file, text)
    for f in sorted(os.listdir(CLEAN)):
        text = open(os.path.join(CLEAN, f), encoding="utf-8").read()
        for part in text.split("// ==== ")[1:]:
            head, _, body = part.partition("\n")
            name, _, a = head.rpartition(" @ ")
            out[int(a, 16)] = (name, f, "// ==== " + part)
    return out


def skeleton_index():
    """rva -> (relative .cs path, line number of the `// RVA` comment, enclosing member line)."""
    idx = {}
    for root, _, fs in os.walk(CORE):
        if os.sep + "bin" in root or os.sep + "obj" in root:
            continue
        for f in fs:
            if not f.endswith(".cs"):
                continue
            p = os.path.join(root, f)
            rel = os.path.relpath(p, CORE).replace(os.sep, "/")
            lines = open(p, encoding="utf-8").read().split("\n")
            for i, line in enumerate(lines):
                m = re.match(r"\s*// RVA 0x([0-9A-F]+)$", line)
                if m:
                    sig = lines[i + 1].strip() if i + 1 < len(lines) else ""
                    idx[int(m.group(1), 16)] = (rel, i + 1, sig)
    return idx


def main():
    methods = parse_clean()
    reach = set(json.load(open(os.path.join(RE, "reach_methods.json")))["reachable"])
    idx = skeleton_index()
    by_name = collections.defaultdict(list)
    for a, (n, f, t) in methods.items():
        by_name[n].append(a)
    reach_cls = {n.split("$$")[0] for n in reach}
    sel = set()
    for a, (n, f, t) in methods.items():
        cls = n.split("$$")[0]
        outer = re.split(r"\.<", cls)[0]
        if n in reach:
            sel.add(a)
        elif ".<" in cls and outer in reach_cls:          # closure / iterator of a reachable class
            sel.add(a)
        elif cls in reach_cls and a in idx and idx[a][2].startswith("private"):
            sel.add(a)
    # methods with no `// RVA` slot in the skeleton: static constructors, generic instantiations,
    # some closure members. They go to the file of their (outer) type; delegate plumbing is dropped.
    types, delegates = {}, set()
    for root, _, fs in os.walk(CORE):
        if os.sep + "bin" in root or os.sep + "obj" in root:
            continue
        for f in fs:
            if f.endswith(".cs"):
                rel = os.path.relpath(os.path.join(root, f), CORE).replace(os.sep, "/")
                t = open(os.path.join(root, f), encoding="utf-8").read()
                for m in re.finditer(r"^(?:public |internal |private |protected )*(?:abstract |sealed |static )*"
                                     r"(?:class|struct) (\w+)", t, re.M):
                    types.setdefault(m.group(1), rel)
                for m in re.finditer(r"^\s*(?:public |internal |private |protected )*delegate [^(]*?(\w+)\(", t, re.M):
                    delegates.add(m.group(1))
                    types.setdefault(m.group(1), rel)
    unslotted = {}
    for a in sorted(sel):
        if a in idx:
            continue
        n = methods[a][0]
        cls, _, meth = n.partition("$$")
        short = re.split(r"\.<", cls)[0].split("<")[0].split(".")[-1]
        if short in delegates or meth in (".ctor", "Invoke", "BeginInvoke", "EndInvoke") and short.endswith(("Handler", "Hander")):
            continue
        if short in types:
            unslotted[a] = types[short]
    missing = sorted(a for a in sel if a not in idx and a not in unslotted)
    # group by skeleton file (one agent never edits a file another agent edits in the same round)
    per_file = collections.defaultdict(list)
    for a in sorted(sel):
        if a in idx:
            per_file[idx[a][0]].append(a)
        elif a in unslotted:
            per_file[unslotted[a]].append(a)
    size = {f: sum(len(methods[a][2]) for a in v) for f, v in per_file.items()}
    batches, cur, cur_kb = [], [], 0
    limit = KB * 1024
    for f in sorted(per_file, key=lambda f: -size[f]):
        rvas = per_file[f]
        if size[f] > limit:                           # big class: split by method, same file, own batches
            chunk, ck = [], 0
            for a in rvas:
                s = len(methods[a][2])
                if chunk and ck + s > limit:
                    batches.append([(f, chunk)])
                    chunk, ck = [], 0
                chunk.append(a)
                ck += s
            if chunk:
                batches.append([(f, chunk)])
            continue
        if cur and cur_kb + size[f] > limit:
            batches.append(cur)
            cur, cur_kb = [], 0
        cur.append((f, rvas))
        cur_kb += size[f]
    if cur:
        batches.append(cur)
    out = []
    for i, b in enumerate(batches):
        out.append({"id": f"b{i:02d}", "kb": sum(len(methods[a][2]) for _, rv in b for a in rv) // 1024,
                    "files": [{"cs": f, "rvas": [f"0x{a:X}" for a in rv],
                               "clean": sorted({methods[a][1] for a in rv})} for f, rv in b]})
    os.makedirs(WORK, exist_ok=True)
    json.dump(out, open(os.path.join(WORK, "batches.json"), "w"), indent=1)
    json.dump({f"0x{a:X}": {"cs": v[0], "line": v[1], "name": methods.get(a, ("?",))[0]} for a, v in idx.items()},
              open(os.path.join(WORK, "rva_index.json"), "w"), indent=0)
    tot = sum(b["kb"] for b in out)
    split = sorted({b["files"][0]["cs"] for b in out if len(b["files"]) == 1 and size[b["files"][0]["cs"]] > limit})
    print(f"{len(sel)} methods ({len(missing)} without skeleton slot), {tot} KB pseudo-C, {len(out)} batches; "
          f"split files: {split}")
    for b in out[:8]:
        print(" ", b["id"], b["kb"], "KB", [f["cs"] for f in b["files"]][:4])


if __name__ == "__main__":
    main()
