"""Merge translated method bodies back into the C# skeleton.

  python tools/port/merge.py port/work/out/b00.cs.txt [...]     # or no args: every port/work/out/*.cs.txt

Snippet format (one file per batch):

  //@@ 0xBFC738                      body of the member whose `// RVA 0xBFC738` comment is in the skeleton
  <statements, no outer braces>
  //@@ SIG BattleManager/Actor.cs | public T GetComponent<T>()
  <statements>                       body of the member whose declaration line equals the text after `|`
  //@@ NEW BattleManager/Battle.cs | Battle
  <member declarations>              appended inside type `Battle` (nested: Outer.Inner, ILSpy names)

Bodies replace whatever is between the member's braces. A body is applied only once; a later
snippet for the same slot wins (so a fix-up round can overwrite). Reports slots it could not find.
"""
import glob
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CORE = os.path.join(ROOT, "port", "BattleCore")
OUT = os.path.join(ROOT, "port", "work", "out")


def parse(path):
    items, cur, buf = [], None, []
    for line in open(path, encoding="utf-8").read().replace("\r", "").split("\n"):
        if line.startswith("//@@ "):
            if cur:
                items.append((cur, "\n".join(buf).strip("\n")))
            cur, buf = line[5:].strip(), []
        elif cur is not None:
            buf.append(line)
    if cur:
        items.append((cur, "\n".join(buf).strip("\n")))
    return items


def find_block(lines, start):
    """From line index `start`, find the first `{` and its matching `}` (line indices)."""
    i = start
    while i < len(lines) and "{" not in lines[i]:
        if lines[i].rstrip().endswith(";"):
            return None
        i += 1
    if i >= len(lines):
        return None
    depth, j = 0, i
    while j < len(lines):
        depth += lines[j].count("{") - lines[j].count("}")
        if depth == 0:
            return i, j
        j += 1
    return None


def indent_of(line):
    return line[: len(line) - len(line.lstrip("\t "))]


def set_body(lines, decl_idx, body):
    blk = find_block(lines, decl_idx)
    if not blk:
        return False
    o, c = blk
    ind = indent_of(lines[o]) if lines[o].strip() == "{" else indent_of(lines[decl_idx])
    inner = ind + "\t"
    body_lines = [(inner + b.strip("\n")) if b.strip() else "" for b in reindent(body)]
    if lines[o].strip() == "{" and lines[c].strip() == "}":
        lines[o + 1:c] = body_lines
    else:                                    # `{ ... }` on the declaration line: rebuild
        head = lines[o][: lines[o].index("{")].rstrip()
        new = ([head] if head.strip() else []) + [ind + "{"] + body_lines + [ind + "}"]
        lines[o:c + 1] = new
    return True


def reindent(body):
    """Strip the common leading indentation of a snippet body."""
    ls = body.split("\n")
    pads = [len(l) - len(l.lstrip("\t ")) for l in ls if l.strip()]
    cut = min(pads) if pads else 0
    out = []
    for l in ls:
        out.append(l[cut:] if len(l) >= cut else l.lstrip())
    return out


def find_type(lines, path):
    """Line index of the declaration of type `Outer.Inner` (ILSpy names)."""
    start = 0
    for part in path.split("."):
        pat = re.compile(r"^\s*(?:\[.*\]\s*)?(?:(?:public|internal|private|protected|abstract|sealed|static|partial)\s+)*"
                         r"(?:class|struct)\s+" + re.escape(part) + r"\b")
        for i in range(start, len(lines)):
            if pat.match(lines[i]):
                start = i
                break
        else:
            return None
    return start


def main():
    files = sys.argv[1:] or sorted(glob.glob(os.path.join(OUT, "*.cs.txt")))
    cache, rva_at = {}, {}
    for root, _, fs in os.walk(CORE):
        if os.sep + "bin" in root or os.sep + "obj" in root:
            continue
        for f in fs:
            if f.endswith(".cs"):
                p = os.path.join(root, f)
                rel = os.path.relpath(p, CORE).replace(os.sep, "/")
                for i, line in enumerate(open(p, encoding="utf-8").read().split("\n")):
                    m = re.match(r"\s*// RVA 0x([0-9A-F]+)$", line)
                    if m:
                        rva_at[m.group(1)] = rel

    def get(rel):
        if rel not in cache:
            cache[rel] = open(os.path.join(CORE, rel), encoding="utf-8").read().split("\n")
        return cache[rel]

    ok = bad = 0
    problems = []
    for path in files:
        for key, body in parse(path):
            try:
                if key.startswith("0x") or key.startswith("0X"):
                    rva = key[2:].upper()
                    rel = rva_at.get(rva)
                    if not rel:
                        raise KeyError(f"no slot for RVA {key}")
                    lines = get(rel)
                    idx = next(i for i, l in enumerate(lines) if l.strip() == f"// RVA 0x{rva}")
                    if not set_body(lines, idx + 1, body):
                        raise KeyError(f"no body after RVA {key}")
                elif key.startswith("SIG "):
                    rel, _, sig = key[4:].partition("|")
                    rel, sig = rel.strip(), sig.strip()
                    lines = get(rel)
                    idx = next((i for i, l in enumerate(lines) if l.strip() == sig), None)
                    if idx is None:
                        raise KeyError(f"no declaration '{sig}' in {rel}")
                    if not set_body(lines, idx, body):
                        raise KeyError(f"no body for '{sig}'")
                elif key.startswith("NEW "):
                    rel, _, tname = key[4:].partition("|")
                    rel, tname = rel.strip(), tname.strip()
                    lines = get(rel)
                    t = find_type(lines, tname)
                    if t is None:
                        raise KeyError(f"no type {tname} in {rel}")
                    # re-merging replaces the earlier copy of the same block (keyed by its first line)
                    first = next((b.strip() for b in body.split("\n") if b.strip()), "")
                    tag = f"// @@new {tname}: {first}"
                    if any(l.strip() == tag for l in lines):
                        s = next(i for i, l in enumerate(lines) if l.strip() == tag)
                        e = next(i for i in range(s, len(lines)) if lines[i].strip() == "// @@end")
                        del lines[s - 1 if s > 0 and not lines[s - 1].strip() else s:e + 1]
                        t = find_type(lines, tname)
                    o, c = find_block(lines, t)
                    ind = indent_of(lines[o]) + "\t"
                    add = ["", ind + tag] + [(ind + b) if b.strip() else "" for b in reindent(body)] + [ind + "// @@end"]
                    lines[c:c] = add
                else:
                    raise KeyError(f"unknown directive {key}")
                ok += 1
            except (KeyError, StopIteration, TypeError) as e:
                bad += 1
                problems.append(f"{os.path.basename(path)}: {e}")
    for rel, lines in cache.items():
        open(os.path.join(CORE, rel), "w", encoding="utf-8", newline="\n").write("\n".join(lines))
    print(f"merged {ok} snippets into {len(cache)} files, {bad} problems")
    for p in problems[:50]:
        print("  ", p)


if __name__ == "__main__":
    main()
