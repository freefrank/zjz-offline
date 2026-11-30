#!/usr/bin/env bash
# Regenerate the skeleton, merge every snippet (b*, r*, then slice and zfix so hand fixes win), build.
# Usage: tools/port/rebuild.sh [replay oracle.json ...]
set -e
cd "$(dirname "$0")/../.."
python tools/port/make_skeleton.py --force >/dev/null
python tools/port/merge.py $(ls port/work/out/b*.cs.txt port/work/out/r*.cs.txt port/work/out/f*.cs.txt port/work/out/g*.cs.txt 2>/dev/null) port/work/out/slice.cs.txt port/work/out/zfix.cs.txt $(ls port/work/out/zmove.cs.txt port/work/out/zai.cs.txt 2>/dev/null) | tail -3
dotnet build port/BattleCli -c Release 2>&1 | grep -E " error |个错误|error\(s\)" | sort -u | head -20
if [ "$1" = replay ]; then shift; dotnet port/BattleCli/bin/Release/net10.0/BattleCli.dll replay "$@"; fi
