# UI style and mockups

Context: `Design/UIRedesign/README.md`, all of it.

## Why

Every screen got designed on its own, so they don't match and many don't fit their information.
Agreeing on static mockups first is cheap; reworking Unity screens twice isn't.

## Input

The four rules and the in-theme examples in the README, "The look". What each screen shows today
comes from the scenes, prefabs and code, not from screenshots: the mockups are a new design, not a
copy.

## Build

Static HTML mockups on fake data in `Design/UIRedesign/mockups/`, one page per screen plus
`index.html`. No Unity changes.

- **Style sheet first**: colors, type, panel, button, bar, card, tooltip and school badge, following
  "The look" in the README. Every mockup uses only these pieces.
- **Screens**:
  - HUD: health, shield and dash bars in one style, with a clear "ready" state for shield and dash
    (today it's a small dot); the current schools; timer, level, currency.
  - Level-up panel.
  - Stats: one view for TAB and the hero wizard.
  - Run summary: one view for end of run and history, showing everything a run records.
  - Hero wizard: readable text, upgrades placed better, steps with nothing unlocked yet (e.g. items)
    hidden entirely, so they don't give anything away.
  - Main menu and how the menus connect: propose a reshuffle if it makes things simpler.
  - Catalog: schools with their perks, mobs; undiscovered entries shown as unknown.
- Fake data is the worst real case: the longest perk names, a full kit, a ten-minute run, so the
  mockups prove everything fits.
- Mockups are at the game's resolution, so sizes can be judged.
- Stop for the user's approval. Expect rounds of feedback: changing a mockup is the point.

## How to check

1. Open `mockups/index.html`: every screen uses the same pieces and follows the four style rules.
2. Every text reads at game size without zooming.

## Not in this card

Any Unity change. The logo.
