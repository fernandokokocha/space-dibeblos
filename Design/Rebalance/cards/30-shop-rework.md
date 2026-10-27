# Shop: no stat upgrades; head start and choosing your second school

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Shop".

## Why

The shop repeated perks and hero traits. It should sell things a perk can't give.

## Build

- Remove every stat upgrade: luck, pull range, XP gain, max HP, movement speed, HP regen (and anything left of "projectiles with effect" and "max projectiles"). Keep rerolls.
- Each upgrade has its own cost per step (`upgrades[].cost`).
- New: **head start**, 3 steps × 3: each step, the run starts with one free level-up offering only home-school perks.
- New: **choose your second school**, 1 step × 6: before the run, the player picks one of the hero's allowed schools; it counts as held from level 1.
- Rerolls: 5 steps × 1.
- Saves: all spent points return as unspent on the first load after this change.
- Run `Design/BalanceCalc/calc.rb` before and after (the shop stat upgrades leave the model).


## Requires in the game

Hero kits (21) for home and banned schools; without them, head start offers any school and the choice lists all six.

## Telemetry and run summary

The meta-upgrade snapshot loses the stat upgrades and gains the new ones; record points spent per upgrade and the chosen second school; bump the telemetry version.

## Tests

- Costs and caps; spending and refunding; the reset of spent points.
- Head start gives N free home-school picks; the chosen school reserves a card from level 1 and can't be the banned one.

## How to check (playtest)

1. Open the upgrades panel: only rerolls, head start and second school (plus 31–32 when built), each with its cost.
2. Buy a head start step: the run opens with a home-school pick.
3. Buy the second school, pick Greed: the first offer has a home card and a Greed card.
4. An old save shows all its points unspent.


## Not in this card

Two shrines, chest choice (31); borrowed hero perk, lifting the ban (32).
