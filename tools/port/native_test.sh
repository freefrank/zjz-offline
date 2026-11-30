#!/usr/bin/env bash
# Build the linux-x64 libzjzbattle.so and replay phone oracles through it (Docker).
#   tools/port/native_test.sh [oracle dir] [config dir]
# Defaults: C:/Users/freefrank/tools/zjz-oracle or data/oracle, data/re/config.
set -euo pipefail
cd "$(dirname "$0")/../.."
export MSYS_NO_PATHCONV=1
ORACLE=${1:-${ZJZ_ORACLE:-data/oracle}}
CFG=${2:-data/re/config}
W() { (cd "$1" && (pwd -W 2>/dev/null || pwd)); }
VOL=${NATIVE_CACHE_VOLUME:-zjz-native-cache}
docker run --rm -v "$(W .):/work" -v "$(W "$ORACLE"):/oracle" -v "$(W "$CFG"):/cfg" -v "$VOL:/cache" -e CACHE=/cache \
  -w /work mcr.microsoft.com/dotnet/sdk:10.0 bash -c '
    set -e
    bash tools/port/build_native_inner.sh linux-x64 >/tmp/build.log 2>&1 || { tail -30 /tmp/build.log; exit 1; }
    command -v python3 >/dev/null || (apt-get update -qq && apt-get install -y -qq python3 >/dev/null 2>&1)
    python3 tools/port/native_replay.py port/BattleNative/out/linux-x64/libzjzbattle.so /oracle/2*.json --config /cfg --reset'
