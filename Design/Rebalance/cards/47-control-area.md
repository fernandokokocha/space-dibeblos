# Control: area, and frozen mobs take double damage

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Control, area); "4. Heroes" (Druid).

## Why

Control had no stat of its own to grow with and nothing that dealt damage. Area is the stat: the bigger your circles, the more of the crowd you control. Its circles reach other schools too: the Bulk intimidate aura, the Precision pop, the Pet Rock. Frozen mobs taking double damage gives Control its second job.

## Build

- New normal Control perk **"+X% area"**: +15% per pick (rarity and home bonus apply; picks add up). It multiplies:
  - the Bulk intimidate aura's radius (it moved from Control in card 45);
  - the shockwave's radius;
  - the Precision crit-kill pop's radius;
  - the Pet Rock's orbit radius, if the Pet Rock exists (card 44);
  - the Druid's sheep duration: 3 s × (1 + area), at most 12 s. This replaces "+1 s per Control perk" from card 23.
- Area never touches weapons: bullet size, Laser width, Grenade blast and Dog fetch radius stay as they are.
- Area works outside Control too (a Control Shrine pick), but does little there. That is accepted. A Control + Bulk build gets the most from it.
- **Frozen mobs take ×2 damage** from every source while frozen. It's part of the freeze rule, not a new perk; the freeze card's text grows a line: "X% chance to freeze mobs for 1.5 s on hit; frozen mobs take double damage". It also applies to the Control Shrine's freeze.
- Show area on the stats panel.
- Hero picker text for the Druid: "Every 6 s, a random mob becomes a sheep for X s (longer with area). Sheep take double damage."

## Requires in the game

Card 45 (range out of Control, armor in, the aura moved to Bulk). Without it, add area anyway; it still grows the slow aura wherever that sits.

## Telemetry and run summary

Record area at the end of the run. Damage dealt to frozen mobs needs no new source.

## Tests

- Area multiplies the aura, shockwave and pop radii, and the sheep duration with its 12 s cap.
- Weapons ignore area.
- A frozen mob takes double damage; it takes normal damage once it thaws.

## How to check (playtest)

1. Druid with the Pet Rock, take area: the rock's orbit grows visibly. Later the shockwave's circle is bigger too.
2. Welder with the intimidate aura, take area from a Control Shrine: the aura circle grows.
3. Freeze a Brute and shoot it: the damage numbers double while it's blue.
4. Druid with area: sheep stay sheep longer and a herd forms sooner.

## Not in this card

The shockwave's damage (card 48); final numbers (card 52).
