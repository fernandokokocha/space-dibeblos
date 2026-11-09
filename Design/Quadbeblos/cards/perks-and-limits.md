# Perks and limits

Context: `Design/Quadbeblos/README.md`. The design and every number: `Design/Quadbeblos/perk-rework.md`, sections "Perks" and "Limits". The perks are in `Perk.cs` and `PerkList.cs`; their numbers in `calibration.json` under `perks`. Dibeblos's hero perk: section "Heroes", with hero levels in `HeroLevels.cs`.

## Why

The playtest showed perks that do too much in one card (first-hit crit, Firepower's damage-range-wander perk), parts nobody needs (gem pop's pull range, standing still's damage), and limits that are either missing or let a stat max out by accident. Firepower was pure damage; it gets knockback for control and survival. Extra projectiles stopped being special once every weapon gets them, so Dibeblos goes back to standing still.

## Build

- **First-hit crit is gone**: the perk, its stat, and the code in `CritResolver` that forces it. The Developer's duck stays the only forced crit.
- **Crit chance and crit multiplier become two perks**, each with its own card and weight.
- **Firepower's normal perks are damage, knockback and the big shot.**
  - **Knockback** is new: every hit pushes the mob away from you, further per rarity, up to its limit. The boss and shrine guards are never pushed (every push already skips them).
  - **The big shot** loses its own knockback and keeps its damage. A big shot pushes like any other shot.
- **Firepower's mixed perk becomes Firepower's special, "sloppy"**: the damage, range and wander per pick from the design, repeatable. Past the range limit it is still offered; only its range part stops.
- **Standing still stops being a Firepower perk and becomes Dibeblos's hero perk**, replacing his extra projectiles. It keeps the ramp and the full-speed glow, adds no damage and no wander, and grows from its level 1 value to its level 5 value by hero level, like the other hero perks. His picker text says so; his joke line stays.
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
- Firepower's normal offers are damage, knockback and the big shot; the sloppy perk only ever comes as a special, and can be picked again.
- Knockback pushes further per pick and per rarity, stops at its limit, and never moves the boss or a shrine guard. A big shot pushes the same as a normal shot.
- Dibeblos standing still fires faster up to his level's value, with damage and wander unchanged; at each hero level the value matches the design. No other hero has it, and no offer contains it.
- Gem pop leaves pull range unchanged.

## How to check (playtest)

1. Play the Developer and pick Precision cards. Crit chance and crit multiplier come as two cards; no "first hits always crit" card shows up.
2. Play the Welder and take Firepower cards. Knockback pushes mobs further with each pick, and a Brute gets held off; the boss doesn't budge. The big shot hits hard but pushes like any shot.
3. Reach a special level with Firepower. The sloppy perk is offered, and range and wander grow with each pick. No standing-still card shows up.
4. Play Dibeblos and stand still. Fire speeds up over about a second and a half; shots go straight; damage in the TAB panel doesn't change. Raise his hero level to 5 (save editing in the project memory): the speed-up is bigger.
5. Take gem pop as the Politician. Gems pop; the pull range doesn't change.
6. Stack dodge as the Virus (or use the save editing in the project memory). The card stops appearing at the limit.

## Not in this card

Final perk sizes (the rebalance run); the area icon; projectiles; hero-level stats.

Run `ruby Design/BalanceCalc/calc.rb` before and after and put the comparison in the report. The calculator doesn't model schools yet, so the comparison is rough.
