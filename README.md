# Mall Breakout

A top-down Unity survival game - clear a zombie-infested mall across five levels, built to demonstrate modular, event-driven software architecture as much as gameplay.

## Gameplay Loop
Enter a level → defeat enemies → collect items → open the chest → exit unlocks → progress to the next level. Progress saves automatically between sessions.

## Controls
- Move: WASD / Arrow keys (or on-screen joystick on mobile)
- Attack: Left mouse button (or Attack button on mobile)
- Abilities: Q (Dash), F (Heal)
- Interact: E (or Interact button on mobile)
- Pause: Escape

## Architecture Overview
Gameplay objects (Player, Enemies, Interactables) never reference each other directly — they communicate through interfaces (for commands) or events (for notifications). Managers (SaveManager, AudioManager, LevelManager) are Singletons that listen to events rather than being called directly by gameplay code. See in-code comments and the Design Patterns section below for specifics.

## Design Patterns
- **Singleton** — GameManager, SaveManager, AudioManager, LevelManager
- **Observer** — health changes, enemy defeated, item collected, level completed all drive independent listeners (UI, audio, save stats) with zero direct coupling
- **Strategy** — player abilities (`DashAbility`, `HealAbility`) are interchangeable `IAbility` implementations auto-detected by `PlayerAbilities`
- **State** — enemy AI (`IdleState`, `ChaseState`, `AttackState`, `DefensiveState`) via `IEnemyState`
- **Object Pooling** — `ObjectPool` / `EnemyPoolManager` for enemy reuse instead of repeated Instantiate/Destroy

## Interfaces
`IDamageable`, `IInteractable`, `IAbility`, `IAttackable`, `ICollectable` — each kept narrow and single-purpose (Interface Segregation), reducing dependencies between systems.

## Save System
`SaveData` (level progression, player stats, inventory, settings) is serialized to JSON via Newtonsoft.Json, stored at `Application.persistentDataPath`. JSON was chosen for human-readability during development, clean handling of nested data, and broad tooling support. Scope is intentionally limited to progression data — no world-state (enemy positions, player coordinates) is persisted; dying or restarting reloads the level fresh.

## REST API
`LeaderboardService` integrates jsonbin.io for a simple online leaderboard (player name, enemies defeated, deaths). Handles offline/failure cases gracefully — a failed request shows a clear UI message rather than blocking or crashing gameplay.

## Algorithms
- **Sorting** — insertion sort (`LeaderboardSorter`) ranks leaderboard entries by score descending. Chosen over built-in sort to demonstrate manual implementation; O(n²) cost is irrelevant at leaderboard-sized entry counts.
- **Searching** — linear search (`NearestEnemyFinder`) finds the closest active enemy to a position. A full spatial-partitioning structure would be unnecessary overhead at this enemy-count scale.
- **Navigation**: `ChaseState` seeks the player along a straight line and steers around obstacles. When the direct path is blocked, it tests directions rotated away from it (25° steps, up to 130°) and takes the first clear one. It then keeps going around the same side for a moment, so zombies slide around shelves instead of jittering against them. Full pathfinding (NavMesh/A*) would be more than these single-room levels need.

## Unit Testing
9 EditMode NUnit tests covering damage calculation (including floor-at-zero), inventory add/check, level unlock propagation, leaderboard sort correctness (including empty-list edge case), and nearest-enemy search (including empty-list edge case). Run via `Window > General > Test Runner > EditMode > Run All`.

## Platform Support
- Windows: keyboard/mouse input
- WebGL: same input scheme, tested for save persistence across sessions
- Android: on-screen virtual joystick + action buttons via `MobileInputProvider`, gated with `#if UNITY_ANDROID || UNITY_IOS` conditional compilation; `MobileControlsVisibility` hides these controls on non-touch platforms

## Enemies
Three zombie types, each tuned on its prefab in the Inspector:
- **Walker**: the baseline. 50 HP, slow, 10 damage per hit.
- **Runner**: fast and fragile. 25 HP, nearly twice the Walker's speed, light but rapid hits, and it spots you from further away.
- **Brute**: 120 HP, slow, 22 damage per heavy swing. It guards its spot and only chases once you get close.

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
- Continue Game resumes at the start of the most recently unlocked level, not exact mid-level position — by design, since world-state isn't persisted

## Asset Sources
- Environment tiles: [Kauzz Free Tiles](https://kauzz.itch.io/ft1). The license forbids redistributing the raw sprite sheets, so the PNGs are left out of this repo. Their `.meta` files are included, which keeps the slicing and import settings. To open the project, download the pack and copy its PNGs into `Assets/_Project/Sprites/Kauzz/`.
- Zombies: "[LPC] Zombie" by Benjamin K. Smith, commissioned by castelonia, based on the male LPC base by Stephen Challener (Redshrike) and the thrust and shoot animations by Johannes Sjölund (wulax). Licensed CC-BY-SA 3.0 / GPL 3.0. https://opengameart.org/content/lpc-zombie
- Player: made with the [Universal LPC Spritesheet Character Generator](https://liberatedpixelcup.github.io/Universal-LPC-Spritesheet-Character-Generator/). Per-layer authors and licenses are in `Assets/_Project/Sprites/LPC_Player/credits_LPC_Player.txt`.
- Floors: "[LPC] Floors" by bluecarrot16 and others, CC-BY-SA 4.0. https://opengameart.org/content/lpc-floors. Full author list in `Assets/_Project/Sprites/LPC_Tiles/CREDITS-floors.txt`.
- Walls: "[LPC] Walls" by bluecarrot16 and others, CC-BY-SA 3.0. https://opengameart.org/content/lpc-walls. Full author list in `Assets/_Project/Sprites/LPC_Tiles/CREDITS-walls.txt`.
- UI: [Neon Circuit Pixel UI (free sample)](https://indietoolsmith.itch.io/neon-circuit-pixel-ui-free-sample) by IndieToolsmith, CC0.
- Clothing store props: "[LPC] Tailor" by bluecarrot16 and Stephen Challener (Redshrike), commissioned by Pierre Vigier (pvigier). CC-BY 3.0+ / GPL 3.0+. https://opengameart.org/content/lpc-tailor. Credits in `Assets/_Project/Sprites/LPC_Tailor/CREDITS-tailor.txt`.
- Level title font: [Audiowide](https://fonts.google.com/specimen/Audiowide) by Astigmatic, SIL Open Font License 1.1 (`Assets/_Project/Fonts/Audiowide/OFL.txt`).
- itch.io
- Unity Asset Store