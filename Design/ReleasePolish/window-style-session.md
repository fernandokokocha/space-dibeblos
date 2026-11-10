# The window style: a live session with the user

A prompt for an interactive session, not a card. Read `Design/ReleasePolish/README.md` first.

## The problem

The windows look nothing like the main menu. The menu's buttons were made by hand in the scene:
white, sharp, pastel, high contrast, with the game's font. Every other window (hero pick, history,
settings, run stats, run summary, catalog, chest, level-up) is built in code by a different agent,
each with its own copied palette. There are three different "Paper" whites, two yellows and two
dark backgrounds. The HTML mockups in `Design/UIRedesign/mockups/` made it worse: a look invented in a
browser, then re-invented in Unity.

The user likes the windows' structure but wants them in the menu's style: pastel colours, sharp
borders, lots of white in buttons, that font.

## What this session makes

1. **One set of UI building blocks in code**: window, header, button, label, row, banner. One
   palette and one font, taken from the main menu buttons. A test fails when a window defines its
   own colours or fonts.
2. **A preview scene for the editor** that shows every window side by side, filled with the
   longest real content. Changing a building block changes every window at once. It replaces the
   HTML mockups; later cards check against it.
3. **The Settings window, rebuilt on the building blocks**, as the sample.

## How it runs

- Start from the main menu buttons: measure their colours, border, font and spacing, and build the
  button block to match them exactly. Show the user a side-by-side.
- Then iterate with the user, live in Unity, on the Settings window until the user says "that's my
  way". Small steps; the user looks after each.
- Write the result into `Design/ReleasePolish/README.md`, section "The window style": the palette,
  the blocks, where the preview scene is, and the rule that windows use only the blocks. It replaces
  the mockups section of `Design/UIRedesign/README.md` for windows; mark that section as replaced.
- Don't move the other windows onto the blocks here: the window cards do that.
