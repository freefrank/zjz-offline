"""Patch IL2CPP string literals in global-metadata.dat (v24) in place.

A replacement must not be longer than the original literal; the literal's
length field is updated, so shorter strings are fine.

Usage (library): patch(data: bytes, {old: new}) -> bytes
"""
import struct
import sys


def patch(data, replacements):
    buf = bytearray(data)
    sanity, version = struct.unpack_from("<Ii", buf, 0)
    if sanity != 0xFAB11BAF:
        raise ValueError("not a global-metadata.dat")
    lit_off, lit_size, data_off, data_size = struct.unpack_from("<iiii", buf, 8)
    count = lit_size // 8
    todo = {k.encode("utf-8"): v.encode("utf-8") for k, v in replacements.items()}
    done = set()
    for i in range(count):
        p = lit_off + i * 8
        length, index = struct.unpack_from("<Ii", buf, p)
        s = bytes(buf[data_off + index: data_off + index + length])
        if s in todo:
            new = todo[s]
            if len(new) > length:
                raise ValueError(f"replacement longer than original: {s!r}")
            buf[data_off + index: data_off + index + len(new)] = new
            struct.pack_into("<I", buf, p, len(new))
            done.add(s)
    missing = set(todo) - done
    if missing:
        raise ValueError(f"literals not found: {missing}")
    return bytes(buf)


if __name__ == "__main__":
    src, dst = sys.argv[1], sys.argv[2]
    pairs = dict(zip(sys.argv[3::2], sys.argv[4::2]))
    open(dst, "wb").write(patch(open(src, "rb").read(), pairs))
