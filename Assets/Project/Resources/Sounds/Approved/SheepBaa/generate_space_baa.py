#!/usr/bin/env python3
"""Regenerate Space Dibeblos' short, cartoony sheep baa."""

import math
import random
import struct
import wave
from pathlib import Path

RATE = 44100
DURATION = 0.72
OUTPUT = Path(__file__).with_name("space_baa.wav")


def envelope(t):
    attack = min(1.0, t / 0.025)
    release = min(1.0, (DURATION - t) / 0.16)
    return attack * max(0.0, release)


random.seed(23042)
phase = 0.0
samples = []
for index in range(int(RATE * DURATION)):
    t = index / RATE
    wobble = 8.0 * math.sin(2.0 * math.pi * 6.2 * t)
    slide = 178.0 - 52.0 * (t / DURATION)
    frequency = slide + wobble
    phase += 2.0 * math.pi * frequency / RATE
    voice = (math.sin(phase) + 0.42 * math.sin(2.03 * phase) +
             0.18 * math.sin(3.12 * phase))
    mouth = 0.72 + 0.28 * math.sin(2.0 * math.pi * 10.5 * t)
    fuzz = (random.random() * 2.0 - 1.0) * 0.035
    value = envelope(t) * (voice * mouth * 0.46 + fuzz)
    samples.append(max(-1.0, min(1.0, value)))

with wave.open(str(OUTPUT), "wb") as wav:
    wav.setnchannels(1)
    wav.setsampwidth(2)
    wav.setframerate(RATE)
    wav.writeframes(b"".join(struct.pack("<h", round(value * 32767)) for value in samples))
