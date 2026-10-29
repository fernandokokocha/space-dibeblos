# Toughness burn grows with max HP, Swift zap with movement speed

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Toughness, Swift, the rule that a special grows with its own school).

## Why

The burn deals a flat 1 damage, which kills a Blob but not a Brute (20 HP), so it's useless after about minute 5. The zap grows with shot damage, so it only works for whoever also took Firepower. Each should grow with its own school's stat, which also makes sense on its own.

## Build

- **Toughness burn:** every hit you take (or block) burns mobs within the burn radius for **100% of your max HP**, over 2 s. Max HP is taken when the hit lands. The Welder's home bonus still multiplies it. Still once per run.
  - Card text: "Every hit you take burns the mobs around you for your max HP (X)".
- **Swift zap:** a dodged hit zaps the attacker for **0.5 × your movement speed** at the first pick, +0.25 × movement speed per further pick, instead of a multiple of shot damage. It never crits. The Virus's home bonus still multiplies it.
  - Card text: "Dodges zap the attacker for X damage (grows with movement speed)".
- Remove the old calibration values (`toughnessBurnDamage`, `closeCallBaseMultiplier`, `closeCallMultiplierPerPick`) and add the new ones.

## Telemetry and run summary

Damage sources stay ("Toughness Sparks", the zap's).

## Tests

- Burn damage follows max HP: 3 HP gives 3, 10 HP gives 10; the home bonus multiplies it.
- Zap damage follows movement speed and rank; the damage perk doesn't change it.

## How to check (playtest)

1. Welder with the burn, then take max HP perks: the burn's damage numbers grow with your HP.
2. Virus with the zap, then take movement speed: dodged hits zap harder, and the damage perk doesn't affect it.

## Not in this card

Other specials (48, 50, 51); final numbers (card 52).
