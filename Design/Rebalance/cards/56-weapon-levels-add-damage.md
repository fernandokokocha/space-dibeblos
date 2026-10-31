# Weapon levels: more damage, plus the weapon's own trait

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Levels".

## Why

Weapon levels are where most of the between-run power comes from, but today some of them improve only one situation (the Laser behind its first mob, the Dog's second bite), so a level can feel like nothing. Every weapon level now adds damage, plus one trait that makes the weapon more like itself. Two weapons change trait: the Grenade's radius now comes from area (card 55), and the Beam, the basic and precise one, gets crits instead of a flat damage bonus it now shares with everyone.

## Build

- **Every weapon, every level:** +10% damage to all its hits (level 1 +0%, level 5 +40%, evenly in between).
- **Traits, level 1 → level 5:**
  - Beam: **crit chance +0% → +10%** (replaces "hit damage +40%", which the shared bonus now covers).
  - Laser: unchanged (each mob behind keeps 40% → 70% of the hit).
  - Dog Launcher: unchanged (second hit +0% → +60%).
  - Plasma Grenade: **cooldown 2 s → 1.6 s** (replaces "blast radius +40%"; area grows the blast since card 55).
- The loadout's level button text shows both, e.g. "Level 3: +20% damage, +5% crit chance".
- Balance calculator: replace each weapon's level-5 values; `--weapon-level` keeps working.

## Requires in the game

Card 55 (area grows the blast). Without it, keep the Grenade's level radius and add the cooldown anyway.

## Telemetry and run summary

Weapon level is already recorded. Nothing new.

## Tests

- Each weapon's damage at levels 1, 3, 5 is ×1.0, ×1.2, ×1.4.
- Beam crit chance at levels 1 and 5; Grenade cooldown at levels 1 and 5; the Grenade's blast radius no longer changes with level.
- Laser and Dog traits are unchanged.

## How to check (playtest)

1. Loadout: each weapon's level button names the damage and its trait for the next level.
2. A level 5 Beam: more crit numbers than a level 1 Beam from the start of the run.
3. A level 5 Plasma Grenade: throws noticeably more often; the blast is the same size as at level 1 until you take area.

## Not in this card

Final numbers (card 58).
