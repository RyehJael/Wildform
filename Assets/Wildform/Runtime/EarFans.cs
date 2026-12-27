using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A section of a single fold, measured out from the skull. The
        // heading sets the tilt of the rib across it. Keep the same ribs
        // through growth so a fold can unfurl without changing topology.
        readonly struct FanRib
        {
            public readonly float X,Y,Angle,Span;
            public FanRib(float x,float y,float angle,float span)
            {
                X=x; Y=y; Angle=angle; Span=span;
            }
            public static FanRib Blend(FanRib a,FanRib b,float t)=>new(
                Lerp(a.X,b.X,t),Lerp(a.Y,b.Y,t),Lerp(a.Angle,b.Angle,t),Lerp(a.Span,b.Span,t));
        }

        // f runs from the lower to the upper edge of the fan. The blades
        // all begin inside the temple. There is no cup behind their roots.
        static FanRib FanOutline(SurfaceArt art,float f,float phase,float t)
        {
            float side=Abs(f),middle=1-side;
            float bell=Max(0,Sin(PI*t));
            float soft=Sqrt(bell);
            float spear=Pow(bell,.72f);
            float swell=Pow(bell,.39f);
            float tip=Ease(.56f,1,t);
            float odd=Cos(phase);
            float rise=Sin(phase+6*t);
            float prism=Min(1,Min(t*4,(1-t)*3.4f));
            float cusp=Min(1,Min(t*3,(1-t)*8));
            FanRib Ray(float angle,float reach,float span,float curve=0,float bend=0)
            {
                // The young ear is gathered into the longest fold. The
                // shorter ribs catch up and spread farther with each rank.
                float gathered=1-art.Strength;
                angle*=1-.58f*gathered;
                curve*=1-.49f*gathered;
                bend*=1-.68f*gathered;
                reach*=1-gathered*(.25f*side+.09f*(1-odd));
                span*=1-.32f*gathered;
                float a=angle+curve*t;
                return new FanRib(reach*t*Cos(a)-bend*Sin(angle),reach*t*Sin(a)+bend*Cos(angle),
                    a+.6f*curve*t,span);
            }

            FanRib ear=art.Family switch {
                // Flames sweep up in alternating long and short tongues.
                Aspect.Fire=>Ray(.98f*f-.31f,1.38f+.26f*f+.18f*middle+.14f*odd,
                    soft*(.41f-.32f*t),.48f,.11f*rise*bell),
                Aspect.Frost=>Ray(1.07f*f-.12f,1.34f+.31f*middle+.16f*odd,
                    prism*(.17f+.19f*t),-.05f*f),
                // The long central leaf shelters the two smaller pairs.
                Aspect.Bloom=>Ray(.98f*f+.07f,1.83f-.79f*side,
                    spear*(.51f-.29f*side)*(1+.052f*Sin(31*t+phase)),.32f-.11f*f,-.07f*bell),
                Aspect.Storm=>Ray(.97f*f+.56f,1.55f+.22f*middle+.19f*f,
                    soft*(.53f-.28f*t),-.68f,.15f*Sin(Tau*t)*bell),
                // Crescent horns curl away from a shorter pearl fold.
                Aspect.Moon=>Ray(1.37f*f,1.52f-.69f*middle,
                    soft*(.45f-.28f*t),-.73f*f,.17f*f*bell),
                _=>Ray(f*1.16f,1.64f-.34f*side,
                    Min(swell,5*(1-t))*(.135f+.21f*t))
            };
            if(art.Path!=AspectBranch.None)
            {
                float zig=1-Abs(Repeat(4*t,2)-1);
                FanRib branch=art.Path switch {
                    AspectBranch.Phoenix=>Ray(.97f*f+.44f,1.42f+.42f*f+.25f*middle,
                        spear*(.19f+.12f*t),-.31f,.14f*bell),
                    AspectBranch.Caldera=>Ray(1.12f*f,1.21f+.09f*odd+.18f*f,
                        cusp*(.11f+.23f*t),.06f),
                    AspectBranch.Glacier=>Ray(.72f*f+.23f,1.24f+.68f*middle-.23f*f,
                        cusp*(.19f+.12f*t),.08f*f),
                    AspectBranch.Snowfall=>Ray(1.03f*f+.22f,1.36f-.22f*f+.17f*odd,
                        swell*(.17f+.28f*t),-.51f,.08f*bell),
                    AspectBranch.Orchard=>Ray(1.18f*f+.13f,1.46f+.09f*odd,
                        swell*(.19f+.38f*t),-.12f*f),
                    AspectBranch.Briar=>Ray(f+.21f,1.51f+.16f*odd-.21f*f,
                        soft*(.37f-.32f*t)*(1+.36f*Pow(.5f+.5f*Sin(16*t),4)),-.57f,.15f*bell),
                    AspectBranch.Tempest=>Ray(1.16f*f-.53f,1.38f+.27f*middle-.16f*f,
                        swell*(.42f+.086f*Sin(15*t+phase)),.71f),
                    AspectBranch.Lightning=>Ray(.74f*f-.04f,1.5f+.42f*middle+.18f*odd,
                        spear*(.31f-.17f*t),.07f,.39f*zig*Ease(0,.3f,t)-.2f*bell),
                    AspectBranch.Aurora=>Ray(.88f*f-.08f,1.39f+.34f*middle+.31f*f,
                        swell*(.36f-.11f*t),.42f,.16f*rise*bell),
                    AspectBranch.Eclipse=>Ray(1.12f*f+.41f,1.52f+.21f*odd-.24f*f,
                        soft*(.37f-.21f*t),-.67f,-.24f*tip),
                    AspectBranch.Daybreak=>Ray(1.05f*f+.33f,1.36f+.49f*f+.27f*middle+.19f*odd,
                        spear*(.25f-.12f*t),.09f),
                    _=>Ray(.85f*f-.07f,1.49f-.33f*f+.15f*odd,
                        soft*(.19f+.13f*Pow(t,4)),-.46f,.19f*bell)
                };
                ear=FanRib.Blend(ear,branch,art.Power);
            }
            return ear;
        }

        void SculptFan(int s,Vector3 seat,int joint,float rank,bool crown,SurfaceArt art)
        {
            float k=art.Strength,b=art.Power;
            float w=width*(.619f+.542f*rank)*(.76f+.24f*rank);
            float h=height*(.597f+.503f*rank);
            float size=Min(w,h);
            float spread=.72f+.28f*k;
            float rock=art.Path==AspectBranch.Caldera?b:0;
            float snow=art.Path==AspectBranch.Snowfall?b:0;
            float flower=art.Path==AspectBranch.Orchard?b:0;
            float thorn=art.Path==AspectBranch.Briar?b:0;
            float cloud=art.Path==AspectBranch.Tempest?b:0;
            float strike=art.Path==AspectBranch.Lightning?b:0;
            float shadow=art.Path==AspectBranch.Eclipse?b:0;
            float ribbon=art.Path==AspectBranch.Aurora?b:0;
            float star=art.Path==AspectBranch.Starfall?b:0;
            bool shield=Has(Trait.Shell);
            bool crawler=Has(Trait.Crawler);
            int count=art.Family switch {
                Aspect.Fire=>6,Aspect.Frost=>6,Aspect.Bloom=>5,
                Aspect.Storm=>4,Aspect.Moon=>3,_=>7
            };
            const int rows=40,sides=28;
            for(int blade=0;blade<count;blade++)
            {
                float f=2f*blade/(count-1)-1;
                float phase=2.62f*blade+.37f;
                float offset=Cos(phase);
                float layer=art.Family==Aspect.Bloom?Abs(f)-.5f:.59f*offset;
                float flex=size*(.064f+.026f*offset)*(1-.52f*rock);
                Skin Bind(float t)=>new Skin(head,joint,Ease(.004f,.27f,t));
                int first=mesh.Count;
                for(int i=0;i<=rows;i++)
                {
                    float t=i/(float)rows;
                    float bell=Max(0,Sin(PI*t));
                    float tip=Ease(.56f,1,t);
                    float open=Ease(0,.33f,t);
                    var rib=FanOutline(art,f,phase,t);
                    float sin=Sin(rib.Angle),cos=Cos(rib.Angle);
                    // The whole root is dyed, even at the first rank. Vary
                    // the depth of the cupping as the ear learns to spread.
                    float span=Max(.0002f,rib.Span*(.81f+.19f*k)*(.51f+.49f*open));
                    float roll=.15f*layer+.049f*Sin(6*t+phase);
                    if(art.Family==Aspect.Bloom)roll=Lerp(.32f*layer,roll,b);
                    float back=.027f*t+.24f*t*t+.13f*(1-rank)*bell+roll*open;
                    float flare=Sin(8*t+phase);
                    var bind=Bind(t);
                    int start=mesh.Count;
                    for(int j=0;j<sides;j++)
                    {
                        float angle=Tau*j/sides;
                        float u=Cos(angle),v=Sin(angle),x=Abs(u);
                        float rim=Ease(.72f,1,x);
                        float ribbing=Pow(1-x,5);
                        float depth,tone;
                        switch(art.Family)
                        {
                            case Aspect.Fire:
                                float heat=Ease(.73f,.09f,Abs(u+.29f*bell*flare));
                                depth=.39f*v-.21f*heat+.2f*u*flare;
                                tone=.23f+.38f*t+.24f*heat+.16f*tip+.08f*flare;
                                float fissure=Ease(.16f,.026f,Abs(u-.47f*Abs(2*Repeat(2*t,1)-1)+.17f));
                                tone=Lerp(tone,.08f+.17f*t+.62f*rim+.07f*flare+.49f*fissure*bell,rock);
                                break;
                            case Aspect.Frost:
                                // A chamfered ridge from hinge to cut face.
                                float plane=.67f-.42f*x-.35f*rim;
                                depth=Lerp(Sign(v)*plane,.61f*v-.13f*x*x,snow);
                                tone=.21f+.47f*t+.17f*rim+.19f*(1-x)+.16f*u*offset;
                                tone=Lerp(tone,.42f+.37f*t+.08f*flare,snow);
                                break;
                            case Aspect.Bloom:
                                float vein=Pow(.5f+.5f*Cos(38*t-8*x+2.3f*x*x),6);
                                depth=.168f*v-.14f*ribbing-.044f*vein+.16f*x*x;
                                depth=Lerp(depth,.32f*v-.51f*x*x,flower);
                                depth=Lerp(depth,.59f*v-.14f*ribbing,thorn);
                                tone=.22f+.34f*t+.21f*ribbing+.14f*rim+.13f*vein;
                                tone=Lerp(tone,.21f+.49f*t+.23f*tip+.13f*x*x,flower);
                                tone=Lerp(tone,.15f+.32f*t+.28f*tip+.17f*ribbing+.24f*rim,thorn);
                                break;
                            case Aspect.Storm:
                                float gust=Sin(9*t+4*u+phase);
                                depth=.39f*v+.2f*gust+.16f*u;
                                depth=Lerp(depth,.69f*v+.14f*flare,cloud);
                                depth=Lerp(depth,.4f*v-.27f*(1-x),strike);
                                tone=.2f+.33f*t+.17f*gust+.21f*rim+.22f*strike*ribbing;
                                break;
                            case Aspect.Moon:
                                float silk=Cos(6*u-7*t+phase);
                                depth=(.51f-.37f*ribbon)*v+.16f*silk-.19f*rim;
                                tone=.29f+.29f*t+.13f*silk+.26f*rim;
                                tone=Lerp(tone,.06f+.19f*t+.35f*rim+.11f*tip,shadow);
                                break;
                            default:
                                float fold=1-x;
                                depth=.31f*v-.39f*fold+.086f*rim;
                                tone=.28f+.38f*t+.17f*fold+.13f*rim;
                                tone=Lerp(tone,.11f+.25f*t+.42f*tip+.27f*ribbing,star);
                                break;
                        }

                        // Pull the root under the skin, then fan the folds
                        // out past the brow. Lift low folds over the shoulder.
                        float lateral=rib.X+sin*span*u;
                        float vertical=rib.Y-cos*span*u;
                        float low=Ease(-.15f,-1,vertical);
                        float outwards=spread*lateral-.135f*(1-open)+.064f*open;
                        if(crown)outwards+=.18f*Max(0,vertical);
                        if(HasLegs)outwards+=.13f*low;
                        float y=vertical*spread*(crawler && vertical<0?.63f:1)-.109f*open;
                        float z=back-span*depth;
                        if(shield && z>.08f)z=.08f+.119f*(1-Exp((.08f-z)/.119f));
                        var point=seat+new Vector3(s*w*outwards,h*y,size*z);
                        var colour=art.Paint(tone+.047f*offset+.043f*v);
                        if(flower>0)colour=Mix(colour,Hex(0x559238),flower*Ease(.49f,.14f,t));
                        mesh.Point(point,Shade(colour,.76f+.24f*k),bind,Finish.Petal,u,v,t);
                    }
                    if(i>0)mesh.Band(start-sides,sides,s<0);
                    if(i==0 || i==rows)mesh.Pole(start,sides,new Vector3(s*cos,sin,0)*(i==0?-1:1));
                }
                // Keep the translucent film and the bright selvedges on
                // separate triangles with identical flex along the seam.
                Vector4 Flex(float t,float x)=>new(0,t,phase+.37f*x*Sin(PI*t),flex);
                bool sheer=ribbon>=.4f;
                SurfaceRange(first,sheer?Detail.EarFilm:Detail.Pinna,index=>{
                    var p=mesh.Parameters(index);
                    return Flex(p.w,p.x);
                });
                if(!sheer)continue;
                for(int edge=-1;edge<=1;edge+=2)
                {
                    int start=mesh.Count;
                    int outer=first+(edge==1?0:sides/2);
                    Vector3 Rim(float t)
                    {
                        int row=Min(rows-1,(int)(t*rows));
                        int j=outer+sides*row;
                        return Vector3.Lerp(mesh.Position(j),mesh.Position(j+sides),t*rows-row);
                    }
                    mesh.Tube(Rim,t=>Vector2.one*(.012f*size*ribbon*Sin(PI*t)),
                        t=>Mix(art.Tip,art.Light,t),Bind,Finish.Petal,rows,8,Vector3.forward);
                    SurfaceRange(start,Detail.Helix,i=>Flex(mesh.Parameters(i).w,edge));
                }
            }
        }
    }
}
