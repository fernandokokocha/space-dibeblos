# Vampire Fangs replace Thorns

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Passive items"; "2. Pace of a run and perks → Schools".

## Why

Thorns returns almost nothing (players take 3–10 damage per run). Fangs is Precision's item: lifesteal, but at a price that makes it a choice, not a free stat.

## Build

- **Vampire Fangs**: every weapon hit heals 3% of the damage it dealt (overkill doesn't count). Every weapon, and the Pet Rock (card 44) if it exists.
  - The lifesteal path already exists: shots heal `damageDealt * stats.lifesteal` in `Bullet`, `LaserShot` and `PlasmaGrenade`. The Fangs set that value.
- **Every other healing is off** while wearing them: HP regen, crit healing, gem healing, the Toughness Shrine's heal (its shield still comes), the max HP perk's heal (max HP still rises).
- **No dead cards:** with the Fangs on, perks that only heal are never offered: HP regen, Precision's crit healing and Greed's gem healing.
- Item description: "Every hit heals 3% of its damage. No other healing works."
- **Thorns is removed**: from the item list, the unlock pool, the picker, the calculator's passive selector, `calibration.json` (`thorns`), its damage source, and its icon (`PassiveItems/thorns.png` and its `.meta`).
- **Saves:** a save with Thorns unlocked gets Vampire Fangs unlocked instead; a loadout that had Thorns equipped starts with no passive in that slot.
- Icon: `PassiveItems/vampire-fangs.png`, 256×256 like the others, in their style.

## Telemetry and run summary

Fangs healing gets its own heal source ("Vampire Fangs"); show it on the summary: "Fangs healed N HP". Record healing that was blocked, by source, so the rebalance can see what the Fangs cost.

## Tests

- A hit heals 3% of the damage dealt; overkill is not counted.
- With the Fangs: regen, crit healing, gem healing and the Toughness Shrine heal nothing; the shrine's shield still comes; max HP still rises.
- With the Fangs, HP regen, crit healing and gem healing never appear in an offer.
- A save with Thorns unlocked loads with Fangs unlocked and Thorns gone.

## How to check (playtest)

1. Equip the Fangs, take a hit, then shoot: HP climbs back slowly as you hit things.
2. Claim the Toughness Shrine: the shield appears, HP doesn't fill.
3. Level up a few times: no HP regen, crit healing or gem healing cards.
4. Open the loadout on an old save that had Thorns: Fangs is unlocked instead.

## Not in this card

Other items (cards 29, 36, 44); final numbers (card 42).
