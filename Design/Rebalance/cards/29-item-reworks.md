# Magic Mirror doubles your shots; Greedy Wig's gems are hot

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Passive items"; "2. Pace of a run and perks → Simpler projectiles".

## Why

One item per school, and an item bends a rule instead of repeating a perk. The Mirror's backward copies at 50% are a weaker extra projectile; the Wig's +XP is the Greed perk under another name.

## Build

- **Magic Mirror** (Firepower): every attack fires twice as many projectiles, spread the same way as more projectiles are today (20° steps). Every one hits at full damage and can crit. The doubling comes after the projectile cap (`maxProjectiles`, 5), so it can reach 10. The backward copies and `mirrorDamage` go.
  - Laser: twice the beams. Plasma Grenade: twice the grenades, landing at the spread points. Dog Launcher: twice the dogs.
- **Greedy Wig** (Greed): XP gems are worth ×2 XP, but each one cools down and vanishes 4 s after it drops. The +30% XP and −1 max HP go.
  - A hot gem glows orange and blinks for its last 1 s; when it vanishes, a small puff of steam.
  - A gem already flying to you (in pull range, or pulled by the Greed Shrine) doesn't vanish on the way.
  - Upgrade gems (currency) and the chest are never hot.
- Item descriptions: "Doubles your projectiles"; "Gems are worth ×2 XP, but vanish after 4 s".
- Balance calculator: the Mirror doubles projectiles instead of adding 50% damage; the Wig doubles XP per gem collected (keep the model's gem-collection share, and say in the report that hot gems will lower it in practice).

## Telemetry and run summary

Record how many hot gems vanished uncollected (and the XP they held). Show it on the run summary when the Wig was worn: "Gems that cooled down: N". Bump `RunTelemetry.CurrentVersion`.

## Tests

- Mirror: projectile count doubles, also at the cap (5 → 10); every projectile has full damage.
- Wig: a gem gives ×2 XP; an uncollected gem is gone after 4 s; a gem in flight is not; upgrade gems never vanish; no HP penalty.

## How to check (playtest)

1. Magic Mirror: from the first shot there are two; no shots fly backwards.
2. Take Firepower's +1 projectile special: two shots become four.
3. Greedy Wig: gems glow; leave some on the ground and they puff away after about 4 s; levels come fast if you keep moving through them.
4. The Greed Shrine's pull still collects every hot gem.

## Not in this card

Plot Armor (unchanged); the three new items (cards 36, 43, 44), which each replace one of Armor Plate, Thorns and Glass Cannon; final numbers (card 58).
