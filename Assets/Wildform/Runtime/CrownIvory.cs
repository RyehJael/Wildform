using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Ivory is load bearing. The deep root and the first bend are
        // continuous, while the softer dentine along the rim can flare.
        // Coordinates are outward, up, and forward in lengths of the tooth.
        static Vector3 IvoryLine(CrownArt art,float t,bool loop,bool saber)
        {
            Vector3 Bow(float elbow,float depth,float x,float y,float z,float rake=0)
            {
                var a=new Vector3(.19f*elbow,-.13f,.49f);
                var b=new Vector3(elbow,rake,depth);
                return Curve(Vector3.zero,a,b,new Vector3(x,y,z),t);
            }
            var baseTooth=loop?art.Family switch {
                Aspect.Fire=>Bow(1.03f,2.14f,.89f,1.42f,.75f,-.22f),
                Aspect.Frost=>Bow(.17f,1.78f,1.24f,.72f,1.61f,-.27f),
                Aspect.Bloom=>Bow(1.44f,2.08f,.65f,.78f,.37f,.36f),
                Aspect.Storm=>Bow(1.24f,1.45f,.52f,.68f,1.78f,.73f),
                Aspect.Moon=>Bow(1.67f,1.99f,.22f,1.58f,.67f,.32f),
                _=>Bow(1.69f,1.58f,1.12f,1.09f,.36f,-.25f)
            }:saber?art.Family switch {
                Aspect.Fire=>Bow(.26f,1.37f,.47f,.74f,2.05f,-.42f),
                Aspect.Frost=>Bow(.21f,1.26f,.29f,.17f,2.24f),
                Aspect.Bloom=>Bow(.76f,1.53f,.47f,.47f,1.64f,.53f),
                Aspect.Storm=>Bow(.06f,1.57f,.97f,.21f,2.01f,.74f),
                Aspect.Moon=>Bow(.69f,1.71f,.32f,1.01f,1.92f,-.13f),
                _=>Bow(.42f,.94f,.84f,.34f,1.96f,.36f)
            }:art.Family switch {
                Aspect.Fire=>Bow(.73f,1.41f,.37f,.98f,1.37f,-.14f),
                Aspect.Frost=>Bow(.22f,1.16f,.78f,.33f,1.57f,-.31f),
                Aspect.Bloom=>Bow(.92f,1.36f,.74f,.69f,.94f,.34f),
                Aspect.Storm=>Bow(.93f,.95f,.34f,.28f,1.69f,.48f),
                Aspect.Moon=>Bow(.96f,1.49f,.23f,1.29f,1.18f,-.29f),
                _=>Bow(.41f,1.16f,.96f,.72f,1.62f,-.05f)
            };
            if(art.Path==AspectBranch.None)return baseTooth;
            var branch=loop?art.Path switch {
                AspectBranch.Phoenix=>Bow(1.19f,2.36f,.72f,1.94f,1.21f,.39f),
                AspectBranch.Caldera=>Bow(1.44f,1.85f,1.36f,.87f,.32f,-.61f),
                AspectBranch.Glacier=>Bow(.37f,2.25f,1.09f,1.47f,1.55f,-.46f),
                AspectBranch.Snowfall=>Bow(1.71f,1.69f,.58f,.62f,.73f,.84f),
                AspectBranch.Orchard=>Bow(1.52f,2.04f,.93f,1.31f,.16f,.58f),
                AspectBranch.Briar=>Bow(1.57f,2.16f,.48f,.72f,.48f,-.41f),
                AspectBranch.Tempest=>Bow(1.76f,1.76f,.25f,1.32f,1.41f,.73f),
                AspectBranch.Lightning=>Bow(1.17f,1.89f,1.46f,1.18f,1.39f,-.66f),
                AspectBranch.Aurora=>Bow(1.32f,2.27f,.34f,1.16f,.16f,.58f),
                AspectBranch.Eclipse=>Bow(1.84f,1.82f,.22f,.81f,.78f,1.08f),
                AspectBranch.Daybreak=>Bow(.89f,1.96f,1.51f,1.37f,.73f,-.23f),
                _=>Bow(1.13f,2.53f,1.22f,.54f,.96f,.78f)
            }:saber?art.Path switch {
                AspectBranch.Phoenix=>Bow(.19f,1.43f,.66f,1.14f,1.98f,-.04f),
                AspectBranch.Caldera=>Bow(.47f,1.08f,.47f,.07f,1.59f,.11f),
                AspectBranch.Glacier=>Bow(.09f,1.33f,.63f,.66f,2.14f,-.31f),
                AspectBranch.Snowfall=>Bow(.91f,1.37f,.46f,.11f,1.81f,.54f),
                AspectBranch.Orchard=>Bow(.68f,1.47f,.73f,.42f,1.48f,-.31f),
                AspectBranch.Briar=>Bow(.38f,1.74f,.48f,.82f,1.63f,.05f),
                AspectBranch.Tempest=>Bow(1.08f,.91f,.38f,.24f,2.28f,.83f),
                AspectBranch.Lightning=>Bow(.29f,1.28f,.74f,.38f,2.46f,.42f),
                AspectBranch.Aurora=>Bow(.92f,1.24f,.61f,.11f,2.34f,.25f),
                AspectBranch.Eclipse=>Bow(.32f,1.56f,.84f,1.35f,1.53f,-.14f),
                AspectBranch.Daybreak=>Bow(.51f,1.03f,.86f,.69f,1.83f,.55f),
                _=>Bow(.19f,1.38f,.38f,-.03f,2.34f,.61f)
            }:art.Path switch {
                AspectBranch.Phoenix=>Bow(.48f,1.24f,.82f,1.45f,1.12f,.26f),
                AspectBranch.Caldera=>Bow(.63f,1.11f,.89f,.19f,1.15f,-.35f),
                AspectBranch.Glacier=>Bow(.09f,1.25f,.46f,.88f,1.69f,-.31f),
                AspectBranch.Snowfall=>Bow(.64f,1.26f,.37f,.27f,1.43f,.47f),
                AspectBranch.Orchard=>Bow(.97f,1.47f,.54f,.97f,.84f,.03f),
                AspectBranch.Briar=>Bow(.37f,1.41f,1.16f,.56f,1.21f,.61f),
                AspectBranch.Tempest=>Bow(1.34f,.96f,.42f,.81f,1.74f,.46f),
                AspectBranch.Lightning=>Bow(.14f,1.23f,.67f,.42f,1.92f,.12f),
                AspectBranch.Aurora=>Bow(1.16f,1.55f,.27f,.96f,1.63f,.53f),
                AspectBranch.Eclipse=>Bow(1.15f,1.94f,.4f,1.08f,.81f,-.49f),
                AspectBranch.Daybreak=>Bow(.68f,1.12f,1.16f,.96f,.95f,-.24f),
                _=>Bow(.32f,1.29f,.66f,.09f,1.92f,.43f)
            };
            return Vector3.Lerp(baseTooth,branch,art.At(t));
        }

        // Double-edged sections. The shoulder and the cutting edge have
        // separate profiles so the lit side can split without a floating fin.
        static Vector2 IvoryFlute(CrownArt art,float t,bool loop,bool saber)
        {
            float k=saber?.98f:loop?.79f:.88f;
            float Lobe(float x,float width)=>Rounded((t-x)/width);
            float Tooth(float x,float width)=>Clamp01(1-Abs(t-x)/width);
            float p=Lobe(.54f,.23f);
            float f=Sin(PI*t);
            float flake=.5f+.5f*Cos(11*PI*t);
            float thorn=Abs(2*Repeat(6*t+.1f,1)-1);
            float a=loop?.15f:0;
            var natural=art.Family switch {
                Aspect.Fire=>new Vector2(.84f+.59f*p,1+1.3f*Lobe(.49f,.12f)+2.06f*Lobe(.71f,.11f)),
                Aspect.Frost=>new Vector2(1+.21f*thorn,.94f+1.73f*Tooth(.59f+a,.37f)),
                Aspect.Bloom=>new Vector2(.79f+1.28f*p,1.06f+1.26f*Lobe(.61f-a,.26f)),
                Aspect.Storm=>new Vector2(1+.48f*Sin(12*t),1.03f+1.2f*f+.67f*Sin(18*t)*f),
                Aspect.Moon=>new Vector2(.73f+.17f*f,.84f+1.19f*Lobe(.42f+a,.26f)),
                _=>new Vector2(1+.27f*f,1+1.59f*p+.78f*thorn*f)
            };
            var branch=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(.64f+.61f*p,1+3.21f*Lobe(.72f,.147f)+1.73f*Tooth(.51f,.161f)),
                AspectBranch.Caldera=>new Vector2(1+.96f*f,1.21f+1.38f*f-.56f*flake),
                AspectBranch.Glacier=>new Vector2(.77f+.83f*thorn,.93f+1.84f*Tooth(.47f,.21f)+2.7f*Tooth(.74f,.19f)),
                AspectBranch.Snowfall=>new Vector2(1.03f+.57f*f,1+f*(1.26f+.61f*flake)),
                AspectBranch.Orchard=>new Vector2(.89f+1.48f*Lobe(.68f,.16f),1.14f+2.49f*Lobe(.62f,.25f)),
                AspectBranch.Briar=>new Vector2(1+.41f*thorn,.97f+2.07f*Pow(thorn,3)*f),
                AspectBranch.Tempest=>new Vector2(1+.64f*Cos(11*t),1.19f+2.6f*Lobe(.45f+a,.163f)),
                AspectBranch.Lightning=>new Vector2(.8f+.23f*thorn,.95f+1.93f*Tooth(.58f,.12f)),
                AspectBranch.Aurora=>new Vector2(.82f+.38f*Cos(12*t),.78f+1.6f*Lobe(.51f,.21f)),
                AspectBranch.Eclipse=>new Vector2(.99f-.63f*t,1+2*Lobe(.41f,.24f)),
                AspectBranch.Daybreak=>new Vector2(1+.18f*flake,1+2.89f*Lobe(.52f,.29f)),
                AspectBranch.Starfall=>new Vector2(.8f+.19f*thorn,.91f+1.75f*Tooth(.35f,.26f)),
                _=>natural
            };
            var section=Vector2.Lerp(natural,branch,art.At(t));
            section.y*=k;
            return section;
        }

        void CarveTusk(int s,Func<float,Vector3> tooth,float len,float radius,float curl,float blade,Func<float,Color> ivory)
        {
            tusks??=new SensorPair(genes,Trait.Tusks);
            var art=tusks.art;
            bool loop=curl>0,saber=blade>0;
            float size=loop?.72f+.28f*curl:saber?.79f+.21f*blade:1;
            Vector3 start=tooth(0);
            float length=len*size;
            Vector3 Line(float t)
            {
                var arc=IvoryLine(art,t,loop,saber);
                arc.x*=s;
                arc.z*=-1;
                arc.y+=SensorRipple(art,t)*.69f;
                // Bury the broad end of the continuous tooth in the cheek.
                var root=new Vector3(-s*.24f,.16f,.54f)*radius*(1-Ease(0,.23f,t));
                return root+Vector3.Lerp(tooth(t),start+arc*length,art.Strength*Ease(.012f,.28f,t));
            }
            var chain=SensorRig(tusks,s,head,Line);
            int begin=mesh.Count;
            Vector2 Profile(float t)
            {
                var initial=new Vector2(1-.47f*blade,1+.657f*blade*Ease(0,.38f,t));
                float rise=art.Grow(t)*Lerp(.36f,1,Ease(.02f,.41f,t));
                return Vector2.Scale(initial,Vector2.Lerp(Vector2.one,IvoryFlute(art,t,loop,saber),rise))
                    *radius*Pow(1-t,.64f)*(1+.14f*(1-Ease(0,.23f,t)));
            }
            Color Tint(float t,float angle)
            {
                float facet=Pow(Abs(Sin(angle)),5);
                float trace=.21f*Cos(t*12+angle*4);
                return Mix(ivory(t),art.Paint(.23f+.52f*t+trace+.31f*facet),art.Grow(t));
            }
            mesh.Tube(Line,Profile,ivory,t=>Chain(chain,t),Finish.Enamel,67,18,Vector3.right,0,Tint);
            DetailRange(begin,Detail.Crown);

            // Flutes split from the growing tooth, not from the exposed
            // point. The outer arc of a hook is longer than the inside.
            int barbs=art.Family switch {
                Aspect.Fire=>3,Aspect.Frost=>2,Aspect.Bloom=>3,
                Aspect.Storm=>2,Aspect.Moon=>1,_=>4
            };
            int count=art.Path switch {
                AspectBranch.Caldera=>4,AspectBranch.Snowfall=>3,AspectBranch.Briar=>5,
                AspectBranch.Lightning=>2,AspectBranch.Aurora=>2,AspectBranch.Daybreak=>5,
                AspectBranch.Eclipse=>2,AspectBranch.Starfall=>3,_=>barbs
            };
            int n=RoundToInt(Lerp(barbs,count,art.Power));
            for(int j=0;j<n;j++)
            {
                float u=n==1?.47f:j/(n-1f);
                float at=(saber?.28f:.22f)+u*(loop?.46f:.42f);
                var root=Line(at);
                float grow=art.Grow(at)*Ease(.07f,.77f,art.Strength);
                if(grow<.01f)continue;
                var tangent=(Line(at+.009f)-Line(at-.009f)).normalized;
                var rake=SensorBarb(art,u);
                float basalt=art.Path==AspectBranch.Caldera?art.At(at):0;
                rake=Vector4.Lerp(rake,new Vector4(.57f+.24f*Sin(PI*u),.13f,.03f,.33f),basalt);
                var outward=Vector3.right*s;
                var normal=loop?new Vector3(s*.68f,.66f*u-.26f,-.68f):saber?
                    new Vector3(.61f*s,.87f,-.17f):new Vector3(.84f*s,.73f,-.37f);
                float reach=length*grow*(saber?.51f:loop?.42f:.46f)*(.74f+.26f*Sin(PI*u));
                Vector3 Spur(float f)
                {
                    float bow=Sin(f*PI);
                    var curve=normal*(f*rake.x+.26f*bow*rake.z)+tangent*(rake.y*f-.19f*bow*(1-basalt))
                        +Vector3.up*(bow*rake.z+f*f*rake.w*.52f);
                    return root+reach*curve;
                }
                int rib=mesh.Count;
                mesh.Tube(Spur,f=>new Vector2(.72f,1.21f)*(grow*radius*(1-.37f*u)*SensorTaper(art,f)),
                    f=>art.Paint(.31f+.58f*f),_=>Chain(chain,at),Finish.Enamel,17,10,outward);
                DetailRange(rib,Detail.Crown,u,0,at,1);
            }
        }
    }
}
