using System;
using System.Collections.Generic;
using System.Linq;

namespace Wildform
{
    // Stable IDs also address the style thumbnails. Keep retired IDs vacant.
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
        // 67 retired. Its journal slot is still read by Genome.
        FungalPlates = 68,
        FlameTail = 69,
        FrostTail = 70,
        MosaicWings = 71,
        SailWings = 72,
        // 73 retired. Its journal slot is still read by Genome.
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
        TallStance = 87,
        OctopusMantle = 88,
        WebbedArms = 89,
        ApeMuzzle = 90,
        KnuckleWalk = 91,
        Rorqual = 92,
        BaleenHead = 93,
        FlukeTail = 94,
        HatchetCrest = 95,
        TwinCrest = 96,
    }

    public sealed class BranchInfo
    {
        public readonly Branch Id;
        public readonly Trait Parent;
        public readonly Mutation Upgrade;

        public BranchInfo(Branch id, Trait parent, string name,
            string skill, ActionType action, string description)
        {
            Id=id;
            Parent=parent;
            Upgrade=new Mutation(name,Catalogue.Get(parent).Slot,skill,action,description);
        }
    }

    public static class Branches
    {
        public const int Columns=10;
        public static int Rows => (SlotCount+Columns-1)/Columns;
        public static readonly BranchInfo[] All = {
            new(Branch.SpikedTail,Trait.Tail,"Spiked tail","Spike sweep",ActionType.Lash,"Grow paired spikes along the heavy tip."),
            new(Branch.ElongatedTail,Trait.Tail,"Elongated tail","Long sweep",ActionType.Lash,"Extend the tail while keeping its girth."),
            new(Branch.ClubTail,Trait.Tail,"Club tail","Bone crush",ActionType.Lash,"Build a knob of fused plates at the tip."),
            new(Branch.PalmateAntlers,Trait.Antlers,"Palmate antlers","Shield crown",ActionType.Guard,"Spread the beams into broad palms."),
            new(Branch.SpikedAntlers,Trait.Antlers,"Spiked antlers","Tine rush",ActionType.Charge,"Grow a forest of sharp branching tines."),
            new(Branch.HookedBeak,Trait.Beak,"Hooked beak","Tear",ActionType.Bite,"Curve a deep upper beak over the lower."),
            new(Branch.ProbingBeak,Trait.Beak,"Probing beak","Probe",ActionType.Bite,"Reach into narrow gaps with a fine tip."),
            new(Branch.Bill,Trait.Beak,"Broad bill","Sift",ActionType.Bite,"Flatten the jaws into a wide scoop."),
            new(Branch.SpiralHorn,Trait.Horn,"Spiral horn","Spiral rush",ActionType.Charge,"Twist a ridge around the growing horn."),
            new(Branch.ForkedHorn,Trait.Horn,"Forked horn","Forked charge",ActionType.Charge,"Split the horn into a pronged crown."),
            new(Branch.SaberFangs,Trait.Fangs,"Saber fangs","Deep bite",ActionType.Bite,"Extend twin curved teeth past the chin."),
            new(Branch.ArmoredJaw,Trait.Fangs,"Armored jaw","Crushing bite",ActionType.Bite,"Build a long muzzle around the fangs."),
            new(Branch.CurledTusks,Trait.Tusks,"Curled tusks","Hook and lift",ActionType.Charge,"Sweep the ivory outward and upward."),
            new(Branch.BladeTusks,Trait.Tusks,"Blade tusks","Ivory thrust",ActionType.Charge,"Sharpen the tusks into forward blades."),
            new(Branch.FanFeelers,Trait.Feelers,"Fan feelers","Scent sweep",ActionType.Listen,"Split each feeler into fine combs."),
            new(Branch.BeaconFeelers,Trait.Feelers,"Beacon feelers","Beacon",ActionType.Pulse,"Hang bright lures from the tips."),
            new(Branch.Stinger,Trait.TaperTail,"Stinger","Sting",ActionType.Lash,"Curl a sharp barb from the tapered tip."),
            new(Branch.Rattle,Trait.TaperTail,"Rattle","Warning shake",ActionType.Lash,"Stack hollow segments along the tip."),
            new(Branch.EyeFan,Trait.PlumeTail,"Eye fan","Dazzle",ActionType.Pulse,"Fan out feathers bearing bright eyespots."),
            new(Branch.FlameTrain,Trait.PlumeTail,"Flame train","Sun flare",ActionType.Lash,"Trail long flame-shaped streamers."),
            new(Branch.SnowPaws,Trait.Paws,"Snow paws","Snowshoe",ActionType.Leap,"Widen the pads and insulate each toe."),
            new(Branch.GrippingPaws,Trait.Paws,"Gripping paws","Grapple",ActionType.Leap,"Grow opposing digits for a firm grip."),
            new(Branch.SplitHooves,Trait.Hooves,"Split hooves","Sure footing",ActionType.Charge,"Separate the hoof into two load points."),
            new(Branch.Fetlocks,Trait.Hooves,"Feathered fetlocks","Silk stride",ActionType.Leap,"Drape long hair around each ankle."),
            new(Branch.Suckers,Trait.Tentacles,"Sucker rows","Cling",ActionType.Lash,"Line the arms with gripping cups."),
            new(Branch.BarbedArms,Trait.Tentacles,"Barbed arms","Snag",ActionType.Lash,"Grow hooked barbs along each arm."),
            new(Branch.ArmoredLegs,Trait.Crawler,"Armored legs","Lock plates",ActionType.Guard,"Overlap armor across the leg joints."),
            new(Branch.BladeLegs,Trait.Crawler,"Blade legs","Slice",ActionType.Charge,"Grow scythes on the leading pair."),
            new(Branch.LeafEars,Trait.Ears,"Leaf ears","Forest call",ActionType.Listen,"Unfurl veined leaves along the ear rim."),
            new(Branch.SplitEars,Trait.Ears,"Split ears","Twin echo",ActionType.Listen,"Open a second narrow ear on each side."),
            new(Branch.SoaringWings,Trait.Wings,"Soaring wings","Soar",ActionType.Glide,"Lengthen the outer flight feathers."),
            new(Branch.SunWings,Trait.Wings,"Sunburst wings","Radiance",ActionType.Glide,"Spread a fan of gold-tipped rays."),
            new(Branch.EyedWings,Trait.MothWings,"Eyespot wings","Startle",ActionType.Glide,"Paint concentric eyes on every lobe."),
            new(Branch.RibbonWings,Trait.MothWings,"Ribbon wings","Drift",ActionType.Glide,"Draw out the lower wings into ribbons."),
            new(Branch.ThornShell,Trait.Shell,"Thorn shell","Thorn wall",ActionType.Guard,"Raise protective spikes on the dome."),
            new(Branch.ScuteShell,Trait.Shell,"Plated shell","Bulwark",ActionType.Guard,"Layer a row of ridged armored shields."),
            new(Branch.CrystalSpines,Trait.Spines,"Crystal spines","Prism flare",ActionType.Pulse,"Grow translucent gem-like clusters."),
            new(Branch.QuillRows,Trait.Spines,"Quill rows","Bristle",ActionType.Guard,"Fan rows of quills out from the ridge."),
            new(Branch.ShaggyCoat,Trait.Fur,"Shaggy coat","Insulate",ActionType.Guard,"Grow a long, soft coat in thick locks."),
            new(Branch.QuillCoat,Trait.Fur,"Quill coat","Needle guard",ActionType.Guard,"Harden scattered hairs into quills."),
            new(Branch.MirrorScales,Trait.Scales,"Mirror scales","Shimmer",ActionType.Pulse,"Flash iridescent scales as you turn."),
            new(Branch.PlateScales,Trait.Scales,"Plate scales","Lamellar guard",ActionType.Guard,"Widen the scales into dark-edged plates."),
            new(Branch.Magma,Trait.Fire,"Magma veins","Eruption",ActionType.Pulse,"Trace molten seams across dark skin."),
            new(Branch.Embers,Trait.Fire,"Ember flecks","Spark shower",ActionType.Pulse,"Scatter glowing sparks across the coat."),
            new(Branch.Aurora,Trait.Frost,"Aurora","Polar light",ActionType.Pulse,"Wave ribbons of green and violet light."),
            new(Branch.Rime,Trait.Frost,"Rime","Ice shield",ActionType.Guard,"Edge the skin with crystalline frost."),
            new(Branch.WarningRings,Trait.Poison,"Warning rings","Toxic pulse",ActionType.Pulse,"Surround dark spots with vivid rings."),
            new(Branch.ToxicStripes,Trait.Poison,"Venom bands","Venom dash",ActionType.Charge,"Signal danger with black and gold bands."),
            new(Branch.StarField,Trait.Nocturnal,"Star field","Starlight",ActionType.Pulse,"Brighten a field of stars on dark skin."),
            new(Branch.LuminousLines,Trait.Nocturnal,"Light organs","Night signal",ActionType.Pulse,"Light up rows of blue guiding spots."),
            new(Branch.TowerNeck,Trait.HighNeck,"Towering neck","High reach",ActionType.Listen,"Lift the head on a long, tapered neck."),
            new(Branch.HornBuds,Trait.Horn,"Velvet horns","Crown swing",ActionType.Charge,"Grow paired horns with velvet tips."),
            new(Branch.BluntMuzzle,Trait.Snout,"Overhanging muzzle","Deep call",ActionType.Listen,"Grow a heavy lip and a throat bell."),
            new(Branch.LongJaws,Trait.Maw,"Long jaws","Snap",ActionType.Bite,"Extend low jaws with interlocking teeth."),
            new(Branch.LongStride,Trait.Striders,"Long stride","High step",ActionType.Leap,"Lengthen the legs and lift the shoulders."),
            new(Branch.Sprawl,Trait.Haunches,"Sprawling legs","Low rush",ActionType.Charge,"Lower the hips on wide, bent legs."),
            new(Branch.StoutStride,Trait.Pillars,"Raised haunches","Earth shake",ActionType.Charge,"Raise the hips above the forelegs."),
            new(Branch.PerchingFeet,Trait.Talons,"Perching feet","Branch grip",ActionType.Leap,"Fold short toes around a perch."),
            new(Branch.KitePlates,Trait.Plates,"Kite plates","Plate display",ActionType.Guard,"Raise alternating plates along the spine."),
            new(Branch.RidgeArmor,Trait.Plates,"Ridge armor","Scute guard",ActionType.Guard,"Build rows of low, ridged scutes."),
            new(Branch.SpearTail,Trait.Tail,"Spear tail","Spear sweep",ActionType.Lash,"Brace long spikes on a tapering tail."),
            new(Branch.PaddleTail,Trait.Tail,"Paddle tail","Power stroke",ActionType.Lash,"Flatten the tail into a muscular blade."),
            new(Branch.HoverWings,Trait.Wings,"Hover wings","Hover",ActionType.Glide,"Sweep narrow wings in a rapid figure eight."),
            new(Branch.JewelPlumes,Trait.Feathers,"Jewel plumage","Jewel flash",ActionType.Pulse,"Flash an iridescent throat and mantle."),
            new(Branch.Patchwork,Trait.Spots,"Reticulated coat","Dappled cover",ActionType.Guard,"Join dark patches with pale borders."),
            new(Branch.ClubFeelers,Trait.Feelers,"Clubbed feelers","Wind sense",ActionType.Listen,"Arch thin feelers with rounded tips."),
            new(Branch.SpearBeak,Trait.Beak,"Spear beak","Skewer",ActionType.Bite,"Lengthen the jaws to a fine point."),
            new(Branch.FungalPlates,Trait.Plates,"Fungal plates","Spore veil",ActionType.Pulse,"Stack gilled fungi along the ridge."),
            new(Branch.FlameTail,Trait.TuftTail,"Flaming tail","Fire whip",ActionType.Lash,"Ignite the brush with trailing flames."),
            new(Branch.FrostTail,Trait.TuftTail,"Frost tail","Ice cleave",ActionType.Lash,"Gather a cluster of ice at the tip."),
            new(Branch.MosaicWings,Trait.MothWings,"Mosaic wings","Sun dance",ActionType.Glide,"Grow four lobes with branching veins."),
            new(Branch.SailWings,Trait.BatWings,"Sail wings","Thermal soar",ActionType.Glide,"Stretch long sails from clawed wrists."),
            new(Branch.SolarTalons,Trait.Talons,"Sunfire talons","Flare kick",ActionType.Leap,"Forge sweeping claws of molten gold."),
            new(Branch.VoltHooves,Trait.Hooves,"Thunder hooves","Storm stride",ActionType.Charge,"Wrap the ankles in forks of lightning."),
            new(Branch.FelineMuzzle,Trait.Snout,"Feline muzzle","Snarl",ActionType.Bite,"Broaden the nose and grow whisker pads."),
            new(Branch.CatStride,Trait.Haunches,"Big cat stride","Spring",ActionType.Leap,"Build powerful shoulders and springy hind legs."),
            new(Branch.RunnerFrame,Trait.Lithe,"Runner’s frame","Bound",ActionType.Leap,"Deepen the chest and tuck the long waist."),
            new(Branch.HumpedBack,Trait.Upright,"Humped back","Shoulder brace",ActionType.Guard,"Build a rounded hump over the shoulders."),
            new(Branch.RayBody,Trait.Streamlined,"Ray body","Skim",ActionType.Glide,"Spread the flanks into a flat gliding disc."),
            new(Branch.RamDome,Trait.DomedHead,"Battering dome","Headbutt",ActionType.Charge,"Thicken the brow into a high, blunt dome."),
            new(Branch.ViperHead,Trait.DiamondHead,"Viper head","Venom strike",ActionType.Bite,"Flare the venom sacs behind a narrow snout."),
            new(Branch.JackalHead,Trait.WedgeHead,"Jackal head","Track",ActionType.Listen,"Draw out a long, pointed facial wedge."),
            new(Branch.CobraHood,Trait.NarrowNeck,"Cobra hood","Threat display",ActionType.Guard,"Fan out the neck into a ribbed hood."),
            new(Branch.SwanNeck,Trait.ArchNeck,"Swan neck","Poise",ActionType.Listen,"Lift the head on a sweeping S-shaped neck."),
            new(Branch.BullNeck,Trait.HeavyNeck,"Bull neck","Stampede",ActionType.Charge,"Raise a thick crest of neck muscle."),
            new(Branch.TallStance,Trait.Upright,"Tall stance","Stand tall",ActionType.Listen,"Raise the chest higher over the hips."),
            new(Branch.OctopusMantle,Trait.DomedHead,"Octopus mantle","Jet",ActionType.Glide,"Round the mantle behind the eyes."),
            new(Branch.WebbedArms,Trait.Tentacles,"Webbed arms","Envelop",ActionType.Lash,"Join eight curling arms with a soft web."),
            new(Branch.ApeMuzzle,Trait.Snout,"Ape muzzle","Grunt",ActionType.Bite,"Broaden the nose above a heavy jaw."),
            new(Branch.KnuckleWalk,Trait.Haunches,"Knuckle walk","Shoulder rush",ActionType.Charge,"Rest long, powerful arms on the knuckles."),
            new(Branch.Rorqual,Trait.Streamlined,"Whale body","Deep dive",ActionType.Glide,"Deepen the chest and taper the body aft."),
            new(Branch.BaleenHead,Trait.BroadHead,"Baleen head","Filter feed",ActionType.Bite,"Broaden the jaw and pleat the throat."),
            new(Branch.FlukeTail,Trait.CrescentTail,"Whale flukes","Power stroke",ActionType.Lash,"Spread two wide, horizontal tail lobes."),
            new(Branch.HatchetCrest,Trait.CranialBlade,"Hatchet crest","Brow lift",ActionType.Listen,"Raise a broad hatchet blade with a slender spur behind it."),
            new(Branch.TwinCrest,Trait.CranialBlade,"Twin crest","Paired display",ActionType.Guard,"Arch two thin crests over the eyes with a channel between them."),
        };
        static readonly Dictionary<Trait,BranchInfo[]> byParent=All.GroupBy(x=>x.Parent)
            .ToDictionary(x=>x.Key,x=>x.ToArray());
        static readonly BranchInfo[] byId=IndexById();
        static BranchInfo[] IndexById()
        {
            var entries=new BranchInfo[All.Max(path=>(int)path.Id)+1];
            foreach(var path in All)entries[(int)path.Id]=path;
            return entries;
        }
        internal static int SlotCount=>byId.Length;
        public static BranchInfo Get(Branch id)=>(uint)id<SlotCount?byId[(int)id]:null;
        public static BranchInfo[] For(Trait parent)=>byParent.TryGetValue(parent,out var group)
            ?group:Array.Empty<BranchInfo>();
    }

    public sealed partial class Creature
    {
        bool Has(Branch branch)=>genes[branch]>0;
        float L(Branch branch)=>genes[branch]/(float)Catalogue.MaxRank;
    }
}
