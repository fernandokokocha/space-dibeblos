# Swift: a dodge leaves a copy of you

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Swift).

## Why

Swift's third normal perk, now that the dash is the Virus's: dodging buys a moment of space.

## Build

- New normal Swift perk. When you dodge a hit, a translucent copy of the hero stays where you were for 1.5 s; each further pick adds +1 s. It doesn't shoot and can't be hurt.
- While it exists, mobs within ~5 units of it walk towards it instead of you. A new dodge moves it.
- Card text: "A dodge leaves a copy of you that mobs chase for X s".

## Telemetry and run summary

Record copies made.

## Tests

- A dodge makes a copy for the right time; nearby mobs target it, and target the hero again when it ends.

## How to check (playtest)

1. Take dodge and this perk, walk into a crowd: on a dodge, a ghost of you stays behind and the crowd turns to it.


## Not in this card

Other Swift perks.
