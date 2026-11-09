# Snappier shockwave

Context: `Design/Quadbeblos/README.md`. The shockwave lives in `ControlEffects.cs`; its numbers are in `calibration.json` under `perks.shockwave*`.

## Why

The shockwave feels slow, and what it does doesn't match what's on screen. Today the ring expands over `shockwaveVisualDuration`, and each mob is pushed when the ring reaches it, over `shockwavePushDuration`.

## Build

- **Quicker.** The ring reaches its full radius much faster. Pick the new duration by playing it, and report the value.
- **It does what it shows.** A mob is hit and pushed at the moment the drawn ring passes it, never before or after. A mob the ring doesn't reach isn't touched. The drawn radius is the radius that hits, area included.
- **The shield pop is the same burst.** It pushes and hurts like a shockwave, so its ring gets the same quicker, matching animation.
- The push is quick and strong, so the shockwave reads as one hit, not a slow shove.

## Tests

- A mob at distance d is hit at the moment the ring's drawn radius reaches d.
- A mob just outside the drawn radius isn't hit or pushed.

## How to check (playtest)

1. Take Shockwave as Druid or with a Control pick. It looks like one quick burst.
2. Watch the edge of the ring. Mobs just inside get thrown, mobs just outside don't.
3. Play the Welder and let the shield pop. Same quick burst, same match between ring and hit.
4. With some area picked, the ring is bigger, and so is the hit.

## Not in this card

How pushed mobs slide (see the README's Order section); damage or interval numbers (the perk rework).
