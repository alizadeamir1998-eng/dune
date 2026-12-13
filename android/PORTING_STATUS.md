# Android port status

## Verified baseline
- Upstream engine: `kruzeman/ReArrakis` (SDL2 frontend).
- Supported ROM: user-provided USA image, 1,048,576 bytes, SHA-256 `b1bbe73186e0902fa8b2db0f227bf306e3d6a80fe592f927d1aa9d60c0f335ba`.
- Upstream currently documents native Linux/macOS builds; Android packaging is not provided upstream.

## First Android-specific change
`patches/0001-sdl-touch-input.patch` adds a touchscreen-to-mouse bridge to the SDL frontend:
- tap = left click (select/confirm/place)
- press-and-hold (450 ms or more) = right click (order/cancel)
- drag = pointer movement, retaining existing map targeting and edge-scroll behavior

## Remaining work
- Apply the patch to the pinned upstream source and compile-check it.
- Add SDL2 Android Gradle/NDK project integration and a landscape immersive activity.
- Generate the translated game C source from the user's ROM and link it with SDL2 and the YMFM audio backend.
- Build a signed/debug APK and test launch, touch, sound, and gameplay on a real Android device.

No APK has been built or tested yet. The ROM is not committed to this repository.
