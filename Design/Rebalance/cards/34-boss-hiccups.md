# Boss event: Hiccups

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "6. Boss".

## Why

Survivor players never stop moving; for a few seconds, Solbebid takes that away.

## Build

- Solbebid gives the player the hiccups. A 1 s warning first (Solbebid pulls a "hic" face), then for 10 s: move 1 s, stuck 1 s, in a fixed rhythm (5 stops).
- Only movement stops. Shooting goes on, and a dash (the Virus's, the Swift Shrine's) works while stuck.
- Clear signals: a "HIC!" bubble over the hero and a hiccup sound on every stop, a tint on the hero while stuck, and a short bar showing how long the hiccups last. Art and sound in the game's own style; keep any generator (sfxr definition) next to them.
- Joins the boss's event pool (card 33). If card 33 isn't built yet, trigger it at 50% boss HP so it can be playtested.


## Telemetry and run summary

Hiccups is recorded as one of the boss events. Also record the hits the player took while stuck, and the dashes used while stuck.

## Tests

- The rhythm: moving and stuck windows at the right times, ending after 10 s.
- Movement input is ignored while stuck; shooting and dash are not.

## How to check (playtest)

1. During the boss, hiccups start: the warning comes first, and at every moment you can tell whether you're stuck.
2. You keep shooting while stuck.
3. With the Virus, dash while stuck: you get out.
4. After about 10 s it's over and you move normally.


## Not in this card

Other boss events.
