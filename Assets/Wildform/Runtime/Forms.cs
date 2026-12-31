using static Wildform.Trait;

namespace Wildform
{
    // Recipes only. Rendering and animation know nothing about these names.
    public sealed class Form
    {
        public readonly string Name;
        public Genome Genome { get; private set; }
        public readonly float Angle;
        public readonly Form Basis;
        public bool IsMythical { get; private set; }
        readonly float? elevation;

        /// <summary>Package any custom design as an editable recipe. An optional
        /// starting form documents where to begin a step-by-step reconstruction.</summary>
        public Form(string name,Genome design,float angle=42,float? elevation=null,Form basis=null)
        {
            Name=name??throw new System.ArgumentNullException(nameof(name));
            Genome=design??throw new System.ArgumentNullException(nameof(design));
            Angle=angle;
            Basis=basis;
            this.elevation=elevation;
        }

        Form(string name,float angle,params (Trait Part,int Rank)[] parts)
        {
            Name=name;
            Angle=angle;
            Genome=new Genome();
            foreach (var pair in parts) Genome=Genome.With(pair.Part,pair.Rank);
        }

        internal Form Mythical()
        {
            IsMythical=true;
            return this;
        }

        Form Extend(params (Proportion Part,int Steps)[] sizes)
        {
            foreach(var (part,steps) in sizes)
            {
                Genome=Genome.With(part,steps);
                if(Genome[part]!=steps)throw new System.InvalidOperationException(Name+" cannot extend "+part);
            }
            return this;
        }

        Form Specialize(params Branch[] paths)
        {
            foreach(var path in paths)
            {
                if(!Genome.Has(Branches.Get(path).Parent))
                    throw new System.InvalidOperationException(Name+" cannot grow "+path);
                Genome=Genome.With(path,Catalogue.MaxRank);
            }
            return this;
        }

        Form Imbue(Trait part,Aspect aspect,int rank)
        {
            Genome=Genome.WithAspect(part,aspect,rank);
            if(Genome.AspectRank(part)!=rank)throw new System.InvalidOperationException(Name+" cannot imbue "+part);
            return this;
        }

        Form Stage(Branch path,int rank)
        {
            Genome=Genome.With(path,rank);
            if(Genome[path]!=rank)throw new System.InvalidOperationException(Name+" cannot grow "+path);
            return this;
        }

        // Recipes and game integrations share exactly the same step rules.
        public Trait? NextPart(Genome current) => current.NextStep(Genome)?.Part;
        public Genome Step(Genome current,Trait part) => current.NextStep(Genome,part)?.Apply(current)??current;

        public const int Columns=5;
        public static int Rows => (All.Length+Columns-1)/Columns;
        public static int IndexOf(Genome genes) =>
            System.Array.FindIndex(All,f=>f.Genome.Matches(genes));
        public static int RecipeCount => All.Length+Variations.All.Length;
        public static Form RecipeAt(int index) =>
            index<All.Length?All[index]:Variations.All[index-All.Length];
        public static int RecipeIndexOf(Genome design)
        {
            int index=IndexOf(design);
            if(index>=0)return index;
            int variant=System.Array.FindIndex(Variations.All,f=>f.Genome.Matches(design));
            return variant<0?-1:All.Length+variant;
        }

        public static float ElevationFor(Genome genes) =>
            10+genes.Level(Sinuous)*28+genes.Level(Mantled)*21+genes[Branch.Sprawl]*1.7f+
            genes[Branch.MosaicWings]*5.6f+genes.AspectRank(Shell)+genes[Branch.SailWings]*2.2f+
            genes[Branch.WebbedArms]*2.25f+genes[Branch.Rorqual]*3.4f+genes[Branch.CrescentWings]*4.4f;
        public float Elevation => elevation??ElevationFor(Genome);

        public static readonly Form[] All = {
            new Form("Kitsune",33,(Length,2),(Lithe,5),(WedgeHead,4),(TaperNeck,4),(Ears,5),(Snout,5),(SlitEyes,2),(Mask,4),
                (Striders,4),(Paws,2),(SpiritTails,5),(Fur,3),(Insulation,2)).Mythical(),
            new Form("Dragon",59,(Length,4),(Lithe,2),(RidgedHead,5),(ArchNeck,5),(SweptHorns,5),(SlitEyes,5),(Fangs,5),
                (Haunches,4),(Claws,5),(BatWings,5),(Spines,4),(SpadeTail,5),(Scales,4)).Imbue(Scales,Aspect.Fire,4).Specialize(Branch.ArmoredJaw).Mythical(),
            new("Elephant",48,(Bulk,5),(Length,3),(DomedHead,4),(HeavyNeck,4),(FanEars,5),(BeadEyes,3),(Trunk,5),(Tusks,4),
                (Pillars,5),(WideFeet,5),(TaperTail,3),(Hide,5)),
            new Form("Phoenix",33,(Upright,4),(FineHead,4),(HighNeck,3),(PlumeCrest,5),(Beak,5),(KeenEyes,5),(Stilts,3),(Talons,4),
                (Wings,5),(PlumeTail,5),(Feathers,5))
                .Imbue(Feathers,Aspect.Fire,5).Imbue(PlumeTail,Aspect.Fire,5).Specialize(Branch.HookedBeak).Mythical(),
            new("Snake",52,(Length,3),(Sinuous,5),(DiamondHead,5),(NarrowNeck,4),(SlitEyes,4),(ForkedTongue,5),(TaperTail,4),(Scales,3),(Bands,3),(Verdant,5)),
            new("Shark",63,(Streamlined,5),(Length,3),(BroadHead,4),(FlushNeck,4),(BeadEyes,4),(Maw,5),(CrescentTail,5),
                (DorsalFin,5),(BladeFins,5),(Countershade,4),(Sleek,5)),
            new("Squid",49,(Mantled,5),(Length,3),(FineHead,3),(FlushNeck,3),(KeenEyes,4),(ArmCrown,5),
                (MantleFins,5),(Chromatophores,5)),
            new Form("Unicorn",58,(Length,4),(Lithe,2),(EquineHead,5),(ArchNeck,5),(Ears,2),(BeadEyes,2),
                (Horn,5),(FlowMane,5),(SilkenTail,5),(Striders,5),(Hooves,5),(Insulation,2)).Specialize(Branch.SpiralHorn,Branch.Fetlocks).Mythical(),
            new Form("Griffin",69,(Length,3),(Lithe,3),(FineHead,3),(TaperNeck,5),(TuftEars,3),(KeenEyes,4),
                (Beak,5),(Wings,5),(Haunches,4),(RaptorFeet,4),(TuftTail,5),(Feathers,4)).Specialize(Branch.HookedBeak).Mythical(),
            new Form("Stegosaurus",67,(Bulk,4),(Length,5),(FineHead,4),(NarrowNeck,5),(BeadEyes,1),
                (Beak,1),(Pillars,5),(WideFeet,4),(Pebbled,4),(Plates,5),(Tail,5))
                .Specialize(Branch.StoutStride,Branch.KitePlates,Branch.SpearTail),
            new Form("Moose",44,(Length,3),(Bulk,2),(EquineHead,4),(HeavyNeck,5),(BeadEyes,2),(Ears,2),
                (Snout,5),(Antlers,5),(Striders,5),(Hooves,5),(Fur,3),(TuftTail,1))
                .Specialize(Branch.BluntMuzzle,Branch.PalmateAntlers).Stage(Branch.LongStride,2).Stage(Branch.SplitHooves,3),
            new Form("Hummingbird",49,(Upright,5),(FineHead,3),(TaperNeck,1),(BeadEyes,1),(Beak,5),
                (Wings,5),(Talons,5),(PlumeTail,2),(Feathers,5))
                .Specialize(Branch.HoverWings,Branch.PerchingFeet,Branch.JewelPlumes).Stage(Branch.ProbingBeak,5),
            new Form("Giraffe",58,(Length,4),(Lithe,2),(EquineHead,5),(HighNeck,5),(BeadEyes,1),(Ears,2),
                (Horn,5),(Striders,5),(Hooves,5),(Spots,5),(TuftTail,5))
                .Specialize(Branch.TowerNeck,Branch.HornBuds,Branch.LongStride,Branch.Patchwork).Stage(Branch.SplitHooves,2),
            new Form("Crocodile",55,(Length,5),(Bulk,1),(BroadHead,4),(FlushNeck,3),(SlitEyes,3),
                (Maw,5),(Haunches,5),(Claws,3),(Scales,4),(Plates,5),(Tail,5))
                .Specialize(Branch.LongJaws,Branch.Sprawl,Branch.RidgeArmor,Branch.PaddleTail),
            new Form("Butterfly",19,(Segmented,5),(Length,1),(FineHead,4),(FlushNeck,3),(FacetEyes,5),
                (Feelers,5),(Coil,4),(Filaments,5),(MothWings,5),(Melanism,5),(Amber,5),(Dusting,5))
                .Specialize(Branch.ClubFeelers,Branch.MosaicWings),
            new Form("Mossbell",38,(Length,1),(DomedHead,2),(HeavyNeck,2),(FanEars,5),(ButtonSnout,4),
                (MysticEyes,2),(Paws,3),(Fur,2),(TaperTail,4),(Shell,5),(Amber,3))
                .Imbue(FanEars,Aspect.Bloom,5).Imbue(TaperTail,Aspect.Bloom,4).Imbue(Shell,Aspect.Bloom,5).Mythical(),
            new Form("Pterodactyl",51,(Lithe,4),(Length,2),(FineHead,3),(TaperNeck,5),(KeenEyes,4),
                (CranialBlade,5),(Beak,5),(BatWings,5),(Stilts,3),(Talons,3)).Specialize(Branch.SpearBeak,Branch.SailWings),
            new Form("Lion",51,(Length,5),(Bulk,1),(BroadHead,4),(HeavyNeck,3),(RoundEars,3),
                (KeenEyes,4),(Snout,5),(Mane,4),(Haunches,5),(Paws,5),(TuftTail,5),(Fur,1))
                .Specialize(Branch.FelineMuzzle,Branch.CatStride),
            new("Angelfish",68,(DiscBody,5),(ReefHead,5),(FlushNeck,5),(VeilFins,5),
                (Fins,1),(FanTail,4),(Scales,3),(Bands,5)),
            new("Pufferfish",62,(PuffBody,5),(ReefHead,4),(FlushNeck,5),(Quills,4),
                (Fins,2),(FanTail,3),(Spots,4),(Amber,4)),
            new Form("Water Dragon",58,(Sinuous,5),(Length,5),(Bulk,5),(RidgedHead,4),(ArchNeck,5),
                (SweptHorns,5),(KeenEyes,4),(FrilledEars,4),(BladeFins,5),(TaperTail,5),
                (Scales,4),(Amphibious,3),(FlowMane,5)).Imbue(Scales,Aspect.Frost,4)
                .Imbue(SweptHorns,Aspect.Sun,5)
                .Extend((Proportion.BodyLength,21),(Proportion.TailLength,7)).Mythical(),
            new Form("Sauropod",62,(Length,5),(Bulk,5),(FineHead,3),(HighNeck,5),
                (BeadEyes,3),(Snout,2),(Pillars,5),(WideFeet,5),(TaperTail,5),(Pebbled,4),(Verdant,2))
                .Specialize(Branch.TowerNeck)
                .Extend((Proportion.BodyLength,14),(Proportion.BodyThickness,7),(Proportion.NeckLength,17),
                    (Proportion.LegHeight,10),(Proportion.TailLength,20)),
            new Form("Octopus",32,(Upright,5),(Bulk,3),(DomedHead,5),(FlushNeck,5),(SlitEyes,5),
                (Tentacles,5),(Chromatophores,5))
                .Specialize(Branch.TallStance,Branch.OctopusMantle,Branch.WebbedArms),
            new Form("Gorilla",37,(Upright,5),(Bulk,4),(Length,1),(BroadHead,5),(HeavyNeck,3),
                (RoundEars,2),(KeenEyes,3),(Snout,5),(Haunches,5),(Paws,4),(Fur,2))
                .Specialize(Branch.TallStance,Branch.ApeMuzzle,Branch.KnuckleWalk),
            new Form("Blue Whale",51,(Streamlined,5),(Length,5),(Bulk,5),(BroadHead,5),(FlushNeck,5),
                (BeadEyes,3),(BladeFins,5),(DorsalFin,1),(CrescentTail,5),(Sleek,3))
                .Specialize(Branch.Rorqual,Branch.BaleenHead,Branch.FlukeTail)
        };
    }
}
