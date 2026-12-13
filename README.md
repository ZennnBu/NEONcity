# NEON CITY
Unity 6 Android-first third-person open-world prototype with 1990s coastal-city nostalgia.

## Included prototype systems
1. Visible procedural player model (head, torso, arms and legs)
2. Character movement, sprint and jump
3. Third-person follow camera with obstruction handling
4. Mobile touch controls and keyboard fallback
5. Procedural city: boulevard, cross avenue, buildings, palms and ocean edge
6. Arcade car driving
7. Vehicle enter/exit with proximity check
8. HUD and local save for player position/cash

## Open and play
1. Open this repository as a Unity 6 project.
2. Wait for scripts to compile.
3. Choose **Neon City > Generate Playable Demo Scene** in the Editor menu.
4. Press Play. A clearly visible placeholder character is generated automatically.
5. Use WASD/Shift/Space/F/F5 in Editor. On Android, use the on-screen touch zones.

The scene is saved to `Assets/Scenes/NeonCity_Playable.unity`.

## Android
Install Android Build Support (SDK/NDK and OpenJDK) in Unity Hub, switch Build Settings to Android and build the enabled demo scene. Device touch layout and performance still require on-device testing.

This is a playable prototype foundation, not a finished open-world release. Final character/vehicle art, traffic AI, missions, audio, expanded districts and optimization remain future work.
