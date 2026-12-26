using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep both sides, the longitudinal rays and the moving rim on
        // the same web. The short strip at the operculum stays buried.
        void SculptFan(Func<float,float,Vector3> native,Func<float,float,Skin> bind,
            int side,int rays,float length,float reef)
        {
            var art=new SurfaceArt(genes,Trait.Fins);
            bool compact=Has(Trait.PuffBody);
            bool polar=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            bool dark=art.Path is AspectBranch.Eclipse or AspectBranch.Briar;
            bool rock=art.Path==AspectBranch.Caldera;
            const int rows=24, step=12, stride=rows+1;
            int cols=rays*step;
            float sway=length*(compact?.079f:reef>0?.13f:.114f);
            float wind=compact?4.2f:reef>0?7.8f:5.7f;
            Vector4 Phase(float u,float t)=>new(0,t,u*wind,sway);
            // On short bodies a large pennant can pass close to the tail.
            // Project the growth outwards at small sizes, retaining the
            // height of the upper lobe and space to stroke with the legs.
            float room=HasLegs?.59f:1;
            float keel=L(Trait.DiscBody);
            var transverse=new Vector3(.79f*side,0,-.59f);
            int first=mesh.Count;
            for(int j=0;j<=cols;j++)
            {
                float u=j/(float)cols;
                var cuff=native(u,0);
                float ridge=Cos(2*PI*u*rays);
                for(int i=0;i<=rows;i++)
                {
                    float t=i/(float)rows;
                    var sector=new FanSector(u,t,rays);
                    var radial=sector.Broad(art);
                    if(reef>0)radial=Vector3.Lerp(radial,compact?sector.Round(art):sector.Tall(art),reef);
                    float growth=art.Grow(t);
                    float scale=t*Ease(0,.28f,t);
                    float open=Ease(.015f,.23f,t)*growth;
                    // A disc's very shallow socket leaves the long rays
                    // close to the upright fins during a bank. Cant the
                    // high and low lobes outwards, preserving their span.
                    if(keel>0)
                    {
                        float reach=Max(0,.79f*Abs(radial.y)+.18f*t-radial.x)*keel;
                        radial.x+=.78f*reach;
                        radial.y-=Sign(radial.y)*.43f*reach;
                    }
                    radial.x=side*(Max(radial.x,.34f*t)+.043f*ridge*scale);
                    if(radial.y<0)radial.y*=room;
                    radial.z*=room;
                    var centre=Vector3.Lerp(native(u,t),cuff+length*radial,open);
                    float facet=art.Family==Aspect.Frost?.034f:.012f;
                    float pleat=1+.42f*ridge;
                    float tissue=art.Path==AspectBranch.Tempest?.092f:
                        art.Path==AspectBranch.Caldera?.069f:art.Path==AspectBranch.Orchard?.045f:facet;
                    var thickness=transverse*(length*Sin(PI*t)*Sin(PI*u)*pleat*
                        Lerp(facet,tissue,art.At(t))*growth);
                    Color dye=FanPigment(art,u,t,rays,ridge);
                    var skin=bind(u,t);
                    mesh.Point(centre+thickness,dye,skin,Finish.Petal,u,t,t);
                    mesh.Point(centre-thickness,dye,skin,Finish.Petal,u,t,t);
                    if(j==0 || i==0)continue;
                    // Looking down the right-hand fin, root-to-tip crosses
                    // the top-to-bottom ray order towards the outer face.
                    for(int face=0;face<=1;face++)
                    {
                        int end=mesh.Count-2+face, prev=end-2*stride;
                        if((face==0)==(side>0))
                        {
                            mesh.Tri(prev-2,prev,end-2);
                            mesh.Tri(end-2,prev,end);
                        }
                        else
                        {
                            mesh.Tri(prev-2,end-2,prev);
                            mesh.Tri(end-2,end,prev);
                        }
                    }
                }
            }
            SurfaceRange(first,polar?Detail.SideFilm:Detail.Side,i=>{
                var uv=mesh.Parameters(i);
                return Phase(uv.x,uv.y);
            });

            // Each strengthening ray follows a sampled meridian. Give
            // the back face its own rib only when the web is thick.
            Vector3 OnWeb(int col,float t,int face)
            {
                float station=t*rows;
                int i=Min(rows-1,(int)station);
                int idx=first+2*(col*stride+i)+face;
                return Vector3.Lerp(mesh.Position(idx),mesh.Position(idx+2),station-i);
            }
            var bone=Mix(Colors.Base,art.Paint(rock?.64f:.23f),art.Strength);
            var endColor=art.Paint(dark?.76f:rock?.93f:.96f);
            float weight=length*(.024f-.007f*reef);
            int faces=rock || art.Path is AspectBranch.Glacier or AspectBranch.Tempest?2:1;
            for(int j=0;j<=rays;j++)
            for(int face=0;face<faces;face++)
            {
                if(face==1 && (j==0 || j==rays))continue;
                int col=step*j;
                float u=j/(float)rays;
                float r=weight*(j==0 || j==rays?1.13f:j%2==0?.89f:.62f);
                if(polar)r*=.46f;
                if(rock)r*=1+.62f*art.Power;
                int start=mesh.Count;
                mesh.Tube(t=>OnWeb(col,t,face),t=>Vector2.one*r*(1-.88f*t*t),
                    t=>Mix(bone,endColor,t),t=>bind(u,t),Finish.Enamel,rows,7,transverse);
                const int rim=(rows+1)*7;
                SurfaceRange(start,Detail.SideEdge,i=>{
                    int k=i-start;
                    float t=k<rim?(k/7)/(float)rows:i<mesh.Count-8?1:0;
                    return Phase(u,t);
                });
            }
        }

        Color FanPigment(SurfaceArt art,float u,float t,int rays,float ridge)
        {
            float fold=.5f+.5f*ridge;
            float lip=Ease(.84f,1,t);
            float grain=.5f+.5f*Cos(15*t+17*u+2*Sin(8*u-9*t));
            float cut=Abs(2*PingPong(u*rays+1.9f*t,1)-1);
            float streak=Pow(fold,3);
            float ribs=.5f+.5f*Sin(rays*PI*4*u);
            float heat=.21f+.23f*grain+.34f*t+.23f*fold;
            float colour=art.Family switch {
                Aspect.Fire=>heat+.19f*lip,
                Aspect.Frost=>.21f+.31f*cut+.27f*t+.17f*ribs,
                Aspect.Bloom=>.18f+.34f*t+.31f*fold+.11f*grain,
                Aspect.Storm=>.16f+.24f*grain+.29f*lip+.21f*streak,
                Aspect.Moon=>.19f+.17f*grain+.39f*t+.28f*lip,
                _=>.19f+.39f*t+.23f*ribs+.15f*lip
            };
            float next=art.Path switch {
                AspectBranch.Phoenix=>heat+.16f*Sin(17*t+u*rays*4),
                AspectBranch.Caldera=>.11f+.12f*t+.13f*grain+.54f*streak+.17f*lip,
                AspectBranch.Glacier=>.14f+.5f*cut+.21f*t+.19f*streak,
                AspectBranch.Snowfall=>.42f+.28f*grain+.18f*fold+.17f*lip,
                AspectBranch.Orchard=>.27f+.35f*fold+.18f*t+.23f*lip,
                AspectBranch.Briar=>.19f+.23f*cut+.21f*streak+.16f*lip,
                AspectBranch.Tempest=>.22f+.28f*t+.21f*grain+.18f*lip,
                AspectBranch.Lightning=>.14f+.24f*fold+.16f*cut+.48f*streak,
                AspectBranch.Aurora=>.31f+.26f*grain+.21f*fold+.21f*t,
                AspectBranch.Eclipse=>.08f+.21f*grain+.39f*streak+.27f*lip,
                AspectBranch.Daybreak=>.22f+.36f*t+.25f*fold+.21f*ribs,
                _=>.12f+.23f*grain+.57f*streak+.17f*lip
            };
            Color dye=art.Paint(Lerp(colour,next,art.At(t)));
            if(art.Path==AspectBranch.Orchard)
                dye=Mix(dye,Hex(0x518235),art.Power*(1-Ease(.16f,.37f,t)));
            return Mix(Mix(Colors.Accent,Colors.Glow,Ease(.38f,1,t)),dye,art.Grow(t));
        }

        // One radial sector of a pectoral fan. Open the fan by changing
        // the angle of adjoining rays and the extent of web between them.
        // A deep cleft is continuous all the way down to the same cuff.
        readonly struct FanSector
        {
            readonly float u,t,arc,fold,crest,peak,step,bow,upper,lower,flame,bolt;
            public FanSector(float u,float t,int rays)
            {
                this.u=u;
                this.t=t;
                arc=1-2*u;
                fold=Cos(2*PI*rays*u);
                crest=Abs(Sin(PI*rays*u));
                peak=1-2*Abs(Repeat(u*rays+.5f,1)-.5f);
                step=Ease(.28f,.51f,peak);
                bow=Max(0,Sin(PI*u));
                upper=Ease(.59f,0,u);
                lower=Ease(.36f,1,u);
                flame=Sin(8.3f*t-7.5f*u);
                bolt=2*PingPong(3.27f*t,1)-1;
            }

            // A smooth arc leads to the cut edge. Lift follows the hinge,
            // roll changes the depth of pleating across the paired fins.
            Vector3 Spread(float extent,float tilt,float aperture,float roll,float lift=0,float trail=0,float turn=0)
            {
                float r=t*Lerp(1,extent,t*(2-t));
                // Bend past the web at the actual reach of each ray, so
                // the fingers curl without smearing the gaps between them.
                float angle=arc*aperture+tilt-turn*r*r;
                float breadth=r*(.44f+.28f*Cos(angle)+roll);
                return new Vector3(breadth,r*Sin(angle)+t*lift,r*(Cos(angle)+trail));
            }

            // The ordinary web sweeps out from an oblique shoulder.
            // Raked flames and frost fracture the margin on opposing axes.
            public Vector3 Broad(SurfaceArt art)
            {
                var shape=art.Family switch {
                    Aspect.Fire=>Spread(1.04f+.44f*upper-.38f*crest,.39f,.84f,.09f*flame,
                        .22f*flame+.33f*t*t,.12f*bow),
                    Aspect.Frost=>Spread(1.09f+.35f*peak-.41f*u,.19f,1.34f,.05f*peak,-.17f*lower),
                    Aspect.Bloom=>Spread(.77f+.66f*bow-.19f*crest*crest,.18f,.92f,.16f*bow+.075f*fold,
                        .12f*Sin(5*t),-.24f*bow),
                    Aspect.Storm=>Spread(1.34f-.67f*bow+.18f*Cos(14*u),.25f,.71f,.19f*flame,
                        .31f*Sin(8.4f*t)-.12f*lower,.22f),
                    Aspect.Moon=>Spread(1.74f-1.19f*bow,-.04f,.84f,.11f*arc,
                        .21f*upper-.11f*lower,.32f*t*t),
                    _=>Spread(1.13f+.31f*bow+.19f*step,.32f,1.12f,.13f*step,.13f*Sin(PI*t),.06f*bow)
                };
                return art.Path==AspectBranch.None?shape:Vector3.Lerp(shape,art.Path switch {
                    AspectBranch.Phoenix=>Spread(1.78f-.81f*u-.56f*crest,.27f,.48f,.05f*fold,
                        .39f*t*t+.14f*flame,.45f*upper),
                    AspectBranch.Caldera=>Spread(.9f+.16f*step-.17f*Cos(6*PI*u),.13f,.92f,
                        .18f*step+.13f*bow,-.14f*bow,-.22f*bow),
                    AspectBranch.Glacier=>Spread(.87f+.62f*bow+.36f*step,.51f,.72f,.17f*step,
                        .09f*peak,.14f*peak),
                    AspectBranch.Snowfall=>Spread(.9f+.43f*lower+.19f*crest,-.03f,1.19f,
                        .07f*fold,.31f*Sin(PI*t)-.39f*t*t,.17f*upper),
                    AspectBranch.Orchard=>Spread(1.22f+.24f*bow-.39f*Pow(crest,5),.06f,1.28f,
                        .26f*fold+.05f,.14f*Sin(PI*t),-.11f*t),
                    AspectBranch.Briar=>Spread(.67f+.84f*Pow(peak,2),.42f,1.03f,
                        .21f*peak,.38f*t*t*peak,-.33f*peak*t*t),
                    AspectBranch.Tempest=>Spread(1.21f-.17f*Cos(6*PI*u),.08f,.96f,
                        .17f*Sin(6*PI*u+5*t),.14f*flame,.15f*Sin(PI*t)),
                    AspectBranch.Lightning=>Spread(1.75f-.74f*crest-.68f*u,.33f,.68f,
                        .14f*bolt,.35f*bolt+.11f*peak,.21f),
                    AspectBranch.Aurora=>Spread(1.47f-.37f*crest+.29f*lower,.24f,.49f,
                        .21f*Sin(5*t+15*u),.38f*Sin(7*t+1.8f*u),.28f),
                    AspectBranch.Eclipse=>Spread(.48f+(1.09f+.13f*Sin(16*u))*Pow(peak,2.05f),-.16f,1.05f,
                        .18f*flame,-.09f*t*t+.05f*Sin(11*t),.03f,.21f),
                    AspectBranch.Daybreak=>Spread(.89f+(.62f+.56f*upper)*peak,.55f,.98f,
                        .12f*peak,.2f*t,.08f*bow),
                    _=>Spread(.97f+.81f*Pow(peak,2)+.39f*lower,.08f,.54f,
                        .076f*flame,.28f*Sin(PI*t)-.41f*lower*t,.4f*t)
                },art.At(t));
            }

            // On an inflated flank the leading and trailing rays swing
            // out around the cheek. Keep the sweep short and the centre
            // cupped, with folds deep enough to read from the front.
            public Vector3 Round(SurfaceArt art)
            {
                float pad=Cos(6*PI*u);
                var shape=art.Family switch {
                    Aspect.Fire=>Spread(.78f+.38f*upper-.24f*crest,.57f,1.14f,
                        .26f+.11f*flame,.34f*t*t+.17f*flame),
                    Aspect.Frost=>Spread(.55f+.55f*peak+.19f*lower,.13f,1.42f,.29f+.1f*peak),
                    Aspect.Bloom=>Spread(.89f-.21f*pad+.13f*bow,.09f,1.38f,
                        .19f+.13f*pad,.18f*bow,-.21f*bow),
                    Aspect.Storm=>Spread(.78f+.29f*Cos(9*u),.24f,.69f,.31f+.14f*flame,
                        .29f*Sin(9*t),.43f*bow),
                    Aspect.Moon=>Spread(1.26f-.88f*bow,.04f,.91f,.32f,-.22f*lower,.36f*t*t),
                    _=>Spread(.98f+.14f*fold,.04f,1.6f,.23f+.21f*bow,.08f*step)
                };
                return art.Path==AspectBranch.None?shape:Vector3.Lerp(shape,art.Path switch {
                    AspectBranch.Phoenix=>Spread(1.27f-.51f*crest+.19f*upper,.32f,.77f,
                        .17f+.18f*fold,.19f*Sin(6*t)+.23f*t*t,.17f*t),
                    AspectBranch.Caldera=>Spread(.75f+.09f*step-.13f*pad-.09f*bow,.11f,1.19f,
                        .19f+.24f*step+.26f*bow,.11f*pad,-.24f*bow),
                    AspectBranch.Glacier=>Spread(.67f+.42f*step+.32f*upper,.42f,1.14f,
                        .2f*peak+.06f,.12f*upper,.03f),
                    AspectBranch.Snowfall=>Spread(.82f+.15f*crest-.21f*pad,-.16f,1.29f,
                        .29f+.12f*fold,.17f*Sin(PI*t)-.38f*t*t,.15f),
                    AspectBranch.Orchard=>Spread(1.05f-.37f*Pow(crest,4),.12f,1.44f,
                        .42f+.23f*fold,.11f*upper,-.31f*bow),
                    AspectBranch.Briar=>Spread(.66f+.69f*Pow(peak,3),.36f,1.17f,
                        .31f-.22f*peak,.25f*t*t*peak,-.39f*t*t*peak),
                    AspectBranch.Tempest=>Spread(1.11f-.13f*pad,.18f,.91f,
                        .27f+.19f*Cos(6*PI*u+5*t),.17f*Sin(6*t),-.12f*t),
                    AspectBranch.Lightning=>Spread(.93f+.45f*peak-.4f*bow,.34f,.7f,
                        .21f+.2f*bolt,.31f*bolt,.16f*bow),
                    AspectBranch.Aurora=>Spread(.9f+.45f*lower+.24f*fold,.23f,.61f,
                        .24f+.23f*flame,.34f*Sin(t*7+2*u),.22f),
                    AspectBranch.Eclipse=>Spread(.36f+(.86f+.09f*Sin(12*u))*Pow(peak,1.89f),-.01f,1.27f,
                        .39f+.17f*flame,-.11f*t*t+.04f*Sin(12*t),.08f,.3f),
                    AspectBranch.Daybreak=>Spread(.59f+.45f*peak+.43f*peak*upper,.56f,1.34f,
                        .31f+.34f*peak,.12f*peak),
                    _=>Spread(.83f+.72f*peak*peak+.16f*bow,-.11f,.54f,.21f+.16f*fold,
                        .21f*Sin(PI*t)-.49f*t*t,.23f)
                },art.At(t));
            }

            // A tall disc carries a pennant along the leading ray and
            // a softer, trailing lower margin clear of the pelvic threads.
            public Vector3 Tall(SurfaceArt art)
            {
                float high=Pow(1-u,3);
                float low=Pow(u,3);
                var shape=art.Family switch {
                    Aspect.Fire=>Spread(1.18f+.74f*high-.45f*crest,.44f,1,.06f*fold,
                        .15f*flame+.29f*t,.14f*Sin(6*t)),
                    Aspect.Frost=>Spread(.73f+.51f*peak+.54f*low,-.08f,1.36f,.11f*peak,-.12f*t),
                    Aspect.Bloom=>Spread(.85f+.46f*bow+.34f*Cos(4*PI*u),.34f,1.17f,
                        .11f*fold+.1f,.13f*Sin(PI*t),-.17f*bow),
                    Aspect.Storm=>Spread(1.31f-.57f*bow+.17f*fold,.03f,.72f,.19f*flame,
                        .29f*Cos(7*t)+.12f*high,.25f),
                    Aspect.Moon=>Spread(.59f+1.24f*high+1.06f*low,.06f,1.17f,
                        .14f*Sin(4*t),.12f*arc,.36f*t*t),
                    _=>Spread(.97f+.47f*upper+.16f*step,.42f,1.08f,.09f*fold,.08f*upper)
                };
                return art.Path==AspectBranch.None?shape:Vector3.Lerp(shape,art.Path switch {
                    AspectBranch.Phoenix=>Spread(1.24f+1.03f*high-.51f*crest,.44f,.64f,
                        .12f*Sin(6*t),.52f*t*t,.19f*upper),
                    AspectBranch.Caldera=>Spread(.92f+.2f*step-.24f*Cos(6*PI*u)+.24f*high,.47f,.84f,
                        .28f*step,.17f*bow,-.24f*bow),
                    AspectBranch.Glacier=>Spread(1.06f+.45f*step+.57f*bow,.67f,.61f,
                        .14f*peak,.17f*step,.14f*peak),
                    AspectBranch.Snowfall=>Spread(1.05f+.18f*crest+.61f*lower,-.19f,.85f,
                        .16f*Sin(15*u+4*t),.18f*Sin(PI*t)-.38f*t*t,.1f*bow),
                    AspectBranch.Orchard=>Spread(1.59f-.43f*Pow(crest,4)-.45f*u,.17f,1.23f,
                        .14f*fold+.17f,.06f*flame,-.13f*bow),
                    AspectBranch.Briar=>Spread(.62f+.76f*Pow(peak,2)+.44f*high,.59f,1.08f,
                        .16f*peak,.28f*t*t*peak,-.32f*peak*t*t),
                    AspectBranch.Tempest=>Spread(1.14f-.18f*Cos(6*PI*u),.2f,1.24f,
                        .17f*Sin(6*PI*u+5*t),.19f*Sin(6*t),.12f*Sin(PI*t)),
                    AspectBranch.Lightning=>Spread(.92f+.88f*peak+.48f*high,.63f,.71f,
                        .11f*bolt,.35f*bolt,.13f*bow),
                    AspectBranch.Aurora=>Spread(1.56f-.49f*crest+.51f*low,-.1f,.55f,
                        .23f*Sin(12*u+6*t),.39f*Sin(7*t+1.9f*u),.32f),
                    AspectBranch.Eclipse=>Spread(.56f+(1.01f+.29f*low+.11f*Sin(12*u))*Pow(peak,2.08f),-.22f,.83f,
                        .21f*flame,-.11f*t*t+.04f*Sin(11*t),.09f,.19f),
                    AspectBranch.Daybreak=>Spread(.84f+(.51f+.73f*high)*Pow(peak,1.43f),.47f,.91f,
                        .12f*peak,.16f*upper,.09f*bow),
                    _=>Spread(.88f+.82f*peak*peak+.59f*bow,.19f,.45f,.08f*flame,
                        .34f*Sin(PI*t)-.31f*t*t,.47f*t)
                },art.At(t));
            }
        }
    }
}
