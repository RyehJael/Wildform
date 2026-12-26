using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each osteoderm keeps its own footprint on the articulated
        // surface. Move the upper rings in meridian space, so that the
        // two outer files still sweep round the flanks on a broad build.
        static PlateSlice RidgeSection(SurfaceArt art,float t,float lane,float beat,float u)
        {
            float core=Clamp01(1.5f-Abs(lane));
            float flank=1-core;
            float bend=Sin(PI*t),q=t*t,cone=1-t,roll=Sqrt(cone);
            float step=1-Ease(.69f,1,t);
            float bud=roll*(1+1.12f*bend);
            float wave=Sin(8*t+u*6+lane);
            float terrace=.65f+.35f*beat;
            float sweep=Sin(PI*u);
            // x and z measure a fraction of file width and row depth.
            // The keels of neighboring files grow in different rhythms.
            var scute=art.Family switch {
                Aspect.Fire=>new PlateSlice((.35f+.51f*wave)*t,
                    (1.38f+1.98f*core+.74f*beat)*t,.76f*q+.47f*t*wave,
                    (.82f+.17f*wave)*cone,cone),
                Aspect.Frost=>new PlateSlice(.76f*t,(1.91f+.68f*flank)*t,-.51f*t,
                    .8f*step,(.84f+.14f*t)*step),
                Aspect.Bloom=>new PlateSlice(1.48f*q,(1.29f+.67f*core)*t+.56f*bend,
                    1.34f*q,.95f*bud,.83f*roll),
                Aspect.Storm=>new PlateSlice(-.34f*bend,1.6f*t+.53f*bend,
                    (2.71f+core)*q,.78f*roll,(1.03f+.3f*bend)*roll),
                Aspect.Moon=>new PlateSlice(-.69f*q,(1.52f+1.23f*core)*t,
                    1.28f*bend-1.09f*q,roll,(.84f+.38f*bend)*roll),
                _=>new PlateSlice(.52f*t,(1.37f+1.21f*sweep)*t,1.84f*(u-.35f)*t,
                    (1-.59f*t)*step,(.76f+.39f*t)*step)
            };
            if(art.Path==AspectBranch.None)return scute;
            var keel=art.Path switch {
                AspectBranch.Phoenix=>new PlateSlice((1.33f+flank)*t,
                    (1.42f+.83f*terrace)*t+.65f*bend,(3.4f+1.66f*core)*q,
                    .82f*bud,.65f*roll),
                AspectBranch.Caldera=>new PlateSlice((.26f+.68f*core)*t,
                    (1.03f+.86f*core+.38f*beat)*t,.38f*t,
                    (.89f+.23f*t)*step,(.87f+.34f*t)*step),
                AspectBranch.Glacier=>new PlateSlice(.14f*t,
                    (1.33f+core*(2.07f+1.63f*terrace))*t,.21f*t,step,(1-.43f*t)*step),
                AspectBranch.Snowfall=>new PlateSlice(.82f*q,(.78f+.36f*sweep)*t+.21f*bend,
                    .69f*q,1.13f*bud,.97f*bud),
                AspectBranch.Orchard=>new PlateSlice((1.1f+.34f*beat)*q,
                    (1.84f+1.49f*terrace)*t,-.6f*q,
                    roll*(.66f+2.8f*q),roll*(.83f+3*q)),
                AspectBranch.Briar=>new PlateSlice(-.83f*bend+1.33f*q,
                    (2.16f+.73f*beat)*t+.69f*bend,-1.78f*q+.35f*bend,
                    cone,cone*(1+.51f*bend)),
                AspectBranch.Tempest=>new PlateSlice(.73f*bend-.13f*t,
                    (1.05f+.86f*core+.18f*beat)*t,.94f*q+.37f*bend,
                    bud*(1+.23f*wave),bud),
                AspectBranch.Lightning=>new PlateSlice((1.24f-.98f*core)*t,
                    (1.93f+1.8f*flank+.69f*beat)*t,
                    1.54f*t+1.05f*(Ease(.24f,.44f,t)-Ease(.44f,.63f,t)),.71f*roll,.68f*roll),
                AspectBranch.Aurora=>new PlateSlice(.34f*t+.73f*wave*t,
                    (1.76f+.94f*wave*core)*t+.41f*bend,(3.11f+.87f*beat)*q,
                    .52f*roll,1.04f*bud),
                AspectBranch.Eclipse=>new PlateSlice(-1.11f*q+.84f*bend,
                    (1.48f+.61f*core)*t+1.67f*bend,1.51f*q-1.06f*bend,
                    .91f*roll,.79f*roll),
                AspectBranch.Daybreak=>new PlateSlice((2.74f-1.15f*core)*t,
                    (.97f+2.44f*sweep)*t,2.07f*(u-.34f)*t,.71f*roll,.78f*roll),
                _=>new PlateSlice(.68f*t,(1.31f+1.03f*terrace)*bend+.38f*t,
                    (3.35f+2.31f*core)*q,.8f*cone,.71f*roll)
            };
            return scute.To(keel,art.At(t));
        }

        void PlatedRidge(SurfaceArt art,Func<float,float,Vector3> at,Func<float,Skin> bind,
            float d,float lane,float half,float spacing,float h,float u,int row)
        {
            const int rings=15,sides=14;
            float phase=5.8f*u+.53f*lane;
            float beat=Cos(2.48f*row+3.14f*Abs(lane));
            float angle=lane*spacing;
            float breadth=spacing*.472f;
            float room=HasSlot(Slot.Sides)?.58f:1;
            float hard=art.Family==Aspect.Frost?1:art.Path==AspectBranch.Caldera?art.Power:0;
            var skin=bind(d);
            int first=mesh.Count;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                float k=art.Grow(t);
                float roll=Sqrt(1-t);
                var shell=new PlateSlice(0,t,.39f*t,roll*(1-.6f*t),roll);
                var s=shell.To(RidgeSection(art,t,lane,beat,u),k);
                // The low rim stays broad, even under a very slender
                // hook. This keeps the shield continuous across files.
                float foot=1-Ease(.09f,.34f,t);
                var radius=Vector2.Lerp(s.Radius,new Vector2(1.03f,1.05f),foot);
                float a=angle+breadth*Sign(lane)*s.Center.x*room*(1-.91f*foot);
                var normal=PlateNormal(at,d,a);
                // Follow nearby joints only at the root. The free edge
                // travels with this tile even when it overhangs the next.
                float rise=.026f*Ease(0,.073f,t)*(1-Ease(.22f,.66f,t));
                float sweep=half*s.Center.z*(1-.91f*foot);
                int strip=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=2*PI*j/sides;
                    float x=Cos(phi),z=-Sin(phi);
                    float edge=1+.086f*hard*Cos(4*phi);
                    float station=d+half*radius.y*z*edge;
                    float az=a+breadth*radius.x*x*edge;
                    float keel=Pow(1-Abs(x),3);
                    float crown=s.Center.y*(.86f+.3f*keel*(1-t));
                    var p=at(station,az)+normal*(h*crown+rise-.022f)+Vector3.forward*sweep;
                    float channel=.19f*keel+.09f*Sin(phi*3+4*t+phase);
                    float v=.14f+.61f*t+channel-.12f*foot;
                    if(art.Path==AspectBranch.Caldera)
                        v+=art.Power*(.35f*Ease(.68f,.93f,t)-.19f);
                    if(art.Path==AspectBranch.Orchard)
                        v+=art.Power*.22f*Ease(.41f,.77f,t);
                    Color color=Mix(Mix(Colors.Ink,Colors.Base,t),art.Paint(v),k);
                    mesh.Point(p,color,t<.29f?bind(Lerp(station,d,Ease(0,.29f,t))):skin,
                        Finish.Satin,x,z,t);
                }
                if(i>0)mesh.Band(strip-sides,sides);
            }
            DetailRange(first,Detail.Back,phase,h*.149f*art.Strength);
        }
    }
}
