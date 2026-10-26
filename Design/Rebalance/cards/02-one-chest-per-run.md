# One chest per run, from 6:00, from big mobs

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "1. Currency and unlocks → Chest".

## Why

Unlocks were pure luck (5% per Blob kill) and ran out in about 5 runs. One chest per run, arriving late, spreads the unlocks over ~runs 7–15 and rewards reaching the second half of a run.

## Build

- Remove the 5% Blob chest drop.
- From 6:00 (`chests.readyAfter: 360`), each second roll whether the chest becomes ready, with a per-second chance `1 - exp(-k·(t - 360))`, `k = chests.readyGrowth = 0.000171`. That gives ~25% by 7:00, ~50% by 7:30, ~70% by 8:00, ~95% by 9:00.
- Once ready, the next Brute or Charger killed (`chests.droppedBy: ["Brute","Charger"]`) drops the chest. At most one chest per run.
- If no chest has dropped when the boss dies, the boss drops it. The boss's "pick one of three" screen is replaced by this same chest.
- Opening the chest unlocks one random locked item; with everything unlocked it gives +1 currency (as today).


## Telemetry and run summary

Record when the chest became ready, when and by which mob it dropped (or the boss), and what it unlocked. The summary already lists new unlocks; show "+1 currency" when the chest gave that instead.

## Tests

- Readiness chance: 0 before 6:00, cumulative values above within a percent.
- Only Brute/Charger kills drop it; never a second chest; boss fallback only when none dropped.

## How to check (playtest)

1. Play past 6:00: no chest appears before 6:00.
2. Keep killing Brutes and Chargers: a chest drops from one of them, usually between 7:00 and 8:30.
3. Open it: one item unlocks, shown with its name.
4. No second chest drops in that run.
5. In a run where you beat the boss without a chest, the boss drops it.


## Not in this card

Changing which items are in the unlock pool; slot 3.
