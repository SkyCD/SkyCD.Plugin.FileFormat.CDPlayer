[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# CDPlayer.ini

This plugin lets SkyCD open `cdplayer.ini`, the plain text disc list kept by the CD Player that came
with older versions of [Windows](https://www.microsoft.com/en-us/windows). Those files hold the
artist, the album title and the track names for each audio disc. With the plugin installed, such a
file opens as an ordinary SkyCD catalog: one entry per disc with its tracks underneath, and you can
search them like any other catalog. Importing is read-only: SkyCD never changes the original file and
cannot save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "CDPlayer.ini" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.CDPlayer.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, and the two text-encoding libraries `SkyCD.Text.Encodings.dll` and
   `UtfUnknown.dll` it needs) into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK assembly,
   because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **Windows CD Player Database
(\*.ini)** or **All supported files**, and pick a file such as `cdplayer.ini`. SkyCD loads it as a
catalog. The plugin adds no settings page and no window of its own.

## What this plugin supports

Every disc in the file becomes one entry, and the tracks of that disc become entries under it:

- **Disc entries**: named after the album title, for example `The Dark Side of the Moon`. On
  Properties (`Alt+Enter`) a disc carries `DiscId` and `SectionId`, both holding the name of the
  file section it came from, for example `12ab34cd`; plus `Artist`, `Title`, `NumTracks` when the
  file states a track count, and `Order`, `NumPlay` and `EntryType` when the file has them. Any
  other named value in the section is carried through under its own name, so fields this plugin does
  not know about survive the import.
- **Track entries**: named after the track, for example `Breathe`. Each one carries `TrackNumber`
  (counting from 1), `TrackIndex` (counting from 0) and `DiscId`, plus `Artist` when the disc has
  one. A numbered position with no name in the file gets a placeholder name based on its position,
  for example `Track 07`.
- **Accented names**: a file saved as UTF-8 or as ANSI, the older single-byte Windows text encoding,
  both import, so names with accents come through.
- **Names only**: entries carry no file size, because these files list names and nothing else.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original file is never changed.
- **Files over 10 MiB**: the import stops with an error message.
- **Very long lines**: a line longer than 4096 characters, or a value longer than 2048 characters,
  is cut at that length.
- **Files with no disc in them**: a file whose sections look nothing like a disc list produces an
  error message instead of an empty catalog.
- **Sections that are not discs**: sections named `Options`, `Settings`, `CDPlayer` or `General` are
  skipped.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDPlayer/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK`, `SkyCD.Testing` and `SkyCD.Text.Encodings` packages, so
  no SkyCD checkout is needed. Restore needs access to the SkyCD GitHub Packages feed configured in
  `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.CDPlayer/SkyCD.Plugin.FileFormat.CDPlayer.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.CDPlayer.Tests/SkyCD.Plugin.FileFormat.CDPlayer.Tests.csproj -c Release

  The tests read sample `.ini` files kept in the repository, so running them needs no CD Player
  installation.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.