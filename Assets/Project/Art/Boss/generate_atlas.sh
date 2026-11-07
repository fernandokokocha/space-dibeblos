#!/bin/sh
set -eu

here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
python_with_pillow="${PYTHON_WITH_PIL:-python3}"
"$python_with_pillow" "$here/assemble_atlas.py" \
  "$here/source/NegativeDibeblos-Poses-Source.png" \
  "$here/source/NegativeDibeblos-Move-Source.png" \
  "$here/NegativeDibeblos-Atlas.png"
