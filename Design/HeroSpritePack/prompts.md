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
