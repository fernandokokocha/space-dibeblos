# Whole-run rebalance — design (agreed 2026-10-26)

The design agreed with the user in one brainstorm session, starting from the Trello card
"Rebalance the whole run" (https://trello.com/c/raeCa3gI). Every card in `cards/` builds one piece
of it and points back here for context. This file is the source of truth; when a card and this
file disagree, ask.

## The problem

Playtest feedback from friends: the first 2–4 minutes are dynamic, then the run becomes a chore.
Level-ups slow down, every perk is a small "+5%", and from minute 3 the player falls behind the
waves for good, so constant kiting is all that is left.

> "Levelling slows down too much; I'd rather get power-ups regularly, with stronger mobs to balance it out"
> "I missed a sense of progress within one run: 8 minutes of play and practically the same rewards"

Two causes found in the calculator and the four real runs:

- **Falling behind feeds itself.** Mob HP spawned per second roughly doubles at each phase change
  (1.1 → 2.2 → 2.9 → 5.6 → 9.2 HP/s) while power grows 2–4×. XP comes from kills, so being behind
  slows levels, which puts you further behind. The cliff is 6:00, when Brutes arrive.
- **Meta progression never arrived.** All four runs earned 0 currency (upgrade gems come almost
  only from Brutes, after 6:00). With ~30 points of upgrades the model's run looks completely
  different. The item unlocks (7 items from 5% Blob chests) were exhausted in about 5 runs.

## Vision

**Two curves.**

- *Within a run:* level up often, discover things, get progressively stronger, but hit a ceiling.
  Early runs hit it early: **the first run ends between 2:00 and 4:00.**
- *Across runs:* every run gives something — a lesson, a new build to try, or something that makes
  future runs stronger (unlocks, currency). With decent play, each run lasts longer than the last,
  roughly linearly.

**First boss kill:** an expert (knows the numbers and exploits) around run 5; a decent player
around runs 10–15; a slow player around run 30, almost by accident.

**The expert's edge is knowledge:** no wasted runs on poor builds, knowing what comes when, what to
gather, and which final build suits their style. A little grind is expected for everyone.

**No deliberate traps.** Every perk, item and upgrade should be worth picking. Perfect balance is
never reached; knowing which picks are stronger is part of the expert's edge.

**Between runs** the player wants to see their run stats, what they got, and either retry the
build or try something that just unlocked.

**After the first win:** the run counts as a success and the player plays again with the same or
another build. (Ideally a new biome would unlock; that is out of scope.)

**Tone:** the game's own (see `AGENTS.md`). Perk *cards* stay plain: they show only what the perk
does (e.g. "Every 25 kills: +3% damage for the rest of the run"). The names in this file
("Body count", "Zoomies"…) are working labels, not display text. Shrines and heroes keep their
in-game names.

## Stage targets

The final numbers are tuned against these. Model numbers are an upper bound: the real runs collected
84–95% of gems (about 89%) and, from minute 3, dealt about 60–75% of the model's damage. Their
level-up pace was within ~10% of the model's.

| stage | what a run should feel like |
|---|---|
| **Run 1** (no upgrades, nothing unlocked) | fast levels for two minutes, then the waves outgrow you; death between 2:00 and 4:00 |
| **Run ~12** (about 30 currency spent, decent build) | a level every 20–30 s all run; power 4–6× by 8:00; a window 4:00–7:00 where a decent build pulls ahead of the waves; the waves catch up before the boss |
| **Run ~30** (shop about full) | comfortably ahead; the boss dies almost by accident |

"Decent build" = the calculator's focused perk picking. Balance checks: weapons within 1.3× of each
other on crowd damage and 1.5× on boss time (the boss is one target, so splash may be slower);
every hero can finish a run; every combination of 3 schools is survivable; no single loadout
dominates.

## 1. Currency and unlocks

### Currency (meta upgrade points)

- Dropped as upgrade gems by tougher mobs only. Chance per kill: **Rogue 4%, Leakwalker 8%,
  Brute 20%, Charger 60%.** Blob and Swarmer never drop currency.
- **At most 3 per run.**
- **Guarantee:** if nothing has dropped by 4:00, the next eligible kill drops one.
- **Boss:** drops 2 currency gems on death, on top of the cap.
- Expected: a 3:00 run gets 1 most of the time (~80%), past 4:00 at least 1 and usually 2; about 3
  from a ~5:00 run. Totals ≈ 10 by run 5, ≈ 30 by run 12, ≈ 75 by run 30 — the shop is sized to
  match (~75 points).
- A first run that dies before ~2:30 may earn 0; if the playtest shows that too often, raise the
  Rogue chance rather than moving the guarantee earlier.

### Chest

- **Exactly one chest per run**, and opening it unlocks one locked item (random among the locked).
- **Never before 6:00.** From 6:00, every second rolls a chance that grows with time; when a roll
  succeeds, the **next Brute or Charger killed** drops the chest. Cumulative chance it has become
  ready: ~25% by 7:00, ~50% by 7:30, ~70% by 8:00, ~95% by 9:00.
- If no chest dropped during the run, **the boss drops it** on death.
- Once everything is unlocked, a chest gives +1 currency instead.
- The 5% Blob chest drop is removed. Because early runs don't reach 6:00, new players naturally
  unlock nothing for their first few runs; an expert reaching 6:00 early unlocks early.

### Unlock pool

- **8 items:** Laser (newly unlockable), Plasma Grenade, and the 6 passive items.
- Once all 8 are unlocked, **slot 3** of the loadout opens (about run 11, close to a decent
  player's first win). Slot 3 holds a second passive item.
- Once unlocked, the Laser can be used by every hero (today it is Dibeblos-only).

### Boss kill (victory lap)

When the boss dies: every mob dies without drops, the boss drops its 2 currency gems (and the chest
if none dropped this run), and the player gets **10 seconds** to collect, then the summary.

## 2. Pace of a run and perks

### Rarity

Common stays small; **Rare ×3, Epic ×6** (today ×2 and ×3). Luck already shifts the roll, so the
luck upgrade makes Epics commoner across runs.

### Simpler projectiles

Every projectile hits equally hard and carries crit and lifesteal. The "secondary projectile
damage" perk and the "projectiles with effect" meta upgrade are removed, and so is the "max
projectiles" meta upgrade. Extra projectiles come only from Firepower's special perk; a fixed
safety cap (~5 total) lives in the calibration file.

### Schools

Perks are grouped into six schools, like the gods' boons in Hades.

- At the start of a run, level-up offers come from all six schools.
- **Each school you take a perk from reserves one of the 3 offer cards.** After your first school,
  1 card is always from it; after two, 2; once you have three schools, every offer has exactly one
  card from each, and no other school appears.
- **Every 5th level** is a special pick: the offer shows special perks from your schools only (if
  you have fewer than three schools, from the ones you have).
- 3 cards per offer, as today. Normal perks stack. "+1 projectile" and "+1 max HP" can be taken
  again at later 5th levels; Close call grows with each pick; the other specials are once per run.
- Every combination of 3 schools has to be survivable; being cut off from Toughness must not doom a
  run.

| school | normal perks | special perk |
|---|---|---|
| **Firepower** | damage · attack speed · +% damage to Brutes, Chargers and the boss | +1 projectile |
| **Precision** | crit chance · crit multiplier · crits knock back | a crit kill pops like a small grenade, damaging mobs around it |
| **Toughness** | armor · HP regen · lifesteal | +1 max HP (amount in the rebalance; repeat picks could also heal fully) |
| **Slippery** | dodge · dash · movement speed | **Close call:** every dodged hit fires an instant counter-shot at the attacker, at ×2 your shot damage, +1× per further pick. Ranged hits go back to the shooter; if it is gone, to the nearest mob. |
| **Greed** | +% XP · gem pull range · luck | more currency drops, and the per-run cap quietly rises (e.g. 3 → 4) |
| **Control** | range · freeze chance · nearby mobs move slower | a shockwave every few seconds that pushes mobs away |

- **Dash:** the first pick gives a dash; each further pick makes it recharge faster or go further.
- Today's 11 perks map as: attack speed, damage → Firepower; crit chance, crit multiplier →
  Precision; armor, HP regen, lifesteal → Toughness; dodge → Slippery; range → Control;
  "+X projectile" → Firepower special; "secondary projectiles damage" → removed.
- Dodge already applies to every hit the player takes (contact, Spitter, shrine guard, boss
  bullets); today the game knows a dodge happened but not who caused it.
- The Freeze shrine is how players without Control get to freeze things.

## 3. Shrines

One shrine per school. Claiming one fires its **instant effect**, then opens a **level-up screen with
that school's 3 normal perks** (at least Rare). This works even outside your three schools: it does
not count as one of your schools and does not take a reserved card.

| school | shrine | instant effect |
|---|---|---|
| Firepower | Frenzy | 2× attack speed for 10 s |
| Precision | Bomb | kills every mob on screen, as today (fallback if too strong late: Brutes and Chargers lose half their HP instead) |
| Control | Freeze | every mob freezes for 5 s |
| Greed | Magnet | pulls in every gem |
| Toughness | **Patch-up** (new) | full heal plus a shield that blocks the next 2 hits (a visible bubble; for now the only source of a shield) |
| Slippery | **Zoomies** (new) | invulnerable for 10 s, with a countdown ring and the hero flashing in the last 1.5 s |

- The Free Level shrine is removed: every shrine now includes a level-up.
- **Schedule:** 2:30, 4:30, 6:00, 7:30 — four of the six types per run, without repeats.
- **Guards** stay static and shooting; their HP follows the run: 1st shrine a Blob's HP, 2nd a
  Charger's, 3rd a Brute's, 4th twice a Brute's (using whatever those HP values are).
- First runs end before or near the first shrine, so shrines are naturally discovered in runs 2–3.

## 4. Heroes

Each hero has: a starting trait, a **home school** that counts as one of their 3 from the start, a
**+50% bonus** to their home school's perks, and a **signature perk** that only they are offered
(in the home school's pool; it stacks with repeat picks).

| hero | starting trait | home school | signature perk |
|---|---|---|---|
| **Dibeblos** | +damage (new; today none) | Firepower | **Body count:** every 25 kills give +X% damage for the rest of the run; a kill counter on the HUD |
| **Druid** | +movement speed | Control | **Hay fever:** every mob on the map slowly loses HP. Start low (a Blob dies of it in ~20 s after the first pick). If off-screen kills waste too many gems, pollen stops at 1 HP. |
| **Welder** | +HP, +armor | Toughness | **Sparks:** every hit the Welder takes sprays sparks that burn the mobs around |
| **Virus** | dodge, small hitbox | Slippery | **Infection:** an attacker whose hit the Virus dodges gets infected and passes damage to the mobs next to it |

Starting-trait sizes are set in the rebalance so every hero can finish a run.

## 5. Items, weapons and shop

### Weapons

Roughly the same total strength in typical fights; they differ in how they are used.

- **Beam:** single target, hard hits.
- **Laser:** like the Beam, but pierces, each mob behind taking less.
- **Plasma Grenade:** splash; every mob in the blast takes equal damage, lower per target than the Beam.
- **Dog Launcher:** the fetch hit, a weaker second hit, and knockback.

Today the model puts the Laser ~50% ahead and the Grenade at 158 s on the boss; the rebalance
brings them inside the checks in "Stage targets".

### Passive items

| item | today | change |
|---|---|---|
| Glass Cannon | ×2 damage dealt / ×2 taken | keep the idea; likely ×1.6 dealt / ×2 taken |
| Magic Mirror | backward copies at 50% | keep |
| Plot Armor | survive one lethal hit at 1 HP | keep |
| Armor Plate | +25 armor | keep; value in the rebalance |
| Greedy Wig | +30% XP / −1 max HP | **+50% XP and +50% currency drop chance (the cap still applies) / −1 max HP** |
| Thorns | returns 50% of damage taken (≈ nothing: players take 3–10 damage per run) | **every mob that touches you takes 3× your shot damage** |

### Shop (meta upgrades)

- Removed: "projectiles with effect", "max projectiles".
- Added: **+damage %** — the plain raw-power upgrade that carries the slow player to a boss kill.
- Kept: max HP, HP regen, movement speed, luck, XP gain, pull range, rerolls.
- **Fewer, bigger steps** wherever one step can't be felt (pull range +3 per step instead of +1;
  luck and rerolls in 5 steps instead of 10).
- **Each upgrade has its own cost per step**; strong ones (max HP, +damage) cost more.
- **Total ≈ 75 points**, so the shop fills around run 30. No head-start upgrade.
- Points stay refundable in the panel, as today.

## 6. Boss (Solbebid)

- Slow; naturally hides behind the crowd. Normal waves keep spawning during the fight, held at the
  last phase's level (possibly thinner; set in the rebalance). Boss events never involve mobs.
- Dangerous: one attack can kill a hero who invested nothing in survival. Survival can come from a
  hero trait, shop HP, Plot Armor, the shield or Zoomies, so every school combination stays
  winnable. The deadly attack is always telegraphed.
- Plenty of HP: about 2–3 minutes for a decent run-12 build, about 1 minute for a strong one.
- The bullet rings stay, but faster.
- **Every 10% of HP lost**, Solbebid does a random event, never the same twice in a row:
  - **The big one:** a huge slam with a warning circle; out of the circle or a big hit.
  - **Tantrum:** bullet rings twice as often (every 2.5 s) for 15 s.
  - **Rush:** a clearly visible ~1 s wind-up, then it lunges most of the way toward the player and
    stops short. No damage from the rush itself.
  - **Furniture:** drops a big, unmovable silly object (couch, fridge, space toilet — random) right
    behind the player, on the far side from the boss; it stays for the fight. It blocks only the
    player: mobs and shots pass through (mobs have no pathfinding). About 2–3 Brutes wide.
- **At 10% HP: Last gasp** — it speeds up and stops hiding behind the crowd.
- **Shrines keep appearing during the fight**, about one per 60 s while the boss lives; the shrine
  deck reshuffles when it runs out.
- Victory lap as in section 1.

## Out of scope

A new biome after the first win; a "better than last time" line on the run summary; weapon-specific
special perks (pierce, second dog, bigger blast); new calculator features (survival or multi-run
modelling) — the playtest answers those better.

## Conventions for every card

- Every new tunable number goes into `Assets/Project/Resources/calibration.json` (and its C# class
  in `Calibration.cs`), not into code. After editing that file, copy it into
  `Design/BalanceCalc/calibration-data.js` and run `ruby Design/BalanceCalc/check_parity.rb`.
- Numbers given here are starting values; the rebalance card sets the final ones.
- A card that changes weapon, perk, mob or wave numbers runs `ruby Design/BalanceCalc/calc.rb`
  before and after and puts the comparison in its report (see `AGENTS.md`).
- When a card's feature depends on a system that may not exist yet in the game (e.g. a perk that
  belongs to a school), the card says what to do in both cases.
- Real runs for comparison live in `Design/Telemetry/runs/` (gitignored; four Laser/Dibeblos
  feature playtests, weak evidence).
- **Telemetry and run summary.** What a card adds must reach the run telemetry sent to Dibeblos
  Headquarter (`RunTelemetry.cs`, `RunSubmission.cs`) and, where a player would care, the run
  summary (`RunSummaryView.cs`), whenever the current implementation doesn't already capture it.
  Much is generic already: damage and kills are recorded by source, shrines by type, chests,
  unlocks, and every level-up offer and pick. New damage needs its own source name; changed shapes
  bump `RunTelemetry.CurrentVersion`. The four existing runs are version 1.
