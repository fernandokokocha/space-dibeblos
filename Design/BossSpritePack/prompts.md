# Space Dibeblos boss — Phase 1 prompts

## Round 2 — evil astronaut revision (current)

The first round was rejected as too cute and too close to a corrupted-politician caricature. The current round removes all exposed faces, hair, moustaches, formal suits, ties, and rosettes. Each candidate is now a fully enclosed hostile astronaut related directly to Dibeblos: rounded EVA helmet, short antenna, central chest circle, gloves, and boots, with reversed or inverted colour logic.

### A — Negative Dibeblos

Create Solbebid as an evil boss-sized astronaut who is unmistakably a hostile mirror of Dibeblos. Keep the simple rounded EVA helmet, central circular chest mark, compact gloves and boots, but make the body roughly 3.5 heads tall, broad-shouldered, hunched, heavy, and threatening rather than cute. Reverse Dibeblos's colours: near-black indigo suit where Dibeblos is white, bone-white chest circle where he is blue, cold cyan visor where his faceplate is orange, with small warning-red seams. Inside the visor show only two sharp furious luminous eyes in darkness. Arms hang forward like loaded hammers, ready for slam or rush.

### B — Pressure Storm

Create a boss EVA suit with Dibeblos's rounded helmet and circular chest symbol, inverted into a deep cobalt/black suit with cream-orange visor trim and a pale hostile eye slit. Both pressurised sleeves are oversized, segmented, and twisted in opposing spiral directions, suggesting hurricane force through physical suit construction rather than VFX. Use wide planted boots, a low helmet, clenched fists, and an aggressive forward lean. No exposed person inside, only angry eyes in a dark visor.

### C — Black-Hole EVA

Create an evil astronaut doppelganger preserving Dibeblos's helmet, antenna, circular chest emblem, and mitten-like gloves, scaled into a dense intimidating boss. Use burnt-orange armour, midnight-blue helmet and gloves, a white visor frame, and a black visor with two narrow orange eyes. The chest circle is a flat black-hole aperture with a bright cyan rim, not an effect cloud. One arm is larger and raised for attack anticipation; broad boots and a forward wedge silhouette advertise the rush.

### Shared Round 2 constraints

- Fully enclosed helmet; no exposed human face or politician styling.
- Dangerous rather than adorable: no baby/chibi head ratio, smile, soft mascot pose, or toy-like stance.
- Match the approved softly painted space mobs, with large value groups and thick indigo contours.
- One transparent full-body cutout, readable at about 224 px tall.
- Distinct body parts for radial shot, slam, tantrum, rush, hiccup squash/tilt, recovery, and last-gasp chase.
- No generic demon/fantasy armour, tiny greebles, external effect clouds, text, or floor plate.

### Round 2 self-review

- **A:** Most direct reversed-colour Dibeblos mirror and strongest heavy slam posture.
- **B:** Best match for “arms like a hurricane”; spiral pressure sleeves remain physical and readable without VFX.
- **C:** Most aggressive rush silhouette and clearest alternate palette; the chest aperture naturally supports radial fire.

## Approved animation atlas

Candidate A, Negative Dibeblos, was approved. The built-in image generation tool used the approved
candidate as a strict identity reference and generated exactly sixteen transparent full-body key
poses in a 4×4 atlas. Character identity, palette, costume, camera, lighting, scale, and ground line
were locked; the prompt explicitly prohibited redesign drift, exposed faces, extra limbs, effects,
weapons, text, shadows, and backgrounds.

Pose order, left to right:

- Row 1: threatening idle; left-foot contact; compressed passing step; right-foot contact.
- Row 2: radial-shot anticipation; release; recoil; recovery.
- Row 3: two-fist slam wind-up; slam impact crouch; tantrum; straight rush lean.
- Row 4: hiccup squash; hiccup stretch; death hit; compact collapsed death.

The production source and deterministic normalisation script live in
`Assets/Project/Art/Boss/`. The generated source is resampled to a 1280×1280 atlas containing
sixteen 320×320 cells, imported at 60 pixels per unit with bottom-centre pivots.

### Full-stride movement revision

The original movement row was replaced after review because it did not show both legs completing a
stride. The built-in image generation tool produced a dedicated transparent movement strip using
the approved atlas as the identity reference. Its four one-side walk frames are used in their
original order exactly as supplied, with no mirroring or regenerated poses. All twelve action and
death poses remain sourced from the approved original atlas.

---

## Round 1 — rejected as too cute

Generated with the built-in image generation tool after inspecting `AGENTS.md`, the current Solbebid prefab and sprite, `BossFight.cs`, `WeaponBoss.cs`, the redesigned heroes, and the approved space-mob pack. All three are static review candidates only.

### Shared production constraints

- A single full-body cutout on a genuinely transparent background.
- Polished soft-painted 2D sprite language: rounded colourful forms, dark-indigo outline, controlled highlights, faint painted edge texture.
- Compact silhouette readable at roughly 224 px tall on the current camera (the existing 4.8-unit boss is about 224 px at 1080p with the Game camera at z = -20 and FOV 60).
- Clear centre mass, hands/arms, face, and feet for later radial shot, slam, tantrum, rush, hiccup squash/tilt, recovery, and last-gasp chase animation.
- No text, ground plate, extra characters, generic fantasy armour, realistic anatomy, tiny greebles, dark indistinct mass, or effects hiding the body.
- Reference roles: current boss = history only and replaceable; approved mob scale sheet = visual language and hierarchy; Druid, Developer, Politician = rendering/style references.

### A — Hurricane Sleeves

Design Solbebid as a squat furious cosmic uncle/official with a compact barrel torso, blazing angry eyes, and two enormous curled sleeve-arms shaped like opposing cyclone spirals. The arms must read as powerful rotating masses without external effects. Use a clenched, front/three-quarter idle stance. Palette: cobalt, hot coral, cream, cyan eye glow, restrained violet. Keep shoulders, elbows, fists and feet distinct. Avoid literal tornado VFX.

### B — Storm-Wound Strongman

Design Solbebid as an angry compact space strongman with a tiny overdressed torso, huge asymmetrical forearms wound like colourful spring coils, swept-back white hair forming one clean wind crest, furious eyes, and comically small magnetic boots. Express the hurricane through wound-up rotational anatomy and pose, not external effects. Use a coiled anticipation stance and triangular silhouette. Palette: mustard coat, magenta spring arms, teal gloves and boots, pale warm face, white hair. Avoid generic superhero anatomy.

### C — The Petty Planet

Strong alternative interpretation: do not use hurricane arms. Design a furious pampered little man seated inside a compact living planetoid throne/body: a round coral-and-violet moon with chunky stomping legs and four short expressive mechanical glove-arms. His open cockpit face glares as if the player personally ruined his evening. Give the planetoid a bold equatorial ring/collar that can telegraph radial bullet bursts; the body must squat for a slam, tilt for hiccups, and lean into a rush. Palette: coral, violet, cyan cockpit light, cream gloves, acid-yellow accents. Avoid a generic robot or UFO.

### Self-review

- **A:** Strongest lyric read and furious face. The sleeve spirals remain identifiable at game size, though the wide silhouette will need disciplined arm arcs in Phase 2.
- **B:** Clearest rush/attack anticipation and best separated limbs. The spring arms communicate stored rotational force without relying on VFX.
- **C:** Clearest overall mass at actual size and strongest radial-shot logic. Most distinctive space alternative; four hands add animation work but remain chunky and readable.
- All three retain visible faces and body masses at actual-size and silhouette views. No candidate depends on tiny surface detail or surrounding effects to explain the concept.
