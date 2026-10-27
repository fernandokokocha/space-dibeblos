# Precision special: crits heal

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Precision).

## Why

Lifesteal's new home, and the main healing for heroes without Toughness.

## Build

- New Precision special: every crit heals a share of max HP, with no cooldown: `perks.critHealMaxHpSharePerLevel: 0.0075` (0.75%) per level. It stacks like Close call: each pick adds a level, and the special keeps being offered at later 5th levels.
- Small on purpose: more crit chance, attack speed and projectiles all mean more healing. Never above max HP.
- A green "+X" on the hero for the total healed over about a second (`perks.critHealPopupInterval: 1`), shown only when it rounds to at least 0.1 (`perks.critHealPopupMinimum`).
- Card text shows the next level's amount: "Every crit heals 0.75% of max HP", then 1.5%.
- Balance: `Design/BalanceCalc` models the expected HP healed per second at levels 1–3. Started at 2%, lowered to 0.75% so the late-game peak stays below the weakest mob's contact damage.

## Telemetry and run summary

Record HP healed by crits.

## Tests

- Two crits in a row both heal; never above max HP.
- Level 2 heals twice as much as level 1.
- The special is offered again after a pick, and its card text goes up.
- The popup rounds the second's total and hides totals below 0.1.

## How to check (playtest)

1. Take crit chance, get hurt, take this at a 5th level, and crit rapidly: every crit heals, and a green total shows about once a second.
2. At the next 5th level the special is offered again at 1.5%.


## Not in this card

Other Precision perks.
