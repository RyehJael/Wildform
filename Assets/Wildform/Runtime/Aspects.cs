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
            new("Fire", Slot.Free, Attribute.Power, 3, "Kindle", ActionType.Pulse, "Kindle twisting tongues of fire."),
            new("Frost", Slot.Free, Attribute.Guard, 3, "Rime", ActionType.Guard, "Grow glinting facets of blue ice."),
            new("Bloom", Slot.Free, Attribute.Vitality, 5, "Flourish", ActionType.Pulse, "Send sap through branching leaf veins."),
            new("Storm", Slot.Free, Attribute.Agility, 3, "Arc", ActionType.Charge, "Call forth clouds and forked lightning."),
            new("Moon", Slot.Free, Attribute.Spirit, 3, "Moonrise", ActionType.Pulse, "Bend the edges into shimmering arcs."),
            new("Sun", Slot.Free, Attribute.Power, 3, "Daybreak", ActionType.Pulse, "Unfurl fluted rays of burnished gold.")
        };
        public static Mutation Get(Aspect aspect) => effects[(int)aspect];

        public static bool Supports(Trait part) => Catalogue.Get(part).Slot is
            Slot.Build or Slot.Head or Slot.Neck or Slot.Eyes or Slot.Ears or Slot.Mouth or
            Slot.Crown or Slot.Legs or Slot.Feet or Slot.Tail or Slot.Sides or Slot.Back;
    }
}
