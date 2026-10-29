# Firepower: every 5th shot is a big one

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Firepower).

## Why

Firepower's third normal perk, replacing the leftover-damage jump. You can see it and feel it: every few shots, a big one. Its knockback gives Firepower a little safety, its second job next to range.

## Build

- New normal Firepower perk. Every 5th shot (a volley counts as one shot) is a big one: +50% damage per pick (rarity and home bonus apply; picks add up), and every mob it hits is knocked back 1.5 units.
- Counts across weapons the same way: the Beam's bullet, the Laser's beam, the Grenade's blast, the Dog's fetch hit. With more projectiles or the Magic Mirror, the whole volley is big.
- A big shot looks big: the projectile (or blast, or beam) drawn about 1.6× its size and brighter. Its hitbox doesn't change.
- A big shot can still crit; the two multiply.
- Card text: "Every 5th shot is a big one: +X% damage, knocks mobs back".
- Add it to `Design/BalanceCalc/calc.rb` as an offensive perk (average damage × (1 + bonus / 5)); run it before and after.

## Requires in the game

Card 45 (range in Firepower). Without it, just add this perk to Firepower.

## Telemetry and run summary

Record big shots fired. Their damage stays the weapon's damage source.

## Tests

- Shots 1–4 are normal, shot 5 is big, shot 10 is big.
- Big-shot damage is hit damage × (1 + summed bonus); a big shot knocks a mob back by the set distance.
- A volley of three projectiles counts as one shot.

## How to check (playtest)

1. Take it, shoot a line of Blobs: every 5th shot is visibly bigger and shoves mobs back.
2. Plasma Grenade: every 5th blast is bigger-looking and pushes the crowd out.
3. Take it again: the card's % grows.

## Not in this card

Other Firepower perks; final numbers (card 52).
