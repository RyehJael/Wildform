using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The flexible vane follows its calamus, then bends again at the
        // shoulder. Keep its branching web on those same two moving bones.
        CrownArt crestArt;
        readonly List<(int root,int end,float lane,float delay)> crestRays=new();

        void PlumeVane(Func<float,Vector3> feather,int joint,int j,float d,float length,float w,
            bool dorsal,Color natural,float age)
        {
            var art=crestArt=new CrownArt(genes,Trait.PlumeCrest);
            float lane=Clamp(d,-1.22f,1.22f);
            float side=Sign(lane),edge=Abs(lane);
            float pitch=.53f*j, offset=Sin(pitch);
            float s=art.Strength;
            bool outer=j>=5;
            bool snow=art.Path==AspectBranch.Snowfall;
            // The calamus stays in the original slot. The outer row is a
            // shorter counterfan, even when the user adds more pairs.
            Vector3 Form(float t)
            {
                float bow=Sin(PI*t), u=t*t, end=u*u;
                float lick=t*Sin(8*t+pitch);
                float zig=t*Asin(.97f*Sin(12*t+offset));
                float inward=lane*(1.59f*t-1.23f*u);
                float sweep=lane*(.48f*t+.69f*u);
                float r=outer?.849f:1;
                Vector3 P(float x,float y,float z)=>new(x*r,y,z*(dorsal?.64f:1));
                var parent=art.Family switch {
                    Aspect.Fire=>P(.79f*sweep+.142f*lick,t*(1.52f-.443f*edge)+.074f*lick,.57f*u+.105f*bow),
                    Aspect.Frost=>P(lane*1.23f*t,t*(1.27f-.47f*edge+.22f*Cos(4.34f*j)),.37f*t),
                    Aspect.Bloom=>P(1.36f*inward,.94f*t+.25f*bow+.17f*edge*u,.63f*u-.093f*bow),
                    Aspect.Storm=>P(1.04f*u+.73f*lane*t,t*(1.04f-.47f*lane)+.15f*lick,.85f*u),
                    Aspect.Moon=>P(1.41f*inward,t*(.55f+1.14f*edge),.48f*t-.212f*bow),
                    _=>P(1.36f*sweep,t*(1.26f-.65f*edge)+.12f*bow,.32f*u)
                };
                var path=art.Path switch {
                    AspectBranch.Phoenix=>P(1.44f*sweep+.163f*lick,t*(1.83f-.841f*edge)-.102f*bow,.911f*u+.11f*lick),
                    AspectBranch.Caldera=>P(.87f*sweep,t*(.91f-.36f*edge+.072f*offset),.67f*t),
                    AspectBranch.Glacier=>P(lane*.61f*u,t*(1.71f-.71f*edge-.17f*offset),.52f*t),
                    // The icy vane thins into its shaft and sweeps aft.
                    // Keep each row offset so the side plumes frame the center.
                    AspectBranch.Snowfall=>P(lane*(.69f*t+.48f*u),
                        (1.38f-.69f*edge)*t+.253f*bow+.085f*end,
                        (.57f+.78f*edge)*t+.55f*u-.103f*bow),
                    AspectBranch.Orchard=>P(1.64f*sweep,t*(1.04f-.48f*edge)+.214f*bow,.73f*u-.146f*bow),
                    AspectBranch.Briar=>P(1.17f*inward+.111f*side*zig,t*(1.17f+.317f*offset),.81f*u+.12f*zig),
                    AspectBranch.Tempest=>P(1.21f*bow-.69f*u+.427f*lane*t,t*(1.33f-.422f*lane),.816f*t+.136f*lick),
                    AspectBranch.Lightning=>P(lane*1.312f*t+.219f*side*zig,t*(1.31f-.196f*edge+.23f*offset),.33f*t),
                    AspectBranch.Aurora=>P(.93f*sweep+.338f*Sin(5.7f*t+pitch)*t,
                        .89f*t+.27f*bow+.21f*lick,1.93f*u),
                    AspectBranch.Eclipse=>P(1.51f*sweep-.642f*lane*end+.127f*lick,
                        (1.57f-.34f*edge)*t-.971f*u-.38f*end+.16f*lick,1.319f*u+.149f*bow),
                    AspectBranch.Daybreak=>P(.912f*sweep,t*(1.59f-.29f*edge)+.12f*bow,.533f*u),
                    AspectBranch.Starfall=>P(1.144f*lane*t+.223f*lane*bow,1.25f*t-.664f*edge*u+.39f*bow,1.91f*u),
                    _=>parent
                };
                var delta=Vector3.Lerp(parent,path,art.At(t))*length;
                var p=feather(t);
                // Blend a normalized offset instead of stretching all plumes
                // along one axis. At tier one only the tip breaks the curve.
                return Vector3.Lerp(p,feather(0)+delta,art.Grow(t));
            }

            int hinge=Joint("Crest shoulder "+j,Form(.515f),joint);
            crestRays.Add((joint,hinge,lane,outer?.71f+.13f*j:edge));
            Skin Bind(float t)=>t<.34f?new Skin(head,joint,Ease(.055f,.28f,t)):
                new Skin(joint,hinge,Ease(.391f,.79f,t));
            Vector2 Size(float t)
            {
                float f=Max(0,1-t), b=Sin(PI*t);
                float pearl=Rounded((t-.719f)/.218f);
                float barbs=Abs(Sin(8*PI*t));
                float tooth=Max(0,1-Abs(Repeat(t*5,1)-.48f)*4.3f);
                float spear=Min(1,4*f);
                float vane=Pow(f,.644f-.236f*age)*(.622f+.646f*b)*
                    (1+age*(1.164f*pearl-.395f*Rounded((t-.389f)/.18f)-.223f*Ease(.49f,1,Sin(57*t))));
                float parent=art.Family switch {
                    Aspect.Fire=>b*(1.19f+.34f*Sin(15*t+pitch)),
                    Aspect.Frost=>spear*(.426f+.564f*t),
                    Aspect.Bloom=>b*(1.48f-.217f*barbs),
                    Aspect.Storm=>Pow(f,.76f)*(.24f+1.29f*pearl+.48f*b),
                    Aspect.Moon=>Sqrt(f)*(.514f+.97f*b-.315f*pearl),
                    _=>Sqrt(f)*(.32f+2.45f*pearl+.58f*b)
                };
                float path=art.Path switch {
                    AspectBranch.Phoenix=>b*(.892f+.213f*Sin(14*t+pitch)+.83f*pearl),
                    AspectBranch.Caldera=>Min(1,7*f)*(.73f+1.17f*t-.31f*tooth),
                    AspectBranch.Glacier=>Min(1,3.7f*f)*(.712f+.97f*t),
                    AspectBranch.Snowfall=>Pow(f,.82f)*(.42f+.069f*b),
                    AspectBranch.Orchard=>Pow(f,.312f)*(.218f+2.03f*pearl+1.04f*b),
                    AspectBranch.Briar=>Pow(f,.66f)*(.774f+1.64f*tooth),
                    AspectBranch.Tempest=>Sqrt(f)*(.411f+.74f*b+.326f*Sin(t*13+pitch)),
                    AspectBranch.Lightning=>f*(.93f+1.47f*tooth),
                    AspectBranch.Aurora=>Pow(f,.574f)*(.619f+.93f*b+.391f*Sin(t*10+pitch)),
                    AspectBranch.Eclipse=>Pow(f,.587f)*(.631f+.171f*Sin(9*t+pitch)),
                    AspectBranch.Daybreak=>Pow(f,.296f)*(.56f+1.85f*b),
                    AspectBranch.Starfall=>Pow(f,.818f)*(.163f+1.03f*pearl+.32f*b),
                    _=>parent
                };
                float weight=art.Grow(t);
                float breadth=Lerp(vane,Lerp(parent,path,art.At(t)),weight);
                float spine=Pow(f,.751f)*(.26f+weight*(art.Family==Aspect.Frost?.341f:.026f));
                if(snow)spine=Lerp(spine,.366f*Pow(f,.81f),art.At(t));
                // A rounded foot keeps even a fine wisp growing from a
                // sheath. Thick terminal plates begin on a narrower stem.
                float root=Ease(.047f,.283f,t);
                return w*new Vector2(Lerp(.55f,Max(.141f*f,breadth),root),spine);
            }
            Color Pigment(float t,float a)
            {
                float x=Abs(Cos(a));
                float rib=1-Ease(.03f,.31f,x);
                float thread=.5f+.5f*Cos(74*t-7*x);
                float sheen=.127f+.436f*t+.22f*rib+.19f*Pow(x,7)+.083f*thread;
                float ring=Pow((t-.72f)/.166f,2)+Pow(x/.762f,2);
                var dye=art.Paint(sheen);
                if(snow)dye=Mix(dye,art.Paint(.74f+.18f*t+.072f*rib),art.At(t));
                float retain=art.Family is Aspect.Sun or Aspect.Bloom?.624f:.11f;
                dye=Mix(dye,art.Ink,retain*Ease(1.29f,.91f,ring));
                dye=Mix(dye,art.Light,retain*Ease(.75f,.4f,ring));
                return Mix(Mix(natural,Gold,t),dye,art.Grow(t));
            }
            int first=mesh.Count;
            mesh.Tube(Form,Size,t=>Pigment(t,0),Bind,Finish.Feather,65,18,Vector3.right,0,Pigment);
            DetailRange(first,Detail.Crown,Repeat(j*.416f,1),.032f*s);

            if(snow)
            {
                // Split off barbs progressively from tip to base. Each
                // offshoot inherits the exact skin weights at its junction.
                int barbs=outer?4:6;
                for(int i=0;i<barbs;i++)
                {
                    float a=.84f-.102f*i+.014f*Cos(3*j+i);
                    float open=Ease(.025f+.1f*i,.61f+.074f*i,art.Power);
                    if(open<=0)continue;
                    float sign=(i%2==0?1:-1);
                    var root=Form(a);
                    var axis=(Form(a+.01f)-Form(a-.01f)).normalized;
                    var across=Vector3.Cross(axis,Vector3.right).normalized;
                    var lateral=Vector3.Cross(across,axis);
                    var spread=across*sign+lateral*(.49f*Sin(pitch+2.37f*i)+.27f*lane);
                    float reach=length*open*(.17f+.031f*i);
                    float radius=w*open*(.094f+.012f*i);
                    Vector3 Barb(float u)=>root+reach*u*(axis*(.72f+.19f*u)+spread*(.74f-.28f*u));
                    int start=mesh.Count;
                    var bind=Bind(a);
                    mesh.Tube(Barb,u=>Vector2.one*(radius*Pow(1-u,.77f)),
                        u=>art.Paint(.76f+.24f*u),_=>bind,Finish.Feather,9,7);
                    for(int k=0;k<3;k++)
                    {
                        float splitGrowth=Ease(.33f+.079f*k,.75f+.118f*k,art.Power);
                        if(splitGrowth<=0)continue;
                        float station=.36f+.19f*k;
                        var node=Barb(station);
                        var ray=axis+(k==1?-spread*.44f:spread*1.26f)+lateral*(.31f*Cos(j+i+k));
                        mesh.Tube(u=>node+u*reach*splitGrowth*(.29f-.035f*k)*ray,
                            u=>Vector2.one*(.48f*radius*splitGrowth*(1-u)),
                            u=>art.Paint(.83f+.17f*u),_=>bind,Finish.Feather,4,5);
                    }
                    DetailRange(start,Detail.Crown,Repeat(pitch+i*.42f,1),.019f,a,1);
                }
                return;
            }

            // Peel the edges of the web away into separate barbs. The split
            // starts in the shaft and tracks exactly the same joint blend.
            float split=art.Family switch {
                Aspect.Fire=>.87f,Aspect.Storm=>.72f,Aspect.Bloom=>.24f,Aspect.Moon=>.33f,_=>0
            };
            float fork=art.Path switch {
                AspectBranch.Phoenix=>1.08f,AspectBranch.Briar=>.56f,AspectBranch.Aurora=>.66f,
                AspectBranch.Eclipse=>1.18f,AspectBranch.Lightning=>1.23f,AspectBranch.Starfall=>1.36f,
                AspectBranch.Tempest=>.91f,_=>0
            };
            float layer=Lerp(split,fork,art.At(.76f))*Ease(.23f,.98f,s);
            if(layer<.02f || outer)return;
            for(int i=0;i<2;i++)
            {
                float sign=i==0?-1:1;
                float a=.278f+.164f*i, b=.781f+.136f*i;
                Vector3 Barb(float u)
                {
                    float t=Lerp(a,b,u);
                    var p=Form(t);
                    float spread=Sin(PI*.79f*u)*(1+.61f*u);
                    if(art.Path==AspectBranch.Briar)spread*=1+.73f*art.At(t);
                    if(art.Path==AspectBranch.Lightning)spread+=.35f*art.At(t)*Asin(.94f*Sin(10*u));
                    var n=Vector3.ProjectOnPlane(Vector3.right,Form(t+.005f)-p).normalized;
                    return p+layer*(n*sign*spread*w*.961f+Vector3.forward*(length*.105f*u*u));
                }
                int start=mesh.Count;
                mesh.Tube(Barb,u=>w*layer*new Vector2(.341f,.156f)*Pow(1-u,.68f),
                    u=>art.Paint(.32f+.591f*u),u=>Bind(Lerp(a,b,u)),Finish.Feather,26,9);
                DetailRange(start,Detail.Crown,Repeat(pitch+i*.42f,1),.023f*s,a,b);
            }
        }
    }
}
