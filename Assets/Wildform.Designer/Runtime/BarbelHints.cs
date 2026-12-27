namespace Wildform
{
    static class BarbelHints
    {
        // Family, then its two branches in AspectBranch order. The first
        // line in each row introduces the design before the first edit.
        static readonly string[][] stages={
            new[]{"Kindle a fringe of living flame.",
                "The whisker tips glow","Warm ripples lift the ends","Flame splits along each shaft",
                "Fine tongues flicker upward","Fire streams from the cheeks"},
            new[]{"Comb the flames into scarlet vanes.",
                "Rose edges the flame","A gold seam opens","Slender vanes sweep back",
                "The outer plumes lift","Scarlet streamers flare in waves"},
            new[]{"Sheathe molten threads in basalt.",
                "The flames draw inward","Patches of crust harden","Lava glows between the scales",
                "Basalt weighs the tips down","Molten seams pulse under stone"},

            new[]{"Freeze the whiskers into ice combs.",
                "Frost glazes the tips","The shafts stiffen","Ice needles split from the sides",
                "Crystal ridges catch the light","Frozen combs point downward"},
            new[]{"Fuse each comb into a blue spear.",
                "The needles draw together","Deep blue fills the shaft","The facets broaden",
                "Sharp ridges fuse","Glacial spears dip as one"},
            new[]{"Grow a fringe of feathery rime.",
                "The ice turns pale","A fine mist forms","Small forks dust the edges",
                "Frost softens each ridge","White fringes drift in cold air"},

            new[]{"Train vines along the jaw.",
                "Green shoots curl","Sap winds around the stems","Young leaves unfold",
                "Leaves spread on both sides","Tendrils twine below the jaw"},
            new[]{"Open blossoms on trailing vines.",
                "Rose buds gather at the leaves","Stems bow under the buds","Cupped petals open",
                "The flowers spread","Full blossoms nod on the vines"},
            new[]{"Turn the vines into hooked briars.",
                "The tips draw back","The stems turn woody","Thorns replace the leaves",
                "The spurs hook inward","Barbed tendrils flex and catch"},

            new[]{"Wind charged wires around the jaw.",
                "Blue light runs down the tips","A current coils around each wire","Small arcs peel away",
                "Bright coils shiver","Twin currents twist and flash"},
            new[]{"Braid wind into rolling spirals.",
                "The wires curl inward","Wind wraps the coils","Broad ribbons twist together",
                "The spirals widen","Blue vortices roll in pairs"},
            new[]{"Fork the whiskers into lightning.",
                "The tips kick outward","Violet sparks run down the spine","The bends sharpen",
                "Charged forks lengthen","Lightning snaps along the forks"},

            new[]{"Drape the jaw in strands of pearl.",
                "A pale sheen spreads","The strands dip","Pearl ridges swell",
                "A thin veil catches the light","Silver loops rise and fall"},
            new[]{"Draw out curtains of polar light.",
                "Green light touches the hem","The strands turn translucent","Soft waves ripple through",
                "The veils drift apart","Luminous silk rolls in the wake"},
            new[]{"Curl dark feelers around the chin.",
                "The tips darken","Purple lines the edges","Dark tendrils hook back",
                "Violet rims fold inward","Shadowy feelers slowly grasp"},

            new[]{"Gild the jaw with rays of light.",
                "Gold spreads from the tips","The strands arch","Golden spurs unfold",
                "Raised flutes gleam","Gilded fans open and settle"},
            new[]{"Fan the rays into a sunrise.",
                "A blush warms the tips","The arches lift","Fine rays stretch out",
                "Rose spines fan apart","Warm light sweeps up the fan"},
            new[]{"Pull gold into falling streaks.",
                "The shafts darken","The arches stream back","Bright trails peel away",
                "Fine sparks trace the edges","Amber trails plunge in waves"}
        };

        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(part!=Trait.Barbels || family==Aspect.None)return null;
            int row=3*((int)family-1)+(path==AspectBranch.None?0:1+((int)path-1)%2);
            return stages[row][UnityEngine.Mathf.Clamp(rank,0,Catalogue.MaxRank)];
        }
    }
}
