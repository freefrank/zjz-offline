"""Method-level reachability over the decompiled battle code.

Roots: every BattleManager method the client calls (data/re/extapi.txt), the methods the offline
Lua calls by reflection, plus static constructors of touched classes. Edges: direct calls by
C name, virtual calls by vtable slot name (to every override), delegate targets (MI_ labels).
Writes data/re/reach_methods.json: {"reachable": [script names], "byClass": {...}}.
"""
import collections
import json
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RE = os.path.join(ROOT, "data", "re")
D = os.path.join(RE, "decomp")
sj = json.load(open(os.path.join(RE, "dump", "script.json"), encoding="utf-8"))
cname = {}                                     # script name -> C name
for m in sj["ScriptMethod"]:
    s = m.get("Signature") or ""
    mm = re.match(r".*?([\w<>,]+) \(", s)
    if mm:
        cname[m["Name"]] = mm.group(1)
methods = {}                                   # script name -> pseudo-C
for f in os.listdir(D):
    text = open(os.path.join(D, f), encoding="utf-8").read()
    for part in text.split("// ==== ")[1:]:
        head, _, body = part.partition("\n")
        methods[head.rsplit(" @ ", 1)[0]] = body
by_c = collections.defaultdict(set)
for n in methods:
    if n in cname:
        by_c[cname[n]].add(n)
by_short = collections.defaultdict(set)        # short method name -> script names (virtual dispatch)
for n in methods:
    short = n.split("$$", 1)[1].split("<")[0] if "$$" in n else n
    by_short[short].add(n)
ident = re.compile(r"[A-Za-z_][\w<>,]*")
vslot = re.compile(r"\._(\d+)_(\w+)\.methodPtr")
VT = json.load(open(os.path.join(RE, "vtables.json")))
slot_names = collections.defaultdict(set)      # slot index -> method names at that slot in any battle class
for d in VT.values():
    for i, nm in d.items():
        if nm != "unknown":
            slot_names[int(i)].add(nm)
mi = re.compile(r"MI_Method_([\w<>,]+)")
mi_key = collections.defaultdict(set)          # "BattleManager_AIComponent_ToIdle" -> script names
for n in methods:
    mi_key[re.sub(r"[^A-Za-z0-9]", "_", n.replace("$$", ".").split("<")[0])].add(n)


def edges(n):
    body = methods[n]
    out = set()
    for t in set(ident.findall(body)):
        out |= by_c.get(t, set())
    for i, v in set(vslot.findall(body)):
        for nm in (slot_names[int(i)] if v == "unknown" else {v}):
            out |= by_short.get(nm, set())
    for x in set(mi.findall(body)):
        x = re.sub(r"[^A-Za-z0-9]", "_", x)
        for i in range(len(x), 0, -1):
            if (i == len(x) or x[i] == "_") and x[:i] in mi_key:
                out |= mi_key[x[:i]]
                break
    return out - {n}


roots = set()
for line in open(os.path.join(RE, "extapi.txt"), encoding="utf-8"):
    roots.add(line.split(" <- ")[0].strip())
LUA = {"Battle": ["Init", "Update", "UseSkill", "UpgradeStructure", "SellBuilding", "Prediction", "GetUnitCard",
                  "AddStructureWithID", "UpgradeSkill", "BuySkill", "GetPlayer", "GetCurrentRound", "get_Winner",
                  "get_SyncSystem", "get_RightGOW", "get_LeftGOW", "get_FrameCount", "get_BattleEnd", ".ctor"],
       "Player": ["ChangeMyGold", "get_MyGold", "get_CurrentRtnString", "get_GodID"],
       "AttriComponent": ["Get"]}
for c, ms in LUA.items():
    for m in ms:
        roots |= {n for n in methods if n.startswith(f"BattleManager.{c}$${m}")}
roots &= set(methods)
seen, todo = set(), list(roots)
while todo:
    n = todo.pop()
    if n in seen:
        continue
    seen.add(n)
    cctor = n.split("$$")[0] + "$$.cctor"
    if cctor in methods and cctor not in seen:
        todo.append(cctor)
    todo += list(edges(n) - seen)
by = collections.defaultdict(list)
for n in sorted(seen):
    by[n.split("$$")[0]].append(n)
size = sum(len(methods[n]) for n in seen)
print(f"roots {len(roots)}; reachable {len(seen)} of {len(methods)} methods in {len(by)} classes, "
      f"{size // 1024} KB pseudo-C")
allby = collections.Counter(n.split("$$")[0] for n in methods)
for c, ms in sorted(by.items(), key=lambda kv: -len(kv[1]))[:40]:
    print(f"  {len(ms):4d}/{allby[c]:<4d} {c}")
json.dump({"reachable": sorted(seen), "byClass": by}, open(os.path.join(RE, "reach_methods.json"), "w"), indent=0)
