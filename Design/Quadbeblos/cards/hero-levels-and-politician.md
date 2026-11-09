# Hero levels and the Politician

Context: `Design/Quadbeblos/README.md`. The design and every number: `Design/Quadbeblos/perk-rework.md`, section "Heroes". Hero levels are in `HeroLevels.cs`; the Politician's switch in `PoliticianSwitchRuntime.cs`, `Mob.cs` and `DealDamage.cs`.

## Why

Hero levels only move one number of the hero perk today, which feels small. Each level now also gives a stat from the hero's home school. And the Politician's switched mob should be its ally: nothing the Politician deals should hurt it.

## Build

- **Each hero level from 2 up adds the home-school stat** listed in "Hero levels", on top of the hero perk's change. Level 1 is the base hero.
- The level-up button's description names both: the stat and the perk change.
- **Nothing the Politician deals hurts a switched mob**: weapon hits, blasts, pops, burn, zap and the Pet Rock all pass it by. The switched mob still hurts other mobs and gets hurt by them.
- Telemetry: no new damage source; record hero-level stats if the run record doesn't already show the hero's level.
- Calibration: follow "Conventions for every card" in `Design/Rebalance/README.md`.

## Tests

- For every hero, the stat at each level matches the design, and level 1 has none.
- A switched mob takes no damage from any of the Politician's damage sources, and still takes damage from other mobs.
- Each level-up description fits its button with the longest real text (UI text rules in `AGENTS.md`).

## How to check (playtest)

1. Level the Welder to 3 (save editing in the project memory). Max HP is higher at the start of a run.
2. Look at each hero's level-up button. It names the stat and the perk change.
3. Play the Politician and let a mob switch. Shoot through it: it takes nothing. It still fights other mobs.

## Not in this card

Dibeblos's hero perk itself (it changes with the perks); final stat sizes (the rebalance run).

Run `ruby Design/BalanceCalc/calc.rb` before and after and put the comparison in the report.
