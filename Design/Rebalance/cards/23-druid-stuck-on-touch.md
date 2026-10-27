# Druid hero perk: mobs that touch the Druid get stuck

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The Druid hates violence: it stops fights rather than winning them. Unlike shockwave, it is set off by touch, not by a timer.

## Build

- From the start of every run, a mob that touches the Druid is stuck in place for 1 s (it can't move; it still deals its contact hit). The same mob can't be stuck again for 3 s.
- Stuck mobs show vines or roots, distinct from the freeze tint.
- Never offered as a card. Hero picker text: "Mobs that touch you are stuck for X s".


## Requires in the game

Hero kits (21) for the picker text; without it, still give the Druid the effect.

## Telemetry and run summary

Record mobs stuck.

## Tests

- A touching mob stops for the set time; the per-mob cooldown; other heroes don't get it.

## How to check (playtest)

1. Druid: let Blobs reach you: each one stops on contact, with roots, and you can walk away.


## Not in this card

Freeze (Control's perk and shrine).
