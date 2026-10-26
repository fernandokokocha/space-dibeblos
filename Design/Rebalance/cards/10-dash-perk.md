# Dash perk

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Slippery; Dash).

## Why

Slippery players need an active way out of a pile-up.

## Build

- First pick: a dash on Space — a quick burst of ~3 units in the movement direction, 4 s recharge. No invulnerability during it.
- Each further pick: recharge −15% (or +1 unit distance; pick whichever feels better in the playtest and note it).
- A small recharge indicator near the hero.
- Slippery school if the game has schools; otherwise the normal pool.


## Telemetry and run summary

Record dashes used.

## Tests

- Dash moves the set distance, respects the recharge, upgrades per pick.

## How to check (playtest)

1. Pick Dash: Space dashes; spamming it waits for the recharge.
2. Pick it again: recharge is shorter.
3. Dash out of a ring of Blobs.


## Not in this card

Close call; other Slippery perks.
