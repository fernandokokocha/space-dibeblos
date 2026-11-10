# Menu clicks

Context: `Design/ReleasePolish/README.md`. Menu code: `Assets/Project/Code/Menu/`.

## Why

Play, History and Quit click. Settings doesn't, and neither do the buttons added later: Catalog,
and the buttons inside the settings window (close, sound on/off) and the catalog window.

## Build

- Every button in the Menu scene plays the menu click, the same one Play uses
  (`SoundEffect.MenuClick`): the menu column, and every button inside the menu's windows (settings,
  catalog, history, hero wizard).
- Turning the sound on in settings plays the click once the sound is on. Turning it off may stay
  silent.
- One place decides it, so a new button can't forget it.

## Tests

- Every `Button` in the menu, with its windows open, plays the menu click when pressed.

## How to check (playtest)

1. Menu: press Settings. Click.
2. In settings: close and sound on clicks; sound off is silent.
3. Catalog: open, page through, close. Every press clicks.
4. History and the hero wizard still click as before.

## Not in this card

Buttons in the Game scene.
