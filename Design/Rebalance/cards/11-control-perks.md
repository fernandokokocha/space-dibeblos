# Control perks and shockwave

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Control).

## Why

Holding the crowd instead of only running from it: kiting stays the core, but not the only thing.

## Build

- Freeze chance: each hit has a 5% chance to freeze the mob for 1.5 s (same freeze as the Control Shrine).
- Nearby mobs slower: mobs within 3 units move 10% slower per pick.
- Special: a shockwave every 6 s pushing mobs within 4 units ~3 units away. No damage. Once per run.
- Control school (normal, normal, special) if the game has schools; otherwise normal pool, with the shockwave on the 5th-level/special offer if one exists.


## Telemetry and run summary

Record freezes from perks and shockwaves fired; damage sources stay as they are (no damage).

## Tests

- Freeze roll, aura radius and slow, shockwave timing and push.

## How to check (playtest)

1. Take freeze chance: some hit mobs freeze blue for a moment.
2. Take the aura: mobs slow as they get near.
3. Take the shockwave: every few seconds the crowd gets shoved back.


## Not in this card

Range perk (already exists).
