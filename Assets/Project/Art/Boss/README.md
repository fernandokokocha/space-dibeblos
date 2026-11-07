# Negative Dibeblos boss animation

The approved static design is `Design/BossSpritePack/candidates/a-negative-dibeblos.png`.
`source/NegativeDibeblos-Poses-Source.png` was generated with the built-in image generation tool,
using that approved image as the strict identity reference. The revised full-stride movement strip
is `source/NegativeDibeblos-Move-Source.png`. `generate_atlas.sh` places its four supplied one-side
walk frames directly into a 1280×1280 atlas with sixteen 320×320 cells for Unity, without mirroring
or regenerating any frame. Set `PYTHON_WITH_PIL` if Pillow is unavailable to the default `python3`.

Pose order, left to right:

1. the four supplied one-side walk frames, in source order;
2. shot anticipation, shot release, recoil, recovery;
3. slam wind-up, slam impact, tantrum, rush;
4. hiccup squash, hiccup stretch, death hit, collapsed.

The import uses 60 pixels per unit and a bottom-centre pivot. This keeps the visible body at about
the current boss's screen height. Its 4.20 × 4.75 unit contact capsule keeps the approved size and
is shifted slightly downward to better follow the lower body.

The full generation prompt is recorded in `Design/BossSpritePack/prompts.md` under “Approved
animation atlas”.
