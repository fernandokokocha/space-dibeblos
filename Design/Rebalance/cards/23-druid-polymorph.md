# Druid hero perk: polymorph — mobs turn into sheep

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The Druid hates violence: it doesn't win fights, it turns the other side into sheep. It is magic, not one more freeze: Control already has freeze, slow and the shockwave, and the Druid's home is Control. It grows with Control picks, so the home school matters twice.

## Build

- From the start of every run, every 6 s (fixed) a random mob on screen turns into a sheep. Never the boss; if no mob qualifies, nothing happens that tick.
- It stays a sheep for 3 s + 1 s per Control perk the Druid holds, at most 12 s. Longer than the cooldown means several sheep at once: a herd.
- A sheep can't hurt: no contact hit, no Charger charge, no Spitter shot. It wanders slowly at random instead of chasing.
- Sheep keep their collision: other mobs bump into them, so a herd is a wall. The gun aims at sheep like at any mob.
- A sheep takes ×2 damage. Killed as a sheep, it drops the mob's normal gems. When the time runs out, it turns back where it stands, with the HP it has left.
- Sheep art and a "baa" on turning, made for this game (keep the generator next to them).
- Never offered as a card. Hero picker text: "Every 6 s, a random mob becomes a sheep for X s (+1 s per Control perk). Sheep take double damage."
- Borrowed by another hero (32), it counts that hero's Control perks.


## Requires in the game

Hero kits (21) for the picker text; without it, still give the Druid the effect.

## Telemetry and run summary

Record mobs turned into sheep and sheep killed.

## Tests

- The 6 s clock; the duration formula and its 12 s cap; the boss is never picked.
- A sheep deals no contact damage and takes ×2 damage; it turns back after its time.
- Other heroes don't get it.

## How to check (playtest)

1. Druid: every 6 s a mob on screen becomes a sheep, with a "baa", and wanders.
2. Walk into a sheep: no damage. Shoot one: it pops faster than the mob would and drops its gem.
3. Take Control perks: sheep last longer, and several are around at once, blocking the crowd.
4. Reach the boss: it never turns into a sheep.


## Not in this card

Per-mob-type durations; the final numbers (52).
