# Use Wildform in a Unity project

Use Unity 6000.3.10f1 with Universal Render Pipeline 17.3. The runtime runs on its own. Install the designer as well if players should edit creatures in a scene.

## Install packaged builds

If you have the `.tgz` files, put them beside your game's `Packages/manifest.json`. Add the first entry to the manifest's `dependencies` object for a runtime-only project. Add both entries to embed the designer. Keep the project's existing Unity dependencies.

```json
{
  "dependencies": {
    "com.ryehjael.wildform": "file:com.ryehjael.wildform-0.1.0.tgz",
    "com.ryehjael.wildform.designer": "file:com.ryehjael.wildform.designer-0.1.0.tgz"
  }
}
```

The runtime includes the models, motion, recipes, save format and [individual edit commands](#record-one-incremental-upgrade). The designer adds the in-game editing interface, journal and Unity editor tools. Keep one copy of each package in your project and use matching versions. The Creatures release build verifies that both packages are editable in the project's `Wildform` folder. Keep the checkout paths below for that game.

## Install an editable copy

From the game repository root, add the source as a submodule.

```sh
git submodule add https://github.com/RyehJael/Wildform.git Wildform
```

Merge the following entries into the existing `dependencies` object in `Packages/manifest.json`. Paths start at the game's `Packages` directory. Omit the second entry for a runtime-only game.

```json
{
  "dependencies": {
    "com.ryehjael.wildform": "file:../Wildform/Assets/Wildform",
    "com.ryehjael.wildform.designer": "file:../Wildform/Assets/Wildform.Designer"
  }
}
```

In Unity, expand **Packages → Wildform** to edit the runtime or **Packages → Wildform Designer** to edit the interface. Commit changes inside the Wildform checkout, then record its new commit in the game repository. Use `git clone --recurse-submodules` on another machine. For a checkout without Git, download and unpack the repository into the same `Wildform` folder.

If your scripts use an assembly definition, reference `Wildform.Runtime`. Add `Wildform.Designer` only where you use its UI. The designer needs the Input System enabled in Player Settings.

## Spawn a creature

Add this script as `Swimmer.cs` to an empty GameObject in a lit URP scene. Point a camera at the creature. Its head faces the parent's local negative Z axis.

```csharp
using System;
using UnityEngine;
using Wildform;

public sealed class Swimmer : MonoBehaviour
{
    Creature actor;

    void Start()
    {
        var fish = Array.Find(Form.All, form => form.Name == "Angelfish");
        var design = fish.Genome.With(Trait.Fins, 3)
            .WithAspect(Trait.Fins, Aspect.Moon, 2);
        actor = new Creature(transform, design, Resources.Load<Shader>("Wildform/Porcelain"));
    }

    void Update() => actor.Animate(Time.deltaTime, MotionSpeed.Slow, null, 1, 1);

    void OnDestroy() => actor?.Dispose();
}
```

Move and rotate the parent for world movement. `Animate` poses the generated rig in place. `MotionSpeed.Idle`, `Slow` and `Fast` select the creature's gaits. Pass the old creature as the fourth constructor argument when changing form. Dispose the old creature after construction and advance the last argument of `Animate` from zero to one for the growth transition.

## Match the feet to a moving root

Create one `Creature.MotionTrack` per animal. Keep it across frames and call `Reset()` when reusing a pooled actor. This also lets several instances share a rig if you copy each pose before sampling the next animal.

```csharp
readonly Creature.MotionTrack track = new();

void Pose(Creature actor, Vector3 previous, float previousYaw, MotionStyle style)
{
    var delta = transform.InverseTransformVector(transform.position - previous);
    var turn = Mathf.DeltaAngle(previousYaw, transform.eulerAngles.y);
    actor.Animate(Time.deltaTime, track, style, new Vector2(delta.x, delta.z), null, 1, 1, turn);
}
```

Measure the final position after collision and interpolation. Pass the displacement in model units per frame, with forward along negative Z. The optional turn assumes the parent pivots at `actor.Midpoint`. To center it there, set `actor.Root.localPosition = Vector3.back * actor.Midpoint`.

`MotionStyle.Walk` and `Run` keep the wings folded. `Fly` lets a winged animal hover even with zero displacement. `Swim` and `Dive` animate surface paddling and submerged kicks. Place the parent at the desired water level or depth.

## Build with parts and modifiers

The runtime provides appearance, animation and a reproducible sequence of edits. The importing game owns unlock conditions, costs, character stats, ability strength and gameplay effects. `Ability(part)` describes a preview animation. `Growth` sums part, style, local Aspect and Aspect branch stages. A part with Moon 5 and Aurora 3 contributes eight Aspect stages and one entry to `AspectCount`. A shape edit leaves that sum and the part count unchanged. `ModifierCount` counts saved overrides, with each shared control counted once.

### Start from a complete part

```csharp
var baseForm = new Genome().Equip(Trait.Segmented);
var design = baseForm.With(Modifier.Segments, 12)
    .With(Modifier.BodyLength, 3)
    .With(Modifier.BodyThickness, -2)
    .Equip(Trait.Crawler)
    .With(Modifier.LegPairs, 6)
    .Equip(Trait.Shell)
    .WithAspect(Trait.Shell, Aspect.Frost, 2);
```

`Equip` installs the catalogue example or returns the same snapshot if it is already fitted. `Genome.BaseStage(part)` is 3 for most parts and 5 for the segmented body. `With(Trait, stage)` selects an exact visual stage. Zero removes a part. `With(Branch, stage)` sets a style on any fitted parent. A sibling replaces the current style in that slot. Lowering the base stage keeps the style, local Aspect and custom settings.

A catalogue page can hold several parts. Use `current.Conflict(part)` to preview a replacement and `current.AtSocket(Catalogue.SocketOf(part))` for an exact lookup. `Catalogue.Get(part).Slot` still groups related parts. For compatibility, `Equipped` falls back to an accessory on the page when its primary socket is empty.

| Page | Primary socket | Additional sockets |
| --- | --- | --- |
| Mouth | Mouth | Barbels |
| Crown | Crown | Tusks, Antennae (Feelers) |
| Sides | Sides (wings) | Fins (including gill frills) |
| Back | Back | Mane |

```csharp
var layered = current.With(Trait.Wings, 3).With(Trait.VeiledFins, 4)
    .With(Modifier.FinLength, 3).With(Modifier.FinWidth, 2)
    .WithAspect(Trait.VeiledFins, Aspect.Fire, 5);
var swapped = layered.With(Trait.MothWings, 2); // Keeps fin length, width and Fire.
```

Use the dedicated `TuskLength` and `FeelerLength` controls alongside `CrownLength`. Legacy recipes for a single accessory still accept the shared crown controls. Use `Modifiers.For(part)` to discover the current IDs.

All snapshots are immutable. Keep the returned value. Replacing a part clears settings owned by that socket. Length, thickness, taper and posture follow a new body plan while a compatible owner remains. Long body and Stout build work on their own and share these settings with the main body. Use `Owner(id)` when listing each shared setting once.

### Use the same controls as the designer

Use `Catalogue.Groups` to enumerate the 119 active parts in 15 categories. The backing trait IDs include retired Affinities for loading older records. Each active part has two to four details. A skin offers three controls. All eight expose `Modifier.CoatHue` and `Modifier.Lightness`, with `Modifier.FurLength` on Fur and `Modifier.Saturation` on the other seven. Base stage drives the silhouette. For instance, both manes develop longer, fuller, more mobile curls as they grow. Their details control coverage and silvering. `Modifiers.Active` lists all controls currently available across the catalogue. `Modifiers.Count` also includes reserved IDs for older saves. Read [Modifiers.For(part)](../Assets/Wildform/Runtime/Modifiers.cs) for the ordered controls on a part. Each entry supplies a stable ID, inclusive integer limits, a unit, a label and optional context. Render only the current part’s controls. Use `Modifiers.ReplayFor(part)` when reading historical steps. It includes settings that a previous version of the editor offered, so an imported design keeps its proportions. Use `CanAdjust` to disable settings that need more anatomy, such as spacing with only one pair of legs.

```csharp
foreach (var setting in Modifiers.For(Trait.Segmented))
{
    int value = design[setting.Id];
    string label = setting.LabelFor(Trait.Segmented);
    Debug.Log(label + "  " + setting.Format(value));
}

var longer = design.Adjust(Modifier.BodyLength, 1);
var original = longer.Adjust(Modifier.BodyLength, -1);
Debug.Assert(original.Matches(design));
```

- `Adjust(id, direction)` applies one tick by sign. Zero, unavailable controls and attempts beyond either bound return the same instance. `With(id, value)` jumps to a clamped integer value.
- `Default(id)` follows the natural proportions or count of the fitted anatomy. `HasChanges(id)` distinguishes a custom value. Reaching the natural value returns that control to automatic tracking. `Reset(id)` restores one setting. `ResetShape(part)` restores all settings on that part and keeps its stage, style and Aspect.
- A scale tick above zero adds a tenth. Below zero it divides by the corresponding positive multiplier. Thus +10 gives 2× and −10 gives 0.5×. `Scale(id)` returns the multiplier for a scale control. A count stores the actual number of items or pairs. An angle tick is five degrees. An offset is specific to its part. Swim stroke is 0 for lateral or 1 for vertical.
- `BodyLength` on Segmented changes the length of each segment. Adding a segment preserves that length. Changing thickness leaves both settings alone. A crescent tail turns from an upright fin at 0 to horizontal flukes at 18. A streamlined body can override the swimming direction independently.
- Use Length, Thickness and Curve on Sinuous body, or Length, Width and Spread on Long ears. Wedge head offers Length, Width and Height. Star eyes offer Size, Spacing and Height. For Veiled fins, offer Length and Width. For Forked tail, offer Length and Spread. When replaying earlier designs, `Modifiers.ReplayFor` also includes the earlier posture, ear tilt, resting turn and iris hue controls and the separate left and right adjustments for fin tilt and tail curl.
- Each of [Vaulith’s nine parts](Examples/README.md#vaulith-the-thunder-harvester) offers at most three Details. Earlier saves can still replay Thickness on Streamlined, Arch on Flush neck, Iris hue on Many eyes, Position on Membrane wings and Curve on Spirit tails. Build new controls from `Modifiers.For(part)`.
- `HeadTurn` turns the head in five-degree steps at rest. The sign of `LeadStep` chooses which forefoot to lift. Both settings fade out in motion.
- Limits describe the design input. The runtime fits each step to the current anatomy. When a mantle fin reaches the throat, its outer lobes continue widening. On a short body, extra spacing between legs spreads the feet while keeping the hips attached. A lowered neck reaches forward as the chin approaches the floor.
- The six existing `Proportion` values are aliases for the first six `Modifier` values. Older calls to `With(Proportion.NeckLength, 30)` still give a 4× neck. A fitted neck of any visual stage can use this control.

Pigments have their own hue, saturation and lightness. For example, `design.With(Modifier.AmberHue, 26)` turns Amber pigment by 130° while preserving the other pigments. The six traits with their own markings each have separate scale, position and hue controls.

For ongoing edits, call `actor.TryUpdateSurface(next)` to reuse the current creature when only shader settings changed. If it returns false, create a replacement with `new Creature(transform, next, shader, actor, morphFromPrevious: false)` to keep the motion phase. Dispose the old actor after construction.

### Branch a local Aspect

Use `Aspects.Supports(part)` to check whether the part can take an Aspect. The 65 supported parts belong to Ears, Mouth, Crown, Feet, Tails, Sides, Back and Skin. At `AspectBranches.UnlockRank` (5), `AspectBranches.For(aspect)` gives two alternatives. Each has five stages. The part's own stage and style can change independently. To show the next stage in a menu, use `Aspects.Stage(aspect, rank)` or the branch's `Stage(rank)`.

```csharp
var moon = new Genome().With(Trait.Mane, 5)
    .WithAspect(Trait.Mane, Aspect.Moon, 5);

var wake = new DesignStep(Trait.Mane, AspectBranch.Aurora, +1);
var ribbon = wake.Apply(moon);
Debug.Assert(ribbon.AspectBranchOf(Trait.Mane) == AspectBranch.Aurora);
Debug.Assert(ribbon.AspectBranchRank(Trait.Mane) == 1);

var shadow = ribbon.WithAspectBranch(Trait.Mane, AspectBranch.Eclipse, 3);
var unbranched = shadow.WithAspectBranch(Trait.Mane, AspectBranch.Eclipse, 0);
Debug.Assert(unbranched.Matches(moon));
```

Choosing the other branch replaces the active one on that part. Reducing it to zero leaves its parent at five. Lowering, changing or removing the parent removes the branch. A request for an unavailable branch leaves the genome untouched. The same Aspect on another part can follow its own path.

### Apply an Aspect to skin

Use the same part and Aspect commands as for a mane or a tail. Choose a skin first. The skin's stage, style, Aspect and path are independent of the parts covering it. On a tail, the living shaft shares the skin’s pigment, relief and markings. The tail’s Aspect controls the shape and the surfaces of its own blades, locks, buds and other growths. Both remain independently editable through the existing part commands.

For a custom renderer, keep the physical station in UV1.w for the swim wave. The standard shader uses vertex alpha on opaque coat vertices to blend between the curved shaft’s distance in UV1.z and the physical station in UV1.w. This keeps scales and stripes evenly spaced as the tail curls. Use the anatomical ranges for a whole-tail thumbnail. Filtering only by the tail’s Aspect in UV4 would exclude the skin-covered shaft.

The following example applies one step of Bloom to Thick hide, then grows the rest and opens the first Orchard buds.

```csharp
var hide = new Genome().With(Trait.Hide, 5);
var sprout = new DesignStep(Trait.Hide, Aspect.Bloom, +1);
var living = sprout.Apply(hide);
Debug.Assert(living.SkinAspect == Aspect.Bloom);
Debug.Assert(living.AspectRank(Trait.Hide) == 1);

var woven = living.WithAspect(Trait.Hide, Aspect.Bloom, 5);
var orchard = new DesignStep(Trait.Hide, AspectBranch.Orchard, +1).Apply(woven);
Debug.Assert(orchard.AspectBranchRank(Trait.Hide) == 1);
```

Use `design.Equipped(Slot.Skin)` to find the fitted skin. `design.SkinAspect` returns `Aspect.None` when the design has no skin effect. Query the rank and branch using the fitted trait. On [Vespertine](Examples/README.md#vespertine), `Trait.Hide` owns the roots on the torso and legs. `Trait.Plates` and `Trait.Claws` own the flowering ridge and the feet, respectively. A host can remove either attachment without changing the root growth.

### Record one incremental upgrade

A [DesignStep](../Assets/Wildform/Runtime/DesignStep.cs) represents one change to a part, style, local Aspect or shape setting. Apply the same starting genome and the same ordered tokens to reproduce a design, regardless of the input device or frame rate.

```csharp
var edit = new DesignStep(Trait.Segmented, Modifier.Segments, +1);
string token = edit.Encode();
if (DesignStep.TryDecode(token, out var received) && received.CanApply(design))
    design = received.Apply(design);
```

`TryDecode` checks the command and its owner. `CanApply` checks the current anatomy and bounds without creating a new genome. `Apply` performs the same checks and returns the same instance for an unavailable change. A delayed wingspan command for Feather wings has no effect on newly fitted fins. A host can inspect `Kind`, `Part`, `Style`, `Aspect`, `Path`, `Modifier` and `Direction` before applying the edit. An `EditKind.AspectBranch` token begins with `+B` or `-B` and carries the part ID and branch ID. Commands are deltas. Store or transmit them in sequence and apply each once.

| Goal | Runtime call |
| --- | --- |
| Find one change toward a preset | `current.NextStep(target)` |
| Limit a change to one part | `current.NextStep(target, Trait.Segmented)` |
| Expand a preset, bulk reset or import | `current.StepsTo(target)` |
| Replay actual revisions, including edits later reversed | `designer.History.Edits()` |
| Observe a running editing session, including undo and redo | Subscribe to `designer.History.Changed` after `Configure` |
| Omit an embedded designer's initial setup | Capture `designer.History.Cursor` after `Configure` and call `Edits(cursor)` while that entry remains on the active branch |
| Compare final snapshots | `current.Matches(target)` |

`NextStep` returns null at a match. `StepsTo` establishes the anatomy before comparing settings whose defaults depend on it. A slot replacement counts as one step and clears the previous occupant's dependencies. `Edits` snapshots the active undo branch through the current cursor. Bulk actions expand into single steps. To compare an embedded designer's result with its original design even if the player undoes the initial entry, use `initial.StepsTo(edited)`.

When a game needs the live edits, the `Changed` event supplies both immutable snapshots. It fires once per history entry or cursor move. Camera motion, previews, repeated input at a limit and playback leave the cursor unchanged. For example, attach this recorder to a configured designer.

```csharp
var log = new System.Collections.Generic.List<string>();
var initial = designer.History.Current;
void Record(Genome before, Genome after)
{
    foreach (var step in before.StepsTo(after))
        log.Add(step.Encode());
}
designer.History.Changed += Record;

// When recording ends, detach the handler.
// designer.History.Changed -= Record;
```

Replay the logged tokens once, in order, starting from `initial`. A single click to load a preset can produce many steps. Undoing a replacement may restore a part, a style, an Aspect and multiple settings. Use the event to observe changes. An importing game that restricts edits can present its own choices using `CanApply` and its own game rules before calling `Apply`.

For a complete save, use `Genome.Encode()` and `Genome.TryDecode` in the runtime. Use [WF1 codes](#portable-designs) to exchange complete designs with the standalone editor. A complete save is also a convenient checkpoint between groups of edits.

Use `design.Swims` and `design.MotionName(speed)` to derive motion labels from anatomy. See [Watching movement](Motion.md) for the gait combinations.

### Use the example library

`Form.All` keeps its 25 original entries and indices. [Variations.All](../Assets/Wildform/Runtime/Variations.cs) supplies thirteen additional recipes. The designer groups both sources into Realistic and Mythical using `Form.IsMythical`. For the full list, iterate from zero to `Form.RecipeCount - 1` with `Form.RecipeAt(i)`. Use `Form.RecipeIndexOf(design)` to look up an exact match. Store the genome itself for persistence.

```csharp
var example = System.Array.Find(Variations.All, item => item.Name == "Aurelith");
var start = example.Basis?.Genome ?? new Genome();
foreach (var step in start.StepsTo(example.Genome))
    start = step.Apply(start);
Debug.Assert(start.Matches(example.Genome));
```

Each of the thirteen examples has a [complete code and a list of edits](Examples/README.md) that can be read in a runtime-only game. Each step list starts from the indicated basis in this version. Save the starting genome alongside a recording if the game will change its catalogue later.

Aurelith uses the Lion as its basis and keeps the default idle stance. `BeamReach` extends the base of the antlers. On palmate antlers it also opens the cups. At zero reach the same Aspect and path still shape the rim, shaft and tines. The antlers use their own surface shader and grow forks within the two skull attachments. `HairSilver` works on both mane types. The light trail comes from Moon's `Aurora` branch and the hanging gold from Sun's `Starfall`. The tufted tail has independent `BrushLength` and `TipCurl` settings. `EyeOpening` adjusts the lids on keen and slit eyes. `MarkBorder` supports in-place surface updates.

You can wrap your own design in a recipe with `new Form(name, design, angle, elevation, basis)`. Angles are in degrees. Omitting elevation follows the body's suggested view. The optional basis documents the starting form. A custom recipe can be used directly with `NextPart` and `Step` without changing either built-in library.

## Edit a design in a game

Give the designer a dedicated scene with a Main Camera and a directional light. It sets camera and lighting properties and creates its own canvas. Place `WildformGame` on a GameObject at the origin. In a host component on the same object, configure the initial genome and the return action in `Awake`. Include the two scenes in the build and substitute the name of your game scene below.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using Wildform;

[RequireComponent(typeof(WildformGame))]
public sealed class EditDesign : MonoBehaviour
{
    void Awake()
    {
        if (!Genome.TryDecode(PlayerPrefs.GetString("ActiveDesign"), out var design))
            design = Genome.Showcase;
        GetComponent<WildformGame>().Configure(design, edited =>
        {
            PlayerPrefs.SetString("ActiveDesign", edited.Encode());
            PlayerPrefs.Save();
            SceneManager.LoadScene("Game");
        });
    }
}
```

At the top level, the back arrow, Escape and controller B apply the current design. Inside a dialog, part editor, Aspect picker or style list they first return to the parent view. In the game, load the same key using `Genome.TryDecode`. The journal maintains three additional slots in the current Unity product's PlayerPrefs. Opening the standalone Wildform project uses its own product and storage.

On desktop, a scene with `WildformGame` alone opens the standalone title screen. The designer's Windows build command is available only in the standalone project. Include [the MIT notice](../LICENSE) in game distributions and [Inter's font license](../Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt) when shipping the designer.

## Portable designs

The runtime includes [CreatureCode](../Assets/Wildform/Runtime/CreatureCode.cs), so a game can import portable files without installing the designer. Use `CreatureCode.Encode(design)` to export a code and `CreatureCode.TryDecode(text, out var design)` to validate one without changing the editor. A UTF-8 `.wildform` file contains the same `WF1:` prefix and complete current genome. The decoder limits inputs to 512 characters, trims surrounding whitespace, checks the version, validates the genome, and requires an exact round trip. Continue using `Genome.TryDecode` for stored journal records, including older versions.

The genome payload uses `traits~paths~aspects` at standard size. The original 125 trait slots and the first 89 path slots keep their positions. A design with Barbels, Veiled fins, Forked tail or more than one attachment on a shared page uses 128 trait slots. Equipping Tall stance, Octopus mantle, Webbed arms, Ape muzzle or Knuckle walk extends the path field to 94 slots. Whale body (`Branch.Rorqual`), Baleen head (`Branch.BaleenHead`) and Whale flukes (`Branch.FlukeTail`) use indices 94, 95 and 96. They require 97 slots. Hatchet crest (`Branch.HatchetCrest`) and Twin crest (`Branch.TwinCrest`) use journal indices 97 and 98 and require 99 slots. Crescent wings (`Branch.CrescentWings`) occupy index 99. A 100-slot field also distinguishes a new fingered Lightning membrane with an empty style slot. On import, a shorter field with Lightning and no wing style receives Crescent wings 5 to preserve its original outline. Sail wings retain their style.

The Aspect field is empty when no effects are fitted. Without a skin effect, a 125-slot design with only base Aspects keeps the original positional field. With any branch or 128 trait slots, it uses `~V`. A design with an active skin effect always uses `~W`, even at rank one. Both packed layouts store two base-31 digits per fitted part that has an Aspect position, in increasing `Trait` ID order. `W` includes the fitted skin at its own ID. `V` skips the skin. The decoder rejects `W` if the skin or its effect is missing, or if an old Affinity is also present. A branch encodes its parent at five. Body (`Slot.Build`), Head, Neck, Eyes and Legs retain their positions with zero values. When loading an older design, Wildform validates the stored data before clearing Aspects and their branches on those parts. The parts, their styles and shape settings, and effects on other parts stay in place.

When legacy dimensions are the only edits and their original parents are at stage five, the encoder retains the six two-digit decimal step counts. For example, Sauropod still ends in `~140717102000`.

Independent styles below stage five and new shape controls use a fourth field beginning with `~M`. It holds an unpadded URL-safe Base64 payload with a length byte and signed settings in stable [modifier order](../Assets/Wildform/Runtime/Modifiers.cs). Only controls with a fitted owner in the original format contribute a position. This includes retired controls, so later settings keep their positions. Shared settings occupy one position. A stored zero follows the fitted form. Counts, palm width, tail angle and stroke use the value plus one when overridden. Trailing zeros are omitted. A style without any custom settings can use `~MAA`. Use the public encoder and decoder to preserve the exact canonical representation.

Older designs are checked against the original format before migration. [Skin migration](../Assets/Wildform/Runtime/SkinMigration.cs) moves a saved Fire, Frost, Bloom, Storm, Moon or Sun Affinity onto the fitted skin at its saved rank. If that creature had no skin, the decoder equips Sleek skin at stage 3. The six Affinity trait IDs and style IDs 42–45 remain reserved. A legacy style retains its own stage and sets the new parent Aspect to five.

| Retired Affinity style | Skin Aspect and path |
| --- | --- |
| Magma veins | Fire → Caldera |
| Ember flecks | Fire → Phoenix |
| Aurora under Frost | Moon → Aurora |
| Rime | Frost → Glacier |

Use `Catalogue.Groups` and `Branches.For(part)` to populate new selection menus. Style IDs 67 (journal slot 67, Blade crest) and 73 (journal slot 75, Veined wings) are retired. Imported parts keep their stage, shape settings and local Aspect, with the retired style cleared. `Branches.Get(id)` returns `null` for a retired ID. Retired details follow the current base stage on import. An old light trail becomes Aurora when the mane has no Aspect or an unbranched Moon. Other Aspects keep their original choice. A migrated code can therefore change on export. Update both ends before exchanging new designs or replaying edits. The decoder accepts up to 512 characters including the prefix. Invalid values, missing anatomy, truncated payloads and noncanonical share codes are rejected.

Call `WildformGame.ImportGenome(code)` on a running designer to apply a design in one undoable step. Importing never writes a journal slot or invokes the host callback. The host still receives the current design when the player returns.

## WebGL integration

[WebPlayer.html](WebPlayer.html) is a small standalone example of the bridge below. In the standalone project, build the sample scene to a directory named `Web` with Unity's Web profile, compression disabled and file name hashing off. Copy the example to `Web/index.html` beside the generated `Build` folder. Serve that directory over HTTP with the `.wasm` MIME type `application/wasm`. **Design code** lets you open, save and exchange a `.wildform` file. **Portrait** captures the current creature. All transfers in the example stay on the device.

The standalone web build opens Forms. A URL such as `?form=Blue%20Whale`, `?form=Water%20Dragon` or `?form=Dragonfly` starts with the named form, defaulting to Kitsune. Set the HTML canvas ID to `unity-canvas`, set `tabindex="0"`, and focus the canvas after loading. Register these optional callbacks on the page before creating the Unity instance.

| Callback | When it runs |
| --- | --- |
| `window.wildformGenome(code)` | At first display and on edits, including undo and redo. Replay frames are excluded. |
| `window.wildformImportResult(ok, message)` | After validation, with a boolean and a short message. |
| `window.wildformPortrait(uri)` | After capture, with a 640 × 480 JPEG data URL or an empty string on failure. |

The sample scene's GameObject is named `Wildform`. After `createUnityInstance` resolves, use these messages from the hosting page.

```js
instance.SendMessage("Wildform", "ExportGenome")
instance.SendMessage("Wildform", "ImportGenome", code)
instance.SendMessage("Wildform", "CapturePortrait")
```

The portrait uses the current orbit and pose. The camera fits the creature into the frame and excludes the editor interface. Wait for the portrait callback before requesting another image. The [JavaScript bridge](../Assets/Wildform.Designer/Plugins/WebGL/Sharing.jslib) passes data only to the host page. The host decides when to save or publish a creation.
