# ReplaySeed — Slay the Spire 2 Mod

Adds a **Replay** button to the Run History screen (Compendium → Run History).
Click it to instantly start a new run with the same **seed**, **character**, and **ascension level** as any past run.

No more manually copying seeds from the history screen into the New Game flow.

---

## Features

- One-click replay from any entry in Run History
- Matches the original run's seed, character class, act order, and ascension level exactly
- Warns with a confirmation dialog if an active run would be abandoned
- Button tooltip shows `seed | character | ascension` for quick verification

---

## Installation

1. Download `ReplaySeed.zip` from the [latest release](../../releases/latest)
2. Extract the contents into:
   `<Steam>/steamapps/common/Slay the Spire 2/mods/ReplaySeed/`
   (create the folder if it doesn't exist)
3. Launch the game — the mod loads automatically

---

## Usage

1. From the main menu, open **Compendium → Run History**
2. Browse to any past run using the left/right arrows
3. Click the red **Replay** button at the bottom-center of the screen
4. The game starts a new run with the same seed and settings

---

## Compatibility

- Tested on Slay the Spire 2 **v0.99.1**
- `"affects_gameplay": false` — does not alter gameplay logic
- No dependencies

---

## Building from Source

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
cd mods/ReplaySeed
dotnet build
```

The DLL and manifest are automatically copied to `mods/ReplaySeed/` on build.

> Do not run `dotnet publish` — this attempts a Godot export which requires the editor binary.

---

## Project Structure

This mod follows the structure of [ModTemplate-StS2](https://github.com/Alchyr/ModTemplate-StS2) by Alchyr.

```
ReplaySeed/
├── ReplaySeed.csproj           Build config (Godot.NET.Sdk 4.5.1, BepInEx publicizer)
├── ReplaySeed.json             Mod manifest
├── MainFile.cs                 Entry point — registers Harmony patches
├── Patches/
│   └── RunHistoryUiPatch.cs   Postfix on NRunHistory.DisplayRun — injects Replay button
└── RunStarter.cs               Calls NGame.StartNewSingleplayerRun with history data
```

Key game APIs used (found via reflection on `sts2.dll`):
- `NRunHistory.DisplayRun(RunHistory)` — patched to inject the button
- `NGame.Instance.StartNewSingleplayerRun(...)` — starts the seeded run
- `ModelDb.GetByIdOrNull<CharacterModel>(ModelId)` — looks up the character

---

## Credits

- Implementation plan: [Claude Opus 4.6](https://www.anthropic.com/claude)
- Code: [Claude Sonnet 4.6](https://www.anthropic.com/claude)
- Mod template reference: [ModTemplate-StS2](https://github.com/Alchyr/ModTemplate-StS2) by Alchyr
