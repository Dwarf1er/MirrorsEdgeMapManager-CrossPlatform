<div align="center">

# Mirror's Edge Map Manager
##### Custom maps for Mirror's Edge, on Linux, Steam Deck and macOS too

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/assets/logo-dark.png">
  <img alt="Mirror's Edge Map Manager logo" height="140" src=".github/assets/logo-light.png" />
</picture>

![License](https://img.shields.io/github/license/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform?style=for-the-badge)
![Issues](https://img.shields.io/github/issues/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform?style=for-the-badge)
![PRs](https://img.shields.io/github/issues-pr/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform?style=for-the-badge)
![Stars](https://img.shields.io/github/stars/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform?style=for-the-badge)
![Release](https://img.shields.io/github/v/release/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform?include_prereleases&style=for-the-badge)

</div>

[Mirror's Edge Map Manager](https://github.com/softsoundd/MirrorsEdgeMapManager) by softsoundd is a tool for downloading, installing and managing custom maps for Mirror's Edge.
This build brings it to **Linux**, including the **Steam Deck**, and **macOS**, with the same features. It works with the game where it actually runs on those systems:
in Steam's Proton, or another Wine prefix.

> [!NOTE]
> This is an unofficial build. Upstream is a Windows app, and this build only replaces its interface so it runs on other systems too.
> Each version is named after the upstream release it is based on, such as `2.1.0-avalonia.1`.
> It runs on Windows too, but on Windows the [official app](https://github.com/softsoundd/MirrorsEdgeMapManager/releases) gets new releases first.

<p align="center">
  <img alt="Map Manager on Linux, with two custom maps selected and the details of Daybreak showing" width="880" src=".github/assets/screenshots/main.png" />
</p>

## Table of Contents

<!-- mtoc-start -->

* [Download](#download)
* [Features](#features)
* [Setup](#setup)
  * [Linux](#linux)
  * [macOS](#macos)
  * [Windows](#windows)
* [On Linux and macOS](#on-linux-and-macos)
* [Reporting problems](#reporting-problems)
* [Development](#development)
* [Acknowledgements](#acknowledgements)
* [License](#license)

<!-- mtoc-end -->

## Download

Get the latest build from the [Releases](../../releases/latest) page.

| System | Download | Notes |
| --- | --- | --- |
| Linux, Steam Deck | `MirrorsEdgeMapManager-x86_64.AppImage` | Or use the [install script](#linux). `MirrorsEdgeMapManager-linux-x64.tar.gz` is a plain executable. |
| macOS, Apple Silicon | `MirrorsEdgeMapManager-osx-arm64.zip` | macOS 14 or later. |
| macOS, Intel | `MirrorsEdgeMapManager-osx-x64.zip` | macOS 14 or later. |
| Windows | `MirrorsEdgeMapManager-win-x64.zip` | Windows 10 or later, with the [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). |

The Linux and macOS builds include .NET, so they need nothing else.
Mirror's Edge versions 1.0.0.0 to 1.0.1.0 are supported, from Steam, GOG, the EA app, Xbox Game Pass for PC and retail discs.
The 1.1.0.0 DLC version is not, because Map Manager recreates the DLC's features on the earlier versions.

## Features

- Curated map browser for:
  - Custom Maps
  - Custom Time Trials (Pure Time Trial DLC maps included)
  - Story Experiences
- One-click map download and installation
- Uses Keku's Custom Map Menu mod to launch maps from the game's menus (in the Extras main menu panel)
- Speedrun.com integration: see the top runs for a map at a glance

## Setup

### Linux

Run the game once first, so Proton creates its prefix and config files. Then install Map Manager with the install script.
It downloads the latest AppImage to `~/Applications` and adds Mirror's Edge Map Manager to your application menu:

```bash
curl -fsSL https://raw.githubusercontent.com/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform/main/packaging/linux/install.sh | bash
```

Run the same command again to update. On a Steam Deck, run it and Map Manager from Desktop Mode.

A Steam copy of the game is found on the first launch. Otherwise, click **Select Game Directory** and choose your Mirror's Edge folder:
for Steam it is `steamapps/common/mirrors edge` inside your Steam library, such as `~/.local/share/Steam/steamapps/common/mirrors edge`.
Then apply the config patch by clicking **Unlocked Configs**, and install the required dependencies from **Dependencies**.

<details>
<summary>Install script options, and installing by hand</summary>

To read the script before running it, download [`install.sh`](packaging/linux/install.sh) and run `bash install.sh`, which also takes:

- `--from FILE` to install an AppImage you already downloaded
- `--dir DIR` to keep the AppImage somewhere other than `~/Applications`
- `--uninstall` to remove the AppImage, menu entry and icon (your settings are kept)

To set it up by hand instead, download `MirrorsEdgeMapManager-x86_64.AppImage`, then make it executable and run it:

```bash
chmod +x MirrorsEdgeMapManager-x86_64.AppImage
./MirrorsEdgeMapManager-x86_64.AppImage
```

The AppImage saves its settings in `memm.ini` next to the `.AppImage` file, and the plain executable next to itself, so keep it in a folder you can write to.

</details>

### macOS

1. Download the zip for your Mac, unzip it and move `Mirror's Edge Map Manager.app` to Applications.
2. The app is not notarised, so macOS blocks the first launch. Open **System Settings → Privacy & Security** and click **Open Anyway**, or run
   `xattr -dr com.apple.quarantine "/Applications/Mirror's Edge Map Manager.app"`.
3. Select the game folder inside your CrossOver or Whisky bottle's `drive_c`.

The app saves its settings in `~/Library/Application Support/MirrorsEdgeMapManager`.

### Windows

1. Download `MirrorsEdgeMapManager-win-x64.zip`, extract it, and run `Mirror's Edge Map Manager.exe`.
2. Click **Select Game Directory** and choose your Mirror's Edge folder, such as:
   - Steam: `C:\Program Files (x86)\Steam\steamapps\common\mirrors edge`
   - GOG: `C:\Program Files (x86)\GOG Galaxy\Games\Mirror's Edge`
   - EA: `C:\Program Files\EA Games\Mirrors Edge`
3. Apply the config patch, and install the required dependencies.

## On Linux and macOS

Mirror's Edge has no native Linux or macOS version, so it runs in a Wine prefix, usually through Steam's Proton.
Map Manager works with the game's files in that prefix: it installs maps there, and the game finds them as it does on Windows.

<details>
<summary>What Map Manager finds on its own</summary>

- **The game folder (Steam):** on the first launch, Map Manager looks for Mirror's Edge in every Steam library, including Flatpak and Snap installs of Steam and libraries on other drives or SD cards.
- **Steam (Proton):** the game's Documents folder, where its configs, saves and the maps go, in the prefix at
  `steamapps/compatdata/17410/pfx/drive_c/users/steamuser/Documents/EA Games/Mirror's Edge`.
- **Lutris, Bottles, plain Wine, CrossOver and Whisky:** when the game is installed inside the prefix's `drive_c`, Map Manager finds the prefix and its Documents folder from the game folder.
- **Heroic:** Map Manager finds the prefix Heroic set up for the game, for GOG games and games added to Heroic by hand, including Heroic's Flatpak.

If **Documents Configs** shows **Not Found**, start the game once so it creates its config files, then select the game folder again.

</details>

<details>
<summary>Setting the Wine prefix by hand</summary>

If Map Manager cannot find the game's prefix, such as for a game installed outside its prefix, name the prefix in a file called
`memm-wine.ini`, next to `memm.ini`:

```ini
[Wine]
Prefix=~/Games/mirrors-edge/prefix
```

The prefix is the folder that holds `drive_c`. For a Proton prefix, the folder that holds `pfx` works too. Restart Map Manager after changing the file.
The setting is used instead of the prefix Map Manager would find on its own.

</details>

<details>
<summary>Launching the game</summary>

- **Steam:** **Launch Mirror's Edge** asks Steam to start the game, so your Proton version and launch options apply. It needs the `steam` command, from a native or Flatpak install of Steam.
- **A game in the default `~/.wine` prefix:** Map Manager starts it with your system Wine.
- **CrossOver and Whisky:** Map Manager starts it with that app's Wine.
- **Lutris, Heroic and Bottles:** start the game from that program. Map Manager does not start their prefixes itself, because running a prefix with a different Wine version makes Wine update the prefix, which can undo files those programs install, such as DXVK.

</details>

<details>
<summary>Good to know</summary>

- The storage line under the game folder names the drive by the folder it is mounted at, such as `/` or a Steam Deck's `/run/media/deck/…` for an SD card.

</details>

## Reporting problems

- **Something that only happens on Linux or macOS, or only in this build:** open an issue [here](../../issues).
- **Something that happens on Windows in the official app too, or a problem with a map:** report it [upstream](https://github.com/softsoundd/MirrorsEdgeMapManager/issues).

## Development

* [CONTRIBUTING](CONTRIBUTING.md): building, testing and releasing this build.
* [FORK.md](FORK.md): how this build follows upstream.

## Acknowledgements

Mirror's Edge Map Manager is made by **softsoundd**. If it improves your game, consider supporting their work on Ko-fi:

[![Ko-fi](https://img.shields.io/badge/support_softsoundd_on_ko--fi-F16061?style=for-the-badge&logo=kofi&logoColor=f5f5f5)](https://ko-fi.com/softsoundd)

* EA DICE for Mirror's Edge.
* Keku for the Custom Map Menu mod.
* The custom map speedrun leaderboard moderators.
* The Mirror's Edge custom map creators and community.
* [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) for the MVVM framework.
* [Avalonia](https://github.com/AvaloniaUI/Avalonia), [Material.Avalonia](https://github.com/AvaloniaCommunity/Material.Avalonia),
  [Material.Icons.Avalonia](https://github.com/AvaloniaUtils/Material.Icons.Avalonia) and
  [DialogHost.Avalonia](https://github.com/AvaloniaUtils/DialogHost.Avalonia) for the cross-platform interface.

Licensing details for each component are in [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES.md).

## License

This software is licensed under the [MIT license](LICENSE).
