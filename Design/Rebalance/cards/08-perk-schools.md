# Perk schools

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools".

## Why

Picking from everything leaves no build decisions. Committing to three schools makes a build, and knowing which three suit your weapon and hero is the expert's edge.

## Build

- Six schools: Firepower, Precision, Toughness, Slippery, Greed, Control. Each perk declares its school; existing perks map as in the README table. Any existing perk not in that table goes to Firepower.
- Offers keep 3 cards. Each school you have taken a perk from reserves one card; with three schools, each offer has exactly one card per school and no other school appears.
- Every 5th level the offer is special perks only, from your schools (or the ones you have, if fewer than three). A school with no special perk in the game yet is skipped; if none has one, the level is a normal offer.
- "+X projectile" becomes Firepower's special; "+1 max HP" (new, `perks.maxHp: 1`) is Toughness's special. Both can be taken again at later 5th levels; the projectile one respects the max-projectiles cap.
- Rerolls keep working within these rules.
- Each card shows its school's name (small, plain) so the lock-in is readable.
- Telemetry records each offered and picked perk's school.


## Telemetry and run summary

Each offered and picked perk records its school; record the run's three schools and the level each was committed. The summary shows the three schools.

## Tests

- Pure offer generation (schools held, level, rng): reserved cards, lock at three, 5th-level specials, fallbacks.

## How to check (playtest)

1. Levels 1–3: cards from mixed schools, each labelled.
2. Pick from three different schools: from then on every offer has one card from each, nothing else.
3. Level 5 (and 10, 15…): special perks only, from your schools; "+1 projectile" for Firepower.
4. Reroll: the reserved structure stays.


## Not in this card

New normal perks and other specials; shrine level-ups; hero home schools.
