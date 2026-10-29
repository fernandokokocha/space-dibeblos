# Rebalance every number

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: all, especially "Stage targets".

## Why

All the new systems need numbers that make the two curves work.

## Build

- Revisit every value in `calibration.json`: XP drops and curve, perk values and weights, mob HP and spawn rates (stronger mobs, as the playtest feedback asks), elites, boss and its events, shrine timing and guards, currency and chest rates, hero perks, items, level costs and level values (30–32).
- Tune toward "Stage targets" using `Design/BalanceCalc/` for what it models; extend the calculator only where a new mechanic is simple to model (equal projectiles, rarity, home bonus, the big shot, first-hit crits).
- Check: weapons within 1.3× crowd / 1.5× boss; all six heroes can finish; each of every hero's 6 school builds survivable (36 builds); a slow player reaches a boss kill around run 30 with the levels ≈ 75 currency buys; Dibeblos, the Virus, the Developer and the Politician survive the boss's big hit; the duck and the side-switching are neither dead nor dominant; no dominant loadout; every item worth picking.
- Report: before/after curves; every setting changed and every one deliberately left, with a reason per group; where the runs in `Design/Telemetry/runs/` disagree with the model; what to feel for in the playtest, minute by minute, for a run-1 save and a run-12 save.


## Telemetry and run summary

Check every field still makes sense with the final numbers; note in the report anything the playtest can't be judged on without new telemetry.

## Tests

- Calibration tests still green; parity check green.

## How to check (playtest)

1. Fresh save: you die between 2:00 and 4:00.
2. A ~30-currency save (a favourite hero, weapon and item near level 5): levels every 20–30 s, ahead of the waves between 4:00 and 7:00, caught again before 10:00.
3. A ~75-currency save: the boss dies without much effort.


## Not in this card

New mechanics.
