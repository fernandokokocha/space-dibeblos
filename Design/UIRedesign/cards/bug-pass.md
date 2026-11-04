# Bug pass: the dog's leftovers and the one-off shield

Two small rendering bugs found in the playtest. Find the cause of each before fixing it.

## Build

- **The dog leaves projectiles on the ground.** After fetching, projectiles stay lying where they
  were. They should all be gone once the fetch is over (`DogFetch.cs`).
- **The one-off shield is drawn above the hero, not around them.** It should be centered on the hero
  and follow them, like the regular shield (`PlayerShield.cs`).

## Tests

- After a fetch finishes, no fetched projectile remains in the scene.
- The one-off shield's position matches the hero's center.

## How to check (playtest)

1. Play a hero with the dog for a few minutes: nothing stays lying on the ground after a fetch.
2. Get the one-off shield: it surrounds the hero, also while walking.

## Not in this card

How the shield or the dog look otherwise.
