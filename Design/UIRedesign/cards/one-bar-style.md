# One bar style: health, shield, dash

Context: `Design/UIRedesign/README.md`, "Mockups" and "Draw order"; the HUD in
`Design/UIRedesign/mockups/`.

## Why

The health, shield and dash bars look like three different games. Shield and dash show "ready" with a
small dot that's easy to miss mid-fight.

## Build

- One bar component, used by all three (`HealthBar.cs`, the shield, the dash), drawn as the mockup
  shows.
- Shield and dash have an unmissable "ready" state, as in the mockup.
- The bars keep their place in the draw order.

## Tests

The bar's fill and ready state follow the value it's given: empty, partial, full/ready.

## How to check (playtest)

1. Start a run: the three bars look like one set.
2. Dash: the dash bar empties and refills, and its ready state is obvious from the corner of the eye.
3. Lose the shield and wait: same for the shield.

## Not in this card

The boss's health bar, unless the mockup includes it.
