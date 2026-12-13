# Android porting plan

Target: an offline Android APK for the verified Sega Genesis ROM, with landscape fullscreen presentation and touch controls.

## Work items
- Integrate the SDL2 frontend with the Android NDK and Gradle.
- Add Android activity, manifest, and landscape/fullscreen configuration.
- Translate touch input into the game's existing mouse and controller actions.
- Package the user-provided ROM at runtime; do not redistribute copyrighted game data.
- Build and test the APK on an Android device, including launch, input, audio, and save behavior.

## Current status
The ROM has been hash-verified against the upstream project's expected image. Android packaging and touch support are not yet implemented, and no APK has been built or tested.
