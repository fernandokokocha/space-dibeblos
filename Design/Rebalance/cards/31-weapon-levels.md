# Levels: weapons

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Levels"; "5. Items, weapons and levels → Weapons".

## Why

Your favourite weapon should get better the more you play it, in its own way.

## Build

- Each weapon has a level (1–5), bought with the same control and costs as hero levels (card 30), shown in the loadout next to the weapon with what the next level gives.
- Each level changes the weapon's own number, evenly from level 1 to level 5:
  - Beam: hit damage +0% → +40%
  - Laser: the damage each mob behind loses per pierce, down to half of today's at level 5
  - Plasma Grenade: blast radius +0% → +40%
  - Dog Launcher: second hit +0% → +60%
- The Laser levels only once unlocked.
- Add the weapon levels to `Design/BalanceCalc/` (they are simple multipliers) and run `calc.rb` before and after; report each weapon at level 1 and level 5.


## Requires in the game

The levels (30).

## Telemetry and run summary

Record the weapon's level in the run (covered by 30's snapshot); the run summary shows it next to the weapon.

## Tests

- Each weapon's value at levels 1, 3 and 5; a locked Laser can't level.

## How to check (playtest)

1. The loadout shows each weapon at level 1 with a level-up button.
2. Level the Plasma Grenade to 5: its blast is visibly bigger.
3. Level the Dog Launcher: the second hit's damage number grows.


## Not in this card

Item levels (32).
