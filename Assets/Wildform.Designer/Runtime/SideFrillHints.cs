namespace Wildform
{
    static partial class SideHints
    {
        // On a frill each ray has its own branching filaments. The shaft
        // and the filaments change together as the chosen path develops.
        static readonly string[][] frillGrowth={
            new[]{"Kindle the gills from within.",
                "Embers warm the tips","The stalks arch up","Thin flames split away",
                "Hot filaments dance","Flames lick up the cheek"},
            new[]{"Comb the flames into scarlet plumes.",
                "Scarlet barbs emerge","The upper plume lifts","The barbs sweep back",
                "Gold burns through the forks","Scarlet pinions ride the stroke"},
            new[]{"Raise vents of smouldering rock.",
                "The flames draw in","Dark shafts thicken","Cracks glow with lava",
                "The lips of the vents glow","Magma wells up in basalt gills"},
            new[]{"Harden the fringe into ice needles.",
                "The tips turn blue","Cold stiffens the shafts","Sharp planes glint",
                "Icy spurs grow in pairs","A spray of ice needles opens"},
            new[]{"Fold the gills into glacial spires.",
                "Deep blue fills the folds","Broad facets rise","The tallest spire lifts",
                "Prisms crowd together","A ridge of blue glass rises"},
            new[]{"Drape each branch with soft rime.",
                "Pale edges soften","The shafts dip","Fine barbs comb downward",
                "The fringe turns white","Frosted fronds bow and sway"},
            new[]{"Turn the frills into a leafy spray.",
                "Green veins spread","The stalks bow outward","Leaves open in the folds",
                "Young leaves curl back","Leafy fronds fan out"},
            new[]{"Unfurl flowers among the gills.",
                "Rose tints the leaf tips","The branches gather","Petals begin to cup",
                "Pink fans open in layers","Rosy clusters nod on green stems"},
            new[]{"Arm each bough with hooked thorns.",
                "The stems darken","Wood stiffens the forks","Sharp thorns emerge",
                "The tips turn inward","Barbed branches curl into hooks"},
            new[]{"Sweep the gills into charged crests.",
                "Purple rims glint","The shafts stream back","Narrow folds ripple",
                "Bright edges shiver","A gust races through the fringe"},
            new[]{"Roll the fronds into cloud banks.",
                "The crest draws in","Rounded folds gather","The rim rolls over",
                "Pale billows swell","Low clouds roll along the cheek"},
            new[]{"Fork the gills into bright arcs.",
                "Violet lines sharpen","The stalks kink","Fresh forks split away",
                "Charge climbs the edges","Forked ridges flash in sequence"},
            new[]{"Curve the frills like polished pearl.",
                "Silver tips glimmer","The stalks bend","Soft folds catch the light",
                "Pearl curls frame the face","Lucent arches drift apart"},
            new[]{"Trail curtains of light in the water.",
                "Pale green joins the lilac","The folds lengthen","Fine veils turn clear",
                "Silken rays ripple","Polar light flows in ribbons"},
            new[]{"Coil dark tendrils around the gills.",
                "The stalks dim","Violet rims emerge","Slender forks curl down",
                "Shadows gather in the folds","Dark tendrils reach and coil"},
            new[]{"Fan the gills into blades of gold.",
                "Amber glows at the tips","The blades straighten","Gold fills the ribs",
                "Short rays part the fringe","Gilded blades flare outward"},
            new[]{"Raise a fan of coral and gold.",
                "Coral warms the shafts","The upper rays rise","The lower rays spread",
                "Gold pours to the edges","Broad rays open in a warm fan"},
            new[]{"Draw out falling strands of gold.",
                "The roots turn plum","Thin strands lengthen","Amber pools at the tips",
                "The fringe bows under the glow","Golden streaks fall in layers"}
        };

        static string Frills(int row,int rank)=>frillGrowth[row][rank];
    }
}
