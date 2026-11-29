"""Strip IL2CPP runtime noise from Ghidra pseudo-C so it reads closer to the original C#.

  python tools/re/clean_c.py          # data/re/decomp/*.c -> data/re/clean/*.c

Removed: null-check throws, bounds-check throws, method-metadata init, static-ctor triggers,
`extraout_*` register shuffles, trailing MethodInfo arguments. Helpers get readable names.
Nothing semantic is removed: C# raises the same NullReference/IndexOutOfRange exceptions itself.
"""
import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "data", "re", "decomp")
DST = os.path.join(ROOT, "data", "re", "clean")

RENAME = {
    "thunk_FUN_00c7a020": "il2cpp_object_new",
    "rt_b68ee4": "il2cpp_throw_null_reference",
    "rt_b3faa0": "il2cpp_init_method_metadata",
    "rt_b4cf98": "il2cpp_run_class_cctor",
    "rt_b69c80": "il2cpp_new_index_out_of_range",
    "rt_b68e54": "il2cpp_raise",
    "rt_b38518": "il2cpp_interface_method",
    "rt_b78c34": "il2cpp_box",
    "rt_b812c4": "il2cpp_rgctx_method",
    "rt_b81248": "il2cpp_rgctx_class",
    "func_0x00c52b18": "il2cpp_delegate_invoke_helper",
}
NOISE = [
    re.compile(r"^\s*il2cpp_throw_null_reference\(.*\);$"),
    re.compile(r"^\s*il2cpp_init_method_metadata\(.*\);$"),
    re.compile(r"^\s*il2cpp_run_class_cctor\(.*\);$"),
    re.compile(r"^\s*bRam[0-9a-f]+ = 1;$"),
    re.compile(r"^\s*[\w.]+ = (\(\w+ \*\))?extraout_\w+;$"),
    re.compile(r"^\s*\w+ = il2cpp_new_index_out_of_range\(\);$"),
    re.compile(r"^\s*il2cpp_raise\(\w+,0,0\);$"),
]
IF_OPEN = re.compile(r"^(\s*)if \(")


def is_noise(line):
    return any(p.match(line) for p in NOISE)


def clean_body(lines):
    out, i = [], 0
    while i < len(lines):
        line = lines[i]
        m = IF_OPEN.match(line)
        if m:
            # gather the condition (may span lines while its parentheses are open) up to `{`.
            # A one-line `if (...) break;` must not swallow the next block.
            j, depth = i, 0
            while True:
                depth += lines[j].count("(") - lines[j].count(")")
                if depth <= 0 or j + 1 >= len(lines) or j - i >= 6:
                    break
                j += 1
            if depth <= 0 and lines[j].rstrip().endswith("{"):
                ind = m.group(1)
                k, body = j + 1, []
                while k < len(lines) and lines[k] != ind + "}":
                    body.append(lines[k])
                    k += 1
                if k < len(lines) and body and all(is_noise(b) or not b.strip() for b in body):
                    # drop `else` dangling? only when next line is not an else
                    nxt = lines[k + 1].strip() if k + 1 < len(lines) else ""
                    if not nxt.startswith("else"):
                        i = k + 1
                        continue
        if is_noise(line):
            i += 1
            continue
        out.append(line)
        i += 1
    return out


def clean(text):
    text = text.replace("\r", "")
    for a, b in RENAME.items():
        text = re.sub(r"\b" + re.escape(a) + r"\b", b, text)
    text = text.replace("/* WARNING: Unknown calling convention -- yet parameter storage is locked */\n", "")
    text = re.sub(r",\s*\(MethodInfo \*\)0x0\)", ")", text)
    text = re.sub(r"\(\s*\(MethodInfo \*\)0x0\)", "()", text)
    lines = text.split("\n")
    prev = None
    while prev != len(lines):          # nested noise blocks collapse over a few passes
        prev = len(lines)
        lines = clean_body(lines)
    text = "\n".join(lines)
    text = re.sub(r"\n{3,}", "\n\n", text)
    return text


def main():
    os.makedirs(DST, exist_ok=True)
    a = b = 0
    for f in sorted(os.listdir(SRC)):
        if not f.endswith(".c"):
            continue
        t = open(os.path.join(SRC, f), encoding="utf-8", newline="").read()
        c = clean(t)
        a += len(t)
        b += len(c)
        open(os.path.join(DST, f), "w", encoding="utf-8", newline="\n").write(c)
    print(f"{a // 1024} KB -> {b // 1024} KB")


if __name__ == "__main__":
    main()
