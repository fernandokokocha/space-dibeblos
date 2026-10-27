# Toughness special: getting hit burns the crowd

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Toughness).

## Why

The tank turns getting hit into damage. This was the Welder's signature perk; it is now Toughness's special, for anyone.

## Build

- New Toughness special: every hit you take sprays sparks: mobs within 2.5 units burn for 1 damage over 2 s. Once per run.
- A hit blocked by a shield sprays sparks too.
- Visible sparks.
- Card text: "Every hit you take burns the mobs around you".

## Telemetry and run summary

Its damage gets its own damage source.

## Tests

- Burn on hit taken and on hit blocked; radius.

## How to check (playtest)

1. Take it, stand in Blobs: each hit sprays sparks and the Blobs around die.


## Not in this card

Thorns (it hits only the mob that touched you).
