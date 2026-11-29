"""Build the C# skeleton of the battle core from the ILSpy export of Il2CppDumper's DummyDll.

  python tools/port/make_skeleton.py [--force]

Input:  data/re/ilspy/ (ilspycmd -p of DummyDll/Assembly-CSharp.dll)
Output: port/BattleCore/<namespace dir>/<Type>.cs  -- fields, properties, signatures; bodies empty.
Every method keeps its address as `// RVA 0x...` so it can be matched with data/re/decomp/*.c.
Existing files are left alone (they may already be ported) unless --force.
"""
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "data", "re", "ilspy")
DST = os.path.join(ROOT, "port", "BattleCore")
DIRS = ["BattleManager", "BattleManager.Matrix2D", "MsgDef", "Priority_Queue"]
FILES = ["DicExtMethod.cs", os.path.join("NetworkLib", "MsgFormat.cs")]

DROP_ATTR = re.compile(r"^\s*\[(field: |Il2CppDummyDll\.)?(Token|FieldOffset|Attribute\w*|ProtoContract|ProtoMember|ProtoInclude|"
                       r"CompilerGenerated|DebuggerHidden|DebuggerBrowsable|DebuggerStepThrough|"
                       r"IteratorStateMachine|Extension|IsReadOnly|StructLayout)\b.*\]\s*$")
ADDR = re.compile(r'^(\s*)\[(?:Il2CppDummyDll\.)?Address\(RVA = "(0x[0-9A-F]+)".*\]\s*$')
OPTDEF = re.compile(r"\[Optional\]\[DefaultParameterValue\(([^)]*)\)\] ([\w.<>,\[\]]+) (\w+)")
OPT = re.compile(r"\[Optional\] ([\w.<>,\[\]]+) (\w+)")
EXPL = re.compile(r"^(\s*)private ([\w.<>,\[\]]+) (System_002E\w+)\(")   # explicit interface impl
BODY = re.compile(r"(\)|\b[gs]et)([ \t]*\n)(\t*)\{\n(?:\t*return (?:default|null);\n)?\t*\}")
ITER = re.compile(r"^(\s*)(private|public|internal)? ?(sealed )?class _003C\w+_003Ed__\d+")


def drop_iterators(lines):
    """Remove compiler-generated iterator classes (bodies are re-written as yield by the port)."""
    out, skip, depth = [], False, 0
    for line in lines:
        if not skip and ITER.match(line):
            skip, depth, opened = True, 0, False
        if skip:
            depth += line.count("{") - line.count("}")
            if "{" in line:
                opened = True
            if opened and depth <= 0:
                skip = False
            continue
        out.append(line)
    return out


def convert(text):
    out = []
    for line in text.splitlines():
        if line.startswith("using Il2CppDummyDll;"):
            continue
        m = ADDR.match(line)
        if m:
            out.append(f"{m.group(1)}// RVA {m.group(2)}")
            continue
        if DROP_ATTR.match(line):
            continue
        line = OPTDEF.sub(lambda m: f"{m.group(2)} {m.group(3)} = ({m.group(2)})({m.group(1)})", line)
        line = EXPL.sub(lambda m: f"{m.group(1)}{m.group(2)} {m.group(3).replace('_002E', '.')}(", line)
        line = OPT.sub(lambda m: f"{m.group(1)} {m.group(2)} = default", line)
        out.append(line)
    text = "\n".join(drop_iterators(out)) + "\n"
    # empty / default bodies -> throw (keeps out-params and generic returns compiling until ported)
    def body(m):
        ind = m.group(3)
        return f"{m.group(1)}{m.group(2)}{ind}{{\n{ind}\tthrow null;\n{ind}}}"
    text = BODY.sub(body, text)
    text = fill_events(text)
    return text.replace("return (T)null;", "throw null;").replace("return (TValue)null;", "throw null;")


EVENT = re.compile(r"^\s*(?:public|private|protected|internal)[\w ]* event (\S+) (\w+)\s*$")


def fill_events(text):
    """Field-like events: add/remove combine into the compiler's backing field m_<Name>."""
    lines = text.split("\n")
    cur = None
    for i, line in enumerate(lines):
        m = EVENT.match(line)
        if m:
            cur = (m.group(1), m.group(2))
            continue
        s = line.strip()
        if cur and s in ("add", "remove") and i + 2 < len(lines) and lines[i + 1].strip() == "{" and lines[i + 2].strip() == "}":
            ind = lines[i + 1][: len(lines[i + 1]) - len(lines[i + 1].lstrip())]
            op = "Combine" if s == "add" else "Remove"
            lines[i + 1] = ind + "{\n" + ind + f"\tm_{cur[1]} = ({cur[0]})System.Delegate.{op}(m_{cur[1]}, value);"
        if s == "}" and line.startswith("\t}"):
            pass
    return "\n".join(lines)


CLASS = re.compile(r"^(?:public |internal |private |protected )*(?:abstract |sealed |static )*class (\w+)(?:<[^>]*>)?(?: : ([\w.]+))?", re.M)


def ctor_re(name):
    return re.compile(r"^(\t+(?:public|protected|internal|private) " + name + r")\(([^)]*)\)$", re.M)


def split_params(p):
    out, depth, cur = [], 0, ""
    for ch in p:
        if ch == "," and depth == 0:
            out.append(cur.strip()); cur = ""
            continue
        depth += ch in "<[" and 1 or ch in ">]" and -1 or 0
        cur += ch
    if cur.strip():
        out.append(cur.strip())
    return [" ".join(x.split(" = ")[0].split()[:-1]) for x in out]


# real base-constructor arguments, read from each derived .ctor's pseudo-C
BASE_ARGS = {
    "AIPlayer": "mygroup, enemyGroup, AIGold",
    "ClanTaskPlayer": "mygroup, enemyGroup, 3",
    "AddtionArrow": "bulletID", "BounceArrow": "bulletID", "BounceCure": "bulletID",
    "RangeHarm": "bulletID", "SoulLink": "bulletID", "TouchHurtArrow": "bulletID",
    "AttackMessage": "(FSMMessageType)0", "CastSkillMessage": "(FSMMessageType)1",
    "WaitMessage": "(FSMMessageType)2", "ChangeStateMessage": "(FSMMessageType)3",
    "ChangeSenseTargetMessage": "(FSMMessageType)4",
}


def fix_base_ctors(paths):
    """Derived constructors need `: base(...)` when the base has no parameterless constructor."""
    texts = {p: open(p, encoding="utf-8").read() for p in paths}
    ctors, bases, where = {}, {}, {}
    for p, t in texts.items():
        for m in CLASS.finditer(t):
            name, base = m.group(1), m.group(2)
            where[name] = p
            bases[name] = base.split(".")[-1] if base else None
            ctors[name] = [split_params(c.group(2)) for c in ctor_re(name).finditer(t)]
    for name, base in bases.items():
        if not base or base not in ctors or not ctors[base] or any(len(c) == 0 for c in ctors[base]):
            continue
        args = BASE_ARGS.get(name) or ", ".join(f"default({t})" for t in ctors[base][0])
        p = where[name]
        texts[p] = ctor_re(name).sub(lambda m: f"{m.group(1)}({m.group(2)}) : base({args})", texts[p])
    for p, t in texts.items():
        open(p, "w", encoding="utf-8", newline="\n").write(t)


def main():
    force = "--force" in sys.argv
    jobs = []
    for d in DIRS:
        for f in sorted(os.listdir(os.path.join(SRC, d))):
            if f.endswith(".cs"):
                jobs.append((os.path.join(SRC, d, f), os.path.join(DST, d, f)))
    for f in FILES:
        jobs.append((os.path.join(SRC, f), os.path.join(DST, "Misc", os.path.basename(f))))
    n = 0
    for src, dst in jobs:
        if os.path.exists(dst) and not force:
            continue
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        open(dst, "w", encoding="utf-8", newline="\n").write(convert(open(src, encoding="utf-8-sig").read()))
        n += 1
    if n:
        fix_base_ctors([dst for _, dst in jobs])
    print(f"wrote {n} of {len(jobs)} files under {DST}")


if __name__ == "__main__":
    main()
