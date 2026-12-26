namespace Wildform
{
    static partial class BackHints
    {
        // The first steps travel down each shaft. At full growth the
        // socket pattern determines how the whole field moves together.
        static readonly string[][] spineSteps={
            new[]{"Kindle a crest of dancing flames.",
                "Embers color the points","Hot tips begin to waver","Side flames lick upward","The tallest tongues twist free",
                "Flames leap along the crest","Fire dances in crystal clefts","Fans of flame flicker in rows","Little flames ripple over the flanks"},
            new[]{"Sweep the fire back into pinions.",
                "The flames lean back","Scarlet vanes unfold","Gold runs out along the edges","Pinions lift on a hot updraft",
                "Fiery pinions rise in a train","Scarlet blades flare in pairs","Burning quills fan out behind","Scarlet barbs stream with the wake"},
            new[]{"Split dark basalt with molten seams.",
                "The tips darken","Hot seams open","The shafts settle into rock","A red glow wells up in the cracks",
                "Lava pulses in broken crags","Molten seams split the prisms","Basalt teeth smolder in rows","Low vents glow among the scales"},
            new[]{"Harden the spines into blades of ice.",
                "Blue gathers at the tips","The edges turn to glass","Slivers break through the sides","Cold light glides over the facets",
                "Ice teeth lean forward","Blue crystals cleave in pairs","Ice needles splay in fans","Short icicles bristle all around"},
            new[]{"Raise a ridge of towering blue ice.",
                "The ice thickens","The tallest shards rise","Twin blades split apart","Deep blue facets catch the light",
                "A broken glacier climbs the ridge","Prisms rise in jagged peaks","Banks of ice crowd together","Ice spires jut out in clusters"},
            new[]{"Feather the ice with drifting rime.",
                "The ice turns pale","Heavy tips bend low","Soft white barbs spread","A frosted fringe sways gently",
                "Rime combs curl over the spine","White fronds drape the crystals","Frost drifts across bowed quills","Snowy curls drape the flanks"},
            new[]{"Unfurl the spines into a leafy crest.",
                "Green steals up the shafts","Pale veins appear","New leaves uncurl","Broad blades cup the light",
                "Leaves arch to either side","Leafy gems open in pairs","Green blades sway in fans","Small leaves overlap like scales"},
            new[]{"Open pink flowers among the leaves.",
                "Pink flushes the tips","The first petals part","The outer petals spread","Light warms the flower hearts",
                "A row of blossoms nods in bloom","Rose cups open between gems","Petals open along the outer rows","Flowers open among closed buds"},
            new[]{"Bend woody thorns into hooks.",
                "The stems turn russet","Fine barbs emerge","The shafts crook sharply","Thorns curl back on themselves",
                "Hooked briars arch along the spine","Hard thorn pairs rake forward","Thorny quills lean into the wind","Tiny hooks bristle in every gap"},
            new[]{"Sweep the points into the wind.",
                "Violet tips stir","The shafts bend together","Side vanes catch a gust","The ridge bows in a wave",
                "Low blades shiver in the gale","Gem spurs rake sharply back","Quills stream almost flat","Slanting barbs ripple in gusts"},
            new[]{"Roll the vanes into low, cloudy curls.",
                "Wind rounds the tips","Pale folds gather","The edges curl around","Light rolls through the folds",
                "Cloud curls roll along the ridge","Pale billows wrap the crystals","Low curls sweep over the quills","Mist rolls around the flanks"},
            new[]{"Break the shafts into charged forks.",
                "The edges spark","Sharp elbows form","The first forks split","Bright pulses race to the tips",
                "Jagged forks flash in sequence","Twin crystal forks discharge","A fan of forks flashes violet","Forked spikes flare in bursts"},
            new[]{"Bend silver blades into crescents.",
                "Pearl coats the tips","Slender arcs emerge","A pale inner edge unfolds","The arcs lean into the tide",
                "Crescents curve toward the nape","Silver prisms bow together","Pearly quills bend in waves","Silver hooks curl around the body"},
            new[]{"Trail ribbons of polar light.",
                "Pearl fades to lilac","Mint trails slip free","The ribbons ripple backward","Soft light pours through the folds",
                "Pastel veils float over the spine","Silk streams from paired gems","Light ripples through a wide fan","Wisps trail from the flanks"},
            new[]{"Turn the arcs into curling shadows.",
                "Darkness fills the tips","Violet outlines a hook","Shadow strands reach outward","The ends curl down to grasp",
                "Dark tendrils coil over the ridge","Black talons curl around gems","Long hooked quills grasp below","Shadow hooks curl toward the skin"},
            new[]{"Spread blades of warm gold.",
                "Amber pools in the tips","The points flatten","Gold edges spread apart","Light climbs the blades",
                "Gold blades flare to either side","Amber prisms splay in pairs","Gold quills open into fans","Golden points radiate outward"},
            new[]{"Open the ridge into a fan of sunlight.",
                "Rose light fills the blades","Fine rays split away","Longer rays climb","The edges brighten to pale gold",
                "A high fan of light opens","Twin banks of gold rise together","Wide fans blaze along the spine","Bright lances flare over the back"},
            new[]{"Draw out falling streaks of gold.",
                "Amber darkens at the tips","Fine threads trail out","The blades stream backward","Gold races down the filaments",
                "Low streaks spill along the ridge","Ruby prisms trail golden threads","Long quills shed trails of light","Amber threads sweep into the wake"}
        };

        static string Spines(int row,int rank,int style)=>spineSteps[row][rank>=5?5+style:rank];
    }
}
