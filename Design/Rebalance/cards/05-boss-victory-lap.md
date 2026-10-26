# Victory lap after the boss dies

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "1. Currency and unlocks → Boss kill".

## Why

The boss drops rewards; the player needs a moment to collect them, and the win should feel like a win.

## Build

- When the boss dies: every other mob dies at once without dropping anything, and spawning stops.
- Whatever the boss drops stays on the ground; the player has 10 seconds (`boss.victoryLap: 10`) to collect it, with a visible countdown.
- Then the run ends as a success and the summary opens. If the game opens a reward screen on boss death today, it opens at the end of the lap instead.


## Telemetry and run summary

Record the victory lap: time of boss death and whether the boss's drops were collected.

## Tests

- On boss death: mobs cleared with no drops; the run ends after the lap, not before.

## How to check (playtest)

1. Kill the boss (dev save with strong upgrades helps).
2. Every mob vanishes; nothing drops from them.
3. The boss's drops are there; you have 10 s with a countdown; then the summary says you won.


## Not in this card

Boss fight changes; what the boss drops.
