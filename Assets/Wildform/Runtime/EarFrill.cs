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
                var v=Vector4.Lerp(native,Vector4.Lerp(basis,branch,art.Power),.39f+.61f*art.Strength);
                span=v.x;
                turn=v.y*room;
                arch=v.z;
                pleat=v.w*row;
                flame=art.Family==Aspect.Fire?art.Strength*(1-art.Power)*(.09f+.04f*row):0;
            }
            static float PeakAt(float f,float t,float w)=>Max(0,1-Abs(f-t)/w);

            public Vector3 Offset(float t,float theta,float k)
            {
                float u=t*Lerp(1,span,.36f+.64f*Ease(0,.79f,t));
                float slope=theta+turn*t*(.36f+.64f*t)+flame*t*Sin(2.3f*PI*t);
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
                    var colour=PinnaLining(art,t,pleat*.79f,Sin(phi),wave);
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
                    t=>Mix(art.Ink,edge,Ease(.05f,.84f,t)),Bind,Finish.Enamel,32,8,Vector3.forward);
                DetailRange(start,Detail.Helix,6f*j/gaps,drift);
            }

            if(art.Path==AspectBranch.Orchard)UnfurlFrill(first,s,seat,joint,size,art);
        }

        // The pleated web gathers into a spotted throat as its three broad
        // lobes open. Each lip has its own midrib and follows a different
        // curve through space so air remains between the unfurled ribbons.
        void UnfurlFrill(int first,int s,Vector3 seat,int joint,float size,SurfaceArt art)
        {
            float p=art.Power;
            float gather=Ease(.03f,.81f,p);
            float turn=Ease(.36f,1,p);
            float bloom=Ease(.1f,.82f,p);
            float spread=size*(.87f+.75f*p);
            var cream=Hex(0xfff4dc);
            var blush=Hex(0xffd6da);
            var rose=Hex(0xd6698b);
            var red=Hex(0x93244a);
            var plum=Hex(0x300727);
            for(int i=first;i<mesh.Count;i++)
            {
                var d=mesh.Position(i)-seat;
                d.x*=1-.79f*gather;
                d.y*=1-.76f*gather;
                d.z*=1-.68f*gather;
                mesh.SetPosition(i,seat+d);
                mesh.Tint(i,Mix(red,cream,Ease(-.13f,.083f,d.y)),.85f*gather);
            }

            // Preserve the plane of the fan beyond the skull. In particular
            // a narrow forehead should not pinch the returning loops flat.
            var frame=hasProfile?Skull(seat):BodyMap(seat);
            float space=Clamp01((frame.y-.16f)/(spread*genes.Scale(Modifier.EarWidth)));
            float reach=1+.012f*s;
            const int rows=92,sides=56;
            for(int lobe=0;lobe<3;lobe++)
            {
                float phase=lobe*2.1f+s*.24f;
                float fan=lobe==0?.87f:lobe==1?.12f:-.55f;
                var bud=new Vector3(Cos(fan),Sin(fan),.23f)*(.98f-.098f*lobe);
                // The upper blade unwinds from a tight crook, the middle
                // hooks back into the gap, the last sweeps down and behind.
                Vector3 Arc(float t)
                {
                    var hinge=lobe switch {
                        0=>new Vector3(.677f,.496f+.071f*s,.169f),
                        1=>new Vector3(.782f,.045f-.044f*s,-.093f),
                        _=>new Vector3(.37f,-.169f,.602f)
                    };
                    var stem=lobe switch {
                        0=>new Vector3(.322f,.295f,.057f),
                        1=>new Vector3(.306f,.133f,-.123f),
                        _=>new Vector3(.216f,.041f,.323f)
                    };
                    var tangent=lobe switch {
                        0=>new Vector3(.089f,.274f,.105f),
                        1=>new Vector3(.233f,.13f,.089f),
                        _=>new Vector3(.151f,.036f,.201f)
                    };
                    var end=lobe switch {
                        0=>new Vector3(.948f,.493f+.071f*s,.098f),
                        1=>new Vector3(1.128f,.167f,.173f),
                        _=>new Vector3(.545f,-.63f,1.027f)
                    };
                    var curl=lobe switch {
                        0=>new Vector3(-.085f,.009f,-.093f),
                        1=>new Vector3(-.05f,-.064f,.069f),
                        _=>new Vector3(-.16f,-.294f,.227f)
                    };
                    Vector3 curve;
                    if(t<=.56f)curve=Curve(Vector3.zero,stem,hinge-tangent,hinge,t/.56f);
                    else if(lobe==2)curve=Curve(hinge,hinge+.786f*tangent,end-curl,end,(t-.56f)/.44f);
                    else
                    {
                        // Roll the edge up over a second fold. The narrow
                        // ends return towards their own base like a scroll.
                        var crest=lobe==0?new Vector3(.884f,.73f+.071f*s,.268f):new Vector3(1.031f,.344f,.036f);
                        var tip=lobe==0?new Vector3(.149f,-.029f,-.046f):new Vector3(.117f,.015f,.028f);
                        curve=t<=.81f?Curve(hinge,hinge+.446f*tangent,crest-tip,crest,(t-.56f)/.25f)
                            :Curve(crest,crest+.76f*tip,end-curl,end,(t-.81f)/.19f);
                    }
                    var line=Vector3.Lerp(bud*t,curve,Lerp(gather,turn,Ease(.43f,.95f,t)));
                    line.x*=reach;
                    if(line.y<0)line.y*=space;
                    return line;
                }

                int start=mesh.Count;
                Skin Bind(float t)=>new Skin(head,joint,Ease(.011f,.24f,t));
                for(int i=0;i<=rows;i++)
                {
                    int at=mesh.Count;
                    float t=i/(float)rows;
                    var center=Arc(t)*spread;
                    center.x-=size*.104f*(1-Ease(0,.28f,t));
                    var axis=(Arc(Min(1,t+.004f))-Arc(Max(0,t-.004f))).normalized;
                    var across=Vector3.Cross(Vector3.forward,axis).normalized;
                    float roll=.26f*Cos(6*t+phase)+bloom*((lobe==1?-1:1)*2.28f*t+
                        .69f*Sin(11*t+phase)-.25f);
                    across=across*Cos(roll)+Vector3.Cross(axis,across)*Sin(roll);
                    var face=Vector3.Cross(axis,across);
                    float body=Pow(Max(0,Sin(PI*t)),.74f);
                    float flare=Ease(.063f,.356f,t)*Ease(.694f,.398f,t);
                    float span=size*(.23f+.074f*flare)*body*(1-.56f*t)*(.61f+.39f*bloom);
                    if(lobe==2)span*=.82f;
                    var bind=Bind(t);
                    for(int j=0;j<sides;j++)
                    {
                        float u=Cos(Tau*j/sides),v=Sin(Tau*j/sides),x=Abs(u);
                        float lip=Ease(.78f,.99f,x);
                        float rim=Sin(27*t+phase+1.93f*u);
                        float vein=Ease(.102f,.009f,x);
                        float branch=Abs(Sin(12.3f*x-4.35f*t+.43f*Sin(6*t+2*u)));
                        float lace=Ease(.46f,.02f,branch);
                        float emboss=.14f*vein+.053f*lace+.16f*lip*rim;
                        float cupping=.49f*x*x-.18f+.18f*Cos(7*t+5*u+phase);
                        float depth=cupping+emboss+v*(.087f+.056f*vein);
                        var d=center+Max(.0003f,span)*(across*(u*(1+.116f*lip*rim))+face*depth);
                        d.x*=s;

                        // Red vessels radiate from the throat and converge
                        // again along the narrow wine-coloured returning lip.
                        float fleck=Sin(72*t+1.6f*Sin(5*u+phase)+phase)*Cos(13*u+21*t+.24f*Sin(35*t));
                        float spots=Ease(.28f,.65f,fleck)*Ease(.42f,.25f,t);
                        var ivory=Mix(cream,blush,.24f+.63f*body+.09f*rim);
                        var petal=Mix(ivory,rose,.17f*lip+.31f*lace);
                        petal=Mix(petal,red,.43f*vein);
                        petal=Mix(petal,plum,spots);
                        petal=Mix(petal,Mix(plum,red,x*.34f),Ease(.48f,.77f,t+.064f*u));
                        var colour=Mix(art.Paint(.39f+.36f*t),petal,bloom);
                        mesh.Point(seat+d,colour,bind,Finish.Petal,u,v,t);
                    }
                    if(i>0)mesh.Band(at-sides,sides,s<0);
                    if(i==0 || i==rows)mesh.Pole(at,sides,new Vector3(axis.x*s,axis.y,axis.z)*(i==0?-1:1));
                }
                DetailRange(start,Detail.Pinna,phase,spread*.087f);

                // A petal exposes both faces as it rolls. Trace the veins
                // along the actual folded surface with the same hinge and
                // ripple as the tissue so they stay flush while listening.
                Vector3 Tissue(float t,float u,int side)
                {
                    float index=Acos(u)*sides/Tau;
                    if(side<0)index=sides-index;
                    int k=(int)index,j=Min(rows-1,(int)(t*rows));
                    int a=start+j*sides+k;
                    return Vector3.Lerp(Vector3.Lerp(mesh.Position(a),mesh.Position(a+1),index-k),
                        Vector3.Lerp(mesh.Position(a+sides),mesh.Position(a+sides+1),index-k),t*rows-j);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    void Nerve(float from,float to,float angle)
                    {
                        float gauge=(angle==0?.0084f:.0052f)*size*bloom;
                        int mark=mesh.Count;
                        float Along(float k)=>Lerp(from,to,k);
                        mesh.Tube(k=>Tissue(Along(k),angle*k*(1.71f-.71f*k),side),
                            k=>Vector2.one*(gauge*(1-k*k)),
                            k=>Mix(plum,red,.78f*k),k=>Bind(Along(k)),Finish.Petal,angle==0?65:26,5);
                        DetailRange(mark,Detail.Pinna,phase,spread*.087f,from,to);
                    }
                    Nerve(.045f,.806f,0);
                    for(int vein=0;vein<3;vein++)
                    {
                        float baseT=.091f+vein*.131f;
                        Nerve(baseT,baseT+.316f,.91f);
                        Nerve(baseT+.056f,baseT+.319f,-.85f);
                    }
                }
            }
            Mount(first,seat,Quaternion.identity,Vector3.one,joint);
        }
    }
}
