# Readable projectiles

Context: `Design/UIRedesign/README.md`, "Draw order" and "Decisions".

## Why

In a busy fight, enemy projectiles get lost among mobs, gems and effects. The shrine guards'
projectiles are the worst: too small for how much they hurt.

## Build

- **Shrine guards' projectiles get bigger**, and so do their hitboxes: the hitbox follows the sprite.
  Pick the new size and put it in `calibration.json`.
- **Enemy projectiles stand out**: give them a contrast no mob, pickup or effect has (outline, a
  bright core, a short trail). One rule for all of them, so the player learns "this hurts".
- Player projectiles stay as they are, except where they look so much like enemy ones that the two
  can be confused.
- Hitbox changes are a balance change: if `Design/BalanceCalc/calc.rb` models them, run it before
  and after and put the comparison in the report. If it doesn't, say so.

## Tests

The shrine guard projectile's hitbox scales with its configured size.

## How to check (playtest)

1. Fight a shrine guard: its projectiles are clearly bigger, and a near miss that looks like a hit is
   a hit.
2. Survive a dense wave at 4:00+: every enemy projectile can be spotted at a glance.

## Not in this card

New projectile types; damage numbers.
