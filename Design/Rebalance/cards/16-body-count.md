# Dibeblos signature: Body count

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Progress you can watch climb inside a run.

## Build

- Every 25 kills give +3% damage for the rest of the run; each further pick adds +3% per 25 kills.
- A small kill counter on the HUD, flashing on each step.
- Offered only to Dibeblos (the signature slot / Firepower if the game has those; otherwise the hero's normal pool).


## Telemetry and run summary

Record the Body count bonus reached; the summary shows the kill count.

## Tests

- Bonus per 25 kills, per pick; never offered to others.

## How to check (playtest)

1. Dibeblos, take Body count: the counter appears; at 25 kills damage rises (stats panel).
2. Other heroes never see it.


## Not in this card

Other signatures.
