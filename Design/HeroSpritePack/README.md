# Developer, Politician and Druid sprite pack

The PNGs in `sources/` are the original Developer and Politician sheets and perk markers. The
approved Druid identity and five walk rows live in `candidates/`. Run:

```sh
./Design/HeroSpritePack/generate_sprite_pack.sh
```

The Druid head proportion study and its untouched source rows live in `druid-head/`. Regenerate the
three alternatives and apply the selected smaller head before rebuilding the pack with:

```sh
ruby Design/HeroSpritePack/generate_druid_head.rb
```

The script requires `ffmpeg` and Ruby. It produces the three 4x6 smooth-cartoon
96-pixel animation sheets in `Assets/Project/Art/Heroes/`, the two 96-pixel perk markers in
`Assets/Project/Resources/HeroPerks/`, their deterministic Unity metadata, clips, controllers and
prefabs, and `preview.html` plus its animated PNG previews here.

For a review without sprite-sheet slicing, open `walk-simulator.html`. It draws one cell at a time
on a game-like field and moves both heroes together with WASD or the arrow keys. The toolbar can
show either hero alone.

The source sheets don't place their figures on an even grid, so `align_frames.rb` finds each figure
and puts its head on the frame's center line and its feet on one baseline. Cutting by grid cell
instead makes the hero slide sideways inside every animation.

Sheet rows, from top to bottom: idle, up, up-right, down, down-right, side. Each row has four
separately drawn frames. The walks use contact and passing poses with alternating legs, arm swing,
and moving props. Unity flips the side and diagonal rows for left-facing mirrored directions, giving
the Developer and Politician eight walking directions without changing the other heroes.

The original `*-turnaround.png` sources provide the cardinal rows. The `*-diagonals.png` companion
sources provide newly drawn rear and front three-quarter walks. The companion sheets have a different grid
and draw the figures at a different size, so `align_frames.rb --size-of` scales them until their
figures stand as tall as the turnaround's up and down walks.
