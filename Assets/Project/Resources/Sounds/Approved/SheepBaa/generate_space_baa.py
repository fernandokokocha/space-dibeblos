#!/usr/bin/env python3
"""Regenerate Space Dibeblos' short, high lamb "meh"."""

import math
import random
import struct
import wave
from pathlib import Path

RATE = 44100
DURATION = 0.45
OUTPUT = Path(__file__).with_name("space_baa.wav")
FORMANTS = ((580.0, 260.0, 1.0), (1900.0, 380.0, 0.72), (2700.0, 440.0, 0.55))


def envelope(t):
    attack = min(1.0, t / 0.018)
    release = min(1.0, (DURATION - t) / 0.085)
    return attack * max(0.0, release)


def formant_gain(frequency):
    gain = 0.06
    for center, width, strength in FORMANTS:
        distance = (frequency - center) / width
        gain += strength * math.exp(-0.5 * distance * distance)
    return gain


random.seed(23042)
phase = 0.0
breath_state = 0.0
samples = []
for index in range(int(RATE * DURATION)):
    t = index / RATE
    slide = 620.0 + (540.0 - 620.0) * (t / DURATION)
    frequency = slide * (1.0 + 0.06 * math.sin(2.0 * math.pi * 9.0 * t))
    phase += 2.0 * math.pi * frequency / RATE

    voice = 0.0
    for harmonic in range(1, 9):
        harmonic_frequency = harmonic * frequency
        amplitude = formant_gain(harmonic_frequency) / harmonic
        voice += amplitude * math.sin(harmonic * phase)

    # A soft, quickly closing "b": low-passed breath noise for the first 30 ms.
    consonant_progress = min(1.0, t / 0.03)
    consonant = 0.0
    if t < 0.03:
        breath = random.random() * 2.0 - 1.0
        breath_state += 0.08 * (breath - breath_state)
        consonant = breath_state * math.sin(math.pi * consonant_progress) * 0.13

    value = envelope(t) * voice * 0.42 + consonant
    samples.append(value)

peak = max(abs(value) for value in samples)
normalization = 0.88 / peak if peak else 1.0
samples = [max(-1.0, min(1.0, value * normalization)) for value in samples]

with wave.open(str(OUTPUT), "wb") as wav:
    wav.setnchannels(1)
    wav.setsampwidth(2)
    wav.setframerate(RATE)
    wav.writeframes(b"".join(struct.pack("<h", round(value * 32767)) for value in samples))
