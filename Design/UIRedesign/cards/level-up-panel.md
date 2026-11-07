# Level-up panel: normal and special

Context: `Design/UIRedesign/README.md`, "Mockups" and "Draw order"; the level-up and special
level-up pages in `Design/UIRedesign/mockups/`.

## Why

The level-up panel (`LevelUp.cs`, `PerkButton.cs`) is the screen seen most often in a run, and it
doesn't follow the new look. A special level-up uses the same panel as any other, marked only on
the cards, so it's easy to miss that it's special.

## Build

- Rebuild the level-up panel as the level-up mockup shows: clickable perk cards with their school,
  rarity, home-school and lock marks, and the reroll button.
- The special level-up is its own screen, as the special level-up mockup shows.
- Shrine level-ups use the same panel. The mockups don't show one: if it doesn't fit, fix the mockup
  first (README, "Mockups"), then build it.
- The panel keeps its place in the draw order.

## Tests

- A special level gets the special screen; any other level gets the normal one.
- A perk card shows the school, rarity and marks of the perk it's given.

## How to check (playtest)

1. Level up: the panel matches the level-up mockup, and every card is readable at a glance.
2. Reroll: new cards, the count goes down, the button disappears at zero.
3. Reach a special level: the special screen shows instead, and it's obviously special.
4. Step on a shrine: its level-up uses the same panel, with the shrine's name.

## Not in this card

Perk numbers and which perks are offered; the item icons.
