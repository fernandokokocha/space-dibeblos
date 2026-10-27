# Dibeblos hero perk: shoots faster while standing still

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Dibeblos doesn't aim; he plants his feet and sprays. Moving or standing becomes a choice.

## Build

- From the start of every run, while Dibeblos doesn't move, attack speed ramps up to 2× over 1.5 s. Moving drops it back at once.
- A visible tell when at full speed (e.g. the hero glows or the gun shakes).
- Never offered as a card. Hero picker text: "Shoots faster while standing still".
- Run `Design/BalanceCalc/calc.rb` before and after; model it as half the time standing if simple, otherwise note that it isn't modelled.


## Requires in the game

Hero kits (21) for the picker text; without it, still give Dibeblos the effect.

## Telemetry and run summary

Record time spent at full speed.

## Tests

- The ramp over time standing; reset on movement; other heroes don't get it.

## How to check (playtest)

1. Dibeblos: stand still, shots speed up and the tell shows; move, they slow at once.


## Not in this card

Other heroes.
