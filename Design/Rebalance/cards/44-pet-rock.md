# Pet Rock replaces Glass Cannon

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "5. Items, weapons and levels → Passive items".

## Why

Glass Cannon is the damage perk with a penalty. The Pet Rock is Control's item: a loyal rock that keeps a ring of space around you.

## Build

- **Pet Rock**: a small rock with googly eyes circles you at 1.6 units, one lap every 2 s.
  - Every mob it passes takes 1× your shot damage (it can crit) and is knocked outward, as hard as the Dog Launcher's knockback (2).
  - The same mob is hit at most once every 0.5 s.
  - The boss takes the damage but isn't knocked back.
  - A rock hit counts as a hit for everything that reacts to one: crit effects, leftover damage jumping, freeze chance, and the Vampire Fangs (card 43) if they exist.
  - It works with every weapon and every hero; it never stops, never dies.
- Item description: "A rock circles you, bonking mobs away".
- The googly eyes look the way it's going. A small "bonk" sound on a hit, quieter than shots (it hits often).
- **Glass Cannon is removed**: from the item list, the unlock pool, the picker, the calculator's passive selector, `calibration.json` (`glassCannonDamage`, `glassCannonIncomingDamage`), and its icon (`PassiveItems/glass-cannon.png` and its `.meta`).
- **Saves:** a save with Glass Cannon unlocked gets Pet Rock unlocked instead; a loadout that had Glass Cannon equipped starts with no passive in that slot.
- Art: the rock in the game and its icon `PassiveItems/pet-rock.png` (256×256 like the others), in the game's style. Keep any generator next to the art.
- Balance calculator: add the rock as a passive: about 1 hit per lap on each mob inside its ring, by situation; list the assumption in the report.

## Telemetry and run summary

The rock's damage gets its own damage source ("Pet Rock"), so the summary shows it with the weapons.

## Tests

- The rock's hit deals shot damage, can crit, and knocks the mob outward; the boss takes damage without knockback.
- The same mob isn't hit twice within 0.5 s.
- A save with Glass Cannon unlocked loads with Pet Rock unlocked and Glass Cannon gone.

## How to check (playtest)

1. Equip the Pet Rock: it circles you from the start, googly eyes forward.
2. Walk into a crowd of Blobs: they bonk away and die.
3. Brutes get pushed back a little each lap.
4. Fight the boss with it: damage, no push.
5. The run summary shows "Pet Rock" damage.

## Not in this card

Other items (cards 29, 36, 43); the Pool Cue (a possible later weapon); final numbers (card 42).
