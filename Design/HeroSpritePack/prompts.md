# Hero source prompts

The final source sheets and marker images were generated with the built-in OpenAI image generator
on 2026-10-29. The first turnarounds established the characters; the final prompts below used
those as identity references and used Dibeblos plus the smooth cartoon mobs as style references.
`generate_sprite_pack.sh` fits every drawing into an equal cell without inventing animation by
moving a static image.

## Developer animation sheet

Style-transfer the established messy-haired, square-glasses Developer in a teal hoodie, dark
trousers and sneakers, holding a charcoal laptop with a tiny yellow rubber duck clipped to the
hoodie. Draw a clean, non-pixel-art 4x4 animation sheet in the smooth hand-drawn style of
Dibeblos and the mobs: strong dark ink, rounded compact proportions, clean curves and simple cel
shading. Row 1 is four idle drawings. Rows 2 and 3 are proper up and down walks. Row 4 is a proper
right-facing side walk. Each walk uses left-contact, passing, right-contact and passing poses,
with changing legs, counter-swinging free arm, heel lift and prop movement. Exactly sixteen
consistent figures on a transparent background, no labels, grid, ground, shadows or watermark.

## Politician animation sheet

Style-transfer the established blond, huge-grinning Politician in a navy suit, pale shirt,
absurdly oversized red tie and red-white-blue rosette, with one handshake-ready arm extended.
Use the same smooth hand-drawn style and 4x4 layout as the Developer. The walks use real contact
and passing poses, alternating legs, arm swing, body lean, handshake-hand bob and tie swing.
Exactly sixteen consistent figures on a transparent background, no labels, grid, ground,
podium, shadows or watermark.

## Diagonal companion sheets

The original turnaround for each hero was supplied as the identity and style reference. For each
hero, create eight distinct full-body frames in an exact 4x2 grid. Row 1 is an up-right walk from a
rear three-quarter angle; row 2 is a down-right walk from a front three-quarter angle. Use four real
contact/passing poses per row with alternating legs, arm swing and consistent prop movement. Keep
the established design exactly: the Developer's messy dark hair, black glasses, teal duck hoodie,
dark trousers, teal sneakers and tablet; the Politician's swept blond hair, grin, navy suit, white
shirt, huge red tie, rosette, brown shoes and thumbs-up. These must be newly drawn three-quarter
views, not rotated or reused straight frames. Exactly eight evenly spaced figures, consistent scale,
head centered and feet on one baseline, transparent background, no text, grid, scenery, shadow,
watermark or extra prop.

## Perk markers

Draw one smug yellow rubber duck and one jaunty red-white-blue campaign rosette as separate,
centered status markers. Match the heroes' smooth cartoon linework and shading. Keep each readable
at small size on a mob, with a transparent background and no text, badge frame, ground or shadow.

## Walk readability iteration prompts (2026-11-05)

Every prompt used during the leg-readability review is kept here verbatim. Generated candidates live
under `candidates/`; none of these iterations replace `sources/` until all rows are approved.

### Developer side — generation attempt 1 (self-rejected: contact poses did not swap legs)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity hero walk row, later reduced to 96 px per frame
Input image: edit target and identity/style reference — the established Developer turnaround sheet. Use its bottom row as the side-facing walk reference.
Primary request: redraw ONLY the right-facing side walk as one exact horizontal 4x1 strip of four distinct full-body frames, in this order: (1) contact — right/front leg clearly forward with heel down, left/back leg clearly behind on its toes, readable upside-down V; (2) passing — left/back leg swings forward with knee bent and shoe clearly off the ground, right standing leg straight; (3) contact with legs swapped; (4) passing with legs swapped, with the other knee bent and shoe clearly off the ground.
Subject/style: preserve the exact messy-haired square-glasses Developer, teal duck hoodie, dark charcoal trousers, teal-and-white sneakers, charcoal laptop, compact rounded proportions, strong dark ink, smooth hand-drawn cel shading.
Motion constraints: moderate readable cartoon step, not a lunge; both contact poses visibly different and both passing poses visibly different at 96 px; planted foot stays on one shared baseline; head top and torso stay at exactly the same height in all four frames; head centered in each equal cell; no horizontal drift. Free arm counter-swings opposite the front leg. Laptop remains secure at the same side.
Output/layout: exactly four evenly spaced separate figures on a genuinely transparent background, one row only, no grid or labels.
Invariants: change only the walking pose. Keep face, hair, glasses, expression, hoodie, duck pin, laptop, body scale, line weight, palette, and viewing angle unchanged.
Avoid: subtle foot sliding, both feet planted in passing poses, deep lunges, splits, karate stances, crouching, bouncing body height, drifting figure, duplicated poses, swapped trouser colors, teal trousers, extra limbs, extra props, shadows, ground, text, watermark.
```

### Developer side — generation attempt 2 (self-rejected: still visually A-B-A-B)

```text
Use case: precise-object-edit
Asset type: corrected four-frame 2D Unity side-walk strip
Input image 1: edit target — the just-generated four-frame strip. Input image 2: identity/style reference — the established Developer turnaround.
Primary request: keep frames 1 and 2 from Image 1. Correct frames 3 and 4 so the leg lead is unmistakably reversed from frames 1 and 2. Frame 3 must be the opposite contact: the leg that was behind in frame 1 is now clearly forward with heel down, while the other leg is clearly behind on its toes, forming the opposite upside-down V. Frame 4 must be the opposite passing pose: the other knee is bent and its shoe is clearly airborne, while the opposite standing leg is straight. The four silhouettes must read as A-B-C-D, never A-B-A-B.
Motion constraints: moderate step, not a lunge; shared foot baseline for planted feet; identical head-top and torso height in every frame; centered in four equal cells with no drift. Free arm counter-swings opposite the leading leg.
Invariants: preserve the exact Developer identity, side angle, face, hair, square glasses, teal duck hoodie, charcoal laptop, dark charcoal trousers, teal-and-white sneakers, body scale, linework, shading, and transparent background. Change only the leg pose and corresponding free-arm counter-swing in frames 3 and 4.
Output: exactly one horizontal 4x1 strip, four separate full-body figures, genuinely transparent background, no grid, labels, ground, shadow, text, or watermark.
Avoid: repeated leg poses, subtle sliding, both feet planted during passing, deep lunge, splits, karate stance, crouch, body bounce, color changes, teal trousers, extra limbs or props.
```

### Developer side — generation attempt 3 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity hero side-walk row, reduced to 96 px per frame
Input image: identity/style reference — established Developer turnaround; replace only its bottom side-walk row.
Primary request: draw a right-facing 4x1 walk strip whose four OUTLINES are visibly different at thumbnail size: Frame 1 contact has a moderate long stride, front/right shoe heel down with toe slightly raised, back/left heel high and only toe touching. Frame 2 first passing has the rear leg moving forward: bent knee lifted in FRONT of the body, airborne shoe tucked close under the knee; standing leg vertical and straight. Frame 3 opposite contact has a visibly SHORTER stride than frame 1, the opposite leg leading; front shoe lies flatter while the back knee bends more and its heel is high. Frame 4 opposite passing must not mirror frame 2: the free leg is bent BACK BEHIND the hip with heel kicked upward and shoe fully airborne, while the standing leg is vertical and straight. This deliberate mild asymmetry is required so the silhouettes read A-B-C-D at 96 px.
Subject/style: exact same messy-haired, square-glasses Developer, teal hoodie with yellow duck, dark charcoal trousers, teal-and-white sneakers, charcoal laptop, compact rounded proportions, strong dark ink, smooth cel shading.
Motion constraints: readable but moderate cartoon step; no lunge. Every planted shoe touches the same baseline. Exact same head-top, shoulder, and hip height in all four frames. Head centered in equal cells; no drift. Free fist counter-swings: forward in frames 1 and 4, back in frames 2 and 3. Laptop stays fixed against rear side.
Output: exactly four separate full-body figures in one horizontal row, evenly spaced, genuinely transparent background.
Invariants: change only legs and free-arm counter-swing; preserve face, hair, glasses, expression, hoodie, duck, laptop, body scale, angle, line weight and palette.
Avoid: A-B-A-B repetition, subtle sliding, both feet planted in passing, deep lunge, splits, karate stance, crouch, body bounce, color drift, teal trousers, extra limbs/props, shadow, ground, grid, labels, text, watermark.
```

### Developer down — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity front-facing/down walk row, reduced to 96 px per frame
Input image 1: identity and front-view reference — established Developer turnaround; replace only its down-facing walk row (third row). Input image 2: approved motion reference — Developer side row; copy its readable moderate A-B-C-D step rhythm, steady body height, and four distinct silhouettes, while redrawing the poses from the front.
Primary request: draw one exact 4x1 strip of the Developer walking toward the viewer. Frame 1 contact: screen-left/front leg steps visibly toward the viewer with heel down and shoe larger/lower; screen-right/back leg extends behind on its toe, making a clear diagonal split. Frame 2 passing: screen-right/back leg swings forward with knee bent and shoe clearly off the ground near the center; screen-left standing leg is straight. Frame 3 opposite contact: screen-right/front leg steps toward the viewer with heel down and shoe larger/lower; screen-left/back leg extends behind on its toe. Make this contact silhouette visibly different from frame 1 through the leg diagonal and opposite free-arm swing. Frame 4 opposite passing: screen-left leg is bent and clearly airborne, offset to the other side; screen-right standing leg is straight. The four silhouettes must read A-B-C-D at 96 px.
Subject/style: preserve the exact messy-haired, square-glasses Developer, teal hoodie with yellow duck pin, dark charcoal trousers, teal-and-white sneakers, charcoal laptop, compact rounded proportions, strong dark ink, smooth cel shading.
Motion constraints: moderate readable step, no lunge; planted shoes share one baseline; head top, shoulders, hoodie hem and hips remain at the same height across all frames; head centered in equal cells, no sideways drift. Free fist counter-swings opposite the leading leg; laptop remains fixed against the same side.
Output: exactly four evenly spaced separate full-body figures in one horizontal row, genuinely transparent background.
Invariants: change only legs and free-arm counter-swing; keep front-facing identity, face, hair, glasses, expression, hoodie, duck, laptop, body scale, line weight and palette unchanged.
Avoid: subtle foot sliding, A-B-A-B repetition, both feet planted in passing, running or jumping, deep lunge, splits, karate stance, crouching, body bounce, color drift, teal trousers, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer up — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity back-facing/up walk row, reduced to 96 px per frame
Input image 1: identity and rear-view reference — established Developer turnaround; replace only its up-facing walk row (second row). Input image 2: approved motion reference — Developer down row; preserve its readable moderate A-B-C-D cadence, alternating contacts, distinct passing poses, and steady body height while redrawing the motion from behind.
Primary request: draw one exact 4x1 strip of the Developer walking away from the viewer. Frame 1 contact: screen-left leg reaches forward/away and appears slightly higher/smaller, while screen-right back leg trails toward the viewer with heel raised and toe contact; show a clear diagonal leg split. Frame 2 passing: screen-right leg swings forward under the body with knee bent and shoe clearly airborne; screen-left standing leg is straight. Frame 3 opposite contact: screen-right leg reaches forward/away, screen-left back leg trails toward the viewer on its toe; opposite diagonal and arm swing must make it clearly different from frame 1. Frame 4 opposite passing: screen-left leg is bent and clearly airborne on the other side, screen-right standing leg straight. Four silhouettes must read A-B-C-D at 96 px.
Subject/style: exact established Developer seen from behind: messy dark hair, teal hoodie and hood, dark charcoal trousers, teal-and-white sneakers, charcoal laptop held at the same side, compact rounded proportions, strong dark ink, smooth cel shading. The duck pin and face remain hidden because this is the rear view.
Motion constraints: moderate readable walk, no running or lunge; planted shoes share one baseline; head top, shoulders, hoodie hem and hips remain at the same height across all frames; head centered in equal cells, no sideways drift. Free arm counter-swings opposite the leading leg; laptop stays secure.
Output: exactly four evenly spaced separate full-body figures in one horizontal row, genuinely transparent background.
Invariants: change only legs and free-arm counter-swing; preserve rear-facing identity, hair, hoodie, laptop, compact scale, line weight and palette.
Avoid: subtle sliding, A-B-A-B repetition, both feet planted in passing, jumping, deep lunge, splits, karate stance, crouch, body bounce, turning the face toward camera, color drift, teal trousers, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer down-right — generation attempt 1 (self-rejected: repeated the same leading leg)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity down-right/front-three-quarter walk row, reduced to 96 px per frame
Input image 1: identity and three-quarter reference — established Developer diagonal sheet; replace only its bottom down-right row. Input images 2 and 3: approved down and side motion references; combine their readable moderate A-B-C-D cadence, clear airborne passing feet, steady height and compact stride in a front three-quarter view.
Primary request: draw one exact 4x1 strip of the Developer walking down-right toward the viewer. Frame 1 contact: near/screen-right leg clearly forward toward down-right with heel down, far/screen-left leg behind on its toe, a readable diagonal V. Frame 2 passing: far leg swings forward with bent knee and shoe clearly airborne near the body; near standing leg straight. Frame 3 opposite contact: far/screen-left leg clearly forward, near/screen-right leg behind on its toe; make the reversed diagonal and arm swing visibly different from frame 1. Frame 4 opposite passing: near leg bent and clearly airborne on the other side, far standing leg straight. Four silhouettes must read A-B-C-D at 96 px.
Subject/style: preserve the exact established Developer at a front three-quarter angle: messy dark hair, square glasses, teal hoodie with yellow duck pin, dark charcoal trousers, teal-and-white sneakers, charcoal laptop, compact rounded proportions, strong dark ink, smooth cel shading.
Motion constraints: moderate step, no lunge; planted feet share one baseline; head top, shoulders, hoodie hem and hips remain at the same height; head centered in equal cells, no drift. Free fist counter-swings opposite the leading leg; laptop stays fixed at the same side.
Output: exactly four evenly spaced separate full-body figures in one horizontal row, genuinely transparent background.
Invariants: change only legs and free-arm counter-swing; preserve three-quarter viewing angle, identity, face, hair, glasses, hoodie, duck, laptop, scale, line weight and palette.
Avoid: front-on or pure side view, subtle sliding, A-B-A-B repetition, both feet planted in passing, running, deep lunge, splits, karate stance, crouch, body bounce, color drift, teal trousers, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer down-right — generation attempt 2 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: corrected four-frame down-right three-quarter walk strip
Input image 1: edit target — generated strip. Input image 2: identity and three-quarter-angle reference.
Primary request: keep frames 1 and 2. Correct ONLY frames 3 and 4 so the lead leg visibly swaps sides. In frame 3, put the LARGE FORWARD HEEL-DOWN SHOE on the SCREEN-LEFT side of the body; put the trailing toe and high heel on SCREEN-RIGHT. This must be the opposite diagonal from frame 1, whose large forward shoe is screen-right. In frame 4, the SCREEN-LEFT leg is bent with its shoe fully airborne and offset left of the torso, while the screen-right leg is straight and planted. The four thumbnail silhouettes must read A-B-C-D, not A-B-A-B.
Motion constraints: moderate stride, shared baseline, identical head/shoulder/hip height, centered cells, no drift. Reverse the free-fist counter-swing in frames 3 and 4 to match the swapped leg.
Invariants: preserve the exact Developer identity, front-three-quarter down-right angle, face, hair, glasses, teal duck hoodie, charcoal laptop, dark trousers, teal-and-white shoes, body scale, linework, shading and transparent background. Change only legs and free arm in frames 3 and 4.
Output: exactly four separate full-body figures in one horizontal row, genuinely transparent background.
Avoid: repeated leading foot, same large shoe on screen-right in frames 1 and 3, same lifted shoe in frames 2 and 4, front-on view, side view, lunge, splits, crouch, bounce, color changes, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer up-right — generation attempt 1 (self-rejected: contact frames repeated)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity up-right/rear-three-quarter walk row, reduced to 96 px per frame
Input image 1: identity and three-quarter reference — established Developer diagonal sheet; replace only its top up-right row. Input images 2 and 3: approved up and side motion references; combine their readable moderate A-B-C-D cadence, clear airborne passing feet, steady height and compact stride in a rear three-quarter view.
Primary request: draw one exact 4x1 strip of the Developer walking up-right away from the viewer. Frame 1 contact: screen-right leg reaches forward/away toward up-right and appears slightly higher/smaller; screen-left trailing leg is nearer/lower with heel high and toe contact, creating a clear diagonal split. Frame 2 passing: screen-left leg swings forward under the body with knee bent and shoe clearly airborne on screen-left; screen-right standing leg straight. Frame 3 opposite contact must reverse the visible diagonal: screen-left leg reaches forward/away and screen-right trailing leg is nearer/lower on its toe. Frame 4 opposite passing: screen-right leg bent with shoe clearly airborne on screen-right; screen-left standing leg straight. The four silhouettes must read A-B-C-D at 96 px, with opposite screen-side geometry in frames 1/3 and 2/4.
Subject/style: preserve the exact established Developer at a rear three-quarter angle: messy dark hair, teal hoodie and hood, dark charcoal trousers, teal-and-white sneakers, charcoal laptop, compact rounded proportions, strong dark ink, smooth cel shading. Show only the appropriate small three-quarter glimpse of glasses/face; do not turn him front-on.
Motion constraints: moderate step, no lunge; planted feet share one baseline; head top, shoulders, hoodie hem and hips remain at the same height; head centered in equal cells, no drift. Free arm counter-swings opposite the leading leg; laptop stays fixed.
Output: exactly four evenly spaced separate full-body figures in one horizontal row, genuinely transparent background.
Invariants: change only legs and free-arm counter-swing; preserve rear-three-quarter up-right angle, identity, hair, hoodie, laptop, scale, line weight and palette.
Avoid: front-facing or pure side view, repeated leading foot, A-B-A-B repetition, both feet planted in passing, running, deep lunge, splits, crouch, body bounce, color drift, teal trousers, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer up-right — generation attempt 2 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: corrected four-frame up-right rear-three-quarter walk strip
Input image 1: edit target — generated strip. Input image 2: identity and rear-three-quarter reference.
Primary request: preserve frames 1, 2 and 4 exactly. Correct ONLY frame 3 contact so its leg diagonal is unmistakably opposite frame 1. In frame 3, the SCREEN-RIGHT trailing leg must be nearer to the viewer with the LARGE LOWER SHOE and raised heel/toe contact; the SCREEN-LEFT leg must reach forward/away toward up-right with the SMALLER HIGHER shoe. Frame 1 has the large nearer shoe on screen-left; frame 3 must put it on screen-right. Reverse the free-arm swing in frame 3 accordingly. At thumbnail size, frames 1 and 3 must have clearly opposite diagonal silhouettes.
Motion constraints: moderate stride, same planted-foot baseline, identical head/shoulder/hip height, centered cell, no drift.
Invariants: preserve exact Developer identity, rear-three-quarter up-right angle, messy hair, glimpse of glasses, teal hoodie, charcoal laptop, dark trousers, teal-and-white shoes, scale, linework, shading and transparent background. Change only frame 3 legs and free arm.
Output: exactly four separate full-body figures in one horizontal row, genuinely transparent background.
Avoid: large shoe on screen-left in frame 3, repeating frame 1, front-facing view, side view, lunge, splits, crouch, bounce, color changes, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer diagonal correction note after review

The second diagonal attempts were rejected because forcing the swapped leg onto the opposite screen
diagonal made the apparent travel direction zigzag between frames. The following attempts keep one
fixed world-space travel axis through the whole cycle. Leg identity changes through overlap, arm
swing, stride length and depth — never by reversing that axis.

### Developer down-right — generation attempt 3 (candidate round 2)

```text
Use case: precise-object-edit
Asset type: corrected four-frame down-right front-three-quarter walk strip
Input image 1: edit target with the CORRECT fixed down-right travel axis but overly repeated poses. Input image 2: identity/angle reference. Input image 3: approved side walk showing the desired natural long-contact, forward-passing, short-contact, rear-lift cadence.
Primary request: keep the character walking on ONE UNCHANGING down-right/up-left ground axis in every frame. Never mirror or reverse that diagonal. Redraw the four legs as a natural continuous stride: Frame 1 long contact — one heel lands forward at down-right, other toe trails at up-left. Frame 2 passing — the trailing leg lifts and swings forward along that SAME down-right axis, knee bent, shoe airborne near the center; standing leg straight. Frame 3 opposite contact — the other leg leads, but both feet still lie on the SAME down-right/up-left axis; use a moderately SHORTER stride than frame 1, opposite limb overlap and opposite arm swing so it is distinguishable without changing direction. Frame 4 opposite passing — the new trailing leg has just lifted from up-left, knee gently bent and shoe clearly airborne BEHIND/near the body while the other leg stands straight; keep it restrained, a regular stride, not a heel-kick.
Critical continuity: each physical foot progresses from back/up-left, through an airborne center position, to front/down-right. No foot may jump to the other side of the travel axis. The torso, face and gaze stay aimed down-right in all frames.
Motion constraints: ordinary relaxed walking, compact moderate stride, shared planted-foot baseline, identical head/shoulder/hip height, centered cells, no drift. Four readable A-B-C-D poses, with mild phase asymmetry rather than a reversed diagonal.
Invariants: preserve exact Developer identity, front-three-quarter angle, face, hair, glasses, teal duck hoodie, charcoal laptop, dark trousers, teal-white shoes, scale, linework, shading and transparent background. Change only legs and matching free-arm swing.
Output: exactly four separate full-body figures in one horizontal row, genuinely transparent background.
Avoid: zigzagging direction, mirrored ground axis, feet alternating between down-right and down-left, silly march, high knees, heel kick, lunge, splits, running, crouch, bounce, color changes, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer up-right — generation attempt 3 (candidate round 2)

```text
Use case: precise-object-edit
Asset type: corrected four-frame up-right rear-three-quarter walk strip
Input image 1: edit target with the CORRECT fixed up-right travel axis but overly repeated poses. Input image 2: identity/angle reference. Input image 3: approved side walk showing the desired natural long-contact, forward-passing, short-contact, rear-lift cadence.
Primary request: keep the character walking on ONE UNCHANGING up-right/down-left ground axis in every frame. Never mirror or reverse that diagonal. Redraw the four legs as a natural continuous stride: Frame 1 long contact — one foot reaches forward/away at up-right, while the other trails nearer the viewer at down-left with heel raised and toe contact. Frame 2 passing — the trailing leg lifts and swings forward along that SAME up-right axis, knee bent, shoe airborne near the center; standing leg straight. Frame 3 opposite contact — the other leg leads, but both feet still lie on the SAME up-right/down-left axis; use a moderately SHORTER stride than frame 1, opposite limb overlap and opposite arm swing so it is distinguishable without changing direction. Frame 4 opposite passing — the new trailing leg has just lifted from down-left, knee gently bent and shoe clearly airborne BEHIND/near the body while the other leg stands straight; restrained regular stride, not a heel-kick.
Critical continuity: each physical foot progresses from back/down-left, through an airborne center position, to front/up-right. No foot may jump to the other side of the travel axis. The torso, back, head and small glimpse of face stay aimed up-right in every frame.
Motion constraints: ordinary relaxed walking, compact moderate stride, shared planted-foot baseline, identical head/shoulder/hip height, centered cells, no drift. Four readable A-B-C-D poses, with mild phase asymmetry rather than a reversed diagonal.
Invariants: preserve exact Developer identity, rear-three-quarter angle, messy hair, small glasses glimpse, teal hoodie, charcoal laptop, dark trousers, teal-white shoes, scale, linework, shading and transparent background. Change only legs and matching free-arm swing.
Output: exactly four separate full-body figures in one horizontal row, genuinely transparent background.
Avoid: zigzagging direction, mirrored ground axis, feet alternating between up-right and up-left, silly march, high knees, heel kick, lunge, splits, running, crouch, bounce, front-facing view, color changes, extra limbs/props, ground, shadow, grid, labels, text, watermark.
```

### Developer down-right — leg-only rig after three generated attempts

No further image-model prompt was used. `rig_down_right_legs.rb` keeps one consistent generated
upper body and treats the right and left legs as persistent separate parts. The right leg completes
the long forward/down-right contact while the left trails back/up-left; the next half-cycle swaps
support without rotating the travel axis. Contact 3 is deliberately shorter than contact 1, and the
two passing poses show forward swing versus rear lift rather than a side-to-side pendulum.

After play-in-context review, the rig was corrected again without an image prompt: both legs now
retain full length, the rear toe remains visibly connected to the hip, and each airborne shoe moves
past the hips along the down-right travel vector instead of collapsing toward the body centre.

### Developer down-right — generation attempt 4 (self-rejected: A-B-A-B repetition)

```text
Edit the FIRST referenced image, a 4-frame horizontal sprite strip of the Developer walking DOWN-RIGHT. Use the SECOND referenced image, the approved UP-RIGHT walk strip, strictly as the stride-geometry and cadence reference. Use the THIRD referenced image only as the Developer's identity, costume, and down-right viewing-angle reference.

Create exactly one 4 columns × 1 row transparent-background sprite strip. Keep every frame 96×96 in layout and preserve the FIRST image's upper body exactly: same face, hair, glasses, teal hoodie, yellow duck emblem, laptop, torso angle, scale, anchor point, and steady head height. Do not redesign or redraw the character. Modify only the legs, shoes, and the smallest necessary free-arm swing.

Mirror the approved UP-RIGHT stride geometry across the horizontal screen axis so that its NE/SW travel line becomes the correct DOWN-RIGHT SE/NW travel line. In all four frames, the legs and feet must travel along this single SE↔NW diagonal. They must never swing sideways across the body, point toward the centre, form a pendulum, or reverse to a perpendicular axis.

Frame 1 — CONTACT: the character's anatomical RIGHT leg is fully connected from hip to knee to ankle and reaches clearly FORWARD toward screen DOWN-RIGHT, heel planted. The anatomical LEFT leg is equally long and reaches clearly BACK toward screen UP-LEFT, with only the toe contacting. The legs form a readable upside-down V aligned SE/NW.
Frame 2 — PASSING: the anatomical RIGHT leg is the straight supporting leg. The anatomical LEFT leg swings FORWARD past the hips along the same SE direction, knee bent, foot clearly airborne and visibly ahead of centre—not tucked underneath the pelvis.
Frame 3 — OPPOSITE CONTACT: anatomical LEFT leg fully connected and extended FORWARD toward screen DOWN-RIGHT, heel planted. Anatomical RIGHT leg equally long and extended BACK toward screen UP-LEFT on its toe. This must be the clear leg-swapped opposite of frame 1.
Frame 4 — OPPOSITE PASSING: anatomical LEFT leg is straight and supporting. Anatomical RIGHT leg swings FORWARD past the hips along the same SE direction, knee bent, foot clearly airborne and visibly ahead of centre. This must be the clear leg-swapped opposite of frame 2.

Both legs must remain anatomically attached and have matching full length. No short floating shin, detached foot, hidden missing thigh, high-knee march, deep lunge, karate stance, body bounce, body drift, or feet converging under the centre. Contact feet alternate forward and back; passing feet continue forward along the travel axis. Preserve the approved up-right row's natural compact regular stride, but correctly mirrored for down-right. Keep all original garment and shoe colours; palette correction will happen afterward. Crisp polished 2D game sprite art, transparent background, no labels, no guides, no extra objects.
```

### Developer down-right — generation attempt 5 (candidate round 3 after rollback)

```text
Edit the FIRST referenced image, a generated 4-frame DOWN-RIGHT walk strip. Preserve frames 1 and 2 exactly. Use the SECOND referenced image, the approved UP-RIGHT strip, as the anatomical leg-swap reference. Correct ONLY frames 3 and 4 so this becomes four distinct phases rather than an A-B-A-B repeat. Keep the same fixed screen DOWN-RIGHT / UP-LEFT travel axis in every frame.

FRAME 3 — OPPOSITE CONTACT: redraw the legs with their anatomical ownership visibly swapped while retaining the same travel axis. The LEFT leg must originate at the left hip, pass visibly IN FRONT through the trouser seam, and extend fully FORWARD to the DOWN-RIGHT heel. The RIGHT leg must originate at the right hip, pass BEHIND the left thigh, and extend fully BACK toward UP-LEFT with its heel raised and toe touching. Make this contact modestly shorter than frame 1, with different knee bends and overlap, but both legs equal in anatomical length and both fully attached. It must not be a copy of frame 1.

FRAME 4 — OPPOSITE PASSING: the LEFT leg is the straight planted support, visibly continuous hip-to-shoe. The RIGHT leg detaches from its rear toe and swings FORWARD along the SAME DOWN-RIGHT axis. Its knee is gently bent and its airborne shoe is clearly beyond the hip toward DOWN-RIGHT, low to the ground—not tucked under the pelvis and not lifted sideways. Make its silhouette and thigh overlap visibly different from frame 2. It must not be a copy of frame 2.

Keep frame 3 and 4 head, face, hair, glasses, hoodie, duck emblem, laptop, torso angle, body position, body height, scale, colours, lighting, and linework identical to the existing strip. Change only frame 3 and 4 legs and the minimum matching free-arm counter-swing. Do not move or redraw the upper body. No pendulum, no leg moving toward centre, no perpendicular swing, no high-knee march, no short floating leg, no detached foot, no lunge, no body bounce, no body drift. Exactly one 4×1 transparent sprite strip, no labels, guides, ground, shadows, or extra objects.
```

### Developer down-right — generation attempt 6 (focused frame-3 correction)

```text
Edit the FIRST referenced 4-frame DOWN-RIGHT walk strip. Preserve frames 1, 2, and 4 pixel-for-pixel in pose and composition. Correct ONLY frame 3, because at 96-pixel game size its contact silhouette still resembles frame 1 too closely. The SECOND reference is the approved UP-RIGHT cycle; use its clearly distinct shorter opposite-contact logic, reflected to DOWN-RIGHT, without changing the fixed DOWN-RIGHT / UP-LEFT travel axis.

In FRAME 3, create a compact but unmistakable OPPOSITE CONTACT. The anatomical LEFT thigh must cross visibly IN FRONT from the left hip and extend to the forward DOWN-RIGHT heel. Make this forward leg nearly straight but make the whole contact stride about 25 percent SHORTER than frame 1, so its forward shoe sits visibly closer to the body than frame 1's forward shoe. The anatomical RIGHT leg must emerge visibly BEHIND from the right hip, bend gently backward toward UP-LEFT, and contact only on its toe with the heel clearly raised. Reverse the trouser-fold direction, knee shapes, shoe sizes from depth, and thigh occlusion so the physical leg swap is readable even though both contacts share the same world-space travel axis. Both legs must remain full-length, connected, and balanced; the hips stay fixed.

At 96 pixels, frame 3 must have a visibly different silhouette from frame 1: shorter V, forward shoe closer to the torso, rear heel higher, opposite front/back thigh overlap. It must still look like a normal relaxed walking contact—not a shuffle, lunge, march, kick, or side swing. Keep the feet on the DOWN-RIGHT / UP-LEFT axis; never move either foot toward screen down-left or sideways toward the body's centre.

Keep frame 3's entire upper body exactly fixed: same head, face, hair, glasses, hoodie, duck, laptop, torso angle, anchor point, height, scale, lighting, linework, and colours. Change only frame 3's legs and the minimum necessary free-arm counter-swing. Transparent background. Exactly four figures in one horizontal row; no ground, shadow, text, labels, guides, or extra objects.
```

### Politician side — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity side-view walk row, reduced to 96 px per frame
Input image 1: edit target and exact Politician side-view identity — current aligned side strip. Input image 2: approved motion reference — Developer side row; copy its compact, readable four-pose cadence and steady body height, not the character. Input image 3: high-resolution Politician identity and costume reference.

Primary request: redraw the Politician's legs and matching free-arm counter-swing into a classic four-pose regular walk toward screen-right. Frame 1 CONTACT: anatomical right/front leg reaches clearly forward to screen-right with heel down; anatomical left/back leg extends behind to screen-left on its toe; clear moderate upside-down V. Frame 2 PASSING: the left/back leg swings forward past the hips, knee naturally bent and shoe clearly airborne toward screen-right; the right supporting leg is nearly straight. Frame 3 OPPOSITE CONTACT: anatomical left leg reaches clearly forward to screen-right with heel down while anatomical right leg extends behind to screen-left on its toe; reverse thigh overlap, knee shapes and arm swing so it is visibly different from frame 1 at 96 px. Frame 4 OPPOSITE PASSING: anatomical right leg swings forward past the hips, knee naturally bent and shoe clearly airborne toward screen-right; left supporting leg nearly straight. Every physical foot progresses back → airborne forward → front; it never collapses toward the body's centre.

Subject/style: preserve the exact established Politician in clean right-facing profile: swept blond hair, large cheerful face and grin, navy suit and trousers, white shirt, bright red tie, patriotic rosette, brown dress shoes, compact rounded proportions, strong dark ink and smooth cel shading. Keep the thumbs-up hand and torso orientation recognizable; counter-swing only the other free arm as needed. Keep the tie and rosette attached and stable.

Motion constraints: ordinary confident walking, compact moderate stride like the approved Developer reference; no running, high knees, goose-step, deep lunge, splits or comedy march. Keep head top, shoulders, jacket hem and hips at one steady height. Keep the head centred in each equal cell with no body drift. Both legs remain equal-length, fully attached hip-to-shoe, and use one horizontal travel axis. Contact poses and passing poses must all be distinguishable at 96 px; no A-B-A-B duplicate silhouettes.

Output: exactly four evenly spaced separate full-body figures in one horizontal row on a genuinely transparent background. Preserve identity, face, hair, suit, shirt, tie, rosette, shoes, body scale, line weight and lighting. Change only legs and the minimum matching free-arm movement. Keep the existing colours; deterministic palette locking follows. No ground, shadow, grid, labels, text, watermark, extra objects or extra limbs.
```

### Politician side — generation attempt 2 (distinguish the second half-cycle)

```text
Use case: precise-object-edit
Asset type: corrected four-frame 2D Unity side-view walk row
Input image 1: edit target — generated Politician side strip. Input image 2: approved Developer side cadence reference.

Primary request: preserve frames 1 and 2 exactly. Correct ONLY frames 3 and 4 because frames 2 and 4 currently have nearly the same silhouette at 96 px. Keep one screen-right travel direction and show the other physical leg completing the second half of the stride.

FRAME 3 — SHORT OPPOSITE CONTACT: the anatomical left leg originates at the far hip, crosses visibly in front through the trouser seam, and plants its heel forward toward screen-right. The anatomical right leg originates at the near hip and trails toward screen-left on its toe with heel raised. Make the contact about 20 percent shorter than frame 1, with visibly reversed thigh overlap and knee folds. Both legs remain full-length and attached. This is a grounded contact, not a lifted rear-foot passing pose.

FRAME 4 — LATE OPPOSITE PASSING: the anatomical left leg is straight and planted beneath/slightly behind the hip. The anatomical right leg has swung past the hip toward screen-right; bend its knee gently and keep its airborne brown shoe low, clearly farther forward and lower than the raised shoe in frame 2. The foot must travel forward, never inward toward the body centre. Reverse the rear/free arm counter-swing from frame 2. At 96 px, frame 4 must have a longer, lower forward-reaching silhouette than frame 2.

Invariants: keep the exact Politician identity and clean right-facing profile; head, blond hair, grin, navy jacket, white shirt, red tie, rosette, thumbs-up arm, torso, hips, scale, lighting, colours, anchor point and head height fixed. Change only frames 3 and 4 legs plus the minimum matching free-arm motion. Ordinary compact walk: no deep lunge, splits, high knee, march, kick, body bounce, body drift, short leg, detached shoe, extra limb or altered costume. Exactly four evenly spaced figures on a genuinely transparent background; no ground, shadow, text, labels, guides or watermark.
```

### Politician side — generation attempt 3 (copy approved Developer leg geometry)

```text
Use case: precise-object-edit
Asset type: corrected four-frame 2D Unity side-view walk row
Input image 1: edit target — current high-resolution Politician side strip. Input image 2: exact pose reference — approved Developer side walk strip.

Primary request: redraw the Politician's legs in every frame by transferring the Developer reference's hip-knee-ankle geometry FRAME FOR FRAME. Scale the bone lengths and shoe size to the Politician, but copy each frame's joint angles, planted-versus-airborne state, stride direction and compact timing. This is not a loose style reference: frame N of the Politician must use the same readable leg mechanics as frame N of the Developer.

FRAME 1: copy Developer frame 1's contact V — front leg nearly straight to screen-right with heel down, rear leg nearly straight to screen-left, moderate separation.
FRAME 2: copy Developer frame 2's strongly bent passing knee — one supporting leg straight and vertical, while the swinging thigh comes forward and the lower leg folds back beneath it at an obvious roughly right angle; airborne shoe directly below/slightly behind the knee. The knee bend must be unmistakable at 96 px.
FRAME 3: copy Developer frame 3's opposite contact — front leg straight to screen-right, trailing thigh toward screen-left with a visibly flexed knee and raised heel; shorter and different from frame 1.
FRAME 4: copy Developer frame 4's rear passing pose — supporting leg straight and planted, while the other thigh trails behind and the knee bends strongly so the airborne heel lifts backward. The bent knee must be unmistakable and clearly different from frame 2.

Keep the Politician's hips at one fixed position so the knees bend rather than the whole body bobbing. Keep both legs full-length and connected; the shin must visibly meet the knee and shoe. Preserve the exact right-facing Politician upper body: head, swept blond hair, grin, thumbs-up arm, navy jacket, white shirt, red tie, rosette, torso, lighting, scale, anchor point and steady head height. Change only legs and the minimum rear/free-arm counter-swing. Retain the existing colours for later palette locking.

Avoid stiff straight-leg scissors, tiny knee bends, sliding feet, high-knee march, goose-step, running, deep lunge, splits, karate stance, detached or shortened legs, body bounce, body drift, altered face/costume, extra limbs or props. Exactly four evenly spaced full-body figures in one horizontal row on a genuinely transparent background; no ground, shadow, text, labels, guides or watermark.
```

### Politician down — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity front-facing/down walk row, reduced to 96 px per frame
Input image 1: edit target and exact Politician front-view identity — current aligned down strip. Input image 2: exact motion reference — approved Developer down row. Input image 3: high-resolution Politician identity and costume reference.

Primary request: redraw the Politician's legs and minimum free-arm counter-swing by transferring the Developer reference's frame-by-frame hip-knee-ankle geometry. Scale it to the Politician's proportions, but preserve the reference's alternating screen sides, clear knee bends, depth cues and steady body height.

FRAME 1 — CONTACT: screen-left leg reaches forward/toward the viewer with a clearly larger, lower heel-down shoe; screen-right leg trails behind/away with a smaller, higher shoe and toe contact. Readable diagonal split, moderate stride.
FRAME 2 — PASSING: screen-left leg is straight and supporting. Screen-right thigh swings forward/toward the viewer; knee bends clearly and the larger shoe is visibly airborne on screen-right. Copy the Developer frame 2 knee angle and silhouette.
FRAME 3 — OPPOSITE CONTACT: screen-right leg reaches forward/toward the viewer with the clearly larger, lower heel-down shoe; screen-left leg trails behind/away with smaller, higher shoe and toe contact. This must visibly reverse frame 1.
FRAME 4 — OPPOSITE PASSING: screen-right leg is straight and supporting. Screen-left thigh swings forward/toward the viewer; knee bends clearly and the larger shoe is visibly airborne on screen-left. This must visibly reverse frame 2.

Subject/style: preserve the exact established front-facing Politician — swept blond hair, cheerful grin, navy suit and trousers, white shirt, bright red tie, patriotic rosette, brown dress shoes, compact rounded proportions, dark ink and smooth cel shading. Keep the torso facing the viewer, the tie and rosette attached, and the head centred.

Motion constraints: obvious but ordinary walking, matching the approved Developer down cadence. Knees visibly bend in frames 2 and 4. Both legs stay equal-length and attached hip-to-shoe. Head top, shoulders, jacket hem and hips stay at one height; no body drift. Contact frames and passing frames must be distinct at 96 px, with frame 1/3 and frame 2/4 clearly swapping screen sides.

Avoid stiff legs, subtle sliding, both feet planted in passing frames, A-B-A-B duplicates, high-knee march, running, deep lunge, crouch, body bounce, body drift, short or floating leg, colour drift, changed face/costume, extra limbs or props. Output exactly four evenly spaced full-body figures in one horizontal row on a genuinely transparent background. No ground, shadow, grid, labels, text or watermark. Keep existing colours for deterministic palette locking afterward.
```

### Politician up — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity rear-facing/up walk row, reduced to 96 px per frame
Input image 1: edit target and exact Politician rear-view identity — current aligned up strip. Input image 2: exact motion reference — approved Developer up row. Input image 3: high-resolution Politician identity and costume reference.

Primary request: redraw the Politician's legs and minimum free-arm counter-swing by transferring the Developer reference's frame-by-frame rear-view hip-knee-ankle geometry. Scale it to the Politician's proportions, but preserve the exact alternating screen sides, visible knee bends, shoe depth cues and steady body height. The Politician walks straight away from the viewer and never turns sideways.

FRAME 1 — CONTACT: forward/away leg reaches toward the top of the screen with a smaller, higher shoe on screen-left; trailing/near leg extends toward the viewer with a larger, lower shoe on screen-right, heel raised with toe contact. Clear moderate depth split.
FRAME 2 — PASSING: screen-left leg is straight and supporting. Screen-right thigh swings forward/away; knee bends clearly and its sole is visibly airborne, higher and smaller on screen-right. Copy Developer frame 2's knee angle and silhouette.
FRAME 3 — OPPOSITE CONTACT: forward/away leg reaches higher with a smaller shoe on screen-right; trailing/near leg extends lower with the larger shoe on screen-left, heel raised with toe contact. This visibly reverses frame 1.
FRAME 4 — OPPOSITE PASSING: screen-right leg is straight and supporting. Screen-left thigh swings forward/away; knee bends clearly and its sole is visibly airborne, higher and smaller on screen-left. This visibly reverses frame 2.

Subject/style: preserve the exact established rear-facing Politician — swept blond hair from behind, navy suit jacket and trousers, white cuffs, brown dress shoes, small visible red tie tail, compact rounded proportions, strong dark ink and smooth cel shading. Keep his back and hips square to the viewer; no face or rosette should appear from this angle.

Motion constraints: ordinary confident walk matching the approved Developer up cadence. Knees visibly bend in frames 2 and 4. Both legs stay equal-length and attached hip-to-shoe. Head top, shoulders, jacket hem and hips stay at one height; head centred with no drift. Frame 1/3 and frame 2/4 clearly swap screen sides at 96 px.

Avoid stiff legs, subtle sliding, both feet planted in passing frames, A-B-A-B duplicates, turning three-quarter or showing the face, high-knee march, running, lunge, crouch, bounce, drift, short/floating leg, colour drift, altered costume, extra limbs or props. Output exactly four evenly spaced full-body figures in one horizontal row on a genuinely transparent background. No ground, shadow, grid, labels, text or watermark. Keep existing colours for deterministic palette locking afterward.
```

### Politician down-right — generation attempt 1 (candidate round 1)

```text
Use case: precise-object-edit
Asset type: four-frame 2D Unity front-three-quarter down-right walk row, reduced to 96 px per frame
Input image 1: edit target and exact Politician down-right identity — current aligned diagonal strip. Input image 2: exact travel-axis and cadence reference — approved Developer down-right row; transfer its frame-by-frame leg geometry, fixed diagonal and compact stride. Input image 3: approved Politician side row; use its clearly bent passing knees and full connected leg anatomy. Input image 4: high-resolution Politician diagonal identity and costume reference.

Primary request: redraw the Politician's legs and minimum free-arm counter-swing as a natural regular walk toward screen DOWN-RIGHT. Every thigh, knee, shin and shoe must move along one unchanging DOWN-RIGHT / UP-LEFT world-space travel axis. Transfer the approved Developer down-right row frame for frame, scaled to the Politician, while retaining the strong knee bends of his approved side walk. Never rotate the stride onto a down-left/up-right axis and never swing feet sideways toward the body's centre.

FRAME 1 — LONG CONTACT: one fully connected leg extends forward toward screen down-right with heel planted; the other equally long leg extends back toward screen up-left on its toe. Clear moderate V on the fixed travel axis.
FRAME 2 — FORWARD PASSING: the trailing leg swings forward along that same down-right axis. Its knee bends clearly, lower leg folds beneath it, and shoe is visibly airborne beyond the hip toward down-right; the supporting leg is straight. The foot travels forward, not inward.
FRAME 3 — SHORT OPPOSITE CONTACT: the other physical leg now leads toward down-right while the first trails toward up-left, still on exactly the same ground axis. Use reversed thigh overlap, knee folds and free-arm swing plus a roughly 20-percent shorter V so it is visibly distinct from frame 1 without changing direction.
FRAME 4 — OPPOSITE PASSING: the other leg supports straight while the first leg bends clearly and swings through along the same axis. Match Developer frame 4's lower, compact silhouette; airborne shoe stays attached and does not collapse under the pelvis.

Subject/style: preserve the exact established Politician at a front-three-quarter down-right angle — swept blond hair, cheerful grin, navy suit and trousers, white shirt, red tie, patriotic rosette, brown dress shoes, thumbs-up gesture, compact rounded proportions, strong dark ink and smooth cel shading. Keep face, torso and gaze aimed down-right in every frame.

Motion constraints: ordinary confident walk, compact moderate stride, obvious knee bends, equal full leg lengths, steady head/shoulder/jacket/hip height, centred cells and no drift. Frame 1/3 and 2/4 must be distinguishable at 96 px. Keep tie and rosette attached and stable.

Avoid pendulum legs, feet moving down-left, legs converging toward centre, stiff straight passing legs, tiny knee bends, detached/short foot, high-knee march, running, deep lunge, splits, karate stance, body bounce, body drift, altered identity/costume, colour drift, extra limbs or props. Output exactly four evenly spaced full-body figures in one horizontal row on a genuinely transparent background. No ground, shadow, grid, labels, text or watermark. Keep existing colours for deterministic palette locking afterward.
```

### Politician down-right — generation attempt 2 (separate the passing poses)

```text
Use case: precise-object-edit
Asset type: corrected four-frame front-three-quarter down-right walk row
Input image 1: edit target — generated Politician down-right strip. Input image 2: approved Politician side row showing distinct forward and rear passing knees. Input image 3: approved Developer down-right row fixing the world-space travel axis.

Primary request: preserve frames 1 and 3 exactly. Correct ONLY frames 2 and 4 because their passing silhouettes are currently too similar at 96 px. Both feet must continue along one fixed screen DOWN-RIGHT / UP-LEFT travel axis; do not swing sideways and do not rotate the stride.

FRAME 2 — EARLY PASSING: keep the supporting leg straight. The swinging thigh has just moved forward along the down-right axis; bend the knee strongly so the airborne shoe sits high, close to but clearly just beyond the hip toward down-right. The shoe remains fully attached below the knee. This is the compact high part of the swing.

FRAME 4 — LATE OPPOSITE PASSING: the other physical leg supports straight. The swinging thigh has progressed farther forward along the same down-right axis; knee remains visibly bent but opens more than frame 2, placing the airborne shoe distinctly LOWER and FARTHER DOWN-RIGHT, well beyond the hip and close to the ground. It must look like a forward step about to land, not a kick. Its silhouette must be clearly longer and lower than frame 2.

In both frames, keep full equal leg lengths and show different thigh overlap to identify the physical leg swap. The foot trajectory from frame 2 to the contact and from frame 4 to the next contact is forward/down-right, never inward toward centre. Preserve exact Politician face, swept blond hair, navy suit, white shirt, red tie, rosette, thumbs-up arm, torso angle, scale, anchor, head height, colours, lighting and transparent background. Change only frames 2 and 4 legs and the minimum rear/free-arm counter-swing.

Avoid A-B-A-B repetition, identical passing poses, pendulum motion, down-left shoe movement, foot tucked under the pelvis in frame 4, stiff knee, high-knee march, lunge, running, body bounce/drift, detached/short leg, changed costume or extra limbs. Output exactly four evenly spaced figures in one horizontal transparent strip; no ground, shadow, text, labels, guides or watermark.
```

### Politician down-right — generation attempt 3 (bend frame-4 landing step)

```text
Use case: precise-object-edit
Asset type: focused correction to four-frame front-three-quarter down-right walk row
Input image 1: edit target — current generated Politician down-right strip. Input image 2: approved Politician side row as the knee-anatomy reference.

Preserve frames 1, 2 and 3 exactly. Correct ONLY frame 4. Its forward leg is currently too straight and reads like a kick. Keep the same lower, farther-forward DOWN-RIGHT shoe position and the same straight planted supporting leg, but introduce a clear natural landing-step knee bend.

In frame 4, angle the swinging thigh forward and downward toward screen down-right. Bend the knee approximately 40 degrees so the shin continues downward and forward rather than forming one rigid line with the thigh. Keep the brown shoe low, nearly level with the planted shoe and clearly ahead toward down-right, toe slightly raised as it prepares to land. The thigh, knee, shin and shoe must form one fully connected leg of normal length. It should read as a relaxed late passing/heel-strike preparation, not a kick, lunge or march. Keep this silhouette longer and lower than frame 2's compact high bent-knee passing pose.

Keep frame 4's entire upper body, face, hair, navy suit, white shirt, red tie, rosette, thumbs-up arm, torso angle, hip position, scale, anchor, lighting, colours and head height fixed. Keep the fixed DOWN-RIGHT / UP-LEFT travel axis. Change only the forward leg below the hip and the smallest necessary trouser folds. Transparent background; exactly four figures in one row. No body bounce, drift, stiff knee, detached foot, extra limb, ground, shadow, text, labels, guides or watermark.
```

### Politician down-right — first leg-only alternative (rejected: vector legs lost the art style)

No further image-model prompt was used. `rig_politician_down_right_legs.rb` freezes one generated
front-three-quarter upper body and draws four separate leg pairs: long contact, compact high passing,
short opposite contact and lower forward passing. Every shoe stays on the down-right/up-left axis,
the planted shoes share one baseline, and the fixed body removes the alternating vertical rise that
made the generated cycle look like a horse trot. The resulting legs are palette-locked against the
original Politician down-right row.

### Politician down-right — literal Developer-leg transfer

No image-model prompt was used. `copy_developer_walk_legs.rb` copies the approved Developer
down-right leg pixels frame-for-frame at their original game-size coordinates beneath one fixed
Politician upper body. It deterministically recolours charcoal trousers and teal/white sneakers to
the Politician's navy trouser and brown-shoe palette, then the standard palette lock runs afterward.
This makes the Politician use the Developer's exact accepted knee shapes, foot trajectory and timing
rather than approximating them with newly drawn geometry.

### Politician up-right — literal Developer-leg transfer

No image-model prompt was used. The same `copy_developer_walk_legs.rb` workflow copies the approved
Developer up-right legs frame-for-frame beneath one fixed Politician rear-three-quarter upper body.
The script preserves the Developer's accepted rear-view knee bends, depth changes and timing, maps
the leg colours to navy trousers and brown shoes, and the standard palette lock enforces the original
Politician up-right palette across all four frames.
