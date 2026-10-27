# Hero kits: home school, banned school, joke line

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Each hero should push a style: one school it leans on, one it can never take, and a joke about the second.

## Build

- Home schools: Dibeblos Firepower, Druid Control, Welder Toughness, Virus Swift. The home school counts as one of the hero's 3 from the start (reserving its card from level 1). Its perks are 50% stronger for that hero (`heroes[].homeSchoolBonus: 0.5`), shown on the card.
- Banned schools (`heroes[].bannedSchool`): Dibeblos Precision, Druid Firepower, Welder Swift, Virus Toughness. A banned school's cards never appear for that hero, in normal and special offers alike.
- Joke lines, shown in the hero picker next to the banned school: Dibeblos "Doesn't aim.", Druid "Hates violence.", Welder "Doesn't do cardio.", Virus "Doesn't bulk."
- The hero picker shows home school, banned school with its joke, and the hero perk's text (empty until cards 22–25).
- Remove the starting stat traits: the Druid's movement speed, the Welder's HP and armor, the Virus's dodge (set them to 0; drop the fields if nothing else uses them). The Virus keeps its small hitbox.
- Run `Design/BalanceCalc/calc.rb` before and after.


## Requires in the game

Perk schools (README section 2).

## Telemetry and run summary

Record the hero's home and banned school; the summary shows the home school with the schools.

## Tests

- Home school reserves a card from the first offer; +50% applies only to home perks.
- A banned school never appears, even before you hold three schools.

## How to check (playtest)

1. Hero picker: each hero shows home school, banned school and its joke.
2. Welder: the first offer has a Toughness card at 1.5× the usual number; no Swift card all run.
3. Dibeblos: no Precision card all run.


## Not in this card

Hero perks (22–25); banned shrines (26).
