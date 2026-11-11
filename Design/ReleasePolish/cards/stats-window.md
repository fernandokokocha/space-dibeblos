# Stats window

Context: `Design/ReleasePolish/README.md`, especially "The window style". The window: `StatsView.cs`
and its data, `StatsViewData.cs` (opened with TAB in a run).

## Why

The user's notes on the run stats window: it gives items away, doesn't show the current upgrades,
doesn't show every stat, and "Current schools" takes a whole section.

## Build

- **Don't give items away.** A new player doesn't know items exist, and the window mustn't tell
  them. No "Items" section, and no "None" row, while no item is equipped. Once one is, it shows up
  with the other upgrades. Nothing else reveals locked things either: locked items, or what the
  next level of something gives.
- **Show the current upgrades**: the hero, weapon and item levels the player bought, and what each
  gives now.
- **Show every stat** the player has, including ones that only some perks unlock (area, knockback,
  freeze, slow aura, and so on), not only the ones listed today.
- **Schools go in one row in "Run now"**, next to the level, instead of their own section.
- **Every stat that grows with area shows the area icon** (`AreaIconText`), the same as the perk
  cards: a perk the player took that scales with area marks its row.
- No text is cropped (see `AGENTS.md`).

## Tests

- With no item equipped, the window has no Items section and never mentions items.
- With an item equipped, it shows with its level.
- No locked item or next-level text appears in the window.
- Every stat in `Stats` that a perk can change has a row (a test walks the perks).
- Schools appear as one row in "Run now".
- Every row for a stat that grows with area shows the area icon, and no other row does.
- Filled with the longest real content, nothing overflows or truncates.

## How to check (playtest)

1. In a run, press TAB: schools in one row at the top; the hero, weapon and item levels you bought.
2. Take a few unusual perks (knockback, area, freeze): they show up as stats.
3. On a fresh save (no items): nothing in the window mentions items.
4. With an item equipped: it shows with its level among the upgrades.

## Not in this card

The run summary at the end of a run.
