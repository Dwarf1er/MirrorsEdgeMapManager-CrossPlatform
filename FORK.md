# Maintaining the fork

This fork follows [softsoundd/MirrorsEdgeMapManager](https://github.com/softsoundd/MirrorsEdgeMapManager) and only replaces its WPF
interface with Avalonia, so it runs on Windows, Linux and macOS. Upstream is a Windows app, so its releases are merged here,
and the fork is laid out so that those merges stay clean.

The rule behind the layout: **the fork adds files, and leaves upstream's files as upstream wrote them.**
A file that only upstream changes cannot conflict, so most upstream releases merge without any conflict.

## Following upstream

The [Upstream watch](.github/workflows/upstream-watch.yml) workflow checks upstream every Monday, and can be run by hand from the
Actions tab. While upstream has commits that `main` does not, it keeps one issue labelled `upstream-sync` open, saying whether they
merge cleanly and what to port by hand, and it closes the issue once `main` has caught up. `tools/upstream-sync.sh --check` prints
the same summary locally. It never merges: merging is this, run locally:

```sh
mise run upstream          # or: tools/upstream-sync.sh
```

The script:

1. sets up the git configuration that the merge relies on (an `upstream` remote, `rerere`, and the `ours` merge driver),
2. merges `upstream/main` into the current branch,
3. lists the upstream changes that need porting by hand, which the merge itself cannot surface (see below),
4. builds with warnings as errors and runs the tests.

If the merge stops on a conflict, resolve it, commit, and run `tools/upstream-sync.sh --report` for step 3.
`rerere` remembers each resolution, so a conflict that comes back is resolved the same way.

### What to port by hand

Upstream's WPF files stay in the tree, so its changes to them merge cleanly, but they are not compiled.
When the script lists one, read upstream's change (`git diff <base> <tip> -- <file>`, as the script prints) and make the same change
in the Avalonia counterpart:

| Upstream WPF file (not compiled) | Avalonia counterpart |
| --- | --- |
| `App.xaml`, `App.xaml.cs` | `App.axaml`, `App.axaml.cs`, `Program.cs` |
| `MainWindow.xaml`, `MainWindow.xaml.cs` | `MainWindow.axaml`, `MainWindow.axaml.cs` |
| `Helpers/DialogHelper.cs` | `Helpers/DialogHelper.Avalonia.cs` |
| `Helpers/DependenciesDialogContent.cs` | `Helpers/DependenciesDialogContent.Avalonia.cs` |
| `Converters/BoolToCollapsedHeightConverter.cs`, `Converters/InverseBoolConverter.cs`, `Converters/NullToVisibilityConverter.cs` | None: Avalonia binds `IsVisible` to a `bool`, and has `!` negation and `ObjectConverters.IsNotNull` built in |

The not-compiled list lives in `MirrorsEdgeMapManager/Directory.Build.targets`.
When upstream adds a WPF file, add it there and give it a counterpart.

The script also lists upstream changes to files that the fork owns outright, where the merge keeps the fork's version
(`merge=ours` in `.gitattributes`): `README.md` and `.vscode/`. Port whatever applies, such as a new feature in the README.
`MirrorsEdgeMapManager.slnx` and `.github/workflows/` are marked the same way, so if upstream adds its own versions, the merge
keeps the fork's and the script lists upstream's to compare.

### When the merged build fails

- **A missing `System.Windows` or `Microsoft.Win32` member.** Upstream code calls a part of WPF that the compatibility layer
  does not cover yet. Add it to `MirrorsEdgeMapManager/Compat/` rather than editing the upstream file (see `Compat/README.md`).
- **CA1416, "only supported on: 'windows'".** Upstream added a Windows-only call, such as a registry read. Decide how it behaves
  outside Windows, then give it a fork counterpart, or add a small marked edit like the ones below.
- **A new package reference** that only works with WPF. Remove it in `MirrorsEdgeMapManager/Directory.Build.targets`, as
  `MaterialDesignThemes` is, and add its Avalonia equivalent there.

## How the fork is laid out

| Part | Files |
| --- | --- |
| Builds the unchanged upstream project with Avalonia | `build/Avalonia.BeforeSdk.targets`, `MirrorsEdgeMapManager/Directory.Build.props`, `MirrorsEdgeMapManager/Directory.Build.targets`, `MirrorsEdgeMapManager.slnx` |
| WPF compatibility layer, so upstream's view model compiles unchanged | `MirrorsEdgeMapManager/Compat/` |
| Avalonia interface and startup | `*.axaml`, `*.axaml.cs`, `*.Avalonia.cs`, `Program.cs`, `Helpers/DialogContent.cs`, `Helpers/UiThread.cs`, `Helpers/UrlLauncher.cs` |
| Wine and Steam support, used by the edits below | `Helpers/WinePrefix.cs`, `WinePrefixSetting.cs`, `HeroicPrefixLocator.cs`, `GameDocuments.cs`, `WineRunner.cs`, `WineLaunchException.cs`, `SteamLibraryLocator.cs`, `SteamGameFolder.cs`, `ExecutableLocator.cs`, `PlatformSettingsLocation.cs`, `MountPoint.cs`, `Services/WineGameLauncher.cs` |
| Packaging and tooling | `packaging/`, `tools/`, `mise.toml`, `global.json`, `.github/workflows/` |
| Tests of the above | `MirrorsEdgeMapManager.Tests/` (upstream has no tests) |

Upstream's solution, `MirrorsEdgeMapManager.sln`, stays as upstream wrote it. The fork builds `MirrorsEdgeMapManager.slnx`,
which adds the test project.

## Edits to upstream files

Upstream's view model creates its services itself, so the fork cannot register its own in their place.
A few upstream files carry small fork edits instead, each marked with a `Fork:` comment.
Each edit is a line or two, so a conflict there is rare and quick to resolve.

| File | Edit |
| --- | --- |
| `Services/PathService.cs` | Outside Windows, the game's Documents folder is in its Wine prefix (`GameDocuments`), instead of the user's. `MainWindow` passes it the game folder. A drive is named, and its free space found, by where it is mounted (`MountPoint`), as every path's root is `/`. |
| `Services/ConfigurationService.cs` | `memm.ini` sits next to an AppImage, in Application Support for the macOS app, or in `~/.config/mirrors-edge-map-manager` for a read-only Linux install such as a package, as their own folders cannot be written to. |
| `Services/GameService.cs` | Outside Windows, `LaunchGame` starts the game through Steam or the Wine that owns its prefix (`WineGameLauncher`). |
| `ViewModels/MainViewModel.cs` | Outside Windows, the warning about launching a Steam copy outside Steam is skipped, because it always starts through Steam there. `PathsShareRoot` compares mounts (`MountPoint`), so maps moved to another drive are copied, as a folder cannot be renamed across drives there. |
| `.gitignore` | Fork entries at the end. It merges with `merge=union`. |

The game's prefix comes from `WinePrefix.ForGame`, for both the Documents folder and launching: the prefix set by hand in `memm-wine.ini`,
else the one found from the game folder, else the one Heroic set up for it. The setting has a file of its own because upstream
rewrites `memm.ini` with only its own keys.

On a first launch outside Windows, `SteamGameFolder` saves a Steam copy's folder to `memm.ini` before upstream's view model
reads it, so finding the game needs no edit.
