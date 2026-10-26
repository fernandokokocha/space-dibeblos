# Virus signature: Infection

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The Virus's dodges spread through the crowd.

## Build

- When the Virus dodges a hit, the attacker is infected for 3 s: 0.5 damage/s, and mobs touching it catch it (once each). Each further pick adds 0.5 damage/s.
- Infected mobs tinted green.
- Offered only to the Virus (signature slot / Slippery if present; otherwise the Virus's normal pool).


## Telemetry and run summary

Infection damage uses its own damage source; record infections spread.

## Tests

- Infection on dodge, spread to neighbours once, per-pick damage.

## How to check (playtest)

1. Virus, take Infection, walk into a crowd: dodges turn mobs green and the green spreads.


## Not in this card

Close call; other signatures.
