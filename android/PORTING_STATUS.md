# Android port status

## Verified baseline
- Upstream engine: `kruzeman/ReArrakis` (SDL2 frontend).
- Supported ROM: user-provided USA image, 1,048,576 bytes, SHA-256 `b1bbe73186e0902fa8b2db0f227bf306e3d6a80fe592f927d1aa9d60c0f335ba`.
- Upstream documents native Linux/macOS builds; Android packaging is not provided upstream.

## Android-specific work committed on branch `android-port`
- Added upstream ReArrakis and SDL repositories as submodules.
- Added `android/apply_touch_patch.py`, a guarded source transformer for the SDL frontend.
- Touch mapping: tap = left click; press-and-hold (450 ms+) = right click; drag = pointer movement.
- Disabled SDL's automatic touch-to-mouse synthesis in the patched frontend to avoid duplicate clicks.
- Added a GitHub Actions check to fetch the upstream game source and verify the touch bridge applies.

## Remaining work
- Run and pass the touch-patch CI check.
- Add SDL2 Android Gradle/NDK project integration and a landscape immersive activity.
- Generate translated game C source from the user's ROM and link it with SDL2 and YMFM.
- Build a debug APK and test launch, touch, sound, and gameplay on a real Android device.

No APK has been built or tested yet. The ROM is not committed to this repository.
