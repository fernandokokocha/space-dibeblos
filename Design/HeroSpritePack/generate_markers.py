#!/usr/bin/env python3
"""Generate tiny, nearest-neighbour-friendly RGBA perk markers without dependencies."""

import os
import struct
import sys
import zlib


def save_png(path, pixels, size=16):
    raw = b"".join(
        b"\x00" + bytes(channel for pixel in pixels[y * size:(y + 1) * size] for channel in pixel)
        for y in range(size)
    )
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xffffffff)
    header = struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0)
    with open(path, "wb") as handle:
        handle.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))


def canvas():
    return [[0, 0, 0, 0] for _ in range(16 * 16)]


def paint(pixels, color, points):
    for x, y in points:
        if 0 <= x < 16 and 0 <= y < 16:
            pixels[y * 16 + x] = list(color)


def box(pixels, color, x0, y0, x1, y1):
    paint(pixels, color, ((x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)))


def duck():
    p = canvas(); ink=(55,38,28,255); yellow=(255,204,37,255); light=(255,230,87,255); orange=(242,112,24,255); white=(255,255,255,255)
    box(p, ink, 3, 7, 12, 12); box(p, yellow, 4, 7, 11, 11); box(p, light, 5, 7, 9, 9)
    box(p, ink, 8, 3, 12, 8); box(p, yellow, 9, 4, 11, 7); box(p, orange, 12, 6, 14, 7)
    paint(p, ink, [(10,5),(2,9),(3,12),(5,13),(10,13),(12,12)]); paint(p, white, [(10,5)])
    return p


def rosette():
    p=canvas(); ink=(42,36,54,255); red=(220,49,55,255); white=(250,244,229,255); blue=(43,91,166,255); gold=(255,204,57,255)
    paint(p, ink, [(x,y) for y in range(2,12) for x in range(2,14) if 2 <= (x-7.5)**2+(y-7)**2 <= 31])
    paint(p, red, [(x,y) for y in range(2,12) for x in range(2,14) if (x-7.5)**2+(y-7)**2 <= 25])
    paint(p, white, [(x,y) for y in range(3,11) for x in range(3,13) if (x-7.5)**2+(y-7)**2 <= 13])
    paint(p, blue, [(x,y) for y in range(4,10) for x in range(4,12) if (x-7.5)**2+(y-7)**2 <= 7])
    box(p, red, 4, 11, 6, 14); box(p, blue, 9, 11, 11, 14); paint(p, gold, [(7,6),(8,6),(7,7),(8,7)])
    return p


target = sys.argv[1]
os.makedirs(target, exist_ok=True)
save_png(os.path.join(target, "DeveloperDuck.png"), duck())
save_png(os.path.join(target, "PoliticianRosette.png"), rosette())
