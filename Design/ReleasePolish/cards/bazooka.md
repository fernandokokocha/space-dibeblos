# Bazooka

Context: `Design/ReleasePolish/README.md`. The look: `Design/UIRedesign/README.md`. Numbers and
conventions: `Design/Rebalance/README.md`, "Conventions for every card". The calculator:
`Design/BalanceCalc/` and its README.

## Why

The Dog Launcher loses its knockback. Knockback is fun when it's big and you feel it, so it moves to
a weapon built around it: slow, heavy shots that hit hard and throw mobs back.

## Build

- **A new weapon, a bazooka-ish thing.** It fires slowly; each shot hits hard and knocks the mob it
  hits far back. It is the slowest and hardest-hitting weapon, so it should feel different from the
  Beam, the Laser and the Plasma Grenade.
- The sound is the user's: `SoundEffect.BazookaShot`, already delivered at
  `Assets/Project/Resources/Sounds/Approved/BazookaShot/` (raised by `raise_delivered_sounds.rb`).
  Add the enum value; the folder is already named after it.
- The name and art are open. The user said "like a bazooka or something". Make it goofy and this
  game's own, not a stock military bazooka. Pick the funniest option and list it as an assumption.
- Knockback never moves the boss or a shrine guard (like every other push).
- It is unlocked from the chest, like the Laser and the Plasma Grenade (`Loadout.UnlockableItems`).
  It is an assumption: say so in the report.
- Follow how the existing weapons are wired: `Loadout`, `calibration.json` (its own weapon entry,
  with its own knockback), weapon levels (same shape as the others), catalog, hero wizard, icon,
  projectile visuals. Keep the art and sound generators next to what they produce.
- Telemetry and run summary: its damage has its own source name.
- Balance calculator: add it to `Design/BalanceCalc/weapons.rb`. Its starting numbers should land it
  among the other weapons on the calculator's checks, and its first hit at level 1 kills a Blob, like
  every weapon's (see the calibration tests).

## Report

- `ruby Design/BalanceCalc/calc.rb` before and after, with the new weapon in the comparison.
- The name and look you chose, and why it's funny.

## Tests

- A hit deals the weapon's damage and pushes the mob by its knockback, away from the player.
- A hit on the boss or a shrine guard deals damage and doesn't move it.
- Its first hit at level 1 kills a Blob.
- It is in the unlockable items and can come out of a chest.
- The catalog and hero wizard entries fit without cropping (see `AGENTS.md`).

## How to check (playtest)

1. Unlock it (the chest, or the save editing in the project memory) and pick it in the hero wizard.
2. Early wave: each shot kills or throws a mob far back; the shots are slow.
3. Hit the boss and a shrine guard: they take damage and don't move.
4. Take the knockback perk: mobs fly even further.
5. Open the catalog: the weapon is there with its icon and text.

## Not in this card

Removing the Dog's knockback (Dog just fetches).
