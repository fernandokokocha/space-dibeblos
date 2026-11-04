# Developer and Politician move their legs

Context: `Design/HeroSpritePack/README.md`.

## Why

When walking, the Developer and the Politician glide: their legs don't move. The sprite pack's README
says the walk sheets have alternating legs, so either the frames don't show it clearly or the game
isn't playing them.

## Build

- Find out which: check the animator (clips, frame rate, which row plays per direction) and the
  frames themselves (`walk-simulator.html`).
- If the game doesn't play them right, fix the clips or controllers.
- If the frames don't move the legs enough, regenerate the walk rows with a clear leg swing, through
  the pack's generator, and show them in `walk-simulator.html` before they go into Unity.

## How to check (playtest)

1. Walk the Developer in all eight directions: legs visibly step.
2. Same for the Politician.

## Not in this card

Other heroes; the heroes' design.
