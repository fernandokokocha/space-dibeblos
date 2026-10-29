# Boss fight: HP, events, Last gasp

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "6. Boss".

## Why

A long, dangerous, slightly different fight every time, at the end of a run that finally gets there.

## Build

- Solbebid: 400 HP (start value), bullet rings faster (projectile speed 8).
- Waves keep spawning at the final phase's level, no further growth.
- Every 20% HP lost (at 80, 60, 40 and 20%): one event. Each event happens once per fight, in random order:
  - The big one: 1.5 s warning circle (radius 3), then 4 damage inside it.
  - Tantrum: rings every 2.5 s for 15 s.
  - Rush: 1 s visible wind-up, then it lunges 70% of the distance to the player and stops; no damage.
  - Hiccups: card 34. If it isn't built yet, the pool has three events and the fourth threshold does nothing.
- One event at a time: a threshold crossed while an event runs waits until that event ends. Damage is never capped, so the boss can die with events still waiting.
- At 10% HP: Last gasp — speed ×2.5, heading straight for the player.


## Telemetry and run summary

Record boss events in order (type, time, HP), time from boss spawn to death or to the player's death, and the boss's HP when the player died. The summary of a run that reached the boss shows boss time, or HP left. Event names don't show in the game.

## Tests

- Events trigger at 80/60/40/20%, each type once per fight; a threshold crossed during an event waits for it to end; Last gasp at 10%.

## How to check (playtest)

1. Reach the boss (strong dev save): it takes minutes, not seconds.
2. Every fifth of its health bar triggers an event, and you see every event type once; the slam is clearly warned.
3. Two events never run at once, even when you shred it.
4. A 3-HP hero with nothing defensive dies to the slam; a tanky one survives.
5. Near the end it speeds up and comes at you.


## Not in this card

Hiccups (card 34); victory lap.
