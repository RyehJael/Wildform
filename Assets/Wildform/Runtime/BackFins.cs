using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // An ordinary dorsal has one stiff socket. The long base of a sickle
        // follows the moving waterline all the way from forefoot to heel.
        void CarveDorsal(float at,Vector3 seat,float heightFin,float chord,float inset,
            bool whale=false,bool small=false)
        {
            var a=new SurfaceArt(genes,Trait.DorsalFin);
            float thickness=whale?.276f*heightFin:small?.123f*heightFin:.112f;
            float start=whale?.6265f:.5f;
            float advance=small?.38f*heightFin:whale?1.18f*heightFin:.083f+.67f*L(Trait.DorsalFin);
            float Root(float u)=>at+chord*(u-start);
            Vector3 Shape(float u,float t)
            {
                var q=whale?FinContours.Sickle(a,u,t):FinContours.Keel(a,u,t);
                // The root stays planted while the high part tapers. Narrow
                // the chord at equal heights to preserve deep notches.
                float crown=whale?1.9f:1.15f;
                float grow=a.Grow(t);
                float w=1-.35f*Clamp01(q.y/crown);
                float bend=q.z*heightFin+chord*(u-start)*(w-1);
                float natural=advance*t*t-chord*(u-start)*(1-Pow(1-t,.63f));
                float origin=Root(u);
                float rise=whale?Lerp(Surface(origin,PI*.5f).y,seat.y,Ease(.095f,.87f,t)):seat.y;
                return new Vector3(q.x*heightFin*grow,rise-inset+heightFin*Lerp(t,q.y,grow),
                    origin+Lerp(natural,bend,grow));
            }
            Skin Bind(float u)=>Backbone(whale?Root(u):at);
            WovenFin(a,Shape,Bind,small?4:whale?9:7,thickness,heightFin,at,hydrofoil:true,small:small);
        }

        void RibbedSail(Func<float,float,Vector3> rib,Func<float,Skin> bind,int count,float rank)
        {
            var a=new SurfaceArt(genes,Trait.Sail);
            float span=.344f+.42f*rank;
            float h=span*genes.Scale(Modifier.BackHeight);
            float w=genes.Scale(Modifier.BackWidth);
            float sweep=.044f*genes[Modifier.BackSweep];
            Vector3 Shape(float u,float t)
            {
                var q=FinContours.Sail(a,u,t,count);
                float flute=.023f*Sin(u*PI*count)*t;
                var target=rib(u,0)+new Vector3((q.x+flute)*w,h*q.y,span*w*q.z+sweep*q.y*q.y);
                return Vector3.Lerp(rib(u,t),target,a.Grow(t));
            }
            WovenFin(a,Shape,bind,count,.035f*w,h,0);
        }

        void FlowingVeil(Func<float,float,Vector3> ray,Func<float,Skin> bind,
            float sign,float depth,float reach,float rank)
        {
            var a=new SurfaceArt(genes,Trait.VeilFins);
            float h=genes.Scale(Modifier.BackHeight)*depth;
            float w=genes.Scale(Modifier.BackWidth);
            float sweep=.057f*genes[Modifier.BackSweep];
            int count=4+2*genes[Trait.VeilFins];
            Vector3 Shape(float u,float t)
            {
                var q=FinContours.Veil(a,u,t,sign);
                float folds=(.009f+.019f*rank)*Sin(PI*count*u)*t;
                var target=ray(u,0)+new Vector3((q.x+folds)*w*depth,
                    h*sign*q.y,reach*w*q.z+sweep*q.y*q.y);
                return Vector3.Lerp(ray(u,t),target,a.Grow(t));
            }
            WovenFin(a,Shape,bind,count,.021f*w,h,sign,ventral:sign<0,veil:true);
        }

        // Both faces, their central keel and all the raised veins share one
        // sampled lattice. The vein follows the actual triangles beneath it,
        // including the same joints and the same phase of the travelling wave.
        void WovenFin(SurfaceArt a,Func<float,float,Vector3> shape,Func<float,Skin> bind,
            int ribs,float thickness,float size,float phase,
            bool hydrofoil=false,bool small=false,bool veil=false,bool ventral=false)
        {
            bool polar=a.Path==AspectBranch.Aurora && a.Power>=.4f;
            float stiffness=a.Family==Aspect.Frost?1-.5f*a.Strength:1;
            float sway=(hydrofoil?.089f:veil?.096f:.134f)*size*stiffness;
            float cycles=hydrofoil?4.32f:veil?6.49f:8.12f;
            int rows=small?15:hydrofoil?32:26;
            int cols=ribs*(small?10:hydrofoil?12:veil?7:9);
            int stride=rows+1;
            int first=mesh.Count;
            Vector4 Wave(float u,float t)=>new(0,t,phase+cycles*u,sway);
            for(int j=0;j<=cols;j++)
            {
                float u=j/(float)cols;
                var skin=bind(u);
                float camber=hydrofoil?Sqrt(4*u*(1-u))*(1.34f-.71f*u):Min(1,Min(u,1-u)*cols);
                float channel=Abs(Sin(PI*ribs*u));
                float flute=(1-channel)*(.18f+a.Strength*.42f);
                for(int i=0;i<=rows;i++)
                {
                    float t=i/(float)rows;
                    var p=shape(u,t);
                    float billow=a.Path switch {
                        AspectBranch.Caldera=>.52f*channel,
                        AspectBranch.Glacier=>.82f*Abs(2*PingPong(t*3+u*8,1)-1),
                        AspectBranch.Orchard=>1.16f*Sin(PI*t),
                        AspectBranch.Tempest=>2.26f*channel*Sin(PI*t),
                        AspectBranch.Eclipse=>-.27f*channel,
                        _=>0
                    };
                    float taper=hydrofoil?Pow(1-t,.59f):1-t*t*t;
                    float width=thickness*camber*taper*(.86f+flute+billow*a.At(t));
                    Color tone=FinMarbling(a,u,t,ribs,channel,veil);
                    if(!veil && !hydrofoil && (a.Family==Aspect.Fire || a.Path==AspectBranch.Starfall))
                    {
                        float pulse=.5f+.5f*Cos(24*t-16*u+Sin(34*u));
                        tone=a.RadiantWeb(tone,t,channel,pulse);
                    }
                    var facing=Vector3.right*width;
                    mesh.Point(p+facing,tone,skin,Finish.Petal,u,t,t);
                    mesh.Point(p-facing,tone,skin,Finish.Petal,u,t,t);
                    if(j==0 || i==0)continue;
                    int d=mesh.Count-2;
                    for(int face=0;face<2;face++)
                    {
                        int tip=d+face,baseRow=tip-2*stride;
                        if((face==0)!=ventral)
                        {
                            mesh.Tri(baseRow-2,baseRow,tip-2);
                            mesh.Tri(baseRow,tip,tip-2);
                        }
                        else
                        {
                            mesh.Tri(baseRow-2,tip-2,baseRow);
                            mesh.Tri(baseRow,tip-2,tip);
                        }
                    }
                }
            }
            SurfaceRange(first,polar?Detail.BackFilm:Detail.Back,i=>{
                var uv=mesh.Parameters(i);
                return Wave(uv.x,uv.y);
            });

            // Barycentric lookup on the two triangles in a cell. This keeps
            // inlaid threads on a toothed edge even on a tiny finlet.
            Vector3 At(Vector2 uv,int face)
            {
                float x=Clamp01(uv.x)*cols,y=Clamp01(uv.y)*rows;
                int j=Min((int)x,cols-1),i=Min((int)y,rows-1);
                int index=first+2*(j*stride+i)+face;
                var left=mesh.Position(index+2);
                var right=mesh.Position(index+2*stride);
                x-=j;y-=i;
                if(x+y<=1)return mesh.Position(index)*(1-x-y)+left*y+right*x;
                return mesh.Position(index+2*stride+2)*(x+y-1)+left*(1-x)+right*(1-y);
            }
            float scale=small?.007f:hydrofoil?.014f:veil?.011f:.017f;
            float line=scale*(.63f+.37f*a.Strength);
            void Trace(Func<float,Vector2> uv,int face,int count,float width,Color from,Color to,bool edge=false)
            {
                int start=mesh.Count;
                const int sides=6;
                mesh.Tube(t=>At(uv(t),face),t=>Vector2.one*width*(edge?.58f+.42f*Sin(PI*t):1-.89f*t*t),
                    t=>Mix(from,to,t),t=>bind(uv(t).x),Finish.Petal,count,sides);
                int endOfRings=start+(count+1)*sides;
                SurfaceRange(start,Detail.BackEdge,i=>{
                    // Tubes can omit the end cap on a fine taper. The
                    // last cap always belongs to the unpinched root here.
                    float f=i<endOfRings?mesh.Parameters(i).w:i<mesh.Count-sides-1?1:0;
                    var c=uv(f);
                    return Wave(c.x,c.y);
                });
            }
            bool volcanic=a.Path==AspectBranch.Caldera;
            bool foliage=a.Family==Aspect.Bloom;
            bool bolt=a.Path==AspectBranch.Lightning;
            bool hushed=a.Path is AspectBranch.Briar or AspectBranch.Eclipse or AspectBranch.Starfall;
            var lit=a.Paint(hushed?.78f:.946f);
            var baseInk=Mix(Colors.Ink,a.Paint(volcanic?.628f:.252f),a.Strength);
            var seam=a.Paint(hushed?.489f:.692f);
            if(!veil && !hydrofoil && a.Path==AspectBranch.Starfall)
            {
                seam=Mix(seam,Hex(0xdd7049),a.Power);
                lit=Mix(lit,Hex(0xffecae),a.Power);
            }
            if(!polar)
                Trace(u=>new Vector2(u,1),0,cols,line,volcanic?a.Body:seam,lit,true);
            if(small)return;
            if(!hydrofoil)
            {
                Trace(t=>new Vector2(0,t),0,rows,line*1.64f,baseInk,lit);
                Trace(t=>new Vector2(1,t),0,rows,line*.97f,baseInk,seam);
            }
            // Each line belongs to the web. Frost cuts oblique facets.
            // In a leaf the short veins grow out and forward from the midrib.
            for(int face=0;face<=1;face++)
            for(int j=1;j<ribs;j++)
            {
                float u=j/(float)ribs;
                bool primary=j%2==1;
                float rise=primary?.998f:.69f+.19f*Cos(j*1.52f);
                float shift=a.Strength/ribs;
                float Drift(float t)
                {
                    float f=a.Family switch {
                        Aspect.Fire=>.33f*Sin(7*t+j),
                        Aspect.Frost=>.66f*(t-.59f),
                        Aspect.Bloom=>.22f*Sin(PI*t),
                        Aspect.Storm=>.48f*Sin(6*t+j),
                        Aspect.Moon=>-.32f*Sin(4*t+j),
                        _=>.62f*(.5f-u)*(1-t)
                    };
                    if(bolt)f=Lerp(f,.76f*(PingPong(6*t+j*.72f,1)-.5f),a.Power);
                    if(volcanic)f=Lerp(f,.43f*(PingPong(4*t+j*.77f,1)-.5f),a.Power);
                    return u+f*shift;
                }
                float ray=line*(primary?.734f:.459f);
                if(volcanic)ray*=Lerp(1,primary?1.81f:.74f,a.Power);
                Color tip=primary?lit:seam;
                Trace(t=>new Vector2(Drift(t*rise),t*rise),face,rows,ray,baseInk,tip);
                if(!primary || a.Strength<.4f)continue;
                if(foliage || bolt || a.Family==Aspect.Frost || volcanic)
                {
                    int count=foliage?3:volcanic?1:2;
                    for(int k=0;k<count;k++)
                    {
                        float fork=.22f+.199f*k;
                        float direction=k%2==0?1:-1;
                        float end=Min(.98f,fork+.163f+.124f*a.Strength);
                        Trace(t=>new Vector2(Drift(fork)+direction*.743f*shift*t,
                            Lerp(fork,end,foliage?t*t:t)),face,9,ray*.58f,seam,tip);
                    }
                }
            }
        }

        Color FinMarbling(SurfaceArt a,float u,float t,int ribs,float channel,bool veil)
        {
            float fiber=u*ribs*PI;
            float mist=.5f+.5f*Cos(21*u+9*t+Sin(17*t-4*u));
            float edge=Ease(.807f,1,t);
            float cut=Abs(2*PingPong(u*ribs+t*2,1)-1);
            float wash=a.Family switch {
                Aspect.Fire=>.174f+.37f*t+.26f*mist+.13f*edge,
                Aspect.Frost=>.26f+.326f*t+.24f*cut+.14f*edge,
                Aspect.Bloom=>.196f+.36f*t+.18f*channel+.087f*mist,
                Aspect.Storm=>.15f+.208f*mist+.32f*edge+.16f*channel,
                Aspect.Moon=>.26f+.28f*t+.22f*mist+.16f*edge,
                _=>.18f+.42f*t+.277f*channel+.11f*edge
            };
            float layer=a.Path switch {
                AspectBranch.Phoenix=>.18f+.37f*t+.28f*channel+.15f*Cos(17*t+fiber),
                AspectBranch.Caldera=>.16f+.135f*channel+.11f*mist+.446f*Pow(1-channel,2)+.22f*edge,
                AspectBranch.Glacier=>.19f+.28f*t+.38f*cut+.08f*channel,
                AspectBranch.Snowfall=>.38f+.34f*mist+.16f*t+.24f*edge,
                AspectBranch.Orchard=>.26f+.327f*t+.17f*channel+.23f*edge,
                AspectBranch.Briar=>.114f+.27f*t+.24f*cut+.13f*mist,
                AspectBranch.Tempest=>.114f+.28f*mist+.152f*channel+.21f*t+.176f*edge,
                AspectBranch.Lightning=>.123f+.18f*cut+.19f*mist+.48f*edge,
                AspectBranch.Aurora=>.388f+.251f*mist+.24f*channel,
                AspectBranch.Eclipse=>.084f+.172f*mist+.091f*channel+.369f*edge,
                AspectBranch.Daybreak=>.22f+.326f*t+.31f*channel+.22f*edge,
                AspectBranch.Starfall=>.109f+.12f*mist+.24f*t+.406f*Pow(channel,4),
                _=>wash
            };
            Color pigment=a.Paint(Lerp(wash,layer,a.At(t)));
            if(a.Path==AspectBranch.Orchard)
                pigment=Mix(pigment,Hex(0x346b39),a.Power*Ease(.34f,.12f,t));
            var baseColor=Mix(Colors.Base,Colors.Accent,veil?.7f*channel:.17f*t);
            return Mix(baseColor,pigment,a.Grow(t));
        }

        // Pelvic feelers are jointed ribbons. Their free ends follow the
        // vocabulary of the two fins above, down to the cross section.
        void PelvicSilk(Func<float,Vector3> silk,Func<float,Skin> bind,int side,float drop)
        {
            var a=new SurfaceArt(genes,Trait.VeilFins);
            int first=mesh.Count;
            Vector3 Cord(float t)
            {
                float roll=Sin(8*t+side*.41f);
                Vector2 curl=a.Family switch {
                    Aspect.Fire=>new(.086f*roll,.192f*Sin(9*t)),
                    Aspect.Frost=>new(.035f*t,-.166f*t),
                    Aspect.Bloom=>new(.142f*Sin(PI*t),-.27f*Sin(PI*t)),
                    Aspect.Storm=>new(.127f*Cos(7*t),.124f*Sin(9*t)),
                    Aspect.Moon=>new(.087f*roll,.312f*t*t),
                    _=>new(.149f*t,-.14f*Sin(PI*t))
                };
                Vector2 target=a.Path switch {
                    AspectBranch.Phoenix=>new(.221f*Sin(5*t),.38f*t*t),
                    AspectBranch.Caldera=>new(.06f*roll,-.16f*Sin(5*t)),
                    AspectBranch.Glacier=>new(.23f*t,-.25f*t),
                    AspectBranch.Snowfall=>new(.147f*roll,.16f*t),
                    AspectBranch.Orchard=>new(.142f*Sin(PI*t),.105f*roll),
                    AspectBranch.Briar=>new(.137f*roll,-.41f*t*t),
                    AspectBranch.Tempest=>new(.188f*Cos(10*t),.237f*Sin(9*t)),
                    AspectBranch.Lightning=>new(.087f*t,.24f*PingPong(t*6,1)),
                    AspectBranch.Aurora=>new(.147f*roll,.56f*t),
                    AspectBranch.Eclipse=>new(.097f*Sin(9*t),.361f*Sin(6*t)),
                    AspectBranch.Daybreak=>new(.281f*t,-.3f*t),
                    AspectBranch.Starfall=>new(.057f*Sin(8*t),.29f*t),
                    _=>curl
                };
                var d=Vector2.Lerp(curl,target,a.At(t));
                float lift=a.Path switch {
                    AspectBranch.Eclipse=>.372f*Pow(t,5),
                    AspectBranch.Briar=>.21f*Pow(t,4),
                    AspectBranch.Starfall=>-.15f*t,
                    _=>0
                };
                return silk(t)+new Vector3(side*d.x,lift*a.Power,d.y)*(drop*t*a.Grow(t));
            }
            Vector2 Section(float t)
            {
                float ribs=Abs(Sin(4*PI*t));
                float width=a.Family switch {
                    Aspect.Fire=>.023f+.065f*Sin(PI*t),Aspect.Frost=>.076f-.026f*t,
                    Aspect.Bloom=>.027f+.096f*Rounded((t-.691f)/.193f),Aspect.Storm=>.04f+.037f*ribs,
                    Aspect.Moon=>.033f+.05f*t,_=>.094f-.041f*t
                };
                float shape=a.Path switch {
                    AspectBranch.Phoenix=>.029f+.094f*Sin(PI*t),
                    AspectBranch.Caldera=>.062f+.028f*ribs,
                    AspectBranch.Glacier=>.094f-.064f*t,
                    AspectBranch.Snowfall=>.066f+.039f*Lerp(0,ribs,t),
                    AspectBranch.Orchard=>.027f+.134f*Rounded((t-.777f)/.127f),
                    AspectBranch.Briar=>.039f+.079f*Pow(ribs,7),
                    AspectBranch.Tempest=>.059f+.031f*Sin(8*t),
                    AspectBranch.Lightning=>.029f,
                    AspectBranch.Aurora=>.051f+.11f*t,
                AspectBranch.Eclipse=>.093f*Pow(1-t,.49f),
                    AspectBranch.Daybreak=>.027f+.057f*Sin(PI*t),
                    AspectBranch.Starfall=>.013f+.046f*Rounded((t-.874f)/.06f),
                    _=>width
                };
                return new Vector2(.022f,Lerp(.048f,Lerp(width,shape,a.At(t)),a.Grow(t)))*
                    (drop*Pow(1-t*t,.58f));
            }
            mesh.Tube(Cord,Section,t=>a.Paint(.29f+.65f*t),bind,Finish.Petal,46,10,
                Vector3.right,0,(t,r)=>Mix(Colors.Glow,a.Paint(.216f+.48f*t+.28f*Pow(Abs(Sin(r)),4)),a.Grow(t)));
            DetailRange(first,a.Path==AspectBranch.Aurora&&a.Power>=.4f?Detail.BackFilm:Detail.Back,
                side+2.73f,.065f*drop);
        }
    }
}
