# Mob crowd movement

Context: `Design/Quadbeblos/README.md`.

## Why

Sometimes the game plays strangely, though not always. From the playtest:

- big, slow mobs (the Brute) get shoved around by small ones;
- after a shockwave, the pushback looks clunky;
- knockback teleports mobs instead of moving them. `DogFetch.ApplyKnockback` sets the position directly, and Big Shot, the Laser, the Plasma Grenade and the Pet Rock all go through it.

The user asked whether mobs need proper pathfinding instead of walking straight at the player. As far as we know the meadow has nothing to walk around, so pathfinding wouldn't change the route. The problem is how the crowd pushes itself around.

## Build

- **Heavier mobs push lighter ones, not the other way round.** Mass follows size, so a crowd of Blobs can't shove a Brute.
- **Knockback moves, it doesn't teleport.** A knocked-back mob slides to its target over a short time and collides with what's on the way. The distances stay the same. Every knockback source uses it.
- **Shockwave and shield-pop pushes use the same slide**, so pushed mobs and the crowd behind them don't fight over the same space.
- **The Intimidate aura stays as it is.** Mobs inside it may still be pushed through by the crowd behind them. The user is fine with that.
- **Check for pathfinding first.** Look for anything in the meadow that actually blocks mobs (decorations with colliders, shrine guards, cages). If something does, report it. Add pathfinding only if it turns out to be needed, and say so in the report.
- The Charger's charge and the boss keep their own movement.

## Tests

- A light mob running into a heavy one moves the heavy one less than the other way round.
- Knockback reaches the same final distance as today, over several physics steps instead of one.
- Every knockback source goes through the shared slide.

## How to check (playtest)

1. Let a crowd of Blobs and Swarmers press against a Brute. The Brute keeps its path.
2. Take Big Shot or the Dog Launcher. Hit mobs slide back instead of jumping.
3. Take Shockwave in a dense crowd. Mobs get thrown out and the crowd closes back in smoothly, without jitter or overlap.
4. Play a few minutes normally. Mob movement feels steady.

## Not in this card

Shockwave timing and visuals; the Intimidate aura's strength and limit (the perk rework).
