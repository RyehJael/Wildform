using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Each station is a cross-section from the muscle at the flank
        // to the lip. Keep the same nine sockets as the swimming rig.
        // Reach, camber and rake grow independently along that seam.
        readonly struct MantleStation
        {
            public readonly Vector3 form;
            public readonly float depth,edge,rib;
            public MantleStation(SurfaceArt art,float t,int ribs)
            {
                float Wave(float n,float offset=0)=>.5f+.5f*Cos(Tau*(n*t+offset));
                float Bay(float center,float size)=>Max(0,1-Abs(t-center)/size);
                float Dome(float center,float size)=>Sqrt(1-Pow(1-Bay(center,size),2));
                float Tooth(float n,float offset=0)=>1-Abs(Repeat(n*t+offset,1)*2-1);
                float split=Bay(.23f,.135f)+Bay(.68f,.096f)+Bay(.86f,.057f);
                float heat=Pow(Wave(5,-.2f+.13f*Sin(t*10)),1.7f);
                float wave=Sin(Tau*t);
                float shell=.34f+.66f*Sin(PI*t);
                float blades=Wave(ribs);
                float brim=Max(0,1-Abs(t-.55f)*1.65f);
                float periodic=Tooth(6,.4f);
                float square=Ease(.12f,.32f,periodic);
                float thorn=Pow(Tooth(5,.5f),3.4f);
                float pearl=Pow(Wave(4.3f,.31f),.44f);
                float petals=Pow(Wave(5),.54f);
                float arcs=Wave(2,-.45f);
                float rays=Pow(Tooth(9,0),1.36f);
                float trail=Pow(Wave(4,.08f),1.87f);
                Vector3 primary=art.Family switch {
                    Aspect.Fire=>new(.71f+heat*(.36f+.45f*t),.19f*heat+.074f*wave,.26f*t),
                    Aspect.Frost=>new(.85f+.38f*periodic-.28f*t,.19f*periodic-.11f*shell,-.15f),
                    Aspect.Bloom=>new(.52f+.66f*pearl,.28f*pearl-.14f*wave,-.18f*wave),
                    Aspect.Storm=>new(.54f+.85f*arcs,.3f*Sin(4*PI*t)+.11f,.15f*wave),
                    Aspect.Moon=>new(.61f+1.5f*(Dome(.16f,.29f)+Dome(.87f,.24f))*(1-shell*.65f),.31f-.49f*brim,-.35f*wave),
                    _=>new(1.04f+.24f*brim+.075f*blades,.11f*blades+.21f*shell,-.24f*wave)
                };
                Vector3 mature=art.Path switch {
                    AspectBranch.Phoenix=>new(.32f+(.67f+t)*Pow(Wave(4,-.18f),.92f),.15f+.19f*Sin(t*9),.07f+.46f*t),
                    AspectBranch.Caldera=>new(.53f+.24f*square+.26f*Bay(.29f,.35f),.15f+.11f*square,-.13f*wave),
                    AspectBranch.Glacier=>new(.57f+.86f*Bay(.44f,.26f)+.53f*Bay(.16f,.18f),.09f+.55f*Bay(.44f,.27f),-.33f*(1-t)),
                    AspectBranch.Snowfall=>new(.7f+.42f*Pow(Wave(3,.4f),.42f)+.33f*t,-.32f*shell-.12f*blades,.35f*t),
                    AspectBranch.Orchard=>new(.33f+1.04f*petals,.31f*petals+.04f,-.09f*wave),
                    AspectBranch.Briar=>new(.42f+thorn*(.71f+.36f*shell),.073f*thorn-.085f*wave,-.34f*(1-t)),
                    AspectBranch.Tempest=>new(.97f+.24f*Pow(Wave(6,.37f),.51f)-.38f*t,.13f+.27f*arcs,-.23f*shell),
                    AspectBranch.Lightning=>new(.39f+1.13f*split+.37f*Tooth(4),-.21f+.36f*split,-.46f+.23f*t),
                    AspectBranch.Aurora=>new(.79f+.54f*Sin(5*PI*t)+.23f*t,.4f*Sin(5*PI*t+.76f),.7f*t),
                    AspectBranch.Eclipse=>new(.29f+1.17f*Pow(Wave(3,.42f),1.62f),-.09f-.32f*Wave(3,.42f),.22f*t-.21f*wave),
                    AspectBranch.Daybreak=>new(.57f+(.54f+1.03f*(1-t))*rays,.12f+.29f*rays,-.47f*(1-t)),
                    AspectBranch.Starfall=>new(.16f+.39f*t+trail*(.47f+1.2f*t),-.25f*t-.14f*trail,.11f+.52f*t),
                    _=>primary
                };
                form=Vector3.Lerp(primary,mature,art.Power);
                depth=Lerp(art.Family==Aspect.Frost?.071f:.041f,art.Path switch {
                    AspectBranch.Caldera=>.146f,AspectBranch.Glacier=>.11f,
                    AspectBranch.Tempest=>.13f,AspectBranch.Snowfall=>.087f,
                    AspectBranch.Briar=>.065f,AspectBranch.Aurora=>.017f,_=>.037f
                },art.Power);
                edge=art.Path switch {
                    AspectBranch.Caldera=>1-square,AspectBranch.Daybreak=>rays,AspectBranch.Starfall=>trail,
                    AspectBranch.Eclipse=>Wave(3,.42f),AspectBranch.Briar=>thorn,
                    AspectBranch.Lightning=>split,AspectBranch.Orchard=>petals,_=>Wave(ribs)
                };
                rib=art.Family switch {
                    Aspect.Fire=>heat,Aspect.Frost=>periodic,Aspect.Bloom=>pearl,
                    Aspect.Storm=>arcs,Aspect.Moon=>brim,_=>blades
                };
            }
        }

        void SculptMantle(int s,float rank,int index,Func<Vector3,Vector3> fit,
            float end,float span,float arc,float fan)
        {
            const int sections=160,sides=32;
            var art=new SurfaceArt(genes,Trait.MantleFins);
            bool polar=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            float mature=Ease(.2f,1,rank);
            int ribs=genes[Trait.MantleFins]+1;
            float size=genes.Scale(Modifier.FinLength)*(.767f+1.496f*rank);
            float bank=HasLegs?.52f:1;
            float wake=Min(span,1.75f)*.56f*bank;
            float wind=art.Path is AspectBranch.Eclipse or AspectBranch.Phoenix?10:6.1f;
            float sway=size*.098f*bank;
            float sweep=.303f+.068f*genes[Modifier.FinSweep];
            Skin Bind(float t,float u)
            {
                float z=end-span*(1-t);
                float ray=t*(FinRays-1);
                int id=Min(FinRays-2,FloorToInt(ray));
                int root=finRays[index,id],tip=finRays[index,id+1];
                return u<.09f?new Skin(body,hip,Lerp(Backbone(z).T,1,Ease(.021f,.09f,u))):
                    u<.22f?new Skin(hip,root,Ease(.09f,.22f,u)):new Skin(root,tip,ray-id);
            }
            int first=mesh.Count;
            for(int i=0;i<=sections;i++)
            {
                float t=i/(float)sections;
                var section=new MantleStation(art,t,ribs);
                var edge=Surface(end-span*(1-t),arc);
                float seam=Min(.192f,Abs(edge.x)*.351f);
                float sine=Max(0,Sin(PI*t));
                float ripple=Sin(t*Tau*ribs);
                float reach=size*Pow(sine,.76f)*(.657f+.948f*t);
                float overhang=fan*(.091f*sine-.434f*Sin(Tau*t));
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*Tau/sides;
                    float u=.5f+.5f*Cos(a);
                    float k=art.Grow(u),q=art.At(u);
                    float crest=Lerp(section.rib,section.edge,q);
                    float native=u*(1+mature*(.114f*ripple+.149f*Cos(Tau*t))*u);
                    float breadth=Lerp(native,u*section.form.x,k);
                    float lip=Ease(.66f,1,u);
                    float bend=.258f*Sin(t*PI*1.97f)*u+.136f*u*u+
                        mature*.187f*sine*u*u*Cos(t*Tau*ribs);
                    float curl=art.Path switch {
                        AspectBranch.Snowfall=>.51f*u-.67f*lip,
                        AspectBranch.Glacier=>.22f*Abs(2*u-1),
                        AspectBranch.Caldera=>.09f*Ease(.48f,.56f,u)-.15f*lip,
                        AspectBranch.Orchard=>.32f*lip-.34f*Sin(PI*u),
                        AspectBranch.Tempest=>.37f*Sin(5.8f*u+2*t),
                        AspectBranch.Aurora=>.3f*Sin(Tau*(u-2*t)),
                        AspectBranch.Eclipse=>.2f*Sin(6*u-7*t),
                        _=>.086f*Sin(8*u+11*t)
                    };
                    float y=Lerp(bend,(section.form.y+.17f*Sin(PI*u)+q*curl)*size*bank*u*Pow(sine,.58f),k);
                    float z=sweep*sine*Lerp(native,u,k)+wake*k*section.form.z*u*u*Sqrt(sine);
                    if(art.Path is AspectBranch.Eclipse or AspectBranch.Briar)
                    {
                        breadth-=q*lip*.078f*crest;
                        z+=q*lip*.105f*crest*wake;
                    }
                    float relief=Lerp(.096f,size*section.depth*(.61f+.58f*crest),k);
                    y+=relief*Sqrt(sine)*Sin(a);
                    var pt=fit(edge+new Vector3(s*(reach*breadth-seam),y,z));
                    pt.z+=overhang*Ease(.08f,1,u);
                    var nativeColor=Mix(Colors.Base,Colors.Belly,.546f*Ease(.409f,.976f,u));
                    nativeColor=Mix(nativeColor,Colors.Accent,mature*Ease(.51f,.87f,u)*(.57f+.364f*ripple));
                    nativeColor=Mix(nativeColor,Colors.Ink,mature*Ease(.92f,.998f,u)*.78f);
                    float trim=Ease(.955f,1,u);
                    float vein=Pow(.5f+.5f*Cos((ribs*t+.08f*Sin(8*u))*Tau),6);
                    float dye=.09f+.26f*u+.34f*crest+.15f*vein+.18f*lip+.13f*trim;
                    float line=Pow(.5f+.5f*Cos(28*t+u*7+Sin(10*t+13*u)),5);
                    float stain=art.Path switch {
                        AspectBranch.Caldera=>.12f+.22f*vein+.69f*crest*lip+.56f*line,
                        AspectBranch.Glacier=>.24f+.46f*Abs(2*PingPong(7*t+u*1.3f,1)-1)+.27f*lip,
                        AspectBranch.Orchard=>.13f+.51f*u+.17f*crest+.25f*trim+.21f*vein,
                        AspectBranch.Briar=>.12f+.19f*vein+.47f*crest+.17f*lip,
                        AspectBranch.Lightning=>.09f+.7f*line+.24f*u+.39f*trim,
                        AspectBranch.Aurora=>.47f+.28f*Sin(15*t+4*u)+.19f*lip,
                        AspectBranch.Eclipse=>.065f+.16f*line+.57f*trim+.23f*lip,
                        AspectBranch.Starfall=>.12f+.68f*crest*Pow(u,2)+.34f*line+.22f*trim,
                        _=>dye
                    };
                    var colour=art.Paint(Lerp(dye,stain,q));
                    // Branches, shafts and luminous striations fan out
                    // with the station spacing, even when the lip curls.
                    float rays=art.Path switch {
                        AspectBranch.Phoenix=>4*t-.18f,AspectBranch.Orchard=>5*t,
                        AspectBranch.Briar=>5*t,AspectBranch.Starfall=>4*t+.08f,
                        AspectBranch.Daybreak=>9*t+.5f,AspectBranch.Eclipse=>3*t+.42f,
                        _=>ribs*t+.12f*Sin(10*t+u*4)
                    };
                    float rib=Pow(.5f+.5f*Cos(Tau*rays+.57f*(1-u)),14);
                    float glint=Ease(.05f,.57f,u)*(1-.69f*lip)*rib;
                    float accent=art.Path switch {
                        AspectBranch.Caldera or AspectBranch.Tempest or AspectBranch.Snowfall=>.05f,
                        AspectBranch.Aurora or AspectBranch.Eclipse=>.16f,_=>.49f
                    };
                    colour=Mix(colour,art.Light,glint*Lerp(.25f,accent,q));
                    mesh.Point(pt,Mix(nativeColor,colour,k),Bind(t,u),Finish.Petal,2*t-1,Sin(a),u);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
                DetailRange(start,polar?Detail.SideFilm:Detail.Side,t*wind,sway);
            }

            // Trace the actual margin, sampling its skin weights and
            // wave phase so the fine rim never lifts off during a jet.
            int border=mesh.Count;
            const int tube=6;
            float trimSize=polar?.004f:art.Path switch {
                AspectBranch.Caldera or AspectBranch.Tempest=>.016f,
                AspectBranch.Eclipse or AspectBranch.Starfall=>.012f,_=>.009f
            };
            var piping=art.Paint(art.Path==AspectBranch.Eclipse?.67f:art.Path==AspectBranch.Caldera?.44f:.94f);
            Vector3 Rim(float t)
            {
                float f=t*sections;
                int i=Min(sections-1,(int)f);
                return Vector3.Lerp(mesh.Position(first+i*sides),mesh.Position(first+(i+1)*sides),f-i);
            }
            mesh.Tube(Rim,t=>Vector2.one*(size*trimSize*art.Strength*Sin(PI*t)),
                t=>piping,t=>Bind(t,1),Finish.Enamel,sections,tube,Vector3.up);
            SurfaceRange(border,Detail.SideEdge,i=>new Vector4(0,1,wind*((i-border)/tube)/sections,sway));
        }
    }
}
