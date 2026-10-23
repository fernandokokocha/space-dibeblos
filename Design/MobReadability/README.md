# Mob readability preview

Open `viewer.html` directly in a browser. It uses the actual meadow colors, meadow prop sheet,
and current game sprites. Option B is applied in the game; A and C are swap candidates.

The scale is shared across every comparison and the crowded 16:9 mock screen. Full-health mobs
have no bar; damaged mobs use the selected slim mint bar.

Edit `palettes.json`, then regenerate the browser data with:

```sh
python3 Design/MobReadability/generate_preview.py
```
