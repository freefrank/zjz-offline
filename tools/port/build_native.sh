#!/usr/bin/env bash
# Build libzjzbattle.so (port/BattleNative, NativeAOT) in Docker from Windows/macOS/Linux.
#   tools/port/build_native.sh [android] [linux-x64]
# Output: port/BattleNative/out/android/libzjzbattle.so (arm64, goes into the APK), out/linux-x64/ (PC tests).
# NDK, NuGet packages and apt state live in the docker volume $NATIVE_CACHE_VOLUME (default zjz-native-cache).
set -euo pipefail
cd "$(dirname "$0")/../.."
export MSYS_NO_PATHCONV=1
VOL=${NATIVE_CACHE_VOLUME:-zjz-native-cache}
docker run --rm -v "$(pwd -W 2>/dev/null || pwd):/work" -v "$VOL:/cache" -e CACHE=/cache \
  -w /work mcr.microsoft.com/dotnet/sdk:10.0 bash /work/tools/port/build_native_inner.sh "$@"
