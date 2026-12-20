# Verifying Wildform

The checks below run in Unity 6000.3.10f1. Open the project and use the **Wildform** menu outside Play mode. The Windows build runs the rules, growth, local aspect, contact, movement, serpentine flight and named attachment checks.

## Reproducible editor checks

| Menu action | What it checks |
| --- | --- |
| Validate growth system | 122 upgrades, five ranks, 14,762 ordered pairs of different traits, slot replacements, the example sequence, history branching, invalid saves, the 30-, 84-, 96-, 105- and 119-entry legacy saves, earlier saves with 50, 65, 78 or 80 path slots, 1,024 seeded designs and the menu tile mapping. All 87 specializations are checked for eligibility, upgrades, conflicts, save round trips, undo, redo and independence from other paths. |
| Check all aspect designs | Compare vertex positions on 15,540 models across all five Aspect ranks at every base rank, plus all eligible specializations at rank five. Verify local ownership and a moving pose for each combination. The check ignores color and material when testing whether shapes differ. |
| Check part aspects | Verify the ownership and rank of every painted surface, then bake idle, slow and fast poses on 89 individual parts and 20 fully equipped forms. The rules test covers 13,350 combinations of part, base rank, element and aspect rank. It checks incompatible targets, replacements, history, migration and recipe cleanup. |
| Check specialization models | Compare each of 435 successive ranks with its previous shape, vertex colors and pattern settings. Bake an animated pose for each and reject empty meshes or invalid positions. |
| Check part growth | All ranks of Many eyes, Jointed legs, Thread legs, Tentacles and Grasping arms. All 120 body, head and neck rank choices, 48 skull and neck pairings, mane coverage at ranks 1, 4 and 5, Unicorn hair length and tip movement, flight joints and growth sequences for each profile, every tail type, Shell, Grasping arms, Feather wings, Veil fins and Puffer spines. |
| Check ground contact | 77 designs including the twenty starting forms, the starter blob, seven winged builds and 49 leg and foot pairings. The test bakes 1,848 idle, slow and stopping poses. It checks that a support point stays within 0.002 Unity units of the stage or the swimmer's current height. Each legged design must lift a foot. |
| Check movement | 78 designs, 50,544 animation frames and 5,500 skinned mesh samples. Each rig goes from idle to slow to fast and back to idle. The test checks breathing, the speed of loaded soles, the number of suspensions per gallop, continuous support on pillar, thread and sprawling legs, body waves, mantle contraction, lift, wing stroke and settling after landing. It includes the twenty forms, every leg type with and without wings, legless fliers, fins and the starter. Two crowded builds check clearance between rear toes and front heels. Each wing family flies from the Snake's low stance, and a separate comparison measures open and folded span across all five ranks on the starter body. |
| Check serpentine flight | Seven designs with all three wing families, short and long bodies, and both legged and legless forms. The test measures two axes of travel and the delay along the spine over 840 flight frames, then verifies that pitch and vertical displacement clear on landing. It reads the deformation buffers used for rendering. |
| Check attachment clearance | The twenty forms and 72 deterministic mixed designs at eleven poses each, including four at fast speed. The Windows release checks the 20 recipes for intersections. |

The contact check also inspects the entire mesh of each starting form during the gait test and every equipped ability. It checks 4,422 whole-mesh poses for non-finite vertices and points more than 0.002 units below the stage. The undulation shader changes horizontal position on the ground. When a sinuous body is airborne it also moves the surface vertically. A baked mesh alone excludes that final deformation.

The movement check follows the legs at 60 Hz from the first step to the last. It subtracts the ankle's roll around the contact point before measuring forward slip. Over 0.035 units of cumulative forward drift during a support interval fails the check. During a steady gait, successive flat-foot samples must advance in the same direction at the same speed within 0.01 units per second. For undulating bodies the check also verifies the shader has a shoulder weight for every vertex. All weights must be zero when there are no wings.

### Verify a recipe

1. Start with a blank creature. Press **I** to open Recipes.
2. Choose a form with **A / D**. **Find next part** takes you to an upgrade. Set its rank and reopen the recipe with **I**.
3. Follow the remaining rows. Remove unlisted upgrades. The guide shows **Exact match** and the Forms panel checks the matching portrait.
4. Save and reload. Try changing the neck, switching the feet and undoing both changes. Use **1 / 2 / 3** to compare idle, slow and fast. Follow the [movement guide](Motion.md) to check each animation and drag to inspect the underside.

The rule check follows these suggestions from the blank creature and each existing form to every target. The part growth check also reconstructs all twenty forms in reverse catalogue order, one rank at a time. After a save round trip it compares vertex positions, triangles, colors, bone names and skin weights with the preset and verifies the joint indices and weight sums. The [field guide](FieldGuide.md) lists all 254 rank assignments across the twenty forms.

### What the tests cover

The intersection test compares distinct tracked attachments after skinning. Both mane types may brush ears, crowns, mantle fins and upper legs. The ground check still measures the entire mane. The torso has to overlap the tissue around limb roots. Overlapping fur, feather layers, same-trait pairs and some small details are outside this check. These are sampled poses and combinations. The tests cannot establish clearance for every possible design or every instant of an animation.

## Camera and auto-rotate

1. Load **Dragon**, press **3** to fly, then zoom all the way out. Tilt up from underneath and turn on **Auto-rotate**. Watch a full 30-second orbit. The body and both wings should stay visible from the side and rear. Repeat with **Pterodactyl** from above.
2. Press **Tab** to hide the interface. Press **O** to stop and again to resume. Zooming should preserve the rotation and tilt. Drag, use the arrows or move the right stick to take control. Press **C** to restore the suggested view.
3. Use **Options** on a controller to start and stop rotation. Check that the switch beside the movement buttons reflects the change. Toggle rotation during a growth replay and verify that the replay continues.
4. At default zoom, watch the tail tips from behind **Crocodile** while walking, **Lion** while running and **Giraffe** while galloping. Check both the designer and the hidden interface.

An earlier angle sweep sampled 24 headings and 11 elevations on the previous 18 starting forms and three custom winged designs. It covered the designer at 16∶9 and 4∶3 at default zoom and full zoom-out, plus 16∶9 with the interface hidden at default zoom. The old far plane cut through or hid the model in 7,465 of 27,720 views. The adjusted camera kept the sampled vertices within the visible area in all 27,720 views. A separate sweep checked 29,160 frames while orbiting at 120 degrees per second.

## Reef and profile checks

The focused aspect run compared 900 models across the six reef parts and 270 models across the nine new paths. Each model passed the geometry, ownership and animated-pose checks. The attachment run checked 92 designs at 11 poses each, including a disc body with puffer spines and membrane wings and a legged body with a fan tail.

An isolated Windows player passed 76 checks at each of 1600 × 900 and 1024 × 768. It selected both fish, opened their recipes, grew Moon on their new parts, tested undo and redo, reloaded a journal slot and grew all nine new paths to five before lowering each parent. These tests used the designer commands and separate save slots.

For a visual comparison, run **Wildform → Render aspect comparisons**. The upper row of `Reef.png` shows the starting forms. The lower row adds Moon to the Angelfish fins and tail and Frost to the Pufferfish spines and tail. In `Profiles.png` the columns show parent ranks one, three and five, then path ranks two and five. The rows show Runner’s frame, Humped back, Ray body, Battering dome, Viper head, Jackal head, Cobra hood, Swan neck and Bull neck.

## Earlier Lion and mane checks

To compare the two mane styles, load **Lion** and raise **Back → Mane** from four to five. Check the lower edge from the front and the shoulder from the side. Then load **Unicorn**, compare **Flowing mane** at three and five and press **3** to gallop. The tips lift behind the crest and settle when you return to idle with **1**.

The following checks were run during the mane update.

- A sweep of 92 designs sampled 65 poses per design, including movement, stopping and the equipped back ability. No mane vertex fell more than 0.002 units below the stage in the 5,980 samples.
- A second pass followed the Lion from idle through walking and bounding, then back to idle. Its tail cleared the other tracked attachments in all 180 frames sampled at 60 Hz.
- Rendering the starting forms again reproduced the 16 earlier portraits other than the Unicorn pixel for pixel. The catalogue update changed only the two mane illustrations, the two new specialization tiles and the Unicorn and Lion portraits.

## Serpentine flight playback

In addition to the editor check, the flight test evaluated skinned vertices with the shader’s vertical offset and cross-section rotation during launch, flight, landing and a second launch. It sampled 1,474 poses across 20 combinations, including maximum length with small wings and folded legs. No sample crossed the platform by more than 0.002 units. These checks cover the tested combinations and phases.

The 60 fps Windows preview in `Wildform-Skyflight.mp4` shows five combinations. The first starts with the Snake recipe, raises Long body and Tapered tail to five, and adds Feather wings at five. The other examples use Membrane wings, Veined wings, a legged body and a blank elongated body with small wings.

## Aspect design checks

The geometry test compares the unpainted vertex positions of each upgrade against its 30 element and rank combinations. It also compares those 30 shapes with one another. It checks 13,350 models across the five base ranks and 2,190 models covering the 73 eligible specializations. A separate render review can check all 2,670 combinations at base rank five. The comparison sheets use a close camera fitted to the selected part, so scale can change between cells.

The part check also compares a plain Paddle tail with every Frost rank. It checks that the same rows carry the ice caps, that the original plates give way to ice at rank III, that rank IV adds facets and that only rank V has a transparent wake. The comparison renderer saves all six stages of the basic Thick tail and its five paths in `Paddle.png`.

An earlier floor study sampled every rank-five part and element pair, then each of the 17 presets available at the time with every eligible part set to the same element. It covered 600 builds in 12,000 idle, slow and fast poses. The check measured skinned vertices with a local Aspect and allowed the same 0.002-unit tolerance as the contact test. The final shader displacement of flames, clouds and other moving surfaces is outside the measurement.

An isolated Windows test player passed 62 checks at both 1600 × 900 and 1024 × 768. These included opening Aspects with a keyboard and a virtual gamepad, switching a lotus to a night lily, undoing a removal, saving and reloading a mixed design, following a recipe to restore Mossbell’s Bloom ears and changing a wing specialization while retaining Moon. The tests used virtual inputs and designer commands. A physical controller was not tested.

## Previous checks for part aspects and color inheritance

The base colors of Sinuous and Segmented match the plain creature at each rank. A comparison of the 17 previous forms found matching mesh, color and three-pose digests on 16 forms including Snake. Butterfly now uses the new pigment traits and pearl markings. Its wing shape comes from the Mosaic wings specialization. Its color and spots come from the selected traits and marking.

The Windows test player passed 63 checks at both 1600 × 900 and 1024 × 768 using virtual keyboard, mouse and gamepad input. Tests included assigning Fire at rank five on a rank-one tail, raising the base independently, swapping to Frost, undoing the swap, giving a horn its own Storm effect, choosing between targets, saving and reloading, clearing one effect and returning to a recipe match. A physical gamepad was not tested.

The 56-second preview in `Wildform-Aspects.mp4` shows all six effects and the new Snake and Butterfly pigment choices in the designer. It runs at 60 frames per second.

## Earlier player checks for additional forms

The test player uses a separate product name so its inputs and save slots are isolated. The Windows release uses the original project settings. Capture and input scripts are kept outside the production Assets folder.

For the previous Butterfly, Mossbell and Pterodactyl release, the test player passed 52 checks at each of 1600 × 900 and 1024 × 768. The checks cover keyboard, mouse and virtual gamepad navigation, preset selection, flight, undo and redo, path changes, journal saves and reloads, all four aura choices and rebuilding all 17 forms from the recipes. The physical gamepad was untested.

The 14 earlier forms matched their pre-expansion SHA-256 digests for vertices, colors, triangles and three baked movement poses. The seven chapters in `Wildform-Arcana.mp4` show the new presets and four custom variations. The film runs for 49 seconds at 60 frames per second.

The earlier five-form expansion passed 94 checks at each of 1600 × 900 and 1024 × 768. The test navigates the last two rows of portraits, uses a controller to select Giraffe and Crocodile, selects Hummingbird with a mouse, switches to Hover, loads all five new forms, lowers and restores each specialization, saves and reloads the results and reconstructs all fourteen forms through recipe navigation. The final portrait and single-path layout changes received a repeat of the 80 input, save and selection checks at both sizes. Tests used Unity virtual input devices and the same designer commands as the interface. Physical controllers were not tested.

For each of the original nine forms, the test captured the starting mesh positions, triangle indices and vertex colors, then sampled the animated mesh after 92 simulation steps at each of the three speeds. SHA-256 digests of this data matched the previous release for all nine forms.

The 35-second `Wildform-Wildlife.mp4` shows the five forms added in that expansion in the designer at 60 frames per second. Press **F** to open the same portrait grid and **I** to inspect the current recipe.

## Earlier movement and player checks

These measurements describe the previous locomotion release, before specializations were introduced.

- The Windows player passed 99 input checks at each of 1600 × 900 and 1024 × 768. Virtual keyboard, mouse and gamepad inputs exercised the three motion buttons, cycling and direct selection, changing speed with the interface hidden, navigation, ranks, slot conflicts, saving and loading, undo and redo, replay, orbit, zoom, selection of all nine forms, the recipe checklist and a manual Squid rebuild. The tests also verified a custom orbit survives edits. Physical controllers were not tested.
- A separate test used recipe navigation and 424 individual rank edits to build all nine forms from blank creatures. It checked the final ranks, starting camera angle, saving and loading, undo and redo. For idle, slow and fast it also aligned the starting phase, advanced each pair of rigs for 120 frames at 60 Hz, then compared every bone transform and 14 body-wave samples on each frame. The 27 motion comparisons matched within 0.000001. All 72 checks passed.
- The player sampled 882 poses across the nine forms, then 2,646 more poses with each of the three wing types on each form at rank five. No leg crossings, unexpected gaps in support or body, limb or tail penetrations beyond 0.002 units were found.
- For the Snake and Shark, the test player rendered 192 poses at 960 × 540, covering the original bodies and all three wing types. It compared each silhouette rendered by the shader with the same mesh bent on the CPU and drawn with the shader's wave disabled. The lowest intersection over union was 99.96%. This checks the projected shape, including the bend at the wing root. It does not measure lighting or surface detail.
- A separate test checked each of the 27 wing combinations at 78 points from rest through walking or swimming, takeoff, flight and landing. It found no intersections in 54,756 comparisons between wings and other tracked attachments. Of those, 10,152 required a more detailed surface check.
- The same 78-pose sequence on the nine forms and 72 mixed designs checked 1,138,800 pairs of tracked attachments. Of these, 46,374 needed triangle tests. No crossings were found.
- A wing and tail test combined all five ranks of Spirit tails with all five ranks of each wing type, first on the starter and then on a body with Raised chest 5, Thick neck 3 and Pillar legs 3. All 150 combinations passed at 78 poses each. This included 187,200 pair comparisons and 69,920 detailed surface checks. Another 26,832 comparisons covered the nine forms with Feather wings 5 and Spirit tails 5.
- Another test varied wing rank from one to five across the nine forms and three wing types. It checked the flight label, stroke amplitude, height and return to ground or swimming across 135 combinations and 85,050 updates. It inspected 11,850 skinned meshes, including every frame of the 15 winged Snake sequences. Each combination cleared the floor and reached flight.
- An additional 92,016 updates tested repeated changes of speed at 24, 60 and 240 Hz on the nine forms. The test recorded changes in wing, knee, hock and other joint angles, sole positions, segment lengths and height. These are animation timing checks and do not measure rendering throughput.
- An extra set of 5,022 full-mesh poses used 72 dense combinations and nine variants of the starting forms. Examples included a winged Unicorn, a Dragon with a trunk and a Squid with walking tentacles. Another 2,430 poses covered fast movement and every equipped ability on the nine forms. No vertex passed below the stage by more than 0.002 units in these sets.
- In the designer, each starting form went from idle directly to fast. The test added wings where absent, changed color, swapped the wings for fins, undid the swap, began landing, took off again and returned to idle. The player checked 1,233 mesh samples during these sequences.
- At both 1600 × 900 and 1024 × 768 the player checked 3,276 views at the default zoom. It tested 14 angles, 13 poses per creature and the camera with and without the interface. All projected silhouettes stayed inside the visible area and clear of the top and bottom control strips. The projection included the displacement used by the snake and swimming shaders. Manual zoom can crop a close-up by design.
- A denser camera test covered 24 directions, 12 elevations and ten poses per creature, in 16∶9 with the interface hidden and 4∶3 with controls. Of 51,840 views, some of the rear angles clipped a running Kitsune or put the jetting Squid behind the controls. After adjusting the view for the trailing brushes and mantle surge, all 11,520 repeated views of those two forms passed.
- The larger stance test varied body shape, length, bulk, legs, feet, tails and sampled head and neck ranks across 1,008 designs. One pass sampled steady gaits at fixed phases. Another advanced the rigs at 60 Hz through idle, slow, fast and stopping. Each pass inspected 42,336 poses and 407,988 limb pairs. Across both passes there were no leg crossings, missed required supports, unexpected gaps under the belly or body, limb or tail points more than 0.002 units below the stage. During the live pass 40,020 of 41,580 legged poses had a planted sole. Runs with suspension allow all feet to lift.
- The standalone videos use the same in-place animation as the player. The 90-second `Wildform-Locomotion.mp4` has nine ten-second chapters. For each of the 5,400 frames the test projected the skinned vertices through the camera, including lateral undulation, to check for cropping. The ten-second `Wildform-Gaits.mp4` shows the same sequences side by side. Both silent H.264 videos decoded at 1920 × 1080 and 60 fps without consecutive duplicate frames.
- The separate ten-second `Wildform-Custom.mp4` shows nine [custom examples](Motion.md#try-the-custom-examples), including wingless versions of the Dragon and Phoenix. The video combines another 5,400 frames rendered at 1280 × 720 into a 1920 × 1080 grid at 60 fps.

## Release verification

Check the player log for startup exceptions and compare the compressed Windows files and source files with the release using SHA-256. Include the quick start guide, MIT license and Inter license in the Windows archive. Exclude capture scripts, debug files and the generated Library folder.
