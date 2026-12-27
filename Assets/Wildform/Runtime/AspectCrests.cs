using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A tooth or a fork is one closed surface, including the socket.
        // Keep left/right bends mirrored and let the tip taper after carving.
        void AspectQuill(Trait part,Func<float,Vector3> path,Func<float,Skin> skin,
            Vector3 across,float w,float depth,float phase)
        {
            var art=new SurfaceArt(genes,part);
            bool tongue=part==Trait.ForkedTongue;
            float reach=Min(w,(path(1)-path(0)).magnitude*.23f);
            var ivory=Mix(Hex(0xc7b99c),Bone,.79f);
            var baseTint=tongue?Mix(Mouth,Hex(0xff837c),.77f):ivory;
            Vector3 Axis(float t)
            {
                float lift=art.Grow(t)*Ease(0,.39f,t)*reach;
                var bend=MouthRelief(art,t,0).y;
                return path(t)+lift*(Sign(phase)*across*(tongue?.81f:.54f)*bend+
                    (tongue?Vector3.up:Vector3.back)*(.71f*t+.27f*bend));
            }
            Vector2 Width(float t)
            {
                float k=art.Grow(t);
                float root=tongue?Lerp(.51f,1,Ease(0,.32f,t)):1;
                float taper=Pow(1-t,art.Family==Aspect.Bloom?.54f:.73f);
                return new Vector2(w,depth)*(root*taper*(1+.17f*k*Sin(PI*t)));
            }
            float Rib(float t,float a)=>1+art.Grow(t)*MouthRelief(art,t,a).x;
            Color Paint(float t,float a)
            {
                float pigment=MouthRelief(art,t,a).z+.14f*t-.16f*(1-t);
                return MouthPaint(art,baseTint,t,pigment);
            }
            mesh.Tube(Axis,Width,t=>Paint(t,0),skin,Finish.Enamel,32,24,across,0,Paint,Rib);
        }
    }
}
