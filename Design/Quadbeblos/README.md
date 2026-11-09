# Quadbeblos — playtest fixes and the perk rework (agreed 2026-11-09)

The user's notes after playing the 0.9 build. Everything here ships in one release. Every card in
`cards/` starts by reading this file.

## Two halves

- **Cards** (`cards/`): fixes and the run history. They can be built now, in parallel.
- **Two design sessions**, each a prompt for an interactive session with the user:
  - `stats-panel-discussion.md`: the TAB stats panel, iterated as a mockup;
  - `balance-discussion.md`: the perk rework. It covers the whole perk list, schools, heroes,
    levels, weapons and items, and ends in a rebalance. It writes `perk-rework.md`, and its cards
    are written from that afterwards.

## Order

| track | cards | can start |
|---|---|---|
| fixes | No joke on shrines · Mob crowd movement · Snappier shockwave · Druid head · Welder speed | now, in parallel |
| TAB | Run history redesign · the TAB panel card from `stats-panel-discussion.md` | history now (mockup first); the panel after its session |
| perk rework | written from `perk-rework.md` | after the session |

Snappier shockwave and Mob crowd movement both touch how mobs get pushed. Whichever is built second
starts from the other's merged code.

The perk rework's final rebalance comes last, after everything else is merged, so its numbers are
tuned against the finished game.

## Conventions

The conventions in `Design/Rebalance/README.md` ("Conventions for every card") and the look and
mockup rules in `Design/UIRedesign/README.md` still hold.
