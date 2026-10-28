# Politician hero perk: mobs switch sides

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The Politician has no self-control and can't freeze anything, but it can talk anyone into its camp for a few seconds.

## Build

- From the start of every run, a mob that touches the Politician switches sides with a ~25% chance per touch. That touch does no damage.
- For ~5 s a switched mob doesn't hurt the Politician and isn't targeted by its gun. It walks to the nearest other mob and deals its usual contact damage to the mobs it touches. A switched Spitter stops shooting.
- Kills by a switched mob drop XP and gems as usual.
- Then it switches back, unless it died.
- The boss and shrine guards never switch.
- A switched mob is easy to read: the marker from card 37 above it and a tint.
- Never offered as a card. Hero picker text: "Mobs that touch you sometimes switch sides for a few seconds".
- Mobs have no notion of sides today, only "walk at the player, hurt on touch". Keep the switched state small, inside the mob's own controller, not a faction system.
- Run `Design/BalanceCalc/calc.rb` before and after; note that it isn't modelled.


## Requires in the game

Hero kits (38) for the picker text; without it, still give the Politician the effect.

## Telemetry and run summary

Record how many mobs switched, plus the damage and kills by switched mobs under their own source name.

## Tests

- A touch that switches does no damage; one that doesn't hurts as usual.
- A switched mob hurts mobs, not the player, and switches back after its time.
- The boss and guards never switch; other heroes never switch mobs.

## How to check (playtest)

1. Politician: walk into a crowd. Now and then a mob gets the marker, stops hurting you, and goes for its friends.
2. It kills one: the gem drops as usual.
3. After ~5 s the marker goes and it comes for you again.


## Not in this card

The Developer's perk.
