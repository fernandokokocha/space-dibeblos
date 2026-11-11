# Release polish — last fixes before the release (agreed 2026-11-10)

The user's notes from playing the build after the perk rework and the calibration run. Every card
in `cards/` starts by reading this file.

## Two halves

- **Cards** (`cards/`): fixes, the new weapon, and the windows.
- **One live session** with the user, `window-style-session.md`: it set the window style that the
  window cards and the shrine banners are built with, and wrote "The window style" below.

## Order

| track | cards | can start |
|---|---|---|
| weapons | Dog just fetches · Bazooka | now, in parallel |
| fixes | Honest special level-up · Menu clicks · Shrine guard touch · One blast · Gentler second guard | now, in parallel |
| chest | Chest shows the unlock | now; if Bazooka is merged first, the chest shows it like any other weapon |
| windows | Stats window · Shrine banners | now, in parallel (the session already did Hero pick and the small windows) |

Dog just fetches and Bazooka both change weapon numbers and the balance calculator. Whichever is
built second starts from the other's merged code and runs the calculator again.

One blast and Shrine guard touch both decide what moves a shrine guard: it never moves, from
anything. Whichever is built second keeps the other's test green.

Menu clicks and the window cards both touch menu buttons. Whichever is built second keeps every
button clicking.

## The window style

Set with the user in the window style session (2026-11-10 and 11). Windows look like the main
menu's buttons: mostly white, hairline edges, regular weight, pastel only as an accent. Every window
was rebuilt on the blocks in that session and approved one by one: Settings, History, Run summary,
Catalog, Stats (TAB), Hero pick, the chest and level-up.

**The rule: a window uses only the building blocks.** It defines no colours, fonts, font sizes or
weights of its own. When a window needs something the blocks don't have, change or add a block in
`UiBlocks.cs`, so that every window gets it. `WindowStyleTests` enforces this for every file in
`OnTheBlocks`; a new window goes on that list.

### The palette (`UiPalette`)

| name | colour | for |
|---|---|---|
| Paper | #F5F5F5 | windows, buttons, rows |
| Card | white | cards and sections inside a window |
| Ink | #323232 | all text and every edge |
| Yellow | #FFE887 | headers, the main button, picked things |
| Pink | #F0A6C3 | close buttons, spending currency |
| Shade | black at 78% | the menu column, and the game dimmed behind a window |
| Win · Lose | green · red | run results in History |
| Unknown | grey | locked and not-yet-met things |
| Hero · Weapon · Item | cyan · orange · purple | Hero pick's three columns: header, picked card, footer chip |
| Special | gold | special perks, the special level-up header |
| School · PaleSchool · Perk | from `PerkSchoolVisuals` | a school's colour; paler for a hero's banned school; a perk's own shade |

The font is LiberationSans SDF, regular (never bold), in sentence case (no capitals for emphasis):
18 for text, 20 for titles, 12 for dense text (Hero pick's cards, perk rarity). Align text with
`Left`, `Right` or `Center`, never `Midline…`: midline centres on the letters' ink, so a title with
a "p" or "g" sits higher than one without.

### The blocks (`UiBlocks`, in `Assets/Project/Code/UiBlocks.cs`)

| block | what it is |
|---|---|
| Overlay | full-screen holder for a window; dimmed with Shade over the game, clear in the menu |
| Window | Paper panel with a hairline edge; stacks its children top to bottom |
| Header | Yellow bar, 40 tall, title on the left, optional Pink × (28) on the right; repaint it for another colour |
| Body | the window's content area: 16 padding, 8 between children |
| List | a scrolling list of rows with a thin scrollbar that hides when everything fits |
| Section | a white card with a title, for a group of rows in a long window |
| Row | a label on the left (wraps), optionally a value on the right (never wraps) |
| Column · Cell | a plain vertical stack · a filled, edged horizontal box (chips, perk cells) |
| Title · Label | text at 20 · text at any block size; never auto-sized or cropped |
| Picture | a sprite at a fixed square size, aspect kept |
| Tabs · Pick | a row of buttons · marks one Yellow and the rest Paper |
| Button | the main menu button exactly: 42 tall, Paper face, 1.5-unit lighter strip on top, hairline edge, text 18; any palette colour as fill (`Fill` changes it later) |
| KeepFillWhenDisabled | for buttons whose fill already says they're off (locked cards, unaffordable "+1") |
| Banner | a coloured bar with a centred title, for the shrine banners |
| Paint · Hairline | fill and edge an existing object · edge only |

The button was measured from the main menu's buttons pixel for pixel; don't change it without
changing those too.

Pictures that come from prefabs are generated into Resources so windows can show them outside the
editor: `MobPortraits` (Space Dibeblos → Rebuild mob portraits) and `WeaponPictures` (→ Rebuild
weapon pictures, a weapon's projectile). A test fails when one is out of date with its prefabs.

### Where windows sit

Every window uses the 800×600 reference resolution, matched on height. Menu windows are centred on
the screen (`MenuWindowFrame`): Settings 420×280; History, Run summary and Catalog 620×460. On 16:9
they clear the menu column; on 4:3 they cover part of the menu buttons while open. The user chose
this. Stats is 620×540, the chest 420×300 and level-up 700×500, all centred over the dimmed game.
Hero pick fills a 1034×568 area aimed at 16:9; on 4:3 it's wider than the screen, as it was before.

### The preview scene

`Assets/Project/Scenes/WindowPreview.unity` (editor only, not in the build) lays out every window
side by side on 16:9 screens, filled with the longest real content: two Hero picks (everything
unlocked, a fresh save), both chest windows and all three level-ups (normal, special, shrine). It
rebuilds on every recompile, without Play, so a change to a block shows on every window at once. It
replaces the HTML mockups: cards check their windows against it. Lists are grown to show all their
rows, since the preview can't scroll.

- To look: open the scene, go to the **Scene** view, turn on **2D**, double-click **Preview board**
  in the Hierarchy. (The Game view zooms oddly on this board.)
- A new window is added to `WindowPreview.Windows`, with the longest real content.

## Known and left alone

The Menu scene in the editor shows the old layout (three buttons, old positions): `MenuLayout`
rebuilds it in code when the game starts. The user decided it doesn't matter.

## Conventions

The conventions in `Design/Rebalance/README.md` ("Conventions for every card") still hold. For
windows, "The window style" above replaces the mockups in `Design/UIRedesign/README.md`; its look
rules (sharp edges, pastel, high contrast) still hold.
