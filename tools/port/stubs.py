"""List members still `throw null;` in port/BattleCore and whether ported code refers to them.

  python tools/port/stubs.py [--write]     # --write: port/work/stubs.json (rva, file, member, referenced)
A stub counts as referenced when its member name appears in a ported (non-stub) body anywhere.
"""
import json, os, re, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CORE = os.path.join(ROOT, "port", "BattleCore")
stubs, text_all = [], []
for root, _, fs in os.walk(CORE):
    if os.sep + "bin" in root or os.sep + "obj" in root or os.sep + "Shims" in root:
        continue
    for f in fs:
        if not f.endswith(".cs"):
            continue
        p = os.path.join(root, f)
        rel = os.path.relpath(p, CORE).replace(os.sep, "/")
        lines = open(p, encoding="utf-8").read().split("\n")
        i = 0
        while i < len(lines):
            m = re.match(r"\s*// RVA 0x([0-9A-F]+)$", lines[i])
            if m:
                decl = lines[i + 1].strip()
                # body = next lines until matching brace
                j = i + 1
                while "{" not in lines[j]:
                    j += 1
                body = []
                depth = 0
                k = j
                while True:
                    depth += lines[k].count("{") - lines[k].count("}")
                    body.append(lines[k])
                    if depth == 0:
                        break
                    k += 1
                inner = "\n".join(body).strip("{} \n\t")
                if inner.strip() == "throw null;":
                    nm = re.search(r"(\w+)\s*\(", decl)
                    name = nm.group(1) if nm else decl.split()[-1]
                    if decl in ("get", "set"):
                        # property accessor: the property name is the nearest declaration above
                        q = i - 1
                        while q > 0 and (lines[q].strip() in ("{", "") or lines[q].strip().startswith("//")):
                            q -= 1
                        name = lines[q].strip().split()[-1]
                    stubs.append({"rva": "0x" + m.group(1), "cs": rel, "decl": decl, "name": name})
                else:
                    text_all.append(inner)
                i = k
            i += 1
big = "\n".join(text_all)
for s in stubs:
    s["referenced"] = re.search(r"\b" + re.escape(s["name"]) + r"\b", big) is not None
ref = [s for s in stubs if s["referenced"]]
print(f"{len(stubs)} stubs left, {len(ref)} referenced by ported code")
if "--write" in sys.argv:
    json.dump(stubs, open(os.path.join(ROOT, "port", "work", "stubs.json"), "w"), indent=0)
