#!/usr/bin/env python3
"""Rebuild runtime-approved sounds at a consistent perceived volume."""

import math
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
    "Assets/CasualGameSounds/DM-CGS-45.wav": ("XpPickup/casual_gem.wav", 0.7, {"mono": True}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_down3.wav": ("XpPickup/casual_gem_down3.wav", 0.7, {"level": False}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_down2.wav": ("XpPickup/casual_gem_down2.wav", 0.7, {"level": False}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_down1.wav": ("XpPickup/casual_gem_down1.wav", 0.7, {"level": False}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_up1.wav": ("XpPickup/casual_gem_up1.wav", 0.7, {"level": False}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_up2.wav": ("XpPickup/casual_gem_up2.wav", 0.7, {"level": False}),
    "Design/SoundPolish/sounds/xp_pickup_casual_gem_up3.wav": ("XpPickup/casual_gem_up3.wav", 0.7, {"level": False}),
    "Assets/Project/Sound/powerUp.wav": ("UpgradePickup/power_up.wav", 1.0),
    "Assets/Project/Sound/Candidates/player_hurt_02_laser_smack.wav": ("PlayerHurt/laser_smack.wav", 1.0),
    "Assets/Project/Sound/Candidates/dodge_04_nope.wav": ("Dodge/nope.wav", 1.0),
    "Assets/Project/Sound/Candidates/level_up_01_barcelona_square.wav": ("LevelUp/barcelona_square.wav", 1.0),
    "Assets/Project/Sound/Candidates/level_up_02_barcelona_triangle.wav": ("LevelUp/barcelona_triangle.wav", 2.0),
    "Assets/Project/Sound/Candidates/level_up_03_barcelona_sparkle.wav": ("LevelUp/barcelona_sparkle.wav", 1.0),
    "Assets/Project/Sound/Candidates/level_up_04_barcelona_crunch.wav": ("LevelUp/barcelona_crunch.wav", 1.0),
    "Assets/Project/Sound/click.wav": ("MenuClick/click.wav", 1.0),
    "Assets/Project/Sound/shoot.wav": ("NormalAttack/shoot.wav", 1.0),
    "Assets/Project/Sound/Candidates/dibeblos_attack_04_blue_comet.wav": ("DibeblosAttack/blue_comet.wav", 1.0),
    "Assets/Project/Sound/dog-bark-179915.mp3": ("DruidAttack/dog_bark.mp3", 1.0),
    "Design/SoundPolish/sounds/boss_attack_doom_ring_a.wav": ("BossAttack/doom_ring_a.wav", 1.0),
    "Design/SoundPolish/sounds/boss_attack_doom_ring_b.wav": ("BossAttack/doom_ring_b.wav", 1.0),
    "Design/SoundPolish/sounds/boss_attack_doom_ring_c.wav": ("BossAttack/doom_ring_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_blob_jelly_bloop_a.wav": ("BlobDeath/jelly_bloop_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_blob_jelly_bloop_b.wav": ("BlobDeath/jelly_bloop_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_blob_jelly_bloop_c.wav": ("BlobDeath/jelly_bloop_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_rogue_spaceman_ugh_a.wav": ("RogueDeath/spaceman_ugh_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_rogue_spaceman_ugh_b.wav": ("RogueDeath/spaceman_ugh_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_rogue_spaceman_ugh_c.wav": ("RogueDeath/spaceman_ugh_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_swarmer_bug_scatter_a.wav": ("SwarmerDeath/bug_scatter_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_swarmer_bug_scatter_b.wav": ("SwarmerDeath/bug_scatter_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_swarmer_bug_scatter_c.wav": ("SwarmerDeath/bug_scatter_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_leakwalker_gurgle_pop_a.wav": ("LeakwalkerDeath/gurgle_pop_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_leakwalker_gurgle_pop_b.wav": ("LeakwalkerDeath/gurgle_pop_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_leakwalker_gurgle_pop_c.wav": ("LeakwalkerDeath/gurgle_pop_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_brute_heavy_thud_a.wav": ("BruteDeath/heavy_thud_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_brute_heavy_thud_b.wav": ("BruteDeath/heavy_thud_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_brute_heavy_thud_c.wav": ("BruteDeath/heavy_thud_c.wav", 1.0),
    "Design/SoundPolish/sounds/death_charger_meteor_crack_a.wav": ("ChargerDeath/meteor_crack_a.wav", 1.0),
    "Design/SoundPolish/sounds/death_charger_meteor_crack_b.wav": ("ChargerDeath/meteor_crack_b.wav", 1.0),
    "Design/SoundPolish/sounds/death_charger_meteor_crack_c.wav": ("ChargerDeath/meteor_crack_c.wav", 1.0),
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


def normalize(source, destination, volume, level=True, mono=False):
    gain_db = TARGET_MEAN_DB - detect_volume(source)[0] if level else 0.0
    volume_db = 20 * math.log10(volume)
    destination.parent.mkdir(parents=True, exist_ok=True)

    with tempfile.TemporaryDirectory() as temporary_directory:
        temporary_path = Path(temporary_directory) / destination.name
        peak_limit = 10 ** (PEAK_CEILING_DB / 20)
        before_limiter = gain_db + max(volume_db, 0.0)
        after_limiter = min(volume_db, 0.0)
        audio_filter = f"volume={before_limiter}dB,alimiter=limit={peak_limit}:level=false,volume={after_limiter}dB"
        command = ["ffmpeg", "-y", "-nostats", "-i", str(source), "-af", audio_filter]
        if mono:
            command.extend(["-ac", "1"])
        if destination.suffix == ".wav":
            command.extend(["-c:a", "pcm_s16le"])
        else:
            command.extend(["-c:a", "libmp3lame", "-q:a", "0"])
        command.append(str(temporary_path))
        subprocess.run(command, capture_output=True, check=True)
        shutil.copyfile(temporary_path, destination)

    print(f"{destination.relative_to(PROJECT_ROOT)}: {gain_db + volume_db:+.1f} dB")


for source_name, (destination_name, volume, *options) in SOUNDS.items():
    normalize(PROJECT_ROOT / source_name, APPROVED_ROOT / destination_name, volume, **(options[0] if options else {}))
