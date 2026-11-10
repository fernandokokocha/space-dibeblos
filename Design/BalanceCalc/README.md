# Balance calculator

Open `index.html` directly in a browser. It is a local, interactive balance lab: no server, package
install or build step. Every slider redraws all five charts for all four weapons, the random baseline,
and all six focused three-school builds for the selected hero. **Export calibration.json** downloads a file ready to replace
`Assets/Project/Resources/calibration.json`.

The page starts from a generated copy of that game file (`calibration-data.js`). This avoids the
browser security rule that prevents a `file://` page from fetching a neighbouring JSON file. The
parity check fails if the copy ever becomes stale. **Load calibration** can also open any proposed
JSON without changing the project; export preserves every field and the editable target bands.

## Charts and controls

- Level and seconds-between-levels model every second, including excess XP carried through one or
  several level-ups.
- Crowd DPS uses each weapon's real cooldown, piercing/fetch/blast behaviour, overkill cap, weapon-level
  projectiles and their fan, crits, Firepower aim wander and the selected passive. It also includes
  crit-kill pops, freeze's doubled damage, shockwaves, Bulk burn, dodge zaps and the Druid's sheep.
  Precision-shrine bomb bursts appear on the DPS curve.
- Damage ÷ spawned HP/s compares the build with each phase's weighted wave supply. Above 1× clears
  new spawns; below 1× grows the crowd.
- Boss time uses Solbebid's calibrated HP at 10:00 under focused fire.
- Crit healing reports expected HP restored per second at ranks 1–3 from the current crit chance,
  attack speed, projectile count and typical weapon reach. It assumes the base 3 max HP and enough
  missing health to accept every heal, so it is an upper bound rather than actual healing received.
- Shaded areas are the editable `balanceTargets` in the calibration JSON.
- `Design/Telemetry/runs/` is currently empty. **Overlay run JSONs** accepts all future files at once;
  level-up timestamps and per-minute actual damage are drawn as pale dashed lines over predictions.
- The passive selector models Greedy Wig's doubled XP per collected gem, Pet Rock's orbit hits and
  Magic Mirror doubling the hero's projectiles. Pet Rock assumes each rock hits
  1 / 3 / 6 mobs per two-second lap in worst / typical / best crowd reach, with one boss hit per lap
  during focused fire. Mirror damage uses `--item-level`
  (50% at level 1 through 100% at level 5). Feather, Vampire Fangs
  and Plot Armor are selectable but do not move offensive curves: their
  survival value needs incoming-hit and lethal-hit data the current telemetry does not record.
- The scheduled chest's cumulative readiness chance is reported. A chest unlocks a random locked
  item (or grants meta currency after all unlocks), so the model does not invent an equipped reward.
- Every shrine in `spawnTimes` is assumed claimed on appearance. `typeWeights` supplies the expected
  share of each of the six school shrines: its free Common school perk, Firepower Frenzy, Precision
  bomb and Control's doubled frozen-mob damage are modeled. Greed's magnet adds nothing because the
  upper-bound model already collects every gem; Bulk and Swift shrine rewards are survival tools.
- A focused run commits the hero's home school plus one of the six pairs from its four allowed
  schools. Each normal offer reserves one random card from each committed school, then the model
  chooses the card with the largest typical-crowd gain. Every fifth level similarly chooses among
  the available specials from those three schools. The banned school never enters either offer.

All remaining calibration values are in **Whole calibration**, grouped by their top-level game area.
This is deliberately complete, including defensive and presentation-adjacent values that do not move
these offensive curves.

## Why these 15 sliders

`ruby sensitivity.rb` perturbs every non-zero numeric calibration field by +10%, reruns every weapon
with random and focused perks, then calculates normalized RMS movement across level, typical DPS,
DPS/supply and boss time at minutes 1, 3, 5, 8 and 10. The page's 15 knobs are the strongest useful
representatives while retaining progression, perk, all five spawn phases, mob durability, shrine and
chest tuning instead of spending the whole panel on four near-identical cooldowns.

Measured elasticity scores on today's calibration (higher moves the modeled curves more):

| setting | score | slider choice |
|---|---:|---|
| player damage | .0636 | yes — shared weapon damage |
| weapon cooldowns | .0440–.0518 | represented by shared damage; each remains editable below |
| XP per level | .0470 | yes |
| rarity thresholds | .0405–.0472 | editable below; harder to reason about than perk size |
| phase spawn intervals | .0231–.0390 | yes — all five phases |
| XP first level | .0317 | yes |
| Blob gem chance | .0310 | editable below; XP sliders are clearer controls |
| Blob / Rogue / Brute HP | .0232–.0252 | yes — early, middle and late anchors |
| secondary projectile base damage | .0235 | editable below |
| attack-speed perk | .0124 | yes |
| damage perk | .0090 | yes |
| shrine timing | .0076 | yes — first shrine time is the clearest schedule control |
| chest readiness growth | 0 on offensive curves | yes — it directly moves the chest forecast card |

The report comes from the checked-in script rather than hand-tuned intuition, and it exposes zeroes:
for example enemy contact damage rightly does not change an offensive prediction.

## Ruby reference and checks

The Ruby command remains useful in reviews and headless comparisons:

    ruby calc.rb
    ruby calc.rb --passive "Greedy Wig"
    ruby calc.rb --passive "Magic Mirror" --item-level 5
    ruby calc.rb --hero Developer
    ruby calc.rb --weapon-level 5
    ruby calc.rb --weapons other.rb
    ruby game_data.rb

The browser model is independently implemented in JavaScript. One command checks every second, every
weapon, both perk strategies, all three reach situations, rank 1–3 crit healing, supply, boss DPS,
shrine burst and chest forecast, and also verifies the page's embedded starting calibration:

    ruby check_parity.rb

Today's result is 184,800 matching values with maximum floating-point error below `2.2e-14`.

## Model boundary

The prediction is an optimistic upper bound: every XP gem is collected and kills are limited only by
modeled damage versus HP supply. It does not guess player movement, knockback, crowd population
history, or whether a player reaches a shrine guard. Bulk burn and dodge zap are normalized to one
max-HP bar of incoming damage over the ten-minute run; this gives their outgoing damage a common
comparison without pretending to predict survival, healing or actual hit history. Firepower wander is the one
explicit accuracy model: a 5° lone mob or 15° boss is hit with `min(1, sqrt(width / wander))`, while 60% of
crowd misses find another mob. Its standing-still special uses the calibrated 50% stationary share.
Weapon reach remains
the one judgement call: bullets hit 1; Laser reaches 1 / 2 / all pierces; Fetch reaches 1 / 2 / 2,
with its typical estimate stepping to 3 at +50% area; Plasma Grenade's 1 / 2 / 4 worst / typical /
best reach is scaled by blast area relative to the old 1.2-unit radius, then by the area perk. The Dog step is a
rough estimate of the extra crowd contact made possible by a longer fetch, not a literal third bite.
Greedy Wig keeps that same 100% modeled collection share; hot gems expiring after four to eight seconds will
lower the real collection share in practice.

The Developer model treats `duckModelShotShare` (25% initially) of crowd hits as guaranteed crits,
without double-counting hits that already rolled a crit. The duck never marks the boss, so it does
not change the single-target boss forecast. Use `ruby calc.rb --hero Developer` to select it.

All heroes use `levels.weaponProjectileLevels` for the weapon's calibrated projectile count:
currently one shot at weapon levels 1–2, two at 3–4 and three at 5. Multi-shot volleys use `projectileFanDegrees` and
`projectileMaxFanDegrees`; wider shots get a lower crowd and boss hit share. Dibeblos gets its
calibrated standing-still fire-rate curve instead of extra projectiles.

The Dog Launcher boss forecast includes both the launch hit and the returning fetch hit. Crowd
reach and boss damage therefore use the same two-hit promise instead of silently dropping the dog
on its way home.

## 2026-11-10 calibration run

The final five-level table is 1 / 1.35 / 1.70 / 2.05 / 2.40× weapon damage, with extra
projectiles at levels 3 and 5. A neutral Virus focused sample moves from an average 0.21× late-wave
HP supply at meta level 1 to 1.29× at level 5. Across every level-5 hero and legal school build,
the four weapons average 1.47–1.85× supply (1.26× spread) and 82–121 seconds on the boss (1.48×
spread). The full before/after tables and all deliberate keeps are in `Design/Rebalance/58-report.html`.

## 2026-11-09 school-aware perk rework model

Focused picking now mirrors three-school offers, home bonuses, hero bans, school-only specials and
all six school-pair builds. The model also moved to the current shrine schedule and weights, reads
hero-level stat steps from `heroLevelStats`, and includes the rework's missing outgoing effects.
These are deliberately untuned results for hero level 1 and weapon level 1. “Before” is the old
all-schools focused picker across its four weapons; “after” spans all four weapons and all six legal
school builds. The ranges are 10:00 typical crowd damage divided by spawned HP/s, followed by boss
time:

| hero | before | after |
|---|---:|---:|
| Dibeblos | 0.675–0.821× · 89–127 s | 0.773–3.860× · 43–142 s |
| Druid | 0.272–0.715× · 261–375 s | 1.733–12.044× · 178–608 s |
| Welder | 0.347–0.425× · 184–281 s | 1.292–4.749× · 138–645 s |
| Virus | 0.347–0.425× · 184–281 s | 0.784–4.832× · 80–506 s |
| Developer | 0.406–0.507× · 143–214 s | 3.010–24.109× · 59–190 s |
| Politician | 0.511–0.632× · 167–238 s | 0.657–3.154× · 123–716 s |

The broad spread is the useful finding, not a tuning recommendation: Control shockwaves and
Precision crit pops now reveal the school-build outliers that the former generic damage picker hid.

## 2026-10-31 area for the Druid's crowd weapons

Area now participates in the Druid's focused strategy for the Dog Launcher and Plasma Grenade.
It grows the Grenade's modeled reach continuously and steps the Dog's typical reach from 2 to 3
once area reaches +50%; Beam and Laser remain unchanged. At 10:00, Druid focused typical crowd DPS
changed from 16.35 / 19.56 / 28.19 / 16.32 to 16.35 / 27.18 / 28.19 / 37.67 for Beam / Dog
Launcher / Laser / Plasma Grenade. Modeled boss times changed from 69 / 102 / 66 / 138 seconds to
69 / 107 / 66 / 174 seconds because crowd-focused area picks replace some direct-damage picks.
These are starting values for card 58's final tuning.

## 2026-10-31 Greed gem pops and rerolls

The XP-gain pick is gone, rerolls have no curve effect, and gem pops now add damage for each
collected gem to 1 / 3 / 6 mobs in worst / typical / best crowd reach. Double gems multiply both
their XP and their pop. At 10:00, random typical crowd DPS changed from 8.66 / 11.15 / 16.14 /
8.66 to 17.79 / 20.29 / 24.91 / 17.79 for Beam / Dog Launcher / Laser / Plasma Grenade; random
modeled levels changed from 39–40 to 38. Focused typical crowd DPS changed from 35.46 / 39.70 /
57.73 / 35.46 to 70.55 / 70.33 / 86.69 / 70.55, while focused modeled levels changed from 36
to 39–40. These intentionally untuned starting values belong to card 58's final-number pass.

## 2026-10-31 center-biased Firepower aim and three-shot Dibeblos

Aim wander now uses the center-biased hit share, both Firepower damage bonuses are 25%, their
wander is 2° / 4°, and Dibeblos has two side shots. At 10:00, focused typical crowd DPS changed
from 16.16 / 19.56 / 28.52 / 16.16 to 35.46 / 39.70 / 57.73 / 35.46 for Beam / Dog Launcher /
Laser / Plasma Grenade; modeled boss time changed from 27 / 41 / 27 / 54 seconds to 6 / 8 / 6 / 11
seconds. These remain starting values for card 58's final tuning.

## 2026-10-31 Firepower wander and turret special

The damage/range/wander normal perk and repeatable standing-still special participate in both random
and focused picking. At 10:00, focused typical crowd DPS changed from 5.68 / 6.87 / 10.33 / 5.68 to
16.16 / 19.57 / 28.52 / 16.16 for Beam / Dog Launcher / Laser / Plasma Grenade; modeled boss time
changed from 60 / 89 / 54 / 120 seconds to 27 / 41 / 27 / 54 seconds. These are starting values for
the later whole-rebalance pass, not a claim that Firepower is already final-balanced.

## 2026-10-25 baseline

At 10:00 with no passive, random perks predict Beam 1.98 typical crowd DPS / 79 s boss, Laser 3.08 /
76 s, Fetch 2.07 / 118 s and Plasma Grenade 1.98 / 158 s. Focused perks are shown beside them on the
page; use the live curves rather than treating these endpoint numbers as the whole story.

## 2026-10-31 weapon levels

`--weapon-level 1` preserves the game baseline. Every weapon now reaches 1.4× damage at level 5,
in addition to its own trait: Beam gains +10% crit chance, Laser keeps 70% rather than 40% after
each pierce, Dog Launcher's second-hit factor rises from .5 to .8, and Plasma Grenade's cooldown
falls from 2 s to 1.6 s while its radius stays level-independent. With focused perks at 10:00,
level-5 typical crowd DPS changed from 78.35 / 74.21 / 91.99 / 84.72 to 78.47 / 89.27 / 105.17 /
89.40 for Beam / Dog Launcher / Laser / Plasma Grenade. Modeled boss time changed from 4 / 10 / 7 /
12 seconds to 4 / 6 / 5 / 7 seconds. The Beam's rounded boss time stays at 4 seconds, while its
modeled single-target DPS rises from 92.18 to 101.22.

## 2026-10-29 item levels

Magic Mirror now models the mirrored half of a volley at its item level instead of treating every
copy as a full-damage shot. For Beam with random perks at 10:00, level 1 Mirror predicts 19.72
typical crowd DPS / 4.11 single-target DPS, level 3 predicts 23.01 / 4.80, and level 5 predicts
26.30 / 5.48. The former full-damage-only model was equivalent to the new level 5, so the endpoint
is unchanged while the starting Mirror produces 75% of a level-5 Mirror's damage.
