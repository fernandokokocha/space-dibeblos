# Precision special: crits heal

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Precision).

## Why

Lifesteal's new home, and the main healing for heroes without Toughness.

## Build

- New Precision special: every crit heals 1 HP, at most once every 3 s. Once per run.
- A small green "+1" on the hero.
- Card text: "Crits heal X HP (at most once every Y s)".

## Telemetry and run summary

Record HP healed by crits.

## Tests

- A crit heals; a second crit inside the cooldown doesn't; never above max HP.

## How to check (playtest)

1. Take crit chance, get hurt, take this at a 5th level: HP comes back as you crit, no faster than every 3 s.


## Not in this card

Other Precision perks.
