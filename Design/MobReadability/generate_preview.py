#!/usr/bin/env python3
"""Regenerate the browser-friendly palette data used by viewer.html."""

import json
from pathlib import Path

HERE = Path(__file__).resolve().parent
data = json.loads((HERE / "palettes.json").read_text(encoding="utf-8"))
(HERE / "palette-data.js").write_text(
    "window.MOB_READABILITY = " + json.dumps(data, separators=(",", ":")) + ";\n",
    encoding="utf-8",
)
print("Wrote", HERE / "palette-data.js")
