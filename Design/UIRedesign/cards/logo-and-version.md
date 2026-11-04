# Logo and version bump

Context: `Design/UIRedesign/README.md`, "The look".

## Why

It's the fourth version, and the logo should say so: Space ~~Di~~**Quad**beblos.

## Build

- The logo on the main menu: "Di" crossed out, with a red handwritten-looking "Quad" next to it, like
  a correction scribbled on the old logo. Keep its generator next to the art.
- Bump the version label in `Assets/Project/Scenes/Menu.unity` (format `v 0.8 (YYYY-MM-DD)`) and
  `bundleVersion` in ProjectSettings. Assumption: the version is 4.0, to match "Quad"
  (`v 4.0 (date)`, `4.0.0`). The date is the day the card is built; the user updates it when
  publishing.

## How to check (playtest)

1. Open the menu: the corrected logo, readable, in style with the rest of the menu.
2. The version label shows the new version.

## Not in this card

Renaming the game anywhere else (window title, product name).
