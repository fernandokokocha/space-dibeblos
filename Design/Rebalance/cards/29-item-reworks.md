# Greedy Wig and Thorns reworked

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Passive items".

## Why

No deliberate traps: Greedy Wig is weak and Thorns returns almost nothing (players take 3–10 damage per run).

## Build

- Greedy Wig: +50% XP, upgrade-gem drop chances +50% (any per-run cap still applies), −1 max HP.
- Thorns: every mob that touches you takes 3× your shot damage, at the mob's contact cooldown.
- Item descriptions updated; calculator passive values updated.


## Telemetry and run summary

Thorns damage keeps its own damage source; the Wig's extra XP and gem chance need no new record.

## Tests

- Wig XP and gem chance; Thorns damage on contact.

## How to check (playtest)

1. Greedy Wig: levels come visibly faster; one less HP.
2. Thorns: Blobs that touch you die; Brutes lose a chunk.


## Not in this card

Other items (rebalance); Toughness's special, which burns the crowd around you (card 19).
