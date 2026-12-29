namespace Wildform
{
    // Each triple describes a parent and its two paths in catalogue order.
    static partial class CrownHints
    {
        static readonly string[][] racks={
            new[]{
                "Upright fire runs along open forks","Long forks surge into a high flame","Broad coal seams fill a low rack",
                "Ice spreads out in level branches","Tall prisms brace the upper forks","Pale curls droop from the beam",
                "Green shoots unfold around an arch","The boughs dip as petals open","Thorns reach past the brow",
                "Swept branches lean in the wind","The high forks twist back together","Lightning snaps through angular tines",
                "Silver tines turn toward each other","Long ribbons sway above the fork","Dark fingers slowly curl inward",
                "Golden forks open on an upright beam","Wide rays open from the brow","Amber trickles from bowed branches"
            },
            new[]{
                "Tall flames rise from a low rim","The inner flames surge skyward","Low basalt ridges broaden the bowl",
                "Ice blades spread from a shallow cup","Tall ice fins rise in staggered steps","Pale points fold over the lip",
                "Green lobes open around the hollow","Petals nod along a scalloped edge","Inward hooks close above the bowl",
                "The rim rolls into a banked wave","A spiral gust bends the high edge","Jagged prongs snap out in a fan",
                "Two crescents cradle the hollow","A curtain of light ripples along the lip","Dark talons draw the rim inward",
                "Light wells up in the hollow","Wide rays tilt open at first light","Molten gold drips from the sunstone"
            },
            new[]{
                "A second tier flickers above the first","A fire lance rises above each fork","Ember teeth flare from a low beam",
                "Cold spears thrust to either side","A high rank of prisms locks in place","Curved spears droop in soft layers",
                "Green spikes open in staggered rows","Petals tip the bowed outer spears","A thorn hedge leans over the brow",
                "Raked spears bend into the wind","The outer spikes wheel in a gust","Kinked spears recoil in pairs",
                "Slender arcs cross above the rack","Long waves of color stream back","Dark claws close around the inner row",
                "Golden spikes radiate in two tiers","The outer rays turn toward the light","Amber runs below the falling points"
            }
        };

        public static string Stage(Genome g,Trait part,Aspect family,AspectBranch path,int rank)
        {
            if(rank!=Catalogue.MaxRank || Catalogue.Get(part).Slot!=Slot.Crown)return null;
            int i=path==AspectBranch.None?3*((int)family-1):3*(((int)path-1)/2)+1+((int)path-1)%2;
            if(i<0 || i>=18)return null;
            var labels=part switch {
                Trait.Horn=>HornLabels[g[Branch.SpiralHorn]>0?1:g[Branch.ForkedHorn]>0?2:g[Branch.HornBuds]>0?3:0],
                Trait.SweptHorns=>HornLabels[4],
                Trait.Antlers=>racks[g[Modifier.Palmation]>0?1:g[Branch.SpikedAntlers]>0?2:0],
                Trait.Tusks=>SensorLabels[g[Branch.CurledTusks]>0?1:g[Branch.BladeTusks]>0?2:0],
                Trait.Feelers=>SensorLabels[g[Branch.FanFeelers]>0?4:g[Branch.BeaconFeelers]>0?5:g[Branch.ClubFeelers]>0?6:3],
                Trait.PlumeCrest=>CrestLabels[0],
                Trait.CranialBlade=>CrestLabels[g[Branch.HatchetCrest]>0?2:g[Branch.TwinCrest]>0?3:1],
                _=>null
            };
            return labels?[i];
        }
    }
}
