using System;
using static Wildform.Trait;
using static Wildform.Modifier;

namespace Wildform
{
    /// <summary>Editable recipes made from the same catalogue and integer
    /// controls available to players. Form.All retains its original indices.</summary>
    public static class Variations
    {
        static Form Make(string name,string source,float yaw,float pitch,Func<Genome,Genome> shape)
        {
            Form basis=null;
            if(source!=null)
                basis=Array.Find(Form.All,f=>f.Name==source)??throw new InvalidOperationException(source);
            return new Form(name,shape(basis?.Genome??new Genome()),yaw,pitch,basis);
        }

        public static readonly Form[] All = {
            Make("Tiger","Lion",52,10,g=>g
                .With(Stripes,5).With(Amber,3).With(Mane,0).With(BodyThickness,-1).With(NeckLength,-3)
                .With(LegHeight,1).With(TailLength,5).With(HeadWidth,2).With(EyeSize,1).With(MuzzleLength,-3)
                .With(MuzzleWidth,1).With(LegThickness,2).With(TailThickness,6).With(PatternScale,-2)
                .With(PatternShift,4).With(IrisHue,-4).With(CoatHue,-1).With(Saturation,6).With(Lightness,1)
                .With(TipCurl,6)
                ),

            Make("Dolphin","Shark",57,21,g=>g
                .With(Length,2).With(DomedHead,2).With(Snout,4).With(CrescentTail,4).With(BladeFins,4)
                .With(Branch.Rorqual,2).With(Branch.FlukeTail,3).With(TailLength,-3).With(HeadLength,-4)
                .With(HeadWidth,-2).With(EyeSize,5).With(EyeSpacing,5).With(EyeHeight,-3).With(MuzzleLength,5)
                .With(MuzzleWidth,-3).With(TailThickness,1).With(TailSpread,-1).With(FinLength,-2)
                .With(FinWidth,1).With(FinPosition,-6).With(BackHeight,7).With(BackPosition,-7)
                .With(BackSweep,9).With(MuzzleDepth,-13).With(SnoutStop,14).With(Saturation,-6)
                .With(Lightness,7)),

            Make("Dragonfly",null,41,46,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(FacetEyes,5).With(Coil,2)
                .With(Feelers,2).With(Filaments,5).With(MothWings,3).With(Sleek,5).With(Bands,4)
                .WithAspect(Feelers,Aspect.Moon,3).With(BodyLength,2).With(BodyThickness,-5).With(Wingspan,5)
                .With(Posture,-1).With(Segments,12).With(EyeSize,6).With(EyeSpacing,4).With(MuzzleLength,-8)
                .With(CrownLength,-10).With(WingPosition,-12).With(CoatHue,-8).With(Saturation,9)
                .With(Lightness,5).With(WingSeparation,5).With(WingTaper,20)),

            Make("River Drake","Water Dragon",51,18,g=>g
                .With(Sinuous,4).With(Fangs,2).With(Pillars,3).With(Claws,4).With(BladeFins,0)
                .WithAspect(Claws,Aspect.Sun,2).With(BodyLength,2).With(LegHeight,-4).With(TailLength,4)
                .With(Taper,5).With(HeadWidth,1).With(EyeSize,3).With(CrownLength,3).With(LegPairs,3)
                .With(Stance,4).With(TailCurve,4).With(IrisHue,19).With(CoatHue,4).With(Saturation,3)
                .With(TipCurl,9)).Mythical(),

            Make("Aurelith","Lion",57,6,g=>g
                .With(Ears,3).With(Branch.SnowPaws,5).With(Fur,4).With(FurLength,18).With(Mane,5)
                .With(Rosettes,4).With(Antlers,5).With(Branch.PalmateAntlers,5)
                .WithAspect(Antlers,Aspect.Sun,5).With(BodyLength,-1).With(BodyThickness,1).With(Posture,2)
                .With(NeckLength,3).With(NeckRise,13).With(NeckWidth,-4).With(HeadWidth,1)
                .With(HeadLength,-1).With(MuzzleLength,-1).With(MuzzleWidth,-2).With(EarWidth,2)
                .With(EarSpread,7).With(EarTilt,2).With(EyeTilt,5).With(EyeSize,-1).With(EyeOpening,-2)
                .With(CrownLength,-5).With(CrownSpread,1).With(BeamReach,20).With(LegHeight,6)
                .With(LegThickness,11).With(FootLength,7).With(FootWidth,13).With(FootHeight,8)
                .With(TailLength,20).With(TailThickness,14).With(TipCurl,36).With(BrushLength,20)
                .With(HairSilver,19)
                .WithAspect(Mane,Aspect.Moon,5).WithAspectBranch(Mane,AspectBranch.Aurora,5)
                .WithAspectBranch(Antlers,AspectBranch.Starfall,5).With(CoatHue,-34).With(Saturation,-5)
                .With(Lightness,-12).With(MarkBorder,20)).Mythical(),

            Make("Ancient Tortoise",null,54,21,g=>g
                .With(Length,2).With(FineHead,4).With(NarrowNeck,4).With(BeadEyes,2).With(Beak,1)
                .With(Pillars,4).With(WideFeet,4).With(Shell,5).With(Pebbled,3).With(Amber,1).With(Melanism,2)
                .With(BodyLength,29).With(BodyThickness,2).With(HeadWidth,-2).With(HeadLength,1)
                .With(NeckWidth,-2).With(NeckRise,6).With(EyeSize,6).With(EyeSpacing,5).With(LegHeight,-8)
                .With(LegThickness,1).With(Stance,4).With(BackWidth,2).With(Saturation,-9).With(Lightness,-5)),

            Make("Sea Turtle",null,48,37,g=>g
                .With(Length,2).With(Streamlined,1).With(FineHead,4).With(NarrowNeck,3).With(BeadEyes,2).With(Beak,1)
                .With(BladeFins,5).With(Shell,5).With(Scales,4).With(Verdant,3).With(ShellProfile,1)
                .With(BodyLength,26).With(Flattening,10).With(HeadWidth,-1).With(HeadLength,1)
                .With(NeckWidth,-2).With(NeckLength,-2).With(NeckRise,2).With(EyeSize,6).With(EyeSpacing,5)
                .With(CoatHue,-6).With(Saturation,-6).With(Lightness,-6)),

            Make("Thaloryn","Blue Whale",45,25,g=>g
                .With(Sinuous,4).With(BodyLength,7).With(BodyThickness,9)
                .With(Branch.BaleenHead,2).With(HeadLength,7).With(HeadWidth,2)
                .With(ArchNeck,5).With(NeckWidth,11).With(NeckLength,9)
                .With(MysticEyes,2).With(EyeSpacing,10).With(EyeHeight,3).With(IrisHue,-28)
                .With(FrilledEars,5).With(EarLength,8).With(EarWidth,4)
                .With(Barbels,5).With(BarbelLength,5)
                .With(VeiledFins,5).With(FinLength,17).With(FinWidth,16)
                .With(Sail,3).With(BackWidth,5).With(BackPosition,-1)
                .With(ForkedTail,5).With(TailLength,3).With(TailSpread,5)
                .WithAspect(FrilledEars,Aspect.Sun,5).WithAspectBranch(FrilledEars,AspectBranch.Starfall,5)
                .WithAspect(Sail,Aspect.Sun,5).WithAspectBranch(Sail,AspectBranch.Starfall,5)
                .WithAspect(VeiledFins,Aspect.Sun,5).WithAspectBranch(VeiledFins,AspectBranch.Starfall,5)
                .WithAspect(ForkedTail,Aspect.Sun,5).WithAspectBranch(ForkedTail,AspectBranch.Starfall,5)
                .With(Scales,4).With(Countershade,3).With(Melanism,1).With(Heatproof,2).With(SeamHue,32).With(SeamScale,12)
                .With(Amphibious,3).With(RippleScale,18).With(CoatHue,4).With(Lightness,-16).With(Saturation,15)).Mythical(),

            Make("Vespertine",null,57,8,g=>g
                .With(Length,5).With(Lithe,3).With(BroadHead,3).With(ArchNeck,4)
                .With(KeenEyes,4).With(Snout,5).With(Branch.FelineMuzzle,5)
                .With(Haunches,5).With(Branch.CatStride,5).With(Claws,5).With(TuftTail,5)
                .With(Mane,5).With(Plates,5).With(Branch.RidgeArmor,5)
                .With(BodyLength,5).With(BodyThickness,1).With(NeckLength,-2).With(NeckRise,2)
                .With(HeadLength,-2).With(HeadWidth,1).With(EyeOpening,6)
                .With(MuzzleLength,-6).With(MuzzleWidth,-3).With(BackHeight,2).With(BackWidth,3)
                .With(LegHeight,7).With(LegThickness,1).With(FootWidth,6).With(FootLength,3)
                .With(TailLength,18).With(TailThickness,3).With(TipCurl,30)
                .With(Hide,5).WithAspect(Hide,Aspect.Bloom,5)
                .WithAspect(Snout,Aspect.Bloom,5).WithAspect(Claws,Aspect.Bloom,5)
                .WithAspect(Mane,Aspect.Bloom,5)
                .WithAspect(Plates,Aspect.Bloom,5).WithAspectBranch(Plates,AspectBranch.Orchard,5)
                .WithAspect(TuftTail,Aspect.Bloom,5).WithAspectBranch(TuftTail,AspectBranch.Orchard,5)).Mythical(),

            Make("Velisca",null,18,14,g=>g
                .With(Segmented,4).With(FineHead,3).With(ArchNeck,4).With(SlitEyes,3)
                .With(FrilledEars,5).With(Beak,5).With(Barbels,5).With(GillFrills,5)
                .With(Crawler,5).With(Sleek,4)
                .With(Claws,4).With(FootLength,3).With(FootWidth,-2).With(FootHeight,-3)
                .WithAspect(Claws,Aspect.Bloom,5).WithAspectBranch(Claws,AspectBranch.Orchard,5)
                .With(Segments,5).With(BodyLength,-6).With(BodyThickness,-8)
                .With(HeadLength,-4).With(HeadWidth,-2).With(NeckLength,-2)
                .With(NeckWidth,-10).With(NeckRise,5)
                .With(EyeSize,1).With(EyeTilt,7).With(EyeSpacing,-5)
                .With(EarLength,4).With(EarWidth,2)
                .With(BarbelPairs,2).With(BarbelLength,-2).With(BarbelSpread,-5)
                .With(FinPosition,-16).With(FinWidth,-2)
                .With(LegPairs,2).With(LegHeight,12).With(LegThickness,-3)
                .WithAspect(Sleek,Aspect.Bloom,5).WithAspectBranch(Sleek,AspectBranch.Orchard,5)
                .WithAspect(Beak,Aspect.Bloom,5).WithAspectBranch(Beak,AspectBranch.Orchard,5)
                .WithAspect(FrilledEars,Aspect.Bloom,5).WithAspectBranch(FrilledEars,AspectBranch.Orchard,5)
                .WithAspect(GillFrills,Aspect.Bloom,5).WithAspectBranch(GillFrills,AspectBranch.Orchard,5)
                .WithAspect(Barbels,Aspect.Bloom,5).WithAspectBranch(Barbels,AspectBranch.Orchard,5)).Mythical(),

            Make("Nereth",null,68,17,g=>g
                .With(Sinuous,5).With(WedgeHead,2).With(ArchNeck,5).With(MysticEyes,3)
                .With(Snout,5).With(LongEars,5).With(Barbels,5)
                .With(VeiledFins,5).With(ForkedTail,5).With(Scales,5)
                .With(BodyLength,1)
                .With(HeadLength,3).With(HeadWidth,2).With(HeadHeight,8).With(NeckLength,8).With(NeckWidth,-10).With(NeckRise,3)
                .With(EyeSize,2).With(EyeSpacing,7).With(EyeHeight,2)
                .With(MuzzleLength,15).With(MuzzleWidth,-3).With(MuzzleDepth,-3)
                .With(EarLength,4).With(EarWidth,1).With(BarbelPairs,1).With(BarbelLength,3)
                .With(FinLength,6).With(FinWidth,8).With(TailLength,9)
                .WithAspect(Barbels,Aspect.Bloom,5)
                .WithAspect(Scales,Aspect.Bloom,5).WithAspectBranch(Scales,AspectBranch.Orchard,5)
                .WithAspect(Snout,Aspect.Bloom,5).WithAspectBranch(Snout,AspectBranch.Orchard,5)
                .WithAspect(LongEars,Aspect.Bloom,5).WithAspectBranch(LongEars,AspectBranch.Orchard,5)
                .WithAspect(VeiledFins,Aspect.Bloom,5).WithAspectBranch(VeiledFins,AspectBranch.Orchard,5)
                .WithAspect(ForkedTail,Aspect.Bloom,5).WithAspectBranch(ForkedTail,AspectBranch.Orchard,5)).Mythical(),

            Make("Vaulith",null,21,32,g=>g
                .With(Streamlined,2).With(Branch.RayBody,3).With(WedgeHead,5).With(FlushNeck,5)
                .With(Branch.JackalHead,5)
                .With(ManyEyes,2).With(SweptHorns,5).With(BatWings,5).With(Branch.CrescentWings,5).With(GillFrills,5)
                .With(SpiritTails,5).With(Sleek,5)
                .With(BodyLength,-4).With(HeadWidth,16).With(HeadHeight,9).With(HeadLength,6)
                .With(NeckLength,-7).With(NeckWidth,3).With(EyeSpacing,5).With(EyeSize,1)
                .With(CrownLength,4).With(CrownSpread,3).With(CrownCurve,-4).With(Wingspan,-2)
                .With(TailPairs,1).With(TailLength,2)
                .WithAspect(Sleek,Aspect.Storm,5).WithAspectBranch(Sleek,AspectBranch.Lightning,5)
                .WithAspect(SweptHorns,Aspect.Storm,5).WithAspectBranch(SweptHorns,AspectBranch.Lightning,5)
                .WithAspect(BatWings,Aspect.Storm,5).WithAspectBranch(BatWings,AspectBranch.Lightning,5)
                .WithAspect(GillFrills,Aspect.Storm,5).WithAspectBranch(GillFrills,AspectBranch.Lightning,5)
                .WithAspect(SpiritTails,Aspect.Storm,5).WithAspectBranch(SpiritTails,AspectBranch.Lightning,5)).Mythical(),

            Make("Iskella",null,60,-4,g=>g
                .With(Upright,3).With(FineHead,5).With(ArchNeck,5).With(Branch.SwanNeck,5)
                .With(KeenEyes,4).With(Beak,5).With(Branch.ProbingBeak,5).With(PlumeCrest,5)
                .With(Stilts,5).With(Talons,5).With(PlumeTail,5).With(Wings,5).With(Feathers,5)
                .With(BodyLength,4).With(BodyThickness,-3).With(Posture,1)
                .With(HeadLength,3).With(HeadWidth,-1).With(NeckLength,1).With(NeckWidth,-8).With(NeckRise,3)
                .With(EyeSize,3).With(EyeOpening,1).With(EyeTilt,1)
                .With(MuzzleLength,5).With(MuzzleWidth,10).With(MuzzleCurve,7)
                .With(CrestPairs,1).With(CrownLength,5).With(CrownSpread,8)
                .With(LegHeight,36).With(LegThickness,-8).With(Stance,10)
                .With(FootLength,12).With(FootWidth,10).With(FootHeight,1)
                .With(TailLength,18).With(TailSpread,-7).With(TailCurve,-7)
                .With(Wingspan,-1).With(WingWidth,3).With(WingSweep,5)
                .WithAspect(PlumeCrest,Aspect.Frost,5).WithAspectBranch(PlumeCrest,AspectBranch.Snowfall,5)
                .WithAspect(Talons,Aspect.Frost,5).WithAspectBranch(Talons,AspectBranch.Snowfall,5)
                .WithAspect(PlumeTail,Aspect.Frost,5).WithAspectBranch(PlumeTail,AspectBranch.Snowfall,5)
                .WithAspect(Wings,Aspect.Frost,5).WithAspectBranch(Wings,AspectBranch.Snowfall,5)
                .WithAspect(Feathers,Aspect.Frost,5).WithAspectBranch(Feathers,AspectBranch.Snowfall,5)).Mythical()
        };
    }
}
