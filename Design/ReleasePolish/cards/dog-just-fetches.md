# Dog just fetches

Context: `Design/ReleasePolish/README.md`.

## Why

The Dog Launcher does two things: it knocks the bitten mob back and then runs to the next one. The
knockback makes it feel muddled and it belongs to a heavier weapon (the Bazooka). The Dog should
just bite, then fetch the next target.

## Build

- The Dog's bite no longer knocks back. Everything else stays: the bite, the second bite on the next
  mob in reach, its damage and how area grows the fetch reach.
- The Firepower knockback perk still applies to Dog bites, like to every other weapon.
- Remove the Dog's `knockback` from `calibration.json` and its C# class if nothing else reads it;
  update the balance calculator if it models it.
- Any text that mentions the Dog's knockback (catalog, hero wizard, weapon level lines) stops
  mentioning it.

## Report

`ruby Design/BalanceCalc/calc.rb` before and after.

## Tests

- A Dog bite, with no knockback perk, leaves the mob where it was.
- With the knockback perk, a Dog bite pushes the mob by the perk's amount.
- The Dog still fetches the next mob in reach after the first bite.

## How to check (playtest)

1. Play with the Dog Launcher, no perks: bitten mobs stay where they are; the dog runs on to the next.
2. Take the knockback perk: now bites push mobs back.
3. Open the catalog and the hero wizard: nothing says the Dog knocks back.

## Not in this card

The new knockback weapon (Bazooka).
