# Currency cap

Context: `Design/Quadbeblos/README.md`. The design: `Design/Quadbeblos/perk-rework.md`, section "Currency". Drops are in `CurrencyDrops.cs`; numbers in `calibration.json` under `currency`.

## Why

Hero levels are strong now, so currency has to come slower. A run gives fewer upgrade gems, and their timing is fixed: one for surviving a while, one for going further.

## Build

- The per-run cap goes down to the value in "Currency". The boss's gems stay on top of it.
- **The first** can drop from any eligible kill; the existing guarantee still makes the next eligible kill drop it if nothing has by then.
- **The second** can drop only after the time in "Currency".
- Both times are calibration values.
- The run summary and telemetry already record currency; check they still read right.
- Calibration: follow "Conventions for every card" in `Design/Rebalance/README.md`.

## Tests

- No run gives more than the cap from kills; the boss adds its own on top.
- The second gem never drops before its time; the first can.
- With no drop by the guarantee time, the next eligible kill drops the first.

## How to check (playtest)

1. Play past the second gem's time. You get two, never three.
2. Die early. At most one.
3. Kill the boss (or skip ahead with a testbed, never left on main). Its gems come on top.

## Not in this card

Level costs; stage targets (the rebalance run).
