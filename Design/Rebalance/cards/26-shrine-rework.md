# Shrines: one per school, with a level-up

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines".

## Why

Shrine rewards last 5–10 s and every guard dies instantly, so shrines neither help you pull ahead nor ask for a decision.

## Build

- Each shrine belongs to a school and is named only after it: Firepower Shrine (was Frenzy), Precision Shrine (was Bomb), Control Shrine (was Freeze), Greed Shrine (was Magnet), plus any added later. The new name replaces the old one everywhere the player sees it: the shrine, the banner ("A Control Shrine has appeared!"), the reward pop-up, the HUD timer, the run summary.
- Claiming: the instant effect as today, then a **shrine level-up**:
  - titled with the shrine's name, with "one free <School> perk" under it; normal level-ups stay untitled;
  - only that school's 3 normal perks, at least Rare; never a special;
  - a one-off extra pick, not a level: the level number and XP bar don't move, so special (5th) levels stay where they were;
  - no reroll button;
  - ignores your school lock and doesn't count as one of your schools.
- A hero's banned school's shrine never appears for that hero.
- Remove the Free Level shrine.
- Schedule: `shrines.spawnTimes: [150, 270, 360, 450]`; types drawn from the hero's allowed shrine types without repeats.
- Guard HP per shrine: `shrines.guardHp: [{"mob":"Blob","times":1},{"mob":"Charger","times":1},{"mob":"Brute","times":1},{"mob":"Brute","times":2}]`, read from the mobs' current HP. Guards stay static and shooting.


## Requires in the game

Perk schools (README section 2); banned schools (card 21) — without them, every type is allowed.

## Telemetry and run summary

Shrines are recorded by type already; also record each shrine's guard HP and the perk picked from it (marked as a shrine level-up).

## Tests

- Schedule; no repeats; no banned shrine; guard HP from the mob table; the shrine level-up offers exactly that school's normal perks, never a special, and leaves the level unchanged.

## How to check (playtest)

1. Shrines appear at 2:30, 4:30, 6:00, 7:30.
2. The first guard dies in a hit; the third takes a while.
3. A banner says "A … Shrine has appeared!" with a school's name; no Frenzy, Bomb, Freeze or Magnet anywhere.
4. Claim the Firepower Shrine: double speed, then a level-up titled "Firepower Shrine — one free Firepower perk" with three Firepower cards, even if Firepower isn't one of yours. The level counter doesn't change.
5. Claim a shrine just before a 5th level: the shrine level-up has no specials, and the next real level-up still brings them on time.
6. As the Druid, no Firepower Shrine over several runs (Firepower is banned).
7. Free Level never appears.


## Not in this card

The Toughness and Swift Shrines; shrines during the boss.
