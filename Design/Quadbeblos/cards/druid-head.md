# Druid head

Context: `Design/Quadbeblos/README.md`; the Druid's art is in `AppearanceDruid.cs` and `Design/HeroSpritePack/` (keep its generators next to the art).

## Why

After the redesign the Druid's overall size is about right, but the head looks off for the body in the playtest.

## Build

- **Fix the head's proportions only.** Overall height and footprint stay roughly as they are, and so does the hitbox.
- Come up with three variants of the head (for example, smaller, sitting lower, or narrower) as preview images next to the current one, and next to Dibeblos and the Welder for scale. The user picks one before anything goes into Unity (UIRedesign README, "Decisions": the Druid stays green).
- Apply the pick to every frame and every place the Druid model appears: the run, the hero wizard, the catalog, the run summary. The walk cycle stays aligned.

## Tests

- The Druid's overall sprite bounds don't change beyond a small tolerance.

## How to check (playtest)

1. Start a run as the Druid. The head looks right on the body while standing and walking, in every direction.
2. Open the hero wizard and the catalog. The Druid looks the same there.

## Not in this card

A new Druid design or palette.
