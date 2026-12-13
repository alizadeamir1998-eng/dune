#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
ROM="${1:-}"
if [[ -z "$ROM" || ! -f "$ROM" ]]; then
  echo "Usage: android/build_android.sh /path/to/your/Dune-USA.gen" >&2
  exit 2
fi
cd "$ROOT"
mkdir -p external
if [[ ! -d external/ReArrakis/.git ]]; then git clone --depth 1 https://github.com/kruzeman/ReArrakis.git external/ReArrakis; fi
if [[ ! -d external/SDL/.git ]]; then git clone --depth 1 --branch SDL2 https://github.com/libsdl-org/SDL.git external/SDL; fi
python3 tools/build_dune.py "$ROM" --emit-only
cp build/dune.c android/app/jni/src/dune.c
cp external/ReArrakis/genesis_recompiler/audio_ymfm.cpp android/app/jni/src/audio_ymfm.cpp
cp external/ReArrakis/genesis_recompiler/ymfm/*.cpp android/app/jni/src/
cd android
gradle --no-daemon assembleDebug
echo "APK: android/app/build/outputs/apk/debug/app-debug.apk"
