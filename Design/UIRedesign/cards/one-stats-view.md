# One stats view for TAB and the hero wizard

Context: `Design/UIRedesign/README.md`, "Mockups"; the stats page in `Design/UIRedesign/mockups/`.

## Why

TAB in a run (`StatsPanel.cs`) and the hero wizard (`MenuStatsBreakdown.cs`) show stats from two
separate implementations, so they disagree. They should be the same view.

## Build

- One view, used in both places, laid out as the mockup shows. Delete whatever of the old two is left
  unused.
- The only difference between the two places is where the numbers come from: the run's current stats,
  or what the hero would start a run with.

## Tests

For the same hero and upgrades at the start of a run, both places produce the same lines and numbers.

## How to check (playtest)

1. Note the stats in the hero wizard, start a run, press TAB right away: identical.
2. Level up a few times: TAB shows the changes.

## Not in this card

The rest of the hero wizard; the run summary.
