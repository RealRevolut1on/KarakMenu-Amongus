![KarakMenu Banner](assets/Karakmenu%20Among%20Us%20Mod%20Banner.png)

<p align="center">
  <b>A custom Among Us mod menu with a GUI, deep game hooks and a built-in anticheat for all lobbies.</b>
</p>

<!-- omit in toc -->
# 🧭 Quick Navigation

- [📦 Download Versions](#-download-versions)
- [🔧 Installation Guide](#-installation-guide)
  - [🪟 Windows Setup](#-windows-setup)
  - [🐧 Linux / SteamOS](#-linux--steamos)
  - [🔄 Updating or uninstalling](#-updating-or-uninstalling)
- [🔥 Menu Features](#-menu-features)
- [🎮 Using the Menu](#-using-the-menu)
- [🛠️ Building From Source](#%EF%B8%8F-building-from-source)
- [💬 Troubleshooting & FAQ](#-troubleshooting--faq)
- [📜 Credits](#-credits)
- [🛡️ VirusTotal Scan](#virustotal-scan)
- [⚠️ Disclaimer](#%EF%B8%8F-disclaimer)

---

PLEASE STAR PLEASE PLSPLSPLS

# 📦 Download Versions

| KarakMenu Version | Among Us Version | Release |
|-------------------|------------------|---------|
| **v1.0.3-19.1** | **19.1** | [Download](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.3-19.1) |
| **v1.0.3-19** | **19** (`2026.9.29`) | [Download](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.3-19) |
| **v1.0.2-19** | **19** (`2026.9.29`) | [Download](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.2-19) |
| **v1.0.1-19** | **19** (`2026.9.29`) | [Download](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.1-19) |
| **v1.0.0-19** | **19** (`2026.9.29`) | [Download](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.0-19) |

Version naming: `v<mod>.<patch>-<Among Us version>`.

- `1` — KarakMenu generation. When the patch number reaches 10 it resets to `0` and this goes up by one.
- `.0` — patch level. Bumped for bug fixes and minor changes.
- `-19` — the Among Us build this release targets (19 = `2026.9.29`).

<a id="installation-guide"></a>
# 🔧 Installation Guide

**Steam, Epic Games, itch.io and Xbox / Microsoft Store all use the same x64 installation.**

Use a legitimate copy of Among Us and only use gameplay-changing features in private lobbies with informed, consenting players. Follow the [Among Us Mod Policy](https://www.innersloth.com/among-us-mod-policy/).

## 🪟 Windows Setup

### 1. Download the files

- Open [KarakMenu Releases](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases) and choose a release that matches your Among Us version.
- Download **`KarakMenu.dll`** (the filename may include the version number).
- If you don't already have BepInEx 6 IL2CPP x64, download the **x64 BepInEx ZIP** as well. For Among Us 19.1, you can get [BepInEx-x64.zip from v1.1.0-19.1](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/download/v1.1.0-19.1/BepInEx-x64.zip).

You don't need to download the source code.

### 2. Find your Among Us folder

Close the game before installing.

| Launcher | Where to find the game folder |
| --- | --- |
| Steam | Library → Right-click Among Us → Manage → Browse local files |
| Epic Games | Library → Three dots next to Among Us → Manage → Folder icon |
| itch.io | Library → Right-click Among Us → Manage → Open folder in Explorer |
| Xbox / Microsoft Store | Xbox app → Among Us → Manage → Files → Browse |

Open the folder containing **`Among Us.exe`**.

### 3. Install KarakMenu

1. Extract the BepInEx ZIP directly into your Among Us folder. Skip this step if you already have compatible BepInEx installed.
2. Rename your downloaded KarakMenu DLL to `KarakMenu.dll` if needed.
3. Put it in `BepInEx/plugins/` (create the folder if it doesn't exist). Replace the old KarakMenu DLL and remove any duplicate copies.

Your folder should look like this:

```text
Among Us/
├── Among Us.exe
├── winhttp.dll
└── BepInEx/
    └── plugins/
        └── KarakMenu.dll
```

Other game and BepInEx files are not shown.

### 4. Play!

Launch Among Us normally. The first launch may take a few minutes to initialize BepInEx. Press **Delete (Del)** to open or close the menu.

If the menu doesn't appear, see [Troubleshooting & FAQ](#-troubleshooting--faq).

## 🐧 Linux / SteamOS

1. Use Proton to run Among Us in Steam (Properties → Compatibility). Launch the game once, then close it.
2. On Steam Deck, switch to Desktop Mode. Follow the Windows installation steps above.
3. In Steam → Among Us → Properties → General → Launch Options, enter:

   ```sh
   WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
   ```

4. Launch the game and press **Delete**. On Steam Deck, map a controller button to Delete.

For other Wine-based launchers, see the [BepInEx Proton/Wine guide](https://docs.bepinex.dev/articles/advanced/proton_wine.html). Linux/SteamOS compatibility has not been confirmed by testing in the release notes.

## 🔄 Updating or uninstalling

- **Update:** Close the game, download the new compatible KarakMenu DLL and replace the old one in `BepInEx/plugins/`.
- **Uninstall KarakMenu:** Close the game and remove `KarakMenu.dll` from `BepInEx/plugins/`.
- **Remove BepInEx completely:** Back up your mods and settings, then remove the BepInEx/Doorstop files you added, including `winhttp.dll`, `doorstop_config.ini` and the `BepInEx` folder. Remove the Proton launch option if you added one.

# 🔥 Menu Features

- **Combat** — no-clip, invert controls, immortality, custom speed, teleport to cursor or to any player, vent teleporting and spam-teleport
- **Visuals** — see roles, ghosts, player info and lobby info; live kill-cooldown estimates; vent highlighting; tracers and minimap tracking by team; freecam, zoom-out and spectate
- **Roles** — kill reach, auto-kill, shapeshifter/phantom/tracker/engineer/scientist tweaks, task menu, role swapping
- **Players** — per-player rows with speed, shapeshift, disco, jail, kick and vote-kick actions
- **Ship** — sabotage control, door and vent tools, auto-report, spawn spore clouds, unlock vents
- **System** — search bar, game modes, passive unlocks, config editor, rebindable keys, console and memory tools
- **AC** — a full server-side style anticheat for your own lobby: RPC rate limiting, level and name checks, platform validation, ban lists and configurable punishments

For the complete, up-to-date list, see [FEATURES.md](FEATURES.md).

# 🎮 Using the Menu

- **DELETE** opens and closes the menu — rebind it in the game at `System --> Keyinds`
- The menu is split into categories on the left and tabs on the top of each category.
- Every toggle can be bound to a hotkey from the **Keybinds** tab, and the whole profile can be saved/loaded.
- **Passive** features stay on by default on purpose — turning them off is what usually causes disconnects and missing cosmetics.
- **AC** only ever acts on clients connected to **your** lobby. It is not a client-side shield.

# 🛠️ Building From Source

Requirements: .NET SDK 6.0 or newer and a copy of the game (for the reference assemblies).

```bash
git clone https://github.com/RealRevolut1on/KarakMenu-Amongus.git
cd KarakMenu-Amongus
dotnet build src/KarakMenu.csproj -c Debug
```

- The build output lands in `src/bin/Debug/net6.0/KarakMenu.dll`.
- Building with `-c Release` runs the obfuscation pipeline — don't ship that unless you know what you're doing.
- NuGet packages (`BepInEx.Unity.IL2CPP`, `AmongUs.GameLibs.Steam`) restore automatically.

# 💬 Troubleshooting & FAQ

Click to expand each topic:

<details>

<summary><h2>❗ The menu doesn't show up</h2></summary>

Check, in order:

1. **Is BepInEx working at all?** You should see a console window when the game starts. If not, BepInEx is not installed correctly (or your launcher is bypassing `winhttp.dll`).
2. **Is the DLL in the right place?** It must be `BepInEx\plugins\KarakMenu.dll`, not in `BepInEx\core` and not next to `Among Us.exe`.
3. **Check the console** for a red `KarakMenu` line at startup. A load error there usually means a version mismatch.
4. **Is another mod clashing?** Remove other plugins from `BepInEx\plugins` and try again.
5. **Keybind** — the default is `DELETE`. If you changed `GUI.Keybind`, that's the key you need.

</details>

<details>

<summary><h2>❗ My game version is newer than the supported one</h2></summary>

Among Us updates break IL2CPP offsets, so KarakMenu only supports the build listed in [📦 Download KarakMenu](https://github.com/RealRevolut1on/KarakMenu/releases). If the game updated, either:

- wait for a KarakMenu release for the new build, or:
- downgrade Among Us to a supported build.

Running a mismatched build usually starts fine and then misbehaves (dead buttons, broken tabs, odd crashes) instead of failing cleanly.

</details>

<details>

<summary><h2>👾 I found a bug or want a feature</h2></summary>

Open a new [GitHub issue](https://github.com/RealRevolut1on/KarakMenu-Amongus/issues/new) and include:

- your Among Us build (`2026.9.29`, etc.)
- your KarakMenu version
- the contents of the BepInEx console (or `BepInEx\LogOutput.log`)
- what you did and what happened

Reproducible steps get fixed; "it doesn't work" usually doesn't.

</details>

<details>

<summary><h2>👨‍💻 I want to contribute</h2></summary>

You'll want some C# and basic Unity knowledge — Among Us is a Unity IL2CPP game, and KarakMenu hooks it with BepInEx 6 and Harmony.

Useful resources:

- [BepInEx docs](https://docs.bepinex.dev) — plugin structure and IL2CPP chainloader
- [Harmony docs](https://harmony.pardeike.net) — the patching library used everywhere in `src\Patches`
- [sus.wiki / among-us-protocol](https://github.com/roobscoob/among-us-protocol) — the network protocol reference
- The game's own `dump.cs` (from an IL2CPP dumper) — the source of truth for every class and method signature

Fork the repo, make your changes in a branch, and open a pull request with a short description of what changed and why.

</details>

# 📜 Credits

- **[BepInEx](https://github.com/BepInEx/BepInEx)** — IL2CPP modding framework and runtime patching
- **[Harmony](https://github.com/pardeike/Harmony)** — method patching
- **[Reactor docs](https://docs.reactor.gg)** and the broader Among Us modding community — protocol notes, tooling and offsets
- **[sus.wiki](https://github.com/roobscoob/among-us-protocol)** — network protocol reference
- **[MalumMenu](https://github.com/scp222thj/MalumMenu)** — *KarakMenu* is built on top of this menu
- **[TenkaiMenu](https://github.com/fugodev/TenkaiMenu)** — Stole some stuff from them :)
- **[Hydra](https://github.com/MrDiamond64/Hydra)** — Also stole some stuff from them :)
- **Everyone who reported bugs, sent offsets and tested builds** — this menu is the result of that feedback loop

---

# 📄 License

KarakMenu is released under the **[PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0)** — the full text is in [LICENSE](LICENSE). In short: it is **source-available, not open source**, and it is free to use only for noncommercial purposes.

**Allowed, at no cost**

- Playing with it in private lobbies with friends, and recording or streaming it noncommercially
- Personal study, tinkering, research and testing
- Reading, modifying, rebuilding, and sharing the source or the compiled menu
- Use by charities, schools, public research, public safety or health, environmental, and government organizations

**Not allowed**

- Selling KarakMenu, its binaries, the source, or anything built from them
- Bundling it into a paid product or service, or into any commercial offering
- Distributing it behind a paywall, subscription, ad-gated download, or as a paid "premium" build
- Any use with an anticipated commercial application

**If you redistribute it** — original or modified — you must pass on the license (or its URL) together with this notice, so whoever receives it knows their rights:

> Required Notice: Copyright RealRevolut1on (https://github.com/RealRevolut1on/KarakMenu-Amongus)

The noncommercial restriction carries over to forks and new works, so a modified version cannot be relicensed commercially. Builds published before this change (up to and including `v1.0.3-19`) were released under GPL-3.0 and remain available under those terms.

---

<a id="virustotal-scan"></a>
## 🛡️ VirusTotal Scan

The standalone `KarakMenu.dll` published in [KarakMenu v1.0.3-19.1](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases/tag/v1.0.3-19.1) was scanned on VirusTotal. At the time of the screenshot, **0 out of 69 security vendors** flagged the file as malicious. The SHA-256 shown in the report matches the digest of the DLL attached to the GitHub release.

[![VirusTotal scan of KarakMenu v1.0.3-19.1 — 0/69 detections](assets/VirusTotal%20KarakMenu.dll-v1.0.3-19.1.png)](https://www.virustotal.com/gui/file/a2701c59833b322f1119c9e416a9bb1f650a72e6f41cb79e700b79b7004ead4e)

[View the full VirusTotal report](https://www.virustotal.com/gui/file/a2701c59833b322f1119c9e416a9bb1f650a72e6f41cb79e700b79b7004ead4e)

### File names and SHA-256 verification

The scan displays the original filename, `KarakMenu.dll`. Renaming it to a versioned filename such as `KarakMenu-v1.0.3-19.1.dll` does not change the file contents or its SHA-256 checksum. The checksum identifies the binary itself, regardless of its filename.

**SHA-256 (verified against the GitHub release asset):**

```text
a2701c59833b322f1119c9e416a9bb1f650a72e6f41cb79e700b79b7004ead4e
```

To verify your downloaded DLL on Windows, run the following command in PowerShell from the download folder (adjust the filename if necessary):

```powershell
Get-FileHash -Path ".\KarakMenu.dll" -Algorithm SHA256
```

The resulting hash should match the value above for this exact release binary.

> [!NOTE]
> This scan applies only to the matching v1.0.3-19.1 DLL, not to other releases or bundled ZIP files. VirusTotal results may change over time, and zero detections do not guarantee that a file is safe.

---

## ⚠️ Disclaimer & Responsible Use

**KarakMenu is an unofficial, community-made Among Us modification.**

This project is intended to help players organize, configure, and manage private Among Us events.

### Responsible Use

- Only use gameplay-changing features in lobbies where all participants have been informed and consent to their use.
- Do not use this mod to cheat, exploit, grief, harass, or intentionally disrupt other players' experiences.
- Do not use features to gain an unfair advantage in public matchmaking or interfere with unsuspecting players.
- Follow the official [Among Us Code of Conduct](https://www.innersloth.com/code-of-conduct/) and [Mod Policy](https://www.innersloth.com/among-us-mod-policy/).
- Any gameplay-changing functionality used on official servers must comply with Innersloth's mod registration requirements.

**Unofficial Project Notice**

This mod is not affiliated with Among Us or Innersloth LLC, and the content contained therein is not endorsed or otherwise sponsored by Innersloth LLC. Portions of the materials contained herein are property of Innersloth LLC. © Innersloth LLC.

Users are responsible for how they use this software. This disclaimer does not grant permission to violate Innersloth's policies or override any applicable rules.
