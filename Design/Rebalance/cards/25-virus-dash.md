# Virus hero perk: dash

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The dash is the coolest move in the game; it is now only the Virus's, and it doesn't get upgrades.

## Build

- The Virus starts every run with the dash card 10 built: ~3 units on Space, 4 s recharge, the recharge indicator near the hero. Fixed values; the per-pick upgrade is removed.
- Other heroes have no dash (except one charge from the Zoomies shrine, card 28).
- Hero picker text: "Dash on Space".


## Requires in the game

Card 15 took the dash out of the perk pools.

## Telemetry and run summary

Dashes used are recorded already.

## Tests

- The Virus can dash from the start; other heroes can't.

## How to check (playtest)

1. Virus: Space dashes from the first second; the indicator shows the recharge.
2. Any other hero: Space does nothing.


## Not in this card

Close call; other heroes.
