#!/usr/bin/env python3
"""Regenerate shield_pop.wav using only the Python standard library."""
import math
import random
import struct
import wave
from pathlib import Path

OUTPUT = Path(__file__).with_name("shield_pop.wav")
random.seed(824)
rate, duration = 44100, .24
frames = []
for i in range(int(rate * duration)):
    t = i / rate
    pop = math.sin(2 * math.pi * (720 * t - 1050 * t * t)) * math.exp(-t * 24)
    sparkle = math.sin(2 * math.pi * 1480 * t) * math.exp(-t * 31)
    crack = random.uniform(-1, 1) * math.exp(-t * 70)
    value = max(-1, min(1, .66 * pop + .25 * sparkle + .18 * crack))
    frames.append(struct.pack("<h", int(value * 27000)))

with wave.open(str(OUTPUT), "wb") as wav:
    wav.setnchannels(1)
    wav.setsampwidth(2)
    wav.setframerate(rate)
    wav.writeframes(b"".join(frames))
