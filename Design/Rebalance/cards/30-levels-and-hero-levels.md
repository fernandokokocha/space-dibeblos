# Levels: the shop goes, 3 rerolls per run, heroes level up

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Levels"; "4. Heroes".

## Why

The shop should make the next runs easier, and nothing it sold did that without repeating a perk or a hero trait. Currency now levels up the things you play with, each becoming more like itself.

## Build

- Remove the shop: every upgrade in `upgrades[]` (luck, pull range, XP gain, rerolls, max HP, movement speed, HP regen), the upgrades panel, and refunding.
- **Rerolls:** every run has 3, fixed.
- **Levels:** a save holds a level (1–5) per hero, weapon and item; everything starts at 1. A level-up costs 1 / 2 / 3 / 4 currency (`levels.costs`). No refunds. Only unlocked things can level (locked items, a hostage hero still held).
- **Where:** in the hero picker, each hero shows its level and a level-up button with its cost and what the next level gives ("Level 3: a sheep every 4.5 s"). Disabled when currency is short or at level 5. The same control serves weapons and items in cards 31–32.
- **Hero levels** change the hero perk's own number, evenly from level 1 to level 5:
  - Dibeblos: standing-still fire rate up to 2× → 3×
  - Druid: a sheep every 6 s → 3 s
  - Welder: the shield comes back after 8 s → 4 s
  - Virus: dash recharge 4 s → 2 s
  - Developer: the duck's mob takes +0% → +50% damage, on top of the crit
  - Politician: switch chance 25% → 45%, for 5 s → 9 s
- The Developer's and the Politician's rows: if cards 39–40 aren't built yet, leave them out and note it; those cards' heroes then start at level 1 with the same control.
- Saves: currency spent on the old shop comes back as unspent currency, once, on the first load after this change.
- Run `Design/BalanceCalc/calc.rb` before and after (the shop stat upgrades leave the model; hero levels enter it where it models the hero perk).


## Requires in the game

Hero perks (22–25; 39–40 when built).

## Telemetry and run summary

The meta-upgrade snapshot is replaced by the levels of the hero, weapon and items in the run; bump the telemetry version. The run summary shows the hero's level next to its name.

## Tests

- Costs 1/2/3/4; level 5 is the cap; not enough currency → no level-up; a locked hero can't level.
- Each hero's perk value at levels 1, 3 and 5.
- A run starts with 3 rerolls.
- The one-time return of shop currency on an old save; a second load returns nothing.

## How to check (playtest)

1. Open the menu: no upgrades panel. The hero picker shows each hero at level 1 with a level-up button and its cost.
2. Start a run: the level-up shows 3 rerolls.
3. Level the Welder to 3 (costs 1 + 2): in a run, the shield comes back after about 6 s.
4. Try to level with too little currency: the button is disabled.
5. An old save with shop points spent: the points are back as currency, and the old upgrades are gone.


## Not in this card

Weapon levels (31), item levels (32).
