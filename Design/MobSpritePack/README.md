# Four-enemy sprite pack

Review-only art pack; nothing is wired into gameplay.

- `viewer.html` — standalone comparison and animation viewer (open directly in a browser)
- `sources/` — the 12 generated transparent source illustrations
- `frames/` — six transparent 256×256 PNG frames per option
- `strips/` — horizontal 1536×256 PNG sprite strips, six frames each
- `previews/` — animated GIF and lossless animated WebP previews
- `scale-comparison.png` — intended relative in-game sizes beside the current mob
- `prompts.md` — the prompt set and option names
- `generate_sprite_pack.sh` — regenerates strips and previews from the source art with ffmpeg

Animation language is role-specific: the Brute lumbers, the Swarmer panic-scurries, the Spitter inflates before firing, and the Charger leans into a burst. The loops are concept animation for approval, not imported Unity clips.

To regenerate:

```sh
./Design/MobSpritePack/generate_sprite_pack.sh
```
