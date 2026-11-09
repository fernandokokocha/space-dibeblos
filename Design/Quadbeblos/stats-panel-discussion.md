# TAB stats panel — prompt for a design session

Paste this into a fresh session. The session is **interactive**: it iterates a mockup with the user
until they approve it, then writes the card that builds it.

---

We're redesigning the TAB stats panel of Space Dibeblos. Read first: `AGENTS.md`,
`Design/Quadbeblos/README.md` and `Design/UIRedesign/README.md` ("The look", "Mockups"). The panel
is `Assets/Project/Code/StatsView.cs` and `StatsViewData.cs`. The run summary and the run history
use the same view. The current mockup is `Design/UIRedesign/mockups/stats.html`.

## Step 1: show what's there

List every row the panel shows today and every stat a perk, item, hero or weapon level can change.
Mark which of those the panel is missing.

## Step 2: iterate the mockup with the user

Edit `stats.html` on fake but realistic data, show it, take feedback, repeat. The user's notes
from the playtest:

- More information, more condensed. Consider two columns. The proportions are off today.
- Hit points: current and max.
- No hitbox row.
- Show everything a perk changes, e.g. double gem %.
- Show the upgrades picked up this run.
- Half-transparent, so the paused game shows through and resuming is easier. Text stays
  high-contrast.
- No × button: TAB opens and closes it.
- Don't give things away. The panel talks about items before items are even a thing: in early runs
  nothing is unlocked, yet it has an Items section ("No suspicious trinkets"). Nothing appears
  before the player has met it.

Show the longest real content too (every perk picked, items equipped) and check it fits: UI text
is never cropped (`AGENTS.md`).

## Step 3: write the card

When the user approves the mockup, write `Design/Quadbeblos/cards/tab-stats-panel.md` following
the card conventions: what to build (pointing to the approved mockup), the tests (including the
text-fit test), and how to check it in a playtest. Add it to the order table in
`Design/Quadbeblos/README.md`.
