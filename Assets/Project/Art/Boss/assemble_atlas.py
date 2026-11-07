#!/usr/bin/env python3
"""Replace row one of the approved boss atlas with a four-frame stride strip."""

import sys
from pathlib import Path

from PIL import Image


if len(sys.argv) != 4:
    raise SystemExit("usage: assemble_atlas.py BASE_POSES MOVE_STRIP OUTPUT")

base_path, move_path, output_path = map(Path, sys.argv[1:])
atlas = Image.open(base_path).convert("RGBA").resize((1280, 1280), Image.Resampling.LANCZOS)
move = Image.open(move_path).convert("RGBA")

# Replace only row one; the remaining twelve approved poses come straight from the base atlas.
atlas.paste((0, 0, 0, 0), (0, 0, 1280, 320))
source_cell_width = move.width // 4
crop_top = round(move.height * 0.07)
crop_bottom = round(move.height * 0.90)

for frame in range(4):
    source_frame = frame
    source = move.crop((
        source_frame * source_cell_width,
        crop_top,
        (source_frame + 1) * source_cell_width,
        crop_bottom,
    ))
    scale = min(304 / source.width, 320 / source.height)
    size = (round(source.width * scale), round(source.height * scale))
    source = source.resize(size, Image.Resampling.LANCZOS)
    x = frame * 320 + (320 - source.width) // 2
    atlas.alpha_composite(source, (x, 0))

atlas.save(output_path, optimize=True)
