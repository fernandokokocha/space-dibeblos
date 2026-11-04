# Menu reshuffle and current schools

Context: `Design/UIRedesign/README.md`, "Mockups"; the main menu and HUD pages in
`Design/UIRedesign/mockups/`.

## Why

The menus grew one screen at a time, so finding things takes more clicks than it should. In a run,
it's hard to tell which schools the hero has.

## Build

- Rearrange the menus as the approved mockup shows: which screens exist, what's on each, how they
  connect. Bring every remaining menu screen to the style in the README.
- Show the hero's current schools where the mockup puts them, updating as perks are picked.

## Tests

The schools display lists exactly the hero's current schools, before and after picking a perk from a
new school.

## How to check (playtest)

1. Walk through every menu screen: the layout matches the mockup, and every screen is reachable and
   leads back.
2. In a run, pick a perk from a new school: it appears in the schools display.

## Not in this card

The hero wizard's inside; the catalog.
