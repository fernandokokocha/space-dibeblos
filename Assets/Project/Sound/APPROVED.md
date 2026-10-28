# Approved sounds

Runtime copies of the reviewed clips live in `Assets/Project/Resources/Sounds/Approved`, one
folder per sound event. The original current sounds and every audition candidate remain in their
original locations so the candidate dashboard keeps working.

The runtime copies are leveled toward a -10 dB average target with a -1.5 dB peak limiter. Every effect
plays at 0.5 volume, as recorded: no ducking when sounds overlap and no random pitch. Each folder is one sound event (named like its `SoundEffect` value): the game shuffles between
every clip in it, and nothing else lives there. A clip can carry its own volume on top of the
leveling (the third value in `normalize_approved.py`). Run `python3 normalize_approved.py` to rebuild
the runtime clips from the originals; the choices were made on `Design/SoundPolish/soundboard.html`
and recorded in `Design/SoundPolish/sound-approval.json`.

| Event folder | Approved clips |
| --- | --- |
| XpPickup | Casual Gem, at 0.7 volume |
| UpgradePickup | powerUp.wav |
| PlayerHurt | Laser Smack |
| Dodge | Nope! |
| LevelUp | all four Barcelona variants (Triangle at 2× volume) |
| MenuClick | click.wav |
| NormalAttack (Welder & Virus) | shoot.wav |
| DibeblosAttack | Blue Comet |
| DruidAttack | Dog Bark |
| PlasmaGrenadeBlast | generated plasma discharge (`generate_plasma_blast.py` beside the clip) |
| Dash | `jump.wav` (`generate_dash.py` beside the clip) |
| ShieldBreak | generated fizzy shield pop (`generate_shield_break.py` beside the clip) |
| BossAttack (Solbebid) | Doom Ring A, B, C |
| BlobDeath | Jelly Bloop A, B, C |
| RogueDeath | Spaceman Ugh A, B, C |
| SwarmerDeath | Bug Scatter A, B, C |
| LeakwalkerDeath | Gurgle Pop A, B, C |
| BruteDeath (also Solbebid, for now) | Heavy Thud A, B, C |
| ChargerDeath | Meteor Crack A, B, C |

Each enemy picks its death folder through `deathSound` on its `EnemyDefinition` asset.
