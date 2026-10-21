# Space-themed four-enemy sprite pack

Review-only art pack; nothing is connected to gameplay.

- `viewer.html` — interactive comparison on the Game scene camera color (`#18183C`) and its cyan/violet tint family
- `sources/` — twelve generated 3×2 walk-cycle atlases
- `frames/` — six transparent 256×256 PNG walk frames per option
- `strips/` — horizontal 1536×256 transparent PNG strips
- `previews/` — matching animated GIF and lossless animated WebP previews
- `scale-comparison.png` — intended role sizes beside the current mob
- `prompts.md` — design names, palette intent, and shared generation direction
- `generate_sprite_pack.sh` — rebuilds all derived files from the source atlases

The original all-red pack remains untouched in `Design/MobSpritePack/`.

Review update: Moon Mite, Leakwalker, and Meteor Ram are marked approved in the viewer. All three Brute options retain their original designs but use revised heavy walk cycles with clearer foot alternation and weight transfer.

Regenerate with:

```sh
./Design/MobSpritePack-Space/generate_sprite_pack.sh
```
