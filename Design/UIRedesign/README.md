# UI redesign and polish — the 0.9 release (agreed 2026-11-01)

The last big step before releasing the next version of Space Dibeblos. It's many small cards, not
one. Every card in `cards/` starts by reading this file.

## Order

| track | cards | can start |
|---|---|---|
| fixes and small things | Fresh save · One draw order · Bug pass · Readable projectiles · Sounds | now, in parallel; Readable projectiles after One draw order |
| art | Developer and Politician legs · Clean item icons · Druid redesign · Boss redesign · Pretty pickups | now, in parallel |
| UI | One bar style · One stats view · One run summary, then Level-up panel · Hero wizard · Menu reshuffle · Catalog | now: the mockups are approved |
| last | Logo and version bump | after everything else is merged |

In the UI track, the shared pieces (bars, stats view, run summary) come before the screens that use
them. The catalog comes after the screens, so it fits the new layout.

## The look

Three rules, for UI and art alike:

- sharp edges: no rounded corners;
- pastel colors;
- high contrast: text is always easy to read against what's behind it.

What already follows them: the main menu, the Dibeblos hero, and the mobs except the Blob, the Rogue
and the boss. New UI and art should sit next to these without looking out of place.

The newer LLM-made panels look better in places but break these rules and often don't fit their
information. Where they disagree with the list above, the list wins. The game stays goofy and
personal (see `AGENTS.md`): the redesign makes it clearer, not more serious.

## Mockups

**Replaced for windows** by "The window style" in `Design/ReleasePolish/README.md` (2026-11-10):
the preview scene and the building blocks, not these mockups, say how a window looks.

Static HTML mockups on fake data live in `mockups/`, with their index at `mockups/index.html`. The
user approved them on 2026-11-07. Every UI change builds what the mockup shows, not something new.
A mockup that turns out wrong while building gets fixed first, then built.

## Draw order

One order for the whole game, from bottom to top:

1. ground and level decoration
2. pickups (gems, currency, chests)
3. mobs
4. projectiles (enemy projectiles above the player's)
5. the hero and the hero's bars
6. HUD
7. panels and menus (level-up, pause, TAB, end of run)

Nothing from the world is ever drawn over a panel. Once this holds, every change keeps it.

## Decisions

- **A fresh save.** The 0.9 release starts from zero: no upgrades, unlocks or run history carry over
  from 0.8. The save moves to a new name, and there are no old saves or history entries to support.
- **The main menu keeps its identity.** Its existing background, logos, version label and button
  style stay. The main-menu mockup controls the entry list and order only, not the look.
- **Bigger projectiles get bigger hitboxes.** A projectile's hitbox follows its sprite.
- **Redesigns come as three proposals.** The Druid and the boss each get three proposals as preview
  images. The user picks one before anything goes into Unity. The Druid must be green.

## Conventions

The conventions in `Design/Rebalance/README.md` ("Conventions for every card") still hold:
calibration numbers live in `calibration.json`, and whatever a card adds reaches telemetry and the
run summary.
