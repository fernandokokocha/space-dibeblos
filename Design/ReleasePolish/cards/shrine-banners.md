# Shrine banners

Context: `Design/ReleasePolish/README.md`. Shrines: `ShrineManager.cs` (the claim, the HUD texts)
and `ShrineSettings.cs` (names and messages). The look: the window style from "The window style" in
the README, once it exists. Before that, `Design/UIRedesign/README.md`, "The look".

## Why

Claiming a shrine floats plain yellow text in the middle of the screen ("PRECISION SHRINE!") and puts
"+ FIREPOWER SHRINE 10s" in the corner. It tells you which shrine you hit, not what you got, and it
looks like nothing else in the game.

## Build

- **A banner per shrine, named after what it gives:**

  | shrine | banner |
  |---|---|
  | Firepower | FRENZY (assumption: the user didn't name it) |
  | Precision | BOMB |
  | Control | FREEZE (assumption: the user didn't name it) |
  | Greed | MAGNET |
  | Bulk | SHIELD |
  | Swift | DASH |

- The banner is its own component: unique, but clearly from the same family as the game's windows
  and buttons (sharp edges, pastel, high contrast). Each shrine's banner uses that shrine's colour
  (`ShrineArt.ColorFor`). It replaces the floating reward text.
- The timers in the corner (Frenzy, Freeze) use the same names and look, like small banners.
- **The Precision Shrine's bomb plays a sound:** `SoundEffect.ShrineBomb`, already delivered at
  `Assets/Project/Resources/Sounds/Approved/ShrineBomb/` (the user's `bomb.wav`, raised by
  `raise_delivered_sounds.rb`). Add the enum value; the folder is already named after it.
- The shrine level-up screen keeps naming the shrine ("Firepower Shrine"): that is where the free
  perk comes from. It is an assumption; list it in the report.
- The text is never cropped (see `AGENTS.md`).

## Tests

- Each shrine type maps to its banner name.
- Claiming a Precision Shrine plays `ShrineBomb`.
- Every banner, with its longest text, fits without overflow or truncation.

## How to check (playtest)

The user has a shrine testbed for this (all six shrines in a row, guards with 1 HP, no mobs). Ask
for it to be rebuilt if it's gone.

1. Claim each shrine: its banner (FRENZY, BOMB, FREEZE, MAGNET, SHIELD, DASH) in its own colour.
2. Precision: the bomb goes off with its sound.
3. Firepower and Control: the corner timer says FRENZY / FREEZE in the same style.
4. The banners look like they belong with the buttons and windows.

## Not in this card

What the shrines do, and the shrine level-up screen's layout.
