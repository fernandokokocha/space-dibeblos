# Levels: items

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Levels"; "5. Items, weapons and levels → Passive items".

## Why

An item you love should bend its rule further the more you invest in it.

## Build

- Each item has a level (1–5), bought with the same control and costs as hero levels (card 30), shown in the loadout next to the item with what the next level gives. Only unlocked items level.
- Each level changes the item's own number, evenly from level 1 to level 5 unless noted:
  - Magic Mirror: the mirrored shots hit at 50% → 100%
  - Plot Armor: 1 save → 2 from level 3, 3 at level 5
  - Feather: no hit takes more than ⅓ → ⅕ of max HP
  - Greedy Wig: hot gems last 4 s → 8 s
  - Vampire Fangs: heals 3% → 6% of the damage dealt
  - Pet Rock: 1 rock → 2 from level 3, 3 at level 5, evenly spaced around you
- An item whose card isn't built yet (Feather 36, Vampire Fangs 43, Pet Rock 44): leave its row out and note it; that card then adds its levels.
- Run `Design/BalanceCalc/calc.rb` before and after for what it models (the Mirror).


## Requires in the game

The levels (30) and the reworked items (29, 36, 43, 44).

## Telemetry and run summary

Record each item's level in the run (covered by 30's snapshot); the run summary shows them next to the items.

## Tests

- Each item's value at levels 1, 3 and 5; Plot Armor saves 1/2/3 times; the Pet Rock count; a locked item can't level.

## How to check (playtest)

1. The loadout shows each unlocked item at level 1 with a level-up button; locked ones have none.
2. Level Plot Armor to 3: survive a lethal hit twice in one run.
3. Level the Pet Rock to 5: three rocks circle you.


## Not in this card

New items.
