# Shrines during the boss fight

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "6. Boss".

## Why

A positive choice mid-fight: stop damaging to claim a shrine, or keep going.

## Build

- While the boss is alive, a shrine appears every 60 s (`shrines.bossFightInterval: 60`).
- The shrine deck (the hero's allowed types) reshuffles when every type has appeared.
- Guards use the last shrine's guard HP.


## Telemetry and run summary

Shrines during the fight are recorded like any shrine, marked as boss-fight shrines.

## Tests

- Shrines spawn during the fight on schedule; deck reshuffle.

## How to check (playtest)

1. Fight the boss for 2+ minutes: a shrine appears each minute; claiming it works as usual.


## Not in this card

Shrine rewards.
