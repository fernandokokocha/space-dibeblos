# Quadbeblos — playtest fixes and the perk rework (agreed 2026-11-09)

The user's notes after playing the 0.9 build. Everything here ships in one release. Every card in
`cards/` starts by reading this file.

## Two halves

- **Cards** (`cards/`): fixes and the run history. They can be built now, in parallel.
- **Two design sessions**, each a prompt for an interactive session with the user:
  - `stats-panel-discussion.md`: the TAB stats panel, iterated as a mockup;
  - `balance-discussion.md`: the perk rework. It covers the whole perk list, schools, heroes,
    levels, weapons and items, and ends in a rebalance. It wrote `perk-rework.md` (2026-11-09),
    and the perk-rework cards are written from it.

## Order

| track | cards | can start |
|---|---|---|
| fixes | No joke on shrines · Mob crowd movement · Snappier shockwave · Druid head · Welder speed | now, in parallel |
| TAB | Run history redesign · the TAB panel card from `stats-panel-discussion.md` | history now (mockup first); the panel after its session |
| perk rework | Perks and limits · More projectiles · Hero levels and the Politician · Currency cap | now, in parallel |
| | Area icon | after Perks and limits (the card texts change there first) |
| | Teach the calculator | after the four above are merged (it reads their calibration) |
| | Calibration run | last, after everything else is merged and the calculator is taught |

Snappier shockwave and Mob crowd movement both touch how mobs get pushed. Whichever is built second
starts from the other's merged code. More projectiles, Hero levels and the Politician, and Perks and
limits (Dibeblos's hero perk) all touch `HeroLevels.cs`; the same rule applies.

The perk rework's final rebalance is the Calibration run card. It comes last, so its numbers are
tuned against the finished game; its starting points are the "Left to the rebalance run" section
of `perk-rework.md`.

## Conventions

The conventions in `Design/Rebalance/README.md` ("Conventions for every card") and the look and
mockup rules in `Design/UIRedesign/README.md` still hold.
