# Perk rework — design (agreed 2026-11-09)

**Revised later the same day: Dibeblos and Firepower.** Dibeblos's hero perk is standing-still
fire rate instead of extra projectiles, and Firepower's perks are reshuffled around a new
knockback perk (sections 1, 2, 4 and 5; the math is in "Calculator what-if").

Agreed with the user in the interactive session from `balance-discussion.md`. This file is the
source of truth for everything it changes; where `Design/Rebalance/README.md` says otherwise, this
file wins. What it doesn't mention stays as the Rebalance README and `calibration.json` have it.

Numbers here are **starting values**. Perk sizes, mob numbers and pacing are tuned in the
rebalance run that follows (see "Left to the rebalance run"). The limits and the structure (which
perks exist, what each part does, what levels give) are decided.

## 0. Before the rebalance run: teach the calculator

The rebalance run uses `Design/BalanceCalc/calc.rb`, which can't judge school builds today. A
card teaches it first, in both `calc.rb` and `model.js`, with `check_parity.rb` green:

- **schools:** focused picking follows the real offer rules (home school plus 2 of the 4 allowed,
  reserved cards, specials every 5th level from your schools only) and respects the hero's ban.
  Each of a hero's 6 school builds is a separate run. Today it picks from 8 damage perks of every
  school, so Dibeblos takes crits and Welder and Virus come out identical;
- **home bonus** for every school (Precision's is missing today);
- **shrines** from `spawnTimes` and `typeWeights` (today it reads fields that no longer exist and
  models none);
- **this design:** the perk list in section 1, the limits in section 2, weapon projectiles,
  Dibeblos's standing-still fire rate and hero-level stats (sections 4–5), and a wide fan's lower hit share;
- **the damage it doesn't model yet:** shockwave, Bulk burn, the dodge zap, freeze's ×2 and the
  Druid's sheep.

Survival modelling stays out of scope, as the Rebalance README says.

## 1. Perks

Rarity, home bonus (×1.5) and the school rules are unchanged. C / R / E = Common / Rare / Epic.

| school | perk | C / R / E | limit |
|---|---|---|---|
| Firepower | +X% damage | 5 / 15 / 30% | none |
| | **knockback: every hit pushes the mob X units away** | 0.3 / 0.9 / 1.8 | **3 units** |
| | every 5th shot is a big one: **+X% damage** (no knockback of its own) | unchanged (50 / 150 / 300%) | none |
| | *special:* **sloppy: +X% damage, +Y% range, shots wander Z° more** | +30% · +25% · 4° per pick, repeatable | range: see section 2 |
| Precision | **+X% crit chance** | 8 / 24 / 48% | **90%** |
| | **+X% crit multiplier** | 30 / 90 / 180% | none |
| | crit kills pop | unchanged (20 / 60 / 120% of the hit) | none |
| | *special:* every crit heals % of max HP | unchanged | none |
| Bulk | HP regen · max HP | unchanged | none |
| | intimidate aura | unchanged (10 / 30 / 60%) | **90%** (was 100%) |
| | *special:* burn | unchanged | once |
| Swift | attack speed · dodge | unchanged | dodge **90%** (unchanged) |
| | movement speed | unchanged (5 / 15 / 30%) | **+150%** |
| | *special:* dodge zap | unchanged | none |
| Greed | rerolls · double gems | unchanged | double gems 100% |
| | **gems pop when picked up: X damage around you** | 0.35 / 1.05 / 2.1 | none |
| | *special:* gem healing | unchanged | 4 ranks |
| Control | freeze chance; frozen mobs take ×2 | unchanged (5 / 15 / 30%) | **90%** (was 100%) |
| | armor · area | unchanged | none |
| | *special:* shockwave | unchanged | once |

Changes, in words:

- **First-hit crit is gone.** It crit every one-hit kill from a single Common. The Developer's
  rubber duck is now the only forced crit in the game (section 4).
- **Crit chance and crit multiplier are two perks**, keeping Precision at three normal perks.
- **Firepower's mixed perk becomes its special, "sloppy":** damage, range and wander, growing
  with every repeat pick. Past the range limit it is still offered; only its range stops.
- **Knockback is a new normal Firepower perk**, on every hit and growing with rarity. It is
  Firepower's control and survival, outside pure damage. The boss and shrine guards are never
  pushed, as with every push today. The big shot keeps only its damage.
- **Standing still is no longer a Firepower perk:** it is Dibeblos's hero perk again (section 4),
  without its damage and without wander.
- **Gem pop loses its +1 pull range.** No perk raises pull range any more; the Greed Shrine
  still pulls in every gem.
- Kept as they are: freeze's ×2, shockwave's push and damage, the zap
  growing with movement speed, and burn also firing on hits a shield blocks.
- **Freeze keeps touch damage:** a frozen mob stops moving and stops shooting, but walking into it
  still hurts. Only the Control Shrine's freeze makes mobs harmless. This is the intended
  behaviour, not a bug.
- With these, combining things in one perk is rare: the sloppy Firepower special is the only
  perk left with a free extra (range), and its wander is the cost.

## 2. Limits

Limits are theoretical: hard to reach, not part of normal balance. The rebalance run keeps the
perks small enough that hitting one takes a dedicated build.

| stat | limit | note |
|---|---|---|
| dodge | 90% | unchanged |
| freeze chance | 90% | |
| intimidate slow | 90% | |
| double gems | 100% | unchanged |
| crit chance | 90% | counts everything: the 1% base, perks, hero levels and the Beam's level bonus |
| movement speed | +150% (15 units/s) | the Charger's charge speed |
| knockback | 3 units per hit | the shockwave's push; the boss and shrine guards are never pushed |
| range | 12 units | just past the screen corner; a weapon whose base range is longer (Laser 14) keeps its base |
| armor | none | reduction is armor ÷ (armor + 50), which never reaches immunity |
| shockwave interval | fixed 6 s | it stays once per run, so no floor is needed |
| everything else | none | damage, HP, regen, crit multiplier, attack speed, area, rerolls |

At a limit, the card stops being offered, and near it the rarity steps down so a pick never goes
past it (as dodge works today).

## 3. Area is always visible

Area grows: the shockwave radius, the intimidate aura radius, the crit-kill pop radius, the gem
pop radius, the Welder's shield pop radius, the Druid's sheep duration, the Plasma Grenade's
blast, the Dog Launcher's fetch radius and the Pet Rock's orbit. Nothing else.

Every number scaled by area shows an **area icon** next to it, wherever it appears: perk cards,
hero perk text, weapon and item descriptions, and the TAB stats panel. The icon follows the UI
text rules (nothing cropped; the layout grows to fit).

## 4. Heroes

Home school, ban and joke line are unchanged.

### Hero perks

| hero | change |
|---|---|
| **Dibeblos** | the hero perk becomes **"stand still to fire up to X% faster"**: +50% at hero level 1 to +100% at level 5 (50 / 62.5 / 75 / 87.5 / 100%). It ramps up over 1.5 s of standing still, with the full-speed glow, as Firepower's special did; no wander. It replaces the flat +2 projectiles: Dibeblos's shots come from weapon levels, like everyone's. |
| **Developer** | unchanged: the duck's mob always takes crits. With first-hit crit gone, it no longer doubles up with Precision. It's one random mob in range at a time and never the boss. |
| **Politician** | **nothing the Politician deals hurts a switched mob**: shots, blasts and pops pass it by, and the Pet Rock, burn and zap skip it. The switched mob keeps hurting other mobs and getting hurt by them, as today. |
| Druid, Welder, Virus | unchanged |

**Fan:** every volley with more than one shot (from weapon levels) fans them 20° apart, with a total spread of at most 60°. Past four shots they bunch up
inside the 60°. Dibeblos's old level bump (fan 20° → 14°) is gone.

### Hero levels: a stat and a perk bump

Every hero level from 2 up adds a stat from the hero's home school **and** moves the hero perk.
Costs are unchanged (1 / 2 / 3 / 4).

| hero | stat per level (total at level 5) | perk, level 1 → 5 |
|---|---|---|
| Dibeblos | +5% damage (+20%) | stand still to fire up to 50% → 100% faster |
| Druid | +10% area (+40%) | a sheep every 6 s → 3 s |
| Welder | +0.5 max HP (+2) | shield back after 8 s → 4 s |
| Virus | +3% dodge (+12%) | dash recharge 4 s → 2 s |
| Developer | +3% crit chance (+12%) | duck's mob takes +0% → +40% |
| Politician | +3% double gems (+12%) | switched for 5 s → 8 s |

This overrules "a level never adds a stat" from the 2026-10-28 shop redesign: the user wants
levels to be the real power.

## 5. Weapons

Each weapon gains **+1 projectile at weapon level 3 and another at level 5**: 1 / 1 / 2 / 2 / 3
shots, for every hero. The +10% damage per level and each weapon's own trait
stay. Extra Beam shots, Laser beams, grenades and dogs all fan out the way section 4 describes.
The Magic Mirror doubles the whole volley.

Perks still never add projectiles. This replaces the reasoning of 2026-10-31 (card 52):
projectiles dwarfed every other multiplier and the Druid could never get any. Through weapon
levels every hero gets them, and the rebalance answers with mobs and XP.

| weapon level | shots | with the Mirror |
|---|---|---|
| 1 | 1 | 2 |
| 3 | 2 | 4 |
| 5 | 3 | 6 |

Items and item levels are unchanged.

## 6. Currency

- **At most 2 per run** (was 3). The boss's 2 stay on top of the cap.
- **The first** can drop from any eligible kill. If none has dropped by 4:00, the next eligible
  kill drops it, so a run that reaches 5:00 always has it.
- **The second** can only drop from 5:00 on, by the usual chance per kill.
- Expected totals: about 1.6 per run, so about 20 by run 12, 30 by run ~20, and 50 by run 30. A
  hero takes about 7 runs' currency to max.

## Left to the rebalance run

- start from the taught calculator (section 0) and tune against the stage targets;
- **pacing:** how fast mobs outgrow a fresh build (mob HP growth over time, phase supply); whether
  a Blob should survive one hit; whether two new types at 2:00 (Rogue and the first Charger) is
  right;
- **school combinations:** each of every hero's 6 builds survivable, none dominant. This needs the
  school-aware calculator;
- the perk sizes, so the limits in section 2 stay hard to reach;
- **stage targets vs. the slower currency:** the targets assume 30 currency by run ~12 and 75 by
  run ~30. At 1.6 per run those come around runs 20 and 45. The rebalance run decides whether the
  stages move or the levels get stronger;
- the first-boss-kill targets (expert run 5, decent player runs 10–15), which depend on the line
  above.

## Calculator what-if

`calc.rb` can't model this design yet (section 0), so the comparison below comes from a scratch
patch of the model, not the real one. It drops first-hit crit, splits crit and caps it at 90%,
uses the new Firepower numbers, removes the stand-still damage, and adds weapon and Dibeblos
projectiles plus Dibeblos's, the Developer's and the Druid's level stats. It keeps the model's
other blind spots (schools, bans). Focused picks, typical reach, all four weapons; hero level =
weapon level. "Ratio" is damage ÷ mob HP spawned per second at 10:00 (below 1× the crowd grows);
"boss" is the 700 HP Solbebid under focused fire.

| hero | level | today: ratio · boss | agreed: ratio · boss |
|---|---|---|---|
| Dibeblos | 1 | 2.91–3.15× · 18–25 s | 1.59–1.84× · 57–78 s |
| Druid | 1 | 0.46–1.08× · 182–261 s | 0.29–0.74× · 253–350 s |
| Welder | 1 | 1.14–1.47× · 49–71 s | 0.57–0.71× · 114–165 s |
| Developer | 1 | 1.19–1.53× · 39–56 s | 0.69–0.85× · 95–135 s |
| Politician | 1 | 1.60–1.93× · 51–69 s | 0.94–1.17× · 103–155 s |
| Dibeblos | 3 | 3.16–3.61× · 12–18 s | 2.84–3.00× · 25–35 s |
| Druid | 3 | 0.52–1.22× · 139–205 s | 0.71–1.70× · 117–188 s |
| Welder | 3 | 1.32–1.61× · 38–57 s | 1.44–1.59× · 62–86 s |
| Developer | 3 | 1.40–1.76× · 31–43 s | 1.60–1.92× · 47–70 s |
| Politician | 3 | 1.72–2.18× · 39–55 s | 1.90–2.23× · 61–84 s |
| Dibeblos | 5 | 3.44–3.91× · 9–15 s | 4.01–4.60× · 11–17 s |
| Druid | 5 | 0.54–1.39× · 114–161 s | 1.30–2.58× · 65–103 s |
| Welder | 5 | 1.42–1.84× · 31–46 s | 2.23–2.42× · 34–54 s |
| Developer | 5 | 1.54–1.98× · 25–37 s | 2.37–2.62× · 27–42 s |
| Politician | 5 | 1.87–2.42× · 32–49 s | 3.12–3.30× · 35–55 s |

This is the shape the design wants: a fresh build is weaker than today, and going from level 1
to level 5 roughly triples damage (today about ×1.2). Dibeblos's lead over the Welder shrinks
from 2.7× at level 1 to 1.8× at level 5.

### Revision: Dibeblos and Firepower

The table above still has Dibeblos's projectiles. The revision is rough, scaled from it with the
model's own rules: a side shot in a 20° fan hits 60% in a crowd and 30% on the boss, and a hero
stands still half the time.

- The projectile perk was about ×1.6 in crowds and ×1.3 on the boss at every level. Standing
  still at +50% → +100% gives ×1.25 → ×1.5, crowd and boss alike.
- A Common normal Firepower pick averaged about +8% damage; now about +5%, since knockback adds
  none. The special goes from about +25% (faster fire half the time) to about +30% per pick. A
  focused Firepower build ends about 10% lower at 10:00 and gains the pushback and the range.

| Dibeblos level | with projectiles: ratio · boss | revised (rough): ratio · boss |
|---|---|---|
| 1 | 1.59–1.84× · 57–78 s | ~1.1–1.3× · ~65–90 s |
| 3 | 2.84–3.00× · 25–35 s | ~2.2–2.3× · ~26–37 s |
| 5 | 4.01–4.60× · 11–17 s | ~3.4–3.9× · ~11–16 s |

Dibeblos stays the easiest starter, about 1.8× the Welder at level 1 and 1.5× at level 5 (2.7×
and 1.8× with projectiles). Other heroes' Firepower builds lose about 10% too; the school-aware
calculator checks them in the rebalance run.

Knockback, as the share of a mob's approach undone at 1 hit per second on it (double at 2):

| mob (speed) | Common 0.3 | Rare 0.9 | Epic 1.8 |
|---|---|---|---|
| Brute (1.2/s) | 25% | 75% | 150%: it never reaches you |
| Charger (2.4/s) | 13% | 38% | 75% |
| Blob (2/s) | 15% | 45% | 90% |

## Assumptions

- The boss's 2 currency gems stay outside the cap of 2.
- The fan is 20° apart, at most 60° in total.
- Level stats start at level 2, so level 1 is the base hero.
- Knockback pushes away from the hero, like every push today; its limit counts all picks together.
- An extra dog or grenade from a weapon level behaves like the first one: same fetch or blast,
  fanned like bullets.

## Docs that were behind the code

When this session started, `calibration.json` differed from the Rebalance README on: boss HP 700
(README 400), Vampire Fangs 2% → 5% (3% → 6%), Politician 5 → 8 s (9 s), duck +40% (+50%), Laser
pierce factor 0.2 → 0.45, Plasma Grenade cooldown 1.35 → 1.15 s (2 → 1.6 s), Pet Rock 0.75× shot
damage (1×), Greedy Wig ×1.5 XP (×2). The Feather's dash is no longer secret: its card says so.
The Magic Mirror's copies fire backwards. The calibration values are the current ones; the
README's levels table is corrected to match.
