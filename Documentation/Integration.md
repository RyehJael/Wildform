# Use Wildform in a Unity project

Use Unity 6000.3.10f1 with Universal Render Pipeline 17.3. The runtime runs on its own. Install the designer as well if players should edit creatures in a scene.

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
            .WithAspect(Trait.DiscBody, Aspect.Moon, 2);
        actor = new Creature(transform, design, Resources.Load<Shader>("Wildform/Porcelain"));
    }

    void Update() => actor.Animate(Time.deltaTime, MotionSpeed.Slow, null, 1, 1);

    void OnDestroy() => actor?.Dispose();
}
```

Move and rotate the parent for world movement. `Animate` poses the generated rig in place. `MotionSpeed.Idle`, `Slow` and `Fast` select the creature's gaits. Pass the old creature as the fourth constructor argument when changing form. Dispose the old creature after construction and advance the last argument of `Animate` from zero to one for the growth transition.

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

At the top level, the back arrow, Escape and controller B apply the current design. Inside a dialog, aspect picker or path list they first return to the parent view. In the game, load the same key using `Genome.TryDecode`. The journal maintains three additional slots in the current Unity product's PlayerPrefs. Opening the standalone Wildform project uses its own product and storage.

A scene with `WildformGame` alone opens the standalone title screen. The designer's Windows build command is available only in the standalone project. Include [the MIT notice](../LICENSE) in game distributions and [Inter's font license](../Assets/Wildform.Designer/Resources/Wildform/Inter-LICENSE.txt) when shipping the designer.
