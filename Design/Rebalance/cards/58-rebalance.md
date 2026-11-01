# Rebalance every number

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: all, especially "Stage targets".

## Why

All the new systems need numbers that make the two curves work.

## Targets from the user (2026-11-01)

These replace the README's "Stage targets" and the checks below wherever they disagree.

- **No levels bought (fresh save): the run ends around 4:00–6:00**, not 2:00–4:00. The first run should already see the middle of the game.
- **Every decent run gives something.** A run past 5:00 (and most runs should get that far) always earns at least one level-up's worth of currency or the chest. Re-check the currency guarantee (4:00) and the chest timing (from 6:00) against the longer fresh run.
- **A maxed kit reaches the boss, but beating it takes skill.** Hero, weapon and item all at level 5 (12 level-ups, 30 currency at 1/2/3/4; more in practice, since players spread levels while experimenting) should almost always get to the boss fight. Killing the boss should still need good play.
- **Item slots.** Tune with one passive item slot as the baseline. A second (and later a third) is fun: easier runs and more build combinations. Measure how much a second item adds, and recommend in the report how many slots there should be and when each opens (today slot 3 opens once all 8 items are unlocked). Don't build new slots in this card.

## Build

- Revisit every value in `calibration.json`: XP drops and curve, perk values and weights, mob HP and spawn rates (stronger mobs, as the playtest feedback asks), elites, boss and its events, shrine timing and guards, currency and chest rates, hero perks, items, level costs and level values (30–32).
- Tune toward "Stage targets" using `Design/BalanceCalc/` for what it models; extend the calculator only where a new mechanic is simple to model (equal projectiles, rarity, home bonus, the big shot, first-hit crits).
- Firepower and Precision are the two damage schools (cards 52, 53, 53b). Precision as it stands falls behind on big targets: only its crit perk helps on the boss. A rough model (20 picks in the school, 4 specials, Beam level 1) put the new Firepower at 5.3× on a Brute and 3.8× on the boss, and Precision at 3.7× / 2.2×. Raising the crit perk to +8% chance and +30% multiplier per pick brought Precision to 7.4× / 4.5×. Start there.
- Check: weapons within 1.3× crowd / 1.5× boss; Firepower (without Dibeblos) and Precision within 1.3× of each other on crowds and on the boss; other schools clearly below both on damage; all six heroes can finish; each of every hero's 6 school builds survivable (36 builds); a slow player reaches a boss kill around run 30 with the levels ≈ 75 currency buys; Dibeblos, the Virus, the Developer and the Politician survive the boss's big hit; the duck, the side-switching and the shield pop (card 57b) are neither dead nor dominant; Dibeblos (its extra projectile is its only bonus) leads the heroes on damage (three shots), but by less than ~2.5×; the Firepower special's standing still is worth taking for any Firepower hero; gem pops and rerolls are each worth a Greed pick but don't make Greed a damage school; no dominant loadout; every item worth picking.
- Report: before/after curves; every setting changed and every one deliberately left, with a reason per group; where the runs in `Design/Telemetry/runs/` disagree with the model; what to feel for in the playtest, minute by minute, for a run-1 save and a run-12 save.


## Telemetry and run summary

Check every field still makes sense with the final numbers; note in the report anything the playtest can't be judged on without new telemetry.

## Tests

- Calibration tests still green; parity check green.

## How to check (playtest)

1. Fresh save: you die between 4:00 and 6:00, and a run past 5:00 leaves with currency or the chest.
2. A ~30-currency save (a favourite hero, weapon and item at level 5): levels every 20–30 s, ahead of the waves between 4:00 and 7:00, and you reach the boss. The kill takes good play.
3. A ~75-currency save: the boss dies without much effort.


## Not in this card

New mechanics.
