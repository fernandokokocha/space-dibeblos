# Area grows the Dog's fetch and the Grenade's blast

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "2. Pace of a run and perks → Schools" (Control, area); "4. Heroes" (Druid); "5. Items, weapons and levels → Weapons".

## Why

The weapons should fit different builds. The Grenade and the Dog are the crowd weapons that work through space (a blast, a dog running to the next mob), so area is their stat. That makes them the natural fit for the Druid, whose home is Control and who can't take Firepower. This reverses card 47's "area never touches weapons" for these two only: bullets and the Laser still ignore area, so area doesn't become a general damage perk.

## Build

- **Plasma Grenade:** the blast radius × (1 + area), on top of its level radius until card 56 moves its level elsewhere. The blast visual grows with it.
- **Dog Launcher:** the fetch radius (how far the dog looks for its next mob) × (1 + area).
- Use the same area multiplier as the other circles (`ControlEffects.AreaMultiplier`).
- Beam bullets and the Laser stay unchanged by area.
- Update the area perk's place in the design doc (done with this card's design, see README) and the test from card 47 that says weapons ignore area: it now holds for the Beam and the Laser only. This is a deliberate behavior change.
- Balance calculator: grow the Grenade's modeled reach with area as it already does with its level radius; grow the Dog's typical reach from 2 to 3 mobs once area reaches +50%, a rough step for the longer fetch. Add area to the Druid's focused strategy.

## Telemetry and run summary

Area at the end of the run is already recorded. Nothing new.

## Tests

- The Grenade's blast radius grows by (1 + area).
- The Dog's fetch radius grows by (1 + area).
- The Beam and the Laser are unchanged by area.

## How to check (playtest)

1. Druid with the Plasma Grenade: take area twice; the blast circle is visibly bigger and catches more of the crowd.
2. Druid with the Dog Launcher and area: the dog runs to mobs further away after a bite.
3. Any hero with the Beam or the Laser and area from a Control Shrine: shots look and hit the same as before.

## Not in this card

The Grenade's new level trait (card 56); final numbers (card 58).
