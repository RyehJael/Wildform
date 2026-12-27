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

            Make("Leopard","Lion",61,13,g=>g
                .With(Lithe,3).With(Rosettes,5).With(Amber,2).With(Bulk,0).With(Mane,0).With(BodyLength,-1)
                .With(BodyThickness,1).With(NeckLength,-6).With(LegHeight,1).With(TailLength,7)
                .With(HeadLength,-2).With(HeadWidth,2).With(MuzzleLength,-3).With(TailThickness,4)
                .With(PatternScale,-3).With(IrisHue,-4).With(CoatHue,-1).With(Saturation,3).With(Lightness,1)
                .With(TipCurl,5)
                ),

            Make("Flowering Stag","Moose",44,9,g=>g
                .With(Lithe,4).With(EquineHead,2).With(TaperNeck,5).With(Snout,3).With(TuftTail,2).With(Fur,2)
                .With(Spots,3).With(Amber,2).With(Bulk,0).With(Branch.BluntMuzzle,0)
                .With(Branch.PalmateAntlers,0)
                .WithAspect(Antlers,Aspect.Bloom,5).WithAspectBranch(Antlers,AspectBranch.Orchard,4)
                .With(BodyLength,1).With(BodyThickness,1).With(NeckLength,4).With(TailLength,-4)
                .With(HeadWidth,-2).With(NeckRise,5).With(EarLength,3).With(EarSpread,4).With(EarTilt,-2)
                .With(CrownLength,1).With(CrownSpread,1).With(LegThickness,1).With(TipCurl,2)),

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

            Make("Sun Moth",null,29,29,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(ManyEyes,3).With(Feelers,5)
                .With(Crawler,4).With(MothWings,5).With(Fur,3).With(Dusting,5).With(Amber,5)
                .With(Branch.ClubFeelers,3)
                .WithAspect(Feelers,Aspect.Moon,3).With(Branch.MosaicWings,5).WithAspect(MothWings,Aspect.Sun,3)
                .With(BodyLength,2).With(BodyThickness,3).With(LegHeight,-8).With(Wingspan,3).With(Segments,7)
                .With(EyeSize,5).With(CrownLength,4).With(LegPairs,5).With(LegThickness,2).With(LegSpacing,3)
                .With(EyePairs,2).With(CoatHue,-2).With(WingSeparation,4).With(WingTaper,4)),

            Make("Crystal Centipede",null,49,27,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(ManyEyes,3).With(Fangs,3)
                .With(Feelers,5).With(Crawler,4).With(Spines,4).With(CrystalSkin,4).With(Stripes,3)
                .With(Branch.ClubFeelers,3)
                .WithAspect(Feelers,Aspect.Moon,3).WithAspect(Spines,Aspect.Moon,3).With(BodyLength,1)
                .With(BodyThickness,4).With(LegHeight,-10).With(Segments,14).With(EyeSize,4).With(CrownLength,6)
                .With(LegPairs,12).With(LegThickness,2).With(LegSpacing,3).With(BackHeight,-9)
                .With(BackWidth,-1).With(EyePairs,3).With(CoatHue,-10).With(Saturation,4).With(Lightness,8)),

            Make("Storm Beetle",null,37,19,g=>g
                .With(PuffBody,5).With(FineHead,3).With(FlushNeck,4).With(FacetEyes,5).With(Horn,5)
                .With(Crawler,5).With(Shell,5).With(Sleek,5).With(Spots,4).With(Melanism,3)
                .WithAspect(Horn,Aspect.Storm,5).WithAspectBranch(Horn,AspectBranch.Lightning,5)
                .With(BodyLength,10).With(BodyThickness,2).With(LegHeight,-7).With(Flattening,7).With(EyeSize,3)
                .With(EyeSpacing,5).With(EyeHeight,2).With(CrownLength,7).With(LegPairs,3).With(LegThickness,5)
                .With(BackHeight,1).With(BackWidth,3).With(BackPosition,-2).With(CoatHue,-7).With(Saturation,13)
                .With(Lightness,3)),

            Make("River Drake","Water Dragon",51,18,g=>g
                .With(Sinuous,4).With(Fangs,2).With(Pillars,3).With(Claws,4).With(BladeFins,0)
                .WithAspect(Claws,Aspect.Sun,2).With(BodyLength,2).With(LegHeight,-4).With(TailLength,4)
                .With(Taper,5).With(HeadWidth,1).With(EyeSize,3).With(CrownLength,3).With(LegPairs,3)
                .With(Stance,4).With(TailCurve,4).With(IrisHue,19).With(CoatHue,4).With(Saturation,3)
                .With(TipCurl,9)),

            Make("Ice Griffin","Griffin",32,22,g=>g
                .With(PlumeTail,4)
                .WithAspect(TuftEars,Aspect.Frost,2).WithAspect(Wings,Aspect.Frost,5)
                .WithAspectBranch(Wings,AspectBranch.Snowfall,4).With(TailLength,4).With(Wingspan,7)
                .With(NeckArch,4).With(EyeTilt,2).With(TailSpread,4).With(WingWidth,1).With(WingSweep,3)
                .With(CoatHue,3).With(Saturation,3)),

            Make("Moon Octopus","Octopus",32,19,g=>g
                .With(ManyEyes,3).With(PlumeCrest,3)
                .WithAspect(PlumeCrest,Aspect.Moon,5).WithAspectBranch(PlumeCrest,AspectBranch.Eclipse,5)
                .With(LegHeight,3).With(CrownLength,2).With(LegPairs,6)
                .With(Curl,3).With(EyePairs,3).With(CrestPairs,5).With(IrisHue,-15).With(CoatHue,29)
                .With(Lightness,4)),

            Make("Solar Mare","Unicorn",53,10,g=>g
                .With(Fur,3).With(Melanism,5).With(Horn,0).With(Insulation,0)
                .WithAspect(Hooves,Aspect.Sun,3).WithAspect(SilkenTail,Aspect.Sun,4)
                .WithAspect(FlowMane,Aspect.Sun,5).WithAspectBranch(FlowMane,AspectBranch.Daybreak,5)
                .With(BodyLength,1).With(TailLength,4).With(NeckArch,2).With(NeckRise,2).With(EyeSize,2)
                .With(HairCoverage,3).With(IrisHue,-9)),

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
                .With(Lightness,-12).With(MarkBorder,20)),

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
                .With(Amphibious,3).With(RippleScale,18).With(CoatHue,4).With(Lightness,-16).With(Saturation,15))
        };
    }
}
