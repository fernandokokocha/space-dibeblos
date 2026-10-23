# Mob readability preview

Open `viewer.html` directly in a browser. It uses the actual meadow colors, meadow prop sheet,
and current game sprites. The applied lineup is Blob A, Charger C, Rogue in its original colours (O), and B for the other three mobs.
Click any candidate to replace that mob throughout the crowded preview at the bottom.

The scale is shared across every comparison and the crowded 16:9 mock screen. A, B, and C change
palette only: all three keep the selected in-game size for that mob. Living mobs use the selected
slim bright-red bar tucked against the visible art. Dibeblos remains
at the unchanged main-branch 3.6 × 3.0 world-unit size as a fixed comparison in the crowd.

Edit `palettes.json`, then regenerate the browser data with:

```sh
python3 Design/MobReadability/generate_preview.py
```
