# Hero pick window

Context: `Design/ReleasePolish/README.md`, especially "The window style". The window:
`Assets/Project/Code/Menu/PickHero.cs`.

## Why

The hero pick window is the first thing a player opens and doesn't look like the menu next to it.
The user's notes: the selection should be clear, and the default pick should be Dibeblos with the
Beam, and the Start run button is the wrong size and style.

## Build

- Rebuild the window with the building blocks only; keep its structure (hero, weapon, items, start).
- **The current selection is obvious**: you can tell at a glance which hero, weapon and items are
  picked. (Assumption: the user's note "clear selection" means this, not a "clear" button. Ask if
  unsure.)
- **The Start run button** becomes a building-block button, the
  same size and style as the menu buttons.
- **Dibeblos and the Beam are picked by default** when the window opens (today it's the Druid when
  unlocked).
- No text is cropped (see `AGENTS.md`), with the longest hero, weapon and item texts.

## Tests

- Opening the window picks Dibeblos and the Beam.
- The window uses no colours or fonts of its own (the building blocks' test).
- Filled with the longest real content, no text overflows or truncates.

## How to check (playtest)

1. Menu → Play: Dibeblos and the Beam are already picked, and you can see that they are.
2. The Start run button looks like the menu buttons.
3. Pick another hero, weapon and items: the selection moves, and it's obvious each time.
4. Put the window next to the main menu: same family.

## Not in this card

What heroes, weapons and items do, or their unlocking.
