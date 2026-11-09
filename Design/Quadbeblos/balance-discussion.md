# Perk rework — prompt for a design session

Paste this into a fresh session. The session is **interactive**: it works in rounds with the user and
brings options with numbers, never finished decisions. It ends with an agreed
design written into this folder and the cards that build it.

---

We're reworking the perks of Space Dibeblos, together with everything they touch, and finishing
with a rebalance. Read first: `AGENTS.md`, `Design/Quadbeblos/README.md`,
`Design/Rebalance/README.md` (the current design and its stage targets),
`Design/BalanceCalc/README.md`, and `Assets/Project/Resources/calibration.json`. The perks are in
`Assets/Project/Code/Game/Perk.cs` and `PerkList.cs`; heroes, weapons, items and levels are in
`calibration.json` and the code that reads it.

## Step 1: show everything

Before discussing anything, build the full catalog from the code, not from docs, and show it to
the user as a page they can scan:

- **Every perk, by school**: what it does, its numbers per rarity, how it stacks, any limit it has
  today, and whether it's a special.
- **Perks that give more than one thing**, flagged: each part separately. The user thinks some
  parts are leftovers that aren't needed (e.g. "+gem pull range" riding on gem pop). Today's
  multi-part perks include Firepower's damage+range+wander, standing still (speed+damage+wander),
  crit chance+multiplier, gem pop (damage+pull range), freeze (chance+double damage taken), close
  call (zap scaling with speed) and shockwave (push+damage). Check for more.
- **Hero bonuses**: home school, banned school, hero perk, and what each hero level adds.
- **Weapons and their levels**: base numbers and how each level scales.
- **Items and their levels**: what each does and how each level scales.
- **Shrine effects.**

## Step 2: discuss in rounds

Not one topic at a time. Each round, bring up everything that stands out at once: the user's
notes below and whatever the catalog shows. The user answers what they care about, and the next
round follows up on that until it settles.

The user's notes from the playtest, in no fixed order:

- **Limits, only where they make sense.** No 100% dodge, but damage can probably scale forever.
  Starting proposal to argue with: dodge down from 90% to ~60%; freeze ~35%; intimidate slow ~50%
  (it maxes out quickly today); double gems ~50%; crit chance stops at 100%; armor needs a limit or
  it can make you immune; movement speed needs a limit to stay steerable; range and pull range at
  about one screen; a floor on the shockwave's interval; no limit on damage, HP, regen, crit
  multiplier, attack speed or rerolls.
- **One-off and two-off perks.** Should some perks be pickable only once or twice? The first-hit
  crit is the first candidate: the user suspects it's overpowered.
- **Combining perks should be rare**, a trade-off rather than a free stack.
- **Multi-part perks**: keep, split or trim each one.
- **Developer**: the rubber duck is great but doubles up with Precision (the home school). Rework.
- **Politician**: the hero perk (a mob switches sides) is good but shouldn't deal damage.
- **School balance and school combinations**: home + 2 of the 4 allowed; are some combinations
  dead or dominant?
- **Hero bonuses**: should hero levels give the hero perk, stats, or both?
- **Meta upgrades**: weapon levels give projectiles? hero levels as above; items: open.
- **Pacing, like before**: you get stronger over a run, but mobs get stronger faster. The real
  power comes from meta upgrades, then items. A Blob dies in one hit. Is bringing in two new mob
  types at 2:00 a good idea?

Run `ruby Design/BalanceCalc/calc.rb` before proposing numbers and after every change you
propose, and show the comparison. Respect the "Weak picks are fine" rule in the Rebalance README:
flag a perk only when it's dead even inside its own school.

## Step 3: write it down

- Write the agreed design into `Design/Quadbeblos/perk-rework.md`, as the new source of truth for
  what it changes, and update the Rebalance README sections it replaces.
- Write the cards in `Design/Quadbeblos/cards/`, with exact numbers, following the card
  conventions. The rebalance card comes last and is built after everything else is merged.
- Add them to the order table in `Design/Quadbeblos/README.md`.
