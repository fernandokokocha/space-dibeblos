#!/bin/sh
set -eu

here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
atlas="$here/../../Art/Boss/NegativeDibeblos-Atlas.png"
output="$here/solbebid-eyes.png"

# Crop the straight-on stare from the first approved Solbebid pose, remove the
# dark visor, and retain the painted cyan eyes and their glow.
ffmpeg -loglevel error -y -i "$atlas" \
  -vf "crop=100:50:140:92,colorkey=0x171930:0.34:0.09,scale=256:112" \
  -frames:v 1 "$output"
