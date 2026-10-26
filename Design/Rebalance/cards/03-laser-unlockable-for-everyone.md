# Laser becomes an unlock, usable by every hero

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "1. Currency and unlocks → Unlock pool".

## Why

The Laser was Dibeblos-only and the whole of Dibeblos's identity; it is also the strongest weapon in the model. As an unlock it grows the pool to 8 items and becomes everyone's reward.

## Build

- Move the Laser from the starting items to the unlockable items; unlocking it works like any other item.
- Any hero can equip it once unlocked.
- Existing saves don't get it for free: it is unlocked like any other item.
- Dibeblos picks from the other unlocked weapons until then.


## Telemetry and run summary

Nothing new beyond the existing unlock and item records; check the Laser shows in both.

## Tests

- `LoadoutTests`: Laser is locked on a fresh save, unlockable, equippable by all four heroes once unlocked.

## How to check (playtest)

1. Fresh save: the Laser card shows LOCKED for every hero, Dibeblos included.
2. Unlock it (chest, or a dev save): every hero can equip it and fire it.


## Not in this card

How chests drop; the new Dibeblos trait.
