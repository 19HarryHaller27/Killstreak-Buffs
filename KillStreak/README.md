# Kill Streak

| | |
|-|-|
| **Mod id** | `killstreak` |
| **Version** | 0.1.6 (sync with `modinfo` / `KillStreakConstants` if you bump) |
| **Game** | Vintage Story 1.22.0+ |
| **.NET** | 10+ (`net10.0`) |

**Crimson momentum** — co-op **kill streaks** with **bloodlust** (tiered **walk / sprint** and **loot**). **Server-authoritative**; in multiplayer, **all clients** need the mod. SP / LAN / dedicated. See `modinfo.json` and in-repo docs.

## Build

- **`Directory.Build.props`** in this directory (or `-p:VintageStoryPath=...` / `VINTAGE_STORY_PATH`).
- `dotnet build KillStreak.csproj -c Release`

**`reflect_ds/reflect_ds.csproj`** is a small standalone helper (`OutputType=Exe`); it does not need the game DLL.

**Deploy** to project root + AppData `Mods\KillStreak\` per the `.csproj` unless you skip with the documented `NoDeploy` style property (see the project file comments if any).

## Layout

- `src/`, `assets/`, `modinfo.json`, `reflect_ds/` (optional dev tool), `build.ps1` if present

## License

[MIT](LICENSE)

**Author:** adams.
