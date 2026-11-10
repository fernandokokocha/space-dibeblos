# Roomy small windows

Context: `Design/ReleasePolish/README.md`, especially "The window style". The windows:
`Menu/History.cs`, `Menu/MainMenuView.cs` (settings); sizes in `MenuWindowFrame`.

## Why

The History and Settings windows are too small: they feel cramped next to the menu.

## Build

- Rebuild History with the building blocks only (Settings was rebuilt in the style session).
- Both windows get bigger: big enough that their content breathes. Pick the sizes in the preview
  scene and report them. They still fit the smallest supported screen next to the menu column.
- No text is cropped (see `AGENTS.md`).

## Tests

- History, filled with the longest real runs, has no overflowing or truncated text.
- Both windows fit the reference resolution next to the menu column.

## How to check (playtest)

1. Menu → History, with a few runs: roomy, readable, nothing cut off.
2. Menu → Settings: bigger, same style as History.

## Not in this card

What History shows.
