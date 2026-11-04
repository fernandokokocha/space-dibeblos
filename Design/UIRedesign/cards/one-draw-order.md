# One draw order

Context: `Design/UIRedesign/README.md`, "Draw order".

## Why

Things draw over each other at random. Chests and the hero's bars float over the level-up panel,
and projectiles disappear behind mobs and effects just when the player needs to see them.

## Build

- Put every world object and UI canvas into the order in the README, with named sorting layers (or
  one place that defines the order), not per-prefab numbers.
- Check every prefab that draws: hero, mobs, boss, projectiles (player, mob, boss, shrine guards),
  pickups, chests, shrines, effects (shockwaves, areas, pops), world-space bars, HUD, panels.
- The hero's bars are always visible above mobs and projectiles, and always below panels.
- List in the report what was where before, so the playtest knows what changed.

## Tests

If the order is defined in one place: a test that every projectile prefab and every panel uses the
expected layer. If there's no sensible test, say so in the report.

## How to check (playtest)

1. Level up while standing next to a chest, in a crowd: the level-up panel covers the chest, the
   mobs and the hero's bars completely.
2. Stand in a dense crowd with a Spitter shooting: its projectiles stay visible over the mobs.
3. Open TAB and pause during a fight: nothing from the world draws over them.

## Not in this card

Projectile size and contrast; how the bars look.
