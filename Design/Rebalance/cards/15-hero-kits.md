# Hero kits: home school and Dibeblos's damage

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Heroes differ only in toughness today, and Dibeblos has nothing. Each hero should nudge a style.

## Build

- Dibeblos starts with +20% damage (`heroes[].damageBonus`, new field for every hero, 0 for the others).
- Home schools: Dibeblos Firepower, Druid Control, Welder Toughness, Virus Slippery. The home school counts as one of the hero's 3 from the start (reserving its card from level 1).
- Perks of the home school are 50% stronger for that hero (`heroes[].homeSchoolBonus: 0.5`), shown on the card.
- A signature-perk slot: each hero may have one perk only they are offered, in their home school's pool. Empty until a signature perk exists.
- The hero picker shows the home school.


## Requires in the game

Perk schools (README section 2).

## Telemetry and run summary

Record the hero's home school; the summary shows it with the schools.

## Tests

- Home school reserves a card from the first offer; +50% applies only to home perks; Dibeblos damage bonus.

## How to check (playtest)

1. Pick the Welder: the first offer already has a Toughness card; its numbers are 1.5× the usual.
2. Pick Dibeblos: the stats panel shows the damage bonus.


## Not in this card

The four signature perks; starting-trait sizes (rebalance).
