# Shrines roll at random

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines", "4. Heroes" (banned schools, joke lines), "Stage targets" and card 58's "Targets from the user".

## Why

Today a run gets four of the hero's five shrine types, without repeats, so after a few runs the shrines stop being a surprise. A dice roll for every shrine makes each one a small gamble: two Greed Shrines in a row, or the one school your hero is banned from.

## Build

- **Every shrine rolls its type at random from all six schools**, each time one spawns. Types can repeat within a run.
- **The hero's home school and banned school can roll too.** The README's "a hero's banned school's shrine never appears" goes.
- **A banned school's shrine is a loophole.** Its instant effect fires as usual, and its free pick offers that school's perks: the only way that hero gets one. Show the hero's joke line on that shrine level-up (e.g. the Druid's "Hates violence."). The perk works like any other shrine pick: it doesn't make the school one of the hero's schools.
- A home-school shrine pick gets the home bonus like any other perk of that school.
- The roll uses equal weights to start (`shrines.typeWeights`, one per school), so they can be tuned later.
- **Timing is open.** Today: 2:30, 4:30, 6:00, 7:30 (`shrines.spawnTimes`). Card 58 moves a fresh run's end to 4:00–6:00, so re-decide how many shrines a run has and when they come. A fresh run should see at least two shrines; a long run shouldn't get one so often that it stops feeling special. Guard HP keeps following the run (Blob, Charger, Brute, 2× Brute); if the count changes, extend that list the same way. Explain the chosen schedule in the report.
- Update README section 3 to match (the schedule bullet, the banned-school line, the table's intro).

## Telemetry and run summary

Shrines are already recorded by type. Add whether a claimed shrine was the hero's banned school, so the playtest can see how often the loophole happens and what it picks.

## Tests

- Over many rolls every school appears, repeats happen within a run, and the banned school appears.
- A banned-school shrine fires its effect and offers that school's 3 perks; the pick applies; the hero's schools don't change.
- A home-school shrine pick gets the home bonus.
- The schedule spawns shrines at exactly the configured times, with the matching guard HP.

## How to check (playtest)

1. Several fresh runs with one hero: shrine types change from run to run, and sometimes the same type comes twice in one run.
2. Keep going until the hero's banned school's shrine shows up: its effect fires, the free pick offers the forbidden perks with the hero's joke line, and the perk works after you take it.
3. A fresh run that dies around 4:00–6:00 has met at least two shrines.

## Not in this card

New shrine types or effects; perk or mob numbers (card 58).
Build after card 58 is merged: its numbers set how long runs last, and the timing here depends on that.
