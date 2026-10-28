# Hostage heroes: boss kills free the Developer and the Politician

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes → Hostage heroes"; "1. Currency and unlocks → Boss kill".

## Why

A first win should open something new. Solbebid has been holding two heroes in a cage the whole time.

## Build

- A fresh save has four heroes. The Developer and the Politician are locked.
- **The first boss kill**, with any hero, frees one of the two, chosen at random.
- **The other** is freed by a boss kill with a hero that hasn't killed the boss before. Record which heroes have killed the boss on the save.
- A freeing kill drops a cage where the boss died, during the victory lap, with the hero's real sprite inside (art from card 37). Walking into it opens it: the hero hops out and a banner says "The Developer is free!". If the lap ends first, the hero is freed anyway.
- Hero picker: a locked hero is a "???" card with "Held by Solbebid", not selectable.
- A locked hero's perk can't be borrowed (card 32).
- Heroes are not in the chest's unlock pool; the chest stays items-only.
- Saves from before this card: if the save has a boss kill, free one hero at random; otherwise both are locked.


## Requires in the game

Victory lap (05) and the new heroes (38). Without the borrow upgrade (32), skip that rule.

## Telemetry and run summary

Record the hero freed in the run. The run summary says "The Developer is free!" (or the Politician) on a freeing run.

## Tests

- Fresh save: both locked. First boss kill frees one. A second kill with the same hero frees nothing; a kill with another hero frees the other.
- The cage drops only on a freeing kill; the hero is freed even if the cage isn't reached.
- Old saves are migrated as above.

## How to check (playtest)

1. Fresh save: the picker shows two "???" cards.
2. Kill the boss (dev save): a cage with a hero inside drops; walk into it, it opens with a banner; the summary says who is free.
3. Back in the picker: that hero is playable.
4. Kill the boss again with the same hero: no cage. With another hero: the second cage.


## Not in this card

New biome; hero balance (42).
