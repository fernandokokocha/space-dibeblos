#!/bin/sh
set -eu

# Re-generates the source sheet through the OpenAI Images API, then normalizes
# it to the dimensions used by the checked-in Unity sprite rectangles.
# Usage: OPENAI_API_KEY=... ./generate_meadow_props.sh

here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
prompt="$here/Meadow Props.prompt.txt"
output="$here/Meadow Props.png"
response=$(mktemp "${TMPDIR:-/tmp}/meadow-props.XXXXXX")
trap 'rm -f "$response"' EXIT

curl --fail --silent --show-error https://api.openai.com/v1/images/generations \
  -H "Authorization: Bearer $OPENAI_API_KEY" \
  -H "Content-Type: application/json" \
  -d "$(jq -n --rawfile prompt "$prompt" '{model:"gpt-image-2",prompt:$prompt,size:"1536x1024",background:"transparent",output_format:"png"}')" \
  > "$response"

jq -r '.data[0].b64_json' "$response" | base64 -D > "$output"
sips --resampleHeightWidth 793 1983 "$output" >/dev/null
echo "Wrote $output"
