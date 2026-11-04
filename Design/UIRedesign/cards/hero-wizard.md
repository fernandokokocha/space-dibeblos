# Hero wizard

Context: `Design/UIRedesign/README.md`, "Mockups"; the hero wizard page in
`Design/UIRedesign/mockups/`.

## Why

The hero wizard is hard to read, its upgrades are badly placed, and it shows steps the player can't
use yet, which gives away what's coming.

## Build

- Rebuild the wizard as the mockup shows: readable text, upgrades where the mockup puts them, and the
  same stats view TAB uses.
- A step with nothing unlocked yet (e.g. items) doesn't appear at all until its first unlock.

## Tests

With nothing unlocked for a step, the wizard doesn't include that step; after the first unlock, it does.

## How to check (playtest)

1. On a fresh save: the wizard shows only the steps that matter, and no locked items.
2. Unlock an item: the items step appears.
3. Every text is readable without leaning in.

## Not in this card

What the upgrades do or cost.
