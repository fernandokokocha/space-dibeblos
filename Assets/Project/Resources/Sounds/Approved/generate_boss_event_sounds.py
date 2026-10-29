"""Regenerate Solbebid's theatrical event cues using only the Python standard library."""
import math
import os
import random
import struct
import wave

RATE = 44100
ROOT = os.path.dirname(__file__)


def write(name, duration, sample):
    folder, filename = name.split("/")
    path = os.path.join(ROOT, folder, filename + ".wav")
    os.makedirs(os.path.dirname(path), exist_ok=True)
    frames = []
    for i in range(int(duration * RATE)):
        t = i / RATE
        envelope = min(1.0, t / 0.015) * max(0.0, 1.0 - t / duration) ** 0.55
        value = max(-1.0, min(1.0, sample(t, duration))) * envelope
        frames.append(struct.pack("<h", int(value * 27000)))
    with wave.open(path, "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(RATE)
        output.writeframes(b"".join(frames))


random.seed(33)
write("BossBigOne/big_one", .72, lambda t, d: .55 * math.sin(2 * math.pi * (170 - 90 * t / d) * t) + .2 * math.sin(2 * math.pi * 37 * t))
write("BossTantrum/tantrum", .65, lambda t, d: .42 * math.sin(2 * math.pi * (115 + 55 * math.sin(t * 42)) * t) + .18 * random.uniform(-1, 1))
write("BossTantrumLoop/tantrum_loop", .5, lambda t, d: .32 * math.sin(2 * math.pi * 70 * t) + .18 * math.sin(2 * math.pi * 93 * t) + .12 * random.uniform(-1, 1))
write("BossRush/rush", .58, lambda t, d: .5 * math.sin(2 * math.pi * (90 + 520 * (t / d) ** 2) * t) + .1 * random.uniform(-1, 1))
write("BossLastGasp/last_gasp", .9, lambda t, d: .45 * math.sin(2 * math.pi * (62 + 20 * math.sin(t * 18)) * t) + .18 * math.sin(2 * math.pi * 124 * t))
write("BossSlamImpact/slam_impact", .6, lambda t, d: .48 * math.sin(2 * math.pi * (72 - 34 * t / d) * t) + .3 * random.uniform(-1, 1) * max(0, 1 - t * 5))
write("Hiccup/hic_a", .24, lambda t, d: .48 * math.sin(2 * math.pi * (185 + 260 * t / d) * t) + .16 * math.sin(2 * math.pi * 67 * t))
write("Hiccup/hic_b", .22, lambda t, d: .45 * math.sin(2 * math.pi * (210 + 310 * t / d) * t) + .14 * math.sin(2 * math.pi * 73 * t))
