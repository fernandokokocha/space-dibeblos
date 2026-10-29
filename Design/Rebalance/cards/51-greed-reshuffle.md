# Greed: double gems replace luck, gem healing grows with max HP

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Greed).

## Why

Luck was invisible and weak: +3 on a roll of 100, touching only perk rarity. Double gems show up every second and are clearly Greed. Gem healing gave a flat 1 HP, a third of the base 3 HP but nothing late in a run; a share of max HP keeps it useful.

## Build

- Remove the **luck** perk and the luck stat (nothing else feeds it): the stats panel line and the luck argument to the rarity roll. Rarity still rolls as with 0 luck.
- New normal Greed perk **"X% of gems are worth double"**: +5% per pick (rarity and home bonus apply; picks add up), at most 100%. Rolled when the gem drops; a double gem looks bigger. It stacks with the Greedy Wig's hot gems (×2 × 2).
- **Gem healing** heals **33% of max HP** instead of 1 HP (1 HP at the base 3 HP, as today). The gem threshold per pick doesn't change.
  - Card text: "Every N gems picked up heal X% of max HP".

## Telemetry and run summary

Record double gems dropped. Gem-healing amounts are already recorded.

## Tests

- No luck perk is offered; the stats panel has no luck line.
- With 100% double gems, every gem gives ×2 XP; with 0%, none.
- Gem healing heals a third of max HP.

## How to check (playtest)

1. Politician: Greed cards are XP, pull range and double gems.
2. Take double gems: some gems drop bigger, and picking one moves the XP bar twice as far.
3. With gem healing and a high max HP: each heal pops a bigger number than 1.

## Not in this card

Final numbers (card 52).
