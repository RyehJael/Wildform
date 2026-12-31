using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The toe, its pad, its nail and the web between toes all pass
        // through the same cut. Working in the ankle's frame keeps the
        // folds continuous across those pieces even on a splayed foot.
        readonly struct SoleCut
        {
            public readonly Vector3 Scale;
            public readonly float Sweep,Light;

            public SoleCut(float width,float height,float depth,float sweep,float light)
            {
                Scale=new Vector3(width,height,depth);
                Sweep=sweep;
                Light=light;
            }

            public SoleCut(SoleCut a,SoleCut b,float t)
            {
                Scale=Vector3.Lerp(a.Scale,b.Scale,t);
                Sweep=Lerp(a.Sweep,b.Sweep,t);
                Light=Lerp(a.Light,b.Light,t);
            }

            // a runs around the foot from the central toe. At the heel
            // the same ridges turn back up into the lower leg.
            public static SoleCut Section(SurfaceArt art,float a,float h,float toe)
            {
                float arch=Sin(PI*h);
                float rim=Ease(.24f,.042f,h);
                float side=Sin(a);
                float edge=Abs(side);
                float flame=.5f+.5f*Cos(7*a+1.28f*Sin(4*h));
                float facet=Abs(Cos(4*a));
                float petal=.5f+.5f*Cos(5*a);
                float wave=Sin(3*a+3.2f*h);
                float ray=Pow(Abs(Cos(5*a)),3);
                float line=Abs(Sin(2*PI*h+3*a));
                var shape=art.Family switch {
                    // Draw narrow rising tongues out of the instep.
                    Aspect.Fire=>new SoleCut(.82f+.19f*flame,1.03f+.54f*flame,.92f+.21f*flame,
                        .18f*arch,.22f+.49f*flame+.22f*toe+.17f*rim),
                    // Sloped facets meet a wide, sharply bevelled tread.
                    Aspect.Frost=>new SoleCut(1.14f-.24f*h,.83f+.37f*facet,1.13f-.17f*edge,
                        0,.22f+.39f*facet+.28f*rim+.17f*arch),
                    // A cupped rosette folds each lobe around a pale vein.
                    Aspect.Bloom=>new SoleCut(.97f+.17f*arch,1.22f-.38f*petal,.92f+.22f*petal,
                        .08f*side,.19f+.39f*petal+.29f*Pow(petal,9)+.14f*rim),
                    Aspect.Storm=>new SoleCut(1.02f+.14f*wave,1.12f+.25f*wave,.95f+.073f*line,
                        .23f*Sin(4*toe),.24f+.33f*arch+.24f*wave+.34f*Pow(line,7)),
                    // A concave leading edge between the two outer horns.
                    Aspect.Moon=>new SoleCut(1.09f-.25f*h,.77f+.49f*edge,.79f+.45f*edge,
                        .14f*arch,.29f+.31f*edge+.32f*rim+.21f*line),
                    _=>new SoleCut(.91f+.23f*ray,1.04f+.29f*ray,.95f+.22f*ray,
                        0,.29f+.37f*ray+.22f*toe+.16f*rim)
                };
                if(art.Path==AspectBranch.None)return shape;
                float barb=Pow(.5f+.5f*Cos(8*a-1.2f*h),4);
                float notch=1-Abs(2*PingPong(1.5f*h+4*a/PI,1)-1);
                float crest=.5f+.5f*Cos(4*a-3.8f*h);
                float bud=Pow(petal,.48f);
                var branch=art.Path switch {
                    AspectBranch.Phoenix=>new SoleCut(.77f+.19f*barb,1.29f+.32f*barb,1.17f-.18f*edge,
                        .22f*arch,.24f+.32f*toe+.42f*barb+.14f*h),
                    AspectBranch.Caldera=>new SoleCut(1.13f-.17f*h,.73f+.24f*facet,.97f+.11f*facet,
                        0,.12f+.15f*facet+.71f*Pow(notch,5)+.19f*rim),
                    AspectBranch.Glacier=>new SoleCut(.94f+.17f*facet,1.43f-.49f*edge,1.24f-.39f*edge,
                        -.12f*arch,.16f+.46f*facet+.28f*h+.18f*rim),
                    AspectBranch.Snowfall=>new SoleCut(1.03f+.14f*arch,1.25f+.19f*crest,.89f+.11f*petal,
                        -.09f*toe,.44f+.28f*crest+.19f*arch+.12f*rim),
                    AspectBranch.Orchard=>new SoleCut(.87f+.23f*bud,1.03f+.54f*bud,.8f+.25f*bud,
                        .12f*arch,.28f+.46f*bud+.17f*arch+.14f*rim),
                    AspectBranch.Briar=>new SoleCut(.79f+.18f*barb,1-.28f*arch+.56f*barb,1.07f+.18f*barb,
                        -.15f*arch,.19f+.51f*barb+.24f*line+.09f*toe),
                    AspectBranch.Tempest=>new SoleCut(1.07f-.16f*crest,.97f+.43f*crest,1.03f+.12f*wave,
                        .28f*Sin(PI*toe),.21f+.45f*crest+.29f*Pow(line,5)),
                    AspectBranch.Lightning=>new SoleCut(.76f+.17f*notch,.74f+.43f*facet,1.22f-.27f*edge,
                        .14f*(2*PingPong(2*toe,1)-1),.19f+.25f*notch+.53f*Pow(notch,4)+.11f*rim),
                    AspectBranch.Aurora=>new SoleCut(.97f-.16f*wave,1.14f+.25f*wave,.9f+.24f*edge,
                        -.22f*arch,.36f+.35f*crest+.16f*line+.13f*toe),
                    AspectBranch.Eclipse=>new SoleCut(.96f+.14f*edge,1.26f-.56f*edge,.76f+.49f*edge,
                        .18f*toe,.09f+.17f*arch+.61f*rim+.38f*Pow(edge,7)),
                    AspectBranch.Daybreak=>new SoleCut(1.03f+.13f*ray,1.46f-.43f*edge,.87f+.23f*ray,
                        -.07f*side,.31f+.38f*ray+.17f*h+.18f*toe),
                    _=>new SoleCut(.78f+.17f*edge,.72f+.21f*ray,1.05f+.17f*petal,
                        .19f*toe,.15f+.26f*toe+.48f*ray+.16f*rim)
                };
                return new SoleCut(shape,branch,art.Power);
            }
        }

        // One panel runs from the central toe to an outside toe. Pull
        // the hem back between the rays without moving the stitched edges.
        static float WebMargin(SurfaceArt art,float u)
        {
            float wave=Sin(PI*3*u);
            float flare=Sin(PI*5*u);
            float tooth=Abs(wave);
            float lobe=Sin(PI*u);
            float main=art.Family switch {
                Aspect.Fire=>.14f*flare, Aspect.Frost=>-.16f*tooth,
                Aspect.Bloom=>.11f*lobe, Aspect.Storm=>.13f*wave,
                Aspect.Moon=>-.22f*lobe, _=>.13f*Cos(4*PI*u)
            };
            float cut=art.Path switch {
                AspectBranch.Phoenix=>.19f*wave+.06f*flare,
                AspectBranch.Caldera=>-.14f*Abs(flare),
                AspectBranch.Glacier=>.21f*(1-2*tooth),
                AspectBranch.Snowfall=>.13f*tooth,
                AspectBranch.Orchard=>.16f*wave,
                AspectBranch.Briar=>.27f*Pow(tooth,5)-.14f,
                AspectBranch.Tempest=>.21f*Sin(2*PI*u),
                AspectBranch.Lightning=>.21f*(1-2*Abs(flare)),
                AspectBranch.Aurora=>.15f*Sin(4*PI*u),
                AspectBranch.Eclipse=>-.31f*lobe,
                AspectBranch.Daybreak=>.23f*Pow(Abs(flare),4)-.11f,
                AspectBranch.Starfall=>.18f*lobe-.27f*tooth,
                _=>main
            };
            return Lerp(main,cut,art.Power);
        }

        void AspectFoot(Limb limb,Trait part,Quaternion turn)
        {
            var art=new SurfaceArt(genes,part);
            float size=limb.size;
            var center=limb.ankle-Vector3.up*(.87f*size);
            var inverse=Quaternion.Inverse(turn);
            bool frost=part==Trait.Talons && art.Path==AspectBranch.Snowfall;
            bool hook=part==Trait.Claws || part==Trait.Talons || part==Trait.RaptorFeet && !limb.hind;
            float reach=hook?2.74f:part==Trait.WebFeet?2.32f:part is Trait.Hooves or Trait.WideFeet?1.39f:1.91f;
            for(int i=limb.soleFirst;i<mesh.Count;i++)
            {
                var p=inverse*(mesh.Position(i)-center)/size;
                float h=Clamp01(p.y);
                float toe=Clamp01(-p.z/reach);
                float radius=Sqrt(p.x*p.x+p.z*p.z);
                float a=Atan2(p.x*limb.side,-p.z);
                var cut=SoleCut.Section(art,a,h,toe);
                // Hold the socket inside the shin. Preserve the contact
                // plane under every pad and claw for the rolling gait.
                float edge=Ease(.16f,.93f,radius);
                float socket=Ease(.38f,1.43f,p.y)*(1-Ease(.67f,1.22f,radius));
                float amount=art.Strength*(1-socket)*(.54f+.46f*edge);
                var q=Vector3.Scale(p,cut.Scale);
                q.x+=limb.side*cut.Sweep*toe;
                if(frost)q=Vector3.Lerp(q,p,art.Power);
                q.y=Lerp(p.y,q.y,Ease(.012f,.41f,p.y));
                p=Vector3.Lerp(p,q,amount);
                mesh.SetPosition(i,center+turn*p*size);
                var finish=mesh.FinishAt(i);
                float gleam=finish==Finish.Enamel || finish==Finish.Luminous?.17f:finish==Finish.Velvet?-.11f:0;
                float light=Lerp(.26f,cut.Light,edge)+gleam;
                var dye=art.Paint(light);
                if(frost)
                {
                    // Dark scales at the ankle give way to a pale frost
                    // sheath, with the lightest edging along its fringe.
                    float ice=Ease(.35f,1.94f,radius+.14f*Sin(17*radius+a));
                    var soft=Mix(Hex(0x101d36),Hex(0xc1d8f2),ice);
                    if(finish==Finish.Feather || finish==Finish.Enamel)
                        soft=Mix(soft,art.Light,finish==Finish.Feather?.78f:.23f+.19f*ice);
                    dye=Mix(dye,soft,art.Power);
                }
                if(part==Trait.Claws && art.Family==Aspect.Bloom)
                {
                    var bark=finish==Finish.Enamel?Mix(Hex(0xad6e32),Hex(0xffdda0),toe):
                        Mix(Hex(0x4b251d),Hex(0x996044),light+.156f*Sin(9*a+3*h));
                    dye=Mix(bark,dye,.48f*art.Power);
                }
                mesh.Tint(i,dye,Sqrt(art.Strength));
            }
            DetailRange(limb.soleFirst,Detail.Blossom);
        }
    }
}
