# Developer and Politician sprite pack

The PNGs in `sources/` are the original generated 4x4 animation sheets and perk markers. Run:

```sh
./Design/HeroSpritePack/generate_sprite_pack.sh
```

The script requires `ffmpeg` and Ruby. It produces the two 4x4 smooth-cartoon
96-pixel animation sheets in `Assets/Project/Art/Heroes/`, the two 96-pixel perk markers in
`Assets/Project/Resources/HeroPerks/`, their deterministic Unity metadata, clips, controllers and
prefabs, and `preview.html` plus its animated PNG previews here.

For a review without sprite-sheet slicing, open `walk-simulator.html`. It draws one cell at a time
on a game-like field and moves both heroes together with WASD or the arrow keys. The toolbar can
show either hero alone.

The source sheets don't place their figures on an even grid, so `align_frames.rb` finds each figure
and puts its head on the frame's center line and its feet on one baseline. Cutting by grid cell
instead makes the hero slide sideways inside every animation.

Sheet rows, from top to bottom: idle, up, down, side. Each row has four separately drawn frames.
The walks use contact and passing poses with alternating legs, arm swing, and moving props. Unity
displays the side row flipped for the opposite direction.

