# Catalog: schools, perks and mobs

Context: `Design/UIRedesign/README.md`, "Mockups"; the two catalog pages in
`Design/UIRedesign/mockups/` (schools and perks, mobs);
`Design/Rebalance/README.md`, "Schools", for what each school is about.

## Why

The game has six schools, their perks and a zoo of mobs, and nowhere to read about them. The catalog
should reward discovery rather than spoil it.

## Build

- A catalog screen in the menu, laid out as the mockup shows: every school with its perks, and every
  mob.
- An entry unlocks when the player first meets it: a perk when it's first offered (not only picked),
  a mob when it first spawns near the hero. Locked entries show as unknown, with no hint of what they
  are.
- Discoveries are saved with the progress.
- Each school gets a short line in the game's own voice. Mob entries show what the mobs page shows.

## Tests

- Offering a perk discovers it; a perk never offered stays undiscovered.
- Meeting a mob discovers it.
- Discoveries survive a save and load.

## How to check (playtest)

1. On a fresh save: the catalog is mostly unknown.
2. Play one run, open the catalog: the perks you were offered and the mobs you met are there, nothing
   else.

## Not in this card

Items, weapons and heroes in the catalog.
