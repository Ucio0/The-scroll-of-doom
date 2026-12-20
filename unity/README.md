# The Scroll of Doom: Unity port

A C# / Unity port of the browser game in the repository root (`index.html`, `js/`). The web version
is unchanged and still works on its own.

Made for **Unity 6.7 LTS, version 6000.7.1f1** (set in `ProjectSettings/ProjectVersion.txt`). Any Unity 6
editor should open it; Unity Hub offers to switch versions if yours differs.

## Open and play

1. In Unity Hub: **Add > Add project from disk** and pick this `unity` folder.
2. On first open, the project creates `Assets/ScrollOfDoom/Scenes/Main.unity`, opens it and adds it
   to the build settings (menu **Scroll of Doom > Create or Reset Main Scene** does the same).
3. Press **Play**. (Pressing Play in any other scene works too: the game bootstraps itself.)

If Unity asks whether to enable the new Input System backends, either answer works: the code
supports both the Input System package and the old Input Manager.

Controls are the same as the web version: mouse wheel, an upward swipe, Space / S / Down arrow, or
the Scroll button to scroll; A / D or the arrow keys (or tapping either half of the runner) to switch
lanes in the coin runner; 1, 2, ... (or clicking a meme) to pick which split-screen meme gets sent to
colleagues; the Clock out early button ends the work day right away; Esc closes the settings.

## What's in it

Everything from the web game: the intro cutscene, the meme feed with all 21 feed formats (tweet,
TikTok, group chat, Reddit, news clip, ...), battery / thumb pain / eye strain with blinking and the
spreadsheet work break, effects, colleagues and their hidden tastes, the upgrade shop (upgrades,
phones, platforms, meme regions, the old phone auto-scroller), the 3-lane coin runner, synthesized
sound with master / effects / music / ambience volume, and saving.

| Web | Unity |
| --- | --- |
| `js/game.js` | `Scripts/Core/Game.cs` (logic), `Scripts/UI/GameUI.cs` (layout and rendering) |
| `js/data.js` | `Scripts/Data/GameContent.Generated.cs` (generated) + `GameTypes.cs` |
| `js/art.js` scenes | `Resources/SodArt/*.bytes` (pre-rendered PNGs) |
| `js/art.js` formats | `Scripts/UI/MemeCard.cs` |
| `js/runner.js` | `Scripts/Runner/CoinRunner.cs` (UI mesh drawn every frame) |
| `js/audio.js` | `Scripts/Audio/SoundSynth.cs` (oscillators + filtered noise in `OnAudioFilterRead`) |
| intro in `index.html`/`style.css` | `Scripts/UI/IntroCutscene.cs` |
| `localStorage` | `PlayerPrefs` (menu **Scroll of Doom > Delete Save** resets it) |

The whole UI is built from code at runtime with uGUI, so there are no prefabs to keep in sync.
Images are stored as PNG bytes (`.bytes`) in `Resources` so they load without import settings and
the grayscale Nokla Brick versions can be made at runtime. Text uses the bundled DejaVu Sans font;
emoji are drawn as images because Unity's legacy text can't draw colour emoji.

## Changing content

Edit the web version's `js/data.js` / `js/art.js`, then from the repository root run:

```sh
node unity/Tools/generate-content.js   # memes, categories, phones, ... -> GameContent.Generated.cs
node unity/Tools/render-assets.js      # meme drawings + emoji -> Resources (needs Playwright + Chromium)
```

Uploaded memes (the repository's `memes/` folder) are copied to `Resources/SodMemes/` and listed in
`Scripts/Data/UserMemes.Generated.cs` by `node tools/build-memes.js`. PNG and JPG only.
