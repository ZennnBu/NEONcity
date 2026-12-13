# NEONcity

**NEONcity is now a Godot-only project.** The previous Unity source and Unity build workflow have been removed.

## Engine
- Godot 4.5.2
- GDScript
- Android-first, 3D, GL Compatibility renderer
- Android ARM64 export preset

## Current prototype foundation
- Procedural coastal city blockout with roads, beach, ocean and hotel buildings
- Original player character placeholder
- Starter coupe placeholder with wheels
- Third-person camera follow
- On-screen touch controls for movement and basic driving
- HUD and speed display

## Open the project
Open the `Godot/` folder in Godot 4.5.2. The main scene is `res://scenes/main.tscn`.

## Android APK
GitHub Actions workflow: **NEONcity Godot Android APK**.

1. Open the **Actions** tab.
2. Select **NEONcity Godot Android APK**.
3. Tap **Run workflow** (or push a change under `Godot/`).
4. When the run completes, open it and download the `NEONcity-Android-APK` artifact.

The workflow downloads Godot 4.5.2 and its export templates, installs Android SDK components, exports a debug ARM64 APK, and uploads it as an artifact. No Unity license or Unity secrets are needed.

This is an early prototype foundation, not a finished open-world game. Vehicle physics, polished animation, missions, traffic AI, audio, and device testing still need development.
