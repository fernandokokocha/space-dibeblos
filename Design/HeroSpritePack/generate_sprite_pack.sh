#!/bin/sh
set -eu

ROOT=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
PACK="$ROOT/Design/HeroSpritePack"
ART="$ROOT/Assets/Project/Art/Heroes"
MARKERS="$ROOT/Assets/Project/Resources/HeroPerks"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

command -v ffmpeg >/dev/null 2>&1 || { echo "ffmpeg is required" >&2; exit 1; }
mkdir -p "$ART" "$MARKERS" "$PACK/previews"

make_sheet() {
  name=$1
  source=$2
  # The generated turnarounds are 1774x887: four equal visual columns.
  # view order is down, up, side, idle.
  set -- "idle:1331" "up:444" "down:0" "side:887"
  inputs=""
  index=0
  for spec do
    direction=${spec%%:*}
    x=${spec##*:}
    for pose in 0 1 2 3; do
      case $pose in
        0) px=12; py=3 ;;
        1) px=11; py=2 ;;
        2) px=12; py=3 ;;
        3) px=13; py=2 ;;
      esac
      frame="$WORK/${name}-${direction}-${pose}.png"
      ffmpeg -v error -y -i "$source" \
        -vf "crop=443:887:${x}:0,scale=24:44:flags=neighbor,pad=48:48:${px}:${py}:color=0x00000000" \
        -frames:v 1 "$frame"
      inputs="$inputs -i $frame"
      index=$((index + 1))
    done
  done

  # shellcheck disable=SC2086
  ffmpeg -v error -y $inputs -filter_complex \
    "xstack=inputs=16:layout=0_0|48_0|96_0|144_0|0_48|48_48|96_48|144_48|0_96|48_96|96_96|144_96|0_144|48_144|96_144|144_144:fill=0x00000000" \
    -frames:v 1 "$ART/$name.png"

  ffmpeg -v error -y -framerate 8 -i "$WORK/${name}-idle-%d.png" \
    -filter_complex "[0:v]scale=192:192:flags=neighbor,split[a][b];[a]palettegen=reserve_transparent=1[p];[b][p]paletteuse" \
    -loop 0 "$PACK/previews/$name-idle.gif"
  ffmpeg -v error -y -framerate 8 -i "$WORK/${name}-side-%d.png" \
    -filter_complex "[0:v]scale=192:192:flags=neighbor,split[a][b];[a]palettegen=reserve_transparent=1[p];[b][p]paletteuse" \
    -loop 0 "$PACK/previews/$name-side.gif"
}

make_sheet Developer "$PACK/sources/developer-turnaround.png"
make_sheet Politician "$PACK/sources/politician-turnaround.png"

python3 "$PACK/generate_markers.py" "$MARKERS"
ruby "$PACK/generate_unity_assets.rb"

cat > "$PACK/preview.html" <<'HTML'
<!doctype html><meta charset="utf-8"><title>Space Dibeblos — new heroes</title>
<style>
body{margin:0;background:#17202a;color:#f4f1de;font:18px system-ui;text-align:center}main{max-width:900px;margin:auto;padding:36px}
.heroes{display:flex;justify-content:center;gap:60px;flex-wrap:wrap}.card{background:#243447;border:3px solid #3f5873;border-radius:16px;padding:24px;min-width:270px}
.walks{display:flex;gap:12px;justify-content:center}.walks img{width:192px;height:192px;image-rendering:pixelated;background:#30485f;border-radius:12px}
.markers img{width:96px;height:96px;image-rendering:pixelated;margin:8px;background:#30485f;border-radius:50%}small{color:#b8c7d9}
</style><main><h1>The Developer &amp; the Politician</h1><p>Idle and side-walk previews at 4× game pixels</p><div class="heroes">
<section class="card"><h2>Developer</h2><div class="walks"><img src="previews/Developer-idle.gif"><img src="previews/Developer-side.gif"></div><p class="markers"><img src="../../Assets/Project/Resources/HeroPerks/DeveloperDuck.png"></p><small>Duck debugger included</small></section>
<section class="card"><h2>Politician</h2><div class="walks"><img src="previews/Politician-idle.gif"><img src="previews/Politician-side.gif"></div><p class="markers"><img src="../../Assets/Project/Resources/HeroPerks/PoliticianRosette.png"></p><small>Handshake loaded; promises optional</small></section>
</div></main>
HTML

