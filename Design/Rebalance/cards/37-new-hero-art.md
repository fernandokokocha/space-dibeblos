# Art: the Developer and the Politician

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card".
Sections: "4. Heroes".

## Why

Two new heroes need to look like they belong in this game, and the hostage cage (card 41) shows them off, so the art has to be the real thing, not a placeholder.

## Build

- Sprites for both heroes in the same shape as the current four: idle, up, down and side animations (side flipped for the other direction), at the current heroes' size and pixel density. Look at `AppearanceVirus.cs` and `Prefabs/Appearance Virus.prefab` for the shape.
- **Developer:** hoodie, laptop under one arm, a rubber duck somewhere on them. Also a separate small duck sprite for the hero perk (card 39), readable on top of a mob.
- **Politician:** suit, oversized tie, a rosette or campaign badge, a handshake-ready grin. Also a small marker (rosette or tiny flag) for a mob that has switched sides (card 40).
- Goofy and personal, like the rest of the game (see `AGENTS.md`), not stock-pack generic.
- Keep the generator (prompts, scripts) next to the art, as `Design/MobSpritePack/` does, so it can be regenerated.
- Import into Unity: animation clips, the four controllers per hero, `Appearance Developer` and `Appearance Politician` prefabs with their `Appearance` scripts. Not wired into the hero picker yet (card 38).


## Telemetry and run summary

None.

## Tests

None; art only.

## How to check (playtest)

1. Open both appearance prefabs: each plays idle, and up/down/side look right.
2. Side by side with the four current heroes: the same size and style.


## Not in this card

Picking the heroes (38); the duck and the side-switching (39, 40); the cage (41).
