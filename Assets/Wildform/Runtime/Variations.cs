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
                .With(MuzzleWidth,1).With(LegThickness,2).With(TailThickness,6).With(TailCurve,3)
                .With(PatternScale,-2).With(PatternShift,4).With(PatternContrast,10).With(NosePad,1)
                .With(IrisHue,-4).With(CoatHue,-1).With(Saturation,6).With(Lightness,1).With(TipCurl,6)
                .With(TuftSize,-10)),

            Make("Leopard","Lion",61,13,g=>g
                .With(Lithe,3).With(Rosettes,5).With(Amber,2).With(Bulk,0).With(Mane,0).With(BodyLength,-1)
                .With(BodyThickness,1).With(NeckLength,-6).With(LegHeight,1).With(TailLength,7)
                .With(HeadLength,-2).With(HeadWidth,2).With(HeadHeight,1).With(MuzzleLength,-3).With(Stance,2)
                .With(TailThickness,4).With(PatternScale,-3).With(PatternContrast,9).With(NosePad,1)
                .With(IrisHue,-4).With(CoatHue,-1).With(Saturation,3).With(Lightness,1).With(TipCurl,5)
                .With(TuftSize,-10)),

            Make("Flowering Stag","Moose",44,9,g=>g
                .With(Lithe,4).With(EquineHead,2).With(TaperNeck,5).With(Snout,3).With(TuftTail,2).With(Fur,2)
                .With(Spots,3).With(Amber,2).With(Bulk,0).With(Branch.BluntMuzzle,0)
                .With(Branch.PalmateAntlers,0).WithAspect(Antlers,Aspect.Bloom,4).With(BodyLength,1)
                .With(BodyThickness,1).With(NeckLength,4).With(TailLength,-4).With(HeadWidth,-2)
                .With(NeckRise,5).With(EarLength,3).With(EarSpread,4).With(EarTilt,-2).With(CrownLength,1)
                .With(CrownSpread,1).With(CrownCurve,7).With(Branching,4).With(LegThickness,1)
                .With(TailCurve,6).With(TipCurl,2).With(TuftSize,-6)),

            Make("Dolphin","Shark",57,21,g=>g
                .With(Length,2).With(DomedHead,2).With(Snout,4).With(CrescentTail,4).With(BladeFins,4)
                .With(Branch.Rorqual,2).With(Branch.FlukeTail,3).With(TailLength,-3).With(FullnessPosition,-1)
                .With(HeadLength,-4).With(HeadWidth,-2).With(HeadHeight,-1).With(EyeSize,5).With(EyeSpacing,5)
                .With(EyeHeight,-3).With(MuzzleLength,5).With(MuzzleWidth,-3).With(MuzzleCurve,-1)
                .With(TailThickness,1).With(TailCurve,-1).With(TailSpread,-1).With(TailFlex,3)
                .With(FinLength,-2).With(FinWidth,1).With(FinSweep,1).With(FinPosition,-6).With(BackHeight,7)
                .With(BackPosition,-7).With(BackSweep,9).With(MuzzleDepth,-13).With(SnoutStop,14)
                .With(NosePad,-10).With(Saturation,-6).With(Lightness,7)),

            Make("Dragonfly",null,41,46,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(FacetEyes,5).With(Coil,2)
                .With(Feelers,2).With(Filaments,5).With(MothWings,3).With(Sleek,5).With(Bands,4)
                .WithAspect(Feelers,Aspect.Moon,3).With(BodyLength,2).With(BodyThickness,-5).With(Wingspan,5)
                .With(Taper,6).With(Posture,-1).With(Segments,12).With(GrooveDepth,-8).With(EyeSize,6)
                .With(EyeSpacing,4).With(MuzzleLength,-8).With(CrownLength,-10).With(WingSweep,-3)
                .With(WingPosition,-12).With(CoatHue,-8).With(Saturation,9).With(Lightness,5)
                .With(HindwingLength,2).With(WingSeparation,5).With(WingTaper,20)),

            Make("Sun Moth",null,29,29,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(ManyEyes,3).With(Feelers,5)
                .With(Crawler,4).With(MothWings,5).With(Fur,3).With(Dusting,5).With(Amber,5)
                .With(Branch.ClubFeelers,3).WithAspect(Feelers,Aspect.Moon,3).With(Branch.MosaicWings,5)
                .WithAspect(MothWings,Aspect.Sun,3).With(BodyLength,2).With(BodyThickness,3)
                .With(LegHeight,-8).With(Wingspan,3).With(Taper,5).With(Segments,7).With(GrooveDepth,4)
                .With(EyeSize,5).With(CrownLength,4).With(LegPairs,5).With(LegThickness,2).With(Stance,3)
                .With(LegSpacing,3).With(WingWidth,3).With(WingSweep,6).With(EyePairs,2).With(CoatHue,-2)
                .With(HindwingLength,-1).With(WingSeparation,4).With(WingTaper,4)),

            Make("Crystal Centipede",null,49,27,g=>g
                .With(Segmented,5).With(FineHead,4).With(FlushNeck,4).With(ManyEyes,3).With(Fangs,3)
                .With(Feelers,5).With(Crawler,4).With(Spines,4).With(CrystalSkin,4).With(Stripes,3)
                .With(Branch.ClubFeelers,3).WithAspect(Feelers,Aspect.Moon,3).WithAspect(Spines,Aspect.Moon,3)
                .With(BodyLength,1).With(BodyThickness,4).With(LegHeight,-10).With(Taper,1).With(Segments,14)
                .With(GrooveDepth,4).With(EyeSize,4).With(CrownLength,6).With(LegPairs,12)
                .With(LegThickness,2).With(Stance,9).With(LegSpacing,3).With(KneeBend,1).With(BackHeight,-9)
                .With(BackWidth,-1).With(BackSweep,7).With(EyePairs,3).With(CoatHue,-10).With(Saturation,4)
                .With(Lightness,8)),

            Make("Storm Beetle",null,37,19,g=>g
                .With(PuffBody,5).With(FineHead,3).With(FlushNeck,4).With(FacetEyes,5).With(Horn,5)
                .With(Crawler,5).With(Shell,5).With(Sleek,5).With(Spots,4).With(Melanism,3)
                .WithAspect(Horn,Aspect.Storm,4).With(BodyLength,10).With(BodyThickness,2).With(LegHeight,-7)
                .With(Flattening,7).With(EyeSize,3).With(EyeSpacing,5).With(EyeHeight,2).With(CrownLength,7)
                .With(LegPairs,3).With(LegThickness,5).With(Stance,6).With(LegPosition,-2).With(KneeBend,6)
                .With(BackHeight,1).With(BackWidth,3).With(BackPosition,-2).With(CoatHue,-7)
                .With(Saturation,13).With(Lightness,3)),

            Make("River Drake","Water Dragon",51,18,g=>g
                .With(Sinuous,4).With(Fangs,2).With(Pillars,3).With(Claws,4).With(BladeFins,0)
                .WithAspect(Claws,Aspect.Sun,2).With(BodyLength,2).With(LegHeight,-4).With(TailLength,4)
                .With(Taper,5).With(Flexibility,-3).With(HeadWidth,1).With(EyeSize,3).With(CrownLength,3)
                .With(LegPairs,3).With(Stance,4).With(TailCurve,4).With(HairLength,3).With(HairVolume,5)
                .With(HairFlow,6).With(IrisHue,19).With(CoatHue,4).With(Saturation,3).With(TipCurl,9)),

            Make("Ice Griffin","Griffin",32,22,g=>g
                .With(PlumeTail,4).WithAspect(TuftEars,Aspect.Frost,2).WithAspect(Wings,Aspect.Frost,3)
                .With(TailLength,4).With(Wingspan,7).With(NeckArch,4).With(EyeTilt,2).With(TailSpread,4)
                .With(WingWidth,1).With(WingSweep,3).With(FeatherLength,5).With(FeatherLayers,2)
                .With(CoatHue,3).With(Saturation,3)),

            Make("Moon Octopus","Octopus",32,19,g=>g
                .With(ManyEyes,3).With(PlumeCrest,3).WithAspect(PlumeCrest,Aspect.Moon,5)
                .WithAspect(Tentacles,Aspect.Moon,3).With(LegHeight,3).With(EyeHeight,2).With(CrownLength,2)
                .With(LegPairs,6).With(Stance,5).With(Curl,3).With(LimbFlex,3).With(EyePairs,3)
                .With(CrestPairs,5).With(IrisHue,-15).With(CoatHue,29).With(Lightness,4)),

            Make("Solar Mare","Unicorn",53,10,g=>g
                .With(Fur,3).With(Melanism,5).With(Horn,0).With(Insulation,0).WithAspect(Hooves,Aspect.Sun,3)
                .WithAspect(SilkenTail,Aspect.Sun,4).WithAspect(FlowMane,Aspect.Sun,4).With(BodyLength,1)
                .With(TailLength,4).With(NeckArch,2).With(NeckRise,2).With(EyeSize,2).With(HairLength,4)
                .With(HairVolume,3).With(HairCoverage,3).With(HairCurl,-2).With(HairFlow,6).With(CoatGloss,5)
                .With(IrisHue,-9))
        };
    }
}
