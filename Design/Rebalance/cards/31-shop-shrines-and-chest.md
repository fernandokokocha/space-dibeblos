# Shop: two shrines at a time, chest choice

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Shop".

## Why

Two upgrades that turn a random reward into a decision.

## Build

- **Two shrines at a time**, 1 step × 6: every shrine appears with a second one of another allowed type beside it (~3 units apart), both guarded. Claiming one makes the other vanish. Both types count as used for the run's no-repeat rule.
- **Chest choice**, 1 step × 4: opening the chest shows two locked items to choose from instead of unlocking a random one. With one locked item left, it just unlocks it.


## Requires in the game

The shrine rework (26) and the shop rework (30).

## Telemetry and run summary

Record both shrine types offered and the one claimed; the two items offered and the one chosen.

## Tests

- Paired shrines are of different allowed types; claiming one removes the other.
- The chest offers two distinct locked items; one left → no choice.

## How to check (playtest)

1. Buy two shrines: at 2:30 two shrines stand side by side; claim one, the other fades.
2. Buy chest choice: the chest asks you to pick one of two items.


## Not in this card

Other shop upgrades.
