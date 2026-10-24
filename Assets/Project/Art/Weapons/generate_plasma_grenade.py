#!/usr/bin/env python3
"""Regenerate the Plasma Grenade projectile and blast sprites."""
import math
import struct
import zlib
from pathlib import Path

ROOT = Path(__file__).parent


def png(path, size, pixel):
    rows = bytearray()
    for y in range(size):
        rows.append(0)
        for x in range(size):
            rows.extend(pixel(x, y, size))
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xffffffff)
    data = b"\x89PNG\r\n\x1a\n"
    data += chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0))
    data += chunk(b"IDAT", zlib.compress(bytes(rows), 9)) + chunk(b"IEND", b"")
    path.write_bytes(data)


def grenade(x, y, n):
    dx, dy = x + .5 - n / 2, y + .5 - n / 2
    r = math.hypot(dx, dy)
    if r > n * .36:
        return (0, 0, 0, 0)
    edge = max(0, min(1, (n * .36 - r) / 2))
    glow = max(0, 1 - r / (n * .36))
    highlight = max(0, 1 - math.hypot(dx + n * .11, dy + n * .13) / (n * .15))
    return (int(35 + 40 * glow + 120 * highlight), int(80 + 150 * glow),
            int(105 + 145 * glow), int(255 * edge))


def blast(x, y, n):
    dx, dy = x + .5 - n / 2, y + .5 - n / 2
    r = math.hypot(dx, dy) / (n / 2)
    angle = math.atan2(dy, dx)
    ragged = .86 + .08 * math.sin(angle * 11) + .04 * math.sin(angle * 17)
    if r > ragged:
        return (0, 0, 0, 0)
    ring = max(0, 1 - abs(r - .55) / .18)
    core = max(0, 1 - r / .52)
    alpha = max(ring * .86, core * .72) * max(0, min(1, (ragged - r) * 18))
    return (int(60 + 195 * core), int(155 + 100 * ring), 255, int(255 * alpha))


png(ROOT / "Plasma Grenade.png", 64, grenade)
png(ROOT / "Plasma Blast.png", 128, blast)
