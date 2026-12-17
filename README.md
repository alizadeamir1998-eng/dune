# Dune II Touch — Unity Android prototype

An original, offline, touch-first RTS prototype built in Unity for Android. The project is inspired by the classic desert RTS format, but does not include Sega ROM data, original game code, copyrighted artwork, or music.

## Current prototype scope

- Landscape Android presentation.
- Procedurally drawn desert/isometric-style battlefield.
- Tap a unit, then tap a map location to move it.
- Select units by tapping them.
- Collect spice for credits.
- Spend credits to build a scout unit.
- Runtime-generated graphics; no external art assets required.

This is an early gameplay foundation, not a complete recreation of Dune II. Enemy AI, buildings, harvesting vehicles, combat, campaign missions, audio, save/load, pathfinding, and polished art are not implemented yet.

## Build an Android APK with GitHub Actions

The workflow is .github/workflows/unity-android.yml. It uses Unity 2022.3.62f1 and builds an ARM64 APK.

A valid Unity Personal or Pro license is required by the Unity editor in CI. Add the contents of your Unity license file as a GitHub Actions repository secret named UNITY_LICENSE:

1. Open the repository on GitHub.
2. Go to Settings → Secrets and variables → Actions.
3. Choose New repository secret.
4. Name it UNITY_LICENSE and paste the license file contents.
5. Open Actions → Unity Android APK → Run workflow (or push a change under UnityProject/).

The APK is uploaded as the workflow artifact Dune-II-Touch-Android.

## Project

Open the UnityProject folder with Unity 2022.3.62f1 or a compatible 2022.3 LTS editor. The CI build method generates the initial scene and compiles the Android APK.

## Important

The project does not package a commercial ROM or game assets. Any use of separately owned original game data must remain the user's responsibility and must not be redistributed by this repository.
