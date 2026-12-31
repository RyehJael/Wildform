using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wildform
{
    // Dense catalogue order. Genome.SaveIndex preserves the retired journal slots.
    public enum Trait
    {
        Horn, Antlers, Ears, Fangs, Beak, Trunk,
        Tail, Length, Bulk, Paws, Wings, Fins,
        Fur, Scales, Spines, Stripes, Spots, Shell,
        Fire, Frost, Bloom, Storm, Moon, Sun,
        Insulation, Poison, Nocturnal, Heatproof, Regrowth, Amphibious,
        Lithe, Upright, Sinuous, Streamlined,
        SlitEyes, KeenEyes, BeadEyes, FacetEyes, MysticEyes, ManyEyes,
        RoundEars, FanEars, LongEars, FrilledEars, TuftEars,
        Snout, Maw, ForkedTongue,
        SweptHorns, PlumeCrest, Tusks, Feelers,
        Striders, Pillars, Haunches, Stilts, Tentacles, Crawler,
        Talons, Hooves, WideFeet, Claws, WebFeet,
        SpiritTails, TaperTail, CrescentTail, PlumeTail, SpadeTail,
        BatWings, BladeFins, MothWings, GillFrills,
        DorsalFin, Plates, Mane, Sail,
        Feathers, Pebbled, Sleek, Hide,
        Rosettes, Bands, Mask, Countershade,
        WedgeHead, RidgedHead, DomedHead, FineHead, DiamondHead, BroadHead,
        TaperNeck, ArchNeck, HeavyNeck, HighNeck, NarrowNeck, FlushNeck,
        EquineHead, FlowMane, SilkenTail, TuftTail, RaptorFeet, Mantled, ArmCrown, MantleFins, Chromatophores,
        Segmented, Filaments, Coil, CranialBlade, ButtonSnout,
        Runic, CrystalSkin, Verdant, Melanism, Amber, Dusting,
        DiscBody, PuffBody, ReefHead, VeilFins, Quills, FanTail,
        Barbels, VeiledFins, ForkedTail
    }

    public enum Slot { Free, Crown, Mouth, Sides, Skin, Marking, Back, Affinity, Build, Eyes, Ears, Legs, Feet, Tail, Head, Neck, Barbels, Mane, Fins, Tusks, Antennae }
    public enum MotionSpeed { Idle, Slow, Fast }
    public enum ActionType { Charge, Listen, Bite, Lash, Leap, Guard, Glide, Pulse }

    public sealed class Mutation
    {
        public readonly string Name, Skill, Description;
        public readonly Slot Slot;
        public readonly ActionType Action;

        public Mutation(string name, Slot slot, string skill, ActionType action, string description)
        {
            Name = name;
            Slot = slot;
            Skill = skill;
            Action = action;
            Description = description;
        }
    }

    public static class Catalogue
    {
        public const int MaxRank = 5;
        // Six affinities and six adaptations retain their painted illustrations.
        // Other tiles are rendered from the same geometry as the designer.
        public const int PartColumns=12;
        public static int PartCount => Items.Length-12;
        public static int PartRows => (PartCount+PartColumns-1)/PartColumns;
        public static Trait PartAt(int tile) => (Trait)(tile<18?tile:tile+12);
        public static int TileFor(Trait trait) => (int)trait<18?(int)trait:(int)trait<30?-1:(int)trait-12;
        public static readonly string[] Pages = { "Body", "Head", "Neck", "Eyes", "Ears", "Mouth", "Crown", "Legs", "Feet", "Tails", "Sides", "Back", "Skin", "Markings", "Traits" };
        // Menu layout is independent of save IDs.
        public static readonly Trait[][] Groups = {
            new[] { Trait.Length, Trait.Bulk, Trait.Lithe, Trait.Upright, Trait.Sinuous, Trait.Streamlined, Trait.Mantled, Trait.Segmented, Trait.DiscBody, Trait.PuffBody },
            new[] { Trait.WedgeHead, Trait.RidgedHead, Trait.DomedHead, Trait.FineHead, Trait.DiamondHead, Trait.BroadHead, Trait.EquineHead, Trait.ReefHead },
            new[] { Trait.TaperNeck, Trait.ArchNeck, Trait.HeavyNeck, Trait.HighNeck, Trait.NarrowNeck, Trait.FlushNeck },
            new[] { Trait.SlitEyes, Trait.KeenEyes, Trait.BeadEyes, Trait.FacetEyes, Trait.MysticEyes, Trait.ManyEyes },
            new[] { Trait.Ears, Trait.RoundEars, Trait.FanEars, Trait.LongEars, Trait.FrilledEars, Trait.TuftEars },
            new[] { Trait.Fangs, Trait.Beak, Trait.Trunk, Trait.Snout, Trait.Maw, Trait.ForkedTongue, Trait.ArmCrown, Trait.Coil, Trait.ButtonSnout, Trait.Barbels },
            new[] { Trait.Horn, Trait.Antlers, Trait.SweptHorns, Trait.PlumeCrest, Trait.Tusks, Trait.Feelers, Trait.CranialBlade },
            new[] { Trait.Striders, Trait.Pillars, Trait.Haunches, Trait.Stilts, Trait.Tentacles, Trait.Crawler, Trait.Filaments },
            new[] { Trait.Paws, Trait.Talons, Trait.Hooves, Trait.WideFeet, Trait.Claws, Trait.WebFeet, Trait.RaptorFeet },
            new[] { Trait.Tail, Trait.SpiritTails, Trait.TaperTail, Trait.CrescentTail, Trait.PlumeTail, Trait.SpadeTail, Trait.SilkenTail, Trait.TuftTail, Trait.FanTail, Trait.ForkedTail },
            new[] { Trait.Wings, Trait.Fins, Trait.BatWings, Trait.BladeFins, Trait.MothWings, Trait.GillFrills, Trait.MantleFins, Trait.VeiledFins },
            new[] { Trait.Spines, Trait.Shell, Trait.DorsalFin, Trait.Plates, Trait.Mane, Trait.Sail, Trait.FlowMane, Trait.VeilFins, Trait.Quills },
            new[] { Trait.Fur, Trait.Scales, Trait.Feathers, Trait.Pebbled, Trait.Sleek, Trait.Hide, Trait.Chromatophores, Trait.CrystalSkin },
            new[] { Trait.Stripes, Trait.Spots, Trait.Rosettes, Trait.Bands, Trait.Mask, Trait.Countershade, Trait.Runic, Trait.Dusting },
            new[] { Trait.Insulation, Trait.Poison, Trait.Nocturnal, Trait.Heatproof, Trait.Regrowth, Trait.Amphibious, Trait.Verdant, Trait.Melanism, Trait.Amber }
        };
        // Browser pages group related parts. Only two choices using the same
        // physical socket replace one another. Free traits stack as before.
        public static Slot SocketOf(Trait part)=>part switch {
            Trait.Barbels=>Slot.Barbels,
            Trait.Mane or Trait.FlowMane=>Slot.Mane,
            Trait.Fins or Trait.BladeFins or Trait.GillFrills or Trait.MantleFins or Trait.VeiledFins=>Slot.Fins,
            Trait.Tusks=>Slot.Tusks,
            Trait.Feelers=>Slot.Antennae,
            _=>Get(part).Slot
        };

        public static int PageOf(Trait part) => Array.FindIndex(Groups,page=>Array.IndexOf(page,part)>=0);
        public static int RowOf(Trait part)
        {
            int page=PageOf(part);
            return page<0?-1:Array.IndexOf(Groups[page],part);
        }
        public static readonly Mutation[] Items = {
            new("Horn", Slot.Crown, "Gore", ActionType.Charge, "Lower a straight horn and charge."),
            new("Antlers", Slot.Crown, "Crown rush", ActionType.Charge, "Sweep forward with a branching crown."),
            new("Pointed ears", Slot.Ears, "Keen hearing", ActionType.Listen, "Prick up both ears to sense danger."),
            new("Fangs", Slot.Mouth, "Rend", ActionType.Bite, "Sink curved teeth into prey."),
            new("Beak", Slot.Mouth, "Peck", ActionType.Bite, "Peck with a straight, pointed beak."),
            new("Trunk", Slot.Mouth, "Whiplash", ActionType.Lash, "Swing a flexible trunk in a wide arc."),

            new("Thick tail", Slot.Tail, "Tail sweep", ActionType.Lash, "Swing a heavy tail to clear space."),
            new("Long body", Slot.Free, "Lunge", ActionType.Charge, "Stretch forward for a longer reach."),
            new("Stout build", Slot.Free, "Body slam", ActionType.Leap, "Leap up and slam down with extra weight."),
            new("Paws", Slot.Feet, "Pounce", ActionType.Leap, "Spring off quick, padded feet."),
            new("Feather wings", Slot.Sides, "Take flight", ActionType.Glide, "Beat feathered wings to rise into the air."),
            new("Fan fins", Slot.Sides, "Surge", ActionType.Glide, "Fan out bright fins and ride the current."),

            new("Fur", Slot.Skin, "Fluff up", ActionType.Guard, "Puff up a soft coat to absorb a blow."),
            new("Scales", Slot.Skin, "Ironhide", ActionType.Guard, "Brace behind overlapping scales."),
            new("Spines", Slot.Back, "Bristle", ActionType.Guard, "Raise a line of spines in defence."),
            new("Stripes", Slot.Marking, "Ambush", ActionType.Leap, "Hide in tall grass with tapered stripes."),
            new("Spots", Slot.Marking, "Stalk", ActionType.Listen, "Dappled spots mimic light through trees."),
            new("Shell", Slot.Back, "Fortify", ActionType.Guard, "Grow a small back shield into a shell that protects the sides and belly."),

            new("Fire", Slot.Affinity, "Ember burst", ActionType.Pulse, "Release a circle of burning embers."),
            new("Frost", Slot.Affinity, "Rime nova", ActionType.Pulse, "Scatter crystals of glacial ice."),
            new("Bloom", Slot.Affinity, "Regrowth", ActionType.Pulse, "Send out a wave of healing pollen."),
            new("Storm", Slot.Affinity, "Static field", ActionType.Pulse, "Discharge sparks of lightning."),
            new("Moon", Slot.Affinity, "Moonlight", ActionType.Pulse, "Call forth a halo of starlight."),
            new("Sun", Slot.Affinity, "Solar flare", ActionType.Pulse, "Radiate a flash of golden light."),

            new("Cold resistance", Slot.Free, "Insulate", ActionType.Guard, "Trap warmth under a pale, dense coat."),
            new("Poisonous", Slot.Free, "Toxic skin", ActionType.Pulse, "Warning colors signal toxic skin."),
            new("Nocturnal", Slot.Free, "Night sight", ActionType.Listen, "Blend into the dark with a dusky coat."),
            new("Heat resistance", Slot.Free, "Heat sink", ActionType.Guard, "Copper seams carry heat away."),
            new("Regeneration", Slot.Free, "Mend", ActionType.Pulse, "Green veins carry healing sap."),
            new("Amphibious", Slot.Free, "Dive", ActionType.Glide, "Breathe underwater with rippled skin."),
            new("Lithe frame", Slot.Build, "Vault", ActionType.Leap, "Tuck the waist and lift the shoulders."),
            new("Raised chest", Slot.Build, "Skyward", ActionType.Glide, "Lift the head high on an arched neck."),
            new("Sinuous body", Slot.Build, "Slither", ActionType.Lash, "Wind a slender body into shallow curves."),
            new("Streamlined", Slot.Build, "Torpedo", ActionType.Charge, "Cut through water with a tapered body."),
            new("Slit pupils", Slot.Eyes, "Focus", ActionType.Listen, "Narrow the pupil in bright light."),
            new("Keen eyes", Slot.Eyes, "Far sight", ActionType.Listen, "Watch for movement from a distance."),
            new("Beady eyes", Slot.Eyes, "Low profile", ActionType.Listen, "Small glossy eyes sit close to the face."),
            new("Faceted eyes", Slot.Eyes, "Wide field", ActionType.Listen, "Read motion through many tiny lenses."),
            new("Star eyes", Slot.Eyes, "Star gaze", ActionType.Pulse, "An inner glow shines through each iris."),
            new("Many eyes", Slot.Eyes, "All seeing", ActionType.Listen, "Extra eyes watch from the brow."),
            new("Round ears", Slot.Ears, "Echo", ActionType.Listen, "Swivel broad, rounded cups toward sound."),
            new("Fan ears", Slot.Ears, "Cool down", ActionType.Listen, "Fan the air with sweeping folds."),
            new("Long ears", Slot.Ears, "Pinpoint", ActionType.Listen, "Track faint sounds with tall ears."),
            new("Frilled ears", Slot.Ears, "Resonate", ActionType.Pulse, "Thin ridges pick up distant vibrations."),
            new("Tufted ears", Slot.Ears, "Wind sense", ActionType.Listen, "Read the breeze with fine tufts."),
            new("Tapered muzzle", Slot.Mouth, "Scent trail", ActionType.Listen, "Follow a scent with a narrow nose."),
            new("Sawtooth jaws", Slot.Mouth, "Chomp", ActionType.Bite, "Clamp down with rows of sharp teeth."),
            new("Forked tongue", Slot.Mouth, "Taste air", ActionType.Listen, "Flick a split tongue to sample the air."),
            new("Swept horns", Slot.Crown, "Headlong", ActionType.Charge, "Strike with twin backward-curving horns."),
            new("Plume crest", Slot.Crown, "Flourish", ActionType.Pulse, "Raise a crown of flowing feathers."),
            new("Tusks", Slot.Crown, "Upheaval", ActionType.Charge, "Lift with a sturdy pair of tusks."),
            new("Feelers", Slot.Crown, "Detect", ActionType.Listen, "Explore with delicate antennae."),
            new("Slender legs", Slot.Legs, "Sprint", ActionType.Charge, "Take longer strides on four light legs."),
            new("Pillar legs", Slot.Legs, "Stomp", ActionType.Guard, "Plant four stout legs for stability."),
            new("Spring legs", Slot.Legs, "Bound", ActionType.Leap, "Gather power in strong hind legs."),
            new("Stilt legs", Slot.Legs, "High step", ActionType.Leap, "Balance on two long legs."),
            new("Tentacles", Slot.Legs, "Coil", ActionType.Lash, "Ripple flexible limbs in sequence."),
            new("Jointed legs", Slot.Legs, "Scuttle", ActionType.Charge, "Scuttle on alternating sets of legs."),
            new("Talons", Slot.Feet, "Seize", ActionType.Bite, "Hook prey with long curved toes."),
            new("Hooves", Slot.Feet, "Trample", ActionType.Charge, "Drive forward on hard hoof tips."),
            new("Broad pads", Slot.Feet, "Anchor", ActionType.Guard, "Spread weight across a wide sole."),
            new("Raking claws", Slot.Feet, "Rake", ActionType.Leap, "Pounce with sharp, splayed claws."),
            new("Webbed feet", Slot.Feet, "Paddle", ActionType.Glide, "Push off with a fan of webbed toes."),
            new("Spirit tails", Slot.Tail, "Spirit fan", ActionType.Lash, "Unfurl up to nine flowing tails."),
            new("Tapered tail", Slot.Tail, "Constrict", ActionType.Lash, "Sweep a long tail to a fine point."),
            new("Crescent tail", Slot.Tail, "Propel", ActionType.Lash, "Thrust with a vertical, forked fin."),
            new("Train of plumes", Slot.Tail, "Plume sweep", ActionType.Lash, "Trail a train of bright curling feathers."),
            new("Spade tail", Slot.Tail, "Tail strike", ActionType.Lash, "Swing a long tail with a bladed tip."),
            new("Membrane wings", Slot.Sides, "Downbeat", ActionType.Glide, "Stretch wing membranes over long ribs."),
            new("Blade fins", Slot.Sides, "Bank", ActionType.Glide, "Turn with a pair of swept fins."),
            new("Veined wings", Slot.Sides, "Flutter", ActionType.Glide, "Beat wide wings with delicate veins."),
            new("Gill frills", Slot.Sides, "Filter", ActionType.Glide, "Draw water over soft branching frills."),
            new("Dorsal fin", Slot.Back, "Stabilize", ActionType.Glide, "Steer with a high triangular fin."),
            new("Ridge plates", Slot.Back, "Brace", ActionType.Guard, "Lock raised plates over the spine."),
            new("Mane", Slot.Back, "Flare", ActionType.Guard, "Grow a ruff from nape to chin."),
            new("Dorsal sail", Slot.Back, "Catch wind", ActionType.Glide, "Spread a ribbed sail along the back."),
            new("Feathers", Slot.Skin, "Preen", ActionType.Glide, "Layer fine feathers across the body."),
            new("Pebbled skin", Slot.Skin, "Stone skin", ActionType.Guard, "Small rounded bumps harden the skin."),
            new("Sleek skin", Slot.Skin, "Slipstream", ActionType.Glide, "Water slides off a smooth glossy coat."),
            new("Thick hide", Slot.Skin, "Endure", ActionType.Guard, "Deep folds cushion the skin."),
            new("Rosettes", Slot.Marking, "Dapple", ActionType.Listen, "Broken rings blend into undergrowth."),
            new("Crossbands", Slot.Marking, "Break outline", ActionType.Guard, "Bold bands interrupt the silhouette."),
            new("Face mask", Slot.Marking, "Glamour", ActionType.Pulse, "Dark markings frame the eyes."),
            new("Countershading", Slot.Marking, "Conceal", ActionType.Glide, "Blend a dark back into a pale belly."),
            new("Wedge head", Slot.Head, "Track", ActionType.Listen, "Narrow the face toward a keen nose."),
            new("Ridged head", Slot.Head, "Head strike", ActionType.Charge, "Build up a hard brow and long jaws."),
            new("Domed head", Slot.Head, "Headbutt", ActionType.Charge, "Raise a deep, rounded forehead."),
            new("Petite head", Slot.Head, "Quick turn", ActionType.Listen, "Draw the skull into a compact oval."),
            new("Diamond head", Slot.Head, "Snap", ActionType.Bite, "Flare the temples behind a flat snout."),
            new("Blunt head", Slot.Head, "Broad bite", ActionType.Bite, "Widen a low, blunt snout."),
            new("Tapered neck", Slot.Neck, "Alert", ActionType.Listen, "Lift the head on a narrowing neck."),
            new("Arched neck", Slot.Neck, "Rear up", ActionType.Charge, "Bend a strong neck into a high arch."),
            new("Thick neck", Slot.Neck, "Brace", ActionType.Guard, "Brace the skull with a muscular neck."),
            new("Tall neck", Slot.Neck, "Lookout", ActionType.Listen, "Raise the head on a graceful curve."),
            new("Slender neck", Slot.Neck, "Dart", ActionType.Bite, "Draw out a flexible, narrow throat."),
            new("Flush neck", Slot.Neck, "Surge", ActionType.Charge, "Blend a deep throat into the shoulders."),
            new("Equine head", Slot.Head, "Endurance", ActionType.Charge, "Lengthen the face along a sloping bridge."),
            new("Flowing mane", Slot.Back, "Silver wind", ActionType.Listen, "Drape long locks down the neck."),
            new("Silken tail", Slot.Tail, "Silk sweep", ActionType.Lash, "Trail flowing hair from a raised dock."),
            new("Tufted tail", Slot.Tail, "Balance", ActionType.Lash, "Curl a tufted tip above the haunches."),
            new("Talons & paws", Slot.Feet, "Grapple", ActionType.Leap, "Grip with foreclaws and push off on paws."),
            new("Mantle", Slot.Build, "Jet pulse", ActionType.Glide, "Grow a tapered muscular mantle."),
            new("Grasping arms", Slot.Mouth, "Snare", ActionType.Lash, "Grow arms around the beak, two per rank."),
            new("Mantle fins", Slot.Sides, "Steer", ActionType.Glide, "Undulate a pair of broad rear fins."),
            new("Color cells", Slot.Skin, "Flush", ActionType.Pulse, "Mottle the skin with shifting pigment."),
            new("Segmented body", Slot.Build, "Flex", ActionType.Guard, "Narrow the waist and ring the abdomen."),
            new("Thread legs", Slot.Legs, "Tripod step", ActionType.Leap, "Walk on three pairs of slender limbs."),
            new("Coiled tongue", Slot.Mouth, "Sip", ActionType.Bite, "Unroll a spiral tube to draw nectar."),
            new("Blade crest", Slot.Crown, "Headwind", ActionType.Charge, "Sweep a single scimitar-shaped blade back from the brow."),
            new("Button muzzle", Slot.Mouth, "Sniff", ActionType.Listen, "Grow soft cheeks and a button nose."),
            new("Runic bands", Slot.Marking, "Invoke", ActionType.Pulse, "Light bands of sigils across the skin."),
            new("Geode hide", Slot.Skin, "Refraction", ActionType.Guard, "Grow a faceted coat with shining seams."),
            new("Leaf camouflage", Slot.Free, "Conceal", ActionType.Guard, "Blend green tones with golden eyes."),
            new("Melanism", Slot.Free, "Shadow", ActionType.Guard, "Deepen coat and edges to charcoal."),
            new("Amber pigment", Slot.Free, "Signal", ActionType.Pulse, "Warm the coat and wing panels."),
            new("Pearl dust", Slot.Marking, "Glimmer", ActionType.Pulse, "Stipple the coat and spot wing edges."),
            new("Disc body", Slot.Build, "Slipstream", ActionType.Glide, "Grow taller and thinner between the fins."),
            new("Puffer body", Slot.Build, "Inflate", ActionType.Guard, "Round out the belly into a protective ball."),
            new("Reef head", Slot.Head, "Gulp", ActionType.Bite, "Grow gill covers and a small puckered mouth."),
            new("Veil fins", Slot.Back, "Drift", ActionType.Glide, "Trail paired sails and long ventral threads."),
            new("Puffer spines", Slot.Back, "Prickle", ActionType.Guard, "Raise rows of spines around the flanks."),
            new("Fan tail", Slot.Tail, "Scull", ActionType.Lash, "Spread a rounded fan of flexible rays."),
            new("Barbels", Slot.Mouth, "Sense", ActionType.Listen, "Trail fine sensory whiskers from the chin and cheeks."),
            new("Veiled fins", Slot.Sides, "Bank", ActionType.Glide, "Steer with two broad webbed fans on curling rays."),
            new("Forked tail", Slot.Tail, "Breach", ActionType.Lash, "Lift an arched tail and unfurl two sweeping flukes.")
        };
        public static Mutation Get(Trait trait) => Items[(int)trait];
    }

    // Compatibility names for the first six shape controls.
    public enum Proportion { BodyLength, BodyThickness, NeckLength, LegHeight, TailLength, Wingspan }

    public static class Proportions
    {
        public const int Count=6;
        public static Proportion? For(Trait part) => part switch {
            Trait.Length=>Proportion.BodyLength, Trait.Bulk=>Proportion.BodyThickness,
            Trait.Wings or Trait.BatWings or Trait.MothWings=>Proportion.Wingspan,
            _=>Catalogue.Get(part).Slot switch {
                Slot.Neck=>Proportion.NeckLength, Slot.Legs=>Proportion.LegHeight,
                Slot.Tail=>Proportion.TailLength, _=>(Proportion?)null
            }
        };

        public static string Name(Proportion p) => p switch {
            Proportion.BodyLength=>"Body length", Proportion.BodyThickness=>"Body thickness",
            Proportion.NeckLength=>"Neck length", Proportion.LegHeight=>"Leg height",
            Proportion.TailLength=>"Tail length", Proportion.Wingspan=>"Wingspan",
            _=>throw new ArgumentOutOfRangeException(nameof(p))
        };
        public static int MaxSteps(Proportion p) => Modifiers.Get((Modifier)p).Max;
        public static string Format(Proportion p,int steps) => Modifiers.Get((Modifier)p).Format(steps);
    }

    // A phenotype is a pure function of this snapshot, independent of upgrade order.
    public sealed partial class Genome
    {
        readonly byte[] ranks = new byte[Catalogue.Items.Length];
        readonly byte[] specializations=new byte[Branches.SlotCount];
        public int this[Proportion p]=>shape[(int)p];
        public float Scale(Proportion p)=>Modifiers.Scale(this[p]);
        public bool CanAdjust(Proportion p)=>CanAdjust((Modifier)p);
        public Genome With(Proportion p,int steps)=>With((Modifier)p,steps);

        bool LegacySize(Proportion p)
        {
            Trait? parent=p switch {
                Proportion.BodyLength=>Trait.Length, Proportion.BodyThickness=>Trait.Bulk,
                Proportion.NeckLength=>Equipped(Slot.Neck), Proportion.LegHeight=>Equipped(Slot.Legs),
                Proportion.TailLength=>Equipped(Slot.Tail), Proportion.Wingspan=>Equipped(Slot.Sides),
                _=>(Trait?)null
            };
            return parent is Trait part && this[part]==Catalogue.MaxRank && Proportions.For(part)==p;
        }

        // One compact record per anatomical upgrade. Rank zero means no aspect.
        readonly byte[] aspects=new byte[Catalogue.Items.Length];
        public int AspectCount { get; private set; }
        public int ModifierCount { get; private set; }
        public int PartCount { get; private set; }
        // The original 30 values describe the six ordinary Aspects. Each
        // subsequent block of five is a path that implies its parent at five.
        const int CoreEffects=30;
        public Aspect AspectOf(Trait part)
        {
            int code=aspects[(int)part];
            if(code>CoreEffects)return AspectBranches.Get(AspectBranchOf(part)).Parent;
            return code==0?Aspect.None:(Aspect)(1+(code-1)/Catalogue.MaxRank);
        }

        public int AspectRank(Trait part)
        {
            int code=aspects[(int)part];
            return code>CoreEffects?AspectBranches.UnlockRank:code==0?0:1+(code-1)%Catalogue.MaxRank;
        }

        public AspectBranch AspectBranchOf(Trait part)
        {
            int code=aspects[(int)part]-CoreEffects;
            return code<=0?AspectBranch.None:(AspectBranch)(1+(code-1)/AspectBranches.MaxRank);
        }

        public int AspectBranchRank(Trait part)
        {
            int code=aspects[(int)part]-CoreEffects;
            return code<=0?0:1+(code-1)%AspectBranches.MaxRank;
        }

        public Genome WithAspect(Trait part,Aspect aspect,int rank)
        {
            if(!Has(part) || !Aspects.Supports(part) || (uint)aspect>(uint)Aspects.All.Length)return this;
            rank=Mathf.Clamp(rank,0,Catalogue.MaxRank);
            if(AspectOf(part)==aspect && AspectRank(part)==rank)return this;
            return SetEffect(part,rank==0 || aspect==Aspect.None?0:((int)aspect-1)*Catalogue.MaxRank+rank);
        }

        /// <summary>A path requires its parent at five. Setting the active path
        /// to zero leaves the root Aspect in place. Changing roots clears it.</summary>
        public Genome WithAspectBranch(Trait part,AspectBranch path,int rank)
        {
            var info=AspectBranches.Get(path);
            if(info==null || AspectOf(part)!=info.Parent || AspectRank(part)!=AspectBranches.UnlockRank)return this;
            rank=Mathf.Clamp(rank,0,AspectBranches.MaxRank);
            if(rank==0 && AspectBranchOf(part)!=path)return this;
            return SetEffect(part,rank==0?(int)info.Parent*Catalogue.MaxRank:
                CoreEffects+((int)path-1)*AspectBranches.MaxRank+rank);
        }

        Genome SetEffect(Trait part,int code)
        {
            if(aspects[(int)part]==code)return this;
            var next=Copy();
            next.aspects[(int)part]=(byte)code;
            next.ReconcileShape(null);
            return next.Measure();
        }

        public int this[Branch branch]=>specializations[(int)branch];
        public BranchInfo Path(Trait part)
        {
            if(Has(part))
                foreach(var option in Branches.For(part))
                    if(this[option.Id]>0)return option;
            return null;
        }

        public bool SameAspect(Genome other,Trait part) => aspects[(int)part]==other.aspects[(int)part];

        public bool SamePart(Genome other,Trait part)=>SameAspect(other,part) && SameBasePart(other,part);

        internal bool SameBasePart(Genome other,Trait part)
        {
            if(this[part]!=other[part])return false;
            if(!SameShape(other,part))return false;
            foreach(var option in Branches.For(part))
                if(this[option.Id]!=other[option.Id])return false;
            return true;
        }

        public Mutation Ability(Trait parent) => Path(parent)?.Upgrade ?? Catalogue.Get(parent);
        public int this[Trait part] => ranks[(int)part];
        public float Level(Trait part) => this[part] / (float)Catalogue.MaxRank;
        public bool Has(Trait part) => this[part] != 0;
        /// <summary>Legacy sum of visual stages. Modifiers do not add stages.
        /// Gameplay attributes and upgrade rules belong to the importing game.</summary>
        public int Growth { get; private set; }
        public int Count { get; private set; }
        public bool Empty => Growth == 0;
        public int TentaclePairs => Has(Trait.Tentacles)?this[Modifier.LegPairs]:0;
        public bool CanFly => Has(Trait.Wings) || Has(Trait.BatWings) || Has(Trait.MothWings);
        public bool Swims =>
            (Has(Trait.Mantled) || Has(Trait.Streamlined) || Has(Trait.Fins) || Has(Trait.BladeFins) ||
                (Has(Trait.Sinuous) && (Has(Trait.Amphibious) || Has(Trait.GillFrills))) ||
                Has(Trait.MantleFins) || Has(Trait.CrescentTail) || Has(Trait.DiscBody) ||
                Has(Trait.PuffBody) || Has(Trait.VeilFins) || Has(Trait.FanTail) ||
                Has(Trait.VeiledFins) || Has(Trait.ForkedTail)) &&
            !Equipped(Slot.Legs).HasValue && !Equipped(Slot.Feet).HasValue;

        // Speeds stay selected across edits. Their meaning follows the anatomy.
        public string MotionName(MotionSpeed speed)
        {
            if(speed==MotionSpeed.Idle)return "Idle";
            bool fast=speed==MotionSpeed.Fast;
            if(fast && CanFly)return this[Branch.HoverWings]>0?"Hover":"Fly";
            if(this[Branch.Sprawl]>0)return fast?"Rush":"Crawl";
            if(this[Branch.PerchingFeet]>0 && !Equipped(Slot.Legs).HasValue)return fast?"Scurry":"Step";
            if(Has(Trait.Filaments))return fast?"Scurry":"Step";
            if(Has(Trait.Crawler))return fast?"Scuttle":"Crawl";
            if(Has(Trait.Tentacles))return fast?"Rush":"Creep";
            if(Equipped(Slot.Legs).HasValue || Equipped(Slot.Feet).HasValue)
                return !fast?"Walk":Has(Trait.Hooves) && Has(Trait.Striders)?"Gallop":
                    Has(Trait.Haunches)?"Bound":"Run";
            if(Has(Trait.Mantled))return fast?"Jet":"Swim";
            if(Swims)return fast?"Burst":"Swim";
            if(Has(Trait.Sinuous))return fast?"Dash":"Slither";
            return fast?"Dash":"Crawl";
        }

        /// <summary>Look up the exact attachment, even when a page holds several.</summary>
        public Trait? AtSocket(Slot socket)
        {
            if(socket==Slot.Free)return null;
            for(int i=0;i<ranks.Length;i++)
                if(ranks[i]>0 && Catalogue.SocketOf((Trait)i)==socket)return (Trait)i;
            return null;
        }

        /// <summary>Return the primary part or, on a shared page, the first other
        /// attachment. Existing callers still see a lone mane, fin or sensor.</summary>
        public Trait? Equipped(Slot slot)
        {
            if(slot==Slot.Free)return null;
            Trait? fallback=null;
            for(int i=0;i<ranks.Length;i++)
            {
                if(ranks[i]==0)continue;
                var part=(Trait)i;
                if(Catalogue.SocketOf(part)==slot)return part;
                if(Catalogue.Get(part).Slot==slot)fallback??=part;
            }
            return fallback;
        }

        public Trait? Conflict(Trait part) => Has(part) ? null : AtSocket(Catalogue.SocketOf(part));

        Genome Copy()
        {
            var copy=new Genome();
            ranks.CopyTo(copy.ranks,0);
            specializations.CopyTo(copy.specializations,0);
            shape.CopyTo(copy.shape,0);
            aspects.CopyTo(copy.aspects,0);
            return copy;
        }

        Genome Measure()
        {
            Growth=Count=PartCount=AspectCount=ModifierCount=0;
            foreach(sbyte value in shape)if(value!=0)ModifierCount++;
            for(int i=0;i<aspects.Length;i++)
                if(aspects[i]>0){AspectCount++; Count++; Growth+=AspectRank((Trait)i)+AspectBranchRank((Trait)i); }
            foreach(byte n in ranks){Growth+=n;if(n>0){Count++;PartCount++;}}
            foreach(byte n in specializations){Growth+=n;if(n>0)Count++;}
            return this;
        }

        // Styles fit any installed parent and exclude only their siblings.
        public Genome With(Branch id,int rank)
        {
            var path=Branches.Get(id);
            if(path==null)return WithLegacyPath(id,rank);
            var parent=path.Parent;
            rank=Mathf.Clamp(rank,0,Catalogue.MaxRank);
            if(!Has(parent) || this[id]==rank)return this;
            var copy=Copy();
            foreach(var option in Branches.For(parent))copy.specializations[(int)option.Id]=0;
            copy.specializations[(int)id]=(byte)rank;
            copy.ReconcileShape(null);
            return copy.Measure();
        }

        public Genome With(Trait part, int rank)
        {
            rank = Mathf.Clamp(rank, 0, Catalogue.MaxRank);
            // Old runtime callers can still apply a saved affinity edit.
            if(Catalogue.Get(part).Slot==Slot.Affinity)
            {
                var skin=Equipped(Slot.Skin)??Trait.Sleek;
                var element=LegacyElement(part);
                if(rank==0 && LegacyRank(part)==0)return this;
                return Equip(skin).WithAspect(skin,element,rank);
            }
            if (this[part] == rank) return this;
            var next=Copy();
            var other=Conflict(part);
            if(other.HasValue){next.ranks[(int)other.Value]=0;next.aspects[(int)other.Value]=0;}
            if(rank==0)next.aspects[(int)part]=0;
            next.ranks[(int)part]=(byte)rank;
            foreach(var option in Branches.All)
                if(!next.Has(option.Parent))next.specializations[(int)option.Id]=0;
            next.ReconcileShape(other??(rank==0?part:(Trait?)null));
            return next.Measure();
        }

        public bool Matches(Genome other)=>Matches(other,false);

        internal bool Matches(Genome other,bool ignoreSurface)
        {
            if(ReferenceEquals(this,other))return true;
            if(other==null || Count!=other.Count || Growth!=other.Growth)return false;
            for(int i=0;i<shape.Length;i++)
            {
                if(shape[i]==other.shape[i])continue;
                if(ignoreSurface && Modifiers.SurfaceOnly((Modifier)i))continue;
                return false;
            }
            for(int i=0;i<ranks.Length;i++)
                if(ranks[i]!=other.ranks[i] || aspects[i]!=other.aspects[i])return false;
            for(int i=0;i<specializations.Length;i++)
                if(specializations[i]!=other.specializations[i])return false;
            return true;
        }

        // A third field distinguishes the local effects format even on a plain
        // creature. Old two-field journals used the final four IDs for auras.
        const string Alphabet="0123456789ABCDEFGHIJKLMNOPQRSTU";
        // The original plant anatomy and its two paths have reserved positions
        // in the journal. Append new paths after those reserved positions.
        public static int SaveIndex(Trait part) =>
            part<Trait.ButtonSnout?(int)part:part==Trait.ButtonSnout?110:(int)part+3;
        // Style slots 68 and 69 were the first plant paths. The former
        // fungal style was the first ID after this gap (ID 68, slot 70).
        const int PlantPathGap=68;
        public static int SaveIndex(Branch path) => (int)path+((int)path<PlantPathGap?0:2);
        public static int SavedParts => Catalogue.Items.Length+3;
        // Keep imported WF1 designs byte-identical when no new sockets are in use.
        static int ReefParts => SaveIndex(Trait.Barbels);
        internal static bool CompleteWidth(int count)=>count==ReefParts || count==SavedParts;
        int PartWidth => Has(Trait.Barbels) || Has(Trait.VeiledFins) || Has(Trait.ForkedTail) ||
            CanFly && AtSocket(Slot.Fins).HasValue ||
            (Has(Trait.Mane) || Has(Trait.FlowMane)) && AtSocket(Slot.Back).HasValue ||
            (Has(Trait.Feelers) || Has(Trait.Tusks)) && (AtSocket(Slot.Crown).HasValue ||
                Has(Trait.Feelers) && Has(Trait.Tusks)) ? SavedParts : ReefParts;
        static int ReefPaths => SaveIndex(Branch.TallStance);
        static int UprightPaths => SaveIndex(Branch.Rorqual);
        static int WhalePaths => SaveIndex(Branch.HatchetCrest);
        static int CrestPaths => SaveIndex(Branch.CrescentWings);
        static int SavedPaths => Branches.SlotCount+2;

        // A retired style can be the only reason for a shape field. Keep
        // its original parent until the entire record has been validated.
        const int RetiredCrestStyle=67;
        const int RetiredWingStyle=73;
        // These styles used to force an element even when their owner
        // carried a different Aspect. Their original IDs are never reused.
        static readonly (int id,Trait part,Aspect element)[] retiredElements={
            (19,Trait.PlumeTail,Aspect.Fire),
            (28,Trait.Ears,Aspect.Bloom),
            (31,Trait.Wings,Aspect.Sun),
            (68,Trait.Plates,Aspect.Bloom),
            (69,Trait.TuftTail,Aspect.Fire),
            (70,Trait.TuftTail,Aspect.Frost),
            (74,Trait.Talons,Aspect.Fire),
            (75,Trait.Hooves,Aspect.Storm)
        };
        static Trait StyleParent(int index)
        {
            var path=Branches.Get((Branch)index);
            if(path!=null)return path.Parent;
            foreach(var entry in retiredElements)
                if(entry.id==index)return entry.part;
            return index switch {
                RetiredCrestStyle=>Trait.CranialBlade,
                RetiredWingStyle=>Trait.MothWings,
                42 or 43=>Trait.Fire,44 or 45=>Trait.Frost,
                _=>throw new ArgumentOutOfRangeException(nameof(index))
            };
        }

        // 'V' is outside the old alphabet. For a branching design, store a
        // pair of digits per eligible installed part, in permanent part order.
        // This leaves room for full shape data inside the WF1 clipboard limit.
        string EncodeEffects(int width)
        {
            if(AspectCount==0)return "";
            // W adds the equipped skin to the packed list. V and the full
            // positional layout keep their original byte-for-byte meaning.
            bool skinEffect=Equipped(Slot.Skin) is Trait skin && AspectRank(skin)>0;
            // This keeps even a fully adjusted creature within the 512-byte envelope.
            if(!skinEffect && width==ReefParts && !Array.Exists(aspects,b=>b>CoreEffects))
            {
                var plain=new char[width];
                Array.Fill(plain,'0');
                for(int i=0;i<aspects.Length;i++)
                    if(aspects[i]!=0)plain[SaveIndex((Trait)i)]=Alphabet[aspects[i]];
                return new string(plain);
            }
            var packed=new System.Text.StringBuilder(skinEffect?"W":"V");
            for(int i=0;i<aspects.Length;i++)
            {
                if(ranks[i]==0 || !(Aspects.WireSupports((Trait)i) ||
                    skinEffect && Catalogue.Get((Trait)i).Slot==Slot.Skin))continue;
                packed.Append(Alphabet[aspects[i]/Alphabet.Length]);
                packed.Append(Alphabet[aspects[i]%Alphabet.Length]);
            }
            return packed.ToString();
        }

        bool ReadEffects(string codes)
        {
            int at=1;
            bool skinEffect=codes[0]=='W';
            bool branched=false;
            for(int i=0;i<aspects.Length;i++)
            {
                if(ranks[i]==0 || !(Aspects.WireSupports((Trait)i) ||
                    skinEffect && Catalogue.Get((Trait)i).Slot==Slot.Skin))continue;
                if(at+2>codes.Length)return false;
                int high=Alphabet.IndexOf(codes[at++]),low=Alphabet.IndexOf(codes[at++]);
                int code=high*Alphabet.Length+low;
                if(high<0 || low<0 || code>CoreEffects+AspectBranches.All.Length*AspectBranches.MaxRank)return false;
                branched|=code>CoreEffects;
                aspects[i]=(byte)code;
            }
            if(skinEffect)return at==codes.Length && Equipped(Slot.Skin) is Trait skin && AspectRank(skin)>0 &&
                !Equipped(Slot.Affinity).HasValue;
            return (branched || PartWidth!=ReefParts) && at==codes.Length;
        }

        // Before the crescent style, Lightning always gave an unstyled
        // membrane a continuous web. An explicit empty style slot lets a
        // new fingered Lightning wing round-trip without inheriting that web.
        bool ImplicitCrescent => AspectBranchOf(Trait.BatWings)==AspectBranch.Lightning &&
            this[Branch.SailWings]==0 && this[Branch.CrescentWings]==0;

        public string Encode()=>Encode(false);

        string Encode(bool legacyMembrane)
        {
            // WF1 imports require a byte-for-byte round trip. Keep the original
            // field width until a design actually uses one of the newer paths.
            int paths=ReefPaths;
            for(int i=specializations.Length-1;i>=(int)Branch.TallStance;i--)
            {
                if(specializations[i]==0)continue;
                paths=i>=(int)Branch.CrescentWings?SavedPaths:i>=(int)Branch.HatchetCrest?CrestPaths:
                    i>=(int)Branch.Rorqual?WhalePaths:UprightPaths;
                break;
            }
            if(!legacyMembrane && ImplicitCrescent)paths=SavedPaths;
            int width=PartWidth;
            int end=width+1+paths;
            // Preserve existing share codes exactly until a dimension is edited.
            string effects=EncodeEffects(width);
            int suffix=end+1+effects.Length;
            bool modern=NeedsShapeField();
            bool extended=!modern && Array.Exists(shape,n=>n!=0);
            var chars=new char[suffix+(extended?1+2*Proportions.Count:0)];
            Array.Fill(chars,'0');
            for(int i=0;i<ranks.Length;i++)
                if(ranks[i]!=0)chars[SaveIndex((Trait)i)]=(char)('0'+ranks[i]);
            chars[width]='~';
            for(int i=0;i<specializations.Length;i++)
                if(specializations[i]!=0)chars[width+1+SaveIndex((Branch)i)]=(char)('0'+specializations[i]);
            chars[end]='~';
            effects.CopyTo(0,chars,end+1,effects.Length);
            if(extended)
            {
                chars[suffix++]='~';
                for(int i=0;i<Proportions.Count;i++)
                {
                    int steps=shape[i];
                    chars[suffix++]=(char)('0'+steps/10);
                    chars[suffix++]=(char)('0'+steps%10);
                }
            }
            return modern?new string(chars)+EncodeShape():new string(chars);
        }

        public static bool TryDecode(string data,out Genome genome)=>TryDecode(data,out genome,false);

        internal static bool TryDecode(string data,out Genome genome,bool requireCanonical)
        {
            genome=new Genome();
            if(string.IsNullOrEmpty(data) || data.Length>512)return false;
            var fields=data.Split('~');
            int length=fields[0].Length;
            if(fields.Length==1)
            {
                if(length!=30 && length!=84 && length!=96 && length!=105 && length!=119 && !CompleteWidth(length))return false;
            }
            else
            {
                if(fields.Length>4)return false;
                // Match complete catalogue generations. Never interpret a
                // truncated path or aspect field as a smaller set of parts.
                bool previous=length==105 && fields.Length==2 && (fields[1].Length==50 || fields[1].Length==65);
                bool beforeReef=length==119 && (fields[1].Length==78 || fields[1].Length==80);
                int paths=fields[1].Length;
                bool current=CompleteWidth(length) && (paths==ReefPaths || paths==UprightPaths || paths==WhalePaths ||
                    paths==CrestPaths || paths==SavedPaths);
                if(fields.Length==4 && !current)return false;
                if(!current && !beforeReef && !previous)return false;
            }
            bool modern=fields.Length==4 && fields[3].StartsWith("M",StringComparison.Ordinal);
            bool legacyAura=fields.Length<3 && length==119;
            int aura=-1, auraRank=0;
            // Read retired parts in their original slots so a duplicate
            // selection, orphaned aspect or illegal path is still rejected.
            Trait ReadPart(int i)=>i switch {
                109=>Trait.FanEars,110=>Trait.ButtonSnout,111=>Trait.Shell,
                112=>Trait.TaperTail,>112=>(Trait)(i-3),_=>(Trait)i
            };
            int blossom=0;
            bool night=false;
            var next=new Genome();
            for(int i=0;i<length;i++)
            {
                int rank=fields[0][i]-'0';
                if(rank<0 || rank>Catalogue.MaxRank)return false;
                if(rank==0)continue;
                if(legacyAura && i>=115)
                {
                    // Former Frost stars and the new Pearl dust share a save
                    // index but different slots. Decode before conflict checks.
                    if(aura>=0)return false;
                    aura=i-115;
                    auraRank=rank;
                    continue;
                }
                var part=ReadPart(i);
                if(next.Has(part) || next.Conflict(part).HasValue)return false;
                next.ranks[(int)part]=(byte)rank;
            }
            if(fields.Length>=2)
            {
                // Include retired siblings in the same exclusivity check as
                // live styles, before projecting any of them into Aspects.
                var styled=new bool[next.ranks.Length];
                for(int i=0;i<fields[1].Length;i++)
                {
                    int rank=fields[1][i]-'0';
                    if(rank<0 || rank>Catalogue.MaxRank)return false;
                    if(rank==0)continue;
                    if(i==PlantPathGap || i==PlantPathGap+1)
                    {
                        if(fields[0][111]!='5' || blossom!=0)return false;
                        blossom=rank;
                        night=i==PlantPathGap+1;
                        continue;
                    }
                    int index=i<PlantPathGap?i:i-2;
                    var parent=StyleParent(index);
                    if(!next.Has(parent) || !modern && fields[0][SaveIndex(parent)]!='5' || styled[(int)parent])return false;
                    styled[(int)parent]=true;
                    next.specializations[index]=(byte)rank;
                }
            }
            if(!modern && fields.Length==4)
            {
                string sizes=fields[3];
                if(sizes.Length!=2*Proportions.Count)return false;
                bool extended=false;
                for(int i=0;i<Proportions.Count;i++)
                {
                    int tens=sizes[2*i]-'0', ones=sizes[2*i+1]-'0';
                    if((uint)tens>9 || (uint)ones>9)return false;
                    int steps=10*tens+ones;
                    if(steps==0)continue;
                    var p=(Proportion)i;
                    if(steps>Proportions.MaxSteps(p) || !next.LegacySize(p))return false;
                    next.shape[i]=(sbyte)steps;
                    extended=true;
                }
                if(!extended)return false;
            }
            if(fields.Length>=3 && fields[2].Length>0 && fields[2][0] is 'V' or 'W')
            {
                if(!CompleteWidth(length) || !next.ReadEffects(fields[2]))return false;
            }
            else if(fields.Length>=3)
            {
                var codes=fields[2];
                if(codes.Length!=0 && codes.Length!=length)return false;
                for(int i=0;i<codes.Length;i++)
                {
                    int code=Alphabet.IndexOf(codes[i]);
                    if(code<0 || code>Aspects.All.Length*Catalogue.MaxRank)return false;
                    if(code==0)continue;
                    var part=ReadPart(i);
                    if(fields[0][i]=='0' || !Aspects.WireSupports(part))return false;
                    next.aspects[(int)part]=(byte)code;
                }
            }
            else if(aura>=0)
            {
                // Keep the rank on a suitable existing part. Do not add anatomy.
                Aspect effect=new[]{Aspect.Sun,Aspect.Storm,Aspect.Moon,Aspect.Frost}[aura];
                Trait? target=next.Equipped(aura==0?Slot.Crown:aura==1?Slot.Back:aura==2?Slot.Tail:Slot.Sides);
                if(!target.HasValue)
                    foreach(var group in Catalogue.Groups)
                    foreach(var part in group)
                        if(!target.HasValue && next.Has(part) && Aspects.Supports(part))target=part;
                if(target.HasValue)next=next.WithAspect(target.Value,effect,auraRank);
            }
            if(modern && !next.ReadShape(fields[3]))return false;
            if(length>=113)
            {
                void RestorePlant(int index,Aspect a,int stage=0)
                {
                    var part=ReadPart(index);
                    if(fields[0][index]!='0' && next.AspectRank(part)==0)
                        next=next.WithAspect(part,a,stage>0?stage:next[part]);
                }
                RestorePlant(109,Aspect.Bloom);
                RestorePlant(111,night?Aspect.Moon:Aspect.Bloom,blossom);
                RestorePlant(112,Aspect.Bloom);

                // The old bud also supplied Mossbell's copper coat. Only
                // restore that pigment for an exact copy of the old recipe.
                if(fields[0][109]=='5' && fields[0][112]=='4' && blossom==5 && !night && !next.Has(Trait.Amber))
                {
                    var copper=next.With(Trait.Amber,3);
                    if(Form.IndexOf(copper)>=0)next=copper;
                }
            }
            // Carry inherited color into older recipes without changing the shape.
            if(fields.Length<3)
            {
                if(next.Has(Trait.Sinuous) && next.Has(Trait.Bands) && next.Has(Trait.Scales))
                    next=next.With(Trait.Verdant,next[Trait.Sinuous]);
                if(next.Has(Trait.Segmented) && next[Branch.MosaicWings]>0)
                {
                    next=next.With(Trait.Melanism,next[Trait.Segmented]).With(Trait.Amber,next[Branch.MosaicWings]);
                    if(!next.Equipped(Slot.Marking).HasValue)next=next.With(Trait.Dusting,next[Branch.MosaicWings]);
                }
            }
            bool legacyMembrane=fields.Length>=3 && fields[1].Length<SavedPaths && next.ImplicitCrescent;
            if(requireCanonical && next.Measure().Encode(legacyMembrane)!=data)return false;
            if(legacyMembrane)next=next.With(Branch.CrescentWings,Catalogue.MaxRank);
            // Validate the original record before retiring effects. A removed
            // effect may be the only branch that required packed encoding.
            for(int i=0;i<next.aspects.Length;i++)
                if(next.aspects[i]!=0 && !Aspects.Supports((Trait)i))next.aspects[i]=0;
            next.specializations[RetiredWingStyle]=0;
            next.specializations[RetiredCrestStyle]=0;
            foreach(var (id,part,element) in retiredElements)
            {
                int stage=next.specializations[id];
                if(stage==0)continue;
                next.specializations[id]=0;
                // Explicit Aspects and their paths always take precedence.
                if(next.AspectOf(part)==Aspect.None)next=next.WithAspect(part,element,stage);
            }
            if(next.Equipped(Slot.Affinity) is Trait old)next.MigrateAffinity(old);
            if(modern)next.MigrateShape();
            genome=next.Measure();
            return true;
        }

        public static Genome Showcase => Form.All[0].Genome;

        // Preserve the original random sequence for hosts with seeded worlds.
        public static Genome Surprise(System.Random random)=>Surprise(random,false);

        public static Genome Surprise(System.Random random,bool varyShape)
        {
            var result = new Genome();
            void Add(Trait trait) => result = result.With(trait, random.Next(1, 6));
            // Keep the original seeded draw between Markings and Traits.
            // Apply it to the skin, including its old style roll below.
            foreach (var group in Catalogue.Groups)
            {
                if(!varyShape && group[0]==Trait.Insulation && random.Next(100)<58)
                    Add(Trait.Fire+random.Next(Aspects.All.Length));
                if(random.Next(100)<58)Add(group[random.Next(group.Length)]);
            }
            if(varyShape && !result.Equipped(Slot.Build).HasValue)
            {
                var bodies=Catalogue.Groups[0];
                result=result.Equip(bodies[random.Next(2,bodies.Length)]);
            }
            if (result.Empty) Add(Trait.Ears);
            foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                {
                    if(!varyShape && part==Trait.Insulation && result.SkinAspect is Aspect.Fire or Aspect.Frost &&
                        result.Equipped(Slot.Skin) is Trait coat && result.AspectRank(coat)==5 && random.Next(3)!=0)
                    {
                        int offset=result.SkinAspect==Aspect.Fire?0:2;
                        result=result.With(Branch.Magma+offset+random.Next(2),random.Next(1,6));
                    }
                    var paths=Branches.For(part);
                    // The tuft lost its entire style menu. In seeded worlds
                    // consume the old style and rank rolls so later parts
                    // still draw from the same position in the sequence.
                    if(!varyShape && part==Trait.TuftTail && paths.Length==0 &&
                        result[part]==Catalogue.MaxRank && random.Next(3)!=0)
                    {
                        random.Next(2);
                        random.Next(1,6);
                    }
                    if(paths.Length>0 && (varyShape?result.Has(part) && random.Next(4)==0:
                        result[part]==Catalogue.MaxRank && random.Next(3)!=0))
                    {
                        // Older seeded worlds rolled only Sail wings.
                        int choices=!varyShape && part==Trait.BatWings?1:paths.Length;
                        result=result.With(paths[random.Next(choices)].Id,random.Next(1,6));
                    }
                }
            // The original seeded generator also rolled on now-retired slots.
            // WithAspect ignores those rolls, keeping later choices in sequence.
            foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                    if(result.Has(part) && (varyShape?Aspects.Supports(part):Aspects.WireSupports(part)) && random.Next(100)<14)
                        result=result.WithAspect(part,Aspects.All[random.Next(Aspects.All.Length)],random.Next(1,6));
            if(!varyShape)return result;
            foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                    if(result.AspectRank(part)==AspectBranches.UnlockRank && random.Next(3)!=0)
                    {
                        var pair=AspectBranches.For(result.AspectOf(part));
                        result=result.WithAspectBranch(part,pair[random.Next(pair.Length)].Id,random.Next(1,AspectBranches.MaxRank+1));
                    }
            // Choose a few legible changes per fitted part. Full extremes
            // remain available to a designer arranging the sockets by hand.
            foreach(var group in Catalogue.Groups)
            foreach(var part in group)
            {
                if(!result.Has(part))continue;
                foreach(var option in Modifiers.For(part))
                {
                    var id=option.Id;
                    if(result.Owner(id)!=part || random.Next(4)!=0)continue;
                    int delta=id switch {
                        Modifier.Segments=>random.Next(1,8),
                        Modifier.BodyLength or Modifier.Wingspan=>random.Next(-3,10),
                        Modifier.IrisHue or Modifier.CoatHue or Modifier.PatternHue=>random.Next(-24,25),
                        Modifier.TailPlane=>random.Next(2)*18-result[id],
                        Modifier.SwimStroke=>0,
                        _ when option.Unit==ModifierUnit.Count=>random.Next(-1,3),
                        _=>random.Next(-4,6)
                    };
                    result=result.With(id,result[id]+delta);
                }
            }
            return result;
        }
    }

    public sealed class Lineage
    {
        readonly List<Genome> steps = new() { new Genome() };
        public int Cursor { get; private set; }
        public bool CanUndo => Cursor > 0;
        public bool CanRedo => Cursor < steps.Count - 1;
        public Genome Current => steps[Cursor];
        public Genome At(int index) => steps[Mathf.Clamp(index,0,Cursor)];

        /// <summary>Before and after each recorded change, undo or redo.
        /// Use before.StepsTo(after) for a stream of individual edits.</summary>
        public event Action<Genome,Genome> Changed;

        void MoveTo(int index)
        {
            var before=Current;
            Cursor=index;
            Changed?.Invoke(before,Current);
        }

        public void Record(Genome next)
        {
            if (next == null || next == Current || next.Matches(Current)) return;
            if (CanRedo) steps.RemoveRange(Cursor + 1, steps.Count - Cursor - 1);
            steps.Add(next);
            MoveTo(Cursor+1);
        }

        /// <summary>Capture the active history in order, including revisions
        /// that cancel each other. Expand bulk edits into their unit steps.
        /// Pass the cursor after fitting a starting design to skip that setup.</summary>
        public IEnumerable<DesignStep> Edits(int from=0)
        {
            if(from<0 || from>Cursor)throw new ArgumentOutOfRangeException(nameof(from));
            return Expand(steps.GetRange(from,Cursor-from+1));
        }

        static IEnumerable<DesignStep> Expand(List<Genome> records)
        {
            for(int i=1;i<records.Count;i++)
                foreach(var edit in records[i-1].StepsTo(records[i]))
                    yield return edit;
        }

        public void Undo() { if (CanUndo) MoveTo(Cursor-1); }
        public void Redo() { if (CanRedo) MoveTo(Cursor+1); }
    }
}
