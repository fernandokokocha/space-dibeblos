# Precision: first hits crit, one crit perk, pops grow by damage

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Precision).

## Why

Crit multiplier did nothing until you had crit chance, which starts at 0%, so it was a dead first pick. "First hits always crit" is Precision's real fantasy, and it lights up crit pops and crit healing even early on. The pop's radius now belongs to area (Control); the perk grows the pop's damage instead.

## Build

- **Base crit chance 1%**, for every hero.
- **One crit perk** replaces crit chance and crit multiplier: "+X% crit chance, +Y% crit multiplier", +5% chance and +10% multiplier per pick (rarity and home bonus apply to both).
- New normal Precision perk **"The first X hits on each mob always crit"**: X is 1 per pick at Common, 3 at Rare, 6 at Epic (home bonus rounds down); picks add up. Each mob counts its own hits; any hit counts (bullet, beam, blast, fetch, Pet Rock).
- **Crit kills pop** keeps its fixed radius, 1.2 × (1 + area) (card 47). Each pick now adds **+25% of the killing hit's damage** to the pop (rarity and home bonus apply).
  - Card text: "Crit kills pop for X% of the hit's damage".
- Crit healing doesn't change.
- Update `Design/BalanceCalc/calc.rb`: base crit 1%, the combined perk, first-hit crits (model it as crit on the first X hits per mob, by mob HP), and drop `critm`. Run it before and after.

## Requires in the game

Card 47 for area. Without it, the pop radius stays 1.2.

## Telemetry and run summary

Record first-hit crits. Pop damage keeps its source.

## Tests

- 1% crit with no perks.
- The combined perk adds both stats.
- First X hits on a mob always crit, the X+1st rolls normally; two mobs keep separate counts.
- Pop damage = hit damage × summed share; its radius follows area.

## How to check (playtest)

1. Developer: the first offer shows "+X% crit chance, +Y% crit multiplier", never a lone multiplier.
2. Take "first hits crit", shoot a Brute: its first hit always shows a crit number.
3. With crit pops and a crowd of Blobs: each crit kill pops, and a second pick makes pops hit harder, not wider.

## Not in this card

Crit healing; the duck (card 39); final numbers (card 58).
