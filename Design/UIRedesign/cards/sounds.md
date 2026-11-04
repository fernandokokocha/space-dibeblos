# Sounds: the silent moments

Context: `Design/SoundPolish/README.md`: how sounds are auditioned and approved, and how the game
loads them (one folder per sound under `Assets/Project/Resources/Sounds/Approved/`).

## Why

Some moments in the game are still silent. Shrine appears, shrine claim (the beep is gone), chest
pickup, hero unlock and player death already have their sounds, and the music stops on player
death; this card covers the rest.

## The sounds

The user delivers prototype files for these into `Design/SoundPolish/delivered/`, one folder per
sound. Wire in what has arrived; list what hasn't in the report. Raise them the way
`Approved/raise_delivered_sounds.rb` raises the earlier ones, by the gain the user sets in the
Sound Audition.

Must have:

- **item pickup**

Nice to have:

- **victory**: the boss is down and the run is won
- **freeze**: the Control Shrine and the freeze perk
- **Precision Shrine** detonating the screen
- **Greed Shrine** pulling every gem
- **Firepower Shrine** frenzy starting
- **perk effects**: crit pop, gem pop, Bulk burn, close-call zap
- **grenade throw**: today only the blast has a sound

## Build

- Each delivered sound becomes its own sound in the game: its own folder, its own entry next to the
  existing ones, played at its moment.
- Add each one to the soundboard and the Sound Audition, so it can be compared against the music
  like the rest.
- Frequent sounds (perk effects, freeze) must not drown out gem pickups or hits; give them a volume
  or a cooldown so a crowd doesn't turn them into noise.

## Tests

Every new sound has at least one clip the game can load, and each moment asks for its own sound.

## How to check (playtest)

1. Pick up an item: its sound plays once.
2. Then every nice-to-have that arrived, at its moment, during a dense wave: still readable over the
   fight.

## Not in this card

New music.
