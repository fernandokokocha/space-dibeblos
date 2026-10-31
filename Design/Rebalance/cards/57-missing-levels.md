# Levels for the Feather, the Developer and the Politician

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Levels".

## Why

Everything else levels from 1 to 5. These three were built after the levels cards (30–32) and their levels never landed: the Feather has no level button, and the Developer's and the Politician's levels do nothing. Spending currency on a favourite must work for every hero and item.

## Build

- **Feather:** no hit takes more than **⅓ → ⅕** of max HP (level 1 → level 5, evenly in between). Add it to `ItemLevels` (value, next-level text "Level N: no hit over X% of max HP") so it gets a level button. The secret double dash doesn't level.
- **Developer:** the duck's mob takes **+0% → +50%** damage, on top of the crit. Next-level text "Level N: duck's mob takes +X% damage".
- **Politician:** a switched mob stays switched **5 s → 9 s**. The switch chance is already 100% (one switched mob at a time), so only the duration levels. Next-level text "Level N: switched for X s".
- Add both heroes to `HeroLevels`, and the Feather to the levelled items in the loadout.
- Balance calculator: the Developer's duck damage at `--hero-level`; the Feather and the Politician don't move its curves.

## Telemetry and run summary

Hero and item levels are already recorded. Nothing new.

## Tests

- The Feather's cap at levels 1, 3, 5 is ⅓, about 0.27 and ⅕ of max HP.
- The duck's mob takes ×1.0 at level 1 and ×1.5 at level 5, on top of the crit.
- A switched mob's duration is 5 s at level 1 and 9 s at level 5.
- The Feather, the Developer and the Politician show a level button when unlocked.

## How to check (playtest)

1. Loadout with the Feather unlocked: a level button, "Level 2: no hit over 30% of max HP".
2. Level the Feather to 5; let a Brute hit you at 5 HP: you lose 1, not 2.
3. Picker with the Developer freed: level it; hits on the duck's mob show bigger crit numbers.
4. Picker with the Politician freed: level it; a switched mob keeps its marker longer.

## Not in this card

Final numbers (card 58).
