#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "$0")/.." && pwd)"
destination="$repo_root/Design/Telemetry/runs"
mkdir -p "$destination"

ssh -p 10163 root@izabela163.mikrus.xyz \
  "tar -C /dibeblos-hq -cf - ." | tar -C "$destination" -xf -

echo "Runs downloaded to $destination"
