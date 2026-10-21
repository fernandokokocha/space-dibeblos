#!/usr/bin/env python3
"""Render sfxr-style definitions and the local soundboard manifest."""

import json
import math
import random
import wave
from pathlib import Path


ROOT = Path(__file__).resolve().parent


def oscillator(kind, phase, duty, rng):
    cycle = phase % 1.0
    if kind == "square":
        return 1.0 if cycle < duty else -1.0
    if kind == "saw":
        return 1.0 - 2.0 * cycle
    if kind == "triangle":
        return 1.0 - 4.0 * abs(cycle - 0.5)
    if kind == "noise":
        return rng.uniform(-1.0, 1.0)
    return math.sin(phase * math.tau)


def envelope(t, preset):
    attack = preset["attack"]
    sustain = preset["sustain"]
    if attack and t < attack:
        return t / attack
    if t < attack + sustain:
        return 1.0
    decay = max(preset["decay"], 0.0001)
    return max(0.0, 1.0 - (t - attack - sustain) / decay)


def melody_note(t, melody):
    elapsed = 0.0
    for index, (midi, duration) in enumerate(melody):
        if t < elapsed + duration or index == len(melody) - 1:
            return index, midi, t - elapsed, duration
        elapsed += duration


def render(preset, sample_rate):
    count = int(preset["duration"] * sample_rate)
    rng = random.Random(preset["seed"])
    phase = octave_phase = held = 0.0
    previous_note = -1
    output = bytearray()
    arp = preset["arp_steps"]

    for index in range(count):
        t = index / sample_rate
        note_gate = 1.0
        if "melody" in preset:
            note, midi, note_time, note_duration = melody_note(t, preset["melody"])
            if note != previous_note:
                phase = octave_phase = 0.0
                previous_note = note
            frequency = 440.0 * (2.0 ** ((midi - 69) / 12.0))
            note_gate = min(1.0, note_time / preset["note_attack"])
            note_gate *= min(1.0, max(0.0, note_duration - note_time) / preset["note_release"])
        else:
            progress = t / preset["duration"]
            base_hz = preset["start_hz"] * ((preset["end_hz"] / preset["start_hz"]) ** progress)
            step = arp[min(int(t / preset["arp_rate"]), len(arp) - 1)]
            frequency = base_hz * (2.0 ** (step / 12.0))
        frequency *= 1.0 + preset["vibrato_depth"] * math.sin(math.tau * preset["vibrato_hz"] * t)
        phase += frequency / sample_rate
        octave_phase += frequency * 2.0 / sample_rate

        if index % preset["crush"] == 0:
            tone = oscillator(preset["wave"], phase, preset["duty"], rng)
            octave_mix = preset.get("octave_mix", 0.0)
            if octave_mix:
                octave = oscillator(preset["wave"], octave_phase, preset["duty"], rng)
                tone = tone * (1.0 - octave_mix) + octave * octave_mix
            hiss = rng.uniform(-1.0, 1.0)
            held = tone * (1.0 - preset["noise"]) + hiss * preset["noise"]

        sample = held * envelope(t, preset) * note_gate * preset["volume"]
        output.append(max(0, min(255, round(128 + sample * 112))))
    return output


def main():
    definitions = json.loads((ROOT / "sfxr-definitions.json").read_text())
    sample_rate = definitions["sample_rate"]
    defaults = definitions["defaults"]
    soundboard = []

    for category in definitions["categories"]:
        current = dict(category["current"], current=True)
        choices = [current]
        for candidate in category["candidates"]:
            preset = defaults | candidate
            path = ROOT / f'{preset["id"]}.wav'
            with wave.open(str(path), "wb") as wav:
                wav.setnchannels(1)
                wav.setsampwidth(1)
                wav.setframerate(sample_rate)
                wav.writeframes(render(preset, sample_rate))
            choices.append({"id": preset["id"], "title": preset["title"], "intent": preset["intent"], "path": path.name, "current": False})
            print(path.name)
        soundboard.append({"id": category["id"], "title": category["title"], "description": category["description"], "choices": choices})

    manifest = "window.SOUNDBOARD_DATA = " + json.dumps(soundboard, indent=2) + ";\n"
    (ROOT / "soundboard-data.jsonp").write_text(manifest)


if __name__ == "__main__":
    main()

