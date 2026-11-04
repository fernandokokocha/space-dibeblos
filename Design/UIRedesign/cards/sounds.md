# Sounds: the silent moments

Context: `Design/SoundPolish/README.md`: how sounds are auditioned and approved, and how the game
loads them (one folder per sound under `Assets/Project/Resources/Sounds/Approved/`).

## Why

Some of the best moments in the game are silent, and the shrines still beep with placeholder tones
generated in code.

## The sounds

The user delivers prototype files for these into `Design/SoundPolish/delivered/`, one folder per
sound. Wire in what has arrived; list what hasn't in the report.

Must have:

- **item pickup**
- **hero unlock**: wherever a hero gets unlocked (hostage rescue, menu); the bigger of the two
- **player death**: when the run is lost
- **shrine appears** and **shrine claimed**: replace the generated tones in `ShrineManager`

Nice to have:

- **victory**: the boss is down and the run is won
- **chest opening**
- **freeze**: the Control Shrine and the freeze perk
- **Precision Shrine** detonating the screen
- **Greed Shrine** pulling every gem
- **Firepower Shrine** frenzy starting
- **perk effects**: crit pop, gem pop, Bulk burn, close-call zap
- **grenade throw**: today only the blast has a sound

## Build

- Each delivered sound becomes its own sound in the game: its own folder, its own entry next to the
  existing ones, played at its moment.
- Add each one to the soundboard as an approved clip, so it can be compared against the music like
  the rest. Set its volume by ear against the music, and list the volumes as assumptions.
- Frequent sounds (perk effects, freeze) must not drown out gem pickups or hits; give them a volume
  or a cooldown so a crowd doesn't turn them into noise.

## Tests

Every new sound has at least one clip the game can load, and each moment asks for its own sound.

## How to check (playtest)

1. Pick up an item, then unlock a hero: each plays its sound once.
2. Find a shrine: its appearance and its claim play the new sounds, not beeps.
3. Die: the death sound plays.
4. Then every nice-to-have that arrived, at its moment, during a dense wave: still readable over the
   fight.

## Not in this card

Music; the shrine level-up sound (it already exists).
