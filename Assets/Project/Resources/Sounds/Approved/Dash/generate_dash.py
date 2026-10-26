#!/usr/bin/env python3
"""Regenerate ziuu_bolid.wav using only the Python standard library."""
import math
import random
import struct
import wave
from pathlib import Path

OUTPUT = Path(__file__).with_name("ziuu_bolid.wav")
random.seed(7319)
rate, duration = 44100, .36
phase = 0.0
samples = []

for i in range(int(rate * duration)):
    t = i / rate
    progress = t / duration
    # A steep Doppler fall makes the hero sound like a tiny bolid missing the microphone.
    frequency = 1450 * ((230 / 1450) ** progress)
    phase += frequency / rate
    attack = min(1.0, t / .018)
    release = min(1.0, (duration - t) / .11)
    envelope = attack * release
    whistle = math.sin(math.tau * phase)
    shimmer = math.sin(math.tau * phase * 2.01) * .2
    rushing_air = random.uniform(-1, 1) * (.08 + .2 * math.sin(math.pi * progress))
    value = max(-1, min(1, envelope * (.65 * whistle + shimmer + rushing_air)))
    samples.append(struct.pack("<h", int(value * 23500)))

with wave.open(str(OUTPUT), "wb") as wav:
    wav.setnchannels(1)
    wav.setsampwidth(2)
    wav.setframerate(rate)
    wav.writeframes(b"".join(samples))
