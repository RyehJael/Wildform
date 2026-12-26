namespace Wildform
{
    static partial class SideHints
    {
        // A mantle has no wrist. Its long attached seam carries the
        // movement of the leading edge all the way to the tail.
        static readonly string[][] mantleGrowth={
            new[]{"Kindle a line of waving flame.","The seam smoulders","Hot ripples cross the rim","Red tongues rise","Flames trail astern","A running fire leaps down the mantle"},
            new[]{"Sweep the flames into pinions.","The flames turn crimson","Gold ribs lengthen","The vanes separate","The rear pinion lifts","Long pinions rise in a fiery wave"},
            new[]{"Build a shelf of volcanic rock.","A coal crust forms","Dark ledges thicken","Fissures cut the shelves","The outer ledge splits","Lava wells between basalt terraces"},
            new[]{"Freeze the lip into teeth.","The rim pales","Ice creases the web","Jagged facets meet","Teeth reach forward","A saw of ice bites into the current"},
            new[]{"Raise a bank of blue ice.","Folds fuse together","The leading face rises","Wide planes lock","Ice cleaves into ridges","A sheer ice wall banks as one"},
            new[]{"Soften ice into overhanging drifts.","The blue softens","Snow gathers in folds","White banks round over","The lip curls under","Soft drifts bob low in the wake"},
            new[]{"Unfurl overlapping leaf lobes.","Green veins spread","The edge begins to cup","Broad leaves open","The veins arch up","A frond unfurls along the flank"},
            new[]{"Open a ruffle of petals.","Rose washes the ribs","The folds round out","Petal cups deepen","The rim blushes gold","A wave of petals opens from front to back"},
            new[]{"Harden the veins into hooked thorns.","The veins darken","Woody ribs thicken","Spines push through","The barbs hook back","Recurved thorns twitch in sequence"},
            new[]{"Gather a swell along the mantle.","Clouds shade the folds","The lip rises","Two swells form","The crests roll over","Twin waves roll down the flanks"},
            new[]{"Roll the margin into a storm front.","Steel blue clouds gather","A low bank forms","The lip rolls inward","The folds billow","A rolling squall churns along the seam"},
            new[]{"Split the web into lightning forks.","Violet fills the rim","Bright creases zigzag","The lip cuts inward","Forks flare out","Electric forks snap open in bursts"},
            new[]{"Draw the mantle into a crescent.","Silver lines the lip","A hollow forms","The ends rise","The horns extend","A silver crescent rocks in the tide"},
            new[]{"Loosen the edge into curtains of light.","Lilac melts into mint","The folds grow sheer","Long waves separate","Light spills aft","Veils of light drift through one another"},
            new[]{"Curl the folds into grasping shadows.","The rim darkens","Violet traces the folds","Deep clefts open","The tips curl under","Dark fingers coil below the mantle"},
            new[]{"Flare a pleated disc of gold.","A warm rim glints","The fan fills out","Golden pleats rise","The arc broadens","The sunlit fan pulses from its seam"},
            new[]{"Open shafts of sunrise.","Rose grazes the seam","Gold bands sharpen","The rays spread","The forward rays rise","A sunrise comb draws forward and opens"},
            new[]{"Stretch the rim into falling streaks.","The seam turns indigo","Amber seams appear","The edge streams back","Long trails sink","Gilded streamers cascade into the wake"}
        };
        static string Mantle(int row,int rank)=>mantleGrowth[row][rank];
    }
}
