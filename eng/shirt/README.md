# The two shirts

These scripts make `men.glb` and `women.glb` of the website: linen shirts, cut from real pattern pieces and sewn. The bodies only give the cloth its shape while it is draped. The website shows the shirts alone.

**Sources, both CC0**

- Bodies: [Human Base Meshes](https://www.blender.org/download/demo-files/) by the Blender Foundation, realistic man and woman.
- Linen: [Rough Linen](https://polyhaven.com/a/rough_linen) by Poly Haven, colour, relief and roughness.

Neither is stored here. Download them, then set `BODIES` to the path of `human_base_meshes_bundle.blend` and `LINEN` to the folder with the linen pictures.

Blender 5.3.1 runs headless, one process at a time, from this folder.

    B=/Applications/Blender.app/Contents/MacOS/Blender
    $B -b -P prep_body.py -- men        # body at subdivision 0 and 1, arm weights, measurements, closed eyelids, trousers / skirt
    ./run2.sh men                       # build2.py + 8 simulation stages -> work/men_s8.blend   (about 6 minutes)
    ./final2.sh men                     # finish2.py (export) + check + renders on white and black linen + out/men_sheet.png

The same with `women`. `./run2.sh men 4` restarts at stage 4 (1 sew, 2 sew2, 3 hang, 4 lower1, 5 lower2, 6 comb,
7 settle1, 8 settle2). `finish2.py -- men s8 --preview` skips the export.

## What is in `out/`

* `men.glb`, `women.glb`: three meshes named `shirt`, `body`, `clothes`. POSITION, NORMAL and COLOR_0 (8 bit,
  ambient occlusion of everything together, 1 = open) on all three; TEXCOORD_0 on the shirt only.
  glTF axes: +Y up, front +Z, wearer's left +X, metres; x = 0 on the centre line, y = 0 at the lowest point of the hem.
* `men.zones.json`, `women.zones.json`: embroidery zones (same names as before, new numbers), panels, mesh sizes.
* `men.blend`, `women.blend`, `renders/`, `men_sheet.png`, `women_sheet.png`.

## How it is made

| file | role |
|---|---|
| `prep_body.py` | appends the body, bakes subdivision level 1 (collision, hands) and 0 (head), recentres, measures neck / arms / girths, makes arm weights, closes the eyelids, builds the trousers or skirt |
| `body2.py` | arm centre line from the measurements; lifting and lowering the arms by blending a rigid rotation about the shoulder joint |
| `patterns2.py` | cutting patterns for these two bodies, first placement of the panels, the fitted neck ring, zones |
| `build2.py` | collision body: final arm angle, armpit opened (hidden part only), arms lifted for sewing; panels placed and sewn |
| `sim2.py` | one cloth stage per run; cloth settings are fixed inside a stage, only gravity, arm angle and the cuff carriers move |
| `finish2.py`, `person2.py`, `cord2.py` | weld, smooth, placket and buttons or cord and tassels; visible skin only; clothes; ambient occlusion; export |
| `glb8.py`, `glbinfo.py` | COLOR_0 to 8 bit; what is inside a GLB |
| `render2.py`, `tex2.py` | check renders with the scanned linen; transparent test embroidery from the zones file |

## What makes it work

* **Collar / neck band and cuffs are placed, not simulated.** The neck ring is fitted round the base of the neck for
  the band's exact length; the cuffs are round bands on the wrists, carried by hook objects while the arms move. The
  cloth is sewn to them and hangs from them. Simulated bands stretched, hooked over the jaw or the hand, or fell back.
* **Arms**: lifted 40 degrees above the final pose for sewing, then lowered in two runs. The final pose is the body's own
  pose turned a few degrees inward (men 13 degrees from the body, women 13).
* **The hidden collision copy is altered, the visible body is not**: its armpit is opened by up to 18 mm so cloth is not
  trapped, and it ends above the jaw and below the knee.
* **Trousers / skirt are collision objects too**, so the hem lies on them.
* **Only the skin that can be seen is kept** (head, neck, upper chest, hands, wrists), and within that only faces not
  covered by shirt or clothes; so no layer lies under the shirt to cut through it or to spoil the ambient occlusion.
* Things that did not work: cloth settings changed between frames (restarts the simulation); editing the cloth mesh
  between frames (same); rests under the cuffs (they snag the shirt body or the cuff slips over them); a much heavier
  "combing" gravity (drags cuffs and collar); removing the jaw from the collision body (the collar hooks on the cut).

## For the website

    python3 cuffs.py out/men.glb out/men.lifted.glb
    $B -b -P light.py -- $PWD/out/men.lifted.glb $PWD/out/men.light.glb .3
    $B -b -P light.py -- $PWD/out/women.glb $PWD/out/women.light.glb .3
    python3 pack.py out/men.light.glb ../../src/ManagedCode.Vizerunok.Site/public/shirt/men.glb
    python3 pack.py out/women.light.glb ../../src/ManagedCode.Vizerunok.Site/public/shirt/women.glb
    python3 linen.py "$LINEN/rough_linen_diff_2k.jpg" linen.png

`cuffs.py` brings the gathers of the men's sleeves back outside the cuffs; the women's shirt does not need it.
`light.py` takes the shirt out of the scene, keeps 30 % of its triangles and gives them the light and shade of the full model.
`pack.py` stores the numbers as short integers, which makes the files a third smaller, and lightens the deepest folds.
`linen.png` and the relief picture are then reduced to 1024 px and saved as `linen.webp` and `linen-relief.webp`.
`src/scripts/shirt.js` knows where the embroidery lies: its `CUTS` repeat the numbers of `out/*.zones.json` in centimetres.
