# Android build

This is the initial Android application shell for the SDL2-based ReArrakis port.

## Build locally
Requirements: Android SDK, Android NDK, JDK 17, Gradle 8.7+, Python 3, and the SDL2/ReArrakis submodules.

```sh
git submodule update --init --recursive
android/build_android.sh /path/to/your/legally-obtained/Dune-USA.gen
```

The ROM is checked by the upstream build tool against the supported USA image profile. It is not stored in this repository. The generated C translation is produced locally in `build/dune.c` and linked into the app.

## Current state
- Gradle application module and SDLActivity source wiring added.
- Landscape fullscreen manifest added.
- NDK makefile links the translated game and YMFM audio backend with SDL2.
- Touch-to-mouse source patch is maintained in `android/apply_touch_patch.py`.

This shell is not yet a verified build. The Android native makefile, generated C linkage, touch patch, and actual APK still require compilation and device testing.


The native smoke workflow is configured to compile a minimal SDL Android activity before the full game ROM is integrated.

Android CI now installs the Android 35 platform, build tools, and NDK explicitly for the SDL smoke build.

CI uses the system Gradle installation; the unused SDL template wrapper is not executed.
