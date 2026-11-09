# Area icon

Context: `Design/Quadbeblos/README.md`. The design: `Design/Quadbeblos/perk-rework.md`, section "Area is always visible", which lists everything area grows. Area is applied through `ControlEffects.AreaMultiplier`.

## Why

Area grows many different things, and the game never says which. The area card only says "+X% area".

## Build

- An **area icon** sits next to every number that area scales: perk cards, hero perk text in the picker, weapon and item descriptions in the loadout, and the TAB stats panel if it exists when you build this.
- The icon fits the game's look (`Design/UIRedesign/README.md`) and reads at card text size. Keep its generator next to it.
- The set of scaled things comes from one place in code, so a new area user can't be missed silently: every caller of `AreaMultiplier` is covered by it.
- Follow the UI text rules in `AGENTS.md`: nothing cropped; the layout grows to fit the text and the icon.

## Tests

- Every perk, hero perk, weapon and item whose number is scaled by area shows the icon; nothing else does.
- Every caller of `AreaMultiplier` maps to something that shows the icon.
- Fill each screen that gets the icon with its longest real text: no TMP text overflows or truncates.

## How to check (playtest)

1. Level up and look at the cards. Shockwave, intimidate, crit-kill pop and gem pop show the icon; damage and dodge don't.
2. In the picker, the Druid's and the Welder's hero perks show it.
3. In the loadout, the Plasma Grenade, the Dog Launcher and the Pet Rock show it; the Beam and the Laser don't.

## Not in this card

What area does or how much.
