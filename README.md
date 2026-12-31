# Wildform

Build and animate procedural creatures in Unity. Wildform turns a compact set of traits into a skinned mesh, a rig and a set of gaits. Start with a blank body or [choose from 23 Realistic and 15 Mythical forms](#choose-a-form). Fit interchangeable parts, then [shape them in repeatable steps](#shape-a-creature).

[![Wildform’s Realistic and Mythical forms](Documentation/Examples/Gallery.jpg)](Documentation/Examples/README.md)

## Run the designer

Open the repository root in Unity **6000.3.10f1** with URP and the Unity Input System. Open [SampleScene](Assets/Scenes/SampleScene.unity), press Play and choose **Creature Designer**. The creature on the title screen is an example. A new design starts as a white blob.

You can also [play in a browser](https://kronetho.com/wildform/play). The web designer opens directly on the Kitsune. Press **F** to switch to Realistic or use **Delete** for the blank creature.

## Share a creature

On desktop, open the book with **J** and select **Export to clipboard**. Paste the full code into a message or a plain text file. To try someone else's design, copy the code starting with `WF1:` and choose **Import from clipboard**. You can also use **Ctrl+C** and **Ctrl+V** in the editor, or **Command+C** and **Command+V** on Mac.

Web and desktop builds of the same version can exchange designs with styles, adjustments and elemental effects. Older builds can read the original codes. Update both ends to transfer new modifiers. A **.wildform** file contains just the code. Open it in a text editor to copy it into the desktop designer.

Press **Z** to undo an import. Invalid codes leave your creature alone. Keep a design by saving it to one of your three journal slots, or keep as many codes as you like outside the app. Each code carries a single finished design. Your journal and edit history stay on your device.

## Use Wildform in a game

The [runtime](Assets/Wildform) builds, animates and saves creatures. The optional [designer](Assets/Wildform.Designer) adds the editing interface, scenery, journal and editor tools. Both packages use the same genome and work from a local checkout. See [Unity integration](Documentation/Integration.md) for installation, a working component and the callback for returning a design to a game.

## License

Wildform’s code, documentation and original artwork are available under the [MIT License](LICENSE). Include the copyright and permission notice when distributing copies or substantial portions. The [Inter font](Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt) uses the SIL Open Font License 1.1. Unity, its packages and third-party materials retain their own licenses.

## Shape a creature

Click a part to fit it. Start with **Base stage** to develop its shape from 1 through 5. The two to four **Details** beneath it let you fine-tune that part. Press plus or minus to change one setting by one step. Hold to repeat. Use the round arrow to reset one value. **Reset shape** or **Reset look** restores the settings for the part. **Remove** clears the slot.

Try **Body → Segmented body** and follow the [illustrated steps](Documentation/Examples/README.md#shape-a-body). Set **Segments** to 8. Press plus on **Segment length** three times. All eight segments stretch to 1.3× their original length. Raise **Thickness**, then add a ninth segment. It has the same length and thickness as its neighbors. Choose **Legs → Jointed legs**, adjust **Pairs** and press **2** to watch them move.

Base stages change the anatomy. A stage 5 mane has longer, fuller locks with more curl and flow. Feather wings develop overlapping coverts and longer primaries. Choose a **Style** at any stage to reshape the part, then use **Aspects** to enchant it.

| Try this | Change these settings |
| --- | --- |
| A heavier runner | Lithe frame → Length, Thickness and Posture |
| A swimmer with horizontal flukes | Crescent tail → Fin angle to 90°, then Streamlined → Swim stroke |
| A long winged insect | Segmented body → Segments, then Veined wings → Taper and Separation |
| Antlers with a deep bowl | Antlers → Styles → Palmate antlers, then Palm width, Spread and Beam reach |
| A crown of liquid gold | Choose Sun 5 → Starfall on Antlers. [Compare three beam lengths](Documentation/Examples/Beam-reach.jpg) on Aurelith. |
| A flowering tail | Tufted tail → Bloom 5 → Orchard. Increase Tip curl to turn the bud inward. |
| A different coat | Adjust hue and lightness in Skin, then scale and color in Markings |
| A longer flowing mane | Flowing mane → Base stage 5, then adjust Coverage |

All 119 active catalogue entries have adjustments. The controls use whole steps, including counts up to 40 segments and 12 leg pairs. Body length reaches 10×, neck length 8×, tail length 6× and wingspan 5×. Dimensions can shrink below 1× too. Every repeat is an individual undo. [Games can replay each step](Documentation/Integration.md#record-one-incremental-upgrade) and assign their own costs, abilities and stats.

## Explore the new shapes

![Angelfish and Pufferfish before and after applying elemental aspects](Documentation/Reef.png)

Press **F** and choose **Angelfish** or **Pufferfish**. Press **2** to swim and **3** for a burst of speed. Try **Moon** on the Angelfish’s **Veil fins**, then try **Frost** on the Pufferfish’s **Puffer spines**. Both forms use ordinary, interchangeable parts.

Raise a body, head or neck one rank at a time. On **Lithe frame** the shoulders lift before the waist draws in. **Diamond head** flattens before the cheeks flare. **Flush neck** pulls the head back toward the shoulders. Open **Styles** at any stage on these nine parts.

| Body | Head | Neck |
| --- | --- | --- |
| Lithe frame → Runner’s frame | Wedge head → Jackal head | Arched neck → Swan neck |
| Raised chest → Humped back or Tall stance | Domed head → Battering dome or Octopus mantle | Thick neck → Bull neck |
| Streamlined → Ray body or Whale body | Diamond head → Viper head | Slender neck → Cobra hood |

## Add an element to one part

Equip one of the 65 parts in **Ears**, **Mouth**, **Crown**, **Feet**, **Tails**, **Sides**, **Back** or **Skin**. Press **V** on that part or open the **Aspects** tab. Select Fire, Frost, Bloom, Storm, Moon or Sun, then raise or lower its rank with the usual controls. Click the name of the target or press **V** again to switch parts. Bracket keys cycle through the equipped targets.

A rank-one horn can carry rank-five Frost while a tail carries Fire. Each part holds one element. Selecting a different element on that part starts it at one. Changing the part’s rank or specialization keeps its aspect. Removing or replacing the part clears its effect. Undo restores both. The skin has its own Aspect. You can combine it with separate effects on the mane, feet, wings and other attachments.

At **Aspect stage 5**, two paths appear below the six elements. Press **+** on one to begin at stage 1. Both paths have five steps. Picking the other path replaces the first. Choose **Clear path** or lower its stage to zero to keep its parent at 5. Lowering the parent to 4 clears the path. You can undo either change.

The Crown page has seven parts and eleven styles. Each has its own version of the six Aspects and their twelve paths. [Compare six finished crowns](Documentation/Examples/Crowns.jpg), then follow the stages below on a single horn. [Manes](Documentation/Examples/README.md#mane-aspects) and [antlers](Documentation/Examples/README.md#antler-aspects) have their own interpretations of these paths.

| Compare stages | First path | Second path |
| --- | --- | --- |
| [Fire](Documentation/Examples/Fire-stages.jpg) | **Phoenix** draws the core into long flames that flick back. | **Caldera** builds a short, heavy wedge of glowing basalt. |
| [Frost](Documentation/Examples/Frost-stages.jpg) | **Glacier** locks chiseled ridges around the shaft. | **Snowfall** folds a soft white crest over the point. |
| [Bloom](Documentation/Examples/Bloom-stages.jpg) | **Orchard** opens a cup of pink petals along the curve. | **Briar** turns the horn into a woody hook with recurved thorns. |
| [Storm](Documentation/Examples/Storm-stages.jpg) | **Tempest** rolls two currents over the tip. | **Lightning** sends a snap through a series of sharp bends. |
| [Moon](Documentation/Examples/Moon-stages.jpg) | **Aurora** unfolds translucent ribbons that carry waves of color. | **Eclipse** bends into a dark claw with a violet edge. |
| [Sun](Documentation/Examples/Sun-stages.jpg) | **Daybreak** opens a broad fan of amber blades. | **Starfall** trails slender gold filaments behind a lance. |

![All twelve Aspect paths on the same horn](Documentation/Examples/Aspects.jpg)

Each of the 324 part and element combinations has its own geometry. Try these pairings to see how the base and Aspect ranks work together.

| Upgrade | Aspect | What to look for |
| --- | --- | --- |
| Thick tail with the Paddle tail path | Frost | Follow the ridges through the overlapping scutes. Glacier sharpens the creases into ice. Snowfall rounds them into soft drifts. |
| Dorsal fin | Storm | Compare the lightning forks on Shark’s deep fin and Blue Whale’s curved fin. |
| Veil fins | Moon | Follow Aurora’s ripples along the trailing threads on Angelfish. |
| Fan ears or Long ears | Bloom | Compare broad, veined leaves with arching grass blades. |
| Spade tail or Spirit tails | Fire | Compare the swept bevels of the blade with the twisting brush of each spirit tail. Phoenix lifts the crests. Caldera darkens the folds around molten seams. |
| Silken tail or Tufted tail | Moon | Watch Aurora’s light follow the hair in a gallop. Eclipse draws long dark curls edged in violet. |
| Fan tail or Crescent tail | Bloom | Orchard softens the folds into pink petals. Briar sharpens the ribs. Compare the horizontal flukes on Blue Whale. |
| [Mane](Documentation/Examples/Mane.jpg) | Moon | Compare Aurora’s polar ribbons with Eclipse’s violet-edged tendrils. Watch the tips reach down, curl and release. |
| [Flowing mane](Documentation/Examples/Flowing-mane.jpg) | Bloom or Storm | Switch between leafy vines and indigo locks sweeping back over the shoulders. |
| [Feather wings](Documentation/Examples/FeatheredFlight.jpg) | Bloom | Watch Orchard’s rounded petals stack against the flank. Switch to Briar to see hooked tips. |
| [Membrane wings](Documentation/Examples/MembraneFlight.jpg) | Fire | Phoenix draws flames behind the fingers. Caldera opens bright seams in dark glass. |
| [Veined wings](Documentation/Examples/VeinedFlight.jpg) | Moon | Rotate the creature to see through the shifting film between the opaque veins. [Compare both poses](Documentation/Examples/README.md#wing-aspects). |
| Shell | Bloom or Fire | The plates become leaves or flames from the first rank. At Bloom 5, choose Orchard to open a flower among the leaves. At Fire 5, choose Caldera for a crater with streams of lava. |

Try the **Butterfly** recipe. Leave the anatomy in place and remove **Melanism**, **Amber pigment** and **Pearl dust** to see the bare wings. Choose **Skin → Sleek skin**, press **V** and add **Moon** to give the body a moonlit sheen. **Snake** gets its greens from **Leaf camouflage** over Scales and its bands from Crossbands.

In **Traits**, choose **Amber pigment** on the Butterfly. Set **Hue** to 130° to make its orange panels green. Select **Melanism** to change the dark veins separately. On Phoenix, select **Skin → Feathers**, press **V** and compare the two paths under **Fire 5**. See the [feather comparison](Documentation/Examples/Feathers-skin.jpg) for the other elements.

### Skin Aspects

Skin replaces the old Affinity page. Pick one of the eight skins, then press **V** to grow its Aspect. A skin's base stage changes the coat itself. The Aspect changes what grows from it. For example, Bloom turns [Pebbled skin](Documentation/Examples/Pebbled-skin.jpg) into lichen cushions and [Thick hide](Documentation/Examples/Hide-skin.jpg) into interwoven roots. The [field guide](Documentation/FieldGuide.md#skin-aspects) shows all eight skins.

Try **Forms → Mythical → Vespertine**. Remove Ridge plates to take away the orchids, then remove Raking claws. The roots stay on the torso and legs. Lower **Skin → Thick hide → Bloom** to draw them back. Use **Z** to undo each change.

## Choose a style

Fit **Thick tail**, **Antlers** or another part with styles. Open **Styles** with **T** or controller **Y**. Choose a card and select **Apply style** for a stage-three example, or press plus to start at stage one. Use the plus and minus buttons, **D / A** or the D-pad to adjust its five visual stages. **Esc / B** returns to the part.

Each style changes the shape and preview animation. Lowering a style to zero restores the base. Switching styles keeps the part’s adjustments and Aspect. Replacing the entire part clears its local settings. Length, thickness, taper and posture carry across compatible body plans, including the Long body and Stout build additions. Undo restores the previous design.

Use **Aspects** to add an element. For example, fit a **Tufted tail** and choose **Fire** or **Frost**. On a **Train of plumes**, you can combine **Eye fan** with any Aspect. A saved design with an old elemental style keeps its rank as an Aspect unless you already chose one for that part.

Try **Frost 5** on Antlers. Choose **Glacier** for split, beveled blades or **Snowfall** for fine teeth that grow along the underside of each curve. Compare the six Aspects and their paths on [stag](Documentation/Examples/Stag-antlers.jpg), [spiked](Documentation/Examples/Spiked-antlers.jpg) and [palmate](Documentation/Examples/Palmate-antlers.jpg) antlers.

See the [list of all 84 styles](Documentation/FieldGuide.md#specializations).

## Choose a form

Press **F** or go one category left from **Body** with **LB**. Switch between **Realistic** and **Mythical** with **F** or controller **Y**. Click a portrait or select it with the D-pad and press **A**. Choosing a form takes one undoable edit.

### Realistic

| Form | Head and neck | Try changing these features |
| --- | --- | --- |
| Elephant | Domed head 4, Thick neck 4 | Try a shorter Trunk and swap the Fan ears for Frilled ears. Tusks use the separate Crown slot. |
| Snake | Diamond head 5, Slender neck 4 | Preview the Forked tongue, adjust the Sinuous body rank and change Crossbands to Rosettes. |
| Shark | Blunt head 4, Flush neck 4 | Compare Swim and Burst from above. Try Gill frills in place of Blade fins. |
| Squid | Petite head 3, Flush neck 3 | Lower Grasping arms one rank to retract the two longer feeding tentacles. Try a pattern over the Color cells. |
| Stegosaurus | Petite head 4, Slender neck 5 | Compare the Spear tail and Spiked tail paths on Thick tail. |
| Moose | Equine head 4, Thick neck 5 | Switch from Palmate to Spiked antlers or lower the Overhanging muzzle rank. |
| Hummingbird | Petite head 3, Tapered neck 1 | Press **3** to watch Hover wings. Rotate to see the throat flash. |
| Giraffe | Equine head 5, Tall neck 5 → Towering neck 5 | Change Long stride and Reticulated coat independently. |
| Crocodile | Blunt head 4, Flush neck 3 | Preview Long jaws. Try the low Rush gait with a Paddle tail. |
| Butterfly | Petite head 4, Flush neck 3 | Step on six Thread legs or take flight with Mosaic wings. |
| Pterodactyl | Petite head 3, Tapered neck 5 | Watch the Sail wings spread past the wrist claws. The crest and bill are inspired by Pteranodon. |
| [Lion](Documentation/FieldGuide.md#lion) | Blunt head 4, Thick neck 3 | Compare Mane 4 with the fuller rank 5 ruff. Try the Feline muzzle and Big cat stride paths separately. |
| [Angelfish](Documentation/FieldGuide.md#angelfish) | Reef head 5, Flush neck 5 | Lower Disc body and look at the width from the front. Turn to the side to follow the Veil fins and Fan tail. |
| [Pufferfish](Documentation/FieldGuide.md#pufferfish) | Reef head 4, Flush neck 5 | Preview Inflate on Puffer body. Change Puffer spines and Fan fins independently. |
| [Sauropod](Documentation/FieldGuide.md#sauropod) | Petite head 3, Tall neck 5 | Change neck length while walking and watch the head stay steady. |
| [Octopus](Documentation/FieldGuide.md#octopus) | Domed head 5 → Octopus mantle 5, Flush neck 5 | Try another Tentacles path in place of Webbed arms, or add a beak while keeping all eight arms. |
| [Gorilla](Documentation/FieldGuide.md#gorilla) | Blunt head 5, Thick neck 3 | Adjust Tall stance on Raised chest, then change Ape muzzle or Knuckle walk independently. |
| [Blue Whale](Documentation/FieldGuide.md#blue-whale) | Blunt head 5 → Baleen head 5, Flush neck 5 | Press **2** for Swim, then **3** for Burst. Watch the flukes rise and fall from the side. Compare the tail stroke with Shark. |
| Tiger | Blunt head 4, Thick neck 3 | Change the scale of the stripes or adjust the curl of the tail. |
| Dolphin | Domed head 2, Flush neck 4 | Compare the fluke angle and dorsal fin position with Shark. |
| Dragonfly | Petite head 4, Flush neck 4 | Adjust Taper and Separation to spread the four wing lobes. |
| Ancient Tortoise | Petite head 4, Slender neck 4 | Grow the shell from stage 1 to 5 and watch the rim curl down. |
| Sea Turtle | Petite head 4, Slender neck 3 | Turn the turtle over to see where the belly plates meet the rim. |

### Mythical

| Form | Head and neck | Try changing these features |
| --- | --- | --- |
| Kitsune | Wedge head 4, Tapered neck 4 | Lower Spirit tails to reduce the fan from nine tails. Swap Pointed ears for Tufted ears. |
| Dragon | Ridged head 5, Arched neck 5 | Swap Membrane wings for Veined wings, or try a Dorsal sail in place of Spines. |
| Phoenix | Petite head 4, Tall neck 3 | Shorten the Train of plumes, swap Fire for Frost, or vary the Raised chest rank. |
| Unicorn | Equine head 5, Arched neck 5 | Press **3** to gallop. Watch the long tips of Flowing mane 5 follow each lift of the neck. |
| Griffin | Petite head 3, Tapered neck 5 | Swap Talons & paws for Paws to change the forefeet. Replace the Tufted tail with a Silken tail. |
| Mossbell | Domed head 2, Thick neck 2 | Choose Orchard on the leafy shell to open a flower, or Briar to weave the leaves into a thorn cage. |
| [Water Dragon](Documentation/FieldGuide.md#water-dragon) | Ridged head 4, Arched neck 5 | Remove Blade fins and Amphibious to switch from swimming to slithering. |
| River Drake | Ridged head 4, Arched neck 5 | Add leg pairs along the body and compare how it crawls. |
| Aurelith | Blunt head 4, Thick neck 3 | Adjust Beam reach to change the cupped antlers. |
| Thaloryn | Blunt head 5 → Baleen head 2, Arched neck 5 | Compare the movement of the fins and flukes during Swim and Burst. |
| [Vespertine](Documentation/Examples/README.md#vespertine) | Blunt head 3, Arched neck 4 | Lower Orchard on Ridge armor to close the orchids along the spine. |
| [Velisca](Documentation/Examples/README.md#velisca-the-veiled-orchid) | Petite head 3, Arched neck 4 | Turn to the front and lower Orchard on Gill frills to uncurl the paired blades. |
| [Nereth](Documentation/Examples/README.md#nereth-the-tideweaver) | Wedge head 2, Arched neck 5 | [Compare the tail and skin](Documentation/Examples/Nereth-Layers.jpg). Clear the Forked tail’s Aspect to leave a bare, braided stem. Clear the Scales’ Aspect instead to keep the amber leaves on ordinary scales. |
| [Vaulith](Documentation/Examples/README.md#vaulith-the-thunder-harvester) | Wedge head 5, Flush neck 5 | Press **3** to fly. [Switch between Storm, Tempest and Lightning](Documentation/Examples/Vaulith-Aspects.jpg) while keeping the Crescent wings style. |
| [Iskella](Documentation/Examples/README.md#iskella) | Petite head 5, Arched neck 5 | Press **3** to open the wings. Lower Snowfall on Feather wings to see ice branches turn back into quills. |

### Follow a recipe

Choose **Aurelith** for a snow cat with a long silver mane and cupped antlers. [Its recipe](Documentation/Examples/Aurelith.wildform) starts from Lion. Select **Mane → Aspects → Moon** and lower **Aurora** to shorten the light trail. Change **Silvering** in the part’s Details to bring back the coat color. The golden drops come from **Sun → Starfall** on the antlers.

Press **I** on Tiger and choose **Start from Lion**. The guide follows the edits from the Lion through the new stripes, proportions, colors and tail shape. You can stop at any point to make your own design. You can undo each step individually.

### Build one by hand

Press **I** or choose **Recipes**. Use **A / D** to browse designs. Use **W / S** or the wheel to read longer recipes. **Find next edit** goes to the next part or setting. Click a setting to open its editor on a fitted part. **Apply one step** or **Space** advances the design by one repeatable change. Browsing leaves your design and history intact. **Exact match** means every part, style, Aspect and adjustment matches the recipe.

The [field guide](Documentation/FieldGuide.md) details 25 forms. The [example library](Documentation/Examples/README.md) includes codes and step lists for the other thirteen. The [recipes](Assets/Wildform/Runtime/Forms.cs) store base and path ranks, aspects, proportions and a suggested view. A hand-built match produces the same geometry, skin and rig.

## Try a first evolution

1. In **Crown**, add a horn.
2. In **Tails**, add a thick tail. The camera turns to show it unless you've taken control of the view.
3. Return to **Crown** and adjust the horn’s length and curve.
4. Fit **Scales** under **Skin**, press **V** and add Fire.
5. Choose **Body** and add Long body.
6. Add Fangs in **Mouth**. Choose **Preview** to see the bite.
7. Try **Cold resistance** and **Poisonous** under **Traits**. Both can coexist with Fire. Look for pale tips and warning colors crossing the same parts.

**Replay** retraces edits from the last empty form. Stop playback at any time to return to the finished creature. The book opens three save slots on this device. Each slot stores the finished design. Undo, redo and replay follow the current editing session. Loading, resetting, swapping and randomizing can all be undone. Return to the title screen to see your creation there.

## Controls

| Action | Mouse or keyboard | Controller |
| --- | --- | --- |
| Open Forms | Forms, F | LB from Body |
| Edit an equipped part’s element | Aspects tab or V | RT + A on the part |
| Choose the aspect target | Click its name, V or bracket keys | Y in Aspects, D-pad and A |
| View a recipe | Recipes, I | Options → Form recipes |
| Switch between Realistic and Mythical | F in Forms | Y in Forms |
| Browse recipes | A / D, arrows in the panel | LB / RB |
| Read another page | W / S, wheel in Recipes | D-pad up / down |
| Start from the recipe’s base | R in Recipes | Y in Recipes |
| Find the next edit | Enter in Recipes | A |
| Apply one recipe step | Space in Recipes | X |
| Choose a part | Click or W / A / S / D | D-pad or left stick |
| Fit or edit | Click a part or press Enter | A |
| Switch category | Click or Q / E | LB / RB |
| Choose a setting | W / S | D-pad up / down |
| Adjust one step | + / − buttons or D / A | D-pad right / left |
| Reset one setting | Round arrow or Backspace | Press right stick |
| Edit styles | Styles or T | Y in part editor |
| Preview motion | Preview or Enter in part editor | A in part editor |
| Remove a part | Remove | LT + Y |
| Orbit | Drag, arrow keys | Right stick |
| Auto-rotate | Auto-rotate switch, O | Options → Auto-rotate |
| Zoom | Wheel, Page Up / Page Down | RT / LT |
| Restore camera | C, middle click | Press right stick outside the part editor |
| Cycle idle → slow → fast | Space | West face button (X) |
| Choose idle, slow or fast directly | 1 / 2 / 3 or click the motion bar | |
| Hide or restore the interface | Tab | Press left stick |
| Save and load | Book, J | View / Select |
| Export and import on desktop | Ctrl+C / Ctrl+V | Book → last row |
| Undo or redo | Z / Y | Options menu |
| Start over | Delete | Options menu |
| Replay edits | G | Options menu |
| Randomize | Dice, R | Y in the part browser |
| Controls | F1 | Options menu |
| Options | M | Menu / Start |
| Back | Esc | East face button (B) |

Tilt below the horizon to inspect the underside. The dais disappears for an unobstructed view. The lowest base stage keeps the part fitted. A conflicting choice identifies what it replaces. One undo restores the earlier design.

## Grow a set of parts

The table shows natural counts at each base stage. Pair controls let you override the counts. Reset a count to follow changes in the base or style again.

| Part | Rank 1 | Rank 2 | Rank 3 | Rank 4 | Rank 5 |
| --- | --- | --- | --- | --- | --- |
| Mouth → Grasping arms | 2 | 4 | 6 | 8 | 8 arms and 2 tentacles |
| Tails → Spirit tails | 1 | 3 | 5 | 7 | 9 |
| Legs → Tentacles | 2 | 4 | 6 | 8 | 10 |
| Legs → Jointed legs | 2 | 4 | 6 | 8 | 10 |
| Eyes → Many eyes | 4 | 6 | 8 | 10 | 12 |
| Crown → Antlers, tines per side | 1 | 2 | 3 | 4 | 5 |
| Crown → Plume crest | 1 | 3 | 5 | 7 | 9 |

With the natural pair count at **Tentacles 5**, choosing **Webbed arms** replaces the ten separate limbs with eight joined arms. Each rank of the path keeps the same eight arms. Removing the path restores all ten tentacles.

Try **Back → Mane** on a creature with round ears and fur. The first rank forms a short patch along the nape. The Lion uses rank four, which frames the cheeks and drapes over the chest. Raise it to five for a fuller ruff and press **Enter** or controller **A** to preview **Flare**. For long, rippling locks, load **Unicorn** and compare **Flowing mane** at ranks three and five.

Press **V** on the mane and raise an Aspect to five to try its two paths. Compare [all 18 looks on the Lion](Documentation/Examples/Mane.jpg) with [the same choices on the Unicorn](Documentation/Examples/Flowing-mane.jpg). For example, Fire → Phoenix sweeps the hair into long scarlet plumes. Switch to Caldera to give those same locks a heavier shape and molten seams.

## Watch the gait

Choose **1** for idle, **2** for slow movement or **3** for fast movement. **Space** and controller **X** cycle through all three, even with the interface hidden. The designer previews locomotion in place.

Turn on **Auto-rotate** beside the movement controls or press **O** for a full orbit every 30 seconds. Zoom and hide the interface while the camera turns. Press **O** again to stop, or take over with a drag, the arrow keys or the right stick. **C** stops rotation and restores the suggested view.

Try **Walk** and **Gallop** on the Unicorn, then swap Slender legs for Pillar legs to keep the faster gait grounded. Try **Slither** and **Dash** on the Snake, **Swim** and **Burst** on the Shark, or **Swim** and **Jet** on the Squid. Remove both Legs and Feet to restore a legless gait.

Adding Feather wings, Membrane wings or Veined wings makes the fast option **Fly**. The Hover wings path changes it to **Hover**. For a flying serpent, choose **Snake**, raise **Long body** to five, then add wings. Press **3** to see the body unfurl and follow the shoulders in a rising and falling wave. Press **2** to land and resume slithering. Switch back to idle or slow to watch the landing. Every change uses the current traits, so a hand-built form has the same motions as its portrait. See [movement and gait references](Documentation/Motion.md) for all 25 examples.

## What is simulated

The designer previews form, movement and action animations. Each importing game defines its own ability strength, stats, unlocks and interactions.

There are 119 base upgrades in 15 categories, plus the Aspects tab. Of those upgrades, 45 offer specializations. All 84 specializations have five ranks.

- **Body** lets you combine Long body and Stout build with one of eight shapes. Choose a lithe frame, raised chest, sinuous body, streamlined silhouette, mantle, segmented body, disc body or puffer body.
- **Head** and **Neck** are independent. Any of the eight skull types can join any of the six neck shapes. Try **Tall neck** with **Petite head** or **Arched neck** with **Ridged head**.
- **Eyes** and **Ears** each take one choice. **Mouth** pairs Barbels with a muzzle, beak or other mouth part. **Crown** can carry Tusks and Feelers alongside one horn, antler or crest choice.
- **Legs** includes two-legged and four-legged choices, plus jointed and tentacled options. The Pairs control fits up to 24 limbs. Thread legs add a second pair at rank two and a third at rank four. **Feet** is a separate choice of paws, talons, hooves, broad pads, raking claws, webbed feet or a combination of front talons and rear paws. Hooves start as a single piece. Open **Styles** to choose Split hooves or Feathered fetlocks. Add **Storm** under **Aspects** for lightning.
- **Sides** fits a pair of wings alongside one fin or gill shape. **Back** fits a mane alongside one shell, sail, plate or spine choice. **Tails** holds one tail. Try [Thaloryn](Documentation/Examples/README.md#thaloryn-the-tideweaver) and change Spread on its Forked tail. Compare the same part on [Nereth](Documentation/Examples/README.md#nereth-the-tideweaver).
- The part picker shows **Fits alongside** for compatible parts and **Replaces** for alternatives. Each part keeps its own adjustments and Aspects. Swapping one wing style for another leaves the fins intact.
- [Back Aspects](Documentation/Examples/README.md#back-aspects) follow the shape you equip. Try the same path on a dorsal sail, the whale’s small dorsal fin and a pair of veil fins to compare how they move.
- [Ear Aspects](Documentation/Examples/README.md#ear-aspects) reshape the listening cup, rim and fringe. Pointed ears grow veined leaves with Bloom. Use the Split style for paired listening cups. On Giraffe and Moose the ears turn sideways to clear the crown.
- [Side Aspects](Documentation/Examples/README.md#side-aspects) grow through the rays of fan fins, the edges of blade fins, the branches of gill frills and the long seam of mantle fins. A change of host adapts the same steps to puffer or disc fans, whale flippers and turtle paddles.
- Under **Back → Shell**, choose **Tortoise** for a high dome or **Sea turtle** for a broad, low shell. Raise **Base stage** from 1 to 5 to grow a small shield into interlocking plates, a scalloped rim, side bridges and a belly shield. The Thorn shell and Plated shell styles work with either profile. Each profile and style has [six Aspects and twelve paths](Documentation/Examples/README.md#shell-aspects). Switch profiles to see how the growth follows the arch.
- **Skin** provides one coat with its own Aspect and path. Each skin has three Details. Use Coat hue and Lightness on any skin, plus Fur length on Fur or Saturation on the other seven.
- **Markings** adds one pattern. You can combine it with the skin's Aspect and adjust the pattern independently.
- **Traits** can all coexist. Insulation lightens exposed surfaces, poison adds spots, nocturnal senses darken the coat and introduce bright specks, heat resistance adds copper seams, regeneration adds green veins and amphibious adaptation adds ripples.
- **Aspects** change the shape and material of the chosen upgrade. Each element has five visual stages. The fifth unlocks two exclusive paths with five more stages each. Feet retain their contact with the ground.

## Project layout

[Genome.cs](Assets/Wildform/Runtime/Genome.cs) defines upgrades, slots and immutable history. Saves use a third field for part effects. Loading an older design clears Aspects and their paths from **Body**, **Head**, **Neck**, **Eyes** and **Legs**. The parts keep their stages, styles and adjustments. Aspects on eligible parts keep their ranks and paths.

Older Leaf ears and Fungal plates become Bloom on Pointed ears and Ridge plates respectively. Older Leaf cups, Sprig tail and Flower bud entries become Fan ears, Tapered tail and Shell with Bloom. Night lily becomes Moon on Shell. A saved local Aspect takes priority. An exact copy of the old Mossbell recipe also gains Amber pigment 3 to restore the copper coat. The retired journal positions stay reserved. The previous four aura slots have become three pigment traits and one marking. Earlier auras migrate to an existing compatible part with their rank. If a save has no eligible part the aura is discarded.

Saves with 30, 84, 96, 105 and 119 entries still load. Saves that predate specializations retain their base ranks and begin with no path selected. Journals with 50, 65, 78 or 80 path slots still load. Veined wings and Blade crests with retired styles keep their base stage and any local Aspect. Current journals use 125 or 128 part slots and 89, 94, 97, 99 or 100 path slots, including the reserved positions for retired entries. Older Affinities become Aspects on the fitted skin. Creatures without a skin receive Sleek skin at stage 3 when importing an Affinity. Whale styles need 97 slots. Hatchet crest and Twin crest use [99 slots](Documentation/Integration.md#portable-designs). Crescent wings use 100 slots. Earlier Lightning membranes keep their crescent shape when imported. The [migration notes](Documentation/Integration.md#portable-designs) cover retired controls and the new paths. [Branches.cs](Assets/Wildform/Runtime/Branches.cs) lists the catalogue IDs, parent requirements and ability previews.

| System | How the parts fit |
| --- | --- |
| Adjustment rules | [Modifiers](Assets/Wildform/Runtime/Modifiers.cs) defines available controls, units and limits. [GenomeShape](Assets/Wildform/Runtime/GenomeShape.cs) resolves their owners, defaults and saved values. [DesignStep](Assets/Wildform/Runtime/DesignStep.cs) encodes and applies individual edits. |
| Body and face | [Creature](Assets/Wildform/Runtime/Creature.cs) generates a single skinned mesh. [Proportions](Assets/Wildform/Runtime/Proportions.cs) fits its torso. [Cervicals](Assets/Wildform/Runtime/Cervicals.cs) extends the skull and neck. The [trunk](Assets/Wildform/Runtime/Face.cs) shares its first ring with the skull. |
| Gait | [Gaits](Assets/Wildform/Runtime/Gaits.cs) fits stride, footfall timing and transitions to [walking legs](Assets/Wildform/Runtime/LimbFeet.cs), [feet](Assets/Wildform/Runtime/Soles.cs) and [radial limbs](Assets/Wildform/Runtime/RadialLegs.cs). [Locomotion](Assets/Wildform/Runtime/Locomotion.cs) solves joint poses and toe roll from ground targets. |
| Flight | [Flight](Assets/Wildform/Runtime/Flight.cs) lays feathers or finger-supported membranes over the same shoulder, elbow and wrist chain. [Wing motion](Assets/Wildform/Runtime/WingMotion.cs) controls lift, sweep, recovery and camera clearance. |
| Swimming | [Cephalopod](Assets/Wildform/Runtime/Cephalopod.cs) places grasping arms around the mouth and paired fins along the mantle. [Undulation](Assets/Wildform/Runtime/Undulation.cs) sends a traveling bend through the skin and shadow shaders of snakes and streamlined swimmers. |
| Coat and tail | [Tails](Assets/Wildform/Runtime/Tails.cs) blends each tail into the rump. [Horsehair](Assets/Wildform/Runtime/Horsehair.cs) fits locks to the neck and tail. The [pigment shader](Assets/Wildform/Resources/Wildform/Pigment.hlsl) anchors markings during animation. |
| Aspect paths | [AspectBranches](Assets/Wildform/Runtime/AspectBranches.cs) lists all 12 choices and their stages. [AspectMounts](Assets/Wildform/Runtime/AspectMounts.cs) finds sockets on the fitted surfaces and [AspectOrbits](Assets/Wildform/Runtime/AspectOrbits.cs) carries moving details along with their parent. |
| Mane effects | [Lock shapes](Assets/Wildform/Runtime/AspectMane.cs) and [outer strands](Assets/Wildform/Runtime/ManePlumes.cs) follow the ruff and the flowing mane. [Shading and motion](Assets/Wildform/Resources/Wildform/ManeSurface.hlsl) use the growth direction of each lock. |
| Part effects | [AspectSurface](Assets/Wildform/Runtime/AspectSurface.cs) assigns the mesh regions. [AspectDetails](Assets/Wildform/Runtime/AspectDetails.cs) builds shared 3D forms for the part-specific designs in [ears](Assets/Wildform/Runtime/AspectEars.cs), [tails](Assets/Wildform/Runtime/AspectTails.cs), [wings](Assets/Wildform/Runtime/AspectWings.cs) and other anatomy. [Surface shading](Assets/Wildform/Resources/Wildform/AspectSurface.hlsl) animates each material in bind space. |
| Plants | [Shell garden](Assets/Wildform/Runtime/ShellGarden.cs) shapes the leaves, flower and thorn cage. [Botany](Assets/Wildform/Runtime/Botany.cs) animates the petals. [Garden parts](Assets/Wildform/Runtime/GardenParts.cs) shapes fungi and the flame and frost tufts. |
| Editing | [Growth](Assets/Wildform/Runtime/Growth.cs) builds transition shapes and [Animation](Assets/Wildform/Runtime/Animation.cs) drives the rig. [CatalogueArt](Assets/Wildform.Designer/Editor/CatalogueArt.cs) renders the designer's parts and form portraits from those meshes. |

[Artwork and generation prompts](Documentation/Art.md) cover the scenery, wordmark and menu icons. The bundled Inter font is distributed under the [SIL Open Font License](Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt). The large display type uses locally available serif fonts.

## CLI and validation

Run the checks outside Play mode. See [validation notes](Documentation/Validation.md) for the coverage and limitations.

- **Wildform → Validate modular anatomy** checks generated geometry, live surface edits, spine motion and attachments across styles and adjustments.
- **Wildform → Validate growth system** checks rank bounds, conflicts, order independence, recipes, save formats, invalid saves and history.
- **Wildform → Check base stage shapes** checks each physical part on its own, including comparisons after removing independent changes in length, width and height.
- **Wildform → Check all aspect paths** builds all 3,900 branch stages on the 65 compatible parts, checks the effect data and bakes two poses of each.
- **Wildform → Render skin and form portraits** refreshes the eight skin path sheets and the preset portraits.
- **Wildform → Check ear aspects** exercises all 720 stages on eight ear profiles and compares individual ear silhouettes and motion at tier five.
- **Wildform → Check side aspects** builds 720 stages across eight fin profiles. It checks growth, share codes, paired attachments, individual fin outlines and joint movement.
- **Wildform → Check all aspect designs** checks geometry across all five base and Aspect ranks, plus every eligible specialization. It also bakes a moving pose for each design.
- **Wildform → Check wing aspects** tests 90 stages each on Feather wings, Membrane wings, Crescent wings and Veined wings through growth, rest and flight. **Render Crescent wing aspects** shows the [18 mature outlines](Documentation/Examples/Crescent-Wings.jpg) side by side.
- **Wildform → Check aquatic attachments** compares the silhouettes and motion of all 270 Aspect and path stages on Barbels, Veiled fins and Forked tail.
- **Wildform → Check part aspects** checks all 65 targets and all 25 presets with mixed local elements, then samples the three motion speeds.
- **Wildform → Check specialization models** compares successive ranks for changes to geometry, vertex colors or shader settings and checks the skinned vertices of each path.
- **Wildform → Check ground contact** samples 1,968 poses from the 25 starting forms, the initial blob, seven winged builds and all 49 leg and foot pairs. It also checks the entire mesh of each named form during movement and ability previews.
- **Wildform → Check movement** advances the live rig through idle, slow, fast and back to idle. It checks footfall speed, ground support, suspension, aquatic propulsion and the wing stroke.
- **Wildform → Validate recipe replay** tests all 38 forms and the blank design as both starts and targets. It checks the code, the selected part and the transferable edit at each step.
- **Wildform → Check extended proportions** checks maximum dimensions, including the six together, landing, surface clearance, buoyancy, traveling bends and save compatibility.
- **Wildform → Check serpentine flight** measures sideways and vertical movement, the delay along the spine, section lengths and the transition back to ground motion.
- **Wildform → Check attachment clearance** tests 38 recipes, six facial adjustments at their limits, four Dragonfly feeler designs, 14 equipped Octopus and Gorilla designs and 72 mixed designs across eleven poses each, including four at full speed. Manes may brush ears, crowns, mantle fins and upper legs.
- **Wildform → Check mane aspects** compares the solid locks through all 180 stages and paths on both manes and bakes 540 growth poses.
- **Wildform → Check shell growth** checks the changing dimensions, belly coverage, growth transitions and saved profiles. **Render shell stages** recreates the [five stages](Documentation/Examples/ShellStages.png) and [adult views](Documentation/Examples/ShellViews.png) in `Builds/Aspects`.
- **Wildform → Check shell aspects** checks all 540 combinations of profile, style, Aspect or path, and rank for solid coverage and distinct shapes. **Render shell aspects** shows the six Aspects and twelve paths on Ancient Tortoise and Sea Turtle, plus each rank on Mossbell.
- **Wildform → Check part growth** checks visible pair counts, skull and neck shapes, mane coverage at ranks 1, 4 and 5, Unicorn hair length and tip movement, flight joints and geometry after manual reconstruction.
- **Wildform → Render aspect comparisons** writes rank-five designs, examples of rank progression, a comparison of tails with the Frost Aspect, a fish comparison, body, head and neck profiles and example portraits to `Builds/Aspects`. The six columns on the Aspect sheets follow the menu order from Fire to Sun.
- **Wildform → Render catalogue portraits** regenerates the four menu sheets. Use an editor with graphics enabled.
- **Wildform → Build Windows player** runs in the standalone project. It checks the growth rules, poses and body parts, then tests attachment clearance on all 38 forms. It builds `Builds/Windows/Wildform.exe` with the [quick start guide](Documentation/Quick%20start.txt), example files, step lists and the MIT and Inter licenses.

To build from PowerShell in the project root with the editor closed for this checkout, run

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Unity.exe'
& $editor -batchmode -nographics -quit -projectPath "$PWD" -executeMethod Wildform.EditorTools.DesignerBuild.Windows -logFile "$PWD\Builds-Wildform.log" | Out-Host
```

For validation alone use `Wildform.EditorTools.DesignerBuild.Validate`. The executable needs its adjacent data folder and runtime libraries. Build products are ignored by Git.
