# NEON CITY
Unity 6.3 Android-first third-person open-world prototype with original 1990s coastal-city nostalgia.

## Gameplay features
- Visible player with movement, sprint, jump and procedural walk animation
- Third-person follow camera and mobile touch controls
- Procedural coastal city, roads, buildings, palms and ocean
- Starter car with body, cabin, wheels, lights and arcade driving
- Enter/exit vehicle interaction
- Moving traffic cars and wandering pedestrian NPCs
- Cash pickups and reward wallet
- Checkpoint mission loop with cash rewards
- Day/night lighting and fog
- Mini-map radar for player and traffic
- Expanded street props: lamps, traffic signals and garage landmark
- Garage purchase: buy an additional coupe for $5,000 and enter it with F
- Patrol pursuit prototype: press H to toggle a non-combat patrol chase; get close to the patrol to end it
- Multiple nearby vehicles can now be entered and exited
- HUD and local save

## Generate playable scene
Open in Unity 6.3 (6000.3.28f1), wait for scripts to compile, then select **Neon City > Generate Playable Demo Scene** and press Play. The scene is saved at `Assets/Scenes/NeonCity_Playable.unity`.

Desktop: WASD, Shift, Space, F (enter/exit), F5 (save), B (buy garage coupe near garage), H (patrol demo). Android: left touch area to move; right-side touch zones for actions and driving.

Android builds require Android Build Support. GitHub Actions additionally requires Unity license secrets `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD`.

This is a playable prototype, not a finished commercial game. High-quality final assets, polished animations, story missions, audio and device optimization remain future work.
