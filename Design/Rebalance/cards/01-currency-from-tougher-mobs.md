# Currency drops from tougher mobs

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "The problem", "1. Currency and unlocks → Currency".

## Why

All four playtests earned 0 currency, so runs left nothing behind. Every run past ~2:30 should take home 1–3 points.

## Build

- Upgrade-gem chance per kill: Rogue 4%, Leakwalker 8%, Brute 20%, Charger 60%; Blob and Swarmer 0%. XP drops stay as they are (currency comes on top, `upgradeReplacesGems: false` for these mobs).
- At most 3 upgrade gems drop per run (`currency.perRunCap`). After that, mobs drop none.
- Guarantee: if no upgrade gem has dropped by 4:00 (`currency.guaranteeAfter: 240`), the next kill of an eligible mob drops one.
- The boss drops 2 upgrade gems on death (`currency.bossDrops: 2`), not counted against the cap.


## Telemetry and run summary

Upgrade gems dropped/picked are recorded already; also record the boss's gems separately and the drop time of each upgrade gem. The summary shows currency earned this run (and "cap reached" when it is).

## Tests

- A pure drop decision (mob, roll, gems dropped so far, run time) → drop or not: covers Blob never, the cap, the 4:00 guarantee.
- The boss drop ignores the cap.

## How to check (playtest)

1. Start a run, kill only Blobs and Swarmers for two minutes: no upgrade gems.
2. Kill the 2:00 Charger: an upgrade gem drops more often than not.
3. Survive past 4:00 having dropped none (avoid Chargers): the next Rogue you kill drops one.
4. In a long run, count upgrade gems: never more than 3.
5. The run summary's "upgrades gathered" matches what you picked up.


## Not in this card

Shop changes; any item or perk that raises currency drops.
