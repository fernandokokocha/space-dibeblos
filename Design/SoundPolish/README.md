# Sound polish soundboard

Open `soundboard.html` in a browser. It plays one of the in-game songs (Dibeblos' `Music/dibeblos1.mp3`) and, for each
sound group, the clips the game uses today plus three new 8-bit space variants. Approve or reject
each one, adjust its volume against the music, then **Export** to download `sound-approval.json`.

Volumes mirror the game: music at 100% is its in-game volume; an effect at 100% plays at the
game's base effect volume (0.5). An effect's volume in the export is a multiplier on that.
The game imports every clip normalized (its loudest peak raised to full scale) and this page plays
the files as they are, so a file that peaks low sounds quieter here than in the game.

The new sounds are generated from `sounds.json` (one family per group, three subtle variants:
same sound, shifted pitch or timbre). A group can also list `repitched` copies of an existing clip (e.g. Casual Gem ±5 semitones, resampled, so higher is slightly shorter). Rebuild them and `soundboard-data.js` with:

    python3 generate.py

Only Python's standard library is used; output is 44.1 kHz 16-bit mono WAV, quantized to 64 levels
for the 8-bit sound and leveled toward the same -10 dB loudness as the game's approved clips.

The six per-mob death groups (`BlobDeath`, `RogueDeath`, …) don't exist in the game yet; using
them needs a code change after approval.
