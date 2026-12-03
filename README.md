<p align="center">
  <a href="https://iantutunaru.itch.io/all-that-glitters-is-gold"><img src="docs/banner.png" width="100%" alt="The title All That Glitters Is Gold! beside a runner seen from behind on a stone path through a dark dungeon, with gold coins ahead. Play the game in your browser."></a>
</p>

# All That Glitters Is Gold!: a three-lane endless runner in Unity

Run through a dungeon that never ends. Change lanes, jump, slide and pick up the gold. The run gets
faster until you hit something. It is for one player, on a keyboard, a gamepad or a touch screen.

**[Play it in your browser](https://iantutunaru.itch.io/all-that-glitters-is-gold)** (on a computer or a phone,
nothing to install)

<p align="center">
  <a href="#what-is-in-it">What is in it</a> ·
  <a href="#how-the-code-is-built">How the code is built</a> ·
  <a href="#how-i-used-ai">How I used AI</a> ·
  <a href="#what-is-not-done">What is not done</a> ·
  <a href="#where-things-are">Where things are</a> ·
  <a href="#credits">Credits</a>
</p>

<p align="center">
  <b>36</b> scripts · <b>2,905</b> lines of C# · <b>17</b> tests · <b>21</b> days with commits · <b>20</b> AI chat sessions
</p>

<p align="center">
  <a href="https://iantutunaru.itch.io/all-that-glitters-is-gold"><img src="docs/gameplay.gif" width="216" alt="Six seconds of play. The runner changes lanes between stone pillars and picks up gold coins, and a potion gives back a heart. The coins go from 8 to 15. The picture links to the game."></a>
  <img src="docs/shot-1-run.png" width="216" alt="The runner sets off down the middle of the stone path, with lines of gold coins on both sides. All three hearts are full.">
  <img src="docs/shot-3-heal.png" width="216" alt="A potion heals the runner, who glows green, with coins ahead. Two of the three hearts are full and the coin count is 12.">
  <img src="docs/shot-6-menu.png" width="216" alt="The main menu: the title on a blue banner, the XP count, and the buttons Start, Audio Options, Controls and Credits.">
</p>

Ianis Tutunaru made it between 23 July and 26 August 2026, right after finishing a Unity course, as practice. I
designed the game, typed every line of the C# and built the scenes by hand. Codex, an AI coding agent, proposed
most of that code in chat and reviewed what I typed. [How I used AI](#how-i-used-ai) has the count. The art,
the animations, the sounds and the music come from asset packs and tools, named under [Credits](#credits).

## What is in it

- Three lanes. You change lanes, jump and slide.
- You have 3 hearts. A barrier costs 1, a full column or a rock costs 2. After a hit nothing can hurt you for
  5 seconds, and the run slows down.
- The run starts at half its top speed and reaches the top after about 38 seconds without a hit.
- Each coin is 1 point. When the run ends, its coins go into your purse, and the best run is kept.
- A potion gives back 1 heart.
- Four heroes: the Peasant is free, the Skeleton costs 200 coins, the Knight 400 and the King 800. You buy them
  on the Game Over screen.
- A main menu, a pause menu, three volume sliders, a controls page and credits.
- Coins, heroes, the best run and the volumes are saved in the browser.
- On a keyboard: A and D or the arrow keys to change lanes, Space to jump, C to slide, Esc to pause.
- On a gamepad: the left stick to change lanes, A or Cross to jump, B or Circle to slide, Start to pause.
- On a touch screen: swipe left or right, up to jump, down to slide.

## How the code is built

36 C# scripts with 2,905 lines, in 11 namespaces that match the folders under `Assets/Scripts`. 3 test files
with 275 lines are under `Assets/Tests`.

- `LevelManager` builds the track from a start chunk and 7 chunk prefabs. It keeps one `ObjectPool<Chunk>` for
  each prefab and 10 chunks in the scene, and it puts a chunk back into its pool once the player has passed it.
- Each `Chunk` says which lanes it leaves free, in a flags enum named `LaneMask`. The next chunk is drawn at
  random from those that share a free lane with the one before, so two chunks in a row always have an open lane
  in common.
- `GameFlowManager` holds four states: Playing, Paused, Dying and GameOver.
- The scripts talk through 10 C# events, for health, damage, healing, death, score, state, jump, landing, slide
  and saved progress. No class has a static `Instance`. References are serialized fields set in the
  Inspector, or they are handed over by the script that owns the object.
- Damage goes through an interface. An `Obstacle` asks what it hit for `IDamageable`, and `PlayerHealth`
  answers. `Obstacle` and `Pickup` are abstract classes, with `Barrier`, `CoinPickup` and `HealthPickup` as
  their subclasses.
- Each hero is a `SkinDefinition`, a `ScriptableObject` with an id, a name, a price, an icon, a mesh and
  materials.
- `PlayerProgress` saves the coins, the scores and the heroes as JSON in `PlayerPrefs`. `AudioManager` saves the
  three volumes there too.
- `SwipeGestureController` turns swipes into the same four calls as the keys.
- 17 Edit Mode tests: 7 for the game flow and 10 for the player's health. All 17 pass in Unity 6000.5.5f1, run
  in batch mode on 3 December 2026.

The first seven scripts are from before Codex: the chunk, the level manager, the obstacles, the pickups and the
player's movement, 566 lines at the commit
[899702f](https://github.com/iantutunaru/All-That-Glitters-Is-Gold/tree/899702f) of 4 August 2026.

## How I used AI

I gave the agent one rule: it suggests and I write. Codex is OpenAI's coding agent. I used its desktop app with
the model `gpt-5.6-sol`. It could read the open Unity project through Unity's editor bridge (MCP), and it
proposed code and editor steps in the chat. I typed the code, did the editor work and asked it to review the result. In
the first two weeks I asked ChatGPT in the same way, and of those chats I have no logs.

The numbers, counted with my own scripts from the Codex session files on my PC:

| | |
| --- | --- |
| Codex sessions | 20, on 13 days from 5 to 26 August 2026 |
| My messages | 218 |
| Commands Codex ran | 404 in the Unity editor, 10 of which changed something, and 94 in a shell, all of them reads |
| Longer lines of C# that were in a Codex message before I committed them | 609 of 888, or 69% |
| Longer lines from before the first Codex session | 118 of 888, or 13% |

How the 69% is counted: a longer line has 25 characters or more and is not a `using` line, an attribute or a
comment. For each one, a script compares the date of its commit with the first Codex message that holds the
same line. The count has two limits. The session files keep only Codex's last message of each turn, so it can miss
lines. And a line I had typed but not yet committed when Codex wrote it out counts as Codex's.

Besides code, Codex advised on editor steps, on lighting and render settings for the web build and on which
sound folders to import. It made none of the art, the sounds or the music.

Twice Codex changed the project without being asked: a script on 10 August and a menu scene on 21 August. I
stopped it both times. My message the second time was "You don't write the code, you only suggest what to do
and I write it". From 21 August my sessions open with "Don't write anything, only read". On 26 August Codex ran
the Edit Mode tests in the editor.

## What is not done

- **It stops getting harder.** The speed reaches its top after about 38 seconds. After that the chunks keep
  coming at random and nothing else changes.
- **The track is short on variety.** There are 7 chunks and 6 obstacles.
- **A potion is lost at full health.** Picking one up with 3 hearts uses it up for nothing.
- **A fresh clone does not run.** The scenes use 144 files from licensed packs that are not in this repo. See
  "Run it locally".
- **The tests cover two classes.** Nothing tests the track, the movement or the saving. One Play Mode test is
  in the repo and was not run for this page.
- **Safari on the iPhone was not tried.** The web version was checked in December 2026 on a PC and in Chrome on
  an iPhone 13.
- **No frame rate or loading time was measured.**
- **The input file is Unity's starter set.** It still holds actions the game does not use, such as Look, Attack
  and Sprint.

## Where things are

| Path | What it holds |
| --- | --- |
| `Assets/Scripts/` | the 36 scripts, one folder for each namespace; the largest are `Managers`, `Player` and `UI` |
| `Assets/Tests/` | the Edit Mode tests and one Play Mode test |
| `Assets/Prefabs/` | the 9 chunk prefabs, the 6 obstacles, the coin and the potion, the player and the UI |
| `Assets/Scenes/` | `00 - Main Menu` and `01 - Infinite Run` |
| `Assets/Data/Skins/` | the four heroes as `SkinDefinition` assets |
| `Assets/Input/` | the Input System actions |
| `Assets/Settings/` | the render pipeline assets for PC and for the web and phones |
| `Assets/Audio/` | the audio mixer |
| `Assets/Imports/` | TextMesh Pro's own files; the folder `3rd Party` with the licensed packs is not in the repo |
| `docs/` | the pictures on this page |

<details>
<summary><b>Run it locally</b></summary>

<br>

You need Unity 6000.5.5f1 with WebGL Build Support. The packages install themselves from
`Packages/manifest.json`.

A clone has all the code and both scenes. The scenes will miss their models, sounds and
animations, because the licensed packs are not in the repo. To see the game as it is, put your own copies of
the packs named under Credits into `Assets/Imports/3rd Party/`.

1. Clone the repo and add its folder in Unity Hub.
2. Open `Assets/Scenes/00 - Main Menu.unity`.
3. Press Play.

</details>

## Credits

- **Ianis Tutunaru:** the design, the C# as described above, the scenes and the UI's layout.
- **Code suggestions and review:** Codex by OpenAI, an AI coding agent.
- **Engine:** Unity 6000.5.5f1 with the Universal Render Pipeline, the Input System, Cinemachine and TextMesh
  Pro.
- **Dungeon, props, heroes, effects and UI:** [Synty Studios](https://syntystore.com), from the packs POLYGON
  Dungeon, POLYGON Generic, POLYGON Particle FX, POLYGON Mini Fantasy Characters, Interface Fantasy Warrior HUD
  and Interface Core.
- **Sky:** Fantasy Skybox FREE by Render Knight, from the Unity Asset Store.
- **Animations:** [Mixamo](https://www.mixamo.com) by Adobe.
- **Music:** "Vanguard of the Eternal Storm" by Konten Kreator, from
  [Pixabay](https://pixabay.com/music/adventure-vanguard-of-the-eternal-storm-464951/) under the Pixabay Content
  License.
- **Sounds:** the button, coin and potion sounds I made with jsfxr by Eric Fredricksen and ChipTone by Tom Vian.
  The voice, movement and Game Over sounds are from the packs Foley V3 Human Body and CS Video Game Phrases 1
  by Soundtrack Loops.
- **Font:** Grenze by Omnibus-Type, under the SIL Open Font License 1.1.
- **UI code inside the Synty pack:** Unity UI Extensions, under the BSD 3-Clause License.

All rights reserved, Ianis Tutunaru. The code and the game are here to read and play, not to reuse. Third-party
parts keep their own licences.
