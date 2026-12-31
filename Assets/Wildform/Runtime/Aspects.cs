using UnityEngine;

namespace Wildform
{
    // These values are also the surface IDs in AspectSurface.hlsl.
    public enum Aspect { None, Fire, Frost, Bloom, Storm, Moon, Sun }

    public static class Aspects
    {
        public static readonly Aspect[] All = {
            Aspect.Fire, Aspect.Frost, Aspect.Bloom, Aspect.Storm, Aspect.Moon, Aspect.Sun
        };
        static readonly Mutation[] effects = {
            null,
            new("Fire", Slot.Free, "Kindle", ActionType.Pulse, "Kindle twisting tongues of fire."),
            new("Frost", Slot.Free, "Rime", ActionType.Guard, "Grow glinting facets of blue ice."),
            new("Bloom", Slot.Free, "Flourish", ActionType.Pulse, "Send sap through branching leaf veins."),
            new("Storm", Slot.Free, "Arc", ActionType.Charge, "Call forth clouds and forked lightning."),
            new("Moon", Slot.Free, "Moonrise", ActionType.Pulse, "Bend the edges into shimmering arcs."),
            new("Sun", Slot.Free, "Sunburst", ActionType.Pulse, "Unfurl fluted rays of burnished gold.")
        };
        public static Mutation Get(Aspect aspect) => effects[(int)aspect];

        // Each line describes the new layer at that step. These are also
        // used by the designer to preview what another increment will add.
        static readonly string[][] stages={
            null,
            new[]{"Kindle an ember","Shed a trail of sparks","Raise licking flames","Split the flames into tongues","Ignite the white-hot core"},
            new[]{"Crystallize the surface","Grow ice needles","Open a crystal fan","Scatter drifting ice chips","Unfurl a veil of frost"},
            new[]{"Trace veins of sap","Sprout a curled shoot","Unfold paired leaves","Open a flower","Release a cloud of pollen"},
            new[]{"Gather a static charge","Call in a storm cloud","Strike a lightning bolt","Fork the bolt","Spin a ring of charged air"},
            new[]{"Dapple the surface with stars","Gather two drifting pearls","Shape a silver crescent","Trace a lunar orbit","Spin a veil of starlight"},
            new[]{"Gild the surface","Spark a point of sunlight","Fan out golden rays","Raise a sun disc","Set a halo ablaze"}
        };
        public static string Stage(Aspect aspect,int rank)=>rank>0?stages[(int)aspect][Mathf.Min(rank,Catalogue.MaxRank)-1]:
            Get(aspect).Description;

        public static bool Supports(Trait part) => Catalogue.Get(part).Slot is
            Slot.Ears or Slot.Mouth or Slot.Crown or Slot.Feet or Slot.Tail or Slot.Sides or Slot.Back or Slot.Skin;

        // WF1 reserves a pair for every fitted part in the original set, even
        // when its effect is zero. This layout must survive changes to Supports.
        internal static bool WireSupports(Trait part) => Catalogue.Get(part).Slot is
            Slot.Build or Slot.Head or Slot.Neck or Slot.Eyes or Slot.Ears or Slot.Mouth or
            Slot.Crown or Slot.Legs or Slot.Feet or Slot.Tail or Slot.Sides or Slot.Back;
    }
}
