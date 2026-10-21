#!/usr/bin/env bash
set -euo pipefail

# Regenerates the six-frame strips and review previews from the generated source art.
# Requires ffmpeg 6+ with PNG, GIF and WebP support.

ROOT="$(cd "$(dirname "$0")" && pwd)"
FRAME_SIZE=256
FPS=8

mkdir -p "$ROOT/frames" "$ROOT/strips" "$ROOT/previews"

alpha_crop() {
  local input="$1"
  ffmpeg -hide_banner -loglevel info -loop 1 -i "$input" \
    -vf 'alphaextract,cropdetect=limit=1:round=2:reset=0' \
    -frames:v 3 -f null - 2>&1 \
    | sed -n 's/.* crop=\([0-9:]*\).*/\1/p' | tail -1
}

make_frame() {
  local input="$1" output="$2" crop="$3" width="$4" height="$5" x="$6" bottom="$7" angle="$8"
  ffmpeg -hide_banner -loglevel error -y -i "$input" \
    -vf "crop=${crop},colorkey=0x000000:0.12:0.05,scale=${width}:${height}:flags=lanczos,rotate=${angle}*PI/180:ow=rotw(${angle}*PI/180):oh=roth(${angle}*PI/180):c=none,pad=${FRAME_SIZE}:${FRAME_SIZE}:(ow-iw)/2+${x}:${FRAME_SIZE}-ih-${bottom}:color=0x00000000,format=rgba" \
    -frames:v 1 "$output"
}

build_option() {
  local mob="$1" option="$2"
  local input="$ROOT/sources/${mob}-${option}.png"
  local outdir="$ROOT/frames/${mob}-${option}"
  local crop
  crop="$(alpha_crop "$input")"
  mkdir -p "$outdir"

  local widths heights xs bottoms angles
  case "$mob" in
    brute)
      widths=(184 190 194 190 184 180); heights=(204 198 192 198 204 208)
      xs=(0 -1 0 1 0 0); bottoms=(16 14 12 14 16 18); angles=(0 -1 0 1 0 -1)
      ;;
    swarmer)
      widths=(126 132 126 132 126 130); heights=(116 108 116 108 116 112)
      xs=(-5 2 6 -2 -6 2); bottoms=(24 19 24 19 24 21); angles=(-3 2 3 -2 -3 1)
      ;;
    spitter)
      widths=(154 158 162 168 162 158); heights=(142 138 134 130 134 138)
      xs=(0 0 1 3 1 0); bottoms=(22 21 20 19 20 21); angles=(0 0 -1 -2 -1 0)
      ;;
    charger)
      widths=(174 178 184 190 184 178); heights=(132 130 126 122 126 130)
      xs=(-5 -2 3 8 3 -2); bottoms=(26 24 22 20 22 24); angles=(1 0 -2 -4 -2 0)
      ;;
  esac

  for i in 0 1 2 3 4 5; do
    make_frame "$input" "$outdir/frame-$((i + 1)).png" "$crop" \
      "${widths[$i]}" "${heights[$i]}" "${xs[$i]}" "${bottoms[$i]}" "${angles[$i]}"
  done

  ffmpeg -hide_banner -loglevel error -y \
    -i "$outdir/frame-1.png" -i "$outdir/frame-2.png" -i "$outdir/frame-3.png" \
    -i "$outdir/frame-4.png" -i "$outdir/frame-5.png" -i "$outdir/frame-6.png" \
    -filter_complex '[0:v][1:v][2:v][3:v][4:v][5:v]hstack=inputs=6,format=rgba' \
    -frames:v 1 "$ROOT/strips/${mob}-${option}-strip.png"

  ffmpeg -hide_banner -loglevel error -y -framerate "$FPS" -i "$outdir/frame-%d.png" \
    -filter_complex '[0:v]split[a][b];[a]palettegen=reserve_transparent=1:transparency_color=ffffff[p];[b][p]paletteuse=alpha_threshold=64' \
    -loop 0 "$ROOT/previews/${mob}-${option}.gif"

  local webp_args=()
  local duration=$((1000 / FPS))
  for i in 1 2 3 4 5 6; do
    cwebp -quiet -lossless "$outdir/frame-${i}.png" -o "$outdir/frame-${i}.webp"
    webp_args+=( -frame "$outdir/frame-${i}.webp" "+${duration}+0+0+1-b" )
  done
  webpmux "${webp_args[@]}" -loop 0 -bgcolor 0,0,0,0 \
    -o "$ROOT/previews/${mob}-${option}.webp" >/dev/null
  rm "$outdir"/*.webp
}

for mob in brute swarmer spitter charger; do
  for option in a b c; do
    build_option "$mob" "$option"
  done
done

ffmpeg -hide_banner -loglevel error -y \
  -i "$ROOT/../../Assets/Project/Textures/mob1.png" \
  -i "$ROOT/frames/swarmer-a/frame-1.png" \
  -i "$ROOT/frames/spitter-a/frame-1.png" \
  -i "$ROOT/frames/charger-a/frame-1.png" \
  -i "$ROOT/frames/brute-a/frame-1.png" \
  -filter_complex "
    [0:v]scale=72:72:force_original_aspect_ratio=decrease:flags=neighbor,pad=220:300:(ow-iw)/2:245-ih:color=0x21243aff[p0];
    [1:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x21243aff[p1];
    [2:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x21243aff[p2];
    [3:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x21243aff[p3];
    [4:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x21243aff[p4];
    [p0][p1][p2][p3][p4]hstack=inputs=5[out]" \
  -map '[out]' -frames:v 1 "$ROOT/scale-comparison.png"

echo "Generated 12 strips, 12 GIFs, 12 WebPs, 72 frames, and the scale comparison."
