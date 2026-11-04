# Fresh save

Context: `Design/UIRedesign/README.md`, "Decisions".

## Why

Progress saved by 0.8 (upgrades, unlocks, run history) comes from a game that played very
differently. The Quad release starts everyone from zero, on desktop and in the browser.

## Build

- The save moves to a new PlayerPrefs key, e.g. `space-dibeblos-quad.save`
  (`ProgressPersistence.PlayerPrefsKey`). The old key is never read again. Leave it in place, so
  going back to 0.8 still finds it.
- With no old save to read, the migrations for older save versions are dead code: delete them. The
  new save starts at version 1.
- The run history is part of the save, so it starts empty too.
- The telemetry queue (`space-dibeblos.pending-runs`) stays as it is: those runs still get sent.

## Tests

- With only an old-key save present, the game starts with no upgrades, no unlocks and empty history.
- A save written under the new key loads back the same.
- The old key's content is unchanged after a save.

## How to check (playtest)

1. Open the menu on a machine with a 0.8 save: no upgrades, no unlocks, empty history.
2. Play one run, restart the game: that run's progress and history entry are still there.

## Not in this card

Changing what the history stores.
