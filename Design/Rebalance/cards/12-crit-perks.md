# Crit knockback and crit-kill pop

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Precision).

## Why

Precision gets a third normal perk and a visible leap.

## Build

- Crits knock back: a critical hit pushes the mob ~1 unit back; +1 unit per pick.
- Special: a crit kill pops like a small grenade, dealing 50% of the hit to mobs within 1.2 units. Once per run.
- Precision school if the game has schools; otherwise normal pool / special offer.


## Telemetry and run summary

Crit-kill pop damage uses its own damage source.

## Tests

- Knockback only on crits; pop only on crit kills, radius and damage.

## How to check (playtest)

1. With crit chance and knockback: crits shove mobs back.
2. With the pop: crit kills burst and chip their neighbours.


## Not in this card

Crit chance and multiplier values.
