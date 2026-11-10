# Shrine guard touch

Context: `Design/ReleasePolish/README.md`. The guard is set up in `ShrineManager.cs` (`SpawnGuard`);
touch damage lives in `DealDamage.cs`.

## Why

A shrine guard is a mob you have to beat to claim the shrine. Today it deals no touch damage: its
`DealDamage` is switched off, so you can stand on it for free. It also never trades touch damage with
the mobs the Politician switches to his side.

It can't be moved, and that stays: its body is kinematic and frozen, and every push skips it.

## Build

- The guard deals touch damage to the player like any mob of its kind, while it is guarding.
- It trades touch damage with switched mobs like any mob (it hurts them and they hurt it). It can't
  be switched itself, as today.
- It still never moves: not from knockback (perk or weapon), the shockwave, the shield pop, the
  Politician's swing, the crowd, or the player walking into it.
- Its touch is frozen by the Freeze Shrine like every mob's.
- When the guard dies, nothing changes: the shrine is claimed as today.

## Tests

- Touching the guard hurts the player, with the mob's normal cooldown.
- A switched mob touching the guard: both take damage.
- The guard doesn't move from a knockback hit, the shockwave or the shield pop, and isn't moved by
  the player or other mobs walking into it.

## How to check (playtest)

1. Find a shrine and walk into its guard. You take damage, like touching any mob.
2. Shoot it with knockback (perk or weapon), use the shockwave and shield pop next to it: it stays put.
3. As the Politician, switch a mob and lead it into the guard: they hurt each other.

## Not in this card

Guard HP, its shots, and shrine rewards.
