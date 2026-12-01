# MarkMello

> A fast, viewer-first Markdown reader for your desktop.

MarkMello opens `.md` files instantly and shows them cleanly. No workspace, no database, no cloud — just the document, centered on your screen.

---

## Why it exists

Most Markdown tools assume you want an editor, a sidebar, a project tree, and twelve panels. But most of the time you **just want to read a file** someone sent you. MarkMello is built for that moment.

- Cold start under a second
- No editor initialization until you ask for it
- Reads like a document, not a tool

## Installation

Grab the latest release for your platform:

```bash
# macOS
brew install --cask markmello

# Windows (winget)
winget install MarkMello

# Linux (AppImage)
curl -LO https://markmello.app/latest.AppImage
chmod +x latest.AppImage 
```

After install, associate `.md` files with MarkMello and you're done.

## Opening files

You can open a file three ways:

1. Double-click any `.md` in your file manager
2. Drag a file onto the MarkMello window
3. `Ctrl+O` inside the app

Command-line also works:

```pwsh
markmello README.md
```

## Reading preferences

| Setting       | Options                    | Default |
|---------------|----------------------------|---------|
| Theme         | System · Light · Dark      | System  |
| Font family   | Serif · Sans · Monospace   | Serif   |
| Column width  | Narrow · Medium · Wide     | Medium  |
| Line height   | 1.4 – 2.0                  | 1.7     |

Changes apply instantly. No restart, no reflow jank.

## Edit mode

Select **Edit** in the toolbar at the top of the reading view, or press `Ctrl+E` (`Cmd+E` on macOS). The editor shows the Markdown source on the left and the rendered preview on the right. Drag the divider to resize the panes.

Press `Esc` to return to reading view. MarkMello prompts you if you have unsaved changes.

To edit individual blocks directly in reading view, open **Settings** from the main menu and turn off **Read-only**.

## Alerts

> [!NOTE]
> Useful information to keep in mind while reading a document.

> [!TIP]
> A helpful suggestion for completing a task more easily.

> [!IMPORTANT]
> Essential information needed to complete a task successfully.

> [!WARNING]
> Pay attention to this warning to avoid problems.

> [!CAUTION]
> An action may have unwanted consequences or cause data loss.

## Diagrams

Fenced ` ```mermaid ` blocks render inline as real diagrams — not as raw source. Rendering happens in-process; no WebView, Node, or network call.

```mermaid
flowchart LR
    A[Open file] --> B{Mermaid fence?}
    B -->|yes| C[Render diagram]
    B -->|no| D[Render text]
```

```mermaid
sequenceDiagram
    User->>MarkMello: Open sample.md
    MarkMello->>Naiad: Render Mermaid
    Naiad-->>MarkMello: SVG
    MarkMello-->>User: Diagram
```

```mermaid
stateDiagram-v2
    [*] --> Reading
    Reading --> Editing: Ctrl+E
    Editing --> Reading: Ctrl+E
    Reading --> [*]
```

## Keyboard shortcuts

See the [keyboard shortcuts in the README](README.md#keyboard-shortcuts).

## Principles

MarkMello is built around a small set of rules:

1. **Viewer first.** Reading comes before editing, always.
2. **Instant open beats feature richness.** If it slows cold start, it doesn't belong in the fast path.
3. **The document is the interface.** Chrome should fade when you're not looking at it.
4. **Local-first.** No account, no sync, no network requests to read a file on your disk.
5. тест
---

*MarkMello · v1.0 · MIT License*
