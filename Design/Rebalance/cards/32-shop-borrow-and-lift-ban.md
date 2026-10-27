# Shop: borrow a hero perk, lift the ban

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Shop"; "4. Heroes".

## Why

Late-game variety: mix heroes, and finally let them do the thing they never do.

## Build

- **Borrow a hero perk**, 1 step × 10: before a run, pick another hero's hero perk to bring along (or none). The run has both hero perks.
- **Lift the ban**, one per hero, 1 step × 10 each: that hero's banned school becomes allowed (cards and shrine). Offered in the shop only after the first boss kill.
- Each lift-the-ban upgrade plays on the hero's joke: "Dibeblos learns to aim", "The Druid makes peace with violence", "The Welder takes up cardio", "The Virus starts bulking".


## Requires in the game

Hero perks (22–25), hero kits (21) and the shop rework (30).

## Telemetry and run summary

Record the borrowed hero perk and whether the ban was lifted for the run.

## Tests

- A borrowed perk works on another hero; a lifted ban makes the school and its shrine appear; lift the ban hidden before the first boss kill.

## How to check (playtest)

1. Buy borrow, play the Welder with the Virus's dash: shield and dash both work.
2. With a boss kill on the save, the lift-the-ban upgrades appear; buy Dibeblos's: Precision cards show up.


## Not in this card

Other shop upgrades.
