# No joke on shrines

Context: `Design/Quadbeblos/README.md`. Section "3. Shrines" of `Design/Rebalance/README.md` explains the banned-school loophole.

## Why

A shrine of the hero's banned school shows the hero's joke line on its level-up (e.g. Dibeblos's "Doesn't aim." under a Precision shrine). The user never wanted that: the joke belongs in the hero picker, not in the run.

## Build

- The shrine level-up subtitle never includes the hero's joke line. `ShrineSettings.LevelUpSubtitle` no longer needs the hero.
- The loophole stays exactly as it is: a banned-school shrine still fires its effect and offers that school's perks.
- The joke line stays everywhere else it's shown today (hero picker, hero wizard).

## Tests

- `ShrineTests`: the banned-school loophole test stops expecting the joke. For every hero and every shrine type, the subtitle contains no joke line.

## How to check (playtest)

1. Play Dibeblos until a Precision shrine shows up. Its level-up offers Precision perks, with no "Doesn't aim.".
2. The hero picker still shows each hero's joke.

## Not in this card

Shrine schedule, weights or effects.
