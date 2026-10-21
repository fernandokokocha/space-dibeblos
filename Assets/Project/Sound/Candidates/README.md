# Space Dibeblos sound candidates

This folder is an audition pack only. Nothing here is wired into the game.

Open `Soundboard.html` in a browser to play all 18 candidates and mark each one
Approve or Reject. Decisions are saved in that browser and can be copied as JSON.

The WAV files are 44.1 kHz, mono, unsigned 8-bit PCM. Their reusable sfxr-style
parameters live in `sfxr-definitions.json`. To rebuild every WAV from those
definitions, run:

```sh
python3 generate_sfxr.py
```

The generator uses only Python's standard library. `seed` makes noise waveforms
deterministic, so regeneration produces the same files.

