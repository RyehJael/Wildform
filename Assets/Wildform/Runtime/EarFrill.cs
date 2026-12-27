using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Frills are a single pleated fan. Move each sector through
        // the aperture of the ear, then let its two bordering ribs pull
        // the skin into a scallop, a deep notch or a soft hanging fold.
        readonly struct FrillSector
        {
            readonly float span,turn,arch,pleat,flame;
            public FrillSector(SurfaceArt art,float f,int gaps,float rank,float room,bool whiskers)
            {
                float cord=f*gaps;
                float crease=Abs(Sin(PI*cord));
                float row=Cos(PI*cord);
                float edge=1-crease;
                float bend=Sin(PI*f);
                float path=Sin(Tau*f);
                float tooth=1-Abs(Repeat(cord+.5f,1)*2-1);
                float bulge=Sqrt(Max(0,1-tooth*tooth));
                float dome=Pow(.5f+.5f*Cos(Tau*3*f),.53f);
                float lobe=Pow(.5f+.5f*Cos(2*Tau*f),.6f);
                float peak=PeakAt(f,.26f,.31f);
                float fork=PeakAt(f,.74f,.17f);
                // A shorter lower fold clears the sensory fan while the
                // upper ribs carry the trailing edge.
                float low=whiskers?Ease(.45f,.95f,f):0;
                float train=.53f+.87f*f+.21f*bend-low*.72f;
                // Radial span, elevation, twist, depth of the fold.
                var native=new Vector4(1-(.089f+.248f*rank)*crease+rank*rank*.187f*Cos(3*PI*f),0,0,.093f);
                var basis=art.Family switch {
                    Aspect.Fire=>new Vector4(.69f+.53f*edge+.32f*(1-f)+.14f*row,.39f+.09f*path,.08f*row,.14f),
                    Aspect.Frost=>new Vector4(.65f+.66f*tooth+.19f*bend,.07f-.23f*f,.22f*row,.05f),
                    Aspect.Bloom=>new Vector4(.64f+.42f*bulge+.24f*dome,.19f*path,-.26f*bend,.19f),
                    Aspect.Storm=>new Vector4(.61f+.33f*dome+.42f*lobe,-.27f+.14f*path,.4f*path,.16f),
                    Aspect.Moon=>new Vector4(1.37f-.75f*bend+.13f*edge,.05f*path,-.28f*path,.057f),
                    _=>new Vector4(.81f+.25f*edge+.31f*bend,.19f*f,-.04f,.13f)
                };
                var branch=art.Path switch {
                    AspectBranch.Phoenix=>new Vector4((.61f+.64f*bulge)*(1.42f-.88f*f),.18f+.32f*f,.26f*bend,.16f),
                    AspectBranch.Caldera=>new Vector4(.63f+.27f*Ease(.37f,.63f,edge)+.23f*dome,-.1f,.08f*row,.23f),
                    AspectBranch.Glacier=>new Vector4(.55f+.96f*peak+.87f*fork+.21f*tooth,.15f,.07f*row,.06f),
                    AspectBranch.Snowfall=>new Vector4(.53f+.46f*dome+.53f*f,-.26f-.14f*f,.14f*path,.12f),
                    AspectBranch.Orchard=>new Vector4(.46f+.98f*dome-.05f*crease,.1f*path,-.07f+.26f*dome,.19f),
                    AspectBranch.Briar=>new Vector4(.38f+.93f*edge*edge+.16f*row,-.23f-.19f*f,.16f*path,.1f),
                    AspectBranch.Tempest=>new Vector4(.76f+.23f*bulge+.48f*peak,.25f+.18f*path,.46f*Sin(f*PI*3),.21f),
                    AspectBranch.Lightning=>new Vector4(.37f+.44f*tooth+.79f*peak+.66f*fork,.24f-.32f*f,.21f*row,.094f),
                    AspectBranch.Aurora=>new Vector4(.75f+.56f*f+.31f*path+.28f*bulge,-.12f-.47f*f,.44f*Sin(8*f),.17f),
                    AspectBranch.Eclipse=>new Vector4(.28f+(.76f+.61f*f)*Pow(edge,.87f),-.39f,.23f*row,.12f),
                    AspectBranch.Daybreak=>new Vector4(.48f+(.64f+.72f*(1-f))*tooth,.32f*bend,-.13f*f,.08f),
                    AspectBranch.Starfall=>new Vector4(.46f+train*Pow(bulge,1.47f),-.28f-.15f*f+.48f*low,.19f+.23f*bend,.14f),
                    _=>basis
                };
                var v=Vector4.Lerp(native,Vector4.Lerp(basis,branch,art.Power),art.Strength);
                span=v.x;
                turn=v.y*room;
                arch=v.z;
                pleat=v.w*row;
                flame=art.Family==Aspect.Fire?art.Strength*(1-art.Power)*(.09f+.04f*row):0;
            }
            static float PeakAt(float f,float t,float w)=>Max(0,1-Abs(f-t)/w);

            public Vector3 Offset(float t,float theta,float k)
            {
                float u=t*Lerp(1,span,Ease(.02f,.79f,t));
                float slope=theta+turn*t*t+flame*t*Sin(2.3f*PI*t);
                float y=arch*t*t*t+pleat*t*(1-.46f*t);
                return new Vector3(Cos(slope)*u,Sin(slope)*u,y+.073f*k*Sin(Tau*t)*u);
            }
        }

        void SculptFrill(int s,Vector3 seat,int joint,float rank,SurfaceArt art)
        {
            int gaps=2+genes[Trait.FrilledEars];
            const int steps=16,sides=36;
            float size=width*(.378f+.492f*rank);
            float power=art.Strength;
            float drift=size*.086f;
            bool polar=art.Path==AspectBranch.Aurora && art.Power>=.4f;
            var origin=seat+new Vector3(-s*.063f,-.006f,.026f);
            int first=mesh.Count;
            Skin Bind(float t)=>new Skin(head,joint,Ease(0,.26f,t));
            int cols=gaps*steps;
            float wide=CrownSpreadsEars?.59f:1;
            bool whiskers=Has(Trait.Barbels);
            for(int i=0;i<=cols;i++)
            {
                float f=i/(float)cols;
                float theta=Lerp(.78f+.53f*rank,-.48f-.39f*rank,f);
                theta-=power*Max(0,theta-.67f)*(1-wide);
                var sector=new FrillSector(art,f,gaps,rank,wide,whiskers);
                float pleat=Sin(PI*f*gaps);
                float ridge=Pow(Abs(Cos(PI*f*gaps)),8);
                int start=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=Tau*j/sides;
                    float t=.5f-.4999f*Cos(phi);
                    var offset=sector.Offset(t,theta,power);
                    float curl=art.Path switch {
                        AspectBranch.Eclipse=>.24f*Cos(7*t+f*5),
                        AspectBranch.Orchard=>.29f*Sin(5*t+1.4f),
                        AspectBranch.Tempest=>.36f*Sin(6*t-7*f),
                        AspectBranch.Aurora=>.26f*Sin(5*t-11*f),
                        AspectBranch.Starfall=>.17f*Sin(PI*t)+.24f*t*t,
                        AspectBranch.Lightning=>.11f*Abs(2*PingPong(3*t+f,1)-1),
                        _=>.12f*Sin(PI*t)
                    };
                    float d=Ease(.17f,.87f,t);
                    float membrane=.033f*Sin(phi)*(1+.42f*ridge);
                    float z=-.088f*t-.069f*Sin(PI*t)-.092f*pleat*t+.357f*rank*t*t;
                    z=Lerp(z,z*.56f+size*(offset.z+d*curl*art.Power),power);
                    var p=origin+new Vector3(s*size*offset.x,size*offset.y,z-membrane);
                    float wave=.5f+.5f*Sin(19*t+12*f+3*pleat);
                    var natural=Mix(Colors.Ink,Colors.Accent,.27f+.64f*t);
                    var colour=PinnaLining(art,t,pleat*.79f,Sin(phi),wave,natural);
                    colour=Mix(colour,art.Light,power*ridge*t*.37f);
                    if(art.Family==Aspect.Fire || art.Path==AspectBranch.Starfall)
                        colour=art.RadiantWeb(colour,t,pleat,wave);
                    mesh.Point(p,colour,Bind(t),Finish.Petal,f,Sin(phi),t);
                }
                if(i>0)mesh.Band(start-sides,sides,s<0);
                DetailRange(start,polar?Detail.EarFilm:Detail.Pinna,f*6,drift);
            }

            // Sample the outer surface directly. This keeps the roots,
            // cross folds and translucent edge fastened to each rib.
            for(int j=0;j<=gaps;j++)
            {
                int start=mesh.Count;
                int at=first+j*steps*sides;
                Vector3 Ray(float t)
                {
                    float index=Acos(Clamp(1-2*t,-1,1))*sides/Tau;
                    int headIndex=Min((int)index,sides/2-1);
                    return Vector3.Lerp(mesh.Position(at+headIndex),mesh.Position(at+headIndex+1),index-headIndex);
                }
                float radius=.039f*(polar?.69f:1)*(j%2==1?.77f:1);
                var edge=art.Paint(art.Path is AspectBranch.Caldera or AspectBranch.Eclipse?.74f:.94f);
                mesh.Tube(Ray,t=>Vector2.one*radius*Pow(1-t,.66f),
                    t=>Mix(Mix(Colors.Base,art.Ink,power),edge,Ease(.05f,.84f,t)),Bind,Finish.Enamel,32,8,Vector3.forward);
                DetailRange(start,Detail.Helix,6f*j/gaps,drift);
            }
        }
    }
}
