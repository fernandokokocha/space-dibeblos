#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")" && pwd)"
FPS=9

mkdir -p "$ROOT/frames" "$ROOT/strips" "$ROOT/previews"

alpha_crop() {
  ffmpeg -hide_banner -loglevel info -loop 1 -i "$1" \
    -vf 'alphaextract,cropdetect=limit=1:round=2:reset=0' -frames:v 3 -f null - 2>&1 \
    | sed -n 's/.* crop=\([0-9:]*\).*/\1/p' | tail -1
}

for source in "$ROOT"/sources/*-atlas.png; do
  id="$(basename "$source" -atlas.png)"
  mob="${id%-?}"
  clean="$source"
  outdir="$ROOT/frames/$id"
  mkdir -p "$outdir"
  case "$mob" in
    brute) target_w=202; target_h=208; bottom=15 ;;
    swarmer) target_w=134; target_h=122; bottom=27 ;;
    spitter) target_w=164; target_h=148; bottom=23 ;;
    charger) target_w=180; target_h=136; bottom=25 ;;
  esac

  for i in 0 1 2 3 4 5; do
    col=$((i % 3)); row=$((i / 3)); raw="$outdir/raw-$((i+1)).png"
    ffmpeg -hide_banner -loglevel error -y -i "$clean" \
      -vf "crop=472:512:$((col*512+20)):$((row*512)),format=rgba" -frames:v 1 "$raw"
    crop="$(alpha_crop "$raw")"
    ffmpeg -hide_banner -loglevel error -y -i "$raw" \
      -vf "crop=${crop},scale=${target_w}:${target_h}:force_original_aspect_ratio=decrease:flags=lanczos,pad=256:256:(ow-iw)/2:256-ih-${bottom}:color=0x00000000,format=rgba" \
      -frames:v 1 "$outdir/frame-$((i+1)).png"
  done

  ffmpeg -hide_banner -loglevel error -y \
    -i "$outdir/frame-1.png" -i "$outdir/frame-2.png" -i "$outdir/frame-3.png" \
    -i "$outdir/frame-4.png" -i "$outdir/frame-5.png" -i "$outdir/frame-6.png" \
    -filter_complex '[0:v][1:v][2:v][3:v][4:v][5:v]hstack=inputs=6,format=rgba' \
    -frames:v 1 "$ROOT/strips/${id}-strip.png"

  ffmpeg -hide_banner -loglevel error -y -framerate "$FPS" -i "$outdir/frame-%d.png" \
    -filter_complex '[0:v]split[a][b];[a]palettegen=reserve_transparent=1:transparency_color=18183c[p];[b][p]paletteuse=alpha_threshold=64' \
    -loop 0 "$ROOT/previews/${id}.gif"

  args=(); duration=$((1000/FPS))
  for i in 1 2 3 4 5 6; do
    cwebp -quiet -lossless "$outdir/frame-${i}.png" -o "$outdir/frame-${i}.webp"
    args+=( -frame "$outdir/frame-${i}.webp" "+${duration}+0+0+1-b" )
  done
  webpmux "${args[@]}" -loop 0 -bgcolor 0,0,0,0 -o "$ROOT/previews/${id}.webp" >/dev/null
  rm "$outdir"/raw-*.png "$outdir"/*.webp
done

ffmpeg -hide_banner -loglevel error -y \
  -i "$ROOT/../../Assets/Project/Textures/mob1.png" \
  -i "$ROOT/frames/swarmer-a/frame-1.png" \
  -i "$ROOT/frames/spitter-a/frame-1.png" \
  -i "$ROOT/frames/charger-a/frame-1.png" \
  -i "$ROOT/frames/brute-a/frame-1.png" \
  -filter_complex "
    [0:v]scale=72:72:force_original_aspect_ratio=decrease:flags=neighbor,pad=220:300:(ow-iw)/2:245-ih:color=0x18183cff[p0];
    [1:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x18183cff[p1];
    [2:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x18183cff[p2];
    [3:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x18183cff[p3];
    [4:v]crop=220:256:18:0,pad=220:300:0:245-ih:color=0x18183cff[p4];
    [p0][p1][p2][p3][p4]hstack=inputs=5[out]" \
  -map '[out]' -frames:v 1 "$ROOT/scale-comparison.png"

echo "Generated 12 space-themed walk cycles, previews, and strips."
