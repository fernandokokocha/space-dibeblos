# Slot 3 opens once every item is unlocked

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "1. Currency and unlocks → Unlock pool".

## Why

A final unlock close to a decent player's first win, and a reason to keep chasing chests until then.

## Build

- When every unlockable item is unlocked, slot 3 of the loadout opens.
- Slot 3 holds a second passive item, different from slot 2's; both apply in the run.
- Until then it shows LOCKED, as today. The run summary, history and telemetry list both passives.


## Telemetry and run summary

The run's items list and the summary show both passives.

## Tests

- Slot 3 locked while any item is locked, open once all are; two passives apply together (e.g. Armor Plate + Glass Cannon).

## How to check (playtest)

1. With items still locked: slot 3 says LOCKED.
2. With everything unlocked: slot 3 opens; pick two different passives.
3. In the run, both effects work (check the stats panel).


## Not in this card

What unlocks the items.
