# Welder speed

Context: `Design/Quadbeblos/README.md`.

## Why

The Welder felt slow in the playtest. `calibration.json` gives no hero its own movement speed, so either something slows the Welder down, or the Welder only looks slow.

## Build

- Find out first. Measure the Welder's actual speed against the other heroes in a run, with nothing picked. Look for anything that slows only the Welder: the shield, its bars, its sprite or walk animation, its hitbox getting stuck on mobs.
- **If the Welder is slower:** fix the cause so the Welder moves like everyone else.
- **If the Welder only looks slower** (for example, a walk cycle that's too slow for its speed): make the animation match the movement.
- Report what you found and what you changed.

## Tests

- With identical stats, the Welder covers the same distance per second as every other hero.

## How to check (playtest)

1. Run the same distance as the Welder and as Dibeblos. It takes the same time.
2. The Welder's walk looks as fast as it moves.

## Not in this card

Speed balance between heroes.
