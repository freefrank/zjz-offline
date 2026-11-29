"""Class-level reachability over the decompiled battle code (data/re/decomp/*.c).

A class reaches another when its pseudo-C mentions that class's C token (types, TypeInfo,
method names). Roots default to BattleManager.Battle. Prints reachable / unreachable classes
with method counts and pseudo-C size, and writes data/re/reach.json.
"""
import json, os, re, sys, collections
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
D = os.path.join(ROOT, "data", "re", "decomp")
roots = sys.argv[1:] or ["BattleManager.Battle"]
files = {f[:-2]: open(os.path.join(D, f), encoding="utf-8").read() for f in os.listdir(D) if f.endswith(".c")}
def token(cls):
    return re.sub(r"[^A-Za-z0-9]", "_", cls)
tok = {c: token(c) for c in files}
# longest tokens first so BattleManager_Actor does not swallow BattleManager_ActorFactory
order = sorted(files, key=lambda c: -len(tok[c]))
pat = re.compile(r"\b(" + "|".join(re.escape(tok[c]) for c in order) + r")(?=_|\b)")
back = {tok[c]: c for c in files}
refs = {}
for c, text in files.items():
    refs[c] = {back[m] for m in pat.findall(re.sub(r"[<>]", "_", text))} - {c}
seen, todo = set(), [r for r in roots if r in files]
while todo:
    c = todo.pop()
    if c in seen: continue
    seen.add(c); todo += list(refs[c] - seen)
def stats(c):
    t = files[c]; return t.count("// ==== "), len(t)
rows = sorted(((c,) + stats(c) for c in files), key=lambda r: -r[2])
reach = [r for r in rows if r[0] in seen]; dead = [r for r in rows if r[0] not in seen]
print(f"reachable {len(reach)} classes, {sum(r[1] for r in reach)} methods, {sum(r[2] for r in reach)//1024} KB")
print(f"unreachable {len(dead)} classes, {sum(r[1] for r in dead)} methods, {sum(r[2] for r in dead)//1024} KB")
for r in dead[:60]: print("   dead", r[1], r[2] // 1024, "KB", r[0])
json.dump({"reachable": sorted(seen), "unreachable": sorted(c for c in files if c not in seen),
           "refs": {c: sorted(v) for c, v in refs.items()}}, open(os.path.join(ROOT, "data", "re", "reach.json"), "w"), indent=0)
