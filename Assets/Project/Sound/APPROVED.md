# Approved sounds

Runtime copies of the reviewed clips live in `Assets/Project/Resources/Sounds/Approved`, one
folder per sound event. The original current sounds and every audition candidate remain in their
original locations so the candidate dashboard keeps working.

The runtime copies are leveled toward a -10 dB average target with a -1.5 dB peak limiter, then
played at a consistent 0.75 AudioSource volume. This puts effects a little above the loudest
background music while keeping sharp transient sounds from clipping. Run
`python3 normalize_approved.py` from this folder to rebuild them from the originals.

| Event | Approved clips |
| --- | --- |
| XP pickup | Casual Gem, Gem Bloop, Star Tinkle, Tiny Cash Register |
| Upgrade pickup | powerUp.wav |
| Enemy death | Deflated Goon, Pixel Puff, Sad Robot, Squashed Pickle |
| Player hurt | Cardboard Thwack, Laser Smack, Tin Pan Bonk, Error Crunch |
| Dodge | Nope! |
| Level up | all four Barcelona variants |
| Menu click | click.wav |
| Welder & Virus attack | shoot.wav |
| Dibeblos attack | Blue Comet |
| Druid attack | Dog Bark |
| Boss attack | Cosmic Gong |
