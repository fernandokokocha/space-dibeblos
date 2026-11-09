# Teach the calculator

Context: `Design/Quadbeblos/README.md`. What it must learn: `Design/Quadbeblos/perk-rework.md`, section "Before the rebalance run: teach the calculator". The calculator: `Design/BalanceCalc/` and its README.

## Why

The rebalance run tunes the game with the calculator, and the calculator can't judge school builds today. It picks from damage perks of every school, ignores bans, gives the Welder and the Virus identical runs, skips Precision's home bonus, models no shrines, and doesn't know this rework.

## Build

- Everything listed in that section, in `calc.rb` and in `model.js` alike.
- Focused picking follows the real offer rules, and the output can show each of a hero's school builds.
- It reads every new value from `calibration.json`, not from constants, except where its README already says why not.
- The README's model description and its findings section get an entry for this change, with the before and after.
- `check_parity.rb` is green.

## Tests

- `ruby check_parity.rb` passes.
- A hero never picks a perk from its banned school; the Welder and the Virus give different results.
- Each school build of a hero is reported separately.

## How to check

1. `ruby calc.rb --hero Welder` and `--hero Virus` give different numbers.
2. Open `index.html`. It shows the school builds and still draws all charts.
3. Put the before and after for all six heroes in the report.

## Not in this card

Tuning any game number; survival modelling.
