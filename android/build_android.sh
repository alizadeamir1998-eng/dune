#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
ROM="${1:-}"
if [[ -z "$ROM" || ! -f "$ROM" ]]; then
  echo "Usage: android/build_android.sh /path/to/your/Dune-USA.gen" >&2
  exit 2
fi
cd "$ROOT"
git submodule update --init --recursive
python3 tools/build_dune.py "$ROM" --emit-only
cd android
gradle --no-daemon assembleDebug
echo "APK: android/app/build/outputs/apk/debug/app-debug.apk"
