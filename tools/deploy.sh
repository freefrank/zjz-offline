#!/usr/bin/env bash
# Push offline mod Lua to the emulator, restart, auto-tap Start, dump Lua errors.
# Usage: tools/deploy.sh [wait_seconds]
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")/.."
R=/sdcard/Android/data/com.dygame.fight/files/luaframework/lua
adb push mods/offline/lua/. $R/ >/dev/null || exit 1
adb shell am force-stop com.dygame.fight
adb logcat -c
adb shell am start -n com.dygame.fight/.Dayu >/dev/null
# wait for the login screen
for i in $(seq 1 40); do
  sleep 1
  adb logcat -d -s Unity:V | grep -q "\[Offline\] installed" && break
done
sleep 4
adb shell input tap 1280 1160
sleep "${1:-12}"
adb logcat -d -v brief -s Unity:V | grep -E "\[Offline\]|LuaException|Lua error|failed:|attempt to" | grep -v Filename | cut -c1-360
adb exec-out screencap -p > "${SHOT:-/tmp/zjz_shot.png}"
