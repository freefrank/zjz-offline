#!/usr/bin/env bash
# Run a Lua snippet inside the running game: tools/lua.sh 'print(UserData.basic_data.name)'
export MSYS_NO_PATHCONV=1
D=/sdcard/Android/data/com.dygame.fight/files
T=$(mktemp); printf '%s' "$1" > "$T"
adb shell rm -f $D/offline_cmd.out
adb push "$(cygpath -w "$T")" $D/offline_cmd.lua >/dev/null; rm -f "$T"
for i in $(seq 1 ${2:-10}); do sleep 1; adb shell "[ -f $D/offline_cmd.out ] && cat $D/offline_cmd.out" && exit 0; done
echo "(no output)"
