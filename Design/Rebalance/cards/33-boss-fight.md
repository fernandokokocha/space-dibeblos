# Boss fight: HP, events, Last gasp

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "6. Boss".

## Why

A long, dangerous, slightly different fight every time, at the end of a run that finally gets there.

## Build

- Solbebid: 400 HP (start value), bullet rings faster (projectile speed 8).
- Waves keep spawning at the final phase's level, no further growth.
- Every 10% HP lost: one random event, never the same twice in a row:
  - The big one: 1.5 s warning circle (radius 3), then 4 damage inside it.
  - Tantrum: rings every 2.5 s for 15 s.
  - Rush: 1 s visible wind-up, then it lunges 70% of the distance to the player and stops; no damage.
  - (Any further event types in the game join the pool.)
- At 10% HP: Last gasp — speed ×2.5, heading straight for the player.


## Telemetry and run summary

Record boss events in order (type, time, HP), time from boss spawn to death or to the player's death, and the boss's HP when the player died. The summary of a run that reached the boss shows boss time, or HP left.

## Tests

- Event trigger every 10%, no repeats, Last gasp at 10%.

## How to check (playtest)

1. Reach the boss (strong dev save): it takes minutes, not seconds.
2. Every chunk of its health bar triggers an event; the slam is clearly warned.
3. A 3-HP hero with nothing defensive dies to the slam; a tanky one survives.
4. Near the end it speeds up and comes at you.


## Not in this card

Furniture event; shrines during the fight; victory lap.
