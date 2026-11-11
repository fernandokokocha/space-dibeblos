# Honest special level-up

Context: `Design/ReleasePolish/README.md`. The rolls live in `PerkList.RollPerks`; the screen in
`LevelUp.cs` (`LevelUpPresentation.ScreenFor`).

## Why

Every special level shows the special screen (gold header, "Level N · special"), but the roll falls back to normal perks when no
special is eligible. Then the player gets a "special" screen with normal perks on it.

It happens. Some specials are taken once (Bulk burn, Shockwave) and one has a cap (gem healing). A
Druid who takes Shockwave at the first special level and still holds only the Control school at the
next one has no special left. A Welder with Bulk burn is the same. If only one or two specials are
eligible, the screen shows only one or two cards.

## Build

- The screen follows the roll, not the level number. If the roll gave specials, it's the special
  screen; if it fell back to normal perks, it's a plain level-up: normal look, normal title and
  subtitle, reroll shown. (The user picked this over "specials from any school".)
- Fewer eligible specials than cards: show the ones there are; that is fine.
- Telemetry already records each offer; check it still says correctly whether it was a special.

## Tests

- Druid with Shockwave taken and only Control held: the next special level offers normal perks on
  the normal screen, with reroll.
- Same for the Welder and Bulk burn.
- With eligible specials, the special screen and only specials, as today.

## How to check (playtest)

1. Druid, take Shockwave at the first special level, then pick only Control perks.
2. At the next special level, you get a normal level-up: yellow header "Level N", reroll button.
3. Pick a perk from another school, reach the next special level: the gold header with that school's
   special.

## Not in this card

Which perks are specials, or how often special levels come.
