using System;
using System.Collections.Generic;
using System.Linq;

namespace Wildform
{
    // Catalogue order. Genome.SaveIndex reserves the former flower paths.
    public enum Branch
    {
        SpikedTail = 0,
        ElongatedTail = 1,
        ClubTail = 2,
        PalmateAntlers = 3,
        SpikedAntlers = 4,
        HookedBeak = 5,
        ProbingBeak = 6,
        Bill = 7,
        SpiralHorn = 8,
        ForkedHorn = 9,
        SaberFangs = 10,
        ArmoredJaw = 11,
        CurledTusks = 12,
        BladeTusks = 13,
        FanFeelers = 14,
        BeaconFeelers = 15,
        Stinger = 16,
        Rattle = 17,
        EyeFan = 18,
        FlameTrain = 19,
        SnowPaws = 20,
        GrippingPaws = 21,
        SplitHooves = 22,
        Fetlocks = 23,
        Suckers = 24,
        BarbedArms = 25,
        ArmoredLegs = 26,
        BladeLegs = 27,
        LeafEars = 28,
        SplitEars = 29,
        SoaringWings = 30,
        SunWings = 31,
        EyedWings = 32,
        RibbonWings = 33,
        ThornShell = 34,
        ScuteShell = 35,
        CrystalSpines = 36,
        QuillRows = 37,
        ShaggyCoat = 38,
        QuillCoat = 39,
        MirrorScales = 40,
        PlateScales = 41,
        Magma = 42,
        Embers = 43,
        Aurora = 44,
        Rime = 45,
        WarningRings = 46,
        ToxicStripes = 47,
        StarField = 48,
        LuminousLines = 49,
        TowerNeck = 50,
        HornBuds = 51,
        BluntMuzzle = 52,
        LongJaws = 53,
        LongStride = 54,
        Sprawl = 55,
        StoutStride = 56,
        PerchingFeet = 57,
        KitePlates = 58,
        RidgeArmor = 59,
        SpearTail = 60,
        PaddleTail = 61,
        HoverWings = 62,
        JewelPlumes = 63,
        Patchwork = 64,
        ClubFeelers = 65,
        SpearBeak = 66,
        StormCrown = 67,
        FungalPlates = 68,
        FlameTail = 69,
        FrostTail = 70,
        MosaicWings = 71,
        SailWings = 72,
        FrostWings = 73,
        SolarTalons = 74,
        VoltHooves = 75,
        FelineMuzzle = 76,
        CatStride = 77,
        RunnerFrame = 78,
        HumpedBack = 79,
        RayBody = 80,
        RamDome = 81,
        ViperHead = 82,
        JackalHead = 83,
        CobraHood = 84,
        SwanNeck = 85,
        BullNeck = 86,
    }

    public sealed class BranchInfo
    {
        public readonly Branch Id;
        public readonly Trait Parent;
        public readonly Mutation Upgrade;

        public BranchInfo(Branch id, Trait parent, string name, Attribute stat, int gain,
            string skill, ActionType action, string description)
        {
            Id=id;
            Parent=parent;
            Upgrade=new Mutation(name,Catalogue.Get(parent).Slot,stat,gain,skill,action,description);
        }
    }

    public static class Branches
    {
        public const int Columns=9;
        public static int Rows => (All.Length+Columns-1)/Columns;
        public static readonly BranchInfo[] All = {
            new(Branch.SpikedTail,Trait.Tail,"Spiked tail",Attribute.Power,5,"Spike sweep",ActionType.Lash,"Grow paired spikes along the heavy tip."),
            new(Branch.ElongatedTail,Trait.Tail,"Elongated tail",Attribute.Agility,4,"Long sweep",ActionType.Lash,"Extend the tail while keeping its girth."),
            new(Branch.ClubTail,Trait.Tail,"Club tail",Attribute.Guard,6,"Bone crush",ActionType.Lash,"Build a knob of fused plates at the tip."),
            new(Branch.PalmateAntlers,Trait.Antlers,"Palmate antlers",Attribute.Guard,5,"Shield crown",ActionType.Guard,"Spread the beams into broad palms."),
            new(Branch.SpikedAntlers,Trait.Antlers,"Spiked antlers",Attribute.Power,5,"Tine rush",ActionType.Charge,"Grow a forest of sharp branching tines."),
            new(Branch.HookedBeak,Trait.Beak,"Hooked beak",Attribute.Power,5,"Tear",ActionType.Bite,"Curve a deep upper beak over the lower."),
            new(Branch.ProbingBeak,Trait.Beak,"Probing beak",Attribute.Agility,4,"Probe",ActionType.Bite,"Reach into narrow gaps with a fine tip."),
            new(Branch.Bill,Trait.Beak,"Broad bill",Attribute.Vitality,9,"Sift",ActionType.Bite,"Flatten the jaws into a wide scoop."),
            new(Branch.SpiralHorn,Trait.Horn,"Spiral horn",Attribute.Spirit,6,"Spiral rush",ActionType.Charge,"Twist a ridge around the growing horn."),
            new(Branch.ForkedHorn,Trait.Horn,"Forked horn",Attribute.Power,5,"Forked charge",ActionType.Charge,"Split the horn into a pronged crown."),
            new(Branch.SaberFangs,Trait.Fangs,"Saber fangs",Attribute.Power,6,"Deep bite",ActionType.Bite,"Extend twin curved teeth past the chin."),
            new(Branch.ArmoredJaw,Trait.Fangs,"Armored jaw",Attribute.Guard,5,"Crushing bite",ActionType.Bite,"Build a long muzzle around the fangs."),
            new(Branch.CurledTusks,Trait.Tusks,"Curled tusks",Attribute.Guard,5,"Hook and lift",ActionType.Charge,"Sweep the ivory outward and upward."),
            new(Branch.BladeTusks,Trait.Tusks,"Blade tusks",Attribute.Power,5,"Ivory thrust",ActionType.Charge,"Sharpen the tusks into forward blades."),
            new(Branch.FanFeelers,Trait.Feelers,"Fan feelers",Attribute.Agility,5,"Scent sweep",ActionType.Listen,"Split each feeler into fine combs."),
            new(Branch.BeaconFeelers,Trait.Feelers,"Beacon feelers",Attribute.Spirit,6,"Beacon",ActionType.Pulse,"Hang bright lures from the tips."),
            new(Branch.Stinger,Trait.TaperTail,"Stinger",Attribute.Power,6,"Sting",ActionType.Lash,"Curl a sharp barb from the tapered tip."),
            new(Branch.Rattle,Trait.TaperTail,"Rattle",Attribute.Guard,5,"Warning shake",ActionType.Lash,"Stack hollow segments along the tip."),
            new(Branch.EyeFan,Trait.PlumeTail,"Eye fan",Attribute.Spirit,6,"Dazzle",ActionType.Pulse,"Fan out feathers bearing bright eyespots."),
            new(Branch.FlameTrain,Trait.PlumeTail,"Flame train",Attribute.Power,5,"Sun flare",ActionType.Lash,"Trail long flame-shaped streamers."),
            new(Branch.SnowPaws,Trait.Paws,"Snow paws",Attribute.Guard,5,"Snowshoe",ActionType.Leap,"Widen the pads and insulate each toe."),
            new(Branch.GrippingPaws,Trait.Paws,"Gripping paws",Attribute.Agility,5,"Grapple",ActionType.Leap,"Grow opposing digits for a firm grip."),
            new(Branch.SplitHooves,Trait.Hooves,"Split hooves",Attribute.Agility,5,"Sure footing",ActionType.Charge,"Separate the hoof into two load points."),
            new(Branch.Fetlocks,Trait.Hooves,"Feathered fetlocks",Attribute.Spirit,5,"Silk stride",ActionType.Leap,"Drape long hair around each ankle."),
            new(Branch.Suckers,Trait.Tentacles,"Sucker rows",Attribute.Vitality,9,"Cling",ActionType.Lash,"Line the arms with gripping cups."),
            new(Branch.BarbedArms,Trait.Tentacles,"Barbed arms",Attribute.Power,5,"Snag",ActionType.Lash,"Grow hooked barbs along each arm."),
            new(Branch.ArmoredLegs,Trait.Crawler,"Armored legs",Attribute.Guard,6,"Lock plates",ActionType.Guard,"Overlap armor across the leg joints."),
            new(Branch.BladeLegs,Trait.Crawler,"Blade legs",Attribute.Power,6,"Slice",ActionType.Charge,"Grow scythes on the leading pair."),
            new(Branch.LeafEars,Trait.Ears,"Leaf ears",Attribute.Spirit,5,"Forest call",ActionType.Listen,"Unfurl veined leaves along the ear rim."),
            new(Branch.SplitEars,Trait.Ears,"Split ears",Attribute.Agility,5,"Twin echo",ActionType.Listen,"Open a second narrow ear on each side."),
            new(Branch.SoaringWings,Trait.Wings,"Soaring wings",Attribute.Agility,5,"Soar",ActionType.Glide,"Lengthen the outer flight feathers."),
            new(Branch.SunWings,Trait.Wings,"Sunburst wings",Attribute.Spirit,6,"Radiance",ActionType.Glide,"Spread a fan of gold-tipped rays."),
            new(Branch.EyedWings,Trait.MothWings,"Eyespot wings",Attribute.Guard,5,"Startle",ActionType.Glide,"Paint concentric eyes on every lobe."),
            new(Branch.RibbonWings,Trait.MothWings,"Ribbon wings",Attribute.Agility,5,"Drift",ActionType.Glide,"Draw out the lower wings into ribbons."),
            new(Branch.ThornShell,Trait.Shell,"Thorn shell",Attribute.Power,5,"Thorn wall",ActionType.Guard,"Raise protective spikes on the dome."),
            new(Branch.ScuteShell,Trait.Shell,"Plated shell",Attribute.Guard,6,"Bulwark",ActionType.Guard,"Layer a row of ridged armored shields."),
            new(Branch.CrystalSpines,Trait.Spines,"Crystal spines",Attribute.Spirit,6,"Prism flare",ActionType.Pulse,"Grow translucent gem-like clusters."),
            new(Branch.QuillRows,Trait.Spines,"Quill rows",Attribute.Power,5,"Bristle",ActionType.Guard,"Fan rows of quills out from the ridge."),
            new(Branch.ShaggyCoat,Trait.Fur,"Shaggy coat",Attribute.Vitality,9,"Insulate",ActionType.Guard,"Grow a long, soft coat in thick locks."),
            new(Branch.QuillCoat,Trait.Fur,"Quill coat",Attribute.Power,5,"Needle guard",ActionType.Guard,"Harden scattered hairs into quills."),
            new(Branch.MirrorScales,Trait.Scales,"Mirror scales",Attribute.Spirit,5,"Shimmer",ActionType.Pulse,"Flash iridescent scales as you turn."),
            new(Branch.PlateScales,Trait.Scales,"Plate scales",Attribute.Guard,6,"Lamellar guard",ActionType.Guard,"Widen the scales into dark-edged plates."),
            new(Branch.Magma,Trait.Fire,"Magma veins",Attribute.Power,6,"Eruption",ActionType.Pulse,"Trace molten seams across dark skin."),
            new(Branch.Embers,Trait.Fire,"Ember flecks",Attribute.Agility,5,"Spark shower",ActionType.Pulse,"Scatter glowing sparks across the coat."),
            new(Branch.Aurora,Trait.Frost,"Aurora",Attribute.Spirit,6,"Polar light",ActionType.Pulse,"Wave ribbons of green and violet light."),
            new(Branch.Rime,Trait.Frost,"Rime",Attribute.Guard,5,"Ice shield",ActionType.Guard,"Edge the skin with crystalline frost."),
            new(Branch.WarningRings,Trait.Poison,"Warning rings",Attribute.Power,5,"Toxic pulse",ActionType.Pulse,"Surround dark spots with vivid rings."),
            new(Branch.ToxicStripes,Trait.Poison,"Venom bands",Attribute.Agility,5,"Venom dash",ActionType.Charge,"Signal danger with black and gold bands."),
            new(Branch.StarField,Trait.Nocturnal,"Star field",Attribute.Spirit,6,"Starlight",ActionType.Pulse,"Brighten a field of stars on dark skin."),
            new(Branch.LuminousLines,Trait.Nocturnal,"Light organs",Attribute.Agility,5,"Night signal",ActionType.Pulse,"Light up rows of blue guiding spots."),
            new(Branch.TowerNeck,Trait.HighNeck,"Towering neck",Attribute.Vitality,8,"High reach",ActionType.Listen,"Lift the head on a long, tapered neck."),
            new(Branch.HornBuds,Trait.Horn,"Velvet horns",Attribute.Guard,4,"Crown swing",ActionType.Charge,"Grow paired horns with velvet tips."),
            new(Branch.BluntMuzzle,Trait.Snout,"Overhanging muzzle",Attribute.Spirit,4,"Deep call",ActionType.Listen,"Grow a heavy lip and a throat bell."),
            new(Branch.LongJaws,Trait.Maw,"Long jaws",Attribute.Power,6,"Snap",ActionType.Bite,"Extend low jaws with interlocking teeth."),
            new(Branch.LongStride,Trait.Striders,"Long stride",Attribute.Agility,5,"High step",ActionType.Leap,"Lengthen the legs and lift the shoulders."),
            new(Branch.Sprawl,Trait.Haunches,"Sprawling legs",Attribute.Guard,5,"Low rush",ActionType.Charge,"Lower the hips on wide, bent legs."),
            new(Branch.StoutStride,Trait.Pillars,"Raised haunches",Attribute.Vitality,8,"Earth shake",ActionType.Charge,"Raise the hips above the forelegs."),
            new(Branch.PerchingFeet,Trait.Talons,"Perching feet",Attribute.Agility,4,"Branch grip",ActionType.Leap,"Fold short toes around a perch."),
            new(Branch.KitePlates,Trait.Plates,"Kite plates",Attribute.Guard,6,"Plate display",ActionType.Guard,"Raise alternating plates along the spine."),
            new(Branch.RidgeArmor,Trait.Plates,"Ridge armor",Attribute.Guard,6,"Scute guard",ActionType.Guard,"Build rows of low, ridged scutes."),
            new(Branch.SpearTail,Trait.Tail,"Spear tail",Attribute.Power,6,"Spear sweep",ActionType.Lash,"Brace long spikes on a tapering tail."),
            new(Branch.PaddleTail,Trait.Tail,"Paddle tail",Attribute.Agility,5,"Power stroke",ActionType.Lash,"Flatten the tail into a muscular blade."),
            new(Branch.HoverWings,Trait.Wings,"Hover wings",Attribute.Agility,6,"Hover",ActionType.Glide,"Sweep narrow wings in a rapid figure eight."),
            new(Branch.JewelPlumes,Trait.Feathers,"Jewel plumage",Attribute.Spirit,5,"Jewel flash",ActionType.Pulse,"Flash an iridescent throat and mantle."),
            new(Branch.Patchwork,Trait.Spots,"Reticulated coat",Attribute.Guard,4,"Dappled cover",ActionType.Guard,"Join dark patches with pale borders."),
            new(Branch.ClubFeelers,Trait.Feelers,"Clubbed feelers",Attribute.Agility,4,"Wind sense",ActionType.Listen,"Arch thin feelers with rounded tips."),
            new(Branch.SpearBeak,Trait.Beak,"Spear beak",Attribute.Power,5,"Skewer",ActionType.Bite,"Lengthen the jaws to a fine point."),
            new(Branch.StormCrown,Trait.CranialBlade,"Storm crest",Attribute.Power,5,"Thunderhead",ActionType.Pulse,"Fork the crest into lightning bolts."),
            new(Branch.FungalPlates,Trait.Plates,"Fungal plates",Attribute.Spirit,5,"Spore veil",ActionType.Pulse,"Stack gilled fungi along the ridge."),
            new(Branch.FlameTail,Trait.TuftTail,"Flaming tail",Attribute.Power,6,"Fire whip",ActionType.Lash,"Ignite the brush with trailing flames."),
            new(Branch.FrostTail,Trait.TuftTail,"Frost tail",Attribute.Guard,5,"Ice cleave",ActionType.Lash,"Gather a cluster of ice at the tip."),
            new(Branch.MosaicWings,Trait.MothWings,"Mosaic wings",Attribute.Agility,5,"Sun dance",ActionType.Glide,"Grow four lobes with branching veins."),
            new(Branch.SailWings,Trait.BatWings,"Sail wings",Attribute.Agility,5,"Thermal soar",ActionType.Glide,"Stretch long sails from clawed wrists."),
            new(Branch.FrostWings,Trait.MothWings,"Frost wings",Attribute.Spirit,6,"Ice veil",ActionType.Glide,"Spread crystalline flight surfaces."),
            new(Branch.SolarTalons,Trait.Talons,"Sunfire talons",Attribute.Power,5,"Flare kick",ActionType.Leap,"Forge sweeping claws of molten gold."),
            new(Branch.VoltHooves,Trait.Hooves,"Thunder hooves",Attribute.Agility,5,"Storm stride",ActionType.Charge,"Wrap the ankles in forks of lightning."),
            new(Branch.FelineMuzzle,Trait.Snout,"Feline muzzle",Attribute.Power,5,"Snarl",ActionType.Bite,"Broaden the nose and grow whisker pads."),
            new(Branch.CatStride,Trait.Haunches,"Big cat stride",Attribute.Agility,5,"Spring",ActionType.Leap,"Build powerful shoulders and springy hind legs."),
            new(Branch.RunnerFrame,Trait.Lithe,"Runner’s frame",Attribute.Agility,6,"Bound",ActionType.Leap,"Deepen the chest and tuck the long waist."),
            new(Branch.HumpedBack,Trait.Upright,"Humped back",Attribute.Vitality,10,"Shoulder brace",ActionType.Guard,"Build a rounded hump over the shoulders."),
            new(Branch.RayBody,Trait.Streamlined,"Ray body",Attribute.Agility,5,"Skim",ActionType.Glide,"Spread the flanks into a flat gliding disc."),
            new(Branch.RamDome,Trait.DomedHead,"Battering dome",Attribute.Guard,5,"Headbutt",ActionType.Charge,"Thicken the brow into a high, blunt dome."),
            new(Branch.ViperHead,Trait.DiamondHead,"Viper head",Attribute.Power,5,"Venom strike",ActionType.Bite,"Flare the venom sacs behind a narrow snout."),
            new(Branch.JackalHead,Trait.WedgeHead,"Jackal head",Attribute.Agility,5,"Track",ActionType.Listen,"Draw out a long, pointed facial wedge."),
            new(Branch.CobraHood,Trait.NarrowNeck,"Cobra hood",Attribute.Guard,5,"Threat display",ActionType.Guard,"Fan out the neck into a ribbed hood."),
            new(Branch.SwanNeck,Trait.ArchNeck,"Swan neck",Attribute.Spirit,5,"Poise",ActionType.Listen,"Lift the head on a sweeping S-shaped neck."),
            new(Branch.BullNeck,Trait.HeavyNeck,"Bull neck",Attribute.Power,6,"Stampede",ActionType.Charge,"Raise a thick crest of neck muscle."),
        };
        static readonly Dictionary<Trait,BranchInfo[]> byParent=All.GroupBy(x=>x.Parent)
            .ToDictionary(x=>x.Key,x=>x.ToArray());
        public static BranchInfo Get(Branch id)=>All[(int)id];
        public static BranchInfo[] For(Trait parent)=>byParent.TryGetValue(parent,out var group)
            ?group:Array.Empty<BranchInfo>();
    }

    public sealed partial class Creature
    {
        bool Has(Branch branch)=>genes[branch]>0;
        float L(Branch branch)=>genes[branch]/(float)Catalogue.MaxRank;
    }
}
