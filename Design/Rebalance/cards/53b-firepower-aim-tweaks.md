# Firepower aim: mostly on target, bigger damage; Dibeblos shoots three

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Projectiles", "→ Damage schools and aim", "→ Schools" (Firepower); "4. Heroes" (Dibeblos); "5. Items, weapons and levels → Levels".

## Why

The playtest of cards 52–53: worse aim is extremely annoying. Each shot already rolls an even angle within ±wander, so most shots land far out: at ±9° a lone mob (about ±5° wide) is hit only 56% of the time, and the damage the perks give back (+15%, +10%) doesn't make up for it. Shots should mostly hit, with the occasional wild one; the wander should be smaller and the damage bigger. Dibeblos gets a third shot: more shots make up for the sloppy aim, and the extra projectiles are its only bonus.

## Build

- **Aim leans to the center.** In `Weapon.AimWanderAngle`, square the roll's distance from the middle: angle = ±wander × r², with r even in 0–1 and the sign random. The angle still never exceeds ±wander, but most shots land near the target. A lone mob at ±9° is hit about 75% of the time instead of 56%.
- **Smaller wander, bigger damage:**
  - "+X% damage, +Y% range, shots wander Z° more": +15% → **+25% damage**, 3° → **2°** wander. Range stays +10%.
  - The special: +10% → **+25% damage**, 6° → **4°** wander. The standing-still fire rate stays +50% per pick.
- **Dibeblos: +2 projectiles** (3 shots) instead of +1; `extraProjectiles: 2`. With the Magic Mirror: 6.
  - The fan narrows less with levels: **20° → 14°** between shots (was 20° → 10°).
  - Picker text: "Shoots three at a time".
- Balance calculator: the center-leaning hit share (a lone target of half-width h is hit with chance min(1, √(h / wander))), the new perk values, and Dibeblos's two side shots. Run it before and after.

## Telemetry and run summary

Nothing new; aim wander and projectile count are already recorded.

## Tests

- `AimWanderAngle` never exceeds ±wander; with wander 0 it is always 0; about half the rolls land within a quarter of wander (an even spread puts only a quarter there).
- Both Firepower perks give the new damage and wander values.
- Dibeblos fires 3 projectiles, 6 with the Mirror; its fan is 20° at level 1 and 14° at level 5.

## How to check (playtest)

1. Dibeblos: three shots fan out from the first second.
2. Take the damage/range/wander perk twice and the special once: shots wobble around the target, but most still hit a lone mob; now and then one flies off wide.
3. The damage numbers on those hits are clearly bigger than before the perks.
4. Against the boss with that build: most shots land.
5. Dibeblos with the Magic Mirror: six shots per volley.

## Not in this card

Final numbers (card 58).
