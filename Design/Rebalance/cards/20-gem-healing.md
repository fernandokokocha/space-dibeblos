# Greed special: gems heal

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Greed).

## Why

Gives Greed something to do inside the run, and a healing source anyone can reach: no hero bans Greed.

## Build

- New Greed special: every 20 gems picked up heal 1 HP; each further pick at a later 5th level lowers it by 5 (to at least 5).
- A small counter is not needed; show a green "+1" on the hero when it heals.
- Card text: "Every X gems picked up heal 1 HP".

## Telemetry and run summary

Record HP healed by gems.

## Tests

- Heals every N gems; repeat picks lower N; never above max HP.

## How to check (playtest)

1. Get hurt, take it, collect gems: HP comes back every 20 gems.


## Not in this card

Other Greed perks.
