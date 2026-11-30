#!/usr/bin/env bash
# Restart the game on the emulator and tap Start (like tools/deploy.sh, without pushing anything).
export MSYS_NO_PATHCONV=1
adb shell am force-stop com.dygame.fight
adb logcat -c
adb shell am start -n com.dygame.fight/.Dayu >/dev/null
for i in $(seq 1 40); do sleep 1; adb logcat -d -s Unity:V | grep -q "\[Offline\] installed" && break; done
sleep 4
adb shell input tap 1280 1160
sleep "${1:-10}"
adb logcat -d -v brief -s Unity:V | grep -E "\[Offline\] (installed|battle)|LuaException|attempt to" | cut -c1-300 | tail -5
