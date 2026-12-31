namespace Wildform
{
    static partial class EarHints
    {
        static readonly string[][] pinnaGrowth={
            new[]{"Kindle the listening edge.","The rim warms","A red seam climbs","The bowl draws tall","Flames twist up the fold","A flame flickers above each ear","Flames roll up the lower rim","Tongues of fire sweep up the frill"},
            new[]{"Draw the flame into scarlet vanes.","Crimson spreads","The rim begins to split","Gold traces the folds","The vanes sweep back","Red pinions lift with each flick","A feathered flame sweeps outward","Flame streams off the upper rays"},
            new[]{"Harden the ear into fissured basalt.","Embers gather inside","Dark crust thickens","The lip fractures","Cracks glow from below","Heat wells inside a heavy black ear","Embers pulse in low stone cups","Lava pulses through a broken rim"},
            new[]{"Cut the rim into ice facets.","A blue sheen gathers","Cold lines spread","Ice sharpens the folds","The lip turns jagged","Ice teeth climb the upright rim","A serrated ice shelf tips forward","A pale saw of ice opens wide"},
            new[]{"Fuse the ridges into glacial ice.","The seams turn teal","The lip turns solid","Blue planes intersect","A crystal crest rises","A tall pane of ice leans outward","Deep ice shelves turn as one","Twin planes of ice tilt in unison"},
            new[]{"Settle soft snow over the edge.","The lip pales","Frost softens","White drifts gather","The top starts to droop","A snowy hood dips with each turn","The snowy lobe hangs low","Pale banks hang below the cheek"},
            new[]{"Grow the listening folds into leaf tissue.","Veins turn green","The cup unfurls","Leaf lobes emerge","Green ripples down the lip","A scalloped leaf turns to listen","A leaf scoops up from the cheek","Broad lobes breathe between ribs"},
            new[]{"Open a cup of rose petals.","Pink washes the folds","The base narrows","Petals fill the bowl","The lip blushes gold","A tall petal cup opens slowly","A rounded bloom opens sideways","Petals open across the frill"},
            new[]{"Carve the rim into hooked thorns.","Bark lines the cup","The rib turns woody","Points break through","The barbs lean back","A hooked bramble twitches","Twin rows of thorns prick up","Thorns spring from a tight web"},
            new[]{"Draw a gust through the folds.","Indigo shadows gather","Wind curls the lip","The edge buckles","The cup starts to roll","A rolling crest follows each turn","A gust ripples through the scoop","Wind whips a rippling edge"},
            new[]{"Roll the edge into a storm bank.","Dark folds gather","The lip thickens","Blue swells coil","The crests overlap","Cloud folds tumble over the bowl","The upper bank rolls forward","A low squall sweeps the ridges"},
            new[]{"Crease the rim into a bolt.","Violet arcs gather","A seam flares","Sharp corners break through","The crease forks","The ear snaps into a sharp bend","A fork of light cuts the rim","A lightning fork flashes open"},
            new[]{"Bend the bowl into a silver arc.","Pearl coats the fold","The ear thins","A hollow opens","The rim curves inward","A silver hook rocks gently","A silver arc cradles the cheek","Two silver horns frame a hollow"},
            new[]{"Let light spill through the folds.","Mint softens the silver","The web turns sheer","Light washes across","The folds drift apart","A long veil floats above the ear","A gauzy fold streams sideways","A curtain of light rolls down the rays"},
            new[]{"Curl the ear into a dark hook.","Shadow fills the cup","Violet lines the lip","The ear narrows","The tip turns inward","A dark hook coils toward the brow","A shadow arches and curls under","Shadow fingers grasp at the air"},
            new[]{"Gather light in a golden cup.","Amber lines the cup","Gold reaches the lip","The bowl fills out","The ridges catch light","Gold wells up in a broad cup","A gilded scoop tilts toward sound","A pleated arc of gold springs open"},
            new[]{"Raise a comb of sunrise rays.","Rose tints the ear","The lip grows points","Gold crests rise","The ridges spread","Sunrise rays climb a high rim","A bright comb climbs the upper lip","High rays open like a sunrise"},
            new[]{"Draw light into trailing streaks.","Indigo pools inside","Amber threads form","The tip draws out","Gold flows to the edge","A gilt spear trails the head turn","A golden tail dips below the ear","Gold glides along copper folds"}
        };

        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            var profile=g.FittedEar(part);
            if(profile==EarProfile.None || family==Aspect.None)return null;
            int row=3*((int)family-1)+(path==AspectBranch.None?0:1+((int)path-1)%2);
            rank=UnityEngine.Mathf.Clamp(rank,0,Catalogue.MaxRank);
            return profile switch {
                EarProfile.Round or EarProfile.Fan=>Conchs(row,rank,profile==EarProfile.Fan),
                EarProfile.Long or EarProfile.Tufted=>Spires(row,rank,profile==EarProfile.Tufted),
                EarProfile.Split=>sprayGrowth[row][rank],
                EarProfile.Pointed when family==Aspect.Bloom=>leafGrowth[row-6][rank],
                _=>pinnaGrowth[row][rank<5?rank:profile==EarProfile.Frilled?7:profile==EarProfile.Lateral?6:5]
            };
        }
    }
}
