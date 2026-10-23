#!/usr/bin/env python3
"""Render the 8-bit space sound families in sounds.json and the soundboard data file."""

import json
import math
import random
import struct
import wave
from pathlib import Path

HERE = Path(__file__).resolve().parent
SAMPLE_RATE = 44100
TARGET_RMS_DB = -10.0
PEAK_CEILING_DB = -1.5


def oscillator(wave_kind, phase, duty, rng):
    cycle = phase % 1.0
    if wave_kind == "square":
        return 1.0 if cycle < duty else -1.0
    if wave_kind == "saw":
        return 1.0 - 2.0 * cycle
    if wave_kind == "triangle":
        return 1.0 - 4.0 * abs(cycle - 0.5)
    if wave_kind == "noise":
        return rng.uniform(-1.0, 1.0)
    return math.sin(phase * math.tau)


def envelope(t, duration, attack, curve):
    if t < attack:
        return t / attack
    remaining = max(0.0, 1.0 - (t - attack) / max(duration - attack, 1e-4))
    return remaining ** curve


def render_voice(voice, pitch, speed, seed):
    rng = random.Random(seed)
    duration = voice["dur"] / speed
    count = int(duration * SAMPLE_RATE)
    start = int(voice.get("at", 0.0) / speed * SAMPLE_RATE)
    f0, f1 = voice["f0"] * pitch, voice.get("f1", voice["f0"]) * pitch
    arp = voice.get("arp", [0])
    arp_rate = voice.get("arp_rate", 1.0) / speed
    hold = voice.get("crush", 4)
    samples = [0.0] * (start + count)
    phase = 0.0
    held = 0.0
    noise_held = 0.0
    for i in range(count):
        t = i / SAMPLE_RATE
        progress = t / duration
        frequency = f0 * (f1 / f0) ** progress
        frequency *= 2.0 ** (arp[min(int(t / arp_rate), len(arp) - 1)] / 12.0)
        frequency *= 1.0 + voice.get("vib", 0.0) * math.sin(math.tau * voice.get("vib_hz", 0.0) * t)
        phase += frequency / SAMPLE_RATE
        if i % hold == 0:
            if i % voice.get("noise_hold", hold) == 0:
                noise_held = rng.uniform(-1.0, 1.0)
            tone = oscillator(voice.get("wave", "square"), phase, voice.get("duty", 0.5), rng)
            mix = voice.get("noise", 0.0)
            held = tone * (1.0 - mix) + noise_held * mix
        tremolo = 1.0 - voice.get("trem", 0.0) * (0.5 + 0.5 * math.sin(math.tau * voice.get("trem_hz", 0.0) * t))
        level = envelope(t, duration, voice.get("attack", 0.003), voice.get("curve", 1.0))
        samples[start + i] = held * level * tremolo * voice.get("gain", 1.0)
    return samples


def render(sound, variant):
    pitch = variant.get("pitch", 1.0)
    speed = variant.get("speed", 1.0)
    mixed = []
    for index, base in enumerate(sound["voices"]):
        voice = dict(base, **variant.get("voice", {}))
        repeats = voice.get("repeat", 1)
        for r in range(repeats):
            copy = dict(voice, at=voice.get("at", 0.0) + r * voice.get("gap", 0.0))
            copy["gain"] = voice.get("gain", 1.0) * (voice.get("repeat_fade", 1.0) ** r)
            drift = 1.0 + voice.get("repeat_drift", 0.0) * r
            part = render_voice(copy, pitch * drift, speed, variant.get("seed", 1) * 100 + index * 10 + r)
            if len(part) > len(mixed):
                mixed.extend([0.0] * (len(part) - len(mixed)))
            for i, s in enumerate(part):
                mixed[i] += s
    return quantize(normalize(mixed))


def normalize(samples):
    rms = math.sqrt(sum(s * s for s in samples) / max(1, len(samples)))
    if rms == 0:
        return samples
    gain = 10 ** (TARGET_RMS_DB / 20) / rms
    ceiling = 10 ** (PEAK_CEILING_DB / 20)
    return [ceiling * math.tanh(s * gain / ceiling) for s in samples]


def quantize(samples, levels=64):
    return [round(s * levels / 2) / (levels / 2) for s in samples]


def write_wav(path, samples):
    with wave.open(str(path), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(SAMPLE_RATE)
        out.writeframes(b"".join(struct.pack("<h", int(max(-1.0, min(1.0, s)) * 32767)) for s in samples))


def read_mono(path):
    with wave.open(str(path)) as source:
        channels, frames = source.getnchannels(), source.getnframes()
        assert source.getsampwidth() == 2 and source.getframerate() == SAMPLE_RATE
        data = struct.unpack(f"<{frames * channels}h", source.readframes(frames))
    return [sum(data[i:i + channels]) / channels / 32767 for i in range(0, len(data), channels)]


def repitch(samples, semitones):
    step = 2.0 ** (semitones / 12.0)
    out = []
    position = 0.0
    while position < len(samples) - 1:
        i = int(position)
        frac = position - i
        out.append(samples[i] * (1 - frac) + samples[i + 1] * frac)
        position += step
    return out


def main():
    config = json.loads((HERE / "sounds.json").read_text())
    (HERE / "sounds").mkdir(exist_ok=True)
    groups = []
    for group in config["groups"]:
        choices = [dict(c, kind="current") for c in group.get("current", [])]
        for derived in group.get("repitched", []):
            source = read_mono(HERE / derived["source"])
            for semitones in derived["semitones"]:
                file_id = f'{group["id"]}_{derived["id"]}_{semitones:+d}'.replace("+", "up").replace("-", "down")
                write_wav(HERE / "sounds" / f"{file_id}.wav", repitch(source, semitones))
                choices.append({"id": file_id, "title": f'{derived["title"]} {semitones:+d} semitones',
                                "path": f"sounds/{file_id}.wav", "kind": "new"})
                print(file_id)
        for sound in group.get("new", []):
            for variant in sound["variants"]:
                file_id = f'{group["id"]}_{variant["id"]}'
                write_wav(HERE / "sounds" / f"{file_id}.wav", render(sound, variant))
                choices.append({"id": file_id, "title": f'{sound["title"]} {variant["label"]}',
                                "path": f"sounds/{file_id}.wav", "kind": "new"})
                print(file_id)
        groups.append({k: group[k] for k in ("id", "title", "event", "description")} | {"choices": choices})
    data = {"music": config["music"], "groups": groups}
    (HERE / "soundboard-data.js").write_text("window.SOUNDBOARD = " + json.dumps(data, indent=1) + ";\n")


if __name__ == "__main__":
    main()
