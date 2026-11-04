# Clean item icons

Context: `Design/UIRedesign/README.md`, "The look".

## Why

The generated item icons carry dust, glow and leftover bits around the object. At icon size this
reads as dirt, and it doesn't match the look: sharp and high contrast.

## Build

- Clean every item icon: only the object, on a transparent background, with a clean edge. No dust,
  glow, smoke or fragments.
- Do it with a script kept next to the icons (or next to their sources), so it can be rerun.
- Make a preview page with every icon before and after, at the size the game shows them, and stop for
  the user's approval.
- Keep each icon's `.meta` and GUID.

## How to check (playtest)

1. Preview page: every icon is clean, and still recognizable as the same item.
2. In the game: the level-up panel and the item slots show clean icons.

## Not in this card

New icons or a different art style.
