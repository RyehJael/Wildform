using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A ray carries the crease in a fin and the pigment inside the
        // crease. Its width, cross section and direction change together.
        // The same stations are used for every rank, including the fork
        // from a mature family. Growth can then follow each individual ray.
        readonly struct Foil
        {
            public readonly float Reach, Fold, Sweep;
            public readonly Color Color;

            static float Peak(float x)=>Abs(2*Repeat(x,1)-1);
            static float Cup(float x)=>.5f+.5f*Cos(Tau*x);
            static float Seam(float x)=>1-Ease(.018f,.065f,Abs(x));

            // q is the signed position between the two lobes. t measures
            // progress out of the peduncle along the rays. A fluke has a
            // handful of long load-bearing ridges, a fan many fine pleats.
            public Foil(TailArt art,float q,float t,float cells,Color natural)
            {
                float edge=Abs(q);
                float pitch=q*cells;
                float rib=Peak(pitch);
                float fan=Cup(.5f*pitch);
                float bight=Sin(PI*t);
                float stream=pitch*.5f+.17f*Sin(Tau*t+q*3.1f);
                float wind=Sin(q*7.7f-4.8f*t);
                float rim=Ease(.79f,1,t);
                float ink,reach,sweep,fold;
                switch(art.Family)
                {
                    case Aspect.Fire:
                        // Heated channels converge toward long swept points.
                        reach=.095f+.18f*fan+.09f*Sin(q*9)-.067f*edge;
                        fold=.107f*Sin(PI*pitch+7*t)+.055f*wind;
                        sweep=.118f*edge-.045f*Cos(3*PI*q);
                        ink=.25f+.23f*t+.45f*Cup(stream)+.13f*rim;
                        break;
                    case Aspect.Frost:
                        // Shallow paired facets turn into a cut glass edge.
                        reach=.191f*rib+.107f*fan-.077f+.102f*edge;
                        fold=.195f*(Peak(pitch+.121f*bight)-.48f);
                        sweep=.067f*edge-.064f*fan;
                        ink=.29f+.33f*t+.21f*rib+.17f*rim-.116f*Sin(PI*pitch);
                        break;
                    case Aspect.Bloom:
                        // Veins divide and the tissue cups between them.
                        reach=.202f*fan+.079f*Cos(PI*q)+.055f;
                        fold=.116f*Cos(PI*pitch)+.062f*bight;
                        sweep=.071f-.121f*edge;
                        float vein=Pow(Cup(pitch-.256f*bight),4);
                        ink=.212f+.32f*t+.22f*fan+.18f*vein+.133f*rim;
                        break;
                    case Aspect.Storm:
                        reach=.137f*Sin(q*7.7f)+.079f*rib+.079f*edge;
                        fold=.147f*wind+.044f*Cos(PI*pitch-2*t);
                        sweep=.18f*Sin(q*7.7f)-.09f*q;
                        ink=.33f+.188f*t+.211f*wind+.219f*Pow(Cup(pitch+.22f*wind),3);
                        break;
                    case Aspect.Moon:
                        // A smooth, deep smile with a rolling satin face.
                        reach=.358f*q*q-.138f+.041f*fan;
                        fold=.111f*Sin(6*t+q*5)+.033f*Cos(PI*pitch);
                        sweep=.24f*q*q-.046f;
                        ink=.24f+.38f*t+.139f*Cos(6*t+q*5)+.113f*fan+.162f*rim;
                        break;
                    default:
                        reach=.19f*fan+.09f*rib+.044f;
                        fold=.139f*(rib-.5f)+.063f*bight;
                        sweep=.116f*Cos(PI*q*.5f);
                        ink=.197f+.45f*t+.21f*fan+.182f*rib;
                        break;
                }

                // Keep the mature parent's creases visible through the first
                // wash. Deeper cuts appear when the new ridges take the load.
                float k=art.Strength;
                float blend=art.At(.78f*t+.22f*edge);
                if(art.Path!=AspectBranch.None)
                {
                    float length,camber,lead,stop;
                    switch(art.Path)
                    {
                        case AspectBranch.Phoenix:
                            float flame=Cup(stream-.15f*bight);
                            length=.48f*Pow(fan,1.79f)+.118f*Sin(PI*q*2)+.076f*edge;
                            camber=.208f*Sin(Tau*stream-6*t)+.069f*wind;
                            lead=.227f*edge+.078f*Sin(9*q);
                            stop=.147f+.149f*t+.674f*flame*flame+.122f*rim;
                            break;
                        case AspectBranch.Caldera:
                            float tile=Peak(pitch+.145f*Peak(2.4f*t));
                            float crack=Seam(t-.417f-.241f*Peak(pitch*.61f));
                            length=.171f*Min(1,2.2f*rib)+.134f*Peak(.52f*pitch)-.114f;
                            camber=.216f*(Min(.78f,tile)-.426f)-.049f*crack;
                            lead=.102f*Peak(.77f*pitch)-.138f*edge;
                            stop=.095f+.137f*tile+.668f*Max(crack,Ease(.24f,0,tile));
                            break;
                        case AspectBranch.Glacier:
                            float facet=Peak(.5f*pitch+.167f*t);
                            length=.348f*Peak(.5f*pitch)+.118f*rib-.121f+.185f*edge;
                            camber=.347f*(facet-.533f)+.064f*rib;
                            lead=.208f*edge-.091f*Peak(.5f*pitch);
                            stop=.25f+.25f*t+.326f*facet+.154f*rim+.161f*Ease(.868f,1,rib);
                            break;
                        case AspectBranch.Snowfall:
                            float bank=Cos(4.5f*q-3.7f*t);
                            length=.198f-.214f*q*q+.062f*Cos(2*PI*pitch);
                            camber=.074f*Cos(PI*pitch)+.119f*bank;
                            lead=.09f-.191f*edge;
                            stop=.52f+.302f*t+.103f*bank+.145f*Seam(t-.68f-.091f*Cos(5*q));
                            break;
                        case AspectBranch.Orchard:
                            float petal=Pow(fan,.4f);
                            length=.394f*petal-.13f*Pow(fan,7)-.047f+.127f*(1-edge);
                            camber=.21f*fan-.087f-.153f*bight;
                            lead=-.178f*edge+.136f*petal;
                            stop=.205f+.355f*t+.154f*petal+.188f*rim+.132f*Pow(fan,5);
                            break;
                        case AspectBranch.Briar:
                            float bark=Peak(pitch-.137f*Sin(5*t));
                            length=.449f*Pow(Peak(pitch+.17f),3)+.165f*edge-.137f;
                            camber=.249f*(bark-.51f)+.064f*wind;
                            lead=.148f*edge-.14f*Peak(.5f*pitch);
                            stop=.22f+.161f*t+.26f*bark+.324f*Pow(bark,7)-.101f*fan;
                            break;
                        case AspectBranch.Tempest:
                            length=.185f+.245f*Sin(6*q)-.103f*Cos(8*q)+.055f*fan;
                            camber=.257f*Sin(6*q-6*t)+.065f*Sin(11*q-9*t);
                            lead=.23f*Sin(q*4)-.134f*Cos(8*q);
                            stop=.339f+.19f*t+.248f*Sin(6*q-6*t)+.224f*Cup(stream+.37f*t);
                            break;
                        case AspectBranch.Lightning:
                            float kink=Peak(pitch+.32f*Peak(3.2f*t));
                            length=.329f*rib+.189f*Peak(q*3.6f)-.126f;
                            camber=.273f*(kink-.5f)+.118f*(Peak(2.5f*t)-.5f);
                            lead=.213f*Peak(4.5f*q)-.103f;
                            stop=.132f+.224f*t+.588f*Ease(.61f,.94f,kink)+.13f*rim;
                            break;
                        case AspectBranch.Aurora:
                            float curtain=Sin(Tau*stream+2*t);
                            length=.276f*q*q+.176f*Cos(PI*3*q)+.254f*fan;
                            camber=.206f*curtain+.084f*Sin(7*q-4*t);
                            lead=.218f*q*q+.142f*Sin(7*q);
                            stop=.313f+.284f*t+.265f*curtain+.167f*Cos(8*t+4*q);
                            break;
                        case AspectBranch.Eclipse:
                            float curl=Cup(stream-.15f*Sin(7*t));
                            length=.543f*Pow(fan,1.38f)+.295f*edge-.279f;
                            camber=.22f*Sin(PI*pitch-5*t)+.084f*wind;
                            lead=.236f*q*q-.086f*Sin(10*q);
                            stop=.037f+.128f*t+.17f*curl+.393f*Pow(curl,8)*t+.408f*Pow(rim,4);
                            break;
                        case AspectBranch.Daybreak:
                            float opening=.5f+.5f*Cos(PI*q);
                            length=.166f*fan+.217f*opening+.063f;
                            camber=.163f*(fan-.461f)+.094f*opening;
                            lead=.171f*opening-.159f*edge;
                            stop=.224f+.27f*t+.288f*opening+.155f*fan+.113f*rim;
                            break;
                        default: // Starfall
                            float molten=Pow(Cup(.5f*pitch-.112f*bight),2);
                            length=.389f*Pow(fan,2)+.223f*edge-.142f*q;
                            camber=.246f*molten-.107f+.074f*wind;
                            lead=.161f*edge-.164f*q;
                            stop=.172f+.142f*t+(.224f+.569f*t)*molten+.189f*rim;
                            break;
                    }
                    reach=Lerp(reach,length,blend*(.56f+.44f*blend));
                    sweep=Lerp(sweep,lead,blend);
                    fold=Lerp(fold,camber,Ease(0,.86f,blend));
                    ink=Lerp(ink,stop,blend);
                }
                float flare=Ease(.04f,.94f,k);
                Reach=reach*k*(.33f+.67f*k);
                Fold=fold*(.36f*k+.64f*flare);
                Sweep=sweep*k;
                float wash=Ease(.88f-.92f*k,1.32f-.94f*k,.64f*t+.36f*edge);
                Color=Mix(natural,art.Paint(Clamp01(ink)),k*(.53f+.47f*wash)+.174f*k*k);
            }
        }

        // Vertical fork. Keep the two unequal sickles continuous at the
        // middle of the stock. Sweep the leading edge first, then sculpt
        // the thinner trailing web over that curved spar. No section drops
        // below the natural lower lobe when the tail is carried low.
        void AspectCrescent(Vector3 fork,float rank,TailArt art)
        {
            int first=mesh.Count;
            const int slices=68,sides=32;
            float size=.57f+.43f*rank;
            float mature=Ease(.2f,1,rank);
            float height=.659f+.628f*rank;
            float keep=HasLegs?.046f:.126f+.041f*L(Trait.Sinuous);
            float lower=Max(.045f,Min(.809f*height,fork.y-keep));
            float k=art.Strength;
            for(int i=-slices;i<=slices;i++)
            {
                float q=i/(float)slices;
                float t=Abs(q);
                float cap=Sqrt(1-t*t);
                float reach=(.56f+.349f*rank)*(i<0?.64f:1);
                float lead=reach*t*(.73f+.27f*t)-.364f*(1-t)*size+
                    mature*reach*(.427f*t*t*t-.204f*Sin(PI*t));
                float lace=.092f*mature*Abs(Sin(PI*(genes[Trait.CrescentTail]+1)*t));
                float chord=(.158f+.54f*(1-t)-lace*(1-k))*size;
                float thickness=(.089f-.061f*t)*cap;
                float cells=i<0?4:6;
                var spar=new Foil(art,q,t,cells,Colors.Base);
                float heightAt=i<0?lower:height*(1+.142f*k*t*t);
                float y=q*heightAt;
                float arc=size*Ease(0,.71f,t);
                float bow=arc*(spar.Sweep+.103f*k*t*t);
                float breadth=Max(.075f,chord+size*(.17f*k+.637f*spar.Reach));
                float roll=arc*spar.Fold*(.28f+.52f*t);
                int ring=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float angle=Tau*j/sides;
                    float across=Cos(angle),u=.5f-.5f*Sin(angle);
                    float station=t+(.77f*u)*(1-t);
                    var natural=Mix(Colors.Base,Colors.Ink,.33f*t+.47f*Ease(.73f,.94f,t));
                    natural=Mix(natural,Colors.Belly,.59f*Ease(.75f,1,u));
                    natural=Mix(natural,Colors.Accent,mature*Ease(.538f,.693f,u)*(1-Ease(.717f,.911f,u))*.89f);
                    // The outer tips taper to a single point. Bend the
                    // channels towards the two arms of the fork.
                    float lane=q*(1-.126f*Sin(PI*u)*k);
                    var web=new Foil(art,lane,.16f*t+.84f*u,cells,natural);
                    float keel=Pow(.5f+.5f*Cos(Tau*cells*lane),4);
                    float relief=.062f*keel*k*Sin(PI*u);
                    float x=roll+cap*size*web.Fold*(.19f+.55f*u)+across*(thickness+.0001f+relief*cap);
                    float z=lead+bow+u*(breadth*cap+.0001f);
                    mesh.Point(fork+new Vector3(x,y,z),web.Color,tail[^1],Finish.Enamel,q,2*u-1,station);
                }
                // Leave the fork fixed. The lower arm has a shorter lever
                // and much less room to flex above the ground.
                float flex=(i<0?.017f:.045f)*size*k*t;
                DetailRange(ring,Detail.TailFoil,.5f+.5f*q,flex);
                if(i>-slices)mesh.Band(ring-sides,sides);
                if(Abs(i)==slices)mesh.Pole(ring,sides,new Vector3(0,y,reach+bow).normalized);
            }
            Bud(Trait.CrescentTail,first,fork-Vector3.forward*.14f);
        }

        // A fan grows in angle as its rays spread apart. The bifurcating
        // ribs are ridges of the two faces, so even the short forks share
        // their skin and motion with the web. The rim closes at every fold.
        void AspectCaudalFan(Vector3 seat,float rank,TailArt art)
        {
            const Trait part=Trait.FanTail;
            int first=mesh.Count;
            int rays=4+2*genes[part];
            int lanes=rays*10;
            const int rows=34;
            float size=.266f+.534f*rank;
            float mature=Ease(.2f,1,rank);
            float k=art.Strength;
            float width=.523f+.566f*rank;
            var ink=Mix(Colors.Ink,Hex(0x15243c),.31f);
            var tint=Mix(Colors.Accent,Colors.Base,.26f);
            var pearl=Mix(Colors.Glow,Colors.Belly,.52f);
            float shrink=1;
            if(!genes.Swims)
            {
                float room=Max(.11f,seat.y-.16f);
                float fall=.062f+size*(1+.113f+.243f*mature+.728f*k)*Sin(width);
                shrink=Min(1,room/fall);
            }
            for(int j=0;j<=lanes;j++)
            {
                float lane=j/(float)lanes;
                float q=2*lane-1;
                float edge=Abs(q);
                float flute=Abs(Sin(PI*rays*lane));
                float crest=Pow(1-flute,2);
                float ribs=Abs(Sin(2*PI*rays*lane));
                var tip=new Foil(art,q,1,rays*.5f,Colors.Base);
                float fringe=.113f*q*q-.054f*flute*(1-k)+mature*(.243f*q*q-.169f*Sin(PI*lane));
                float extent=Max(.51f,1+fringe+tip.Reach);
                // Root and trailing hem remain in register. The rays bow
                // gently in the middle without crossing the next ray.
                float angle=q*width;
                float billow=(1-.73f*edge)*k;
                int start=mesh.Count;
                for(int i=0;i<=rows;i++)
                {
                    float t=i/(float)rows;
                    float belly=Sin(PI*t);
                    var natural=Mix(Colors.Base,tint,.22f+.47f*t+.24f*flute);
                    natural=Mix(natural,ink,(.179f+.721f*mature)*Ease(.113f,.041f,Abs(t-.692f+.033f*Cos(4*PI*lane)))+
                        Ease(.87f,.98f,edge));
                    natural=Mix(natural,pearl,Ease(.827f,.987f,t));
                    var web=new Foil(art,q,t,rays*.5f,natural);
                    // Interpolate distance along each spoke monotonically.
                    // The drag of the lower lobe diminishes on dry land.
                    // Adjacent long and short spokes must bend together
                    // at equal radii, particularly in the deep Briar cuts.
                    float radius=t*Lerp(1,extent,t*(2-t));
                    float radial=size*radius;
                    float theta=angle+.038f*Sin(4*q-3*radius)*Sin(PI*.5f*radius)*billow;
                    float split=Ease(.43f,.76f,t)*Pow(1-ribs,3);
                    float spine=Max(crest,.66f*split);
                    float fold=size*t*(.184f*web.Sweep+web.Fold+.034f*flute*(1-k));
                    float relief=size*(.012f+.046f*spine)*Sqrt(Max(0,belly));
                    float y=q*.062f+Sin(theta)*radial;
                    if(y<0)y*=shrink;
                    float z=Cos(theta)*radial+.086f*q*q*t+.031f*web.Sweep*size*t;
                    var skin=Chain(tail,.76f+.24f*Ease(0,.41f,t));
                    float shine=art.Path is AspectBranch.Eclipse or AspectBranch.Caldera ? .18f : .39f;
                    var color=Mix(web.Color,art.Light,shine*spine*k*(.38f+.62f*t));
                    mesh.Point(seat+new Vector3(fold+relief,y,z),color,skin,Finish.Membrane,q,flute,t);
                    mesh.Point(seat+new Vector3(fold-relief,y,z),color,skin,Finish.Membrane,q,flute,t);
                }
                // Opposite vertices share the same phase. A ray bends
                // through both surfaces and carries its little forks.
                float flex=size*k*(.073f+.038f*edge);
                DetailRange(start,Detail.TailFoil,lane,flex);
                if(j==0)continue;
                // Adjacent spokes use the same samples on both skins.
                for(int i=0;i<rows;i++)
                {
                    int a=start+2*i,b=a-2*(rows+1);
                    mesh.Tri(b,a,a+2);
                    mesh.Tri(b,a+2,b+2);
                    mesh.Tri(a+1,b+1,a+3);
                    mesh.Tri(a+3,b+1,b+3);
                    if(j==1)
                    {
                        mesh.Tri(b,b+2,b+1);
                        mesh.Tri(b+2,b+3,b+1);
                    }
                    if(j==lanes)
                    {
                        mesh.Tri(a+1,a+3,a);
                        mesh.Tri(a+3,a+2,a);
                    }
                }
            }
            Bud(part,first,seat);
        }
    }
}
