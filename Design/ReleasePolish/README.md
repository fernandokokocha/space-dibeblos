# Release polish — last fixes before the release (agreed 2026-11-10)

The user's notes from playing the build after the perk rework and the calibration run. Every card
in `cards/` starts by reading this file.

## Two halves

- **Cards** (`cards/`): fixes, the new weapon, and the windows.
- **One live session** with the user, `window-style-session.md`: it sets the window style that the
  window cards and the shrine banners are built with. It writes "The window style" below.

## Order

| track | cards | can start |
|---|---|---|
| weapons | Dog just fetches · Bazooka | now, in parallel |
| fixes | Honest special level-up · Menu clicks · Shrine guard touch · One blast | now, in parallel |
| chest | Chest shows the unlock | now; if Bazooka is merged first, the chest shows it like any other weapon |
| windows | Hero pick window · Roomy small windows · Stats window · Shrine banners | after the window style session, in parallel |

Dog just fetches and Bazooka both change weapon numbers and the balance calculator. Whichever is
built second starts from the other's merged code and runs the calculator again.

One blast and Shrine guard touch both decide what moves a shrine guard: it never moves, from
anything. Whichever is built second keeps the other's test green.

Menu clicks and the window cards both touch menu buttons. Whichever is built second keeps every
button clicking.

## The window style

Not written yet: the window style session fills this in (the palette, the building blocks, the
preview scene, the rule that windows use only the blocks).

## Known and left alone

The Menu scene in the editor shows the old layout (three buttons, old positions): `MenuLayout`
rebuilds it in code when the game starts. The user decided it doesn't matter.

## Conventions

The conventions in `Design/Rebalance/README.md` ("Conventions for every card") still hold. For
windows, "The window style" above replaces the mockups in `Design/UIRedesign/README.md`; its look
rules (sharp edges, pastel, high contrast) still hold.
