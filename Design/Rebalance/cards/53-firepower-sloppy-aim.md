# Firepower: more damage, worse aim, and planting your feet

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Damage schools and aim", "→ Schools" (Firepower, Precision); "3. Shrines" (Firepower Shrine).

## Why

Firepower and Precision are the two damage schools and should play differently. Precision is few, exact hits that crit. Firepower is volume: hit harder and shoot faster, but sloppier. In a crowd a stray shot still finds someone; on a lone mob or the boss it misses. With projectiles gone (card 52), Firepower needs a special again, and the range perk dealt no damage at all. The standing-still fire rate, Dibeblos's old hero perk, is too good to lose: it becomes the heart of Firepower's special, so any hero with Firepower can play turret.

## Build

- New stat **aim wander**, in degrees, 0 at the start of every run (perfect aim, as today). Every shot leaves at a random angle within ±wander of its aim: each projectile on its own, mirrored ones too. It applies on top of the fan of Dibeblos's two shots.
  - Beam: the bullet's direction. Laser: the line's direction. Plasma Grenade: the landing point turns by the angle around the player. Dog Launcher: the first throw only; the fetch to the next mob still finds its target.
  - All four weapons fire through `Weapon.SpawnBullets`; turn the direction there. Put the angle roll in a small static function so it can be tested.
- **Replace the "+X% range" perk** with a normal Firepower perk: **"+X% damage, +Y% range, shots wander Z° more"**: +15% damage, +10% range, +3° wander per pick. Rarity and the home bonus grow the damage and range; the wander is the same at every rarity.
- New Firepower **special**: **"Stand still to fire up to X% faster; +Y% damage; shots wander Z° more"**.
  - Standing still ramps the fire rate up over 1.5 s, as Dibeblos's perk did (`StandingStillAttackSpeed`, the full-speed glow included); moving drops it back.
  - Per pick: +50% to the standing-still maximum (one pick 1.5×, two picks 2×, as the old Dibeblos), +10% damage, +6° wander. It can be picked again at later 5th levels, like the projectile perk could. The home bonus grows the fire rate and the damage, not the wander.
- Firepower stays a pure damage school (its only safety is range and the big shot's knockback). That is deliberate: it's the school for killing things before they reach you.
- Firepower's three normals become: +% damage, the damage/range/wander perk, the big shot. Precision is unchanged; nothing makes aim better.
- Firepower Shrine: still 2× attack speed for 10 s; it's now a taste of Firepower's special, not of Dibeblos.
- Stats panel: an aim line ("±N°"), shown only when it isn't 0.
- Balance calculator: model wander as a hit share. A lone mob (about 5° wide at range) is hit with chance min(1, 5 / wander), the boss (about 15°) min(1, 15 / wander); in a crowd 60% of misses still hit another mob. Model the special's fire rate with the standing-still share the calculator used for Dibeblos (50%). Add both perks to the focused and random strategies.

## Requires in the game

Card 52 (projectiles out, standing still off for Dibeblos). Without it, add both perks anyway and keep the projectile special next to the new one; Dibeblos's own standing still then stacks with the special until card 52 lands.

## Telemetry and run summary

Record the final aim wander and the special's standing-still maximum. Damage from stray shots needs no new source.

## Tests

- With 0 wander, every shot leaves exactly at its aim.
- With N° wander, every rolled angle is within ±N°, and the rolls spread across that range.
- The damage/range/wander perk adds damage and range scaled by rarity, wander unscaled.
- Without the special, standing still doesn't change the fire rate. With one pick, it ramps to 1.5× over 1.5 s and drops when moving; with two, to 2×.
- The special adds damage and wander, and is offered again at a later 5th level.

## How to check (playtest)

1. Dibeblos: take the damage/range/wander perk twice; shots visibly spray around the target.
2. Walk into a crowd: the spray still kills things. Against a lone Brute or the boss far away, some shots miss.
3. At level 5 with Firepower held: the special is on offer. Take it, stand still: after a moment the hero glows and fires faster. Walk: back to normal.
4. Any hero with Firepower (the Welder, say): the special works the same.
5. Plasma Grenade with wander: grenades land around the target, not on it. Dog Launcher: the first throw drifts, the fetch doesn't.
6. Developer (Precision, no Firepower): aim stays perfect all run, no aim line on the stats panel, and standing still does nothing.

## Not in this card

Precision's numbers, so it matches Firepower (card 58).
