# Developer hero perk: the rubber duck

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

Every developer explains the bug to a rubber duck. The Developer's duck points at a mob, and that mob gets crit every time; bringing it close enough to be the gun's target is the skill.

## Build

- From the start of every run, a duck sits on one random mob in range (the hero's attack range).
- Every hit on that mob is a crit. Everything that triggers on a crit triggers (crit heal, crit-kill pop).
- The duck stays on that mob until it dies or leaves the screen, then hops to another random mob in range. With no mob in range, it waits on the hero.
- **Never on the boss.** Shrine guards are allowed.
- The duck sprite from card 37 sits on top of its mob, with a short hop animation when it moves.
- Never offered as a card. Hero picker text: "A rubber duck marks a mob: hits on it always crit".
- Run `Design/BalanceCalc/calc.rb` before and after. If simple, model the duck as a share of shots that always crit (start at 25%); otherwise note that it isn't modelled.


## Requires in the game

Hero kits (38) for the picker text; without it, still give the Developer the duck.

## Telemetry and run summary

Record crits caused by the duck (only those that wouldn't have crit anyway) and the damage they added, under their own source name.

## Tests

- Hits on the marked mob always crit; hits on others roll as usual.
- The duck moves when its mob dies or leaves the screen, not before.
- The boss is never chosen, even when it is the only mob in range.
- Other heroes have no duck.

## How to check (playtest)

1. Developer: a duck sits on one mob; pull that mob close, every hit on it shows a crit.
2. Kill it: the duck hops to another mob. Run away from the duck's mob until it's off screen: the duck hops.
3. Boss fight: the duck never sits on the boss.


## Not in this card

The Politician's perk.
