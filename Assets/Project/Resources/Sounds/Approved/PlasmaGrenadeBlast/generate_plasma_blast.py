#!/usr/bin/env python3
"""Regenerate plasma_blast.wav using only the Python standard library."""
import math
import random
import struct
import wave
from pathlib import Path

OUTPUT = Path(__file__).with_name("plasma_blast.wav")
random.seed(7041)
rate, duration = 44100, .38
samples = []
for i in range(int(rate * duration)):
    t = i / rate
    envelope = math.exp(-t * 10.5)
    sweep = math.sin(2 * math.pi * (190 * t - 180 * t * t))
    crack = random.uniform(-1, 1) * math.exp(-t * 28)
    value = max(-1, min(1, envelope * (.62 * sweep + .48 * crack)))
    samples.append(struct.pack("<h", int(value * 25000)))

with wave.open(str(OUTPUT), "wb") as wav:
    wav.setnchannels(1)
    wav.setsampwidth(2)
    wav.setframerate(rate)
    wav.writeframes(b"".join(samples))
