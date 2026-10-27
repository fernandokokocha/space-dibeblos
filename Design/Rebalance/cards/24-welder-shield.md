# Welder hero perk: a shield that comes back

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The tank's identity, now that its HP and armor bonus are gone. Also builds the game's shield, which the Toughness Shrine reuses.

## Build

- A shield: a visible bubble that blocks one hit completely, then pops.
- The Welder starts every run with one. It comes back after 8 s without being hit (any hit, blocked or not, restarts the wait).
- A blocked hit doesn't trigger hit invulnerability, but does count as a hit taken for on-hit effects (e.g. Toughness's sparks).
- Never offered as a card. Hero picker text: "A shield blocks one hit, and comes back after X s without being hit".


## Requires in the game

Hero kits (21) for the picker text; without it, still give the Welder the shield.

## Telemetry and run summary

Record hits blocked by the shield.

## Tests

- One hit blocked; the shield returns after the wait; a hit during the wait restarts it.

## How to check (playtest)

1. Welder: the bubble is there at the start; touch a Blob, it pops with no damage.
2. Stay clear for 8 s: it comes back. Get hit during the wait: it takes longer.


## Not in this card

The Toughness Shrine (27).
