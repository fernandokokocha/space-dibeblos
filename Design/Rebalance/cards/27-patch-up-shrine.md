# Patch-up shrine: heal and one shield

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines".

## Why

Toughness's shrine: a taste of the Welder's shield.

## Build

- New shrine type: full heal plus one shield that blocks one hit and doesn't come back.
- Reuse the Welder's shield from card 24. If it isn't built yet, build the shield here as card 24 describes, without the return.
- On the Welder, whose shield may be up already, it adds one extra block on top (two hits before the bubble pops); the extra one doesn't come back.
- Toughness's shrine if shrines have schools.

## Telemetry and run summary

Hits blocked by the shield are recorded (card 24); "Patch-up" appears under shrines by type automatically.

## Tests

- Heal to max; one hit blocked, the next lands; on the Welder, two blocks.

## How to check (playtest)

1. Get hurt, claim Patch-up: full HP and a bubble.
2. Take a hit: no damage, the bubble pops; the next one hurts.


## Not in this card

Other shrines.
