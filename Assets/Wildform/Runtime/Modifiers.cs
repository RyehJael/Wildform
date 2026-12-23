using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Wildform
{
    // Stable positions in a design code. Append new entries. The first six
    // correspond to Proportion, so an old extension is the same editable value.
    public enum Modifier
    {
        BodyLength, BodyThickness, NeckLength, LegHeight, TailLength, Wingspan,
        Taper, Posture, Segments, GrooveDepth, Flattening, FullnessPosition,
        Curvature, Flexibility, Shoulders, Waist,
        HeadLength, HeadWidth, HeadHeight, Brow, Jaw,
        NeckWidth, NeckArch, NeckRise,
        EyeSize, EyeSpacing, EyeHeight, EyeTilt,
        EarLength, EarWidth, EarSpread, EarTilt,
        MuzzleLength, MuzzleWidth, MuzzleCurve, ArmPairs, ArmSpread, ArmFlex,
        CrownLength, CrownThickness, CrownSpread, CrownCurve, Branching, Palmation,
        LegPairs, LegThickness, Stance, LegSpacing, LegPosition, KneeBend, Curl, LimbFlex,
        FootLength, FootWidth, FootHeight,
        TailThickness, TailCurve, TailSpread, TailPairs, TailPlane, SwimStroke, TailFlex,
        WingWidth, WingSweep, WingPosition, FeatherLength, FeatherLayers,
        FinLength, FinWidth, FinSweep, FinPosition,
        BackHeight, BackWidth, BackPosition, BackSweep,
        HairLength, HairVolume, HairCoverage, HairCurl, HairFlow,
        PatternScale, PatternShift, PatternContrast, CoatScale, CoatGloss,
        MuzzleDepth, SnoutStop, NosePad, FinPairs, Dorsals,
        EyePairs, CrestPairs, IrisHue, PatternHue, CoatHue, Saturation, Lightness,
        TipCurl, TuftSize, HindwingLength, WingSeparation, WingTaper,
        AffinityScale, AffinityShift, AffinityHue,
        FrostingScale, FrostingShift, FrostingHue,
        WarningScale, WarningShift, WarningHue,
        StarScale, StarShift, StarHue,
        SeamScale, SeamShift, SeamHue,
        VeinScale, VeinShift, VeinHue,
        RippleScale, RippleShift, RippleHue,
        VerdantHue, VerdantSaturation, VerdantLightness,
        MelaninHue, MelaninSaturation, MelaninLightness,
        AmberHue, AmberSaturation, AmberLightness
    }

    public enum ModifierUnit { Scale, Offset, Count, Angle, Stroke }

    /// <summary>Integer steps. Count, angle and stroke controls report their actual
    /// setting. Scale and offset controls are relative to the selected form.</summary>
    public readonly struct ModifierInfo
    {
        public readonly Modifier Id;
        public readonly string Label;
        public readonly int Min, Max;
        public readonly ModifierUnit Unit;

        internal ModifierInfo(Modifier id,string label,int min,int max,ModifierUnit unit)
        {
            Id=id;
            Label=label;
            Min=min;
            Max=max;
            Unit=unit;
        }

        public string LabelFor(Trait part) => part==Trait.Segmented && Id==Modifier.BodyLength?"Segment length":Label;

        /// <summary>Optional context for a control whose effect depends on its owner.</summary>
        public string Hint(Trait part) => Id switch {
            Modifier.BodyLength when part==Trait.Segmented=>"Stretch each segment equally",
            Modifier.Segments=>"Add or remove a whole segment",
            Modifier.GrooveDepth=>"Deepen the seams between segments",
            Modifier.Taper=>"Narrow the body toward the tail",
            Modifier.Posture=>"Lift the chest relative to the hips",
            Modifier.FullnessPosition=>"Move the widest point toward the tail",
            Modifier.Flattening=>"Widen and flatten the body",
            Modifier.Flexibility=>"Change how far the spine sways",
            Modifier.Waist=>"Draw the waist inward",
            Modifier.NeckRise=>"Raise the head above the shoulders",
            Modifier.SnoutStop=>"Define the step from forehead to muzzle",
            Modifier.Palmation=>"Widen the antlers into cupped palms",
            Modifier.Branching=>"Change the number of antler points",
            Modifier.LegSpacing=>"Space pairs along the body",
            Modifier.Stance=>"Change the distance between left and right",
            Modifier.LegPosition or Modifier.WingPosition or Modifier.FinPosition or Modifier.BackPosition=>
                "Move the roots toward the tail",
            Modifier.TailPairs or Modifier.CrestPairs=>"Add pairs beside the center",
            Modifier.TipCurl=>"Bend just the last part of the tail",
            Modifier.TuftSize=>"Shrink the brush to a smooth tip or grow it out",
            Modifier.HindwingLength=>"Lengthen the rear pair independently",
            Modifier.WingSeparation=>"Spread the front and rear pairs apart",
            Modifier.WingTaper=>"Narrow both pairs into long pointed wings",
            Modifier.TailPlane=>"Turn an upright tail fin into horizontal flukes",
            Modifier.SwimStroke=>"Choose a side-to-side or up-and-down stroke",
            Modifier.FinSweep or Modifier.WingSweep or Modifier.BackSweep=>"Sweep the tips toward the tail",
            Modifier.HairCoverage=>"Extend the roots along the neck",
            Modifier.HairFlow=>"Change how far the locks stream behind",
            Modifier.IrisHue=>"Tint the iris and keep the pupil dark",
            Modifier.CoatHue=>"Rotate the base coat colors",
            Modifier.PatternHue=>"Tint the markings separately",
            _=>null
        };

        public string Format(int value)
        {
            value=Mathf.Clamp(value,Min,Max);
            var invariant=CultureInfo.InvariantCulture;
            return Unit switch {
                ModifierUnit.Scale=>Modifiers.Scale(value).ToString("0.###",invariant)+"×",
                ModifierUnit.Count=>value.ToString(invariant),
                ModifierUnit.Angle=>(5*value).ToString(invariant)+"°",
                ModifierUnit.Stroke=>value==0?"Lateral":"Vertical",
                _=>value.ToString("+0;-0;0",invariant)
            };
        }
    }

    public static class Modifiers
    {
        // Ten positive steps double the dimension. Negative steps use the
        // reciprocal so a part can shrink without ever inverting its surface.
        public static float Scale(int steps) => steps>=0 ? 1+steps*.1f : 1/(1-steps*.1f);
        public const int MaxPairs=12;
        static readonly ModifierInfo[] definitions=Definitions();
        static readonly IReadOnlyList<ModifierInfo>[] profiles=Profiles();
        static readonly Slot[] owners=new Slot[definitions.Length];
        static readonly Trait?[] independent=new Trait?[definitions.Length];

        static Modifiers()
        {
            // A trait in a free slot can coexist with any other such trait.
            // Store its own ID so their markings can be edited separately.
            for(int i=0;i<profiles.Length;i++)
            foreach(var info in profiles[i])
            {
                int index=(int)info.Id;
                var slot=Catalogue.Items[i].Slot;
                if(slot!=Slot.Free)owners[index]=slot;
                else if((Trait)i is not (Trait.Length or Trait.Bulk))independent[index]=(Trait)i;
            }
        }
        internal static Slot SlotFor(Modifier id) => owners[(int)id];
        internal static Trait? FreeOwner(Modifier id) => independent[(int)id];

        internal static bool SurfaceOnly(Modifier id) => id is
            Modifier.PatternScale or Modifier.PatternShift or Modifier.PatternContrast or
            Modifier.CoatScale or Modifier.CoatGloss or Modifier.IrisHue or Modifier.PatternHue or
            Modifier.CoatHue or Modifier.Saturation or Modifier.Lightness or
            >=Modifier.AffinityScale and <=Modifier.RippleHue;

        public static int Count => definitions.Length;
        public static ModifierInfo Get(Modifier id) => definitions[(int)id];
        public static IReadOnlyList<ModifierInfo> For(Trait part) => profiles[(int)part];

        public static bool Supports(Trait part,Modifier id)
        {
            var options=For(part);
            for(int i=0;i<options.Count;i++)if(options[i].Id==id)return true;
            return false;
        }

        static ModifierInfo[] Definitions()
        {
            var result=new ModifierInfo[Enum.GetValues(typeof(Modifier)).Length];
            void Add(Modifier id,string label,int min=-16,int max=16,ModifierUnit unit=ModifierUnit.Offset)
                =>result[(int)id]=new ModifierInfo(id,label,min,max,unit);
            void Size(Modifier id,string label,int min=-14,int max=30)
                =>Add(id,label,min,max,ModifierUnit.Scale);
            void Counted(Modifier id,string label,int min,int max)=>Add(id,label,min,max,ModifierUnit.Count);

            Size(Modifier.BodyLength,"Length",-20,90);
            Size(Modifier.BodyThickness,"Thickness",-16,30);
            Size(Modifier.NeckLength,"Length",-14,70);
            Size(Modifier.LegHeight,"Length",-12,40);
            Size(Modifier.TailLength,"Length",-14,50);
            Size(Modifier.Wingspan,"Wingspan",-16,40);
            Add(Modifier.Taper,"Taper");
            Add(Modifier.Posture,"Posture",-10,20);
            Counted(Modifier.Segments,"Segments",2,40);
            Size(Modifier.GrooveDepth,"Groove depth",-30,12);
            Add(Modifier.Flattening,"Flattening");
            Add(Modifier.FullnessPosition,"Widest point");
            Add(Modifier.Curvature,"Curve");
            Size(Modifier.Flexibility,"Flexibility",-40,18);
            Size(Modifier.Shoulders,"Shoulders",-10,16);
            Add(Modifier.Waist,"Waist");
            Size(Modifier.HeadLength,"Length",-10,23);
            Size(Modifier.HeadWidth,"Width",-10,18);
            Size(Modifier.HeadHeight,"Height",-10,18);
            Add(Modifier.Brow,"Brow");
            Add(Modifier.Jaw,"Jaw depth");
            Size(Modifier.NeckWidth,"Thickness",-12,20);
            Add(Modifier.NeckArch,"Arch");
            Add(Modifier.NeckRise,"Rise");
            Size(Modifier.EyeSize,"Size",-16,17);
            Add(Modifier.EyeSpacing,"Spacing",-10,10);
            Add(Modifier.EyeHeight,"Height",-10,10);
            Add(Modifier.EyeTilt,"Tilt",-12,12,ModifierUnit.Angle);
            Size(Modifier.EarLength,"Length");
            Size(Modifier.EarWidth,"Width");
            Add(Modifier.EarSpread,"Spread");
            Add(Modifier.EarTilt,"Tilt",-15,15,ModifierUnit.Angle);
            Size(Modifier.MuzzleLength,"Length",-15,40);
            Size(Modifier.MuzzleWidth,"Width",-14,22);
            Add(Modifier.MuzzleCurve,"Curve");
            Counted(Modifier.ArmPairs,"Arm pairs",1,MaxPairs);
            Size(Modifier.ArmSpread,"Spread");
            Size(Modifier.ArmFlex,"Flexibility",-40,22);
            Size(Modifier.CrownLength,"Length",-18,42);
            Size(Modifier.CrownThickness,"Thickness");
            Size(Modifier.CrownSpread,"Spread",-13,20);
            Add(Modifier.CrownCurve,"Curve");
            Add(Modifier.Branching,"Branching",-6,12);
            Add(Modifier.Palmation,"Palm width",0,20);
            Counted(Modifier.LegPairs,"Pairs",1,MaxPairs);
            Size(Modifier.LegThickness,"Thickness",-15,25);
            Size(Modifier.Stance,"Stance",-11,18);
            Size(Modifier.LegSpacing,"Spacing",-16,14);
            Add(Modifier.LegPosition,"Position",-10,10);
            Add(Modifier.KneeBend,"Knee bend",-10,10);
            Add(Modifier.Curl,"Curl");
            Size(Modifier.LimbFlex,"Flexibility",-40,22);
            Size(Modifier.FootLength,"Length",-12,22);
            Size(Modifier.FootWidth,"Width",-12,22);
            Size(Modifier.FootHeight,"Height",-10,18);
            Size(Modifier.TailThickness,"Thickness");
            Add(Modifier.TailCurve,"Curve");
            Size(Modifier.TailSpread,"Spread");
            Counted(Modifier.TailPairs,"Side pairs",0,12);
            Add(Modifier.TailPlane,"Fin angle",0,18,ModifierUnit.Angle);
            Add(Modifier.SwimStroke,"Swim stroke",0,1,ModifierUnit.Stroke);
            Size(Modifier.TailFlex,"Flexibility",-40,18);
            Size(Modifier.WingWidth,"Width",-12,20);
            Add(Modifier.WingSweep,"Sweep");
            Add(Modifier.WingPosition,"Position");
            Size(Modifier.FeatherLength,"Feather length",-12,20);
            Add(Modifier.FeatherLayers,"Layers",-2,4);
            Size(Modifier.FinLength,"Length",-16,38);
            Size(Modifier.FinWidth,"Width");
            Add(Modifier.FinSweep,"Sweep");
            Add(Modifier.FinPosition,"Position");
            Size(Modifier.BackHeight,"Height",-16,38);
            Size(Modifier.BackWidth,"Width");
            Add(Modifier.BackPosition,"Position");
            Add(Modifier.BackSweep,"Sweep");
            Size(Modifier.HairLength,"Length",-16,38);
            Size(Modifier.HairVolume,"Volume",-14,22);
            Add(Modifier.HairCoverage,"Coverage");
            Add(Modifier.HairCurl,"Curl");
            Add(Modifier.HairFlow,"Flow");
            Size(Modifier.PatternScale,"Scale",-20,40);
            Add(Modifier.PatternShift,"Position",-32,32);
            Size(Modifier.PatternContrast,"Contrast",-25,20);
            Size(Modifier.CoatScale,"Texture scale",-20,40);
            Add(Modifier.CoatGloss,"Gloss");
            Size(Modifier.MuzzleDepth,"Depth",-18,22);
            Add(Modifier.SnoutStop,"Brow transition",0,16);
            Add(Modifier.NosePad,"Nose pad",-10,10);
            Counted(Modifier.FinPairs,"Pairs",1,5);
            Counted(Modifier.Dorsals,"Fins",1,8);
            Counted(Modifier.EyePairs,"Eye pairs",1,MaxPairs);
            Counted(Modifier.CrestPairs,"Side pairs",0,MaxPairs);
            Add(Modifier.IrisHue,"Iris hue",-35,36,ModifierUnit.Angle);
            Add(Modifier.PatternHue,"Pattern hue",-35,36,ModifierUnit.Angle);
            Add(Modifier.CoatHue,"Coat hue",-35,36,ModifierUnit.Angle);
            Add(Modifier.Saturation,"Saturation",-20,30);
            Add(Modifier.Lightness,"Lightness",-20,20);
            Add(Modifier.TipCurl,"Tip curl");
            Add(Modifier.TuftSize,"Tuft size",-10,20);
            Size(Modifier.HindwingLength,"Hindwing length",-20,20);
            Add(Modifier.WingSeparation,"Separation",-12,16);
            Add(Modifier.WingTaper,"Taper",0,20);
            void Motif(Modifier size,Modifier shift,Modifier hue,string label)
            {
                Size(size,label,-20,40);
                Add(shift,"Position",-32,32);
                Add(hue,"Pattern hue",-35,36,ModifierUnit.Angle);
            }
            void Pigment(Modifier hue,Modifier saturation,Modifier lightness)
            {
                Add(hue,"Hue",-35,36,ModifierUnit.Angle);
                Add(saturation,"Saturation",-20,20);
                Add(lightness,"Lightness",-20,20);
            }
            Motif(Modifier.AffinityScale,Modifier.AffinityShift,Modifier.AffinityHue,"Pattern scale");
            Motif(Modifier.FrostingScale,Modifier.FrostingShift,Modifier.FrostingHue,"Fleck size");
            Motif(Modifier.WarningScale,Modifier.WarningShift,Modifier.WarningHue,"Pattern scale");
            Motif(Modifier.StarScale,Modifier.StarShift,Modifier.StarHue,"Star field scale");
            Motif(Modifier.SeamScale,Modifier.SeamShift,Modifier.SeamHue,"Seam scale");
            Motif(Modifier.VeinScale,Modifier.VeinShift,Modifier.VeinHue,"Vein scale");
            Motif(Modifier.RippleScale,Modifier.RippleShift,Modifier.RippleHue,"Ripple scale");
            Pigment(Modifier.VerdantHue,Modifier.VerdantSaturation,Modifier.VerdantLightness);
            Pigment(Modifier.MelaninHue,Modifier.MelaninSaturation,Modifier.MelaninLightness);
            Pigment(Modifier.AmberHue,Modifier.AmberSaturation,Modifier.AmberLightness);
            return result;
        }

        static IReadOnlyList<ModifierInfo>[] Profiles()
        {
            var result=new IReadOnlyList<ModifierInfo>[Catalogue.Items.Length];
            for(int i=0;i<result.Length;i++)
            {
                Trait part=(Trait)i;
                var profile=new List<ModifierInfo>();
                void Offer(params Modifier[] ids)
                {
                    foreach(var id in ids)profile.Add(Get(id));
                }
                switch(Catalogue.Get(part).Slot)
                {
                    case Slot.Build:
                        Offer(Modifier.BodyLength);
                        if(part==Trait.Segmented)Offer(Modifier.Segments);
                        Offer(Modifier.BodyThickness);
                        if(part==Trait.Sinuous)Offer(Modifier.Curvature,Modifier.Flexibility);
                        if(part==Trait.Segmented)Offer(Modifier.GrooveDepth);
                        if(part==Trait.Upright)Offer(Modifier.Posture,Modifier.Shoulders);
                        if(part==Trait.Lithe)Offer(Modifier.Waist,Modifier.Shoulders);
                        if(part==Trait.Streamlined)Offer(Modifier.Flattening,Modifier.FullnessPosition,Modifier.SwimStroke);
                        if(part is Trait.Mantled or Trait.PuffBody or Trait.DiscBody)
                            Offer(Modifier.Flattening,Modifier.FullnessPosition);
                        Offer(Modifier.Taper);
                        if(part!=Trait.Upright)Offer(Modifier.Posture);
                        break;
                    case Slot.Head:
                        Offer(Modifier.HeadLength,Modifier.HeadWidth,Modifier.HeadHeight,Modifier.Brow,Modifier.Jaw);
                        break;
                    case Slot.Neck:
                        Offer(Modifier.NeckLength,Modifier.NeckWidth,Modifier.NeckArch,Modifier.NeckRise);
                        break;
                    case Slot.Eyes:
                        Offer(Modifier.EyeSize);
                        if(part==Trait.ManyEyes)Offer(Modifier.EyePairs);
                        Offer(Modifier.EyeSpacing,Modifier.EyeHeight,Modifier.EyeTilt,Modifier.IrisHue);
                        break;
                    case Slot.Ears:
                        Offer(Modifier.EarLength,Modifier.EarWidth,Modifier.EarSpread,Modifier.EarTilt);
                        break;
                    case Slot.Mouth:
                        Offer(Modifier.MuzzleLength,Modifier.MuzzleWidth);
                        if(part==Trait.ArmCrown)Offer(Modifier.ArmPairs,Modifier.ArmSpread,Modifier.ArmFlex);
                        Offer(Modifier.MuzzleCurve);
                        if(part==Trait.Snout)Offer(Modifier.MuzzleDepth,Modifier.SnoutStop,Modifier.NosePad);
                        break;
                    case Slot.Crown:
                        Offer(Modifier.CrownLength,Modifier.CrownThickness);
                        if(part!=Trait.Horn)Offer(Modifier.CrownSpread);
                        Offer(Modifier.CrownCurve);
                        if(part==Trait.Antlers)Offer(Modifier.Branching,Modifier.Palmation);
                        if(part==Trait.PlumeCrest)Offer(Modifier.CrestPairs);
                        break;
                    case Slot.Legs:
                        Offer(Modifier.LegHeight,Modifier.LegThickness,Modifier.LegPairs,Modifier.Stance);
                        if(part==Trait.Tentacles)Offer(Modifier.Curl,Modifier.LimbFlex);
                        else Offer(Modifier.KneeBend);
                        Offer(Modifier.LegSpacing,Modifier.LegPosition);
                        break;
                    case Slot.Feet:
                        Offer(Modifier.FootLength,Modifier.FootWidth,Modifier.FootHeight);
                        break;
                    case Slot.Tail:
                        Offer(Modifier.TailLength,Modifier.TailThickness);
                        if(part is Trait.CrescentTail or Trait.SpiritTails or Trait.FanTail or Trait.PlumeTail)
                            Offer(Modifier.TailSpread);
                        if(part==Trait.CrescentTail)Offer(Modifier.TailPlane);
                        if(part==Trait.SpiritTails)Offer(Modifier.TailPairs);
                        Offer(Modifier.TailCurve,Modifier.TailFlex);
                        if(part is Trait.TaperTail or Trait.TuftTail or Trait.Tail or Trait.SpadeTail)
                            Offer(Modifier.TipCurl);
                        if(part==Trait.TuftTail)Offer(Modifier.TuftSize);
                        break;
                    case Slot.Sides:
                        if(part is Trait.Wings or Trait.BatWings or Trait.MothWings)
                        {
                            Offer(Modifier.Wingspan,Modifier.WingWidth,Modifier.WingSweep,Modifier.WingPosition);
                            if(part==Trait.Wings)Offer(Modifier.FeatherLength,Modifier.FeatherLayers);
                            if(part==Trait.MothWings)Offer(Modifier.WingTaper,Modifier.HindwingLength,Modifier.WingSeparation);
                        }
                        else Offer(Modifier.FinLength,Modifier.FinWidth,Modifier.FinSweep,Modifier.FinPosition);
                        if(part==Trait.BladeFins)Offer(Modifier.FinPairs);
                        break;
                    case Slot.Back:
                        if(part is Trait.Mane or Trait.FlowMane)
                            Offer(Modifier.HairLength,Modifier.HairVolume,Modifier.HairCoverage,Modifier.HairCurl,Modifier.HairFlow);
                        else Offer(Modifier.BackHeight,Modifier.BackWidth,Modifier.BackPosition,Modifier.BackSweep);
                        if(part==Trait.DorsalFin)Offer(Modifier.Dorsals);
                        break;
                    case Slot.Marking:
                        Offer(Modifier.PatternScale,Modifier.PatternShift,Modifier.PatternContrast,Modifier.PatternHue);
                        break;
                    case Slot.Skin:
                        Offer(Modifier.CoatScale,Modifier.CoatGloss,Modifier.CoatHue,Modifier.Saturation,Modifier.Lightness);
                        break;
                    case Slot.Affinity:
                        Offer(Modifier.AffinityScale, Modifier.AffinityShift, Modifier.AffinityHue);
                        break;
                    case Slot.Free:
                        if(part==Trait.Insulation)Offer(Modifier.FrostingScale, Modifier.FrostingShift, Modifier.FrostingHue);
                        if(part==Trait.Poison)Offer(Modifier.WarningScale, Modifier.WarningShift, Modifier.WarningHue);
                        if(part==Trait.Nocturnal)Offer(Modifier.StarScale, Modifier.StarShift, Modifier.StarHue);
                        if(part==Trait.Heatproof)Offer(Modifier.SeamScale, Modifier.SeamShift, Modifier.SeamHue);
                        if(part==Trait.Regrowth)Offer(Modifier.VeinScale, Modifier.VeinShift, Modifier.VeinHue);
                        if(part==Trait.Amphibious)Offer(Modifier.RippleScale, Modifier.RippleShift, Modifier.RippleHue);
                        if(part==Trait.Verdant)Offer(Modifier.VerdantHue, Modifier.VerdantSaturation, Modifier.VerdantLightness);
                        if(part==Trait.Melanism)Offer(Modifier.MelaninHue, Modifier.MelaninSaturation, Modifier.MelaninLightness);
                        if(part==Trait.Amber)Offer(Modifier.AmberHue, Modifier.AmberSaturation, Modifier.AmberLightness);
                        if(part==Trait.Length)Offer(Modifier.BodyLength,Modifier.BodyThickness,Modifier.Taper,Modifier.Posture);
                        if(part==Trait.Bulk)Offer(Modifier.BodyThickness,Modifier.BodyLength,Modifier.Taper,Modifier.Posture);
                        break;
                }
                result[i]=profile.AsReadOnly();
            }
            return result;
        }
    }
}
