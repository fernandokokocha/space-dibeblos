# Chest shows the unlock

Context: `Design/ReleasePolish/README.md`, especially "The window style". The chest lives in
`ChestRewards.cs`; the window is already on the building blocks and shows the unlocked thing's
picture and name.

## Why

Opening a chest shows the picture and "<Name> unlocked!", but not what the thing does. Unlocking is
the chest's whole point, so the moment should explain it.

## Build

- The chest window also says whether it's a weapon or an item, and what it does (the same text the
  catalog and the hero wizard use).
- Weapons and items both work, including any weapon added later.
- Keep the chest's jokes ("Chest coughed up", "OK, weird box") and the "The box shrugged" window for
  when everything is unlocked.

## Tests

- After a chest unlocks an item, the window shows its kind and description.
- The same for a weapon.
- With the longest real name and description, no text overflows or is cropped (see `AGENTS.md`).

## How to check (playtest)

1. Start a run with items still locked; get a chest (it drops from tougher mobs and from the boss).
2. The window shows the picture, the name, whether it's a weapon or an item, and what it does.
3. Open the catalog: the same thing is now unlocked.
4. On a save with everything unlocked, the chest still says the box shrugged and gives currency.

## Not in this card

Which items a chest can unlock, and how often chests drop.
