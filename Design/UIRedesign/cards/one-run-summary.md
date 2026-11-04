# One run summary for end of run and history

Context: `Design/UIRedesign/README.md`, "Mockups" and "Decisions"; the run summary page in
`Design/UIRedesign/mockups/`.

## Why

History shows less than the end-of-run summary, and differently. A past run should look exactly like
it did when it ended.

## Build

- History stores everything the run summary (`RunSummaryView.cs`) shows.
- One view, used at the end of a run and when opening a run in history, laid out as the mockup shows.
- The Quad release starts from a fresh save (README, "Decisions"): there are no old history entries
  to support.

## Tests

A finished run, saved and loaded back, produces the same summary as it did at the end of the run.

## How to check (playtest)

1. Finish a run and take a screenshot of the summary.
2. Open that run in history: the same summary.

## Not in this card

Telemetry changes beyond what the summary needs.
