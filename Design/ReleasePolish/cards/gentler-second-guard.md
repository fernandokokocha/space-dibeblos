# Gentler second guard

Context: `Design/ReleasePolish/README.md`. Which mob guards each shrine, and how tough it is:
`shrines.guardHp` in `Assets/Project/Resources/calibration.json` (read by `ShrineSettings.Guard`).

## Why

The user's note: the second shrine guard is too strong. The guards get tougher shrine by shrine, but
the jump from the first (a Blob) to the second (a Charger) is far too steep; the second should sit
between the first and the third.

## Build

- Make the second guard weaker than today's Charger, so the guards climb in even-feeling steps from
  the first to the last. Pick a weaker mob or a lighter multiplier, whichever reads better in play,
  and say which in the report. (Assumption: only the second guard changes.)
- Run `ruby Design/BalanceCalc/calc.rb` before and after, and put the comparison in the report (see
  `AGENTS.md`).

## Tests

- Each guard is at least as tough as the one before it, and the second is weaker than a Charger.

## How to check (playtest)

1. Start a run and reach the second shrine: its guard goes down noticeably faster than before, but
   takes longer than the first.
2. The third and fourth guards are as before.

## Not in this card

Guard touch damage, its shots, whether it moves, and shrine rewards.
