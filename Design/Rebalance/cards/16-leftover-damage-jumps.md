# Firepower: leftover damage jumps to the nearest mob

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Firepower).

## Why

Replaces the boring big-mob damage perk with one you can see.

## Build

- New normal Firepower perk. When a hit kills a mob, the damage left over (hit damage minus the HP it had) jumps to the nearest mob within ~3 units: 30% of it at the first pick, +30% per further pick.
- A short zap line from the dead mob to the next one.
- The jump is a hit of its own: it can kill and jump again, but never crits.
- It adds to the Dog Launcher's second hit on purpose; don't prevent the overlap.
- Card text: "Damage left over from a kill jumps to the nearest mob (X%)".
- Add it to `Design/BalanceCalc/calc.rb`; run it before and after.

## Telemetry and run summary

Its damage gets its own damage source.

## Tests

- Leftover damage × the pick's share reaches the nearest mob in range, none if no mob is in range.
- A jump that kills jumps again.

## How to check (playtest)

1. Take it, shoot Blobs in a crowd: a zap jumps from each kill to a neighbour.
2. With the Dog Launcher, the second hit and the jump both happen.


## Not in this card

Other Firepower perks.
