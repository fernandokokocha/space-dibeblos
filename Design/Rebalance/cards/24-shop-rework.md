# Shop: costs, bigger steps, +damage

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Shop".

## Why

Every point should be felt, and the slow player needs a raw-power upgrade that carries them to a boss kill by about run 30.

## Build

- Each upgrade has its own cost per step (`upgrades[].cost`).
- New upgrade: +damage, +5% per step, 10 steps, cost 2.
- Starting values (≈ 74 points total): max HP 3 steps × 4; regen 3 × 2; movement speed 3 × 2; luck +6 × 5 steps × 2; XP gain +10% × 5 × 2; pull range +3 × 5 × 1; rerolls +1 × 5 × 1.
- Any upgrade not listed keeps its current values. Saves: all spent points return as unspent on the first load after this change.


## Telemetry and run summary

The meta-upgrade snapshot gains `damage` and reflects the new steps; record points spent per upgrade; bump the telemetry version.

## Tests

- Costs and caps; spending and refunding; the reset of spent points.

## How to check (playtest)

1. Open the upgrades panel: each upgrade shows its cost; +damage is there.
2. Buy and refund: points add up.
3. An old save shows all its points unspent.


## Not in this card

Removing projectile upgrades; the currency itself.
