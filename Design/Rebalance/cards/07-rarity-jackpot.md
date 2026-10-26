# Rarity as a jackpot

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Rarity".

## Why

Perks feel like small "+5%"s. Rare and Epic should feel like a win.

## Build

- `rarity.rareMultiplier: 3`, `rarity.epicMultiplier: 6` (were 2 and 3).
- Every perk's card text shows the multiplied value, including perks with their own rarity handling (projectiles, dodge).
- Run the calculator before and after.


## Telemetry and run summary

Rarity is recorded per offer already; nothing new.

## Tests

- Each perk at each rarity applies and displays base × 1 / 3 / 6.

## How to check (playtest)

1. Level up until a Rare and an Epic appear: their numbers are 3× and 6× the Common one.
2. Picking an Epic damage perk is visibly stronger in the stats panel.


## Not in this card

Rarity chances; luck.
