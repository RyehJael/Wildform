# Watching movement in Wildform

Choose **1** for idle, **2** for slow or **3** for fast. You can click the three buttons below the creature or cycle them with **Space** or controller **X**. The labels describe what the current body can do. Hide the interface with **Tab** or the left stick button for an unobstructed view. The speed controls still work.

Movement plays in place on the designer's platform. The default camera eases toward the side for footfalls, upward for waves in the body and toward the front for wingbeats. Drag or use the right stick to take control. **C**, a middle click or the right stick button outside the part editor restores the suggested view.

## What to look for

| Form | Slow | Fast | Detail to follow |
| --- | --- | --- | --- |
| Kitsune | Walk | Run | Watch a paw roll off its toes. At speed the back flexes through an extended suspension and a gathered one. The brushes trail the pelvis. |
| Dragon | Walk | Fly | The forelegs and hind legs take separate steps. The membrane opens above the shoulder, then the long fingers follow the elbow down. |
| Elephant | Walk | Run | The forefeet support weight longer than the hind feet. The stride quickens without losing ground contact. Follow the wave from the bridge of the trunk to its tip. |
| Phoenix | Walk | Fly | The head advances between alternating talon placements. The legs sweep back under the body as the primaries open. |
| Snake | Slither | Dash | The bend travels from neck to tail. At speed the bends are closer together and travel faster. |
| Shark | Swim | Burst | The pectoral fins trim the body. Most lateral motion happens near the tail, with both lobes turning together. |
| Squid | Swim | Jet | Fin waves give way to short, mantle-first surges. The mantle narrows, the arms stream behind it and the body refills more slowly. |
| Unicorn | Walk | Gallop | The four-beat walk becomes a transverse gallop. The body clears the ground with the legs gathered beneath it. Follow a lock from its root at the neck to the curling tip over the shoulder. |
| Griffin | Walk | Fly | Talons and hind paws have different contact profiles. The two pairs tuck differently and extend for landing. |
| Stegosaurus | Walk | Run | The shorter forelegs support a low head. The heavy spiked tail sweeps from the hips. |
| Moose | Walk | Gallop | Watch the shoulder hump and hanging throat bell as the head rises and falls. |
| Hummingbird | Step | Hover | The feet tuck up while the wings reverse pitch twice per cycle. The slow body drift keeps the head nearly stationary. |
| Giraffe | Walk | Gallop | The extended stride changes hip timing. The mane curves with the neck and the tail hangs clear of the hocks. |
| Crocodile | Crawl | Rush | The shoulders swing against the pelvis. The wide legs stay low through the fast gait. |
| Butterfly | Step | Fly | The front and rear legs on one side move with the middle leg on the other. The wings lift together and the feet draw in. |
| Mossbell | Walk | Run | The Bloom Tapered tail trails the hips. The Bloom Shell petals follow the sway of the flower stem. |
| Pterodactyl | Walk | Fly | The long supporting finger extends past the wrist. The membrane sweeps down from shoulder to tip. |
| Lion | Walk | Bound | The shoulders shift over the planted front paws. Watch the hind legs gather under the body for the next spring. |
| Angelfish | Swim | Burst | The two sails flex along their rays. Watch the thin pelvic threads trail below the fish and the fan tail sweep from side to side. |
| Pufferfish | Swim | Burst | The side fins steer while the short tail sculls. Preview **Inflate** on Puffer body to watch the spines move out with the belly. |
| Water Dragon | Swim | Burst | Look down the body from above. The horns turn with the head while broad bends travel along the spine and strengthen toward the tail. |
| Sauropod | Walk | Run | Watch the pillar legs carry the deep torso. The neck absorbs the sway of each step and the long tail follows the hips with a delay. |
| [Octopus](FieldGuide.md#octopus) | Creep | Rush | Follow a bend from the base of one arm toward its curled tip. The web flexes between the eight arms as they take turns supporting the mantle. |
| [Gorilla](FieldGuide.md#gorilla) | Walk | Bound | Watch the shoulders pass over the planted knuckles. At speed the hind feet push off close together and the long arms reach forward. |
| [Blue Whale](FieldGuide.md#blue-whale) | Swim | Burst | The head stays steady as a wave travels down the back. The broad flukes pitch through each upstroke and downstroke. |

## How custom bodies inherit movement

- **Legs and feet** determine the support pattern. Feet on their own create short supports. Stilt legs use a bipedal stride. Slender legs with hooves gallop like a horse. Spring legs bound unless the Sprawling legs path is active. Pillar legs keep at least one foot planted. Jointed legs coordinate alternating groups, and walking tentacles move in sequence along the flanks.
- **Sinuous body** without legs or feet slithers on land. Add **Amphibious** or **Gill frills** to swim. Fan fins, Blade fins, Mantle fins, Veil fins, Veiled fins, Crescent tail, Fan tail and Forked tail also enable swimming on any body without legs or feet. On [Nereth](Examples/README.md#nereth-the-tideweaver), try removing just the Veiled fins. The Forked tail keeps the creature swimming. Remove that tail too to switch to Slither and Dash.
- **Sinuous body** with legs or feet shifts its weight over each planted foot. The bend travels from the shoulders through the waist to the hips. It narrows during a gallop and settles back into the resting curve when the creature stops.
- **Streamlined**, **Disc body** and **Puffer body** swim without legs or feet. A legless **Mantle** can jet. Veil fins add a lower sail and two trailing threads when swimming. The starter crawls by compressing and extending its body.
- **Feather wings, Membrane wings and Veined wings** make fast movement airborne on any body. Select slow or idle to land. Removing wings during flight returns the creature to its underlying gait. A swimming creature with wings can swim at slow speed and fly at fast speed.
- **Edits and saves** include proportion changes. The speed selector is a preview control. It does not change a recipe, save a pose into a slot or add undo steps.

### Adjust the stance

In **Body**, fit **Raised chest** and open **Styles**. Grow **Tall stance** one stage at a time. Watch from the side as the shoulders rise and the head draws back over the chest. The leg choice still sets the gait.

On **Gorilla**, keep **Tall stance** at five and switch **Knuckle walk** to **Big cat stride** under **Spring legs**. Press **2** for **Walk** and compare where the forefeet land. Undo to restore the long arms, then press **3** for **Bound**.

On **Octopus**, look down from above during **Creep**. The web stays low beneath the raised mantle as the arms bend in sequence. Switch to **Rush** to see the quicker steps. **Octopus mantle** is a head path. The walking arms in **Legs** give this form its ground movement, while the **Squid** uses **Mantle** in **Body** and **Grasping arms** in **Mouth** for **Swim** and **Jet**.

### Watch the spine during a stride

Start with **Snake**, raise **Spring legs** to five, then choose **Sprawling legs**. Look down from above and press **2**. Follow a stripe halfway between the front and rear legs as it crosses from side to side. Press **3** to speed up or **1** to return to rest. Try **Slender legs** to see how the bend changes during a gallop.

### Compare land and water

Choose **Snake** and press **2**. Add one rank of **Amphibious**. The speed labels change from Slither and Dash to Swim and Burst. Watch the belly lift above the platform and the bends broaden as the tail takes a larger stroke. Press **3** for a burst. Remove Amphibious to see the ground gait again.

Choose **Water Dragon** to try a much longer swimmer. Both **Blade fins** and **Amphibious** enable swimming on this form. Remove both to see it slither. Adding **Gill frills** restores the swimming motion.

On **Shark**, grow **Whale flukes** under **Crescent tail**. Watch from the side as the tail changes from a lateral sweep to a vertical stroke. Adding **Whale body** to **Streamlined** lengthens the stroke and gives the blade fins a broader shoulder.

### Adjust the proportions

Fit a part, select a setting and use **A / D**, the plus and minus buttons or left and right on the D-pad. Hold to repeat. Each edit has its own undo. **Backspace** or a right stick click resets the selected control. [Shape controls](Integration.md#use-the-same-controls-as-the-designer) work at every base stage. On a segmented body, length stretches each segment. On a swimmer, rotating the tail fin to horizontal changes the natural stroke. On Veined wings, Taper changes how the two pairs settle at rest.

Try **Sauropod** from the side at slow speed. Select **Towering neck** and change its length while watching the head. The joints share the turn along the neck. Reset the length of **Tapered tail** to see a short hanging tail, then lengthen it to see the base thicken and lift. Increase the height of **Pillar legs** to watch the stride slow as each leg takes longer to swing forward.

### Compare the two manes

Choose **Lion**, turn to the front and press **2**. The rank four **Mane** moves with the head and brushes the chest. In **Back**, raise it to five to see the fuller outer layers. Press **Enter** or controller **A** in the part editor to preview **Flare**.

Choose **Unicorn** and drag to a side view. Press **3** to gallop, then **1** to stop. At rank five, **Flowing mane** reaches over the shoulders. Each lock bends along its length, so the tips follow the neck a moment after the roots. Lower the rank to three to compare the shorter fall.

### Watch the wings fold

Start with **Griffin** and lower Feather wings to rank three. Press **3** and rotate above the creature. Watch the wings spread farther as you raise the rank to four and five. Look for longer, barred flight feathers on Griffin, swept fingers and scalloped edges on Dragon, and taller lobes and pearl markings on Veined wings. The extra span opens during takeoff and folds away on landing.

Rotate to a side view and press **1** to land. The long flight feathers stack along the flank. Shorter feathers overlap their bases and round off the shoulder. Press **2** to watch the wings stay tucked during a walk. Compare the broad shoulder of the **Phoenix** with the **Hummingbird**, where a smaller shoulder cap leaves more of the long, narrow flight feathers visible.

Try the same sequence with **Dragon** to see the web gather between the fingers. On **Butterfly**, the two pairs of wings rise together above the back. Change Mosaic wings to Ribbon wings to see the rear lobes slip behind the front pair.

### Watch a flying serpent

Start from **Snake** and raise **Long body** and **Tapered tail** to five. In **Sides**, add Feather wings, Membrane wings or Veined wings. Press **2** to slither, **3** to take off and **2** again to land. Look along the side of the body for the vertical wave and from above for the smaller lateral sweep. The camera suggests an oblique view during flight. Dragging or using the right stick keeps your chosen angle.

The spine eases out of its ground curve from the shoulders back. Wingbeats put a small ripple through the body. A slower wave continues along the spine during glides and tapers away on landing. Creatures with legs carry the same motion through their tucked limbs and return to their own gait when they touch down.

### Try the custom examples

The table follows the panels in `Wildform-Custom.mp4` from left to right, then top to bottom. Start from a blank creature or the named form. Numbers indicate ranks. Leave the other traits as they were.

| Start | Edits | Slow | Fast |
| --- | --- | --- | --- |
| Blank | None | Crawl | Dash |
| Blank | Paws 4, Round ears 3, Beady eyes 4, Fur 4, Stripes 3, Sun 2 | Walk | Run |
| Dragon | Remove Membrane wings | Walk | Bound |
| Phoenix | Remove Feather wings | Walk | Run |
| Blank | Long body 3, Jointed legs 4, Shell 5, Feelers 4, Faceted eyes 5, Bloom 4, Spots 3 | Crawl | Scuttle |
| Blank | Long body 2, Tentacles 4, Star eyes 5, Color cells 5, Moon 4, Frilled ears 3 | Creep | Rush |
| Snake | Veined wings 5 | Slither | Fly |
| Elephant | Membrane wings 5 | Walk | Fly |
| Kitsune | Feather wings 5 | Walk | Fly |

## Animation model

[Gaits](../Assets/Wildform/Runtime/Gaits.cs) computes cadence, touchdown order, contact duration and available stride from the assembled body. [Locomotion](../Assets/Wildform/Runtime/Locomotion.cs) moves the loaded feet at the same speed during a steady gait. When starting and braking, each leg takes a shorter step and clears its toes before returning to stance. During a change of gait the solver shares the displacement between loaded feet and lets each foot adjust its reach in the air. It uses the measured segment lengths and reserves room for the opposite thigh. [Soles](../Assets/Wildform/Runtime/Soles.cs) samples the actual foot mesh to roll a hoof, pad or talon around its changing contact point.

[Neck motion](../Assets/Wildform/Runtime/Cervicals.cs) spreads the turn over additional joints as the neck lengthens. The base counters part of the torso rotation, leaving the head free to look around. [Tail animation](../Assets/Wildform/Runtime/Tails.cs) delays the swing toward the tip of an extended tail. Longer bodies turn through smaller angles, thicker bodies take more time per stride, and wider wings beat more slowly.

[Wing motion](../Assets/Wildform/Runtime/WingMotion.cs) coordinates shoulder, elbow and wrist. A low shoulder holds the trailing edge higher until the body lifts. With Spirit tails, the folded wing leaves room for the outer brushes according to the distance between the shoulder and tail base. On short bodies, adding a broad fan and a pair of feather or membrane wings can lengthen the back to make room for both attachments. [Body animation](../Assets/Wildform/Runtime/Animation.cs) times the rise and pitch to the stroke, folds the limbs and blends between takeoff, flapping, coasting and landing.

[Folded feathers](../Assets/Wildform/Runtime/FoldedFeathers.cs) fits a resting pose to the chest, hip and tail of each design. A blend shape moves the same feathers between their resting positions and the open fan.

[Undulation](../Assets/Wildform/Runtime/Undulation.cs) evaluates a wave along the original body and adjusts its projected length. The head and everything attached to it turn together at the head joint. Antlers keep their shape even when their tips reach over a moving bend. Pectoral fins, gill frills and flowers follow their own attachment points. Their joints still let them flap or sway.

Folded feathers follow the moving ribs on a slithering or swimming body. As the wings open they follow the bend at the shoulder, keeping the tips steady relative to the shoulder while a bend passes down the spine. In flight, the sinuous body uses the length of the resting curve to compute the advance along each segment after accounting for both lateral and vertical movement. The body and shadow share the same cross-section rotations.

These are procedural interpretations for the designer. The platform remains fixed, and the rig supplies the motion without a fluid or aerodynamic simulation. The mythical forms borrow their movement from animals with comparable anatomy.

## Motion references

- The [Naturalis blue whale profile](https://marine-mammals.linnaeus.naturalis.nl/linnaeus_ng/app/views/species/taxon.php?id=58557) and [Aquarium of the Pacific](https://www.aquariumofpacific.org/onlinelearningcenter/species/blue_whale) informed the broad head, ridge, placement of the fins and mottled skin. The slow rhythm draws on [Gough and colleagues’ measurements of baleen whale swimming](https://pubmed.ncbi.nlm.nih.gov/34109418/). The designer exaggerates the faster stroke for visibility.

- The [study of footfall phasing in walking quadrupeds](https://pmc.ncbi.nlm.nih.gov/articles/PMC5599235/) informed the order of steps. The [University of Minnesota transverse gallop guide](https://vanat.ahc.umn.edu/gaits/transGallop.html) and the [canine locomotion diagrams](https://ii.tudelft.nl/dog-cognition/ethogram/ethogram.pdf#page=29) informed the two gallops.
- [Hutchinson and colleagues](https://digitalcommons.butler.edu/facsch_papers/356/) describe how elephant support and limb timing change with speed.
- A [review of flapping flight](https://oak.go.kr/central/journallist/journaldetail.do?article_seq=11296) informed the contrast between the power stroke and recovery.
- Photos of a [perched hawk](https://birdwatchinghq.com/hawks-in-washington/) and a [perched hummingbird](https://wall.alphacoders.com/big.php?i=1018951) guided the resting silhouettes. The [Cary Institute diagram](https://www.caryinstitute.org/sites/default/files/public/downloads/9-cary-as_flight-adaptations-focus-on-feathers.pdf#page=3) shows the feather groups in a folded wing.
- [Jayne's review of snake locomotion](https://www.originalwisdom.com/wp-content/uploads/bsk-pdf-manager/2021/01/Jayne_2020_What-Defines-Different-Modes-of-Snake-Locomotion.pdf#page=5) describes successive points following a common path. [Wilga and Lauder](https://bpb-us-e1.wpmucdn.com/sites.harvard.edu/dist/6/58/files/2022/03/Wilga_Lauder_BioSharks2012.pdf#page=3) discuss how swimming motion concentrates toward the rear in some sharks.
- [Bartol and colleagues](https://digitalcommons.odu.edu/biology_fac_pubs/204/) describe fin activity and the shift to tail-first swimming in brief squid.
- [Monterey Bay Aquarium](https://www.montereybayaquarium.org/animals-the-ocean/animals-a-to-z/giant-pacific-octopus) shows the giant Pacific octopus’s eight arms and pale undersides, and explains how pigment cells change the patterns on its skin.
- [San Diego Zoo](https://animals.sandiegozoo.org/animals/gorilla) describes the gorilla’s long arms and how the backs of its fingers support its weight during knuckle walking.
