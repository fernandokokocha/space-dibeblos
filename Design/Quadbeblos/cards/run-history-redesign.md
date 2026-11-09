# Run history redesign

Context: `Design/Quadbeblos/README.md` and `Design/UIRedesign/README.md`. Code: `Menu/History.cs`, `RunSummaryView`. Mockup: `Design/UIRedesign/mockups/run-summary.html` (add a history list screen to the mockups if there isn't one).

## Why

From the playtest: the previous-runs screen "doesn't show shit". The list doesn't say anything about a run, and it isn't clear you can click an entry to see its summary.

## Build

Mock it first and get the user's approval, then build what the mockup shows.

- **Each entry tells the run at a glance:** hero, weapon, how long it lasted, how it ended (died / boss killed), level reached, currency earned, and whether the chest dropped.
- **Clearly clickable.** Entries look like buttons, with a hover state and a hint that opening one shows the full summary.
- Newest first. A long history scrolls.
- The opened summary is the shared run summary.

## Tests

- An entry's text contains the hero, weapon, duration and outcome of its run.
- The text-fit test from `AGENTS.md`: the longest hero, weapon and item names and a full list. No TMP text overflows or truncates.

## How to check (playtest)

1. Play two or three short runs, then open history. Each entry shows its hero, weapon, time and outcome.
2. Hover an entry. It reacts like a button. Click it and that run's summary opens.

## Not in this card

What the run summary itself shows.
