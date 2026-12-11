# Contributing

This is the cross-platform build of [Mirror's Edge Map Manager](https://github.com/softsoundd/MirrorsEdgeMapManager).
Changes to the Map Manager itself, and to its map list, belong upstream, and reach this build when it merges the next upstream release.
Changes here are about running on Linux and macOS, the Avalonia interface, and packaging.
Before changing an upstream file, read [FORK.md](FORK.md): the build is laid out so that upstream's files stay as upstream wrote them.

## Building

You need the .NET 10 SDK, or [mise](https://mise.jdx.dev/), which installs the SDK version pinned in `mise.toml`.
The build works on Windows, Linux and macOS. Visual Studio 2026 or JetBrains Rider are optional.

```bash
git clone https://github.com/Dwarf1er/MirrorsEdgeMapManager-CrossPlatform.git
cd MirrorsEdgeMapManager-CrossPlatform

dotnet build MirrorsEdgeMapManager.slnx --configuration Release    # the app is in MirrorsEdgeMapManager/bin/Release/net10.0/
dotnet test --solution MirrorsEdgeMapManager.slnx --configuration Release
dotnet run --project MirrorsEdgeMapManager
```

The repository also has upstream's `MirrorsEdgeMapManager.sln`, so name the `.slnx` file, which adds the tests.

With mise, the same steps are tasks:

```bash
mise run build          # restore and build
mise run test           # build and run the tests
mise run run            # start the app
mise run publish-linux  # self-contained linux-x64 build in publish/
mise run appimage       # pack that build into dist/MirrorsEdgeMapManager-x86_64.AppImage
mise run upstream       # merge upstream's latest release (see FORK.md)
```

CI builds with warnings as errors, so check with `dotnet build MirrorsEdgeMapManager.slnx -warnaserror` before pushing.

## Releases

The [CI workflow](.github/workflows/ci.yml) builds and tests on Windows, Linux and macOS on every push that changes code.
The [Build workflow](.github/workflows/build.yml) also packages each build. Pushing a version tag runs it and creates a draft release with all of them,
and it can be run by hand from the Actions tab to try the packages before tagging. Tags are named after the upstream release they build on,
with a counter for this build's own releases of it: `2.1.0-avalonia.1`, then `2.1.0-avalonia.2`, and `2.2.0-avalonia.1` after merging upstream's 2.2.0.

## Social preview

The repository's social preview is [`.github/assets/social-preview.jpg`](.github/assets/social-preview.jpg): upstream's README artwork,
scaled and cropped to GitHub's 1280×640 with the supported systems added under the logo. To make it again, save upstream's
[artwork](https://github.com/user-attachments/assets/7ad3ba2b-b248-420c-9c57-cd92c164bbe2) as `upstream.jpg`, then run:

```bash
magick upstream.jpg -resize 1280x720 -gravity center -crop 1280x640+0+0 +repage \
  -font NotoSans-Medium.ttf -fill black -pointsize 24 -kerning 6 \
  -gravity north -annotate -112+524 "WINDOWS   ·   LINUX   ·   MACOS" \
  -quality 92 .github/assets/social-preview.jpg
```

GitHub takes it from the repository's settings, under **Social preview**.
