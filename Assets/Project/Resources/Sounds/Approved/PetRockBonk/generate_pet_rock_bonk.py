#!/usr/bin/env python3
"""Generate the Pet Rock's tiny, dry stone bonk."""

import math
import random
import struct
import wave
from pathlib import Path

RATE = 44100
DURATION = 0.105
random.seed(44)


def sample_at(t):
    envelope = math.exp(-36.0 * t)
    stone = math.sin(2.0 * math.pi * (310.0 - 900.0 * t) * t)
    click = (random.random() * 2.0 - 1.0) * math.exp(-95.0 * t)
    body = math.sin(2.0 * math.pi * 148.0 * t) * math.exp(-48.0 * t)
    return max(-1.0, min(1.0, (stone * 0.52 + click * 0.30 + body * 0.18) * envelope))


target = Path(__file__).with_name("pet_rock_bonk.wav")
with wave.open(str(target), "wb") as output:
    output.setnchannels(1)
    output.setsampwidth(2)
    output.setframerate(RATE)
    frames = [struct.pack("<h", round(sample_at(i / RATE) * 32767))
              for i in range(round(RATE * DURATION))]
    output.writeframes(b"".join(frames))
