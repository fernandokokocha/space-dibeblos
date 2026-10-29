# Schools reshuffle: move two perks, remove two

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (the 2026-10-29 reshuffle).

## Why

Firepower, Swift and Control did one thing each. This card moves the perks that belong elsewhere and removes the two that go, so cards 46–51 can fill the empty slots.

## Build

- **+% attack speed** moves from Firepower to Swift. Same numbers and text. The Dibeblos hero perk and the Firepower Shrine's 2× attack speed don't change.
- **+% attack range** moves from Control to Firepower. Same numbers and text.
- Remove **leftover damage jumps to the nearest mob** (card 16): the perk, its effect, its zap visual, its damage source, its calibration values and its tests. Remove it from `Design/BalanceCalc/calc.rb` (`leftover` in `OFFENSIVE_PERKS` and the overflow model). Run the calculator before and after.
- Remove **a dodge leaves a copy of you** (card 17): the perk, `SwiftCopyRuntime`, its calibration values and its tests.
- Afterwards each school has: Firepower damage · range (special +1 projectile); Swift attack speed · dodge · movement speed; Control freeze · slow aura. The missing third perks come in cards 46 (Firepower) and 47 (Control). Until then those schools have two normals; a shrine of theirs shows two cards.

## Telemetry and run summary

Drop the leftover-damage source and copies made. If that changes the telemetry shape, bump `RunTelemetry.CurrentVersion`. Old runs that have them still have to load and show.

## Tests

- Attack speed is a Swift perk, range a Firepower perk (a Virus home bonus applies to attack speed; a Dibeblos home bonus applies to range).
- Neither removed perk is ever offered.

## How to check (playtest)

1. Dibeblos: Firepower cards show damage and range, never attack speed.
2. Virus: attack speed shows up among Swift cards, with the +50% home bonus in its number.
3. No card mentions leftover damage or a copy of you.

## Not in this card

The new perks (46–51); final numbers (card 52).
