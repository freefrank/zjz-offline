#!/usr/bin/env bash
# Mirror every known hotfix set. Run from repo root.
set -u
cd "$(dirname "$0")/.."
# (first run finished)
run() { echo "=== $*"; python -u tools/cdn_backup.py "$@" 2>&1 | grep -E "^(http|[0-9]+ files|finished|.*FAIL)"; }
run - filesNew64 android
run - files windows
run - files android
run - filesNew android
run - files ios
run 1.0.0.24042801 filesNew64 android foreign.xxxy.dayukeji.com
run 1.0.0.24042801 files windows foreign.xxxy.dayukeji.com
run 1.0.0.24042801 files ios foreign.xxxy.dayukeji.com
echo ALL DONE
