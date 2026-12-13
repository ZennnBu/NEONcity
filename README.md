# NEON CITY
Unity 6 Android-first third-person open-world prototype with 1990s coastal-city nostalgia.

## Included prototype systems
1. Visible procedural player model (head, torso, arms and legs)
2. Character movement, sprint and jump
3. Third-person follow camera with collision avoidance
4. Touch-oriented mobile control zones and keyboard fallback
5. Procedural starter city: boulevard, cross avenue, buildings, palms and ocean edge
6. Arcade car controller
7. Vehicle enter/exit
8. HUD and local save for player position/cash

## Generate the playable scene
Open this folder in Unity 6. After scripts compile, choose **Neon City > Generate Playable Demo Scene** from the Editor menu, then press Play. Scene is saved at `Assets/Scenes/NeonCity_Playable.unity`.

## Controls
Desktop: WASD move/drive, Shift run, Space jump, F enter/exit, F5 save. Mobile: left touch zone moves; right-side touch zones trigger jump, enter, gas and brake. Drag on the right side to rotate camera.

## Android build
Install Android Build Support (SDK/NDK and OpenJDK) through Unity Hub, switch Build Settings to Android, and build the enabled demo scene. Test on device before release.

This is a playable prototype foundation, not a finished open-world game. Final character/vehicle art, traffic AI, missions, audio, expanded districts and device performance tuning remain future work.
