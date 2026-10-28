# Shop: borrow a hero perk, lift the ban

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Shop"; "4. Heroes".

## Why

Late-game variety: mix heroes, and finally let them do the thing they never do.

## Build

- **Borrow a hero perk**, 1 step × 10: before a run, pick another unlocked hero's hero perk to bring along (or none). The run has both hero perks.
- **Lift the ban**, one upgrade, 1 step × 20, bought once: whichever hero you play, its banned school becomes allowed (cards and shrine). Offered in the shop only after the first boss kill.


## Requires in the game

Hero perks (22–25, 39–40), hero kits (21, 38) and the shop rework (30). Hostage heroes (41) decide which perks can be borrowed; without them, any other hero's perk can.

## Telemetry and run summary

Record the borrowed hero perk and whether the ban was lifted for the run.

## Tests

- A borrowed perk works on another hero; a lifted ban makes the school and its shrine appear; lift the ban hidden before the first boss kill.

## How to check (playtest)

1. Buy borrow, play the Welder with the Virus's dash: shield and dash both work.
2. With a boss kill on the save, lift the ban appears; buy it and play Dibeblos: Precision cards show up. Play the Welder: Swift cards show up too.


## Not in this card

Other shop upgrades.
