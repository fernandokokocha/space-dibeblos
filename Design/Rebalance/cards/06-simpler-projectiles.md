# Every projectile hits equally hard

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Simpler projectiles".

## Why

Side projectiles at 20% damage, plus crit and lifesteal only on the first one, are two rules most players never understand. Equal projectiles make damage perks multiply every shot.

## Build

- Every projectile deals full damage and carries crit and lifesteal.
- Remove the "+X% secondary projectiles damage" perk and `player.secondaryProjectileDamage`.
- Remove the "projectiles with effect" and "max projectiles" meta upgrades. Points a save spent on them return to the player as unspent.
- Max projectiles is a fixed safety cap, `player.maxProjectiles: 5`.
- Update the calculator (`calc.rb`, `model.js`) to equal projectiles and keep `check_parity.rb` green.


## Telemetry and run summary

The meta-upgrade snapshot drops `maxProjectiles` and `projectilesWithEffects`; bump the telemetry version.

## Tests

- Side projectiles deal the main projectile's damage, can crit and heal.
- A save with points in the removed upgrades gets them back.

## How to check (playtest)

1. Take "+1 projectile" twice: the side shots kill Blobs as fast as the main one.
2. With crit perks, crit numbers appear on side shots too.
3. The upgrades panel no longer lists the two projectile upgrades, and your points add up.


## Not in this card

Where the projectile perk sits in the perk system; shop costs.
