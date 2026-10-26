# Druid signature: Hay fever

Context: `Design/Rebalance/README.md` — read it first, especially the sections named below and "Conventions for every card". Numbers here are starting values; put every one in `calibration.json`.
Sections: "4. Heroes".

## Why

The Druid holds the crowd while time does the killing.

## Build

- Every mob on the map, boss included, loses 0.05 HP/s; each further pick adds 0.05 HP/s.
- A light pollen haze over the screen.
- If off-screen pollen kills waste too many gems in the playtest, switch it to stop at 1 HP (`perks.hayFeverCanKill`).
- Offered only to the Druid (signature slot / Control if present; otherwise the hero's normal pool).


## Telemetry and run summary

Hay fever damage uses its own damage source; record kills by pollen and their gems lost (dropped, never picked up).

## Tests

- Damage per second over all mobs; the can-kill switch.

## How to check (playtest)

1. Druid, take Hay fever: Blobs die on their own after ~20 s.
2. Check gems far off-screen: note how many you lose.


## Not in this card

Other signatures.
