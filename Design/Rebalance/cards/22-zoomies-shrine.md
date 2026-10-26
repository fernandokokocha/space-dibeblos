# Zoomies shrine: 10 s invulnerable

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines".

## Why

Slippery's shrine: a safe window to fight in the crowd.

## Build

- New shrine type: invulnerable for 10 s (`shrines.zoomiesDuration: 10`), a countdown ring around the hero, the hero flashing in the last 1.5 s.
- Slippery's shrine if shrines have schools.


## Telemetry and run summary

Record hits ignored during Zoomies.

## Tests

- Invulnerable for the duration, vulnerable right after.

## How to check (playtest)

1. Claim Zoomies, walk into a Brute: no damage; the ring counts down.
2. In the last 1.5 s the hero flashes; after it, hits land again.


## Not in this card

Other shrines.
