# Space Dibeblos sound candidates

This folder is an audition pack only. Nothing here is wired into the game.

Open `Soundboard.html` in a browser to review the eleven sound-effect events that
are currently used by the game. Every section contains five flavors: the current
in-game clip and four new 8-bit alternatives. Decisions are saved in that browser
and can be copied as JSON.

The candidate WAV files are 44.1 kHz, mono, unsigned 8-bit PCM. Their reusable
sfxr-style parameters and the current clip paths live in `sfxr-definitions.json`.
To rebuild every candidate WAV and `soundboard-data.jsonp`, run:

```sh
python3 generate_sfxr.py
```

The generator uses only Python's standard library. `seed` makes noise waveforms
deterministic, so regeneration produces the same files.

