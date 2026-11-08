# Space Dibeblos — notes for agents

A 2D survivor-like in Unity **2022.3.27f1**: pick a hero in the Menu scene, survive ten minutes of
mobs in the Game scene, level up with perks, fight the boss at 10:00, spend currency on upgrades
between runs.

## What kind of game this is

It borrows the survivor-like loop on purpose: waves, gems, level-up perks, a boss, meta upgrades.
Use what those games have learned about pacing, readability and fairness.

But it is not trying to be another one of them. It is the user's own game, made for them and maybe
a few friends: goofy, personal, a little odd. It has no market to compete in and no genre template
to match. That identity matters more than polish or convention.

- When "what survivor games usually do" and the game's own character pull apart, keep the character.
- Keep the jokes, names and silly heroes. Don't make them generic, serious or "professional".
- New art, sound and text should feel like this game, not like a stock asset pack.
- When a card leaves the tone open, choose the funnier option, and list it as an assumption.

## Layout

- `Assets/Project/Code/` — all game code (`SpaceDibeblos.Game` assembly): `Game/` for the run,
  `Menu/` for hero picking, upgrades and history.
- `Assets/Project/Scenes/` — `Menu` (first in the build) and `Game`.
- `Assets/Tests/Editor/` — EditMode tests (`SpaceDibeblos.EditModeTests`).
- `Design/BalanceCalc/` — balance calculator: expected damage per weapon over a run, worked out
  from the game's own assets. Its README explains the model and keeps past findings.
- Everything else under `Assets/` is third-party asset packs. Don't edit them; their demo scenes
  and scripts are not part of the game.

## Commands

Run from the project root. Unity can't run while another instance has this folder open.

    UNITY=/Applications/Unity/Hub/Editor/2022.3.27f1/Unity.app/Contents/MacOS/Unity

    # tests (exit code 0 = green); results in Library/editmode-results.xml
    "$UNITY" -batchmode -nographics -projectPath "$PWD" -runTests -testPlatform EditMode \
      -testResults "$PWD/Library/editmode-results.xml" -logFile "$PWD/Library/editmode.log"

    # macOS build, for the playtest
    "$UNITY" -batchmode -quit -nographics -projectPath "$PWD" \
      -buildOSXUniversalPlayer "$PWD/Builds/SpaceDibeblos.app" -logFile "$PWD/Builds/build.log"

A failed build: look in the log for `error CS`, `Compilation failed` and the first `Exception`.

## Working on a card

- Write an EditMode test first wherever the logic can be tested without a scene, then make it pass.
- Finish with a green test run. No build: the playtest is the user's, in the editor, which the
  card's report opens on the worktree.
- An agent's sandbox can't start Unity. Never launch it there yourself: ask for the tests the way
  the dispatcher's rules say, and they run outside the sandbox.
- In the report's "how to check", list what to try in the playtest: concrete actions and what
  should happen, in the order to try them.
- Don't commit, publish or upload anything; the dispatcher commits and the user publishes.
- UI text is never cropped: no ellipsis, truncation, mid-word wrapping or auto-shrinking. The layout
  grows to fit the text, never the other way round. A card that builds or changes a screen adds an
  EditMode test that fills it with the longest real content and asserts that no TMP text overflows or
  truncates.
- Unity edits scenes, prefabs and `.meta` files as text. Keep each `.meta` next to its asset and
  never change an existing GUID.
- Keep generators (scripts, sfxr definitions) next to the art and sound they produce, so the
  result can be regenerated.
- A card that changes weapon, perk, mob or wave numbers: run `ruby Design/BalanceCalc/calc.rb`
  before and after, and put the comparison in the report. A new weapon goes into its
  `weapons.rb`; changed perk values go into `calc.rb` too, since it doesn't read them from the game.
