using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Bind every effect to a real point on the finished part. Its skin,
        // fold delta, swimming wave and morph all follow that same vertex.
        // These ranges are deliberately outside physical collision geometry.
        readonly List<(Trait part,int source,int first,int end)> effectRanges=new();

        readonly struct AspectMount
        {
            public readonly Trait Part;
            public readonly Skin Joint;
            public readonly Vector3 Root,Across,Up,Face,Wake;
            public readonly float Size,Seed;
            public AspectMount(Trait part,Skin joint,Vector3 root,float size,int side,float seed,bool trim=false)
            {
                Part=part;
                Size=size;
                Seed=seed;
                Joint=joint;
                var slot=Catalogue.Get(part).Slot;
                float outward=slot switch {
                    Slot.Eyes=>.58f, Slot.Mouth=>.23f,
                    Slot.Head or Slot.Build or Slot.Neck or Slot.Legs or Slot.Feet=>.81f,
                    Slot.Back when trim=>.88f,_=>.14f
                };
                float sweep=slot switch {
                    Slot.Back when trim=>.82f,_=>.06f
                };
                Up=new Vector3(side*outward,1,sweep).normalized;
                float turn=slot switch {
                    Slot.Crown or Slot.Head or Slot.Eyes or Slot.Mouth=>.68f,
                    _=>1.19f
                };
                var normal=new Vector3(side*Sin(turn),.05f,-Cos(turn));
                // Tuck the base into moving surfaces, particularly tips
                // whose shader gives them their own sway in the wind.
                Root=root-size*(slot==Slot.Crown?.101f:.052f)*Up;
                Across=side*Vector3.Cross(normal,Up).normalized;
                Face=side*Vector3.Cross(Up,Across);
                Wake=new Vector3(side*(outward+.11f),.16f,1).normalized;
            }

            public Vector3 At(float x,float y,float z=0)=>Root+Size*(Across*x+Up*y+Face*z);
        }

    }
}
