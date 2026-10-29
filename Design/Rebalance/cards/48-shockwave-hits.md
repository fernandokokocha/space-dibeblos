# Control special: the shockwave hits harder in a crowd

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Control, the rule that a special grows with its own school).

## Why

The shockwave only pushed. Now it hurts, and it grows with Control's own fuel: the crowd it catches, and area, which makes it catch more. Never with shot damage, so it works without Firepower.

## Build

- When the shockwave fires, every mob it pushes takes 0.5 damage × the number of mobs caught, counting at most 10 (so 5 damage each at most, before the home bonus). One mob alone takes 0.5.
- The Druid's home bonus multiplies the damage. The radius already grows with area (card 47).
- It's a hit for freeze and for frozen mobs' double damage; it never crits.
- Card text: "Shockwave every X s: pushes nearby mobs away and hurts them more the more it catches".

## Requires in the game

Card 47 for area. Without it, the radius stays as it is.

## Telemetry and run summary

Its damage gets its own source, "Shockwave".

## Tests

- Damage per mob for 1, 5, 10 and 20 mobs caught (capped at 10).
- The home bonus multiplies it.

## How to check (playtest)

1. Take the shockwave alone in an early wave: it barely scratches lone Blobs.
2. Let a crowd build, then wait for the shockwave: the crowd is pushed and most Blobs and Rogues die.

## Not in this card

Final numbers (card 52).
