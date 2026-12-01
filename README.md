![MarkMello's winter welcome screen in dark mode](assets/cover.png)

# MarkMello

[Website](https://markmello.ru) · [Telegram](https://t.me/mark_mello)

**MarkMello is a desktop Markdown reader with an optional editor for Windows, macOS, and Linux.**

## Features

- Open files in reading view, keep several documents open in tabs, and browse a folder in the file tree.
- Jump to headings with the document outline and search the current file.
- Render Mermaid diagrams and GitHub-style Markdown alerts in the reading view.
- Adjust the theme, font, line spacing, and document width. The welcome screen chooses a wallpaper based on the season and theme.
- Open **Settings** from the main menu to hide **Status bars** or open **Advanced settings**.

Choose **Edit** in the toolbar to switch to the Markdown editor. Inline editing in reading view is off by default. Turn off **Read-only** in the main menu's **Settings** to enable it.

## Installation

Download the latest build from [GitHub Releases](https://github.com/dartdavros/MarkMello/releases/latest).

### Windows

1. Download `MarkMello-setup-win-x64.exe` or `MarkMello-setup-win-arm64.exe`, depending on your computer architecture.
2. Run the installer.
3. Launch MarkMello from the Start menu or open a `.md` file with MarkMello.

### macOS

1. Download `MarkMello-macos-arm64.dmg` for Apple Silicon or `MarkMello-macos-x64.dmg` for Intel Mac.
2. Open the DMG.
3. Drag `MarkMello.app` into `Applications`.
4. Launch the app from `Applications`.

### Linux

1. Download `MarkMello-linux-x86_64.AppImage`.
2. Make it executable and run it:

```bash
chmod +x MarkMello-linux-x86_64.AppImage
./MarkMello-linux-x86_64.AppImage
```

If the AppImage reports a FUSE error, install the FUSE 2 compatibility package
for your distribution. On Ubuntu 24.04 it is called `libfuse2t64`. See the
[AppImage FUSE guide](https://docs.appimage.org/user-guide/troubleshooting/fuse.html).
You can also launch the file with `--appimage-extract-and-run`.

## First launch on Windows and macOS

The current Windows installers are unsigned. The macOS builds use an ad-hoc signature and ship without Apple notarization. Windows or macOS may show a warning on first launch.

### Windows SmartScreen

If Windows shows a SmartScreen warning:

1. Click `More info`.
2. Click `Run anyway`.

If Windows marked the downloaded file as blocked:

1. Open the installer file properties.
2. Enable `Unblock`, if the option is available.
3. Apply the changes and run the installer again.

### macOS Gatekeeper

If macOS says the app is damaged, cannot be verified, or cannot be opened because it is from an unknown developer:

1. Open `System Settings`.
2. Go to `Privacy & Security`.
3. Find the message about blocked `MarkMello`.
4. Click `Open Anyway`.
5. Confirm the launch.

If you need to remove the quarantine flag manually for a one-time test:

```bash
xattr -dr com.apple.quarantine /Applications/MarkMello.app
open /Applications/MarkMello.app
```

## Build from source

.NET SDK 10 is required.

```bash
git submodule update --init --recursive
dotnet restore ./MarkMello.sln
dotnet build ./MarkMello.sln
```

Run the project:

```bash
dotnet run --project ./src/MarkMello.Desktop/MarkMello.Desktop.csproj
```

Open a file from the command line:

```bash
dotnet run --project ./src/MarkMello.Desktop/MarkMello.Desktop.csproj -- ./sample.md
```

## Keyboard shortcuts

| Action | Windows / Linux | macOS |
| --- | --- | --- |
| Open file | `Ctrl+O` | `Cmd+O` |
| Open folder | `Ctrl+Shift+O` | `Cmd+Shift+O` |
| Toggle the file tree | `Ctrl+B` | `Cmd+B` |
| Toggle the document outline | `Ctrl+Shift+B` | `Cmd+Shift+B` |
| Close the active tab | `Ctrl+W` | `Cmd+W` |
| Toggle editing mode | `Ctrl+E` | `Cmd+E` |
| Exit editing mode | `Esc` | `Esc` |
| Find in document | `Ctrl+F` | `Cmd+F` |
| Open reading preferences | `Ctrl+,` | `Cmd+,` |
| Save | `Ctrl+S` | `Cmd+S` |
| Save as | `Ctrl+Shift+S` | `Cmd+Shift+S` |

## Ideas and suggestions

Post feature ideas and suggestions in [GitHub Discussions: Ideas](https://github.com/dartdavros/MarkMello/discussions/categories/ideas). Reserve [GitHub Issues](https://github.com/dartdavros/MarkMello/issues) for bug reports.

## Contributing

Read the [contributing guide](CONTRIBUTING.md) before starting work or opening a pull request.

## License

The project is distributed under the GPL-3.0 license.

See [LICENSE](LICENSE).

## Acknowledgements

Diagram support in MarkMello is built on open-source projects:

- [Naiad](https://github.com/Papyrine/Naiad) — a .NET library that renders Mermaid diagrams to SVG in-process, without a browser or external runtime. Built from MIT-licensed sources using a [pinned MarkMello fork](https://github.com/dartdavros/Naiad/tree/codex/subgraph-directions-net10); see [dependency notes](docs/dependencies/naiad.md).
- [Mermaid](https://github.com/mermaid-js/mermaid) — diagram syntax and specification.

## Thanks to our contributors

Thank you to everyone who contributes code, reports bugs, tests releases, and shares ideas.

[![MarkMello contributor avatars](https://contrib.rocks/image?repo=dartdavros/MarkMello)](https://github.com/dartdavros/MarkMello/graphs/contributors)

[View contributors on GitHub](https://github.com/dartdavros/MarkMello/graphs/contributors).
