using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // In plate space the three coordinates are cant, rise and sweep
        // in units of the native blade height. Each cross section retains
        // the fitted thickness and fore-aft spacing of its parent.
        readonly struct PlateSlice
        {
            public readonly Vector3 Center;
            public readonly Vector2 Radius;
            public PlateSlice(float x,float y,float z,float width,float depth)
            {
                Center=new Vector3(x,y,z);
                Radius=new Vector2(width,depth);
            }
            PlateSlice(Vector3 center,Vector2 radius){ Center=center; Radius=radius; }
            public PlateSlice To(PlateSlice next,float k)=>new(Vector3.Lerp(Center,next.Center,k),
                Vector2.Lerp(Radius,next.Radius,k));
        }

        // The short, thick shields pivot out in opposed rows. A broad
        // shoulder lets the mature scale unroll into a leaf, crest or hook.
        static PlateSlice ShieldSection(SurfaceArt art,float t,float u,float beat)
        {
            float bend=Sin(PI*t),q=t*t,cone=1-t,roll=Sqrt(cone);
            float bud=roll*(.68f+1.17f*bend);
            float rim=1-Ease(.78f,1,t);
            float wave=Sin(7*t+u*4);
            float rise=Sin(PI*u);
            var scale=art.Family switch {
                Aspect.Fire=>new PlateSlice(.29f*t+.14f*bend*wave,(1.49f+.28f*beat)*t,
                    .27f*t+.15f*t*wave,cone*(1.24f+.34f*wave),cone*(.61f+.19f*wave)),
                Aspect.Frost=>new PlateSlice(.52f*t,1.21f*t,-.21f*t,
                    (.79f+.34f*t)*rim,(.48f+.33f*t)*rim),
                Aspect.Bloom=>new PlateSlice(.84f*q+.13f*bend,1.09f*t+.28f*bend,
                    .52f*q,.41f*bud,.84f*bud),
                Aspect.Storm=>new PlateSlice(.13f*t-.21f*bend,1.04f*t+.27f*bend,
                    .93f*q+.32f*t,roll*(1.19f-.62f*t),.72f*roll),
                Aspect.Moon=>new PlateSlice(.41f*bend-.02f*t,(1.47f-.24f*rise)*t,
                    .5f*bend-.29f*q,.76f*roll,.59f*roll),
                _=>new PlateSlice(.31f*t,1.31f*t,(u-.36f)*t,
                    (1.04f-.42f*t)*rim,(.42f+.65f*t)*rim)
            };
            if(art.Path==AspectBranch.None)return scale;
            float leaf=roll*(.61f+2.22f*q);
            var crown=art.Path switch {
                AspectBranch.Phoenix=>new PlateSlice(.88f*t,.91f*t+.48f*bend,
                    1.03f*q,.39f*bud,.69f*bud),
                AspectBranch.Caldera=>new PlateSlice(.21f*t,(.83f+.23f*beat)*t,.17f*q,
                    (.84f+.48f*t)*rim,(.52f+.2f*t)*rim),
                AspectBranch.Glacier=>new PlateSlice(.12f*t,(1.84f+.52f*beat)*t,.13f*t,
                    (1.07f-.46f*t)*rim,(.57f-.24f*t)*rim),
                AspectBranch.Snowfall=>new PlateSlice(.63f*q,.67f*t+.33f*bend,
                    .31f*q,1.31f*bud,.85f*bud),
                AspectBranch.Orchard=>new PlateSlice(.78f*q,1.42f*t,.12f*t,
                    .74f*leaf,1.12f*leaf),
                AspectBranch.Briar=>new PlateSlice(-.26f*bend+.61f*q,1.61f*t,
                    .14f*t+.27f*Sin(PI*1.7f*t),1.23f*cone,.56f*cone),
                AspectBranch.Tempest=>new PlateSlice(.16f*t+.34f*bend,.91f*t,
                    .53f*q+.15f*bend,1.05f*bud,(.77f+.13f*wave)*bud),
                AspectBranch.Lightning=>new PlateSlice(.59f*t-.23f*bend,(1.54f+.53f*beat)*t,
                    .31f*t+.42f*(Ease(.28f,.45f,t)-Ease(.45f,.59f,t)),.62f*roll,.37f*roll),
                AspectBranch.Aurora=>new PlateSlice(.26f*t+.31f*t*wave,(1.1f+.48f*rise)*t+.23f*bend,
                    1.37f*q,.29f*bud,.97f*bud),
                AspectBranch.Eclipse=>new PlateSlice(.71f*t,.79f*t+.79f*bend,
                    .87f*q-.21f*bend,.81f*roll,.52f*roll),
                AspectBranch.Daybreak=>new PlateSlice(.97f*t,(.91f+.89f*rise)*t,-.23f*t,
                    .47f*roll,.44f*roll),
                _=>new PlateSlice(.16f*t,.54f*t+.67f*bend,1.5f*q,
                    1.07f*cone,(.63f-.19f*t)*roll)
            };
            return scale.To(crown,art.At(t));
        }

        // Tall stegosaur plates: articulate the leading and trailing
        // shoulders independently from the alternating lateral display.
        static PlateSlice KiteSection(SurfaceArt art,float t,float u,float beat)
        {
            float bend=Sin(PI*t),q=t*t,cone=1-t,roll=Sqrt(cone);
            float wave=Sin(8*t-5*u);
            float peak=1-Ease(.7f,1,t);
            float vane=roll*(.48f+1.11f*bend);
            float edge=1-Abs(t*2-1);
            float fan=(u-.43f)*t;
            var blade=art.Family switch {
                Aspect.Fire=>new PlateSlice(.21f*t+.09f*t*wave,(1.06f+.23f*beat)*t,
                    .38f*q+.13f*t*wave,(1+.32f*wave)*roll,(.47f+.89f*edge)*roll),
                Aspect.Frost=>new PlateSlice(.32f*t,(.98f+.14f*beat)*t,-.15f*t,
                    (.7f+.43f*t)*peak,(.42f+.41f*t)*peak),
                Aspect.Bloom=>new PlateSlice(.46f*q,.79f*t+.27f*bend,.46f*q-.09f*bend,
                    .66f*vane,vane*(1.18f+.13f*wave)),
                Aspect.Storm=>new PlateSlice(.18f*t+.21f*bend,.86f*t,
                    .83f*q+.13f*bend,.97f*roll,(.71f+.41f*bend)*roll),
                Aspect.Moon=>new PlateSlice(-.04f*t+.32f*bend,1.15f*t,
                    .39f*bend-.31f*t,.72f*roll,(.49f+.57f*bend)*roll),
                _=>new PlateSlice(.14f*t,(.81f+.39f*Sin(PI*u))*t,.99f*fan,
                    (.82f-.4f*t)*peak,(.4f+.74f*t)*peak)
            };
            if(art.Path==AspectBranch.None)return blade;
            var crest=art.Path switch {
                AspectBranch.Phoenix=>new PlateSlice(.52f*t,.98f*t+.24f*bend,.78f*q,
                    .63f*vane,(.55f+.47f*edge)*roll),
                AspectBranch.Caldera=>new PlateSlice(.15f*t,(.66f+.18f*beat)*t,.19f*t,
                    (1.23f+.65f*t)*peak,(.64f+.55f*t)*peak),
                AspectBranch.Glacier=>new PlateSlice(.07f*t,(1.36f+.39f*beat)*t,.11f*t,
                    1.28f*peak,(.63f-.31f*t)*peak),
                AspectBranch.Snowfall=>new PlateSlice(.41f*q,.62f*t-.08f*q,.1f*bend,
                    1.67f*vane,(.57f+1.38f*t)*roll),
                AspectBranch.Orchard=>new PlateSlice(.49f*q,.89f*t,.11f*t,
                    .98f*roll,(.43f+2.5f*q)*roll),
                AspectBranch.Briar=>new PlateSlice(.15f*t+.19f*bend,1.22f*t-.15f*q,
                    .42f*q-.23f*bend,1.29f*cone,(.67f+.67f*edge)*cone),
                AspectBranch.Tempest=>new PlateSlice(.2f*t+.13f*t*wave,.74f*t+.13f*bend,
                    .48f*q,(1.51f+.45f*wave)*vane,1.14f*vane),
                AspectBranch.Lightning=>new PlateSlice(.37f*t,(1.13f+.33f*beat)*t,
                    .47f*t+.29f*(Ease(.22f,.39f,t)-Ease(.4f,.54f,t)),
                    .82f*roll,(.45f+.21f*edge)*roll),
                AspectBranch.Aurora=>new PlateSlice(.29f*t+.26f*t*wave,.77f*t+.39f*bend,
                    1.19f*q,.45f*vane,1.49f*vane),
                AspectBranch.Eclipse=>new PlateSlice(.46f*t,.69f*t+.56f*bend,
                    .63f*q-.32f*bend,.92f*roll,(.74f+.3f*bend)*roll),
                AspectBranch.Daybreak=>new PlateSlice(.71f*t,1.21f*t,.43f*fan,
                    .58f*roll,(.44f+.47f*edge)*roll),
                _=>new PlateSlice(.19f*t,.27f*t+.65f*bend,1.06f*q,
                    (1.11f-.51f*t)*roll,(.68f+.62f*edge)*roll)
            };
            return blade.To(crest,art.At(t));
        }

        // The edge, veins and split tips are all sampled in the same
        // local coordinates as the parent. A branch starts inside the
        // blade, and inherits its bend phase at the attachment point.
        void DisplayPlate(SurfaceArt art,Vector3 seat,Skin skin,int side,int row,float u,
            float h,float width,float half,float age,bool kite)
        {
            int first=mesh.Count;
            float phase=6*u+.38f*side;
            float beat=Sin(row*2.4f+.6f);
            float light=art.Power;
            bool narrow=HasSlot(Slot.Sides);
            float root=kite?.062f:.055f;
            float space=(narrow?.55f:1)*Min(h,.75f);
            float stroke=h*(kite?.053f:.087f)*art.Strength;
            PlateSlice Slice(float t)
            {
                float roll=Pow(1-t*t,.684f);
                var natural=kite
                    ?new PlateSlice(.156f*t,t,.393f*half*t*t/h,Pow(1-t,.472f),
                        Pow(t<.448f?.38f+.62f*t/.448f:(1-t)/.552f,.879f))
                    :new PlateSlice(.146f*age*t/h,t,(.073f+.142f*age)*t*t/h,
                        (1-.573f*age)*roll,(.459f+.331f*age*Sin(PI*t))*roll);
                return natural.To(kite?KiteSection(art,t,u,beat):ShieldSection(art,t,u,beat),art.Grow(t));
            }
            Vector3 Center(PlateSlice s,float t)=>seat+new Vector3(side*space*s.Center.x,
                h*s.Center.y-root*(1-t),h*s.Center.z);
            int rings=kite?30:24;
            int sides=kite?28:20;
            float shape=Ease(.2f,.93f,art.Strength);
            float hardness=art.Family==Aspect.Frost?1:art.Path==AspectBranch.Caldera?light:0;
            var previous=seat-Vector3.up*(root+.01f);
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                var s=Slice(t);
                var p=Center(s,t);
                // Let the cut plane follow a hooked or trailing margin.
                // Horizontal cuts would pinch it where the tip dips down.
                var axis=(p-previous).normalized;
                previous=p;
                float fold=Ease(.28f,.71f,t)*Ease(.52f,-.18f,axis.y);
                var rotation=fold>0?Quaternion.Slerp(Quaternion.identity,
                    Quaternion.FromToRotation(Vector3.up,axis),fold):Quaternion.identity;
                var across=rotation*Vector3.right*(width*s.Radius.x);
                var along=rotation*Vector3.forward*(half*s.Radius.y);
                float wave=2*t+.92f*Sin(6*t+phase);
                float creaseDepth=.135f*shape*Sin(PI*t);
                float chamfer=art.Path==AspectBranch.Caldera?.44f*light*Ease(.73f,.96f,t):0;
                float coverage=art.Grow(t);
                Color natural=Mix(Colors.Ink,Colors.Accent,t);
                int strip=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides;
                    float x=Cos(a),z=-Sin(a);
                    float rib=Cos(13*z+wave);
                    float crease=1+creaseDepth*rib;
                    float facet=1+.093f*hardness*Cos(4*a);
                    float bezel=Max(Ease(.86f,.999f,Abs(z)),Ease(.87f,1,t));
                    float v=.13f+.5f*t+.12f*rib+.28f*bezel+chamfer;
                    if(art.Path==AspectBranch.Caldera)
                    {
                        float fissure=Ease(.67f,1,Cos(4*a+phase+.91f*Sin(6*t)));
                        v+=.49f*light*fissure*Ease(.15f,.76f,t);
                    }
                    Color c=Mix(natural,art.Paint(v),coverage);
                    if(art.Path==AspectBranch.Orchard)
                        c=Mix(c,Hex(0x356334),light*Ease(.43f,.18f,t));
                    var delta=across*(x*crease)+along*z;
                    mesh.Point(p+delta*facet,c,skin,Finish.Enamel,x,z,t);
                }
                if(i>0)mesh.Band(strip-sides,sides);
            }
            DetailRange(first,Detail.Back,phase,stroke);

            void Split(float start,float power,float dx,float dy,float dz,float span,
                float bow=0,float curl=0,Detail mark=Detail.Back,float tint=.23f)
            {
                if(power<.025f)return;
                float k=Ease(0,1,power);
                var origin=Center(Slice(start),start);
                var reach=new Vector3(side*dx*space,dy*h,dz*half);
                var arch=new Vector3(0,h*bow,half*curl);
                Vector3 Line(float t)=>origin+k*(reach*t+arch*Sin(PI*t));
                float thick=Min(width,.29f*h);
                var size=new Vector2(thick*(kite?.53f:.37f),half)*span*k;
                int entry=mesh.Count;
                mesh.Tube(Line,t=>size*((.16f+.52f*Ease(0,.18f,t)+.64f*Sin(PI*t))*Pow(1-t,.69f)),
                    t=>art.Paint(tint+.69f*t),_=>skin,Finish.Enamel,14,9,Vector3.right);
                DetailRange(entry,mark,phase,stroke,start,Lerp(start,1,k));
            }

            // At the first split the broad lamina is still the parent form.
            // Later the new cuts grow down the plate and open the silhouette.
            float split=Ease(.32f,1,art.Strength)*(1-Ease(.02f,.71f,light));
            float next=Ease(.14f,.89f,light),last=Ease(.49f,1,light);
            if(art.Family==Aspect.Fire)
            {
                Split(.29f,split,-.31f,kite?.58f:.78f,-1.09f,.62f,.08f,-.29f);
                Split(.25f,split*split,.34f,.54f,1.25f,.55f,.08f,.41f,Detail.BackEdge);
            }
            if(art.Family==Aspect.Sun)
                for(int i=-1;i<=1;i+=2)Split(.33f,split,.24f,.49f,1.34f*i,.49f);
            switch(art.Path)
            {
                case AspectBranch.Phoenix:
                    for(int i=0;i<4;i++)
                        Split(.19f+i*.105f,Ease(.12f+i*.16f,.52f+i*.15f,light),.42f,
                            .24f+.066f*i,2.21f+.21f*i,.63f,.17f,-.14f,
                            i==3?Detail.BackEdge:Detail.Back);
                    break;
                case AspectBranch.Caldera:
                    Split(.29f,next,.16f,.47f,-.89f,.97f);
                    Split(.43f,last,.26f,.53f,.73f,.87f,0,0,Detail.BackEdge,.5f);
                    break;
                case AspectBranch.Glacier:
                    for(int i=-1;i<=1;i+=2)
                        Split(.17f,i<0?next:last,.36f,.73f+.21f*i,1.07f*i,.77f);
                    break;
                case AspectBranch.Snowfall:
                    Split(.44f,next,.59f,-.04f,.44f,1.12f,.22f,.12f,Detail.Back,.43f);
                    break;
                case AspectBranch.Orchard:
                    for(int i=0;i<4;i++)
                    {
                        float a=.5f*PI*i+.6f;
                        Split(.21f,i%2==0?next:last,.63f*Cos(a),.61f+.09f*beat,
                            1.34f*Sin(a),1.01f,.17f,0,Detail.Back,.37f);
                    }
                    break;
                case AspectBranch.Briar:
                    for(int i=0;i<3;i++)
                        Split(.28f+.21f*i,i==1?last:next,.26f,.14f,
                            i%2==0?1.29f:-1.36f,.63f,.17f,-.12f);
                    break;
                case AspectBranch.Tempest:
                    Split(.33f,next,.49f,.12f,.58f,1.18f,.21f);
                    Split(.49f,last,-.17f,.24f,1.18f,1.09f,.17f);
                    break;
                case AspectBranch.Lightning:
                    Split(.45f,next,-.31f,.44f,-1.37f,.53f,0,-.48f,Detail.BackEdge);
                    Split(.68f,last,.32f,.31f,1.32f,.44f,.1f,-.31f,Detail.BackEdge);
                    break;
                case AspectBranch.Aurora:
                    Split(.39f,next,.29f,.19f,3.6f,1.33f,.48f,-.26f,Detail.BackFilm,.49f);
                    Split(.25f,last,.47f,-.04f,3.11f,1.14f,.33f,0,Detail.BackFilm);
                    break;
                case AspectBranch.Eclipse:
                    Split(.37f,next,.56f,.08f,1.39f,.51f,.33f,-.34f);
                    break;
                case AspectBranch.Daybreak:
                    for(int i=-2;i<=2;i++)
                        Split(.17f,Abs(i)==2?last:next,.22f,.92f-.13f*Abs(i),.94f*i,
                            .52f,0,0,i==0?Detail.BackEdge:Detail.Back);
                    break;
                case AspectBranch.Starfall:
                    Split(.43f,next,.34f,-.28f,3.27f,.24f,.18f,0,Detail.BackEdge);
                    Split(.33f,last,.59f,-.39f,2.63f,.16f,.16f,0,Detail.BackEdge);
                    break;
            }
        }
    }
}
