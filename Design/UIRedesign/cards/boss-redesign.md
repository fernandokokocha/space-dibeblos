# Boss redesign

Context: `Design/UIRedesign/README.md`, "Decisions"; `Design/Rebalance/README.md`, "6. Boss
(Solbebid)".

## Why

The boss is the end of every good run, and its model doesn't look like it.

## Build

Two stages, with a stop in between.

1. **Three proposals.** Three different designs for Solbebid as preview images at game size, next to
   the hero and a few mobs for scale. It should look like the end of a run: big, readable, and in this
   game's goofy tone. Put them with their prompts or generators in `Design/BossRedesign/`, and stop
   for the user's pick.
2. **The picked one, in the game.** Every state the boss has today (moving, attacking, hiccups, death),
   through a generator next to the art. Keep existing GUIDs. Its hitbox matches the new sprite.

## How to check (playtest)

1. Stage 1: three distinct bosses on one preview page.
2. Stage 2: reach 10:00 (or use a testbed, removed afterwards): the new boss in every state, and its
   hits land where its body is.

## Not in this card

Boss behavior and numbers.
