# Shrines: one per school, with a level-up

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines".

## Why

Shrine rewards last 5–10 s and every guard dies instantly, so shrines neither help you pull ahead nor ask for a decision.

## Build

- Each shrine belongs to a school: Frenzy Firepower, Bomb Precision, Freeze Control, Magnet Greed (plus any shrine types added later).
- Claiming: the instant effect as today, then a level-up screen with that school's 3 normal perks, at least Rare. It ignores your school lock and doesn't count as one of your schools.
- A hero's banned school's shrine never appears for that hero.
- Remove the Free Level shrine.
- Schedule: `shrines.spawnTimes: [150, 270, 360, 450]`; types drawn from the hero's allowed shrine types without repeats.
- Guard HP per shrine: `shrines.guardHp: [{"mob":"Blob","times":1},{"mob":"Charger","times":1},{"mob":"Brute","times":1},{"mob":"Brute","times":2}]`, read from the mobs' current HP. Guards stay static and shooting.


## Requires in the game

Perk schools (README section 2); banned schools (card 21) — without them, every type is allowed.

## Telemetry and run summary

Shrines are recorded by type already; also record each shrine's guard HP and the perk picked from it (marked as a shrine level-up).

## Tests

- Schedule; no repeats; no banned shrine; guard HP from the mob table; the level-up offers only that school.

## How to check (playtest)

1. Shrines appear at 2:30, 4:30, 6:00, 7:30.
2. The first guard dies in a hit; the third takes a while.
3. Claim Frenzy: double speed, then three Firepower cards — even if Firepower isn't one of yours.
4. As the Druid, no Frenzy over several runs (Firepower is banned).
5. Free Level never appears.


## Not in this card

Patch-up and Zoomies shrines; shrines during the boss.
