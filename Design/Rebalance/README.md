# Whole-run rebalance — design (agreed 2026-10-26)

The design agreed with the user in one brainstorm session, starting from the Trello card
"Rebalance the whole run" (https://trello.com/c/raeCa3gI). Every card in `cards/` builds one piece
of it and points back here for context. This file is the source of truth; when a card and this
file disagree, ask.

**Redesign 2026-10-27.** Cards 01–14 were built when the schools, heroes and shop were redesigned
(hero bans, hero perks instead of signature perks, Slippery renamed Swift, a new shop). This file
describes the new design; cards 15 onward were rewritten for it, and the first of them change what
01–14 built.

**Perk rework 2026-11-09.** `Design/Quadbeblos/perk-rework.md` changes the perks, their limits,
the hero perks of Dibeblos and the Politician, hero and weapon levels, and currency. The sections
below are updated to match; where they still disagree, `perk-rework.md` wins.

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
  Early runs hit it early: **the first run ends between 4:00 and 6:00.**
- *Across runs:* every run gives something — a lesson, a new build to try, or something that makes
  future runs stronger (unlocks, currency). With decent play, each run lasts longer than the last,
  roughly linearly.

**First boss kill:** an expert (knows the numbers and exploits) around run 5; a decent player
around runs 10–15; a slow player around run 30, almost by accident.

**The expert's edge is knowledge:** no wasted runs on poor builds, knowing what comes when, what to
gather, and which final build suits their style. A little grind is expected for everyone.

**Weak picks are fine.** A school may hold a weak or situational perk (rerolls; area
outside Control): knowing which picks are stronger is part of the expert's edge. Items and levels
should each be worth picking. Perfect balance is never reached.

**Between runs** the player wants to see their run stats, what they got, and either retry the
build or try something that just unlocked.

**After the first win:** the run counts as a success and the player plays again with the same or
another build. Boss kills free the two hostage heroes (section 4), so a win opens new heroes to
play. (Ideally a new biome would unlock too; that is out of scope.)

**Tone:** the game's own (see `AGENTS.md`). **Perks have no names**, in the game or in these
docs: a perk card says only what the perk does (e.g. "Every crit heals X% of max HP"). Shockwave
is the one exception. Shrines have no names either: each is just its school's shrine ("Bulk
Shrine"). Heroes keep their in-game names, and each hero has one joke line about the school it
can't take (section 4).

## Stage targets

The final numbers are tuned against these. Model numbers are an upper bound: the real runs collected
84–95% of gems (about 89%) and, from minute 3, dealt about 60–75% of the model's damage. Their
level-up pace was within ~10% of the model's.

| stage | what a run should feel like |
|---|---|
| **Run 1** (all level 1, nothing unlocked) | fast levels for two minutes, then the waves outgrow you; death between 4:00 and 6:00; a run past 5:00 always leaves with currency or the chest |
| **Run ~20** (about 30 currency: a favourite hero, weapon and item at level 5; decent build) | a level every 20–30 s all run; a window 4:00–7:00 where a decent build pulls ahead; almost always reaches the boss, but the kill takes good play |
| **Run ~45** (≈ 75 currency: several kits maxed) | comfortably ahead; the boss dies almost by accident |

"Decent build" = the calculator's focused perk picking. Balance checks: weapons within 1.3× of each
other on crowd damage and 1.5× on boss time (the boss is one target, so splash may be slower);
Firepower (without Dibeblos) and Precision within 1.3× of each other, the other schools below both on damage;
every hero (all six) can finish a run; each of every hero's 6 school builds (home school plus 2 of the 4 it
may take) is survivable; no single loadout dominates.

Since the perk rework, currency comes slower (about 1.6 per run), so 30 currency arrives around
run 20 and 75 around run 45. The calibration run moved the stage labels to those real arrival
points and put the required power gap into the five existing levels.

## 1. Currency and unlocks

### Currency (levels)

- Dropped as upgrade gems by tougher mobs only. Chance per kill: **Rogue 4%, Leakwalker 8%,
  Brute 20%, Charger 60%.** Blob and Swarmer never drop currency.
- **At most 2 per run** (perk rework; was 3).
- **The first** can drop from any eligible kill; if nothing has dropped by 4:00, the next eligible
  kill drops it, so a run that reaches 5:00 always has it.
- **The second** can only drop from 5:00 on.
- **Boss:** drops 2 currency gems on death, on top of the cap.
- Expected: about 1.6 per run; ≈ 20 by run 12, ≈ 30 by run 20, ≈ 50 by run 30.
- An unusually short run may earn 0; the 4:00 guarantee makes that exceptional under the final
  4:00–6:00 fresh-run target.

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
When the kill frees a hostage hero, its cage drops too (section 4).

## 2. Pace of a run and perks

### Rarity

Common stays small; **Rare ×3, Epic ×6** (today ×2 and ×3). Luck already shifts the roll.

### Projectiles

Every projectile hits equally hard and can crit (and so heal, with Precision's special). The "secondary projectile
damage" perk and the "projectiles with effect" meta upgrade are removed, and so is the "max
projectiles" meta upgrade.

**Changed 2026-10-31** (card 52). Projectiles were the one multiplier that dwarfed everything (four
picks for ×5), and the Druid could never get any. No perk adds projectiles any more, and the cap
goes.

**Changed 2026-11-09** (perk rework). Projectiles come from levels: every weapon gains +1 at
weapon level 3 and +1 at level 5, for every hero alike. Dibeblos's hero perk no longer adds
projectiles (standing-still fire rate since the same day, section 4). Shots fan 20° apart, 60° in total at most. The Magic Mirror
(section 5) doubles the whole volley. Perks and hero perks never add projectiles.

### Damage schools and aim

**Added 2026-10-31** (card 53). Firepower and Precision are the main damage schools; the other
four can deal damage too, but less. They play differently:

- **Precision:** few exact hits that crit. Its numbers are raised in the rebalance so it matches
  Firepower.
- **Firepower:** volume and sloppiness. A new stat, **aim wander**, is 0 by default (perfect aim);
  only Firepower makes it worse. Every shot leaves within ±wander of its aim, leaning to the center
  (card 53b): most shots hit, the occasional one flies wide. In a crowd a stray
  shot still finds someone; a lone mob or the boss gets missed. Nothing makes aim better.
- Dibeblos's old standing-still fire rate moved into Firepower's special (card 53), and back to
  Dibeblos on 2026-11-09. Firepower's special is now the sloppy damage-and-range perk.

### Schools

Perks are grouped into six schools, like the gods' boons in Hades. Each hero bans one school
(section 4): its cards never appear for that hero, so a hero picks from five.

- At the start of a run, level-up offers come from the hero's five schools.
- **Each school you take a perk from reserves one of the 3 offer cards.** After your first school,
  1 card is always from it; after two, 2; once you have three schools, every offer has exactly one
  card from each, and no other school appears.
- **Every 5th level** is a special pick: the offer shows special perks from your schools only (if
  you have fewer than three schools, from the ones you have).
- 3 cards per offer, as today. Normal perks stack. Firepower's faster fire, the dodge counter-shot, crit
  healing and the gem healing grow with repeat picks at later 5th levels; the other specials are
  once per run.
- Each of every hero's 6 school builds has to be survivable; being cut off from Bulk must not
  doom a run.

**Reshuffle 2026-10-29.** Firepower, Swift and Control did one thing each. Now every school has a
main job (2–3 perks) and a second one that makes sense next to it (1–2 perks, often the special),
so no school locks you out of damage or out of staying alive. Cards 45–51 build it.

**Additions 2026-10-30** (card 45). Toughness owned all the tankiness, so a hero who bans it (the
Virus) could only dodge. **Armor moves to Control** (riot gear) and **the slow aura moves to
Toughness** as the intimidate aura (a big chonk scares mobs): every school keeps 3 normals.
**Toughness is renamed Bulk**, to fit the game; the Virus's "Doesn't bulk." becomes the pun.

- **A school's special grows with that school's own stats**, never with shot damage: otherwise it
  only works for whoever also took Firepower. Burn grows with max HP, the zap with movement speed,
  the shockwave with area and the crowd.
- **Area** is Control's stat: it makes Control's shockwave bigger, the Bulk intimidate aura, the
  Precision crit pop, the Greed gem pop, the Pet Rock's orbit, and the Druid's sheep last longer.
  **Since 2026-10-31 (card 55) it also grows the Plasma Grenade's blast and the Dog Launcher's
  fetch radius**, which makes those two the Druid's weapons. Beam bullets and the Laser still
  ignore it, so area doesn't become a general damage perk. Outside Control it does little, and
  that is accepted. Since 2026-11-09 every number area scales shows an area icon next to it.
- **Limits** (2026-11-09): dodge, freeze and intimidate stop at 90%, crit chance at 90%, double
  gems at 100%, movement speed at +150%, range at 12 units. The full table is in
  `perk-rework.md`.

| school | main job | second job | normal perks | special perk |
|---|---|---|---|---|
| **Firepower** | hit hard, sloppily | crowd control: knockback (2026-11-09) | +% damage · **knockback: every hit pushes the mob away, further per rarity** (never the boss or shrine guards; 2026-11-09) · **every 5th shot is a big one: +X% damage** (its knockback moved to the knockback perk) | **sloppy: +X% damage, +Y% range, shots wander Z° more, per pick** (a normal perk until 2026-11-09; standing still went back to Dibeblos) |
| **Precision** | crit damage | healing | **+X% crit chance** · **+Y% crit multiplier** (two perks since 2026-11-09; first-hit crit removed) · crit kills pop, damaging mobs around (radius fixed, grows with area; **more of the hit's damage per pick**) | **every crit heals a little of max HP**, no cooldown — the only lifesteal among perks (Vampire Fangs is the item one) |
| **Bulk** | tank | damage | HP regen · +X max HP · **intimidate aura: nearby mobs move slower** (was Control's) | **every hit you take sprays sparks that burn the mobs around you for your max HP** |
| **Swift** | don't get hit | damage | +% attack speed (was Firepower's) · dodge · movement speed | every dodged hit zaps the attacker for **damage that grows with movement speed**, more per further pick. Ranged hits go back to the shooter; if it is gone, to the nearest mob. |
| **Greed** | grow faster, more choice | healing, a little damage | **+X reroll** (replaces +% XP, card 54) · **gems pop when picked up: X damage around you** (replaces gem pull range, card 54; its +1 pull range removed 2026-11-09) · **X% of gems are worth double** (replaces luck) | **every N gems picked up heal X% of max HP** (fewer gems per further pick) |
| **Control** | manage the crowd | damage | freeze chance (**frozen mobs take ×2 damage**) · **+X armor** (was Toughness's) · **+X% area** | shockwave: every few seconds, pushes mobs away **and hits each one for X per mob caught** (capped at ~10 mobs) |

- Crits have a **1% base chance**, so a crit is never impossible.
- Standing-still fire rate is Dibeblos's hero perk again (2026-11-09; Firepower's special since
  card 53 until then), and the Firepower Shrine gives a taste of it; plain attack speed is Swift's.
- Removed in the redesign: +% damage to Brutes, Chargers and the boss (boring); crits knock back;
  lifesteal as a normal perk; the dash perk (now only the Virus's, section 4); Greed's "more
  currency" special. Removed in the reshuffle: leftover damage jumping to the nearest mob, the
  dodge's copy of you, luck. Removed in the perk rework (2026-11-09): the first-hit crit (the
  Developer's duck is the only forced crit) and gem pop's pull range; the crit multiplier is its
  own perk again.
- Healing outside Bulk: crit healing (Precision), gem healing (Greed), and the Bulk Shrine.
  Every hero can reach at least two sources of healing. Vampire Fangs (section 5) replaces all of
  them with its own.
- Dodge already applies to every hit the player takes (contact, Spitter, shrine guard, boss
  bullets).
- The Control Shrine is how players without Control get to freeze things.

## 3. Shrines

One shrine per school, named only after it: **Firepower Shrine**, **Bulk Shrine** and so on,
everywhere the name shows (the map, the banner, the reward pop-up, the HUD, the run summary).
Every spawn rolls independently among all six schools, at equal weight to start. Repeats, the
hero's home school and the hero's banned school can all appear.

Claiming one fires its **instant effect**, then opens a **shrine level-up**, which has to read as
different from a normal one:

- its title names it: **"Bulk Shrine"**, with **"one free Bulk perk"** under it (a
  normal level-up has no title);
- its cards are **only that school's 3 normal perks**, always Common (was at least Rare until card
  45), never a special;
- it is a one-off extra pick, not a level: the level number and XP bar don't move, so it never
  lands on or shifts a special (5th) level;
- no reroll button: the three cards are all that school has;
- it works even outside your three schools: it does not count as one of your schools and does
  not take a reserved card.
- a banned-school shrine is the one loophole: its instant effect still fires, its three cards are
  that forbidden school's perks, with no joke line (the joke belongs to the hero picker). Taking one
  still does not add the school to the hero's schools.

Four shrines are a **taste of a hero perk** (section 4): the effect once, without the hero's
lasting version.

| school | shrine | instant effect |
|---|---|---|
| Firepower | Firepower Shrine (was Frenzy) | 2× attack speed for 10 s (a taste of Dibeblos's standing still) |
| Precision | Precision Shrine (was Bomb) | kills every mob on screen, as today (fallback if too strong late: Brutes and Chargers lose half their HP instead) |
| Control | Control Shrine (was Freeze) | every mob freezes for 5 s (a taste of the Druid's) |
| Greed | Greed Shrine (was Magnet) | pulls in every gem |
| Bulk | **Bulk Shrine** (new) | full heal plus a shield that blocks one hit, pops like the Welder's (card 57b) and doesn't come back (a taste of the Welder's) |
| Swift | **Swift Shrine** (new) | one dash on Space, kept until used (a taste of the Virus's) |

- The Free Level shrine is removed: every shrine now includes a level-up.
- **Schedule:** 1:30, 3:00, 5:00, 7:30 — four independent rolls per run. A fresh run gets two
  shrines before the earliest 4:00 target death and may discover the third; the widening gaps keep
  later shrines special.
- **Guards** stay static and shooting; their HP follows the run: 1st shrine a Blob's HP, 2nd a
  Charger's, 3rd a Brute's, 4th twice a Brute's (using whatever those HP values are).
- A first run sees the 1:30 and 3:00 shrines and may reach the 5:00 shrine; the 7:30 shrine remains
  a discovery for runs that break into the late game.

## 4. Heroes

Each hero has:

- a **home school** that counts as one of their 3 from the start, with a **+50% bonus** to its
  perks;
- a **banned school** they can never take, and **one joke line** about it, shown in the hero picker;
- a **hero perk**: theirs from the start of every run, never offered as a card, the same all run.

The old starting stat traits (Dibeblos's +damage, the Druid's +movement speed, the Welder's +HP and
+armor, the Virus's dodge) are gone: they repeated perks. The Virus keeps its small hitbox.
Signature perks are gone too; the hero perk replaces them.

| hero | home | bans | joke line | hero perk |
|---|---|---|---|---|
| **Dibeblos** | Firepower | Precision | "Doesn't aim." | **stand still to fire up to X% faster** (ramps over ~1.5 s, no wander): +50% → +100% by hero level (2026-11-09; was a flat +2 projectiles) |
| **Druid** | Control | Firepower | "Hates violence." | every ~6 s a random mob on screen turns into a sheep for ~3 s (longer with area, up to ~12 s): it can't hurt, blocks other mobs and takes ×2 damage. Never the boss. |
| **Welder** | Bulk | Swift | "Doesn't do cardio." | a shield that blocks one hit and pops like a shockwave, pushing and hurting the mobs around for the Welder's max HP (card 57b); it comes back after ~8 s without being hit |
| **Virus** | Swift | Bulk | "Doesn't bulk." | dash on Space (~3 units, 4 s recharge); small hitbox |
| **Developer** | Precision | Greed | "Contributes to OSS." | a rubber duck sits on a random mob in range until it dies or leaves the screen, then hops to another; hits on that mob always crit. Never on the boss. |
| **Politician** | Greed | Control | "No self-control." | the first mob that touches the Politician switches sides for ~5 s (one switched mob at a time): that touch doesn't hurt, and the mob chases and hurts other mobs. Nothing the Politician deals hurts it (2026-11-09) |

- Every school is home to one hero and banned by one. The bans form two loops: Firepower →
  Precision → Greed → Control → Firepower (Dibeblos, Developer, Politician, Druid), and
  Bulk ↔ Swift (Welder, Virus).
- Every hero still reaches at least two sources of healing. The Politician is the one hero that
  can never freeze anything (no Control perks, no Control Shrine); swinging mobs to its side is
  its answer to the crowd.
- The duck's worth grows with the crit multiplier and shrinks as crit chance rises (a mob that
  would crit anyway gains nothing), so it scales with Precision's two stats in opposite ways. The
  gun aims at the nearest mob, so the duck pays off when the player brings its mob close. Never
  on the boss: there the duck would mean crits for the whole fight.
- The Welder's shield comes back on a timer, not at full HP: a hurt Welder without regen would
  otherwise lose it exactly when it is needed.
- Hero-perk sizes are set in the rebalance so every hero can finish a run.

### Hostage heroes

The first four heroes are there from the first run. **Solbebid holds the Developer and the
Politician hostage**, and boss kills free them, in a random order:

- the first boss kill, with any hero, frees one of them;
- the other is freed by a boss kill with a hero that hasn't killed the boss before.

The cage drops where the boss died, during the victory lap, with the hero's real sprite inside.
Walking into it opens it; if the lap ends first, the hero is freed anyway. Until then the picker
shows a locked "???" card ("Held by Solbebid").
Heroes are their own kind of unlock: the chest stays items-only.

## 5. Items, weapons and levels

### Weapons

Roughly the same total strength in typical fights; they differ in how they are used.

- **Beam:** the basic one: single target, hard hits, best on the boss. Fits Precision.
- **Laser:** like the Beam, but pierces, each mob behind taking less; long range, so it suits
  standing still (Dibeblos's hero perk) and crowds, and doesn't need aim.
- **Plasma Grenade:** splash; every mob in the blast takes equal damage, lower per target than the
  Beam. The blast grows with area (card 55).
- **Dog Launcher:** the fetch hit, a weaker second hit, and knockback. The fetch radius grows with
  area (card 55). With the Grenade, the Druid's weapons.

Today the model puts the Laser ~50% ahead and the Grenade at 158 s on the boss; the rebalance
brings them inside the checks in "Stage targets".

### Passive items

**Redesign 2026-10-28: one item per school.** Six passive items, each loosely tied to one school
and never clearly another's. **An item bends a rule; it never repeats a perk** (the reason Armor
Plate and the old Wig went: each was a perk under another name). **Items ignore the hero's banned
school**: Dibeblos may wear the Fangs.

| school | item | what it does | card |
|---|---|---|---|
| Firepower | **Magic Mirror** | doubles your volley; replaces the backward copies at 50% | 29, 52 |
| Bulk | **Plot Armor** | survive one lethal hit at 1 HP (unchanged) | — |
| Swift | **Feather** | no single hit takes more than ⅓ of max HP. **Secret:** every dash goes twice as far (the Virus's and the Swift Shrine's); the description never says so | 36 |
| Greed | **Greedy Wig** | hot gems: XP gems are worth ×2 but cool down and vanish 4 s after they drop (replaces +XP / −1 max HP) | 29 |
| Precision | **Vampire Fangs** | every weapon hit heals 3% of the damage it dealt; every other healing is off | 43 |
| Control | **Pet Rock** | a googly-eyed rock circles you; every mob it passes takes 1× your shot damage and is knocked outward | 44 |

- **Cut:** Armor Plate (→ Feather), Thorns (→ Vampire Fangs), Glass Cannon (→ Pet Rock). A save
  that had a cut item unlocked gets the item it maps to, so the unlock pool stays at 8 and slot 3
  opens at about the same run.
- Each replacement card cuts one item and adds one, so the game always has six.
- Considered and kept for later: a Pool Cue weapon (shots knock mobs into each other like pool
  balls).

### Levels (what currency buys)

**Redesign 2026-10-28: the shop is gone.** Currency levels up heroes, weapons and items instead.
The shop should make the next runs easier, and nothing it sold did that without repeating a perk
or a hero trait; a level makes a thing more like itself, so it never does. Every shop upgrade
goes, rerolls included.

- **Rerolls:** every run has **3**, fixed.
- **Levels:** every hero, weapon and item starts at **level 1** and goes up to **level 5**. A
  level-up costs **1 / 2 / 3 / 4** (10 per thing, 160 for all 16), so by run 30 (≈ 75) a player has
  maxed a favourite kit and spread the rest. Not everything can be maxed early: what to invest in
  is a choice.
- **Only unlocked things level:** items once the chest unlocked them, the Developer and the
  Politician once freed.
- **No refunds.** A level bought stays.
- **Where:** a level-up button next to each hero in the picker and each weapon and item in the
  loadout, with the level shown and what the next one gives. No separate shop panel.
- Each level changes the thing's own number. **Weapons also gain +10% damage per level** (+40% at
  level 5) on top of their trait (card 56), and **+1 projectile at levels 3 and 5** (2026-11-09).
  **Hero levels from 2 up also add a home-school stat** (2026-11-09; until then a level never
  added a stat). Values from `calibration.json` (level 1 → level 5, evenly in between unless
  noted); the rebalance sets the final ones:

| | thing | level 1 → level 5 |
|---|---|---|
| hero | Dibeblos | stand still to fire up to 50% → 100% faster; +5% damage per level |
| | Druid | a sheep every 6 s → 3 s; +10% area per level |
| | Welder | the shield comes back after 8 s → 4 s; +0.5 max HP per level |
| | Virus | dash recharge 4 s → 2 s; +3% dodge per level |
| | Developer | the duck's mob takes +0% → +40% damage, on top of the crit; +3% crit chance per level |
| | Politician | switched for 5 s → 8 s (card 57); +3% double gems per level |
| weapon | every weapon | damage +0% → +40% (card 56); 1 / 1 / 2 / 2 / 3 projectiles |
| | Beam | crit chance +0% → +10% (card 56; was hit damage +40%) |
| | Laser | pierce factor 0.2 → 0.45 |
| | Plasma Grenade | cooldown 1.35 s → 1.15 s (card 56; was blast radius +40%, now area's job) |
| | Dog Launcher | second hit 50% → 70% of the first |
| item | Magic Mirror | the mirrored shots hit at 50% → 100% |
| | Plot Armor | 1 save → 2 from level 3, 3 at level 5 |
| | Feather | no hit takes more than ⅓ → ⅕ of max HP (card 57) |
| | Greedy Wig | hot gems last 4 s → 8 s |
| | Vampire Fangs | heals 2% → 5% of the damage dealt |
| | Pet Rock | 1 rock → 2 from level 3, 3 at level 5 |

- Rejected in this redesign: head start, choosing the second school (barely matters), two shrines
  at a time, chest choice (it speeds up unlocks, not runs), borrowing a hero perk and lifting the
  ban (even as a level-5 reward: too much). Earlier rejected: banishing a perk and a 4th offer card
  (once you hold three schools, each offers one card from 3 perks, so neither has room), forgetting
  a school mid-run (keeping its perks is too strong, losing them too weak), and anything about wave
  timing (the phase plan is secret, so the player can't value it).
- Rejected for the boss: a Furniture event (Rush already cuts off kiting), shrines during the fight
  (they don't matter there), and invulnerability during events (it wastes the damage strong
  builds earned).

## 6. Boss (Solbebid)

- Slow; naturally hides behind the crowd. Normal waves keep spawning during the fight, held at the
  last phase's level (possibly thinner; set in the rebalance). Boss events never involve mobs.
- Dangerous: one attack can kill a hero who invested nothing in survival. Survival can come from a
  hero perk (the Welder's shield, the Virus's dash), Bulk, Plot Armor, Feather, the Bulk Shrine's
  shield or the Swift Shrine's dash, so every hero's builds stay winnable. No level gives
  max HP; the playtest shows whether Dibeblos and the Virus survive the big hit. The deadly attack is always telegraphed.
- Plenty of HP: about 2–3 minutes for a decent run-12 build, about 1 minute for a strong one.
  **400 HP** to start: the calculator gives a run-12 build at weapon level 5 about 1–3 minutes of
  focused fire (Beam fastest, Plasma Grenade slowest); real fights run longer.
- The bullet rings stay, but faster.
- **Every 20% of HP lost** (at 80, 60, 40 and 20%), Solbebid does an event. There are four, and each
  happens **once per fight, in random order**, so every fight shows all of them:
  - **The big one:** a huge slam with a warning circle; out of the circle or a big hit.
  - **Tantrum:** bullet rings twice as often (every 2.5 s) for 15 s.
  - **Rush:** a clearly visible ~1 s wind-up, then it lunges most of the way toward the player and
    stops short. No damage from the rush itself.
  - **Hiccups:** Solbebid gives the player the hiccups. After a ~1 s warning, for ~10 s the player
    moves 1 s, is stuck 1 s, and so on, in a fixed rhythm. Only movement stops: shooting goes on, and
    a dash (the Virus's, the Swift Shrine's) works while stuck. It must read clearly: a "HIC!"
    bubble and a hiccup sound on every stop, a tint on the hero while stuck, and a short bar for how
    long the hiccups last.
- **One event at a time.** A threshold crossed while an event runs waits until it ends. Damage is
  never lost: a strong enough build can kill the boss with events still waiting.
- **At 10% HP: Last gasp** — it speeds up and stops hiding behind the crowd.
- Event names show nowhere in the game; they exist for telemetry.
- Victory lap as in section 1.

## Out of scope

A new biome after the first win; a "better than last time" line on the run summary; weapon-specific
special perks (pierce, second dog, bigger blast); new calculator features (survival or multi-run
modelling) — the playtest answers those better.

**Kept for later (2026-10-31): a 4th normal perk per school, each a trade-off.** The bonus grows
with rarity, the cost doesn't. Firepower already has two (card 53), so it may not need one.
Precision: +X% crit chance, −Y% range. Bulk: +X max HP, −Y% movement speed. Swift: +X% dodge, but
undodged hits do +Y% damage. Greed: +X% double-gem chance, −Y% damage. Control: +X% area, −Y% damage. Shrines
would then offer 3 of the 4.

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
