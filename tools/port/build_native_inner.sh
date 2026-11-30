#!/usr/bin/env bash
# NativeAOT build of port/BattleNative. Runs on Linux x64 (the Docker image of build_native.sh, or CI).
#   build_native_inner.sh [rid ...]      rids: android (linux-bionic-arm64, default), linux-x64
# Env: NDK = Android NDK root (downloaded to $CACHE/android-ndk-r27d when unset), CACHE = cache dir,
#      OUT = output dir (default port/BattleNative/out). Output: $OUT/<rid>/libzjzbattle.so
set -euo pipefail
ROOT=$(cd "$(dirname "$0")/../.." && pwd)
CACHE=${CACHE:-$ROOT/tools/bin/native-cache}
OUT=${OUT:-$ROOT/port/BattleNative/out}
NDK_VER=r27d
RIDS=("$@"); [ ${#RIDS[@]} -eq 0 ] && RIDS=(android)
mkdir -p "$CACHE" "$OUT"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
export NUGET_PACKAGES=${NUGET_PACKAGES:-$CACHE/nuget}
PROJ=$ROOT/port/BattleNative/BattleNative.csproj
# obj/bin of a Windows build in the same tree confuse restore: build from a scratch copy of the sources
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
mkdir -p "$WORK/port"
for p in BattleCore BattleNative; do
  (cd "$ROOT/port" && tar --exclude=bin --exclude=obj --exclude=out -cf - "$p") | tar -xf - -C "$WORK/port"
done
PROJ=$WORK/port/BattleNative/BattleNative.csproj

for rid in "${RIDS[@]}"; do
  case $rid in
    android)
      if [ -z "${NDK:-}" ]; then
        NDK=$CACHE/android-ndk-$NDK_VER
        if [ ! -f "$NDK/.done" ]; then
          command -v unzip >/dev/null || { apt-get update -qq && apt-get install -y -qq unzip curl >/dev/null; }
          [ -f "$CACHE/ndk-$NDK_VER.zip" ] || curl -fL -s -o "$CACHE/ndk-$NDK_VER.zip" \
            "https://dl.google.com/android/repository/android-ndk-$NDK_VER-linux.zip"
          rm -rf "$NDK"; unzip -o -q "$CACHE/ndk-$NDK_VER.zip" -d "$CACHE" && touch "$NDK/.done"
        fi
      fi
      TC=$NDK/toolchains/llvm/prebuilt/linux-x86_64
      dotnet publish "$PROJ" -c Release -r linux-bionic-arm64 \
        -p:DisableUnsupportedError=true -p:PublishAotUsingRuntimePack=true \
        -p:CppCompilerAndLinker=$TC/bin/aarch64-linux-android21-clang \
        -p:ObjCopyName=$TC/bin/llvm-objcopy -p:SysRoot=$TC/sysroot \
        -o "$WORK/pub-android"
      mkdir -p "$OUT/android"
      cp "$WORK/pub-android/zjzbattle.so" "$OUT/android/libzjzbattle.so"
      "$TC/bin/llvm-readelf" -h -d "$OUT/android/libzjzbattle.so" | grep -E "Machine|NEEDED|SONAME" || true
      "$TC/bin/llvm-readelf" --dyn-syms -W "$OUT/android/libzjzbattle.so" | grep -oE " zjz_[a-z_]+" | sort | tr '\n' ' '; echo
      ;;
    linux-x64)
      command -v clang >/dev/null || { apt-get update -qq && apt-get install -y -qq clang zlib1g-dev >/dev/null; }
      dotnet publish "$PROJ" -c Release -r linux-x64 -o "$WORK/pub-x64"
      mkdir -p "$OUT/linux-x64"
      cp "$WORK/pub-x64/zjzbattle.so" "$OUT/linux-x64/libzjzbattle.so"
      ;;
    *) echo "unknown rid $rid"; exit 2 ;;
  esac
  ls -l "$OUT/$( [ "$rid" = android ] && echo android || echo "$rid")/libzjzbattle.so"
done
