# Mob readability preview

Open `viewer.html` directly in a browser. It uses the actual meadow colors, meadow prop sheet,
and current game sprites. Option B is applied in the game; A and C are swap candidates. Click any
candidate to replace that mob throughout the crowded preview at the bottom.

The scale is shared across every comparison and the crowded 16:9 mock screen. Full-health mobs
have no bar; damaged mobs use the selected slim bright-red bar. Dibeblos appears at his authored
3.6 × 3.0 world-unit size as a fixed comparison in the crowd. Mob candidates are enlarged by
1 / 0.7 (about 43%) from the first pass, the equivalent relationship to shrinking Dibeblos 30%.

Edit `palettes.json`, then regenerate the browser data with:

```sh
python3 Design/MobReadability/generate_preview.py
```
