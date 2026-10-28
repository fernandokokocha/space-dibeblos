# Feather replaces Armor Plate

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and shop → Passive items"; "6. Boss (Solbebid)".

## Why

Armor Plate is the armor perk under another name. Feather is Swift's item: you're too light to be hit hard, and big hits (a Brute, the boss's slam) stop being deadly.

## Build

- **Feather**: no single hit takes more than ⅓ of your max HP. It applies after armor and every other modifier, to every hit (contact, Spitter, shrine guard, boss bullets, the slam).
  - At base HP 3 that leaves Blobs alone (1) and halves a Brute (2 → 1); more max HP raises the ceiling with it.
- **Secret:** while wearing the Feather, every dash goes twice as far: the Virus's, a borrowed Virus perk (card 32) and the Swift Shrine's. Same recharge. The item description, picker and stats panel never mention it.
- Item description: "No hit takes more than ⅓ of your max HP".
- **Armor Plate is removed**: from the item list, the unlock pool, the picker, the calculator's passive selector, `calibration.json` (`armorPlateArmor`), and its icon (`PassiveItems/armor-plate.png` and its `.meta`).
- **Saves:** a save with Armor Plate unlocked gets Feather unlocked instead; a loadout that had Armor Plate equipped starts with no passive in that slot. So slot 3 stays open for a save that had it open.
- Icon: `PassiveItems/feather.png`, 256×256 like the others, in their style.

## Telemetry and run summary

Record the damage the Feather absorbed (what hits would have taken minus what they took) as a damage-prevented source, and show it on the summary: "Feather absorbed N". The secret stays secret: no summary line about dashes.

## Tests

- A hit bigger than ⅓ max HP is cut to ⅓; a smaller one is untouched; it applies after armor.
- With the Feather the Virus's dash and the Swift Shrine's dash are twice as long; without it, unchanged.
- A save with Armor Plate unlocked loads with Feather unlocked and Armor Plate gone; slot 3 still open if it was.

## How to check (playtest)

1. Equip Feather; let a Brute hit you at 3 HP: you lose 1, not 2.
2. Let a Blob hit you: you lose 1, as before.
3. Play the Virus with the Feather and dash: it goes twice as far. Nothing on screen says why.
4. Open the loadout on an old save that had Armor Plate: it's gone and Feather is unlocked.

## Not in this card

Other items (cards 29, 43, 44); the borrow upgrade itself (card 32) — if it isn't built yet, cover only the Virus's and the shrine's dash, and note it.
