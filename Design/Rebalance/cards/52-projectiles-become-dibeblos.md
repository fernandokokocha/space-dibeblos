# Projectiles become Dibeblos's thing

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Projectiles", "→ Schools" (Firepower); "4. Heroes" (Dibeblos); "5. Items" (Magic Mirror), "→ Levels".

## Why

Every extra projectile is a full-damage copy of the shot: four special picks take you from 1 to 5, ×5 damage, while a normal damage perk gives +5%. Nothing else is close. It also splits the heroes: the home bonus rounds Dibeblos's +1 up to +2, so Dibeblos hits the cap by level 10, and the Druid (Firepower banned) can never get any. Projectiles stay, but as a fixed, limited part of Dibeblos, who "doesn't aim" and so sprays. Dibeblos gets nothing else: its standing-still fire rate moves to Firepower's special (card 53), because the two together were about twice any other hero's bonus.

## Build

- Remove the **"+X projectile"** special perk from Firepower, and the `maxProjectiles` cap with it (calibration, `Stats`, the perk's rarity clamp). Nothing else adds projectiles.
- **Dibeblos's hero perk becomes +1 projectile** (2 shots, fanned): a new `extraProjectiles: 1` in Dibeblos's hero calibration. Every other hero has 1.
- **The standing-still fire rate is no longer Dibeblos's.** Stop enabling `StandingStillAttackSpeed` (and its glow) for Dibeblos, but keep the code: card 53 turns it on for Firepower's special. If card 53 is already built, leave the special alone and only remove the hero's version.
- **Dibeblos's levels:** the fan narrows from **20° → 10°** between shots (level 1 → level 5), so the second shot hits more often, the boss included. Only Dibeblos's volley narrows; the calibration's standing-still level values go. Next-level text "Level N: shots fan X° apart".
- **Magic Mirror** doubles whatever the count is: 2 for most heroes, 4 for Dibeblos. Its description loses "after the cap": "Doubles your projectiles; mirrored shots start at 50% damage".
- Dibeblos's picker text: "Shoots two at a time". The joke line stays "Doesn't aim."
- Until card 53 adds its new special, Firepower has no special: at a 5th level the offer comes from the other held schools' specials, or falls back to a normal offer as the code already does when none is eligible.
- Balance calculator: remove the projectile special from the perk strategies and Dibeblos's standing-still model; model Dibeblos's extra projectile (the side shot hits a mob 60% of the time in a crowd and 30% on the boss at 20°, rising to about 75% and 60% at 10°). Update `README.md`'s hero and passive notes.

## Telemetry and run summary

Projectile count is already recorded. Nothing new.

## Tests

- No offer ever contains a projectile perk.
- Dibeblos fires 2 projectiles at the start of a run; every other hero fires 1.
- With the Mirror: 4 for Dibeblos, 2 for the others, the mirrored half at the Mirror's damage.
- Dibeblos's fan is 20° at level 1 and 10° at level 5; other heroes' Mirror fans don't change with Dibeblos's level.
- Standing still no longer changes Dibeblos's fire rate.

## How to check (playtest)

1. Dibeblos: from the first second, two shots fan out on every volley. Standing still doesn't speed them up, and there's no glow.
2. Any other hero: one shot, and no "+1 projectile" card all run, even at levels 5, 10, 15.
3. Dibeblos with the Magic Mirror: four shots per volley.
4. Level Dibeblos up a few times in the picker: the two shots fly closer together.
5. Hero picker: Dibeblos's text says it shoots two at a time.

## Not in this card

Firepower's new special and the aim stat (card 53); final numbers (card 58).
