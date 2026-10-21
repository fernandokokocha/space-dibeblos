#!/usr/bin/env python3
"""Rebuild runtime-approved sounds at a consistent perceived volume."""

import re
import shutil
import subprocess
import tempfile
from pathlib import Path


PROJECT_ROOT = Path(__file__).resolve().parents[3]
APPROVED_ROOT = PROJECT_ROOT / "Assets/Project/Resources/Sounds/Approved"
TARGET_MEAN_DB = -10.0
PEAK_CEILING_DB = -1.5

SOUNDS = {
    "Assets/CasualGameSounds/DM-CGS-45.wav": "XpPickup/casual_gem.wav",
    "Assets/Project/Sound/Candidates/xp_pickup_02_gem_bloop.wav": "XpPickup/gem_bloop.wav",
    "Assets/Project/Sound/Candidates/xp_pickup_03_star_tinkle.wav": "XpPickup/star_tinkle.wav",
    "Assets/Project/Sound/Candidates/xp_pickup_04_tiny_cash_register.wav": "XpPickup/tiny_cash_register.wav",
    "Assets/Project/Sound/powerUp.wav": "UpgradePickup/power_up.wav",
    "Assets/Project/Sound/Candidates/enemy_death_01_deflated_goon.wav": "EnemyDeath/deflated_goon.wav",
    "Assets/Project/Sound/Candidates/enemy_death_02_pixel_puff.wav": "EnemyDeath/pixel_puff.wav",
    "Assets/Project/Sound/Candidates/enemy_death_03_sad_robot.wav": "EnemyDeath/sad_robot.wav",
    "Assets/Project/Sound/Candidates/enemy_death_04_squashed_pickle.wav": "EnemyDeath/squashed_pickle.wav",
    "Assets/Project/Sound/Candidates/player_hurt_01_cardboard_thwack.wav": "PlayerHurt/cardboard_thwack.wav",
    "Assets/Project/Sound/Candidates/player_hurt_02_laser_smack.wav": "PlayerHurt/laser_smack.wav",
    "Assets/Project/Sound/Candidates/player_hurt_03_tin_pan_bonk.wav": "PlayerHurt/tin_pan_bonk.wav",
    "Assets/Project/Sound/Candidates/player_hurt_04_error_crunch.wav": "PlayerHurt/error_crunch.wav",
    "Assets/Project/Sound/Candidates/dodge_04_nope.wav": "Dodge/nope.wav",
    "Assets/Project/Sound/Candidates/level_up_01_barcelona_square.wav": "LevelUp/barcelona_square.wav",
    "Assets/Project/Sound/Candidates/level_up_02_barcelona_triangle.wav": "LevelUp/barcelona_triangle.wav",
    "Assets/Project/Sound/Candidates/level_up_03_barcelona_sparkle.wav": "LevelUp/barcelona_sparkle.wav",
    "Assets/Project/Sound/Candidates/level_up_04_barcelona_crunch.wav": "LevelUp/barcelona_crunch.wav",
    "Assets/Project/Sound/click.wav": "MenuClick/click.wav",
    "Assets/Project/Sound/shoot.wav": "NormalAttack/shoot.wav",
    "Assets/Project/Sound/Candidates/dibeblos_attack_04_blue_comet.wav": "DibeblosAttack/blue_comet.wav",
    "Assets/Project/Sound/dog-bark-179915.mp3": "DruidAttack/dog_bark.mp3",
    "Assets/Project/Sound/Candidates/boss_attack_04_cosmic_gong.wav": "BossAttack/cosmic_gong.wav",
}


def detect_volume(path):
    result = subprocess.run(
        ["ffmpeg", "-nostats", "-i", str(path), "-af", "volumedetect", "-f", "null", "-"],
        capture_output=True,
        text=True,
        check=False,
    )
    output = result.stderr
    mean_match = re.search(r"mean_volume: ([-.0-9]+) dB", output)
    peak_match = re.search(r"max_volume: ([-.0-9]+) dB", output)
    if not mean_match or not peak_match:
        raise RuntimeError(f"Could not measure {path}")
    return float(mean_match.group(1)), float(peak_match.group(1))


def normalize(source, destination):
    mean_db, _ = detect_volume(source)
    gain_db = TARGET_MEAN_DB - mean_db
    destination.parent.mkdir(parents=True, exist_ok=True)

    with tempfile.TemporaryDirectory() as temporary_directory:
        temporary_path = Path(temporary_directory) / destination.name
        peak_limit = 10 ** (PEAK_CEILING_DB / 20)
        audio_filter = f"volume={gain_db}dB,alimiter=limit={peak_limit}:level=false"
        command = ["ffmpeg", "-y", "-nostats", "-i", str(source), "-af", audio_filter]
        if destination.suffix == ".wav":
            command.extend(["-c:a", "pcm_s16le"])
        else:
            command.extend(["-c:a", "libmp3lame", "-q:a", "0"])
        command.append(str(temporary_path))
        subprocess.run(command, capture_output=True, check=True)
        shutil.copyfile(temporary_path, destination)

    print(f"{destination.relative_to(PROJECT_ROOT)}: {gain_db:+.1f} dB")


for source_name, destination_name in SOUNDS.items():
    normalize(PROJECT_ROOT / source_name, APPROVED_ROOT / destination_name)
