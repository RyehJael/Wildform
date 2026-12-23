# Wildform variations

![Twelve creatures built with the same interchangeable parts](Gallery.jpg)

Open **Forms → Variations** or press **F** twice from the part browser. Choose a portrait to edit the finished animal. To see how it was made, press **I** and choose **Start from**. Press **Space** or **Apply one step** to follow the changes. Hold to repeat. Use **W / S** to browse the pages for a single design. A click on a setting opens its editor if the part is fitted. Close the recipe and use **Z** to undo a step.

Each name links to a complete `.wildform` file. Open it in a text editor and copy the whole line into Wildform with **Ctrl+V**. [Designs.txt](Designs.txt) lists the parts and settings in each finished design. Settings left at their natural values are omitted.

| Variation | Start | Steps | Try this |
| --- | --- | ---: | --- |
| [Tiger](Tiger.wildform) | Lion | [85](Steps/Tiger.txt) | Remove the mane and tail tuft. Change the size and contrast of Stripes. |
| [Leopard](Leopard.wildform) | Lion | [82](Steps/Leopard.txt) | Give the same cat a lighter frame and a longer tail. Adjust Rosettes separately from the base coat. |
| [Flowering Stag](Flowering%20Stag.wildform) | Moose | [90](Steps/Flowering%20Stag.txt) | Curve the branches inward. Turn off Bloom on the antlers to inspect the silhouette. |
| [Dolphin](Dolphin.wildform) | Shark | [136](Steps/Dolphin.txt) | Adjust the forehead and narrow the muzzle. Try different dorsal positions and fluke angles. |
| [Dragonfly](Dragonfly.wildform) | Blank | [169](Steps/Dragonfly.txt) | Open Veined wings → More. Decrease taper, shorten the hindwings and watch the four lobes change. |
| [Sun Moth](Sun%20Moth.wildform) | Blank | [125](Steps/Sun%20Moth.txt) | Compare the veined wing settings with Dragonfly. Try removing the Sun Aspect and Mosaic wings style. |
| [Crystal Centipede](Crystal%20Centipede.wildform) | Blank | [151](Steps/Crystal%20Centipede.txt) | Add segments without lengthening each one. Change leg pairs and spacing separately. |
| [Storm Beetle](Storm%20Beetle.wildform) | Blank | [141](Steps/Storm%20Beetle.txt) | Widen the shell, adjust the stance, then try a different shape in Crown. |
| [River Drake](River%20Drake.wildform) | Water Dragon | [116](Steps/River%20Drake.txt) | Change the spacing of its three leg pairs along the sinuous body. Watch it crawl. |
| [Ice Griffin](Ice%20Griffin.wildform) | Griffin | [47](Steps/Ice%20Griffin.txt) | Compare the folded and open feathers. Adjust layers, sweep and tail spread. |
| [Moon Octopus](Moon%20Octopus.wildform) | Octopus | [86](Steps/Moon%20Octopus.txt) | Change the number and curl of tentacles. Edit eye pairs and the crest independently. |
| [Solar Mare](Solar%20Mare.wildform) | Unicorn | [69](Steps/Solar%20Mare.txt) | Vary the length and flow of the mane. Swap Sun on the mane while keeping the tail golden. |

## Shape a body

![Change the number of segments, their length and their thickness independently](Segments.jpg)

Start from blank and choose **Body → Segmented body**. The first four views use the same camera scale. Increase **Segments** from 4 to 8. Give **Segment length** three positive steps and then give **Thickness** three. To make the fifth creature, add one more segment, fit **Jointed legs** and raise **Pairs** to 6. For the last creature, open **Variations → Crystal Centipede** to see how the same body looks with 14 segments, 12 pairs of legs, spines and Geode hide.

## Change one color at a time

![Two color recipes on each of Butterfly, Phoenix and Snake](Colors.jpg)

Start with the original form in each row. Under **Traits**, Amber pigment colors the Butterfly's wing panels and Melanism supplies its dark outlines. On Snake, use Leaf camouflage. On Phoenix, use **Affinity → Fire**. Each hue step turns the color by 5°. The two alternatives in a row each start from the original.

## Replay a design in Unity

The numbered links above open lists of individual edits in order. Each line is one `DesignStep`. Start from the listed form in the same version of Wildform. A blank start means `new Genome()`. The following example uses only `Wildform.Runtime` and follows the 85 edits from Lion to Tiger.

```csharp
using System;
using System.IO;
using Wildform;

public static class ExampleReader
{
    public static Genome ReadTiger(string examplesFolder)
    {
        var design = Array.Find(Form.All, f => f.Name == "Lion").Genome;
        var path = Path.Combine(examplesFolder, "Steps", "Tiger.txt");
        foreach (string token in File.ReadLines(path))
        {
            if (!DesignStep.TryDecode(token, out var edit))
                throw new InvalidDataException(token);
            var next = edit.Apply(design);
            if (next == design)
                throw new InvalidDataException("Unexpected starting state at " + token);
            design = next;
        }

        var code = File.ReadAllText(Path.Combine(examplesFolder, "Tiger.wildform"));
        if (!CreatureCode.TryDecode(code, out var tiger) || !design.Matches(tiger))
            throw new InvalidDataException("The steps and finished design disagree.");
        return design;
    }
}
```

To begin from a different animal, use `start.StepsTo(tiger)` to generate a fresh sequence. A host game can show each step as an upgrade, decide when to offer it and assign its own gameplay effects.
