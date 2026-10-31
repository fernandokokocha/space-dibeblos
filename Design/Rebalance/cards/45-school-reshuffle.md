# Schools reshuffle: move four perks, remove two, Toughness becomes Bulk

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (the 2026-10-29 reshuffle and the 2026-10-30 additions); "3. Shrines".

## Why

Firepower, Swift and Control did one thing each, and Toughness owned all the tankiness: a hero who bans it (the Virus) could only dodge. This card moves the perks that belong elsewhere and removes the two that go, so cards 46–51 can fill the empty slots. Armor goes to Control, so tankiness lives in two schools. Toughness gets a goofier name, and a scary aura that fits it.

## Build

- **+% attack speed** moves from Firepower to Swift. Same numbers and text. The Dibeblos hero perk and the Firepower Shrine's 2× attack speed don't change.
- **+% attack range** moves from Control to Firepower. Same numbers and text.
- **+X armor** moves from Toughness to Control. Same numbers and text.
- **The slow aura** moves from Control to Toughness and becomes the intimidate aura: same radius, slow and visual, new text: "Mobs near you are intimidated: X% slower". Assumption: the circle takes Bulk's school colour.
- **Toughness is renamed Bulk**, everywhere it shows and in code: the `PerkSchool` value, the shrine (`ShrineType`, "Bulk Shrine", "one free Bulk perk"), `ToughnessEffects` and the `toughness*` calibration keys, the hero calibration (`homeSchool` / `bannedSchool`), the burn's damage source ("Bulk Sparks"), the school visuals, the stats panel and the run summary. The Virus's joke line "Doesn't bulk." stays: it's the pun now.
- **Shrine level-up cards are always Common.** They used to be at least Rare. They still never count as one of your schools.
- Remove **leftover damage jumps to the nearest mob** (card 16): the perk, its effect, its zap visual, its damage source, its calibration values and its tests. Remove it from `Design/BalanceCalc/calc.rb` (`leftover` in `OFFENSIVE_PERKS` and the overflow model). Run the calculator before and after.
- Remove **a dodge leaves a copy of you** (card 17): the perk, `SwiftCopyRuntime`, its calibration values and its tests.
- Afterwards each school has: Firepower damage · range (special +1 projectile); Swift attack speed · dodge · movement speed; Bulk max HP · HP regen · intimidate aura (special: the burn); Control freeze · armor (special: shockwave). The missing third perks come in cards 46 (Firepower) and 47 (Control, area). Until then those schools have two normals; a shrine of theirs shows two cards.
- Hero home bonuses follow the perks: the Welder's +50% now applies to the aura, not armor; the Druid's applies to armor.

## Telemetry and run summary

Drop the leftover-damage source and copies made. School names change: new runs record "Bulk" and "Bulk Sparks". Old runs that recorded "Toughness", "Toughness Shrine", "Toughness Sparks", leftover damage or copies still have to load and show; reading "Toughness" as Bulk is fine. If the shape changes, bump `RunTelemetry.CurrentVersion`. Saves that store a school or shrine by name load the same way.

## Tests

- Attack speed is a Swift perk, range a Firepower perk, armor a Control perk, the aura a Bulk perk (a Virus home bonus applies to attack speed; a Dibeblos home bonus to range; a Druid home bonus to armor; a Welder home bonus to the aura).
- The Virus (bans Bulk) can be offered armor; the Politician (bans Control) never is.
- Neither removed perk is ever offered.
- Every shrine level-up card is Common, whatever the roll.
- A shrine pick doesn't add its school to your three. That rule sits in `LevelUp` (a MonoBehaviour); move it into a plain class so an EditMode test can cover it.
- An old run with "Toughness" in it loads.

## How to check (playtest)

1. Dibeblos: Firepower cards show damage and range, never attack speed.
2. Virus: attack speed shows up among Swift cards, with the +50% home bonus in its number. Armor shows up among Control cards.
3. Welder: the hero picker, the cards and the HUD say Bulk; the aura card reads "intimidated", with the +50% home bonus in its number. Take it: the circle is around you and mobs in it slow down.
4. Druid: armor shows up among Control cards, with the +50% home bonus.
5. Claim any shrine: its cards are all Common, and the next normal level-up doesn't reserve a card for that school.
6. No card mentions leftover damage or a copy of you. Nothing anywhere says Toughness.
7. An old run in the run history still opens.

## Not in this card

The new perks (46–51); final numbers (card 58).
