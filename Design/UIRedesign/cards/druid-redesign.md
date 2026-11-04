# Druid redesign

Context: `Design/UIRedesign/README.md`, "Decisions"; `Design/HeroSpritePack/README.md` for how hero
sprites get into the game.

## Why

The Druid's current model is plain ugly. The hero needs a new look.

## Build

Two stages, with a stop in between.

1. **Three proposals.** Three different Druid designs as preview images: a front view and one walk
   pose each, at game size against the game's ground. **The Druid must be green.** Keep the hero's
   joke ("Hates violence.", the polymorph), and make it goofy, not a stock fantasy druid. Put them
   with their prompts or generators in `Design/DruidRedesign/`, and stop for the user's pick.
2. **The picked one, in the game.** The full animation set the other heroes have, through a
   generator next to the art, like the hero sprite pack. Keep the existing prefab's and assets'
   GUIDs.

## How to check (playtest)

1. Stage 1: three distinct green Druids on one preview page.
2. Stage 2: pick the Druid in the menu and walk in all directions: the new look, legs moving, the
   polymorph still works.

## Not in this card

The Druid's kit or numbers.
