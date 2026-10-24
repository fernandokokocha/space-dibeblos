# Balance calculator

Expected damage numbers for weapons over a run, worked out from the game's own data. It answers
"is weapon A better than B, and when?" without playing. Instant, pure Ruby standard library.

    cd Design/BalanceCalc
    ruby calc.rb                       # the weapons in weapons.rb
    ruby calc.rb --weapons other.rb    # any other list, e.g. a proposal being tuned
    ruby game_data.rb                  # print what was read from the project

## What it reads from the game

On every run, so it can't drift: waves and events (`RunDirector` in `Scenes/Game.unity`), mob HP,
speed and XP drops (`ScriptableObjects/Enemies`), weapons (`Prefabs/Weapon*.prefab` and their
bullets), player base stats (`Stats.cs`), hero bonuses (`GameSetup.Setup`), the XP curve (`XP.cs`).

Copied in by hand, so update them when the game changes: perk values and rarity odds (`calc.rb`,
from `Perk.cs` and `PerkList.cs`).

## The model

Second by second through the 10 minutes:

- **XP is an upper bound.** Every gem is collected, so the player is never short of XP for
  missing gems. Kills are limited only by the weapon: if it deals half the HP the waves spawn per
  second, it gets half the XP.
- **Damage that counts.** Each hit counts only up to the HP of the mob it hits, averaged over that
  phase's mob mix. A 0.4 Laser pierce on a 1 HP Blob counts as 0.4, and 1.0 on a 0.75 HP Swarmer
  counts as 0.75.
- **Perks.** *random*: each offensive perk is taken 1/11 of the time, at the average rarity.
  *focused*: from the three offered, always the one that adds the most damage (worked out as an
  expectation over all possible offers). Defensive perks add no damage, so they don't show here.
- **Side projectiles** (±20°) hit only in a crowd. Crit and lifesteal apply to the first projectile
  only, like in the game.

### Reach: the one judgement call

How many mobs a shot reaches decides most results, and it depends on the crowd and the player's aim.
It's set per weapon as `reach: [worst, typical, best]`:

| kind | default reach | meaning |
|---|---|---|
| `bullet` | 1 / 1 / 1 | hits the first mob |
| `pierce` | 1 / 2 / pierces | how many mobs line up |
| `dog` | set it | how many bites find a next mob |
| `grenade` | set it | mobs inside the blast radius |

Roughly, *worst* is auto-attack on a lone mob, *typical* is auto-attack in a crowd, and *best* is a
player aiming into a clump.

## Reading the output

- **crowd dmg/s**: damage per second that counts, for worst / typical / best reach.
- **vs supply**: typical damage divided by the HP the waves spawn per second. Above 1× the crowd
  shrinks, below it grows to the population cap. Every weapon falls below 1× within a few minutes,
  so no build clears the waves; a weapon is judged by how much it kills, not whether it clears.
- **single dmg/s**: against one target (boss, Brute, Charger). It also gives the boss time.
- **crosses its range**: seconds the fastest mob takes from entering range to reaching you, i.e.
  how many shots you get before contact.
- **Heroes**: no hero changes damage. They differ in effective HP (HP ÷ armor ÷ dodge), speed and
  hitbox.

Not modelled: missed shots, knockback, the player's movement. Compare their effect by playtest.

## Findings

### 2026-10-24: weapons

Minute 10, random perks (focused perks in brackets):

| weapon | crowd dmg/s worst / typical / best | single | boss |
|---|---|---|---|
| Beam | 1.9 / 1.9 / 1.9 | 1.25 | 80 s |
| Laser (Dibeblos) | 2.1 / 3.0 / 3.4 (5.7 typical) | 1.29 | 77 s |
| Dog Launcher, today | same as the Beam | 1.25 | 80 s |
| Dog "Fetch!" (proposal) | 1.3 / 2.0 / 2.0 | 0.83 | 120 s |
| Plasma Grenade (proposal) | 1.0 / 1.9 / 3.8 | 0.62 | 160 s |

- The Beam and today's Dog are identical on paper. They differ only in range, speed and hitbox,
  which is why the Dog feels samey.
- The Laser ramps up with aim: lined up badly it's the Beam; lined up well it's +75%.
- Fetch Dog: as good as the Beam in a crowd, a third weaker against single targets and the boss,
  and it pushes mobs away. That's the trade-off.
- Grenade: half the Beam against a lone mob, the Beam in a typical crowd, the Laser's best in a
  clump, and slow on the boss. Aiming matters more than with any other weapon.
