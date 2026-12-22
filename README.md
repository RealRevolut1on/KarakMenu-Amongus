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

> [!IMPORTANT]
> Ayy so this probably ain't gonna work on cracked versions, I didn't test it (just pay 'em $5). Use gameplay-changing features only in private lobbies with informed, consenting players and follow the [Among Us Mod Policy](https://www.innersloth.com/among-us-mod-policy/). Try not to be an idiot.

## 🪟 Windows Setup

### Step 1 — Download the correct release

1. Launch Among Us normally and check the game version on the main menu.
2. Open the [KarakMenu releases page](https://github.com/RealRevolut1on/KarakMenu-Amongus/releases) and select the release matching that version. Expand **Assets** if necessary.
3. Choose the appropriate download below.

| Download (under Assets) | Who should use it? |
| --- | --- |
| `BepInEx-x64-EverythingElse.zip` (older name: `BepInEx-1.0.0-x64-EverythingElse.zip`) | Fresh installation on a 64-bit game (typically Steam, Epic Games or Xbox/Microsoft Store). |
| `BepInEx-x86-Itch.zip` (older name: `BepInEx-1.0.0-x86-Itch.zip`) | Fresh installation on a 32-bit game (typically itch.io). |
| `KarakMenu-<version>.dll` or `KarakMenu.dll` | You already have a compatible BepInEx 6 IL2CPP installation and only need the mod or an update. |
| `KarakMenu-source.zip` / `Source code` | Developers only; not required to play. |

The bundled ZIPs are intended to contain both BepInEx and KarakMenu, so a separate BepInEx download should not be necessary. Release filenames may use either naming format shown above. If you download a versioned standalone DLL, rename it to `KarakMenu.dll` before placing it in the plugins folder; renaming alone does not change its SHA-256.

<details>
<summary><b>Not sure whether you need x86 or x64?</b></summary>

While Among Us is running, open Task Manager with **Ctrl + Shift + Esc**. In the **Details** tab, right-click a column heading, choose **Select columns**, and enable **Architecture** (called **Platform** on some Windows versions). Locate `Among Us.exe`:

- **32-bit / x86:** use the x86 ZIP.
- **64-bit / x64:** use the x64 ZIP.

Choose according to the game executable, not your Windows or CPU architecture. The storefront names in the ZIP filenames are only a guide. Close Among Us completely before continuing.

</details>

### Step 2 — Locate your game folder

Close Among Us before installing or updating any files.

| Launcher | How to open the installation folder |
| --- | --- |
| Steam | Library → right-click Among Us → Manage → Browse local files. |
| Epic Games | Library → three-dot menu beside Among Us → Manage → open the installation location (folder icon). |
| itch.io | Right-click Among Us in your library → Manage → Open folder in Explorer. Open `AmongUsItch/Itch` if needed. |
| Xbox / Microsoft Store | Xbox app → Among Us → Manage → Files → Browse. Open `Among Us/Content` if needed. |

The correct folder is the one containing **`Among Us.exe`**. Do not extract into a parent folder or a separate folder named after the ZIP.

### Step 3 — Install KarakMenu

**Option A: Fresh installation (recommended)**

1. Open the x86 or x64 ZIP you downloaded in Step 1.
2. Extract its contents directly into the game folder from Step 2. If the archive contains an outer folder, open it and copy the contents rather than the outer folder.
3. Check that `winhttp.dll` and the `BepInEx` folder are next to `Among Us.exe`.
4. Check that `KarakMenu.dll` is inside `BepInEx/plugins/`. If it is missing, download the standalone DLL from the **same release** and place it there (create `plugins` if needed).

**Option B: Existing compatible BepInEx 6 IL2CPP installation**

1. Back up your existing KarakMenu DLL and configuration outside the game folder.
2. Download `KarakMenu.dll` from the matching release.
3. Copy it into `BepInEx/plugins/`, replacing the old KarakMenu DLL if present. Do not leave duplicate copies in the plugins folder.

After installation, your folder should look like this (other game and loader files are omitted):

```text
Among Us/
├── Among Us.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx/
    ├── core/
    └── plugins/
        └── KarakMenu.dll
```

The configuration and log files are generated when BepInEx and KarakMenu run; they may not exist yet.

### Step 4 — Launch the game

1. Start Among Us through your usual launcher.
2. The first launch may take longer while BepInEx generates the IL2CPP interop assemblies. This is expected, especially after a game update.
3. Once the main menu appears, press **Delete (Del)** to open KarakMenu. Press it again to close the menu.
4. If the menu does not appear, check `BepInEx/LogOutput.log` for plugin loading errors and see the [troubleshooting section](#-troubleshooting--faq) below. A BepInEx console window may also appear depending on configuration.

### Step 5 — PLEASE STAR THE REPO PLEASE PLSPLSPLS

> [!NOTE]
> Epic Games is the launcher reported as tested in the v1.0.3-19.1 release notes. Other Windows launchers are expected to work but were not confirmed in those notes.

## 🐧 Linux / SteamOS

KarakMenu uses the Windows version of Among Us through Proton or Wine. This setup is not confirmed as tested in the v1.0.3-19.1 release notes.

### Steam / Steam Deck

1. In Steam, open Among Us → **Properties → Compatibility** and enable **Force the use of a specific Steam Play compatibility tool**. Select Proton.
2. Launch the unmodified game once to initialize its Proton environment, then close it.
3. On Steam Deck, switch to Desktop Mode to extract files. Open the game installation folder using **Manage → Browse local files**.
4. Follow the Windows download and extraction steps above, using the architecture of the Windows game executable. Steam installations typically use the x64 package.
5. In **Properties → General → Launch Options**, enter:

   ```sh
   WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
   ```

6. Start the game, allow BepInEx to finish initializing, and press **Delete**. On Steam Deck, use a physical keyboard or map a controller button to Delete through Steam Input.

### Other Wine-based launchers

Install the matching Windows package into the directory containing `Among Us.exe`. Configure the game-specific Wine prefix to load the native `winhttp` DLL before the builtin version using `winecfg` (Libraries tab). See the [official BepInEx Proton/Wine guide](https://docs.bepinex.dev/articles/advanced/proton_wine.html) for details.

## 🔄 Updating or uninstalling

- **Update:** close the game, choose a release matching the new game version, and replace `BepInEx/plugins/KarakMenu.dll`. If the release requires a different BepInEx version, follow its installation notes. Back up your configuration first.
- **Uninstall KarakMenu only:** close the game and remove `BepInEx/plugins/KarakMenu.dll`. Other BepInEx mods can remain installed.
- **Restore an unmodded game:** after backing up any mods and settings, remove the BepInEx/Doorstop files you added (including `winhttp.dll`, `doorstop_config.ini` and the `BepInEx` folder if no other mods use it). Remove the Proton launch override if you added one. Verify game files through your launcher if necessary; verification alone may not remove extra mod files.

See [Using the Menu](#-using-the-menu) for controls and [Troubleshooting & FAQ](#-troubleshooting--faq) for common issues.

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
