#!/usr/bin/env bash
# Run N automated matches on the emulator and print results.
# Usage: tools/eval.sh N '<lua opts table>' [speed]
#   e.g. tools/eval.sh 6 '{cfg=40007, controller="native", aiGold=3, selfBot=3}'
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")/.."
F=/sdcard/Android/data/com.dygame.fight/files/offline_eval.json
adb shell rm -f $F
bash tools/lua.sh "OfflineServer.Eval.Run($1, $2, ${3:-10}); print('started')" >/dev/null
while true; do
  sleep 15
  s=$(adb shell cat $F 2>/dev/null)
  echo "$s" | grep -q '"running":false' && break
done
echo "$s"
