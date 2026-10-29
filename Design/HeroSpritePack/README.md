# Developer and Politician sprite pack

The two PNGs in `sources/` are the original generated turnarounds. Run:

```sh
./Design/HeroSpritePack/generate_sprite_pack.sh
```

The script requires `ffmpeg`, Python 3 (standard library only), and Ruby. It produces the two 4x4
48-pixel animation sheets in `Assets/Project/Art/Heroes/`, the two 16-pixel perk markers in
`Assets/Project/Resources/HeroPerks/`, their deterministic Unity metadata, clips, controllers and
prefabs, and `preview.html` plus its GIF previews here.

Sheet rows, from top to bottom: idle, up, down, side. Each row has four frames. The animation is
intentionally restrained at the tiny in-game scale: idle breathes, while walking bobs and shifts
weight. Unity displays the side row flipped for the opposite direction.

