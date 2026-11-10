# One blast

Context: `Design/ReleasePolish/README.md`. The shockwave: `ControlEffects.cs` (`ShockwaveRuntime`,
`ApplyShockwaveBurst`). The shield pop: `ShieldPopEffects.cs`, fired by `PlayerShield` for both the
Welder's shield and the Bulk Shrine's one-time shield.

## Why

The Welder's shield and the one-time Bulk shield already pop the same way. The Control shockwave is
a second copy of the same idea that behaves differently. It plays a sound and the pop doesn't. It
pushes every mob it catches, but the pop pushes only survivors. They have different rings and
radius rules, and different telemetry. To the player they all look like the same blast, so they
should work the same.

## Build

- One blast, used by all three: the Control shockwave, the Welder's shield pop and the one-time
  shield pop. Who it catches, how it pushes, the ring (look and timing, matched to the hit), the
  sound, how area grows it, and what it never moves (the boss, shrine guards) are all the same.
- **Only the damage differs** (the user's choice): the shockwave keeps its crowd damage and its
  Control-home bonus; the pops keep the player's max HP × the multiplier. Both still count as hits
  for freeze, and frozen mobs take double.
- Where the two differ today, pick one behaviour and say which in the report: push mobs that die or
  not, one radius or two, shield break sound plus the blast sound or one of them.
- Each keeps its own damage source name in telemetry. The blast count is recorded the same way for
  all three.
- Delete the copy: one ring drawing, one burst loop.

## Tests

- The same set of mobs around the player is caught and pushed the same way by a shockwave and by a
  pop of the same radius.
- Only the damage differs: crowd damage for the shockwave, max HP × multiplier for a pop.
- The boss and a shrine guard take damage from all three and are never pushed.
- A Welder holding the one-time shield pops twice over two hits, as today.

## How to check (playtest)

1. Druid with Shockwave: watch and listen to a blast.
2. Welder, let a mob hit you: the shield pop looks and sounds the same and pushes the same.
3. Any hero, claim the Bulk Shrine, get hit: the same blast once.
4. Near the boss or a shrine guard: they take damage and stay put.

## Not in this card

Damage numbers and the shockwave interval (the calibration run settled them).
