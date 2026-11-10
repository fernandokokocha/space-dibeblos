# Chest shows the unlock

Context: `Design/ReleasePolish/README.md`. The look: `Design/UIRedesign/README.md`. The chest lives
in `ChestRewards.cs`.

## Why

Opening a chest shows only "CHEST COUGHED UP / <NAME> UNLOCKED!". The player doesn't see what they
got: no picture, no word on what it does. Unlocking is the chest's whole point, so the moment should
show it.

## Build

- The chest window shows what was just unlocked: its icon, its name, whether it's a weapon or an
  item, and what it does (the same text the catalog and the hero wizard use).
- Weapons and items both work, including any weapon added later.
- Keep the chest's jokes ("CHEST COUGHED UP", "OK, WEIRD BOX", the tentacles line) and the
  "THE BOX SHRUGGED" window for when everything is unlocked.
- `ChestRewards` has unused helpers (`AddItemDetail`). Use them or delete them.

## Tests

- After a chest unlocks an item, the window shows that item's icon, name and description.
- The same for a weapon.
- With the longest real name and description, no text overflows or is cropped (see `AGENTS.md`).

## How to check (playtest)

1. Start a run with items still locked; get a chest (it drops from tougher mobs and from the boss).
2. The window shows the icon, the name and what it does.
3. Open the catalog: the same thing is now unlocked.
4. On a save with everything unlocked, the chest still says the box shrugged and gives currency.

## Not in this card

Which items a chest can unlock, and how often chests drop.
