# Mall Breakout

A top-down zombie survival game made in Unity. You fight your way through five stores in an overrun mall, then escape from the parking roof. The project was built to show modular, event-driven architecture as much as gameplay.

## Gameplay Loop
You start in the mall corridor, which works as a hub with a door into each store. Stores unlock one at a time. Inside a store you defeat the zombies, pick up the collectibles and open the chest, and then the exit unlocks and takes you back to the corridor with the next store open. Clearing the fifth store shows a victory screen with your kill and death totals, where you can start a fresh run, go back to the main menu or quit. Progress saves automatically between sessions.

## Controls
- Move: WASD or arrow keys
- Attack: left mouse button
- Dash: Q
- Heal: F
- Interact: E
- Pause: Escape

On phones and tablets, including mobile browsers, an on-screen joystick and Attack, Dash, Heal and Interact buttons replace the keyboard and mouse.

## Architecture Overview
Gameplay objects (player, enemies, interactables) never reference each other directly. They talk through interfaces when one object tells another to do something, and through events when something has happened. The managers (SaveManager, AudioManager, LevelManager) are singletons that listen to those events, so gameplay code doesn't call them directly. In-code comments and the Design Patterns section below have the details.

## Design Patterns
- **Singleton:** GameManager, SaveManager, AudioManager, LevelManager, LeaderboardService and ScreenFader.
- **Observer:** health changes, enemy defeats, item pickups and level completion each drive independent listeners (UI, audio, save stats). Enemies also raise `Damaged`, `Died` and `Attacked` events, which `EnemyFeedback` and `ZombieVoice` listen to, so hit effects and sounds live outside the enemy's own logic.
- **Strategy:** player abilities (`DashAbility`, `HealAbility`) are interchangeable `IAbility` implementations that `PlayerAbilities` finds automatically.
- **State:** enemy AI runs through `IdleState`, `ChaseState`, `AttackState` and `DefensiveState`, all implementing `IEnemyState`.

## Interfaces
`IDamageable`, `IInteractable`, `IAbility`, `IAttackable` and `ICollectable`. Each one is narrow and single-purpose (Interface Segregation), which keeps systems from depending on each other more than they need to.

## Save System
`SaveData` holds level progression, player stats, inventory and settings, and Newtonsoft.Json serializes it to JSON. On desktop the save is a file under `Application.persistentDataPath`. Browser builds store the same JSON in PlayerPrefs, which the browser keeps in IndexedDB, because a plain file there isn't reliably kept between visits. If the save can't be read, the game starts a new one instead of crashing. Starting a fresh run keeps your volume settings.

I chose JSON because it's readable while debugging, handles nested data cleanly and has good tooling. The save only covers progression. Enemy positions and player coordinates aren't stored, so dying or restarting reloads the level fresh.

## REST API
`LeaderboardService` uses jsonbin.io for a simple online leaderboard (player name, enemies defeated, deaths). Every request has explicit success and failure branches. When the network is down, the UI shows a clear message and gameplay carries on.

## Algorithms
- **Sorting:** insertion sort (`LeaderboardSorter`) ranks leaderboard entries by score, highest first. I wrote it by hand instead of using the built-in sort to show the implementation. Its O(n²) cost doesn't matter for a leaderboard this size.
- **Searching:** linear search (`NearestEnemyFinder`) finds the closest active enemy to a position. A spatial-partitioning structure would be wasted at this enemy count.
- **Navigation:** `ChaseState` heads straight for the player and steers around obstacles. When the direct path is blocked, it tests directions rotated away from it (25° steps, up to 130°) and takes the first clear one. It then keeps going around the same side for a moment, so zombies slide around shelves instead of jittering against them. Full pathfinding (NavMesh or A*) would be more than these single-room levels need.

## Visuals and Game Feel
- **Characters:** the player and all three zombie types have idle, walk and attack animations in all four directions, plus death animations (and hurt animations for the zombies), driven by `FacingAnimator`.
- **Levels:** each store is built from Tilemaps with collision on the walls. Characters and props sort by height on screen, so you can walk behind a shelf, and everything casts a soft blob shadow.
- **Lighting:** the stores use URP 2D lights on a dark base. Ceiling lights hum, stutter or die depending on their `LightFlicker` mode, fridges and screens glow in colours taken from their sprites, and the player carries a flashlight that turns to follow movement. The exit sign glows dim while the exit is locked and brightens when it opens. A post-processing volume adds vignette, bloom and film grain.
- **Camera:** a Cinemachine camera follows the player and stays inside each level's bounds. Doors fade the screen to black and back.
- **Combat feedback:** hits flash the target white through a small custom shader (`SpriteFlash`), knock zombies back, spray blood particles and leave fading blood decals (capped at 40 on screen). Heavy hits and kills shake the camera and briefly freeze time. When the player is hurt, the screen edges flash red, and at low health they pulse like a heartbeat.
- **Audio:** zombies groan at random while you're near them, with volume and stereo pan based on distance, and each type has its own pitch. Footsteps change with the floor: tile, wood in the clothing store and concrete on the roof.

## Unit Testing
9 EditMode NUnit tests cover damage calculation (including the floor at zero), inventory add and check, level unlock propagation, leaderboard sort order (including an empty list) and nearest-enemy search (including an empty list). Run them from `Window > General > Test Runner > EditMode > Run All`.

## Platform Support
- **Windows:** keyboard and mouse.
- **WebGL:** the same keyboard and mouse controls, with saves kept in browser storage. The Quit buttons are hidden, since a browser tab can't be closed by the game.
- **Mobile (Android and mobile browsers):** an on-screen joystick and action buttons through `MobileInputProvider` and `TouchActionButton`. `MobileControlsVisibility` checks `Application.isMobilePlatform` at runtime, so the touch controls only appear on phones and tablets, and taps on them are never read as mouse attacks.

## Enemies
Three zombie types, each tuned on its prefab in the Inspector:
- **Walker:** the baseline. 50 HP, slow, 10 damage per hit.
- **Runner:** fast and fragile. 25 HP, nearly twice the Walker's speed, light but rapid hits, and it spots you from further away.
- **Brute:** 120 HP, slow, 22 damage per heavy swing. It guards its spot and only chases once you get close.

Each level scene has a `LevelDifficulty` object that scales every enemy's health, damage, speed and detection range, so the same prefabs get tougher as you progress.

## Levels
| Level | Enemies | Difficulty (HP / damage / speed) |
|---|---|---|
| 1. Supermarket | 3 Walkers | x1.0 / x1.0 / x1.0 |
| 2. Food Court | 3 Walkers, 2 Runners | x1.1 / x1.0 / x1.0 |
| 3. Clothing Store | 3 Walkers, 2 Runners, 1 Brute | x1.2 / x1.1 / x1.05 |
| 4. Tech Store | 3 Walkers, 3 Runners, 2 Brutes | x1.35 / x1.2 / x1.1 |
| 5. Parking Lot | 4 Walkers, 3 Runners, 3 Brutes | x1.5 / x1.35 / x1.15 |

Each level also has Health Packs to pick up (+25 HP each) and chests to open, each holding a First Aid Kit that restores full health. The exit unlocks once every enemy, collectible and chest in the level is dealt with. `LevelObjectiveTracker` counts them from the scene, so the requirements stay right when a level's layout changes.

## Known Limitations
- Continue Game resumes at the start of the most recently unlocked level, not your exact position mid-level. This is by design, since world state isn't saved.
- The leaderboard key ships inside the game, as it does in any client-only leaderboard, so a determined player could read it and edit the scores. Stopping that needs a small server in between, which is out of scope here.

## Built With
Unity 6 (6000.4.7f1), Universal Render Pipeline (2D Renderer), Cinemachine 3, TextMeshPro and Newtonsoft.Json.

## Asset Sources
All assets are free.
- Environment tiles: [Kauzz Free Tiles](https://kauzz.itch.io/ft1). The licence forbids redistributing the raw sprite sheets, so the PNGs are left out of this repo. Their `.meta` files are included, which keeps the slicing and import settings. To open the project, download the pack and copy its PNGs into `Assets/_Project/Sprites/Kauzz/`.
- Zombies: "[LPC] Zombie" by Benjamin K. Smith, commissioned by castelonia, based on the male LPC base by Stephen Challener (Redshrike) and the thrust and shoot animations by Johannes Sjölund (wulax). CC-BY-SA 3.0 / GPL 3.0. https://opengameart.org/content/lpc-zombie
- Player: made with the [Universal LPC Spritesheet Character Generator](https://liberatedpixelcup.github.io/Universal-LPC-Spritesheet-Character-Generator/). Per-layer authors and licences are in `Assets/_Project/Sprites/LPC_Player/credits_LPC_Player.txt`.
- Floors: "[LPC] Floors" by bluecarrot16 and others, CC-BY-SA 4.0. https://opengameart.org/content/lpc-floors. Full author list in `Assets/_Project/Sprites/LPC_Tiles/CREDITS-floors.txt`.
- Walls: "[LPC] Walls" by bluecarrot16 and others, CC-BY-SA 3.0. https://opengameart.org/content/lpc-walls. Full author list in `Assets/_Project/Sprites/LPC_Tiles/CREDITS-walls.txt`.
- Clothing store props: "[LPC] Tailor" by bluecarrot16 and Stephen Challener (Redshrike), commissioned by Pierre Vigier (pvigier). CC-BY 3.0+ / GPL 3.0+. https://opengameart.org/content/lpc-tailor. Credits in `Assets/_Project/Sprites/LPC_Tailor/CREDITS-tailor.txt`.
- Signs, icons, blood effects and shadows: made for this project by Brian G (`Assets/_Project/Sprites/Props_Custom`, `FX_Custom` and `UI_Custom`).
- UI art and UI sounds: [Neon Circuit Pixel UI (free sample)](https://indietoolsmith.itch.io/neon-circuit-pixel-ui-free-sample) by IndieToolsmith, CC0.
- On-screen joystick skin: from a free virtual joystick pack on the Unity Asset Store (`Assets/VirtualJoystick/Skins`).
- Music: "Tension High Ambience" by gd_salman, via [Pixabay](https://pixabay.com/) (Pixabay Content License).
- Sound effects: Dragon Studio, floraphonic, freesound_community and yodguard, via [Pixabay](https://pixabay.com/) (Pixabay Content License). The zombie groans and death sounds were cut from Dragon Studio clips.
- Footsteps: "Different steps on wood, stone, leaves, gravel and mud" by TinyWorlds, CC0. https://opengameart.org/content/different-steps-on-wood-stone-leaves-gravel-and-mud
- Level title font: [Audiowide](https://fonts.google.com/specimen/Audiowide) by Astigmatic, SIL Open Font License 1.1 (`Assets/_Project/Fonts/Audiowide/OFL.txt`).
- Interface font: [Jersey 10](https://fonts.google.com/specimen/Jersey+10) by The Soft Type Project Authors, SIL Open Font License 1.1 (`Assets/_Project/Fonts/Jersey_10,Jersey_20/Jersey_10/OFL.txt`).
