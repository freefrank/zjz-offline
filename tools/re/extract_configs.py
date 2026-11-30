"""Extract the game's JSON configs (TextAssets in luaframework/config.unity3d) to data/re/config/.

  python -I tools/re/extract_configs.py

The client loads them by name through CustomHelper.ReadConfig("Task.json") etc. (Data/BattleData.lua).
Files are written as the original bytes (UTF-8, some with a BOM) under <name>.json. Needs UnityPy.
"""
import os
import sys

import UnityPy

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "device_baseline", "luaframework", "config.unity3d")
DST = os.path.join(ROOT, "data", "re", "config")


def main():
    os.makedirs(DST, exist_ok=True)
    env = UnityPy.load(SRC)
    n = 0
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        data = obj.read()
        script = data.m_Script
        raw = script.encode("utf-8", "surrogateescape") if isinstance(script, str) else bytes(script)
        name = data.m_Name if data.m_Name.endswith(".json") else data.m_Name + ".json"
        with open(os.path.join(DST, name), "wb") as f:
            f.write(raw)
        n += 1
    print(f"{n} configs -> {DST}")


if __name__ == "__main__":
    sys.exit(main())
