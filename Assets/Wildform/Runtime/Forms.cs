using static Wildform.Trait;

namespace Wildform
{
    // Recipes only. Rendering and animation know nothing about these names.
    public sealed class Form
    {
        public readonly string Name;
        public Genome Genome { get; private set; }
        public readonly float Angle;

        Form(string name,float angle,params (Trait Part,int Rank)[] parts)
        {
            Name=name;
            Angle=angle;
            Genome=new Genome();
            foreach (var pair in parts) Genome=Genome.With(pair.Part,pair.Rank);
        }

        Form Specialize(params Branch[] paths)
        {
            foreach(var path in paths)
            {
                if(Genome[Branches.Get(path).Parent]!=Catalogue.MaxRank)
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

        // Find a required upgrade before suggesting the removal of unlisted
        // parts. This lets a slot replacement fix two differences at once.
        public Trait? NextPart(Genome current)
        {
            Trait? extra=null;
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                if(Genome.SamePart(current,part))continue;
                if(Genome.Has(part))return part;
                extra??=part;
            }
            return extra;
        }

        public Genome Step(Genome current,Trait part)
        {
            int rank=current[part], goal=Genome[part];
            if(rank!=goal)return current.With(part,rank+(goal>rank?1:-1));
            if(!Genome.SameAspect(current,part))
            {
                var aspect=Genome.AspectOf(part);
                int level=current.AspectRank(part);
                if(aspect!=Aspect.None && current.AspectOf(part)!=aspect)
                    return current.WithAspect(part,aspect,1);
                return current.WithAspect(part,current.AspectOf(part),level+(Genome.AspectRank(part)>level?1:-1));
            }
            var path=Genome.Path(part)??current.Path(part);
            if(path==null)return current;
            int stage=current[path.Id];
            return current.With(path.Id,stage+(Genome[path.Id]>stage?1:-1));
        }

        public const int Columns=4;
        public static int Rows => (All.Length+Columns-1)/Columns;
        public static int IndexOf(Genome genes) =>
            System.Array.FindIndex(All,f=>f.Genome.Matches(genes));
        public static float ElevationFor(Genome genes) =>
            10+genes.Level(Sinuous)*28+genes.Level(Mantled)*21+genes[Branch.Sprawl]*1.7f+
            genes[Branch.MosaicWings]*5.6f+genes.AspectRank(Shell)+genes[Branch.SailWings]*2.2f;
        public float Elevation => ElevationFor(Genome);

        public static readonly Form[] All = {
            new("Kitsune",33,(Length,2),(Lithe,5),(WedgeHead,4),(TaperNeck,4),(Ears,5),(Snout,5),(SlitEyes,2),(Mask,4),
                (Striders,4),(Paws,2),(SpiritTails,5),(Fur,3),(Insulation,2)),
            new Form("Dragon",59,(Length,4),(Lithe,2),(RidgedHead,5),(ArchNeck,5),(SweptHorns,5),(SlitEyes,5),(Fangs,5),
                (Haunches,4),(Claws,5),(BatWings,5),(Spines,4),(SpadeTail,5),(Scales,4),(Fire,4)).Specialize(Branch.ArmoredJaw),
            new("Elephant",48,(Bulk,5),(Length,3),(DomedHead,4),(HeavyNeck,4),(FanEars,5),(BeadEyes,3),(Trunk,5),(Tusks,4),
                (Pillars,5),(WideFeet,5),(TaperTail,3),(Hide,5)),
            new Form("Phoenix",33,(Upright,4),(FineHead,4),(HighNeck,3),(PlumeCrest,5),(Beak,5),(KeenEyes,5),(Stilts,3),(Talons,4),
                (Wings,5),(PlumeTail,5),(Feathers,5),(Fire,5)).Specialize(Branch.HookedBeak,Branch.FlameTrain),
            new("Snake",52,(Length,3),(Sinuous,5),(DiamondHead,5),(NarrowNeck,4),(SlitEyes,4),(ForkedTongue,5),(TaperTail,4),(Scales,3),(Bands,3),(Verdant,5)),
            new("Shark",63,(Streamlined,5),(Length,3),(BroadHead,4),(FlushNeck,4),(BeadEyes,4),(Maw,5),(CrescentTail,5),
                (DorsalFin,5),(BladeFins,5),(Countershade,4),(Sleek,5)),
            new("Squid",49,(Mantled,5),(Length,3),(FineHead,3),(FlushNeck,3),(KeenEyes,4),(ArmCrown,5),
                (MantleFins,5),(Chromatophores,5)),
            new Form("Unicorn",58,(Length,4),(Lithe,2),(EquineHead,5),(ArchNeck,5),(Ears,2),(BeadEyes,2),
                (Horn,5),(FlowMane,5),(SilkenTail,5),(Striders,5),(Hooves,5),(Insulation,2)).Specialize(Branch.SpiralHorn,Branch.Fetlocks),
            new Form("Griffin",69,(Length,3),(Lithe,3),(FineHead,3),(TaperNeck,5),(TuftEars,3),(KeenEyes,4),
                (Beak,5),(Wings,5),(Haunches,4),(RaptorFeet,4),(TuftTail,5),(Feathers,4)).Specialize(Branch.HookedBeak),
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
                .Imbue(FanEars,Aspect.Bloom,5).Imbue(TaperTail,Aspect.Bloom,4).Imbue(Shell,Aspect.Bloom,5),
            new Form("Pterodactyl",51,(Lithe,4),(Length,2),(FineHead,3),(TaperNeck,5),(KeenEyes,4),
                (CranialBlade,5),(Beak,5),(BatWings,5),(Stilts,3),(Talons,3)).Specialize(Branch.SpearBeak,Branch.SailWings),
            new Form("Lion",51,(Length,5),(Bulk,1),(BroadHead,4),(HeavyNeck,3),(RoundEars,3),
                (KeenEyes,4),(Snout,5),(Mane,4),(Haunches,5),(Paws,5),(TuftTail,5),(Fur,1))
                .Specialize(Branch.FelineMuzzle,Branch.CatStride),
            new("Angelfish",68,(DiscBody,5),(ReefHead,5),(FlushNeck,5),(VeilFins,5),
                (Fins,1),(FanTail,4),(Scales,3),(Bands,5)),
            new("Pufferfish",62,(PuffBody,5),(ReefHead,4),(FlushNeck,5),(Quills,4),
                (Fins,2),(FanTail,3),(Spots,4),(Amber,4))
        };
    }
}
