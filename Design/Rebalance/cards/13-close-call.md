# Close call: dodges fire back

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Slippery; Close call).

## Why

Turns dodging into damage, and gives high-dodge builds (the Virus) an answer to bullets and the boss.

## Build

- The dodge event carries who caused the hit (mob, Spitter, shrine guard, boss bullet's owner).
- On each dodge, an instant counter-zap hits that attacker for ×2 your shot damage; +1× per further pick. If the attacker is gone, it hits the nearest mob. A visible zap line.
- Slippery's special if the game has schools; otherwise the special/normal offer.


## Telemetry and run summary

Record dodges (by attacker) and counter-zap damage as its own damage source.

## Tests

- Dodge reports its attacker; counter targets attacker, else nearest; multiplier per pick.

## How to check (playtest)

1. Stack dodge (or play the Virus), take Close call.
2. Let a Rogue hit you: on "Dodge!", a zap hits it.
3. Dodge a Spitter or shrine-guard shot: the zap flies back to the shooter.


## Not in this card

Dodge values.
