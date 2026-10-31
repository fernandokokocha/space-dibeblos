# The shield pops like a shockwave

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "3. Shrines" (Bulk Shrine), "4. Heroes" (Welder).

## Why

The Politician's bribe is a better Welder's shield. Both stop a hit, but the bribe also turns that mob into an ally that hurts the crowd, and it re-arms without a timer that resets every time you're hit. The shield only blocks. Now the Welder doesn't run from the crowd; the shield blows the crowd away. The Bulk Shrine's shield is a taste of the Welder's, so it pops the same way.

## Build

- **Every time a shield blocks a hit, it pops:** a shockwave from the player that pushes mobs away and hurts each one it catches. Both shields do this: the Welder's (the one that comes back) and the Bulk Shrine's one-shot blocks, on any hero. Each blocked hit makes one pop, so a Welder holding both shields pops twice over two hits.
- Damage: **1 × the player's max HP** to each mob caught (`shieldPopMaxHpMultiplier`: 1). With the starting 3 HP that kills Blobs and Rogues around you, and it grows with Bulk's max-HP perk, like the Bulk sparks. No crowd scaling and no home bonus (it's not a perk). It never crits; it counts as a hit for freeze and for frozen mobs' double damage, like the Control shockwave (card 48).
- Radius: **3** (`shieldPopRadius`), larger than the 1.25 bubble, and it grows with area like the Control shockwave and the intimidate aura. Push: the same strength and duration as the Control shockwave (`shieldPopPush`: 3, with its own key so the two can be tuned apart).
- The boss takes the damage but isn't pushed (as with the Control shockwave). Shrine guards take the damage and don't move.
- Look and sound: reuse the Control shockwave ring, in the shield's cyan → violet colors, starting at the bubble's edge. Keep the shield break sound; add the shockwave sound under it only if the two don't sound like a mess together.
- The Welder's hero perk text: **"A shield blocks one hit and pops, pushing and hurting the mobs around you. Comes back after 8 s without being hit"**. The Bulk Shrine's line gets the same idea: a shield that blocks one hit and pops.
- Welder levels stay as they are (the shield comes back after 8 s → 4 s); a faster shield now also means more pops.
- Balance calculator: if it models hero perks, add the pop as max-HP damage to the typical crowd reach once per shield return; if not, leave it and say so in the report.

## Telemetry and run summary

A new damage source, "Shield pop", shown in the run summary's damage list like the other sources. Shield blocks are already recorded; the pop's kills come with the source.

## Tests

- A blocked hit pops: every mob within the radius takes max HP × the multiplier; mobs outside it take nothing. An unblocked hit doesn't pop.
- Raising max HP raises the pop's damage; area grows the radius.
- A Bulk Shrine block pops the same way, for a hero without the Welder's shield and for the Welder.
- Two blocks (Welder's shield plus a shrine block) make two pops over two hits.

## How to check (playtest)

1. Welder, early wave: walk into a Blob. The shield pops in a cyan ring, the Blobs around you die and the rest are pushed back.
2. Wait for the shield to come back and let a crowd close in: the pop clears a ring around you.
3. Take a Bulk +max-HP perk: the next pop kills tougher mobs (Leakwalkers).
4. Any other hero, claim the Bulk Shrine, then let a mob touch you: the same pop, once.
5. Welder with the Bulk Shrine's shield on top: two hits, two pops.

## Not in this card

Final numbers (card 58). Whether blocked hits should also set off the Bulk sparks (today they don't: the sparks come only from damage taken).
