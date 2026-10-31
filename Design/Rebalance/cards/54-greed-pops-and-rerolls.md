# Greed: gems pop, rerolls replace +% XP

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Greed).

## Why

Greed grows you faster but never kills anything, and gem pull range is its weakest pick. Gems that pop give it damage that rewards Greed's own playstyle (collecting in the middle of the crowd), and the pop keeps the pull range inside it. Separately, +% XP and double gems are the same perk twice: both mean "more XP". Double gems is the one you can see, so it stays; +% XP becomes rerolls. Greed is now "more stuff and more choice".

## Build

- **Replace the "+X gem pull range" perk** with a normal Greed perk: **"Gems pop when you pick them up: X damage to mobs around you, +1 gem pull range"**.
  - Damage per pop: 0.5 per pick (rarity and home bonus apply; picks add up).
  - The pop hits every mob within 1.5 around the player; the radius grows with area, like the Precision pop.
  - A double gem (card 51) pops for double damage, so the pop grows with Greed's own double-gem perk. Hot gems (Greedy Wig) pop like any other gem.
  - Each pick also adds +1 pull range, as the old perk did (scaled by rarity and the home bonus).
  - A small burst at the player when a gem pops, in the gem's color; reuse the visual style of the Precision crit pop. Many gems at once (the Greed Shrine's magnet) make many pops: that's the fun of it, no cap.
- **Replace the "+X% XP gain" perk** with a normal Greed perk: **"+X reroll"**: +1 per pick, on top of the 3 every run has. Rarity and the home bonus apply, rounded to the nearest whole reroll (Rare +3, Epic +6; the Politician's Common +2). The reroll button's count goes up at once.
- **Remove the XP gain stat** (`Stats.xpGain`, its calibration value and its stats-panel line): nothing else feeds it. The Greedy Wig's ×2 is its own rule and stays.
- The stats panel's "Rerolls" line shows the run's current count, not the calibration's 3.
- Greed's three normals become: rerolls, gems pop, double gems.
- Balance calculator: drop +% XP from the perk strategies; model the pop as damage per collected gem to the typical crowd reach. Rerolls don't move its curves.

## Telemetry and run summary

A new damage source, "Gem pops", shown in the run summary's damage list like the other sources. Record rerolls gained from perks next to rerolls used.

## Tests

- Without the pop perk, picking up a gem deals no damage. With it, a pickup damages every mob within the radius by the pop damage; a double gem twice that. Area grows the radius. The perk adds +1 pull range per pick.
- The reroll perk adds 1 / 3 / 6 rerolls at Common / Rare / Epic, and 2 for the Politician's Common.
- No XP gain perk is offered; XP from a gem is no longer multiplied by an XP stat.

## How to check (playtest)

1. Politician: Greed cards are rerolls, gems pop, double gems. No XP or pull-range card.
2. Take the reroll perk: the reroll button's count goes up by 2 (the Politician's home bonus).
3. Take gems pop and walk through gems next to mobs: small bursts, and the mobs nearby take damage.
4. Claim a Greed Shrine with the pop perk: every gem flies in and the crowd around you gets hit by a string of pops.

## Not in this card

Final numbers (card 58).
