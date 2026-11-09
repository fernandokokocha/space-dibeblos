# More projectiles

Context: `Design/Quadbeblos/README.md`. The design and every number: `Design/Quadbeblos/perk-rework.md`, sections "Weapons" and "Hero perks" (the fan). Volleys are built in `Weapon.cs`; levels in `WeaponLevels.cs` and `HeroLevels.cs`.

## Why

Projectiles are fun, and they make meta levels feel like real power. Weapon levels give every hero extra shots, Dibeblos included: he no longer has extra projectiles of his own.

## Build

- **Weapon levels add projectiles** at the levels in "Weapons", for every weapon: extra bullets, beams, grenades and dogs. An extra dog or grenade behaves like the first one.
- **The fan:** it replaces Dibeblos's own fan settings and his level bump (the fan narrowing). Shots spread at a fixed angle apart up to a total maximum spread, then bunch up inside it. Both are calibration values.
- The Magic Mirror doubles the whole volley.
- Level descriptions in the loadout and the picker say what the next level gives, projectiles included.
- Telemetry and run summary: record the projectile count per run if they don't already.
- Calibration: follow "Conventions for every card" in `Design/Rebalance/README.md`.

## Tests

- Shot count for every weapon level, with and without the Mirror, the same for every hero.
- Fan angles: shots stay the fixed angle apart until the maximum spread, then share it evenly; the middle shot points at the target.
- Extra grenades and dogs each hit like the first one.

## How to check (playtest)

1. Raise a weapon to level 3 and to level 5 (save editing in the project memory). One, then two extra shots.
2. Play Dibeblos and another hero with the same weapon at level 5. Both fire three shots, inside the maximum spread.
3. Equip the Magic Mirror. The whole volley doubles.
4. Try the Dog Launcher and the Plasma Grenade at level 5. Several dogs and grenades fly out.

## Not in this card

Hero-level stats; balancing the extra damage (the rebalance run).

Run `ruby Design/BalanceCalc/calc.rb` before and after and put the comparison in the report.
