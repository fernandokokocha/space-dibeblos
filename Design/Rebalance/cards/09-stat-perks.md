# New stat perks

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (table).

## Why

Five perks built on stats the game already has, filling the schools.

## Build

- Movement speed (+5%), +XP (+10%), gem pull range (+1), luck (+3 to the rarity roll), +damage to Brutes, Chargers and the boss (+15%). Values per Common pick; rarity multiplies them.
- If the game has perk schools, they go to: Slippery (movement speed), Greed (XP, pull range, luck), Firepower (big-mob damage). Otherwise they join the normal pool.


## Telemetry and run summary

Perk picks are recorded already; nothing new.

## Tests

- Each perk changes its stat by its value × rarity; big-mob damage applies only to Brute, Charger and the boss.

## How to check (playtest)

1. Pick each new perk once and watch the stats panel change.
2. With big-mob damage, a Brute dies in noticeably fewer hits while Blobs don't change.


## Not in this card

Dash, Control and crit perks.
