# Patch-up shrine: heal and shield

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines".

## Why

Toughness's shrine, and the game's first shield.

## Build

- New shrine type: full heal plus a shield that blocks the next 2 hits (`shrines.shieldHits: 2`), drawn as a bubble that cracks on the first block.
- A shield block doesn't trigger hit invulnerability or on-hit effects of the attacker.
- Toughness's shrine if shrines have schools.


## Telemetry and run summary

Record hits blocked by the shield; "Patch-up" appears under shrines by type automatically.

## Tests

- Heal to max; two hits blocked, the third lands.

## How to check (playtest)

1. Get hurt, claim Patch-up: full HP and a bubble.
2. Take two hits: no damage, the bubble cracks then pops; the third hurts.


## Not in this card

Shields from any other source.
