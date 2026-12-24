using System;

namespace Wildform
{
    // Permanent IDs in design steps and saves. An Aspect branch belongs to
    // a particular installed part, even if several share the same element.
    public enum AspectBranch
    {
        None, Phoenix, Caldera, Glacier, Snowfall, Orchard, Briar,
        Tempest, Lightning, Aurora, Eclipse, Daybreak, Starfall
    }

    public sealed class AspectBranchInfo
    {
        public readonly AspectBranch Id;
        public readonly Aspect Parent;
        public readonly string Name;
        public readonly string Description;
        readonly string[] stages;

        internal AspectBranchInfo(AspectBranch id,Aspect parent,string name,string description,params string[] stages)
        {
            Id=id;
            Parent=parent;
            Name=name;
            Description=description;
            this.stages=stages;
        }

        public string Stage(int rank)=>rank<=0?Description:stages[Math.Min(rank,stages.Length)-1];
    }

    public static class AspectBranches
    {
        public const int UnlockRank=5;
        public const int MaxRank=5;
        public static readonly AspectBranchInfo[] All={
            new(AspectBranch.Phoenix,Aspect.Fire,"Phoenix","A fan of living fire feathers",
                "A feather rises from the embers","Paired vanes flare out","Gold barbs split from each shaft",
                "A second fan burns rose red","White-hot pinions shed sparks"),
            new(AspectBranch.Caldera,Aspect.Fire,"Caldera","Black glass and molten fountains",
                "Obsidian splits at a molten seam","Lava wells up between the rocks","A fountain bursts through the vent",
                "Flying cinders trail liquid fire","Broken basalt floats above the vent"),
            new(AspectBranch.Glacier,Aspect.Frost,"Glacier","A cathedral of blue crystal",
                "A prism breaks through the rime","Twin spires rise on either side","Fractures catch the light",
                "Smaller facets grow at the base","A crown of shards hangs in the air"),
            new(AspectBranch.Snowfall,Aspect.Frost,"Snowfall","Drifting lace and snow flurries",
                "Six ice needles join at the heart","Fern tips grow along each needle","A flurry curls around the star",
                "Smaller snowflakes drift free","A second spiral scatters frost"),
            new(AspectBranch.Orchard,Aspect.Bloom,"Orchard","Flowering boughs and petal rain",
                "A five-petalled flower opens","Gold stamens emerge","Buds open on branching stems",
                "Inner petals unfurl in layers","Loose petals dance in the air"),
            new(AspectBranch.Briar,Aspect.Bloom,"Briar","Coiling thorns and venomous dew",
                "A dark shoot curls into a hook","Thorns grow along the outer curve","Another tendril twists around it",
                "Serrated leaves open","Drops of luminous sap gather"),
            new(AspectBranch.Tempest,Aspect.Storm,"Tempest","A whirlwind of cloud and rain",
                "Wind curls into a spiral","Clouds gather at the rim","A second current crosses the first",
                "Slanting rain streaks through","The eye of the storm lights up"),
            new(AspectBranch.Lightning,Aspect.Storm,"Lightning","Forked arcs between floating stones",
                "A bolt leaps to a floating stone","Side flashes fork from the bolt","A second stone catches the arc",
                "Charged splinters flicker","A circuit snaps shut overhead"),
            new(AspectBranch.Aurora,Aspect.Moon,"Aurora","Silken trails of polar light",
                "A ribbon of moonlight unfurls","A second colour weaves through","Starlight runs along the edges",
                "A curtain of light cascades","A wake of falling stars follows"),
            new(AspectBranch.Eclipse,Aspect.Moon,"Eclipse","A shadow moon and its satellites",
                "A dark moon blots out the light","A violet corona flares","A tilted orbit sweeps past",
                "Small moons trace the orbit","The shadow breaks into rays"),
            new(AspectBranch.Daybreak,Aspect.Sun,"Daybreak","A sunburst of gilded glass",
                "A fan of amber rays opens","Fine rays fill the gaps","A gold arc binds the fan",
                "An inner sun rises","Spear points blaze beyond the rim"),
            new(AspectBranch.Starfall,Aspect.Sun,"Starfall","Hanging stars and showers of gold",
                "A star hangs on a thread of gold","A cascade of fine chains falls","Drops of sunlight form",
                "Stars fall in golden streaks","A garland links the stars")
        };

        static readonly AspectBranchInfo[][] pairs=Group();

        static AspectBranchInfo[][] Group()
        {
            var result=new AspectBranchInfo[Aspects.All.Length+1][];
            for(int i=0;i<result.Length;i++)result[i]=Array.FindAll(All,path=>(int)path.Parent==i);
            return result;
        }

        public static AspectBranchInfo[] For(Aspect aspect)=>pairs[(int)aspect];
        public static AspectBranchInfo Get(AspectBranch path)=>path>AspectBranch.None && (int)path<=All.Length?All[(int)path-1]:null;
    }
}
