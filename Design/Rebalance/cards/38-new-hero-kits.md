# Two new heroes: Developer and Politician

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Six schools, six heroes: every school is home to one hero and banned by one.

## Build

- Two new entries in `calibration.json` `heroes[]`, the same shape as card 21's:
  - **Developer:** home Precision, bans Greed, joke "Contributes to OSS.", hitbox 1.0.
  - **Politician:** home Greed, bans Control, joke "No self-control.", hitbox 1.0.
- Hero picker: six cards in a 3×2 grid instead of the hard-coded 2×2 (`PickHero.ConfigureHeroPanel`). Take the hero list from the calibration's heroes rather than a second hard-coded array (`PickHero` has two today).
- `PlayerMovement` picks the hero's appearance prefab for the two new names (art from card 37).
- Both are playable from the first run in this card; card 41 locks them.
- Hero perk text stays empty until cards 39–40.
- Run `Design/BalanceCalc/calc.rb` before and after.


## Requires in the game

Hero kits (21) and the art (37). Without the art, stop and say so; don't stand in a placeholder.

## Telemetry and run summary

Hero name is recorded already; check both new names come through.

## Tests

- Developer: no Greed card ever, Precision reserved from the first offer at +50%.
- Politician: no Control card ever, no Control Shrine, Greed reserved from the first offer.

## How to check (playtest)

1. Hero picker: six heroes, three per row, each with home, ban and joke.
2. Developer: the first offer has a Precision card at 1.5× the usual number; no Greed card all run.
3. Politician: no Control card and no Control Shrine all run.


## Not in this card

Hero perks (39, 40); locking the heroes (41).
