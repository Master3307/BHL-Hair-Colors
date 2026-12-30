<h1 align="center">BHL Hair Colors</h1>

<p align="center">More hair, beards and colors for your character in <a href="https://store.steampowered.com/app/1122490">Battleheart Legacy</a>.</p>

<p align="center">
  <img src="screenshots/hair1.png" alt="The hero with other colors" width="220">
  <img src="screenshots/hair2.png" alt="The hero with other colors" width="220">
</p>

<h2>👀・What it does</h2>

The game's own character customizer offers more hairstyles and beards, and every one of them in all hair colors. You can switch off colors you don't want to scroll past.

<h2>📦・Install</h2>

**The easy way:** `Battleheart-Legacy-Mods.zip` from [the mod manager's releases](https://github.com/Master3307/BHL-Mod-Manager/releases) has an installer for Windows, Linux and Steam Deck, with this mod and all others from the family.

**By hand:** with [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (32-bit, `win_x86`) in the game folder, put `BHLHairColors.dll` and `BHLLibrary.dll` from [BHL Library](https://github.com/Master3307/BHL-Library) into `BepInEx/plugins`.

To remove the mod, use the mod manager or delete the file. Your saves keep working.

<h2>🧩・More</h2>

- **[All mods](https://github.com/Master3307/BHL-Mod-List)**: every mod for the game, with pictures of what they do
- **[Mod Manager](https://github.com/Master3307/BHL-Mod-Manager)**: install, update and set up mods inside the game
- **[Library](https://github.com/Master3307/BHL-Library)**: the shared engine behind the mods
- **[Modding guide](https://bhl-modding-guide.master3307.org)**: play with mods or make your own, step by step

<h2>🔨・Build</h2>

With the [.NET SDK](https://dotnet.microsoft.com/download) installed, and the folder of [BHL Library](https://github.com/Master3307/BHL-Library) next to this one:

```sh
dotnet build -c Release
```

You find the mod in `bin/Release/net35`.

<h2>❕・Credits</h2>

Battleheart Legacy is made by Mika Mobile. This is a fan mod, not made or supported by them, and it contains no game files. The mod is vibecoded with [Claude AI](https://claude.com/claude-code) and released under the [MIT License](LICENSE).
