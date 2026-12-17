[README.md](https://github.com/user-attachments/files/36483356/README.md)
# ASTEROID DEFENCE: KEYBOARD WARFARE

A Windows PC Unity project. Built for a fixed 16:9 desktop presentation (1920×1080), keyboard-only spatial firing, and a first-person cockpit view.

## Requirements
- Unity **2022.3 LTS** (2022.3.62f1 recommended).
- Windows 10/11, standard QWERTY keyboard.
- The Unity Input System package is included in `Packages/manifest.json`. The gameplay mapper has a legacy-input fallback.

## Open and generate
1. Extract the complete ZIP to a normal writable folder.
2. In Unity Hub choose **Add > Add project from disk** and select this folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
3. Allow Unity to resolve packages and compile scripts.
4. The Editor automation creates `MainMenu.unity` and `GameScene.unity` on first import. If needed, use **Asteroid Defence > Build Complete Game**.
5. Open `Assets/Scenes/MainMenu.unity` and press Play.

## Controls
- Press **any mapped physical keyboard key** to fire from its approximate physical location on the windshield.
- ESC pauses/resumes.
- The menu has Play, How to Play, Settings, and Quit.
- Shoot asteroids before they reach the cockpit. Small/medium/large targets take 1/2/4 hits and award 10/25/50 points.

The mapper uses staggered US QWERTY row positions (number row, QWERTY, ASDF, ZXCV, spacebar and practical punctuation/modifier keys). It maps normalized X (left→right) and Y (bottom→top) to a camera viewport ray. Nearby physical keys map to nearby firing points. Add or adjust entries in `KeyboardSpatialMapper.cs` to customize the layout. Input is polled per frame, so rapid and simultaneous presses are supported by the per-key scan.

## Replace the windshield background
1. Import any suitable image into `Assets/Art/Backgrounds/`.
2. Open `GameScene` after it has been generated.
3. Select **Space Background Controller** in the Hierarchy.
4. Drag your imported image into the **Background Texture** field on `SpaceBackgroundController`.
5. Adjust **Image Scale** if required. The image is a separate camera-facing quad behind the asteroid field; it does not affect cockpit geometry. The included `DefaultNebula.png` is loaded automatically from `Assets/Resources/` when no Inspector texture is assigned.

## Gameplay settings
- Projectile speed/damage: select **Distributed Keyboard Cannons** in the GameScene Hierarchy and edit `WeaponController`.
- Asteroid spawn interval and difficulty curve: edit `AsteroidSpawner` and `GameManager`.
- Background image, tint, and scale: edit `SpaceBackgroundController`.
- Resolution is intentionally configured for a fixed 1920×1080 16:9 Windows presentation.

## Build Windows executable
1. Open **File > Build Settings**.
2. Confirm MainMenu and GameScene are in Scenes In Build, with MainMenu first.
3. Select **PC, Mac & Linux Standalone**, target **Windows**, architecture **x86_64**.
4. Choose **Build** and select an output folder.

## Development report / validation status
Implemented: project structure, repeatable Editor scene builder, menu/gameplay scene setup, keyboard spatial mapper, firing, projectile collision, three asteroid durability/score tiers, health, survival score/kills, wave progression, pause/game-over overlay, replaceable background component, procedural cockpit frame and starfield.

Static validation: project files and script structure were generated and packaged. **Unity Editor is not available in this execution environment, so C# compilation, scene playtesting, and Windows executable build have not been run here.** Open in Unity 2022.3 LTS and inspect the Console after package resolution. The Editor builder will create the actual scenes on first import. The current implementation is a playable foundation; audio, advanced particle pooling, and detailed cockpit instrumentation are not yet included.

## Shooting / hit-registration update
- Asteroids now spawn on the same viewport lanes used by the physical keyboard key mapping, so the matching key fires directly along an asteroid's lane.
- Projectiles use a swept sphere cast each frame in addition to trigger callbacks, preventing fast bolts from tunnelling through small asteroids.
- Asteroid destruction awards the configured score and increments the kill counter.


## Updated keyboard-lane combat
- Each asteroid is assigned a physical QWERTY key lane when it spawns.
- It travels toward the camera along that exact lane.
- Press the matching key to launch a visible cyan energy bolt along the same ray.
- Projectile collision uses a swept relative-motion test, not just a single-frame overlap.
- Destroyed asteroids award their configured points and increment Kills.
- The asteroid reaches the ship based on camera distance, so angled keyboard lanes work too.

Use the Game view at 1920x1080 (16:9). Click the Game view once to give it keyboard focus.

- Every asteroid displays its required keyboard key above it; press that exact key.
- A matching hit destroys every asteroid tier in one shot and awards its score.
