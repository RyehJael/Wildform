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
        DiscBody, PuffBody, ReefHead, VeilFins, Quills, FanTail
    }

    public enum Slot { Free, Crown, Mouth, Sides, Skin, Marking, Back, Affinity, Build, Eyes, Ears, Legs, Feet, Tail, Head, Neck }
    public enum Attribute { Vitality, Power, Guard, Agility, Spirit }
    public enum MotionSpeed { Idle, Slow, Fast }
    public enum ActionType { Charge, Listen, Bite, Lash, Leap, Guard, Glide, Pulse }

    public sealed class Mutation
    {
        public readonly string Name, Skill, Description;
        public readonly Slot Slot;
        public readonly Attribute Attribute;
        public readonly int Gain;
        public readonly ActionType Action;

        public Mutation(string name, Slot slot, Attribute attribute, int gain, string skill, ActionType action, string description)
        {
            Name = name;
            Slot = slot;
            Attribute = attribute;
            Gain = gain;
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
        public static readonly string[] Pages = { "Body", "Head", "Neck", "Eyes", "Ears", "Mouth", "Crown", "Legs", "Feet", "Tails", "Sides", "Back", "Skin", "Markings", "Affinity", "Traits" };
        // Menu layout is independent of save IDs.
        public static readonly Trait[][] Groups = {
            new[] { Trait.Length, Trait.Bulk, Trait.Lithe, Trait.Upright, Trait.Sinuous, Trait.Streamlined, Trait.Mantled, Trait.Segmented, Trait.DiscBody, Trait.PuffBody },
            new[] { Trait.WedgeHead, Trait.RidgedHead, Trait.DomedHead, Trait.FineHead, Trait.DiamondHead, Trait.BroadHead, Trait.EquineHead, Trait.ReefHead },
            new[] { Trait.TaperNeck, Trait.ArchNeck, Trait.HeavyNeck, Trait.HighNeck, Trait.NarrowNeck, Trait.FlushNeck },
            new[] { Trait.SlitEyes, Trait.KeenEyes, Trait.BeadEyes, Trait.FacetEyes, Trait.MysticEyes, Trait.ManyEyes },
            new[] { Trait.Ears, Trait.RoundEars, Trait.FanEars, Trait.LongEars, Trait.FrilledEars, Trait.TuftEars },
            new[] { Trait.Fangs, Trait.Beak, Trait.Trunk, Trait.Snout, Trait.Maw, Trait.ForkedTongue, Trait.ArmCrown, Trait.Coil, Trait.ButtonSnout },
            new[] { Trait.Horn, Trait.Antlers, Trait.SweptHorns, Trait.PlumeCrest, Trait.Tusks, Trait.Feelers, Trait.CranialBlade },
            new[] { Trait.Striders, Trait.Pillars, Trait.Haunches, Trait.Stilts, Trait.Tentacles, Trait.Crawler, Trait.Filaments },
            new[] { Trait.Paws, Trait.Talons, Trait.Hooves, Trait.WideFeet, Trait.Claws, Trait.WebFeet, Trait.RaptorFeet },
            new[] { Trait.Tail, Trait.SpiritTails, Trait.TaperTail, Trait.CrescentTail, Trait.PlumeTail, Trait.SpadeTail, Trait.SilkenTail, Trait.TuftTail, Trait.FanTail },
            new[] { Trait.Wings, Trait.Fins, Trait.BatWings, Trait.BladeFins, Trait.MothWings, Trait.GillFrills, Trait.MantleFins },
            new[] { Trait.Spines, Trait.Shell, Trait.DorsalFin, Trait.Plates, Trait.Mane, Trait.Sail, Trait.FlowMane, Trait.VeilFins, Trait.Quills },
            new[] { Trait.Fur, Trait.Scales, Trait.Feathers, Trait.Pebbled, Trait.Sleek, Trait.Hide, Trait.Chromatophores, Trait.CrystalSkin },
            new[] { Trait.Stripes, Trait.Spots, Trait.Rosettes, Trait.Bands, Trait.Mask, Trait.Countershade, Trait.Runic, Trait.Dusting },
            new[] { Trait.Fire, Trait.Frost, Trait.Bloom, Trait.Storm, Trait.Moon, Trait.Sun },
            new[] { Trait.Insulation, Trait.Poison, Trait.Nocturnal, Trait.Heatproof, Trait.Regrowth, Trait.Amphibious, Trait.Verdant, Trait.Melanism, Trait.Amber }
        };
        public static int PageOf(Trait part) => Array.FindIndex(Groups,page=>Array.IndexOf(page,part)>=0);
        public static int RowOf(Trait part) => Array.IndexOf(Groups[PageOf(part)],part);
        public static readonly Mutation[] Items = {
            new("Horn", Slot.Crown, Attribute.Power, 4, "Gore", ActionType.Charge, "Lower a straight horn and charge."),
            new("Antlers", Slot.Crown, Attribute.Guard, 4, "Crown rush", ActionType.Charge, "Sweep forward with a branching crown."),
            new("Pointed ears", Slot.Ears, Attribute.Agility, 2, "Keen hearing", ActionType.Listen, "Prick up both ears to sense danger."),
            new("Fangs", Slot.Mouth, Attribute.Power, 3, "Rend", ActionType.Bite, "Sink curved teeth into prey."),
            new("Beak", Slot.Mouth, Attribute.Power, 3, "Peck", ActionType.Bite, "Peck with a straight, pointed beak."),
            new("Trunk", Slot.Mouth, Attribute.Vitality, 8, "Whiplash", ActionType.Lash, "Swing a flexible trunk in a wide arc."),

            new("Thick tail", Slot.Tail, Attribute.Power, 3, "Tail sweep", ActionType.Lash, "Swing a heavy tail to clear space."),
            new("Long body", Slot.Free, Attribute.Agility, 3, "Lunge", ActionType.Charge, "Stretch forward for a longer reach."),
            new("Stout build", Slot.Free, Attribute.Vitality, 12, "Body slam", ActionType.Leap, "Leap up and slam down with extra weight."),
            new("Paws", Slot.Feet, Attribute.Agility, 4, "Pounce", ActionType.Leap, "Spring off quick, padded feet."),
            new("Feather wings", Slot.Sides, Attribute.Agility, 5, "Take flight", ActionType.Glide, "Beat feathered wings to rise into the air."),
            new("Fan fins", Slot.Sides, Attribute.Agility, 4, "Surge", ActionType.Glide, "Fan out bright fins and ride the current."),

            new("Fur", Slot.Skin, Attribute.Vitality, 8, "Fluff up", ActionType.Guard, "Puff up a soft coat to absorb a blow."),
            new("Scales", Slot.Skin, Attribute.Guard, 5, "Ironhide", ActionType.Guard, "Brace behind overlapping scales."),
            new("Spines", Slot.Back, Attribute.Power, 4, "Bristle", ActionType.Guard, "Raise a line of spines in defence."),
            new("Ambush", Slot.Marking, Attribute.Agility, 3, "Ambush", ActionType.Leap, "Hide in tall grass with tapered stripes."),
            new("Camouflage", Slot.Marking, Attribute.Agility, 3, "Stalk", ActionType.Listen, "Dappled spots mimic light through trees."),
            new("Shell", Slot.Back, Attribute.Guard, 7, "Fortify", ActionType.Guard, "Hunker down under a domed shell."),

            new("Fire", Slot.Affinity, Attribute.Spirit, 5, "Ember burst", ActionType.Pulse, "Release a circle of burning embers."),
            new("Frost", Slot.Affinity, Attribute.Spirit, 5, "Rime nova", ActionType.Pulse, "Scatter crystals of glacial ice."),
            new("Bloom", Slot.Affinity, Attribute.Vitality, 10, "Regrowth", ActionType.Pulse, "Send out a wave of healing pollen."),
            new("Storm", Slot.Affinity, Attribute.Power, 5, "Static field", ActionType.Pulse, "Discharge sparks of lightning."),
            new("Moon", Slot.Affinity, Attribute.Spirit, 6, "Moonlight", ActionType.Pulse, "Call forth a halo of starlight."),
            new("Sun", Slot.Affinity, Attribute.Guard, 5, "Solar flare", ActionType.Pulse, "Radiate a flash of golden light."),

            new("Cold resistance", Slot.Free, Attribute.Guard, 4, "Insulate", ActionType.Guard, "Trap warmth under a frost-tipped coat."),
            new("Poisonous", Slot.Free, Attribute.Power, 4, "Toxic skin", ActionType.Pulse, "Warning colors signal toxic skin."),
            new("Nocturnal", Slot.Free, Attribute.Agility, 3, "Night sight", ActionType.Listen, "Blend into the dark with a dusky coat."),
            new("Heat resistance", Slot.Free, Attribute.Guard, 4, "Heat sink", ActionType.Guard, "Copper seams carry heat away."),
            new("Regeneration", Slot.Free, Attribute.Vitality, 9, "Mend", ActionType.Pulse, "Green veins carry healing sap."),
            new("Amphibious", Slot.Free, Attribute.Agility, 3, "Dive", ActionType.Glide, "Breathe underwater with rippled skin."),
            new("Lithe frame", Slot.Build, Attribute.Agility, 4, "Vault", ActionType.Leap, "Tuck the waist and lift the shoulders."),
            new("Raised chest", Slot.Build, Attribute.Power, 3, "Skyward", ActionType.Glide, "Lift the head high on an arched neck."),
            new("Sinuous body", Slot.Build, Attribute.Agility, 5, "Slither", ActionType.Lash, "Wind a slender body into shallow curves."),
            new("Streamlined", Slot.Build, Attribute.Agility, 4, "Torpedo", ActionType.Charge, "Cut through water with a tapered body."),
            new("Slit pupils", Slot.Eyes, Attribute.Agility, 3, "Focus", ActionType.Listen, "Narrow the pupil in bright light."),
            new("Keen eyes", Slot.Eyes, Attribute.Power, 2, "Far sight", ActionType.Listen, "Watch for movement from a distance."),
            new("Beady eyes", Slot.Eyes, Attribute.Guard, 2, "Low profile", ActionType.Listen, "Small glossy eyes sit close to the face."),
            new("Faceted eyes", Slot.Eyes, Attribute.Agility, 3, "Wide field", ActionType.Listen, "Read motion through many tiny lenses."),
            new("Star eyes", Slot.Eyes, Attribute.Spirit, 5, "Star gaze", ActionType.Pulse, "An inner glow shines through each iris."),
            new("Many eyes", Slot.Eyes, Attribute.Spirit, 4, "All seeing", ActionType.Listen, "Extra eyes watch from the brow."),
            new("Round ears", Slot.Ears, Attribute.Guard, 2, "Echo", ActionType.Listen, "Swivel broad, rounded cups toward sound."),
            new("Fan ears", Slot.Ears, Attribute.Vitality, 9, "Cool down", ActionType.Listen, "Fan the air with sweeping folds."),
            new("Long ears", Slot.Ears, Attribute.Agility, 4, "Pinpoint", ActionType.Listen, "Track faint sounds with tall ears."),
            new("Frilled ears", Slot.Ears, Attribute.Spirit, 3, "Resonate", ActionType.Pulse, "Thin ridges pick up distant vibrations."),
            new("Tufted ears", Slot.Ears, Attribute.Agility, 3, "Wind sense", ActionType.Listen, "Read the breeze with fine tufts."),
            new("Tapered muzzle", Slot.Mouth, Attribute.Agility, 3, "Scent trail", ActionType.Listen, "Follow a scent with a narrow nose."),
            new("Sawtooth jaws", Slot.Mouth, Attribute.Power, 5, "Chomp", ActionType.Bite, "Clamp down with rows of sharp teeth."),
            new("Forked tongue", Slot.Mouth, Attribute.Spirit, 3, "Taste air", ActionType.Listen, "Flick a split tongue to sample the air."),
            new("Swept horns", Slot.Crown, Attribute.Power, 5, "Headlong", ActionType.Charge, "Strike with twin backward-curving horns."),
            new("Plume crest", Slot.Crown, Attribute.Spirit, 4, "Flourish", ActionType.Pulse, "Raise a crown of flowing feathers."),
            new("Tusks", Slot.Crown, Attribute.Power, 5, "Upheaval", ActionType.Charge, "Lift with a sturdy pair of tusks."),
            new("Feelers", Slot.Crown, Attribute.Spirit, 3, "Detect", ActionType.Listen, "Explore with delicate antennae."),
            new("Slender legs", Slot.Legs, Attribute.Agility, 4, "Sprint", ActionType.Charge, "Take longer strides on four light legs."),
            new("Pillar legs", Slot.Legs, Attribute.Vitality, 12, "Stomp", ActionType.Guard, "Plant four stout legs for stability."),
            new("Spring legs", Slot.Legs, Attribute.Power, 4, "Bound", ActionType.Leap, "Gather power in strong hind legs."),
            new("Stilt legs", Slot.Legs, Attribute.Agility, 4, "High step", ActionType.Leap, "Balance on two long legs."),
            new("Tentacles", Slot.Legs, Attribute.Spirit, 4, "Coil", ActionType.Lash, "Ripple flexible limbs in sequence."),
            new("Jointed legs", Slot.Legs, Attribute.Guard, 3, "Scuttle", ActionType.Charge, "Scuttle on alternating sets of legs."),
            new("Talons", Slot.Feet, Attribute.Power, 4, "Seize", ActionType.Bite, "Hook prey with long curved toes."),
            new("Hooves", Slot.Feet, Attribute.Guard, 3, "Trample", ActionType.Charge, "Drive forward on hard hoof tips."),
            new("Broad pads", Slot.Feet, Attribute.Vitality, 8, "Anchor", ActionType.Guard, "Spread weight across a wide sole."),
            new("Raking claws", Slot.Feet, Attribute.Power, 4, "Rake", ActionType.Leap, "Pounce with sharp, splayed claws."),
            new("Webbed feet", Slot.Feet, Attribute.Agility, 4, "Paddle", ActionType.Glide, "Push off with a fan of webbed toes."),
            new("Spirit tails", Slot.Tail, Attribute.Spirit, 6, "Spirit fan", ActionType.Lash, "Unfurl up to nine flowing tails."),
            new("Tapered tail", Slot.Tail, Attribute.Agility, 4, "Constrict", ActionType.Lash, "Sweep a long tail to a fine point."),
            new("Crescent tail", Slot.Tail, Attribute.Power, 4, "Propel", ActionType.Lash, "Thrust with a vertical, forked fin."),
            new("Train of plumes", Slot.Tail, Attribute.Spirit, 5, "Sun trail", ActionType.Lash, "Trail a train of bright curling feathers."),
            new("Spade tail", Slot.Tail, Attribute.Power, 4, "Tail strike", ActionType.Lash, "Swing a long tail with a bladed tip."),
            new("Membrane wings", Slot.Sides, Attribute.Power, 4, "Downbeat", ActionType.Glide, "Stretch wing membranes over long ribs."),
            new("Blade fins", Slot.Sides, Attribute.Agility, 4, "Bank", ActionType.Glide, "Turn with a pair of swept fins."),
            new("Veined wings", Slot.Sides, Attribute.Spirit, 5, "Flutter", ActionType.Glide, "Beat wide wings with delicate veins."),
            new("Gill frills", Slot.Sides, Attribute.Vitality, 8, "Filter", ActionType.Glide, "Draw water over soft branching frills."),
            new("Dorsal fin", Slot.Back, Attribute.Agility, 4, "Stabilize", ActionType.Glide, "Steer with a high triangular fin."),
            new("Ridge plates", Slot.Back, Attribute.Guard, 5, "Brace", ActionType.Guard, "Lock raised plates over the spine."),
            new("Mane", Slot.Back, Attribute.Vitality, 9, "Flare", ActionType.Guard, "Grow a ruff from nape to chin."),
            new("Dorsal sail", Slot.Back, Attribute.Spirit, 4, "Catch wind", ActionType.Glide, "Spread a ribbed sail along the back."),
            new("Feathers", Slot.Skin, Attribute.Agility, 3, "Preen", ActionType.Glide, "Layer fine feathers across the body."),
            new("Pebbled skin", Slot.Skin, Attribute.Guard, 5, "Stone skin", ActionType.Guard, "Small rounded bumps harden the skin."),
            new("Sleek skin", Slot.Skin, Attribute.Agility, 4, "Slipstream", ActionType.Glide, "Water slides off a smooth glossy coat."),
            new("Thick hide", Slot.Skin, Attribute.Vitality, 11, "Endure", ActionType.Guard, "Deep folds cushion the skin."),
            new("Rosettes", Slot.Marking, Attribute.Agility, 3, "Dapple", ActionType.Listen, "Broken rings blend into undergrowth."),
            new("Crossbands", Slot.Marking, Attribute.Guard, 3, "Break outline", ActionType.Guard, "Bold bands interrupt the silhouette."),
            new("Face mask", Slot.Marking, Attribute.Spirit, 4, "Glamour", ActionType.Pulse, "Dark markings frame the eyes."),
            new("Countershading", Slot.Marking, Attribute.Agility, 3, "Conceal", ActionType.Glide, "Blend a dark back into a pale belly."),
            new("Wedge head", Slot.Head, Attribute.Agility, 3, "Track", ActionType.Listen, "Narrow the face toward a keen nose."),
            new("Ridged head", Slot.Head, Attribute.Power, 4, "Head strike", ActionType.Charge, "Build up a hard brow and long jaws."),
            new("Domed head", Slot.Head, Attribute.Vitality, 10, "Headbutt", ActionType.Charge, "Raise a deep, rounded forehead."),
            new("Petite head", Slot.Head, Attribute.Agility, 4, "Quick turn", ActionType.Listen, "Draw the skull into a compact oval."),
            new("Diamond head", Slot.Head, Attribute.Power, 4, "Snap", ActionType.Bite, "Flare the temples behind a flat snout."),
            new("Blunt head", Slot.Head, Attribute.Guard, 4, "Broad bite", ActionType.Bite, "Widen a low, blunt snout."),
            new("Tapered neck", Slot.Neck, Attribute.Agility, 4, "Alert", ActionType.Listen, "Lift the head on a narrowing neck."),
            new("Arched neck", Slot.Neck, Attribute.Power, 4, "Rear up", ActionType.Charge, "Bend a strong neck into a high arch."),
            new("Thick neck", Slot.Neck, Attribute.Guard, 5, "Brace", ActionType.Guard, "Brace the skull with a muscular neck."),
            new("Tall neck", Slot.Neck, Attribute.Spirit, 5, "Lookout", ActionType.Listen, "Raise the head on a graceful curve."),
            new("Slender neck", Slot.Neck, Attribute.Agility, 4, "Dart", ActionType.Bite, "Draw out a flexible, narrow throat."),
            new("Flush neck", Slot.Neck, Attribute.Vitality, 8, "Surge", ActionType.Charge, "Blend a deep throat into the shoulders."),
            new("Equine head", Slot.Head, Attribute.Vitality, 8, "Endurance", ActionType.Charge, "Lengthen the face along a sloping bridge."),
            new("Flowing mane", Slot.Back, Attribute.Spirit, 4, "Silver wind", ActionType.Listen, "Drape long locks down the neck."),
            new("Silken tail", Slot.Tail, Attribute.Spirit, 4, "Silk sweep", ActionType.Lash, "Trail flowing hair from a raised dock."),
            new("Tufted tail", Slot.Tail, Attribute.Agility, 4, "Balance", ActionType.Lash, "Curl a tufted tip above the haunches."),
            new("Talons & paws", Slot.Feet, Attribute.Power, 5, "Grapple", ActionType.Leap, "Grip with foreclaws and push off on paws."),
            new("Mantle", Slot.Build, Attribute.Vitality, 9, "Jet pulse", ActionType.Glide, "Grow a tapered muscular mantle."),
            new("Grasping arms", Slot.Mouth, Attribute.Power, 4, "Snare", ActionType.Lash, "Grow arms around the beak, two per rank."),
            new("Mantle fins", Slot.Sides, Attribute.Agility, 4, "Steer", ActionType.Glide, "Undulate a pair of broad rear fins."),
            new("Color cells", Slot.Skin, Attribute.Spirit, 4, "Flush", ActionType.Pulse, "Mottle the skin with shifting pigment."),
            new("Segmented body", Slot.Build, Attribute.Guard, 4, "Flex", ActionType.Guard, "Narrow the waist and ring the abdomen."),
            new("Thread legs", Slot.Legs, Attribute.Agility, 4, "Tripod step", ActionType.Leap, "Walk on three pairs of slender limbs."),
            new("Coiled tongue", Slot.Mouth, Attribute.Spirit, 4, "Sip", ActionType.Bite, "Unroll a spiral tube to draw nectar."),
            new("Blade crest", Slot.Crown, Attribute.Power, 4, "Headwind", ActionType.Charge, "Sweep a single bony crest backward."),
            new("Button muzzle", Slot.Mouth, Attribute.Agility, 3, "Sniff", ActionType.Listen, "Grow soft cheeks and a button nose."),
            new("Runic bands", Slot.Marking, Attribute.Spirit, 5, "Invoke", ActionType.Pulse, "Light bands of sigils across the skin."),
            new("Geode hide", Slot.Skin, Attribute.Guard, 5, "Refraction", ActionType.Guard, "Grow a faceted coat with shining seams."),
            new("Leaf camouflage", Slot.Free, Attribute.Guard, 3, "Conceal", ActionType.Guard, "Blend green tones with golden eyes."),
            new("Melanism", Slot.Free, Attribute.Guard, 3, "Shadow", ActionType.Guard, "Deepen coat and edges to charcoal."),
            new("Amber pigment", Slot.Free, Attribute.Spirit, 3, "Signal", ActionType.Pulse, "Warm the coat and wing panels."),
            new("Pearl dust", Slot.Marking, Attribute.Agility, 3, "Glimmer", ActionType.Pulse, "Stipple the coat and spot wing edges."),
            new("Disc body", Slot.Build, Attribute.Agility, 4, "Slipstream", ActionType.Glide, "Grow taller and thinner between the fins."),
            new("Puffer body", Slot.Build, Attribute.Guard, 6, "Inflate", ActionType.Guard, "Round out the belly into a protective ball."),
            new("Reef head", Slot.Head, Attribute.Spirit, 4, "Gulp", ActionType.Bite, "Grow gill covers and a small puckered mouth."),
            new("Veil fins", Slot.Back, Attribute.Agility, 5, "Drift", ActionType.Glide, "Trail paired sails and long ventral threads."),
            new("Puffer spines", Slot.Back, Attribute.Guard, 5, "Prickle", ActionType.Guard, "Raise rows of spines around the flanks."),
            new("Fan tail", Slot.Tail, Attribute.Agility, 4, "Scull", ActionType.Lash, "Spread a rounded fan of flexible rays.")
        };
        public static Mutation Get(Trait trait) => Items[(int)trait];
    }

    // A phenotype is a pure function of this snapshot, independent of upgrade order.
    public sealed class Genome
    {
        readonly byte[] ranks = new byte[Catalogue.Items.Length];
        readonly byte[] specializations=new byte[Branches.All.Length];
        // One compact record per anatomical upgrade. Rank zero means no aspect.
        readonly byte[] aspects=new byte[Catalogue.Items.Length];
        public int AspectCount { get; private set; }
        public Aspect AspectOf(Trait part)
        {
            int code=aspects[(int)part];
            return code==0?Aspect.None:(Aspect)(1+(code-1)/Catalogue.MaxRank);
        }

        public int AspectRank(Trait part) => aspects[(int)part]==0?0:1+(aspects[(int)part]-1)%Catalogue.MaxRank;

        public Genome WithAspect(Trait part,Aspect aspect,int rank)
        {
            if(!Has(part) || !Aspects.Supports(part) || (uint)aspect>(uint)Aspects.All.Length)return this;
            rank=Mathf.Clamp(rank,0,Catalogue.MaxRank);
            byte code=(byte)(rank==0 || aspect==Aspect.None?0:((int)aspect-1)*Catalogue.MaxRank+rank);
            if(aspects[(int)part]==code)return this;
            var next=Copy();
            next.aspects[(int)part]=code;
            return next.Measure();
        }

        public int this[Branch branch]=>specializations[(int)branch];
        public BranchInfo Path(Trait part)
        {
            if(this[part]==Catalogue.MaxRank)
                foreach(var option in Branches.For(part))
                    if(this[option.Id]>0)return option;
            return null;
        }

        public bool SameAspect(Genome other,Trait part) => aspects[(int)part]==other.aspects[(int)part];

        public bool SamePart(Genome other,Trait part)
        {
            if(this[part]!=other[part] || aspects[(int)part]!=other.aspects[(int)part])return false;
            foreach(var option in Branches.For(part))
                if(this[option.Id]!=other[option.Id])return false;
            return true;
        }

        public Mutation Ability(Trait parent) => Path(parent)?.Upgrade ?? Catalogue.Get(parent);
        public int this[Trait part] => ranks[(int)part];
        public float Level(Trait part) => this[part] / (float)Catalogue.MaxRank;
        public bool Has(Trait part) => this[part] != 0;
        public int Growth { get; private set; }
        public int Count { get; private set; }
        public bool Empty => Growth == 0;
        public bool CanFly => Has(Trait.Wings) || Has(Trait.BatWings) || Has(Trait.MothWings);
        public bool Swims => !Has(Trait.Sinuous) &&
            (Has(Trait.Mantled) || Has(Trait.Streamlined) || Has(Trait.Fins) || Has(Trait.BladeFins) ||
                Has(Trait.MantleFins) || Has(Trait.CrescentTail) || Has(Trait.DiscBody) ||
                Has(Trait.PuffBody) || Has(Trait.VeilFins) || Has(Trait.FanTail)) &&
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
            if(Has(Trait.Sinuous))return fast?"Dash":"Slither";
            if(Has(Trait.Mantled))return fast?"Jet":"Swim";
            if(Swims)return fast?"Burst":"Swim";
            return fast?"Dash":"Crawl";
        }

        public Trait? Equipped(Slot slot)
        {
            if (slot == Slot.Free) return null;
            for (int i = 0; i < ranks.Length; i++)
                if (ranks[i] > 0 && Catalogue.Items[i].Slot == slot) return (Trait)i;
            return null;
        }

        public Trait? Conflict(Trait part) => Has(part) ? null : Equipped(Catalogue.Get(part).Slot);

        public int Stat(Attribute attribute)
        {
            int value = attribute == Attribute.Vitality ? 50 : 5;
            for (int i = 0; i < ranks.Length; i++)
                if (Catalogue.Items[i].Attribute == attribute)
                    value += Catalogue.Items[i].Gain * ranks[i];
            foreach(var option in Branches.All)
                if(option.Upgrade.Attribute==attribute)value+=this[option.Id]*option.Upgrade.Gain;
            if(AspectCount>0)
                for(int i=0;i<aspects.Length;i++)
                {
                    if(aspects[i]==0)continue;
                    var effect=Aspects.Get(AspectOf((Trait)i));
                    if(effect.Attribute==attribute)value+=effect.Gain*AspectRank((Trait)i);
                }
            return value;
        }

        Genome Copy()
        {
            var copy=new Genome();
            ranks.CopyTo(copy.ranks,0);
            specializations.CopyTo(copy.specializations,0);
            aspects.CopyTo(copy.aspects,0);
            return copy;
        }

        Genome Measure()
        {
            Growth=Count=AspectCount=0;
            for(int i=0;i<aspects.Length;i++)
                if(aspects[i]>0){AspectCount++; Count++; Growth+=AspectRank((Trait)i); }
            foreach(byte n in ranks){Growth+=n;if(n>0)Count++;}
            foreach(byte n in specializations){Growth+=n;if(n>0)Count++;}
            return this;
        }

        // A path is only legal on its maxed parent. Siblings exclude each
        // other independently of all the other slots on the creature.
        public Genome With(Branch id,int rank)
        {
            var parent=Branches.Get(id).Parent;
            rank=Mathf.Clamp(rank,0,Catalogue.MaxRank);
            if(this[parent]!=Catalogue.MaxRank || this[id]==rank)return this;
            var copy=Copy();
            foreach(var option in Branches.For(parent))copy.specializations[(int)option.Id]=0;
            copy.specializations[(int)id]=(byte)rank;
            return copy.Measure();
        }

        public Genome With(Trait part, int rank)
        {
            rank = Mathf.Clamp(rank, 0, Catalogue.MaxRank);
            if (this[part] == rank) return this;
            var next=Copy();
            var other=Conflict(part);
            if(other.HasValue){next.ranks[(int)other.Value]=0;next.aspects[(int)other.Value]=0;}
            if(rank==0)next.aspects[(int)part]=0;
            next.ranks[(int)part]=(byte)rank;
            foreach(var option in Branches.All)
                if(next[option.Parent]!=Catalogue.MaxRank)next.specializations[(int)option.Id]=0;
            return next.Measure();
        }

        public bool Matches(Genome other)
        {
            if(ReferenceEquals(this,other))return true;
            if(other==null || Count!=other.Count || Growth!=other.Growth)return false;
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
        public static int SaveIndex(Branch path) => (int)path+(path<Branch.FungalPlates?0:2);
        public static int SavedParts => Catalogue.Items.Length+3;
        static int SavedPaths => Branches.All.Length+2;

        public string Encode()
        {
            int end=SavedParts+1+SavedPaths;
            var chars=new char[end+1+(AspectCount==0?0:SavedParts)];
            Array.Fill(chars,'0');
            for(int i=0;i<ranks.Length;i++)chars[SaveIndex((Trait)i)]=(char)('0'+ranks[i]);
            chars[SavedParts]='~';
            for(int i=0;i<specializations.Length;i++)chars[SavedParts+1+SaveIndex((Branch)i)]=(char)('0'+specializations[i]);
            chars[end]='~';
            if(AspectCount>0)for(int i=0;i<aspects.Length;i++)chars[end+1+SaveIndex((Trait)i)]=Alphabet[aspects[i]];
            return new string(chars);
        }

        public static bool TryDecode(string data, out Genome genome)
        {
            genome=new Genome();
            if(string.IsNullOrEmpty(data))return false;
            var fields=data.Split('~');
            int length=fields[0].Length;
            if(fields.Length==1)
            {
                if(length!=30 && length!=84 && length!=96 && length!=105 && length!=119 && length!=SavedParts)return false;
            }
            else
            {
                if(fields.Length>3)return false;
                // Match complete catalogue generations. Never interpret a
                // truncated path or aspect field as a smaller set of parts.
                bool previous=length==105 && fields.Length==2 && (fields[1].Length==50 || fields[1].Length==65);
                bool beforeReef=length==119 && (fields[1].Length==78 || fields[1].Length==80);
                bool current=length==SavedParts && fields[1].Length==SavedPaths;
                if(!current && !beforeReef && !previous)return false;
            }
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
                for(int i=0;i<fields[1].Length;i++)
                {
                    int rank=fields[1][i]-'0';
                    if(rank<0 || rank>Catalogue.MaxRank)return false;
                    if(rank==0)continue;
                    if(i==68 || i==69)
                    {
                        if(fields[0][111]!='5' || blossom!=0)return false;
                        blossom=rank;
                        night=i==69;
                        continue;
                    }
                    int index=i<68?i:i-2;
                    var parent=Branches.All[index].Parent;
                    if(fields[0][SaveIndex(parent)]!='5' || next.Path(parent)!=null)return false;
                    next.specializations[index]=(byte)rank;
                }
            }
            if(fields.Length==3)
            {
                var codes=fields[2];
                if(codes.Length!=0 && codes.Length!=length)return false;
                for(int i=0;i<codes.Length;i++)
                {
                    int code=Alphabet.IndexOf(codes[i]);
                    if(code<0 || code>Aspects.All.Length*Catalogue.MaxRank)return false;
                    if(code==0)continue;
                    var part=ReadPart(i);
                    if(fields[0][i]=='0' || !Aspects.Supports(part))return false;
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
            genome=next.Measure();
            return true;
        }

        public static Genome Showcase => Form.All[0].Genome;

        public static Genome Surprise(System.Random random)
        {
            var result = new Genome();
            void Add(Trait trait) => result = result.With(trait, random.Next(1, 6));
            foreach (var group in Catalogue.Groups)
                if (random.Next(100)<58) Add(group[random.Next(group.Length)]);
            if (result.Empty) Add(Trait.Ears);
            foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                {
                    var paths=Branches.For(part);
                    if(paths.Length>0 && result[part]==Catalogue.MaxRank && random.Next(3)!=0)
                        result=result.With(paths[random.Next(paths.Length)].Id,random.Next(1,6));
                }
            foreach(var group in Catalogue.Groups)
                foreach(var part in group)
                    if(result.Has(part) && Aspects.Supports(part) && random.Next(100)<14)
                        result=result.WithAspect(part,Aspects.All[random.Next(Aspects.All.Length)],random.Next(1,6));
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

        public void Record(Genome next)
        {
            if (next == null || next == Current || next.Matches(Current)) return;
            if (CanRedo) steps.RemoveRange(Cursor + 1, steps.Count - Cursor - 1);
            steps.Add(next);
            Cursor++;
        }

        public void Undo() { if (CanUndo) Cursor--; }
        public void Redo() { if (CanRedo) Cursor++; }
    }
}
