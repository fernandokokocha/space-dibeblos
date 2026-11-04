# Pretty pickups: XP gems and upgrades

Context: `Design/UIRedesign/README.md`, "The look", "Draw order" and "Decisions".

## Why

The things the player picks up a thousand times a run are the plainest art in the game: the green
XP diamond and the upgrade pickup don't look like they belong next to the redesigned heroes and mobs.

## Build

1. **Three proposals first.** Three looks for the whole pickup family, as preview images on one page,
   each showing every pickup state side by side and on the meadow background among mobs:
   - the normal XP gem,
   - the big XP gem (the double gem),
   - the hot gem (from the Hot Gem item, including its blink and steam),
   - the upgrade pickup.
   Put them with their prompts or generators in `Design/PrettyPickups/`, and stop for the user's
   pick.
2. **The picked one, in the game**, for every state above, including how each state looks while it
   flies to the player.

- A normal gem, a big gem and an upgrade must be told apart at a glance in a crowd; the upgrade is
  the one worth walking to.
- Pickups are drawn under mobs (see "Draw order"), so they need to read even half covered.
- Keep the generators next to the art they produce.

## How to check (playtest)

1. Stage 1: three proposals on one page; every state is shown in each.
2. Stage 2: a dense wave at 4:00+: normal gems, big gems and upgrades are easy to tell apart on the
   ground and while they fly to you.
3. With the Hot Gem item: hot gems still blink and steam, and still read as hot.

## Not in this card

Pickup numbers (XP values, drop chances); currency drops and chests.
