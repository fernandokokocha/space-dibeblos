#!/bin/sh
set -eu

ROOT=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
PACK="$ROOT/Design/HeroSpritePack"
ART="$ROOT/Assets/Project/Art/Heroes"
MARKERS="$ROOT/Assets/Project/Resources/HeroPerks"
PRESENTATION="$ROOT/Assets/Project/Textures/presentation_druid.png"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

command -v ffmpeg >/dev/null 2>&1 || { echo "ffmpeg is required" >&2; exit 1; }
mkdir -p "$ART" "$MARKERS" "$PACK/previews"

make_sheet() {
  name=$1
  source=$2
  diagonals=$3
  slug=$(printf '%s' "$name" | tr '[:upper:]' '[:lower:]')
  mkdir -p "$WORK/aligned"
  ruby "$PACK/align_frames.rb" "$source" "$WORK/aligned" "$name"
  ruby "$PACK/align_frames.rb" "$diagonals" "$WORK/aligned" "$name" --size-of "$source" up-right down-right
  inputs=""
  for direction in idle up up-right down down-right side; do
    candidate="$PACK/candidates/$slug-$direction-candidate.png"
    for column in 0 1 2 3; do
      frame="$WORK/${name}-${direction}-${column}.png"
      if [ "$direction" != idle ] && [ -f "$candidate" ]; then
        ffmpeg -v error -y -i "$candidate" \
          -vf "crop=96:96:$((column * 96)):0" -frames:v 1 "$frame"
      else
        ffmpeg -v error -y -i "$WORK/aligned/${name}-${direction}-${column}.png" \
          -vf "scale=96:96:flags=lanczos" -frames:v 1 "$frame"
      fi
      inputs="$inputs -i $frame"
    done
  done

  # shellcheck disable=SC2086
  ffmpeg -v error -y $inputs -filter_complex \
    "xstack=inputs=24:layout=0_0|96_0|192_0|288_0|0_96|96_96|192_96|288_96|0_192|96_192|192_192|288_192|0_288|96_288|192_288|288_288|0_384|96_384|192_384|288_384|0_480|96_480|192_480|288_480:fill=0x00000000" \
    -frames:v 1 "$ART/$name.png"

  for direction in idle up up-right down down-right side; do
    ffmpeg -v error -y -framerate 8 -i "$WORK/${name}-${direction}-%d.png" \
      -vf "scale=192:192:flags=lanczos" -f apng -plays 0 \
      "$PACK/previews/$name-$direction.png"
  done
}

make_candidate_sheet() {
  name=$1
  idle=$2
  slug=$(printf '%s' "$name" | tr '[:upper:]' '[:lower:]')
  inputs=""
  for direction in idle up up-right down down-right side; do
    candidate="$PACK/candidates/$slug-$direction-candidate.png"
    for column in 0 1 2 3; do
      frame="$WORK/${name}-${direction}-${column}.png"
      if [ "$direction" = idle ]; then
        cp "$idle" "$frame"
      else
        ffmpeg -v error -y -i "$candidate" \
          -vf "crop=96:96:$((column * 96)):0" -frames:v 1 "$frame"
      fi
      inputs="$inputs -i $frame"
    done
  done

  # shellcheck disable=SC2086
  ffmpeg -v error -y $inputs -filter_complex \
    "xstack=inputs=24:layout=0_0|96_0|192_0|288_0|0_96|96_96|192_96|288_96|0_192|96_192|192_192|288_192|0_288|96_288|192_288|288_288|0_384|96_384|192_384|288_384|0_480|96_480|192_480|288_480:fill=0x00000000" \
    -frames:v 1 "$ART/$name.png"

  for direction in idle up up-right down down-right side; do
    ffmpeg -v error -y -framerate 8 -i "$WORK/${name}-${direction}-%d.png" \
      -vf "scale=192:192:flags=lanczos" -f apng -plays 0 \
      "$PACK/previews/$name-$direction.png"
  done
}

make_marker() {
  source=$1
  output=$2
  ffmpeg -v error -y -i "$source" \
    -vf "scale=88:88:force_original_aspect_ratio=decrease:flags=lanczos,pad=96:96:(ow-iw)/2:(oh-ih)/2:color=0x00000000" \
    -frames:v 1 "$output"
}

make_sheet Developer "$PACK/sources/developer-turnaround.png" "$PACK/sources/developer-diagonals.png"
make_sheet Politician "$PACK/sources/politician-turnaround.png" "$PACK/sources/politician-diagonals.png"
make_candidate_sheet Druid "$PACK/candidates/druid-concept-a-cassock-sandals-round4-96.png"
cp "$PACK/candidates/druid-concept-a-cassock-sandals-round4-96.png" "$PRESENTATION"

make_marker "$PACK/sources/developer-duck.png" "$MARKERS/DeveloperDuck.png"
make_marker "$PACK/sources/politician-rosette.png" "$MARKERS/PoliticianRosette.png"
ruby "$PACK/generate_unity_assets.rb"

cat > "$PACK/preview.html" <<'HTML'
<!doctype html><meta charset="utf-8"><title>Space Dibeblos — new heroes</title>
<style>
body{margin:0;background:#17202a;color:#f4f1de;font:18px system-ui;text-align:center}main{max-width:900px;margin:auto;padding:36px}
.heroes{display:flex;justify-content:center;gap:60px;flex-wrap:wrap}.card{background:#243447;border:3px solid #3f5873;border-radius:16px;padding:24px;min-width:270px}
.walks{display:grid;grid-template-columns:repeat(2,192px);gap:12px;justify-content:center}.walks figure{margin:0}.walks img{display:block;width:192px;height:192px;background:#30485f;border-radius:12px}.walks figcaption{padding-top:5px;color:#b8c7d9;font-size:14px}
.markers img{width:96px;height:96px;margin:8px;background:#30485f;border-radius:50%}small{color:#b8c7d9}
</style><main><h1>The Developer, Politician &amp; Druid</h1><p><a href="walk-review.html" style="color:#ffd75a">Review the Druid in all eight directions with arrow keys</a></p><p>Idle and five source walk rows at 2× game pixels; mirrored rows make the other three directions.</p><div class="heroes">
<section class="card"><h2>Developer</h2><div class="walks"><figure><img src="previews/Developer-idle.png"><figcaption>Idle</figcaption></figure><figure><img src="previews/Developer-up.png"><figcaption>Walk up</figcaption></figure><figure><img src="previews/Developer-up-right.png"><figcaption>Walk up-right</figcaption></figure><figure><img src="previews/Developer-down.png"><figcaption>Walk down</figcaption></figure><figure><img src="previews/Developer-down-right.png"><figcaption>Walk down-right</figcaption></figure><figure><img src="previews/Developer-side.png"><figcaption>Walk right</figcaption></figure></div><p class="markers"><img src="../../Assets/Project/Resources/HeroPerks/DeveloperDuck.png"></p><small>Duck debugger included</small></section>
<section class="card"><h2>Politician</h2><div class="walks"><figure><img src="previews/Politician-idle.png"><figcaption>Idle</figcaption></figure><figure><img src="previews/Politician-up.png"><figcaption>Walk up</figcaption></figure><figure><img src="previews/Politician-up-right.png"><figcaption>Walk up-right</figcaption></figure><figure><img src="previews/Politician-down.png"><figcaption>Walk down</figcaption></figure><figure><img src="previews/Politician-down-right.png"><figcaption>Walk down-right</figcaption></figure><figure><img src="previews/Politician-side.png"><figcaption>Walk right</figcaption></figure></div><p class="markers"><img src="../../Assets/Project/Resources/HeroPerks/PoliticianRosette.png"></p><small>Handshake loaded; promises optional</small></section>
<section class="card"><h2>Druid</h2><div class="walks"><figure><img src="previews/Druid-idle.png"><figcaption>Idle</figcaption></figure><figure><img src="previews/Druid-up.png"><figcaption>Walk up</figcaption></figure><figure><img src="previews/Druid-up-right.png"><figcaption>Walk up-right</figcaption></figure><figure><img src="previews/Druid-down.png"><figcaption>Walk down</figcaption></figure><figure><img src="previews/Druid-down-right.png"><figcaption>Walk down-right</figcaption></figure><figure><img src="previews/Druid-side.png"><figcaption>Walk right</figcaption></figure></div><small>Roots packed; sandals strapped</small></section>
</div></main>
HTML
