#!/usr/bin/env bash
# Determinism check: replay a recorded match and compare event streams.
# Usage: tools/replaycheck.sh <replay id | latest> [speed]
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")/.."
D=/sdcard/Android/data/com.dygame.fight/files
id="$1"
if [ "$id" = "latest" ]; then id=$(adb shell "ls -t $D/replays/ | head -1" | tr -d '\r' | sed 's/\.json$//'); fi
adb shell rm -f $D/offline_replaycheck.json
bash tools/lua.sh "local sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; if sc ~= 'MainScene' then BattleField.restart() end" >/dev/null
sleep 8
bash tools/lua.sh "OfflineServer.Replay.Check('$id'); print('started')" >/dev/null
sleep 22
bash tools/lua.sh "UnityEngine.Time.timeScale = ${2:-10}" >/dev/null
until adb shell "[ -f $D/offline_replaycheck.json ]" 2>/dev/null; do sleep 5; done
bash tools/lua.sh "UnityEngine.Time.timeScale = 1" >/dev/null
echo "replay $id"
adb shell cat $D/offline_replaycheck.json; echo
