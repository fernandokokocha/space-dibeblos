# Calibration run

Context: `Design/Quadbeblos/README.md`. What is open: `Design/Quadbeblos/perk-rework.md`, section "Left to the rebalance run". The targets: `Design/Rebalance/README.md`, "Stage targets" and "Conventions for every card". The calculator: `Design/BalanceCalc/` and its README.

## Why

The perk rework settled the structure but not the numbers. Every value in it is a starting guess, and so is what the levels give: which weapon levels add projectiles, how many levels there are, and what each one adds. This card works them out with the calculator instead.

## What is fixed

- **A Blob dies in one hit**: from any weapon's first hit, at level 1, with no perks. Laser hits after a pierce and the Dog's second bite don't count.
- Everything else may change: mob, XP, wave, perk, shrine, chest and currency numbers, and what each level gives, how many levels there are and what they cost.

## Targets

- The stage targets in `Design/Rebalance/README.md`, moved to the runs where the currency actually arrives (about 1.6 per run): "Run ~12" becomes about run 20 (≈ 30 currency) and "Run ~30" about run 45 (≈ 75 currency).
- The balance checks listed under them: weapons, schools, all six heroes, all 36 school builds, no dominant loadout.
- Tune against the calculator as it is. It is an optimistic upper bound (every gem collected, no player error); that is accepted. Don't scale its numbers by the old telemetry, which comes from before the rework.

## Build

Work in this order, so mob strength and level power aren't tuned against each other:

1. **The level-1 game.** With everything at level 1, tune mob HP, spawn rates and XP until the Run 1 target holds, with the one-hit Blob.
2. **The power gap.** Measure how much stronger a run-20 and a run-45 kit must be than a run-1 kit to meet their targets.
3. **The levels.** Let the calculator choose what the hero, weapon and item levels give so they close that gap: at which weapon levels projectiles come, damage per level, number of levels and costs. Compare several level tables and keep the one that lands best; say why in the report.
4. **Fairness.** Check the balance checks across weapons, schools and all 36 builds; trim outliers. Keep perks small enough that the limits in `perk-rework.md` stay hard to reach.
5. Put every final number in `calibration.json`, following "Conventions for every card".

If the chosen level table needs something the game can't express through `calibration.json` (for example a different number of levels when the shop or saves assume five), don't build it: keep the best table that fits, and recommend the other in the report with its numbers.

## Report

- Before and after for all six heroes from `ruby Design/BalanceCalc/calc.rb`.
- The level tables compared in step 3, and the chosen one.
- Every setting changed and every one deliberately left, with a reason per group.
- Every assumption made where the targets left a choice open.
- What to feel for in the playtest, minute by minute, for a run-1, a run-20 and a run-45 save.

## Tests

- Calibration tests and `ruby Design/BalanceCalc/check_parity.rb` green.
- A test that every weapon's first hit at level 1 kills a Blob.

## How to check (playtest)

1. Fresh save: Blobs die in one hit; fast levels for the first minutes; you die between 4:00 and 6:00, and a run past 5:00 leaves with currency or the chest.
2. A ≈ 30-currency save (a favourite hero, weapon and item maxed): a level every 20–30 s, ahead of the waves between 4:00 and 7:00, you reach the boss, and the kill takes good play.
3. A ≈ 75-currency save: the boss dies without much effort.
4. Raise a weapon through its levels: the extra projectiles arrive at the levels the report says.

## Not in this card

New mechanics; survival modelling; a shop change for a different number of levels (recommend it instead).
