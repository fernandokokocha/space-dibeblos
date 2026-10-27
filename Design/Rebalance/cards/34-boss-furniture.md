# Boss event: Furniture

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "6. Boss".

## Why

Cuts off the kiting escape route for a moment.

## Build

- Solbebid drops a big unmovable object right behind the player (the far side from the boss), randomly a couch, fridge or space toilet, ~2–3 Brutes wide. It stays for the fight.
- It blocks only the player; mobs and shots pass through.
- Art in the game's own style; keep any generator next to the art.
- Joins the boss's random event pool if there is one; otherwise triggers every 10% HP lost.


## Telemetry and run summary

Furniture is recorded as one of the boss events, with the object type.

## Tests

- Placement behind the player relative to the boss; blocks player only.

## How to check (playtest)

1. During the boss: a couch lands behind you; you can't walk through it, mobs can.


## Not in this card

Other boss events.
