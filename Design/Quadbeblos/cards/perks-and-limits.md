# Perks and limits

Context: `Design/Quadbeblos/README.md`. The design and every number: `Design/Quadbeblos/perk-rework.md`, sections "Perks" and "Limits". The perks are in `Perk.cs` and `PerkList.cs`; their numbers in `calibration.json` under `perks`.

## Why

The playtest showed perks that do too much in one card (first-hit crit, Firepower's damage-range-wander perk), parts nobody needs (gem pop's pull range, standing still's damage), and limits that are either missing or let a stat max out by accident.

## Build

- **First-hit crit is gone**: the perk, its stat, and the code in `CritResolver` that forces it. The Developer's duck stays the only forced crit.
- **Crit chance and crit multiplier become two perks**, each with its own card and weight.
- **Firepower's mixed perk** gets the new damage, range and wander, and its wander grows with rarity like the rest of the perk.
- **Standing still** no longer adds damage: only faster fire and wander.
- **Gem pop** no longer adds pull range.
- **Limits** exactly as in the "Limits" table. Each limit is a calibration value. At a limit the card is no longer offered, and near it the rarity steps down so a pick never goes past it, the way `DodgePerk` already works. Crit chance's limit counts the Beam's level bonus too.
- **Range's limit** leaves a weapon whose base range is already longer at its base.
- Card texts match what each perk does now, with the numbers it will give.
- Telemetry: the "First hits" forced-crit source goes; bump `RunTelemetry.CurrentVersion` if the recorded shape changes. The run summary drops whatever showed it.
- Calibration: follow "Conventions for every card" in `Design/Rebalance/README.md`, including the copy into `calibration-data.js` and `check_parity.rb`.

## Tests

- No offer ever contains the first-hit crit perk.
- Crit chance and crit multiplier are separate cards; each raises only its own stat.
- For every limited stat: picks stop at the limit, the card disappears at it, and the rarity steps down near it.
- Crit chance plus the Beam's level bonus never goes past the limit.
- The Firepower perk's wander at Rare and Epic is that many times its Common wander.
- Standing still leaves damage unchanged; gem pop leaves pull range unchanged.

## How to check (playtest)

1. Play the Developer and pick Precision cards. Crit chance and crit multiplier come as two cards; no "first hits always crit" card shows up.
2. Play Dibeblos and take Firepower's mixed perk at different rarities. The card's wander grows with the rarity.
3. Take the standing-still special. Damage in the TAB panel doesn't change; fire rate while standing does.
4. Take gem pop as the Politician. Gems pop; the pull range doesn't change.
5. Stack dodge as the Virus (or use the save editing in the project memory). The card stops appearing at the limit.

## Not in this card

Final perk sizes (the rebalance run); the area icon; projectiles; hero levels.

Run `ruby Design/BalanceCalc/calc.rb` before and after and put the comparison in the report. The calculator doesn't model schools yet, so the comparison is rough.
