# All That Glitters Is Gold

https://play.unity.com/en/games/a180924c-8078-4b01-b348-b460cdcef402/all-that-glitters-is-gold

A stylized fantasy endless runner built with Unity. Change lanes, jump, slide, collect gold, avoid dungeon hazards, and unlock new character skins while the game steadily accelerates.

Created by **Ianis Tutunaru** as a game-development portfolio project.

![Screenshot](https://github.com/iantutunaru/Peasants-Run/blob/main/Assets/Screenshots/1.png)

## Features

- Three-lane endless-runner movement
- Desktop and touch controls
- Procedurally selected modular dungeon chunks
- Object pooling for reusable level sections and pickups
- Safe-lane filtering to keep generated chunk sequences traversable
- Increasing run speed with damage-based slowdown
- Coins, health potions, obstacles, invincibility, and health feedback
- Persistent high score, currency, audio settings, and equipped skin
- Four data-driven character skins: Peasant, Skeleton, Knight, and King
- Pause, game-over, audio-options, controls, credits, and skin-shop interfaces
- Camera impulse, animation, audio, particles, and speed feedback
- Responsive safe-area UI for different screen shapes

## Controls

| Action | Desktop | Touch |
|---|---|---|
| Move left or right | `A` / `D` or arrow keys | Swipe left or right |
| Jump | `Space` | Swipe up |
| Slide | `C` | Swipe down |
| Pause or resume | `Escape` | Tap the pause button |

Menus also support keyboard and gamepad navigation through Unity's Input System.

## Gameplay

The player runs through an endless dungeon assembled from reusable chunk prefabs. Each chunk declares which lanes remain open, allowing the level generator to select compatible successors and preserve a reachable route.

The run becomes faster over time. Colliding with an obstacle removes health, temporarily slows the run, and grants a short period of invincibility. Coins increase the current score, while health potions restore lost health.

At the end of a run, the score is recorded as the last score, compared with the best score, and added to the player's persistent currency balance. Currency can be spent on character skins from the game-over screen.

## Architecture

The project uses scene-owned services, explicit serialized references, and C# events rather than global singleton access.

| System | Responsibility |
|---|---|
| `GameFlowManager` | Owns Playing, Paused, Dying, and GameOver states and coordinates scene transitions |
| `LevelManager` | Creates per-prefab pools, selects compatible chunks, moves the level, and recycles passed chunks |
| `Chunk` | Defines connection points, forward length, available lanes, and reusable pickups |
| `RunSpeedController` | Handles acceleration, damage slowdown, and animation-speed scaling |
| `PlayerMovement` | Owns lane changes, jumping, sliding, collision shape changes, and movement animation |
| `PlayerInputController` | Validates gameplay state and forwards Input System actions to player movement |
| `SwipeGestureController` | Converts touch gestures into the same movement commands used by desktop input |
| `PlayerHealth` | Owns health, damage, healing, invincibility, and related events |
| `PlayerDeathController` | Coordinates input shutdown, death animation, falling, and the transition to Game Over |
| `ScoreManager` | Owns the score for the current run |
| `PlayerProgress` | Persists currency, scores, unlocked skins, and the equipped skin using JSON and `PlayerPrefs` |
| `SkinDefinition` | Stores each skin's identity, price, icon, mesh, and materials as a `ScriptableObject` |
| UI controllers | Present game state and forward menu commands without owning gameplay state |
| Audio controllers | Manage mixer volumes, saved preferences, UI audio, gameplay SFX, and state-based snapshots |
| Feedback controllers | React to player and speed events with camera, animation, particle, and visual feedback |

## Technical Highlights

- Chunk pooling uses Unity's `ObjectPool<T>`
- Lane compatibility uses a flagged `LaneMask`
- Gameplay communication uses focused C# events
- Character content is configured through `ScriptableObject` assets
- Audio is routed through an `AudioMixer` with gameplay, pause, game-over, and menu snapshots
- UI navigation explicitly selects suitable controls when panels open
- Safe-area fitting responds to screen-size and device-safe-area changes

## Built With

- Unity `6000.5.5f1`
- C#
- Universal Render Pipeline `17.5.0`
- Unity Input System `1.19.0`
- Cinemachine `3.1.7`
- Unity UI and TextMeshPro
- Shader Graph `17.5.0`
- WebGL build target
- Linear color space

## Scenes

- `Assets/Scenes/00 - Main Menu.unity`
- `Assets/Scenes/01 - Infinite Run.unity`

The Main Menu scene contains the start screen, high score, audio settings, controls, credits, and persistent skin preview. The Infinite Run scene contains gameplay, HUD, pause menu, game-over flow, and skin shop.

## Opening the Project

1. Install Unity `6000.5.5f1` with WebGL Build Support.
2. Clone the repository and open its root folder through Unity Hub.
3. Allow Unity Package Manager to restore the dependencies from `Packages/manifest.json`.
4. Restore the licensed third-party content described below.
5. Open `Assets/Scenes/00 - Main Menu.unity`.
6. Enter Play Mode.

## Third-Party Content

Licensed third-party source assets are intentionally excluded from the repository through `.gitignore`. They are expected under:

`Assets/Imports/3rd Party/`

The production scenes use selected content from:

- POLYGON Dungeon by Synty Studios
- POLYGON Generic by Synty Studios
- POLYGON Mini Fantasy Characters by Synty Studios
- POLYGON Particle FX by Synty Studios
- Interface Fantasy Warrior HUD and Interface Core by Synty Studios
- Simple Sky assets by Synty Studios
- Fantasy Skybox FREE by Render Knight

A fresh clone can be used to review the first-party source code and architecture, but the licensed assets must be restored from legally obtained copies for the complete visual experience.

## Credits

**Game design, programming, and UI integration**  
Ianis Tutunaru

**Music**  
"Vanguard of the Eternal Storm" by Konten Kreator

**Sound-effect tools**

- jsfxr by Eric Fredricksen, based on sfxr by DrPetter
- ChipTone by Tom Vian / SFB Games

**Typography**  
Grenze by The Grenze Project Authors / Omnibus-Type, licensed under the SIL Open Font License 1.1

**Additional software**  
Unity UI Extensions, licensed under the BSD 3-Clause License

Third-party assets remain the property of their respective creators and are not redistributed in this repository.

## Project Status

Version `1.0.0`  
Portfolio release
