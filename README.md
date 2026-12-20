# Wildform

Build and animate procedural creatures in Unity. Wildform turns a compact set of traits into a skinned mesh, a rig and a set of gaits. Start with any of 20 forms, mix parts, and change the result at runtime.

![Angelfish and Pufferfish before and after applying elemental aspects](Documentation/Reef.png)

## Run the designer

Open the repository root in Unity **6000.3.10f1** with URP and the Unity Input System. Open [SampleScene](Assets/Scenes/SampleScene.unity), press Play and choose **Creature Designer**. The creature on the title screen is an example. A new design starts as a white blob.

## Use Wildform in a game

The [runtime](Assets/Wildform) builds, animates and saves creatures. The optional [designer](Assets/Wildform.Designer) adds the editing interface, scenery, journal and editor tools. Both packages use the same genome and work from a local checkout. See [Unity integration](Documentation/Integration.md) for installation, a working component and the callback for returning a design to a game.

## License

Wildform’s code, documentation and original artwork are available under the [MIT License](LICENSE). Include the copyright and permission notice when distributing copies or substantial portions. The [Inter font](Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt) uses the SIL Open Font License 1.1. Unity, its packages and third-party materials retain their own licenses.

## Explore the new shapes

Press **F** and choose **Angelfish** or **Pufferfish** in the last row. Press **2** to swim and **3** for a burst of speed. Try **Moon** on the Angelfish’s **Veil fins**, then try **Frost** on the Pufferfish’s **Puffer spines**. Both forms use ordinary, interchangeable parts.

Raise a body, head or neck one rank at a time. On **Lithe frame** the shoulders lift before the waist draws in. **Diamond head** flattens before the cheeks flare. **Flush neck** pulls the head back toward the shoulders. At rank five, select the gold sprout on any of these nine upgrades to continue.

| Body | Head | Neck |
| --- | --- | --- |
| Lithe frame → Runner’s frame | Wedge head → Jackal head | Arched neck → Swan neck |
| Raised chest → Humped back | Domed head → Battering dome | Thick neck → Bull neck |
| Streamlined → Ray body | Diamond head → Viper head | Slender neck → Cobra hood |

## Add an element to one part

Equip any of the 89 body shapes, heads, necks, eyes, ears, mouths, crowns, legs, feet, tails, sides or back parts. Press **V** on that part or open the **Aspects** tab. Select Fire, Frost, Bloom, Storm, Moon or Sun, then raise or lower its rank with the usual controls. Click the name of the target or press **V** again to switch parts. Bracket keys cycle through the equipped targets.

A rank-one horn can carry rank-five Frost while a tail carries Fire. Each part holds one element. Selecting a different element on that part starts it at one. Changing the part’s rank or specialization keeps its aspect. Removing or replacing the part clears its effect. Undo restores both. Whole-creature affinities can coexist with any combination of local effects.

Each of the 534 combinations has its own geometry. Try these pairings to see how the base and Aspect ranks work together.

| Upgrade | Aspect | What to look for |
| --- | --- | --- |
| Thick tail with the Paddle tail path | Frost | Rank I caps each plate. Rank III turns the plates into blades of ice. At rank V cold air spills over the sides. |
| Thick neck | Bloom | Overlapping leaves form a collar behind the jaw. |
| Lithe frame | Fire | Flame feathers sweep up from the hips as the creature runs. |
| Pillar legs | Bloom | The scales above the feet open into flowering cuffs. |
| Fan ears or Long ears | Bloom | Compare broad, veined leaves with arching grass blades. |
| Spade tail or Spirit tails | Fire | A single burning torch gives way to a fan of individually animated flames. |
| Flowing mane | Bloom or Storm | Switch between flowering vines and rolling clouds lit by lightning. |
| Veined wings | Moon | Rotate the creature to see through the shifting film between the opaque veins. |
| Shell | Bloom or Moon | Raise the rank to open a lotus or luminous night lily. |

Try the **Butterfly** recipe. Leave the anatomy in place and remove **Melanism**, **Amber pigment** and **Pearl dust** to see the bare wings. Add **Moon** under Affinity for a violet variation. **Snake** gets its greens from **Leaf camouflage** over Scales and its bands from Crossbands.

## Specialize an upgrade

Reach rank five on **Thick tail**, **Antlers** or another branching upgrade. Select the gold sprout or **Choose path**. Press **Enter** or the controller's **A** button with that row selected for the same view. Choose one card. Use **D / A**, the D-pad or the plus and minus buttons to change its five ranks. **Esc / B** returns to the parent.

A specialization keeps the parent's stats, adds a bonus per new rank and changes the ability preview. The last minus inside a path returns to the basic rank-five form. Switching paths replaces the old one at rank one. Dropping the parent below five or replacing its body slot clears the path. One undo restores the complete previous choice.

See the [list of all 87 paths](Documentation/FieldGuide.md#specializations).

## Build from a starting form

Open **Forms** with **F** or go one category left from **Body** with **LB**. Click a portrait or select it with the D-pad and press **A**. You can change any part immediately. Choosing a form is one undoable edit. The highlighted tabs mark categories with active upgrades.

| Starting form | Head and neck | Try changing these features |
| --- | --- | --- |
| Kitsune | Wedge head 4, Tapered neck 4 | Lower Spirit tails to reduce the fan from nine tails. Swap Pointed ears for Tufted ears. |
| Dragon | Ridged head 5, Arched neck 5 | Swap Membrane wings for Veined wings, or try a Dorsal sail in place of Spines. |
| Elephant | Domed head 4, Thick neck 4 | Try a shorter Trunk and swap the Fan ears for Frilled ears. Tusks use the separate Crown slot. |
| Phoenix | Petite head 4, Tall neck 3 | Shorten the Train of plumes, swap Fire for Frost, or vary the Raised chest rank. |
| Snake | Diamond head 5, Slender neck 4 | Preview the Forked tongue, adjust the Sinuous body rank and change Crossbands to Rosettes. |
| Shark | Blunt head 4, Flush neck 4 | Compare Swim and Burst from above. Try Gill frills in place of Blade fins. |
| Squid | Petite head 3, Flush neck 3 | Lower Grasping arms one rank to retract the two longer feeding tentacles. Try a pattern over the Color cells. |
| Unicorn | Equine head 5, Arched neck 5 | Press **3** to gallop. Watch the long tips of Flowing mane 5 follow each lift of the neck. |
| Griffin | Petite head 3, Tapered neck 5 | Swap Talons & paws for Paws to change the forefeet. Replace the Tufted tail with a Silken tail. |
| Stegosaurus | Petite head 4, Slender neck 5 | Compare the Spear tail and Spiked tail paths on Thick tail. |
| Moose | Equine head 4, Thick neck 5 | Switch from Palmate to Spiked antlers or lower the Overhanging muzzle rank. |
| Hummingbird | Petite head 3, Tapered neck 1 | Press **3** to watch Hover wings. Rotate to see the throat flash. |
| Giraffe | Equine head 5, Tall neck 5 → Towering neck 5 | Change Long stride and Reticulated coat independently. |
| Crocodile | Blunt head 4, Flush neck 3 | Preview Long jaws. Try the low Rush gait with a Paddle tail. |
| Butterfly | Petite head 4, Flush neck 3 | Step on six Thread legs or take flight with Mosaic wings. |
| Mossbell | Domed head 2, Thick neck 2 | Open the Bloom lotus on Shell, then switch it to Moon for a night lily. |
| Pterodactyl | Petite head 3, Tapered neck 5 | Watch the Sail wings spread past the wrist claws. The crest and bill are inspired by Pteranodon. |
| [Lion](Documentation/FieldGuide.md#lion) | Blunt head 4, Thick neck 3 | Compare Mane 4 with the fuller rank 5 ruff. Try the Feline muzzle and Big cat stride paths separately. |
| [Angelfish](Documentation/FieldGuide.md#angelfish) | Reef head 5, Flush neck 5 | Lower Disc body and look at the width from the front. Turn to the side to follow the Veil fins and Fan tail. |
| [Pufferfish](Documentation/FieldGuide.md#pufferfish) | Reef head 4, Flush neck 5 | Preview Inflate on Puffer body. Change Puffer spines and Fan fins independently. |

### Build one by hand

Press **I** or choose **Recipes** below the portraits. Browse with **A / D** or the arrows. **Find next part** selects the first row that needs a change. A green diamond marks the target rank. Set it with **D / A** and press **I** to check your progress. You can also click any recipe row to edit it. Browsing leaves your design and history intact. When the listed ranks match and the other rows are at zero, the guide shows **Exact match**.

The [field guide](Documentation/FieldGuide.md) lists all twenty combinations. The [recipes](Assets/Wildform/Runtime/Forms.cs) store base and path ranks and a suggested view. The ranks determine the geometry, skin and rig regardless of how you selected them.

## Try a first evolution

1. In **Crown**, add a horn.
2. In **Tails**, add a thick tail. The camera turns to show it unless you've taken control of the view.
3. Return to **Crown** and raise the horn to rank two.
4. Choose **Affinity** and add Fire.
5. Choose **Body** and add Long body.
6. Add Fangs in **Mouth**. Try **Preview ability** to see the bite.
7. Try **Cold resistance** and **Poisonous** under **Traits**. Both can coexist with Fire. Look for pale tips and warning colors crossing the same parts.

**Replay** retraces edits from the last empty form. Stop playback at any time to return to the finished creature. The book opens three save slots on this device. Each slot stores the finished design. Undo, redo and replay follow the current editing session. Loading, resetting, swapping and randomizing can all be undone. Return to the title screen to see your creation there.

## Controls

| Action | Mouse or keyboard | Controller |
| --- | --- | --- |
| Open starting forms | Forms, F | LB from Body |
| Edit an equipped part’s element | Aspects tab or V | RT + A on the part |
| Choose the aspect target | Click its name, V or bracket keys | Y in Aspects, D-pad and A |
| View a recipe | Recipes, I | Options → Form recipes |
| Browse recipes | A / D, arrows in the panel | LB / RB |
| Find the next upgrade | Enter, Find next part | A |
| Choose a row | Click, W / S | D-pad or left stick up / down |
| Switch category | Click, Q / E | LB / RB |
| Raise or lower a rank | + / − buttons, D / A | D-pad or left stick right / left |
| Add or preview the selected trait | Gold action button, Enter | South face button (A) |
| Orbit | Drag, arrow keys | Right stick |
| Auto-rotate | Auto-rotate switch, O | Options → Auto-rotate |
| Zoom | Wheel, Page Up / Page Down | RT / LT |
| Restore camera | C, middle click | Press right stick |
| Cycle idle → slow → fast | Space | West face button (X) |
| Choose idle, slow or fast directly | 1 / 2 / 3 or click the motion bar | |
| Hide or restore the interface | Tab | Press left stick |
| Save and load | Book, J | View / Select |
| Undo or redo | Z / Y | Options menu |
| Start over | Delete | Options menu |
| Replay growth | G | Options menu |
| Randomize | Dice, R | North face button (Y) outside Aspects |
| Controls | F1 | Options menu |
| Options | M | Menu / Start |
| Back | Esc | East face button (B) |

Tilt below the horizon to inspect the underside. The dais disappears for an unobstructed view. The five diamonds on each row indicate rank. Lowering a rank to zero removes the upgrade. A conflicting choice identifies what it replaces and one undo restores the earlier rank.

## Grow a set of parts

The number beside each multi-limbed or multi-eyed upgrade is the visible total. Adding a rank grows one pair. Lowering the rank removes a pair.

| Part | Rank 1 | Rank 2 | Rank 3 | Rank 4 | Rank 5 |
| --- | --- | --- | --- | --- | --- |
| Mouth → Grasping arms | 2 | 4 | 6 | 8 | 8 arms and 2 tentacles |
| Tails → Spirit tails | 1 | 3 | 5 | 7 | 9 |
| Legs → Tentacles | 2 | 4 | 6 | 8 | 10 |
| Legs → Jointed legs | 2 | 4 | 6 | 8 | 10 |
| Eyes → Many eyes | 4 | 6 | 8 | 10 | 12 |
| Crown → Antlers, tines per side | 1 | 2 | 3 | 4 | 5 |
| Crown → Plume crest | 1 | 3 | 5 | 7 | 9 |

Try **Back → Mane** on a creature with round ears and fur. The first rank forms a short patch along the nape. The Lion uses rank four, which frames the cheeks and drapes over the chest. Raise it to five for a fuller ruff and press **Enter** or controller **A** to preview **Flare**. For long, rippling locks, load **Unicorn** and compare **Flowing mane** at ranks three and five.

## Watch the gait

Choose **1** for idle, **2** for slow movement or **3** for fast movement. **Space** and controller **X** cycle through all three, even with the interface hidden. The designer previews locomotion in place.

Turn on **Auto-rotate** beside the movement controls or press **O** for a full orbit every 30 seconds. Zoom and hide the interface while the camera turns. Press **O** again to stop, or take over with a drag, the arrow keys or the right stick. **C** stops rotation and restores the suggested view.

Try **Walk** and **Gallop** on the Unicorn, then swap Slender legs for Pillar legs to keep the faster gait grounded. Try **Slither** and **Dash** on the Snake, **Swim** and **Burst** on the Shark, or **Swim** and **Jet** on the Squid. Remove both Legs and Feet to restore a legless gait.

Adding Feather wings, Membrane wings or Veined wings makes the fast option **Fly**. The Hover wings path changes it to **Hover**. For a flying serpent, choose **Snake**, raise **Long body** to five, then add wings. Press **3** to see the body unfurl and follow the shoulders in a rising and falling wave. Press **2** to land and resume slithering. Switch back to idle or slow to watch the landing. Every change uses the current traits, so a hand-built form has the same motions as its portrait. See [movement and gait references](Documentation/Motion.md) for all twenty examples.

## What is simulated

The designer previews growth, stats, movement and ability animations. Your game handles interactions, movement through the world and combat.

There are 122 base upgrades in 16 categories, plus the independent Aspects tab. Of those, 46 offer specializations. All 87 specializations have five ranks.

- **Body** lets you combine Long body and Stout build with one of eight shapes. Choose a lithe frame, raised chest, sinuous body, streamlined silhouette, mantle, segmented body, disc body or puffer body.
- **Head** and **Neck** are independent. Any of the eight skull types can join any of the six neck shapes. Try **Tall neck** with **Petite head** or **Arched neck** with **Ridged head**.
- **Eyes**, **Ears**, **Mouth** and **Crown** are independent. Each takes one choice. Ear shapes include pointed, round, fan, long, frilled and tufted.
- **Legs** includes two-legged and four-legged choices, plus jointed and tentacled options with up to ten limbs. Thread legs add a second pair at rank two and a third at rank four. **Feet** is a separate choice of paws, talons, hooves, broad pads, raking claws, webbed feet or a combination of front talons and rear paws. Hooves start as a single piece. At rank five, choose Split hooves, Feathered fetlocks or Thunder hooves.
- **Tails**, **Sides** and **Back** each hold one upgrade. Combine a tail with wings or fins and a shell, ruff, flowing mane, sail, plates, spines or dorsal fin. Try Fungal plates on Ridge plates, then Flaming tail or Frost tail on Tufted tail.
- **Skin** provides one surface such as fur, scales or geode hide. **Markings** adds one pattern. Patterns and color also respond to other traits.
- **Affinity** determines elemental markings. Choose Fire, Frost, Bloom, Storm, Moon or Sun.
- **Traits** can all coexist. Insulation lightens exposed surfaces, poison adds spots, nocturnal senses darken the coat and introduce bright specks, heat resistance adds copper seams, regeneration adds green veins and amphibious adaptation adds ripples.
- **Aspects** change the shape and material of the chosen upgrade. Rank controls the extent of the transformation. Eyes retain their blink and catchlights, and feet retain their contact with the ground.

## Project layout

[Genome.cs](Assets/Wildform/Runtime/Genome.cs) defines upgrades, slots, stat gains and immutable history. Saves use a third field for part effects. Older Leaf cups, Sprig tail and Flower bud entries become Fan ears, Tapered tail and Shell with Bloom. Night lily becomes Moon on Shell. A saved local Aspect takes priority. An exact copy of the old Mossbell recipe also gains Amber pigment 3 to restore the copper coat. The retired journal positions stay reserved. The previous four aura slots have become three pigment traits and one marking. Earlier auras migrate to an existing compatible part with their rank. If a save has no eligible part the aura is discarded.

Saves with 30, 84, 96, 105 and 119 entries still load. Saves that predate specializations retain their base ranks and begin with no path selected. Journals from the 50-path and 65-path catalogues retain every choice. Current journals use 125 part slots and 89 path slots, including three reserved part positions and two reserved path positions. Both 78- and 80-slot path records still load with their existing local aspects. The six reef upgrades and nine new paths start at zero on older creatures. [Branches.cs](Assets/Wildform/Runtime/Branches.cs) lists the catalogue IDs, parent requirements, skills and stat gains.

| System | How the parts fit |
| --- | --- |
| Body and face | [Creature](Assets/Wildform/Runtime/Creature.cs) generates a single skinned mesh. [Proportions](Assets/Wildform/Runtime/Proportions.cs) fits its torso. [Cervicals](Assets/Wildform/Runtime/Cervicals.cs) extends the skull and neck. The [trunk](Assets/Wildform/Runtime/Face.cs) shares its first ring with the skull. |
| Gait | [Gaits](Assets/Wildform/Runtime/Gaits.cs) fits stride, footfall timing and transitions to [walking legs](Assets/Wildform/Runtime/LimbFeet.cs), [feet](Assets/Wildform/Runtime/Soles.cs) and [radial limbs](Assets/Wildform/Runtime/RadialLegs.cs). [Locomotion](Assets/Wildform/Runtime/Locomotion.cs) solves joint poses and toe roll from ground targets. |
| Flight | [Flight](Assets/Wildform/Runtime/Flight.cs) lays feathers or finger-supported membranes over the same shoulder, elbow and wrist chain. [Wing motion](Assets/Wildform/Runtime/WingMotion.cs) controls lift, sweep, recovery and camera clearance. |
| Swimming | [Cephalopod](Assets/Wildform/Runtime/Cephalopod.cs) places grasping arms around the mouth and paired fins along the mantle. [Undulation](Assets/Wildform/Runtime/Undulation.cs) sends a traveling bend through the skin and shadow shaders of snakes and streamlined swimmers. |
| Coat and tail | [Tails](Assets/Wildform/Runtime/Tails.cs) blends each tail into the rump. [Horsehair](Assets/Wildform/Runtime/Horsehair.cs) fits locks to the neck and tail. The [pigment shader](Assets/Wildform/Resources/Wildform/Pigment.hlsl) anchors markings during animation. |
| Part effects | [AspectSurface](Assets/Wildform/Runtime/AspectSurface.cs) assigns the mesh regions. [AspectDetails](Assets/Wildform/Runtime/AspectDetails.cs) builds shared 3D forms for the part-specific designs in [ears](Assets/Wildform/Runtime/AspectEars.cs), [tails](Assets/Wildform/Runtime/AspectTails.cs), [manes](Assets/Wildform/Runtime/AspectMane.cs), [wings](Assets/Wildform/Runtime/AspectWings.cs) and other anatomy. [Surface shading](Assets/Wildform/Resources/Wildform/AspectSurface.hlsl) animates each material in bind space. |
| Plants | [Botany](Assets/Wildform/Runtime/Botany.cs) opens the flower in layers. [Garden parts](Assets/Wildform/Runtime/GardenParts.cs) shapes the sprig, fungi and elemental tails. |
| Editing | [Growth](Assets/Wildform/Runtime/Growth.cs) builds transition shapes and [Animation](Assets/Wildform/Runtime/Animation.cs) drives the rig. [CatalogueArt](Assets/Wildform.Designer/Editor/CatalogueArt.cs) renders the designer's parts and form portraits from those meshes. |

[Artwork and generation prompts](Documentation/Art.md) cover the scenery, wordmark and menu icons. The bundled Inter font is distributed under the [SIL Open Font License](Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt). The large display type uses locally available serif fonts.

## CLI and validation

Run the checks outside Play mode. See [validation notes](Documentation/Validation.md) for the coverage and limitations.

- **Wildform → Validate growth system** checks rank bounds, conflicts, order independence, recipes, save formats, invalid saves and history.
- **Wildform → Check all aspect designs** checks geometry across all five base and Aspect ranks, plus every eligible specialization. It also bakes a moving pose for each design.
- **Wildform → Check part aspects** checks all 89 targets and all 20 presets with mixed local elements, then samples the three motion speeds.
- **Wildform → Check specialization models** compares successive ranks for changes to geometry, vertex colors or shader settings and checks the skinned vertices of each path.
- **Wildform → Check ground contact** samples 1,848 poses from the twenty starting forms, the initial blob, seven winged builds and all 49 leg and foot pairs. It also checks the entire mesh of each named form during movement and ability previews.
- **Wildform → Check movement** advances the live rig through idle, slow, fast and back to idle. It checks footfall speed, ground support, suspension, aquatic propulsion and the wing stroke.
- **Wildform → Check serpentine flight** measures sideways and vertical movement, the delay along the spine, section lengths and the transition back to ground motion.
- **Wildform → Check attachment clearance** tests the twenty forms and 72 combinations of parts across eleven poses each, including four at full speed. Manes may brush ears, crowns, mantle fins and upper legs.
- **Wildform → Check part growth** checks visible pair counts, skull and neck shapes, mane coverage at ranks 1, 4 and 5, Unicorn hair length and tip movement, flight joints and geometry after manual reconstruction.
- **Wildform → Render aspect comparisons** writes twelve sheets of rank-five designs, twelve examples of rank progression, a Frost tail comparison, a fish comparison, the nine body, head and neck paths and nine example portraits to `Builds/Aspects`. The six columns follow the Aspects menu order from Fire to Sun.
- **Wildform → Render catalogue portraits** regenerates the three menu sheets. Use an editor with graphics enabled.
- **Wildform → Build Windows player** runs in the standalone project. It checks the growth rules, poses and body parts, then tests attachment clearance on the twenty named forms. It builds `Builds/Windows/Wildform.exe` with the [quick start guide](Documentation/Quick%20start.txt) and the MIT and Inter licenses.

To build from PowerShell in the project root with the editor closed for this checkout, run

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Unity.exe'
& $editor -batchmode -nographics -quit -projectPath "$PWD" -executeMethod Wildform.EditorTools.DesignerBuild.Windows -logFile "$PWD\Builds-Wildform.log" | Out-Host
```

For validation alone use `Wildform.EditorTools.DesignerBuild.Validate`. The executable needs its adjacent data folder and runtime libraries. Build products are ignored by Git.
