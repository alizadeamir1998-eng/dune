# Unity Android remake plan

## Direction
Move away from attempting to wrap the Sega Genesis ROM in an Android emulator. Build a separate Unity-based, offline Android RTS prototype with landscape layout and native touch input. Keep all original commercial ROM data and game assets out of the repository.

## Implemented foundation
- Unity 2022.3 LTS project structure.
- Runtime-generated desert battlefield.
- Unit selection and tap-to-move.
- Basic spice collection and credits.
- Basic scout-unit production.
- Android ARM64 build automation.
- GitHub Actions workflow for APK generation.

## Remaining work
- Confirm the first CI build using a valid Unity license secret.
- Test the APK on an Android phone and fix device-specific issues.
- Add proper grid pathfinding and collision/obstacle handling.
- Add harvesting units, refinery/buildings, combat, enemy AI, and missions.
- Add sound, settings, save/load, and performance profiling.
- Replace placeholder procedural shapes with original, licensed art and animation.

## Current status
The Unity project and initial gameplay scripts have been committed. No APK has yet been built or tested. The GitHub Actions workflow requires a valid Unity license file stored as the repository secret UNITY_LICENSE.
