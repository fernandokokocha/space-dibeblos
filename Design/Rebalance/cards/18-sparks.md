# Welder signature: Sparks

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The tank turns getting hit into damage.

## Build

- Every hit the Welder takes sprays sparks: mobs within 2.5 units burn for 1 damage over 2 s; each further pick adds +1.
- Visible sparks.
- Offered only to the Welder (signature slot / Toughness if present; otherwise the hero's normal pool).


## Telemetry and run summary

Sparks damage uses its own damage source.

## Tests

- Burn on hit taken, radius, per-pick damage.

## How to check (playtest)

1. Welder, take Sparks, stand in Blobs: each hit sprays sparks and the Blobs around die.


## Not in this card

Other signatures; Thorns.
