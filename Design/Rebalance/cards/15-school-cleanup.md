# Schools after the redesign: rename, remove, move

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools".

## Why

The redesign changes what cards 08–14 built: Slippery becomes Swift, some perks go and two move between normal and special.

## Build

- Rename the Slippery school to **Swift** everywhere: code, the card's school label, the run summary, telemetry.
- Remove: +% damage to Brutes, Chargers and the boss; crits knock back; the lifesteal perk; Greed's "more currency" special. Remove their calibration values and any code only they used. The per-run currency cap stays.
- Take the dash perk out of every pool, but keep the dash itself: card 25 gives it to the Virus.
- Make "a crit kill pops like a small grenade" a normal Precision perk that stacks: each pick makes the pop bigger (radius +X, or damage +X; pick whichever feels better in the playtest and note it).
- Make "+X max HP" a normal Toughness perk that stacks.
- Until cards 18–20 land, Precision, Toughness and Greed have no special; a special pick simply skips a school that has none.
- Update `Design/BalanceCalc/calc.rb` for the removed perks; run it before and after.

## Telemetry and run summary

The school name changes, so bump `RunTelemetry.CurrentVersion`. Old runs keep "Slippery".

## Tests

- Removed perks are never offered; dash is never offered.
- Crit-kill pop and +max HP appear in normal offers and stack.
- A special pick with a school that has no special still offers the others.

## How to check (playtest)

1. Level up a few times: cards say "Swift", never "Slippery"; no dash, lifesteal, big-mob damage or crit-knockback cards.
2. Take crit-kill pop twice: the pops get bigger.
3. Take +max HP twice at normal levels: max HP goes up twice.


## Not in this card

The new perks (16–20); hero perks.
