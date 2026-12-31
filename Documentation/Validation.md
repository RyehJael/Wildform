# Verifying Wildform

The checks below run in Unity 6000.3.10f1. Open the project and use the **Wildform** menu outside Play mode. The Windows build runs the rules, growth, local aspect, contact, movement, serpentine flight and named attachment checks.

## Reproducible editor checks

| Menu action | What it checks |
| --- | --- |
| Validate growth system | 119 upgrades, five ranks, 14,042 ordered pairs of different traits, slot replacements, the example sequence, history branching, invalid saves, the 30-, 84-, 96-, 105- and 119-entry legacy saves, earlier saves with 50, 65, 78 or 80 path slots, 89-, 94-, 97-, 99- and 100-slot share codes, migration of retired wing, crest, elemental and botanical styles, 1,024 seeded designs, 1,024 randomized modular designs and the menu tile mapping. All 84 specializations are checked for eligibility, upgrades, conflicts, save round trips, undo, redo and independence from other paths. |
| Check base stage shapes | Check 376 transitions on the 94 physical parts and eight on the Hatchet and Twin crest styles, plus four on Ridge plates with full Orchard. On Velisca, check 32 more transitions across the base stages and Orchard ranks of Frilled ears, Beak, Barbels and Gill frills. On Nereth, check 40 transitions across five pairs of base and Aspect sequences. On Vaulith, compare each part at all five base stages, then vary Ray body, Jackal head, Crescent wings and the five Lightning paths separately. On Iskella, compare 92 transitions across eleven parts, two styles, five Frost settings and five Snowfall settings. Check that each part exposes at most three Details and that all recipe edits use visible controls without color adjustments. Where vertex counts match, the test removes position and scale on each axis before comparing the fitted vertices. |
| Check shell growth | Compare width, length, depth and belly coverage for both profiles, verify growth against the preceding mesh and round-trip the design codes. Check fins with Plated shell and pillar legs with Thorn shell and Fire. |
| Check shell aspects | Grow six Aspects and twelve paths across both profiles and all three styles. Require 540 distinct solid meshes, complete shell ownership, a fitted underside, no natural plates or rim, finite poses, working growth transitions and valid share codes. Compare front and side silhouettes for every pair of mature designs on the same shell, with a maximum mean overlap below 90%. |
| Render shell aspects | Compare the six mature Aspects and their twelve paths on Ancient Tortoise and Sea Turtle. A third sheet shows Mossbell at all five ranks of each Aspect. |
| Render shell portraits | Render the twelve paths for each of the six profile and style combinations in the creator. |
| Render shell stages | Render Ancient Tortoise and Sea Turtle at all five stages, plus front, side, rear, top and underside views of the adults in `Builds/Aspects`. |
| Check ear aspects | Compare all 720 stages across eight profiles. On Fan ears, check that the folds meet at the socket and the original ear cup is gone. |
| Check fan ear shading | Render each mature branch with the perspective camera. Small rounding errors in the branch ID must leave the image stable, while changing to a different ID must change the shading. Requires graphics support. |
| Render fan ear aspects | Show front and rear views of all six Aspects and twelve branches, plus the natural ear and all five Aspect ranks. |
| Check skin aspects | Compare all 720 stages by mesh geometry, round-trip each design, sample the top and side outlines of all 144 mature profiles across 36 sections on the same body and bake 48 movement poses. Check that fur can grow between tiers, paths and families without its roots jumping. Compare the sculpted vertices on both flanks and the underside against the original mesh. Check the coverage on moving legs. Check the roots on Vespertine with and without armor, claws and Bloom, then swap in hooves. Growth validation also checks migration from each retired Affinity and style. |
| Check surface stages | Render the 25 skin, marking and trait entries. Compare 100 consecutive stages at the same angle. The check saves one sheet per category and flags transitions with fewer than 64 pixels changing by more than five levels in any color channel. It requires graphics support. |
| Check aquatic attachments | Test all six Aspects and twelve paths through their five stages on Barbels, Veiled fins and Forked tail. Compare the mature silhouettes at rest and in motion. |
| Check all aspect paths | Build each of the 12 paths at every stage on 65 parts. Check ownership, distinct geometry and motion data. Bake an idle and moving pose for each of the 3,900 choices. |
| Check mane aspects | Compare the solid hair at all five stages of every Aspect and path on both mane types. Bake 540 poses across 180 designs at the start, midpoint and end of growth. Check the moving locks, coverage, attached effects and the original Aurora trail. |
| Validate modular anatomy | Bake original and edited models, count leg sockets, compare segment pitch and girth, verify the final increments of stance, leg spacing, neck rise, palm width, beam reach, brush length, tip curl, eye opening, fur length and mantle width, exercise all styles at the first stage, check motion samples, follow long manes through gait changes and verify a material edit reuses the current mesh. The growth rules also check all modifier bounds, typed command tokens, exact replays, recipe navigation and the host callback. |
| Validate recipe replay | Test the 38 forms and the blank creature as both starts and targets across 1,521 routes. Rebuild every intermediate save from an encoded edit. Compare the recipe guide with the saved state and replay the active history. |
| Check all aspect designs | Compare vertex positions across all five Aspect ranks at every base rank, all eligible specializations at rank five and the three whale targets on the complete animal. Verify local ownership and a moving pose for each combination. The check ignores color and material when testing whether shapes differ. |
| Check wing aspects | Test 90 Aspect and path stages each on Feather wings, Membrane wings, Crescent wings and Veined wings. Let each pair fold before measuring the next stage at rest. Check takeoff, growth and flight, then test landings with selected paths including Tempest and Lightning on Crescent wings. Compare all 153 pairs of mature Crescent wing silhouettes without color or animation. |
| Render Crescent wing aspects | Refresh the twelve branch thumbnails and render the [comparison sheet](Examples/Crescent-Wings.jpg) to `Builds/Aspects/Crescent-Wings.jpg`. Each row shows one Aspect and its two branches on the same flight frame. |
| Check part aspects | Verify the ownership and rank of every painted surface, then bake idle, slow and fast poses on 65 individual parts and 25 fully equipped forms. The rules test covers 9,750 combinations of part, base rank, element and aspect rank. It checks incompatible targets, replacements, history, migration and recipe cleanup. |
| Check specialization models | Compare each of 420 successive ranks with its previous shape, vertex colors and pattern settings. Bake an animated pose for each and reject empty meshes or invalid positions. |
| Check part growth | All ranks of Many eyes, Jointed legs, Thread legs, Tentacles and Grasping arms. Verify chest lift relative to the pelvis, eight animated arm tips and restoration of all five pairs when the web is removed. All 120 body, head and neck rank choices, 48 skull and neck pairings, mane coverage at ranks 1, 4 and 5, Unicorn hair length and tip movement, flight joints and growth sequences for each profile, every tail type, Shell, Grasping arms, Feather wings, Veil fins and Puffer spines. |
| Check ground contact | 82 designs including the 25 starting forms, the starter blob, seven winged builds and 49 leg and foot pairings. The test bakes 1,968 idle, slow and stopping poses. It checks that a support point stays within 0.002 Unity units of the stage or the swimmer's current height. Each legged design must lift a foot. |
| Check movement | 87 designs, 56,624 animation frames and 6,530 skinned mesh samples. Each rig goes from idle to slow to fast and back to idle. The test checks breathing, the speed of loaded soles, the number of suspensions per gallop, continuous support on pillar, thread and sprawling legs, body waves, vertical fluke travel and shoulder stability, mantle contraction, lift, wing stroke and settling after landing. It includes the 25 forms, every leg type with and without wings, legless fliers, fins and the starter. Two crowded builds check clearance between rear toes and front heels. Each wing family flies from the Snake's low stance, and a separate comparison measures open and folded span across all five ranks on the starter body. |
| Check serpentine flight | Seven designs with all three wing families, short and long bodies, and both legged and legless forms. The test measures two axes of travel and the delay along the spine over 840 flight frames, then verifies that pitch and vertical displacement clear on landing. It reads the deformation buffers used for rendering. |
| Check attachment clearance | The 23 Realistic and 15 Mythical forms, six maximum eye and ear settings, four Dragonfly feeler designs, 14 Octopus and Gorilla combinations with additional equipment and 72 deterministic mixed designs at eleven poses each, including four at fast speed. The Windows release checks all 38 recipes for intersections. It also checks every mane stage on Octopus, every [Puffer spines stage](Examples/Puffer-Spines.jpg) on Pufferfish and every shell stage on Mossbell, Ancient Tortoise and Sea Turtle. On Vaulith it also checks the plain parts, Storm, Tempest and the first Lightning stage on the horns. On Iskella it checks the plain parts, Frost and the entire Snowfall progression on the train. |
| Check extended proportions | 31 designs and 481 skinned poses covering every eligible neck, leg, tail and wing type. The test exercises the six maximum sizes together, floor clearance, flight and landing, buoyancy, traveling waves, and malformed or orphaned size data. |

The contact check also inspects the entire mesh of each starting form during the gait test and every equipped ability. It checks 5,442 whole-mesh poses for non-finite vertices and points more than 0.002 units below the stage. The undulation shader changes horizontal position on the ground. When a sinuous body is airborne it also moves the surface vertically. A baked mesh alone excludes that final deformation.

The movement check follows the legs at 60 Hz from the first step to the last. It subtracts the ankle's roll around the contact point before measuring forward slip. Over 0.035 units of cumulative forward drift during a support interval fails the check. During a steady gait, successive flat-foot samples must advance in the same direction at the same speed within 0.01 units per second.

For undulating bodies, the movement check also inspects the shader inputs for the head, neck, wings, fins, frills and flower. It checks the symmetry of antlers and swept horns at rest. Each side must have a fixed skull attachment. Infused points may also move on their own joints under the head. The check compares the fitted vertices with the weighted transforms of those joints. To inspect the rendered motion, start with a blank creature, raise **Sinuous body** and **Antlers** to five and switch between slow and fast. From above, watch the distance between the tines as a bend passes under the rack. Repeat with **Spiked antlers** and **Palmate antlers**.

The movement check also tests **Snake** with Sprawling legs, Jointed legs and Slender legs with folded wings. It samples two points along the walking spine to check that the bend alternates sides and reaches the rear point later. It verifies that the shader leaves the solved soles in place and that the resting curve returns after stopping.

### Verify sharing

Load an older code with an Aspect on Body, Head, Neck, Eyes or Legs and a separate Aspect path on a tail. Verify that the tail keeps its element, rank and path after import and another save. The retired effects should be gone. Check that all five categories still offer their usual stages, styles and shape controls and that the Aspects tab skips them.

**Validate growth system** includes [transfer checks](../Assets/Wildform.Designer/Editor/TransferValidation.cs) for all 25 forms, the blank creature, undo and redo, incomplete and oversized codes, unknown versions, invalid ranks, and orphaned paths and aspects. The [proportion control checks](../Assets/Wildform.Designer/Editor/ProportionControlsValidation.cs) exercise eligibility, size limits, reset, undo, redo, sharing, replay and form navigation.

To check discrete edits manually, open **Water Dragon** and edit **Long body**. The starting length is 3.1×. Press plus once to reach 3.2×, then undo once to restore 3.1×. Hold plus to repeat, move the pointer off the button and verify that repetition stops. Each undo removes one tick. Press **Backspace** to reset and use **I** to find the recipe target. With **Sauropod**, change both neck length and stage. The Towering neck style should stay fitted.

Open **Dragonfly**, select **Body → Segmented body** and raise **Segments** from 12 to 13. The camera should keep its overhead angle as it fits the longer body. Undo and redo from the part editor, then hold plus on **Segment length**. Each tick should leave the segment count and camera angle alone.

1. On desktop, select Mossbell and press **J**. Choose **Export to clipboard** and paste the complete code into a text file.
2. Choose Dragon. Copy the code back and choose **Import from clipboard**. Check that Mossbell's flower and leaves return. Undo and redo once. The journal slots should be unchanged.
3. Delete the last character from the code and try importing it. The editor should report an invalid code and leave the creature and history intact.
4. Open the complete code in the web designer and export it again. Check that the code matches. Rotate and zoom the creature before requesting a portrait. Confirm that the image shows the whole creature without the editor and that the live camera keeps its view.

### Verify a recipe

1. Start with a blank creature. Press **I** to open Recipes.
2. Choose a form with **A / D**. **Find next edit** takes you to a part or setting. Set its rank and reopen the recipe with **I**.
3. Follow the remaining rows. Remove unlisted upgrades. The guide shows **Exact match** and the Forms panel checks the matching portrait.
4. Save and reload. Try changing the neck, switching the feet and undoing both changes. Use **1 / 2 / 3** to compare idle, slow and fast. Follow the [movement guide](Motion.md) to check each animation and drag to inspect the underside.

The rule check follows these suggestions from the blank creature and each starting form to every starting form. It also replays every variation from the basis listed in [Examples](Examples/README.md). The part growth check also reconstructs all 25 forms in reverse catalogue order, one rank at a time. After a save round trip it compares vertex positions, triangles, colors, bone names and skin weights with the preset and verifies the joint indices and weight sums. The [field guide](FieldGuide.md) lists the ranks, paths, aspects and proportion settings for the 25 forms.

### What the tests cover

The intersection test compares distinct tracked attachments after skinning. Both mane types may brush ears, crowns, mantle fins and upper legs. The ground check still measures the entire mane. The torso has to overlap the tissue around limb roots. Overlapping fur, feather layers, same-trait pairs and some small details are outside this check. These are sampled poses and combinations. The tests cannot establish clearance for every possible design or every instant of an animation.

## Modular anatomy and design codes

On [Velisca](Examples/README.md#velisca-the-veiled-orchid), check the six Orchard paths independently. Lower Orchard on Gill frills and verify the ear petals keep their shape. Raise Pairs on Barbels and check that the lip stays in place. On [Nereth](Examples/README.md#nereth-the-tideweaver), lower Orchard on the fins and verify that the forked tail and long ears retain their amber blades. Change the swimming speed and look for gaps at the tail joint. Follow the thirteen [variation files](Examples/README.md) from their listed starting forms and compare each final code with its preset.

### Results with Iskella

The [Iskella recipe](Examples/README.md#iskella) took 297 steps from blank. The thirteen variation files matched their presets after 2,446 edits. Recipe replay checked 180,984 steps on 1,521 routes between the 38 forms and the blank creature.

The [growth sheet](Examples/Iskella-Stages.jpg) shows how the natural wing vanes sharpen under Frost and narrow into branching quills under Snowfall. The [close-ups](Examples/Iskella-Details.jpg) show the curved bill, crest, wing, trailing plumage and feet. The checks covered 90 designs each for Feather wings, Plume crest and Train of plumes. Each of the latter two had 18 distinct mature outlines.

The plain, Frost and Snowfall forms passed eleven poses each. Lowering Snowfall one stage at a time on the train added five more designs, including the Frost tail on the fully enchanted bird. The eight designs passed 7,744 attachment pair checks, of which 1,101 required triangle tests.

### Results with Vaulith

The [Vaulith recipe](Examples/README.md#vaulith-the-thunder-harvester) took 171 steps from blank. All twelve variation files matched after 2,149 edits. Replaying all 1,444 routes between the 37 forms and the blank creature checked 164,190 steps. The longest route took 456 steps.

The stage check compared 532 transitions, including five ranks on each of Vaulith’s nine parts, three styles and five Lightning paths. It tested Crescent wings both plain and fully charged. The recipe used only visible Details and no pigment edits. The [stage sheet](Examples/Vaulith-Stages.jpg) shows the five plain parts that take Aspects, followed by Storm, Lightning and a close-up of the horns.

The [Aspect comparison](Examples/Vaulith-Aspects.jpg) shows the four combinations used to check horn height, wing continuity and tail symmetry. Those combinations and a first charge on the horns passed eleven poses each, covering 3,080 attachment pairs and 434 triangle tests. The standard Membrane wings and Crescent wings each passed growth, rest and flight checks for 90 Aspect and path stages. The Swept horns passed 90 stages with 18 distinct mature outlines.

The [Crescent wing check](../Assets/Wildform.Designer/Editor/WingAspectValidation.cs) projects the right wing onto the same grid for all 18 mature designs. It compares the area shared by two outlines with the area covered by either one. Storm and Lightning were the closest pair at 94.3% overlap. Compared with the plain wing, overlap ranged from 74.8% for Moon to 94.2% for Lightning. The [flight sheet](Examples/Vaulith-Wings.jpg) shows how the contours look on the full preset.

### Results with Nereth

The [shape checks](../Assets/Wildform.Designer/Editor/ShapeValidation.cs) exercised 394 settings across all 119 catalogue entries. These used 120 active controls, with two to four details per part. The token check covered 3,532 commands including both directions. A sample design using 99 simultaneous settings, a whale style and local Aspects fits in 439 characters with its WF1 prefix. A second layout includes reserved positions for older controls. It uses 505 characters with the original Aspect field and 411 with paths on every eligible part. Both crest styles exercise the 99-slot field. Each code also round-trips with a trailing Windows line break.

The same run rebuilt 1,369 routes between the 36 forms and the blank creature. It verified 152,669 individual steps including loads at intermediate states. The longest route took 456 steps. All eleven [variation files](Examples/README.md) matched their in-game designs after replaying the 1,978 edits in their step lists. The host owns the meaning of those changes in gameplay.

The 35 earlier presets retained the same vertex positions, triangle indices and vertex colors as in the build before Nereth. Skinned vertex positions matched after twelve idle frames and again after twelve fast frames at 30 frames per second. Nereth uses ten existing parts. Each offered two or three Details and produced five distinct base shapes in the assembled model. The Windows checks tested 57 designs at eleven poses each, covering 66,088 pairs of parts and 3,291 triangle tests. A separate pass on Nereth included the translucent fins and tail in all eleven clearance checks and found no conflicts.

The Aurelith check follows its skinned mesh through rest, walking, running and a return to rest. A second version replaces the glowing antlers with wings and compares the mane with and without Moon’s Aurora path. The polar ribbons belong to Aurora. Other paths have their own differently shaped wakes. The branch checks also import the earlier Aurelith and confirm that its old trail becomes an editable Aurora. The stance test checks that opposite values of **Lead step** lift opposite forefeet and that the resting poses converge at running speed.

The following comparisons were recorded on earlier builds, before the current stage and Aspect changes.

- Before and after adding Aurelith, all 255 earlier samples kept their codes, vertex colors and posed vertex positions at three speeds. The comparison includes the blank creature, 25 starting forms, 12 earlier variations, the 122 individual parts at stage three and all 95 styles at stage five. Positions were rounded to 0.00005 model units.
- The Aurelith stayed clear of the interface and inside the frame in 2,368 sampled views at 16∶9 and 4∶3, plus 240 frames while changing gait. These checks included the moving tips of the mane and the light trail, with the interface shown and hidden.

- Both Windows runtimes expanded 1,024 pairs of generated designs into the same 330,213 edits. The generator combined random designs with settings at both limits. It checked each command, focused recipe step, intermediate save and final design.

- The codes and sampled geometry of 243 original designs matched the earlier build, including the 25 named starting forms.
- The floor check covered 8,032 poses on 469 creatures. A separate check for loose manes sampled 5,692 poses on 309 designs. Both inspected skinned vertices with a 0.002-unit tolerance.
- A sweep through 757 models included combinations at both limits, every style on a low base stage and a group with the longest segmented bodies and twelve pairs of limbs. The largest sampled mesh had 481,297 vertices. Combinations near these limits can be expensive, particularly in a browser.
- The Windows test player passed 136 input checks at each of 1600 × 900 and 1024 × 768. Simulated keyboard, pointer and gamepad input covered fitting, held changes, undo and redo, shape resets, styles, Aspects, recipes, appearance controls and live history replay. These tests used virtual input devices.
- A render comparison fixed the shader clock and compared 880 images against their controls, including positive and negative steps, both limits and unchanged settings. These covered eyes, skin, markings, affinities and traits.

To inspect the changes, follow the [illustrated segment and color comparisons](Examples/README.md#shape-a-body). View the last two creatures in idle, slow and fast motion. Try both positive and negative adjustments and replace a body plan to check that shared dimensions survive the change.

## Blue Whale

**Wildform → Check whale aspects** checks 30 models for the Whale flukes style and 90 models on the complete whale. The latter cover three parts, six Aspects and five ranks. The check rejects repeated shapes, details without an owner, pigment on a different part and invalid animated vertices.

**Wildform → Render whale aspects** saves `Whales.png` and `WhaleParts.png` to `Builds/Aspects`. The columns in the detail sheet show Fire, Frost, Bloom, Storm, Moon and Sun. Read down each column for the flukes, flippers and dorsal fin.

To inspect the vertical stroke, press **F**, choose **Blue Whale** in the bottom right, and turn to the side. Press **2** and **3** to compare Swim and Burst. The [movement check](../Assets/Wildform.Designer/Editor/MotionValidation.cs) measures both halves of the stroke, limits sideways motion at the flukes and checks that the shoulders stay steady.

A separate run baked 1,548 poses on 115 designs, including the Blue Whale with additional parts and all 24 earlier forms equipped with Whale flukes. All sampled vertices were finite. A ten-second sample at each speed measured about 1.98 units of vertical travel at the fluke tips in Swim and 2.55 in Burst. Sideways displacement stayed below 0.06 units.

## Tall stance and flexible arms

The attachment test checked 218,845 pairs of parts across 110 designs. Of those, 7,024 needed triangle tests. Each new form was tested with seven combinations, including three types of wings, fins and tails, antlers and spines, and a mane with a plume tail. No tracked attachments crossed in the sampled poses.

A separate check added one rank-five upgrade at a time to Octopus and Gorilla, keeping every original trait. All 133 builds had finite vertices and cleared the floor within 0.002 units across 1,596 idle, slow and fast poses. This sweep checked ground clearance. The attachment test above checks intersections between parts.

To inspect the motion, select **Octopus** with **F** and switch between **Creep** and **Rush**. Watch the tips while the arms are planted. On **Gorilla**, add **Feather wings** and watch the shoulders during takeoff.

## Camera and auto-rotate

1. Load **Dragon**, press **3** to fly, then zoom all the way out. Tilt up from underneath and turn on **Auto-rotate**. Watch a full 30-second orbit. The body and both wings should stay visible from the side and rear. Repeat with **Pterodactyl** from above.
2. Press **Tab** to hide the interface. Press **O** to stop and again to resume. Zooming should preserve the rotation and tilt. Drag, use the arrows or move the right stick to take control. Press **C** to restore the suggested view.
3. Use **Options** on a controller to start and stop rotation. Check that the switch beside the movement buttons reflects the change. Toggle rotation during a growth replay and verify that the replay continues.
4. At default zoom, watch the tail tips from behind **Crocodile** while walking, **Lion** while running and **Giraffe** while galloping. Check both the designer and the hidden interface.

An earlier angle sweep sampled 24 headings and 11 elevations on the previous 18 starting forms and three custom winged designs. It covered the designer at 16∶9 and 4∶3 at default zoom and full zoom-out, plus 16∶9 with the interface hidden at default zoom. The old far plane cut through or hid the model in 7,465 of 27,720 views. The adjusted camera kept the sampled vertices within the visible area in all 27,720 views. A separate sweep checked 29,160 frames while orbiting at 120 degrees per second.

## Reef and profile checks

Before Body, Head, Neck, Eyes and Legs lost their Aspect options, a focused run compared 900 models across the six reef parts and 270 models across nine paths. Each model passed the geometry, ownership and animated-pose checks. The attachment run checked 92 designs at 11 poses each, including a disc body with puffer spines and membrane wings and a legged body with a fan tail.

An isolated Windows player passed 76 checks at each of 1600 × 900 and 1024 × 768. It selected both fish, opened their recipes, grew Moon on their new parts, tested undo and redo, reloaded a journal slot and grew all nine new paths to five before lowering each parent. These tests used the designer commands and separate save slots.

For a visual comparison, run **Wildform → Render aspect comparisons**. The upper row of `Reef.png` shows the starting forms. The lower row adds Moon to the Angelfish fins and tail and Frost to the Pufferfish spines and tail. In `Profiles.png` the columns show parent ranks one, three and five, then path ranks two and five. The rows show Runner’s frame, Humped back, Ray body, Battering dome, Viper head, Jackal head, Cobra hood, Swan neck and Bull neck.

### Puffer spines

Run `Wildform.EditorTools.AttachmentValidation.CheckPufferSpines` to test the spines against other attachments through eleven poses. This covers Pufferfish, a four-legged walker, each wing and fin type, and the mixed designs that have Puffer spines. The release check also tests every pair of attachments on Pufferfish at each spine stage.

Compare the [five stages](Examples/Puffer-Spines.jpg) from the side and end-on. Look for a widening patch on the starter body, openings for both fins on the fish, and a lower row between the walker's shoulders and hips.

## Crown Aspects

**Wildform → Check crown aspects** builds all seven base parts and twelve variants. It grows each of the six Aspects and both paths through all five ranks. The solid geometry must change at each step. The test excludes floating effects and ignores color when comparing outlines. At rank five, it compares each outline at rest and in fast movement with all 17 others on the same anatomy. It also compares changes in the local rotations of the articulated parts. The existing Starfall Palmate crown keeps its fixed rack, light pools and falling gold.

Run `Wildform.EditorTools.CrownAspectValidation.CheckBlades` for the three [blade crest profiles](Examples/Blade-Crest-Stages.jpg) alone. The check projects solid mesh triangles without material effects, normalizes the scale and averages the overlap of the resting and fast-travel poses. The 252 transitions include the step from each mature Aspect into the first rank of each path. Adjacent ranks must overlap by less than 92% and distinct rank-five forms by less than 90%.

All 270 designs and 459 pairs of rank-five silhouettes and poses passed. Caldera and Daybreak on the Twin crest had the highest rank-five overlap at 71.9%. Glacier on the Twin crest had the highest adjacent overlap at 85.2% between ranks four and five. Compare the [Blade](Examples/Blade-Growth.jpg), [Hatchet](Examples/Hatchet-Growth.jpg) and [Twin](Examples/Twin-Growth.jpg) silhouettes. **Wildform → Render blade crest portraits** refreshes the matching catalogue tiles, including the preset portrait.

Before the blade crest update, all 1,620 designs passed. The closest of the 2,754 rank-five pairs was Snowfall and Daybreak on the basic horn, with 77.4% mean silhouette overlap across the two views. A separate check compared the original and revised tier-five Starfall Palmate triangles, colors and skinned coordinates at three poses on the same equine head. The sampled data matched exactly.

A further 972 sampled poses covered the 324 rank-five designs at rest, during travel and after settling, with varied Crown length, spread and style ranks. No sampled Crown vertex crossed the ground before shader motion. These checks cover the sampled hosts and settings.

**Wildform → Render crown portraits** refreshes the 216 path thumbnails. Switch between the single, spiral and forked horn with the same Aspect to check that the preview follows the active style.

## Tail Aspects

**Wildform → Check tail skin** inspects the mesh on all ten base tails and nine styles with Orchard Scales and a Fire tail. It also checks each of the eight skins with an Orchard Forked tail. On [Nereth](Examples/Nereth-Layers.jpg), switch each Aspect on and off independently to check the stem width, skin pigment, leafy vanes and buds. The test checks continuity at the last body ring, the distance along the curved fork and the physical coordinate for swimming. It also checks the roots of the secondary Spirit tails.

After moving elemental styles to Aspects, the Windows checks covered 57 designs in eleven poses each. They examined 65,725 pairs of attachments and ran 3,219 triangle tests.

**Wildform → Check tail aspects** builds each of the ten tail types and the Blue Whale’s horizontal flukes. On each shape it steps through all six parent Aspects and both paths at all five ranks. Each step grows from the preceding design. The check samples growth, rest and fast movement. It checks the dock and the middle of the fitted surfaces separately, ignoring pigment and changes confined to the ends.

For tier 5 the check also rasterizes the skinned triangles from two angles without materials. It centers the silhouettes and fits them to a common frame with uniform scaling. Each of the 18 mature designs is compared to the other 17 on the same anatomy. Mean intersection over union across rest and travel must stay below 90%. The test also compares changes in local joint rotations during travel. Matching movement within 0.1 degrees on every sampled joint fails the check.

All 990 designs passed. Across 1,683 pairs the highest mean silhouette overlap was 85.2%. All 18 Spirit designs stayed above the ground through a ten-second Kitsune cycle covering rest, galloping and settling at 24 frames per second. The lowest point across those 4,320 frames was 0.0482 units above the floor.

**Wildform → Check tail variants** exercises the nine specializations at all five ranks of each Aspect and path. It tests Spiked, Elongated, Club, Spear and Paddle on the thick tail, Stinger and Rattle on the tapered tail, Eye fan on the plume tail and the Blue Whale’s horizontal flukes. The base tail check measures the Tufted tail’s shaft and locks separately.

All 810 designs passed. Across 1,377 pairs at tier 5, the highest mean silhouette overlap was 83.5% on the Club tail. The sweep also checks clearance at rest, moving fast and settling, with nine extra poses for each of the 162 mature designs.

For Aurora, the test also checks that the skin stays opaque at the base and the tail carries translucent trim. It verifies premultiplied blending, disabled depth writes and disabled shadow casting on the film. The final rank must include woven light and drifting dust.

The Aurora movement check sampled the ten mature tail forms at 24 frames per second for ten seconds each. All cleared the floor before shader motion. A separate pass exercised all five Aurora ranks on the twelve variants available at the time during rest, travel and settling.

**Wildform → Render tail portraits** refreshes 228 path thumbnails using the creator’s procedural geometry. Each of the ten base tails and nine variants has a sheet of 12 path images. To verify selection, switch from Spiked to Club and then to Paddle with the same Aspect, and check that each of the two path tiles changes to the selected anatomy.

## Wing Aspects

**Wildform → Check wing aspects** exercises six parent Aspects and twelve paths at every rank on feathered, fingered membrane, crescent membrane and veined wings. Each path grows from the mature parent, one rank at a time. The test checks 90 main surfaces per wing type and measures the spread in flight.

For each path, both the inner and middle sections of each wing must change shape at every rank in the folded and open poses. The comparison uses skinned vertex positions and ignores pigment, trailing filaments and the outermost quarter of the surface. This catches paths that change only at the tips. A landing check follows Eclipse on a short, legless form and Phoenix, Aurora and Daybreak on the Pterodactyl’s long sails.

The [rest and flight sheets](Examples/README.md#wing-aspects) compare the mature parents with both final paths on the Griffin, Dragon and Butterfly. The clearance study used six configurations for each wing type, including starter wings, extended spans and alternate silhouettes. It sampled idle, takeoff, flight, landing and settling.

| Path ranks | Configurations | Poses sampled | Lowest wing vertex above floor |
| --- | ---: | ---: | ---: |
| 1–4 | 864 | 7,776 | 0.1959 units |
| 5 | 216 | 5,868 | 0.0427 units |

All 13,644 sampled poses cleared the floor. These measurements use skinned vertices before shader motion and cover only the combinations sampled.

## Mane Aspects

**Wildform → Check mane aspects** compares all six Aspects and twelve paths through five stages on both mane types. It hashes the solid strands separately from translucent effects. It also checks that the hair carries the correct Aspect and path, that growth moves real locks, and that only Aurora has the polar ribbons. The checks distinguish vines, connected ice, falling mist and tendrils from loose strands. At the final Eclipse stage the test watches 12 seconds of idle motion. Every tendril must curl and extend, with some reaching while others grasp.

The [Lion](Examples/Mane.jpg) and [Unicorn](Examples/Flowing-mane.jpg) sheets show the final stage of each look. A separate pass checked all 300 combinations of the five base stages, six Aspects and five Aspect stages. Another pass checked all 120 path ranks across both manes at base stage four. A motion study sampled 1,440 skinned poses on 120 designs, including short manes and long hair with wings. The lowest sampled point cleared the ground by 0.024 units before shader motion. These measurements cover the sampled combinations only.

## Earlier Lion and mane checks

To compare the two mane styles, load **Lion** and raise **Back → Mane** from four to five. Check the lower edge from the front and the shoulder from the side. Then load **Unicorn**, compare **Flowing mane** at three and five and press **3** to gallop. The tips lift behind the crest and settle when you return to idle with **1**.

The following checks were run during the mane update.

- A sweep of 92 designs sampled 65 poses per design, including movement, stopping and the equipped back ability. No mane vertex fell more than 0.002 units below the stage in the 5,980 samples.
- A second pass followed the Lion from idle through walking and bounding, then back to idle. Its tail cleared the other tracked attachments in all 180 frames sampled at 60 Hz.
- Rendering the starting forms again reproduced the 16 earlier portraits other than the Unicorn pixel for pixel. The catalogue update changed only the two mane illustrations, the two new specialization tiles and the Unicorn and Lion portraits.

## Serpentine flight playback

In addition to the editor check, the flight test evaluated skinned vertices with the shader’s vertical offset and cross-section rotation during launch, flight, landing and a second launch. It sampled 1,474 poses across 20 combinations, including maximum length with small wings and folded legs. No sample crossed the platform by more than 0.002 units. These checks cover the tested combinations and phases.

The 60 fps Windows preview in `Wildform-Skyflight.mp4` shows five combinations. The first starts with the Snake recipe, raises Long body and Tapered tail to five, and adds Feather wings at five. The other examples use Membrane wings, Veined wings, a legged body and a blank elongated body with small wings.

## Base stages and Aspect paths

On each of the 65 eligible parts, compare **Fire 5 → Phoenix 5** with **Fire 5 → Caldera 5**. The branch check exercises the same change for all six elements and all five stages of each path. The [illustrated comparison](Examples/Aspects.jpg) uses a single horn so the different silhouettes are easy to see.

**Wildform → Check all aspect paths** also compares antlers at beam reach 0 and 20. It checks all five ranks of each Aspect and path on the three antler styles, plus Aurelith at reach 0, 1 and 20. Both antlers must retain their surface detail, mirror each other and stay attached to the head. The check compares solid geometry separately from the liquid gold. In the designer, step from reach 1 down to 0 and watch the [rims and the light under each cup](Examples/Beam-reach.jpg).

An earlier pass with the original 89 targets covered 972 combinations of paths and styles, 1,068 first-stage paths on first-stage parts, 360 path stages on the complete Blue Whale and 38 recipes with paths on every eligible part. It checked the assignments on the mesh and baked two poses for each of the 2,438 designs. These checks establish that each path has a surface and moves with the rig. They cannot detect every visual overlap.

An isolated Windows test player exercised the designer commands at 1600 × 900, 1280 × 720 and 1024 × 768. It selected both paths on each Aspect, stepped through all five ranks on Aurelith’s mane, and verified that Starfall stayed on the antlers. It tested path removal, undo, redo, preview and all three gaits. At 1280 × 720 it also rebuilt the earlier Aurelith from Lion. Additional runs at 1600 × 900 and 1024 × 768 exercised the buttons through virtual mouse, keyboard and gamepad input. These included selecting a path, switching to its sibling, removing it, opening the target list and returning directly from the part editor.

## Aspect design checks

The geometry test compares the unpainted vertex positions of each upgrade against its 30 element and rank combinations. It also compares those 30 shapes with one another. It checks 9,750 models across the five base ranks and 1,860 models covering the 62 eligible specializations. A separate render review can check all 1,950 combinations at base rank five. The comparison sheets use a close camera fitted to the selected part, so scale can change between cells.

The part check compares a plain Paddle tail with every Frost rank. Each rank keeps the original rows of scutes and three articulated ridges. Their geometry must change while the paddle remains one opaque surface. The comparison renderer saves all six stages of the basic Thick tail and its five paths in `Paddle.png`.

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
