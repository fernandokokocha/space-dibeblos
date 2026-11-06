#!/bin/sh
set -eu

# Rescales each figure in a 4x1 96 px row to one shared opaque height, centres it horizontally,
# and puts its feet on one baseline. This prevents rear and diagonal generations looking smaller.
#
#   ./normalize_druid_row.sh INPUT.png OUTPUT.png [FIGURE_HEIGHT]

INPUT=${1:?input row required}
OUTPUT=${2:?output row required}
HEIGHT=${3:-85}
PACK=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
BOTTOM_MARGIN=5
TOP=$((96 - HEIGHT - BOTTOM_MARGIN))

column=0
while [ "$column" -lt 4 ]; do
  cell="$WORK/cell-$column.png"
  frame="$WORK/frame-$column.png"
  ffmpeg -v error -y -i "$INPUT" -vf "crop=96:96:$((column * 96)):0" -frames:v 1 "$cell"
  bbox=$(ffmpeg -hide_banner -loglevel info -loop 1 -i "$cell" \
    -vf "alphaextract,bbox" -frames:v 1 -f null - 2>&1 | \
    sed -n 's/.* crop=\([0-9][0-9]*:[0-9][0-9]*:[0-9][0-9]*:[0-9][0-9]*\).*/\1/p' | head -1)
  test -n "$bbox" || { echo "could not find opaque bounds for frame $column" >&2; exit 1; }
  ffmpeg -v error -y -i "$cell" \
    -vf "crop=$bbox,scale=-2:$HEIGHT:flags=lanczos,pad=96:96:(ow-iw)/2:$TOP:color=0x00000000" \
    -frames:v 1 "$frame"
  column=$((column + 1))
done

ffmpeg -v error -y \
  -i "$WORK/frame-0.png" -i "$WORK/frame-1.png" -i "$WORK/frame-2.png" -i "$WORK/frame-3.png" \
  -filter_complex "xstack=inputs=4:layout=0_0|96_0|192_0|288_0:fill=0x00000000" \
  -frames:v 1 "$OUTPUT"

# Palette locking is intentionally separate so callers can use the approved static palette after
# Lanczos scaling introduces intermediate colours.
