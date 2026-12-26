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
            public readonly float Fold, Sweep;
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
                float ink,sweep,fold;
                switch(art.Family)
                {
                    case Aspect.Fire:
                        // Heated channels converge toward long swept points.
                        fold=.107f*Sin(PI*pitch+7*t)+.055f*wind;
                        sweep=.118f*edge-.045f*Cos(3*PI*q);
                        ink=.25f+.23f*t+.45f*Cup(stream)+.13f*rim;
                        break;
                    case Aspect.Frost:
                        // Shallow paired facets turn into a cut glass edge.
                        fold=.195f*(Peak(pitch+.121f*bight)-.48f);
                        sweep=.067f*edge-.064f*fan;
                        ink=.29f+.33f*t+.21f*rib+.17f*rim-.116f*Sin(PI*pitch);
                        break;
                    case Aspect.Bloom:
                        // Veins divide and the tissue cups between them.
                        fold=.116f*Cos(PI*pitch)+.062f*bight;
                        sweep=.071f-.121f*edge;
                        float vein=Pow(Cup(pitch-.256f*bight),4);
                        ink=.212f+.32f*t+.22f*fan+.18f*vein+.133f*rim;
                        break;
                    case Aspect.Storm:
                        fold=.147f*wind+.044f*Cos(PI*pitch-2*t);
                        sweep=.18f*Sin(q*7.7f)-.09f*q;
                        ink=.33f+.188f*t+.211f*wind+.219f*Pow(Cup(pitch+.22f*wind),3);
                        break;
                    case Aspect.Moon:
                        // A smooth, deep smile with a rolling satin face.
                        fold=.111f*Sin(6*t+q*5)+.033f*Cos(PI*pitch);
                        sweep=.24f*q*q-.046f;
                        ink=.24f+.38f*t+.139f*Cos(6*t+q*5)+.113f*fan+.162f*rim;
                        break;
                    default:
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
                    float camber,lead,stop;
                    switch(art.Path)
                    {
                        case AspectBranch.Phoenix:
                            float flame=Cup(stream-.15f*bight);
                            camber=.208f*Sin(Tau*stream-6*t)+.069f*wind;
                            lead=.227f*edge+.078f*Sin(9*q);
                            stop=.147f+.149f*t+.674f*flame*flame+.122f*rim;
                            break;
                        case AspectBranch.Caldera:
                            float tile=Peak(pitch+.145f*Peak(2.4f*t));
                            float crack=Seam(t-.417f-.241f*Peak(pitch*.61f));
                            camber=.216f*(Min(.78f,tile)-.426f)-.049f*crack;
                            lead=.102f*Peak(.77f*pitch)-.138f*edge;
                            stop=.095f+.137f*tile+.668f*Max(crack,Ease(.24f,0,tile));
                            break;
                        case AspectBranch.Glacier:
                            float facet=Peak(.5f*pitch+.167f*t);
                            camber=.347f*(facet-.533f)+.064f*rib;
                            lead=.208f*edge-.091f*Peak(.5f*pitch);
                            stop=.25f+.25f*t+.326f*facet+.154f*rim+.161f*Ease(.868f,1,rib);
                            break;
                        case AspectBranch.Snowfall:
                            float bank=Cos(4.5f*q-3.7f*t);
                            camber=.074f*Cos(PI*pitch)+.119f*bank;
                            lead=.09f-.191f*edge;
                            stop=.52f+.302f*t+.103f*bank+.145f*Seam(t-.68f-.091f*Cos(5*q));
                            break;
                        case AspectBranch.Orchard:
                            float petal=Pow(fan,.4f);
                            camber=.21f*fan-.087f-.153f*bight;
                            lead=-.178f*edge+.136f*petal;
                            stop=.205f+.355f*t+.154f*petal+.188f*rim+.132f*Pow(fan,5);
                            break;
                        case AspectBranch.Briar:
                            float bark=Peak(pitch-.137f*Sin(5*t));
                            camber=.249f*(bark-.51f)+.064f*wind;
                            lead=.148f*edge-.14f*Peak(.5f*pitch);
                            stop=.22f+.161f*t+.26f*bark+.324f*Pow(bark,7)-.101f*fan;
                            break;
                        case AspectBranch.Tempest:
                            camber=.257f*Sin(6*q-6*t)+.065f*Sin(11*q-9*t);
                            lead=.23f*Sin(q*4)-.134f*Cos(8*q);
                            stop=.339f+.19f*t+.248f*Sin(6*q-6*t)+.224f*Cup(stream+.37f*t);
                            break;
                        case AspectBranch.Lightning:
                            float kink=Peak(pitch+.32f*Peak(3.2f*t));
                            camber=.273f*(kink-.5f)+.118f*(Peak(2.5f*t)-.5f);
                            lead=.213f*Peak(4.5f*q)-.103f;
                            stop=.132f+.224f*t+.588f*Ease(.61f,.94f,kink)+.13f*rim;
                            break;
                        case AspectBranch.Aurora:
                            float curtain=Sin(Tau*stream+2*t);
                            camber=.206f*curtain+.084f*Sin(7*q-4*t);
                            lead=.218f*q*q+.142f*Sin(7*q);
                            stop=.313f+.284f*t+.265f*curtain+.167f*Cos(8*t+4*q);
                            break;
                        case AspectBranch.Eclipse:
                            float curl=Cup(stream-.15f*Sin(7*t));
                            camber=.22f*Sin(PI*pitch-5*t)+.084f*wind;
                            lead=.236f*q*q-.086f*Sin(10*q);
                            stop=.037f+.128f*t+.17f*curl+.393f*Pow(curl,8)*t+.408f*Pow(rim,4);
                            break;
                        case AspectBranch.Daybreak:
                            float opening=.5f+.5f*Cos(PI*q);
                            camber=.163f*(fan-.461f)+.094f*opening;
                            lead=.171f*opening-.159f*edge;
                            stop=.224f+.27f*t+.288f*opening+.155f*fan+.113f*rim;
                            break;
                        default: // Starfall
                            float molten=Pow(Cup(.5f*pitch-.112f*bight),2);
                            camber=.246f*molten-.107f+.074f*wind;
                            lead=.161f*edge-.164f*q;
                            stop=.172f+.142f*t+(.224f+.569f*t)*molten+.189f*rim;
                            break;
                    }
                    sweep=Lerp(sweep,lead,blend);
                    fold=Lerp(fold,camber,Ease(0,.86f,blend));
                    ink=Lerp(ink,stop,blend);
                }
                float flare=Ease(.04f,.94f,k);
                Fold=fold*(.36f*k+.64f*flare);
                Sweep=sweep*k;
                float wash=Ease(.88f-.92f*k,1.32f-.94f*k,.64f*t+.36f*edge);
                Color=Mix(natural,art.Paint(Clamp01(ink)),k*(.53f+.47f*wash)+.174f*k*k);
            }
        }

        // The body wave drives the stock, including the vertical stroke of
        // a whale. Separate children of its terminal joint let the blades
        // cup against that stroke even when axial animation damps all wag.
        int[] foilRays;
        void RigFoil(Vector3 seat)
        {
            foilRays=new int[13];
            for(int i=0;i<foilRays.Length;i++)
                foilRays[i]=Joint("Fin ray "+i,seat,tail[^1]);
        }

        Skin FoilWeight(float q)=>Chain(foilRays,.5f+.5f*q);

        // Opening angle, flutter across the face and twist along the spar.
        // On a fork, the narrow outer arm recovers first. A fan closes
        // around the midline.
        static Vector3 FinGesture(TailArt art,float clock,float q)
        {
            float edge=Abs(q);
            float s=q;
            float pulse=clock*2.4f-1.62f*edge;
            float ripple=Sin(clock*4.1f-2.4f*s);
            float swell=Sin(clock*1.52f-1.53f*edge);
            float lift=Sin(pulse);
            float gale=3.42f*clock-2.8f*s;
            float gust=Sin(gale)+.26f*Cos(1.83f*gale);
            float beat=Pow(Max(0,Sin(2.93f*clock-1.7f*edge)),7);
            var from=art.Family switch {
                Aspect.Fire=>new Vector3(3*ripple,6*ripple+1.6f*Sin(2.5f*gale),3*gust),
                Aspect.Frost=>new Vector3(.48f*lift,2*Cos(1.53f*clock),.49f*swell),
                Aspect.Bloom=>new Vector3(5*swell,3*Cos(clock*1.89f-3*edge),lift),
                Aspect.Storm=>new Vector3(5*gust,8*gust,3*ripple),
                Aspect.Moon=>new Vector3(-3*swell,6*Sin(1.58f*clock-2.31f*s),3*lift),
                _=>new Vector3(4*lift,4*Cos(pulse),1.67f*swell)
            };
            if(art.Path==AspectBranch.None)return from*art.Strength;
            float drag=Cos(1.3f*clock-3.7f*edge);
            var to=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(6*beat-1,9*ripple,5*gust),
                AspectBranch.Caldera=>new Vector3(.93f*swell,2.73f*lift,.78f*lift),
                AspectBranch.Glacier=>new Vector3(0,1.6f*Cos(clock*1.22f),0),
                AspectBranch.Snowfall=>new Vector3(2*swell,5*drag,3*Sin(2.23f*clock-1.4f*s)),
                AspectBranch.Orchard=>new Vector3(6*swell,5*Cos(clock-3.46f*edge),1.83f*swell),
                AspectBranch.Briar=>new Vector3(2*beat,1.53f*lift+3*beat,2*Cos(1.93f*clock)),
                AspectBranch.Tempest=>new Vector3(4*gust,11*gust,5*Sin(gale+.73f)),
                AspectBranch.Lightning=>new Vector3(-6*beat,3*ripple+10*beat,3*beat),
                AspectBranch.Aurora=>new Vector3(2.51f*lift,8*Sin(2.42f*clock-3.33f*s),4*Cos(pulse)),
                AspectBranch.Eclipse=>new Vector3(6*drag,7*Sin(1.26f*clock-3.27f*s),5*drag),
                AspectBranch.Daybreak=>new Vector3(6*lift,3*Cos(pulse),2*swell),
                _=>new Vector3(2.46f*swell,5*Cos(1.98f*clock-3.87f*edge),3*drag)
            };
            return Vector3.Lerp(from,to,art.At(edge));
        }

        void PoseFoil(float time,float travel,float u,ref float pitch,ref float wag,ref float roll)
        {
            if(foilRays==null || u<.999f)return;
            bool fluke=Has(Branch.FlukeTail);
            bool fan=Has(Trait.FanTail);
            float plane=(genes[Modifier.TailPlane]-genes.Default(Modifier.TailPlane))*5;
            var turn=Quaternion.AngleAxis(plane,Vector3.forward);
            var undo=Quaternion.Inverse(turn);
            float size=Min(1.27f,Sqrt(genes.Scale(Modifier.TailFlex)));
            float load=HasLegs || !genes.Swims ? .48f:1;
            // Offset the gesture slightly on each stroke. Scaling elapsed
            // time by travel would jump the phase as the swimmer speeds up.
            float clock=time+.067f*travel*Sin(Tau*motion.wave);
            for(int j=0;j<foilRays.Length;j++)
            {
                float q=2*j/(foilRays.Length-1f)-1;
                float free=Abs(q);
                var a=(fluke?FlukeGesture(tailArt,clock,Tau*motion.wave,travel,free):
                    FinGesture(tailArt,clock,q))*size;
                if(fluke)
                {
                    // Conserve the mean vertical travel at the midline.
                    float cup=Sin(Tau*motion.wave-2.3f*free)*travel;
                    float heave=free*(.72f*a.y+2.77f*cup*tailArt.Strength);
                    bones[foilRays[j]].localRotation=turn*Quaternion.Euler(
                        .47f*heave*load,.36f*a.x*q,-q*(heave+.44f*a.z)*load)*undo;
                }
                else
                {
                    float flare=(fan?1:.63f)*(a.x+.21f*travel*a.y)*q*load;
                    float flex=fan?.82f*Ease(0,.68f,free):free;
                    bones[foilRays[j]].localRotation=turn*Quaternion.Euler(
                        -flare,flex*a.y,-q*(a.z+.42f*a.y))*undo;
                }
            }
        }

        // A rounded bay, a pointed ray and a sharp notch. These functions
        // describe the skin between the rays, never separate tip geometry.
        static float FoilBay(float x,float center,float width)
        {
            float d=(x-center)/width;
            return Sqrt(Max(0,1-d*d));
        }
        static float FoilPoint(float x,float center,float width)=>Max(0,1-Abs(x-center)/width);
        static float FoilStream(float x,float center,float width)
        {
            float f=FoilPoint(x,center,width);
            return f*f;
        }

        // A shark carries much more blade above the stock than below it.
        // Three curves independently set the fork's height, leading edge
        // and chord. Only the short lower arm is constrained by the floor.
        static Vector3 ForkCut(TailArt art,float q)
        {
            float t=Abs(q);
            float a=Ease(-.31f,.31f,q);
            float p=t*t;
            float run=t*(.74f+.26f*a);
            float sweep=run*(.79f+.69f*t);
            float shaft=-.31f*(1-t);
            float slash=.24f+.4f*(1-t);
            var baseCut=art.Family switch {
                // A torch-like dorsal lobe with a short, broad counterlobe.
                Aspect.Fire=>new Vector3(1.38f,
                    shaft+sweep+.32f*a*Sin(t*Tau)*t,
                    slash+.83f*FoilStream(q,.55f,.29f)+.39f*FoilPoint(q,-.27f,.29f)),
                // Ice makes short triangular shoulders and a chisel point.
                Aspect.Frost=>new Vector3(.97f,
                    shaft+.39f*run+.44f*Max(0,t-.71f),
                    .72f+.72f*FoilPoint(t,.69f,.31f)-.34f*FoilPoint(t,.2f,.2f)),
                // Two rounded leaves with a smaller bud in the central cleft.
                Aspect.Bloom=>new Vector3(.87f,
                    shaft+.77f*run-.22f*Sin(PI*t),
                    .46f+.82f*FoilBay(t,.54f,.41f)+.39f*FoilBay(t,0,.15f)),
                // Pressure bends the sail in opposite directions on the two sides.
                Aspect.Storm=>new Vector3(1.13f,
                    shaft+sweep+.43f*Sin(Tau*q)*t,
                    slash+.79f*FoilPoint(q,-.57f,.32f)+.51f*FoilBay(q,.74f,.26f)),
                Aspect.Moon=>new Vector3(1.46f,
                    shaft+run*(.52f+1.24f*p),
                    .31f+.33f*(1-t)-.14f*Sin(PI*t)),
                // A deep, broad central vane sends ridges out to the corners.
                _=>new Vector3(1.05f,shaft+.29f*run,
                    .72f+.89f*FoilBay(t,0,.77f)+.23f*FoilPoint(t,.8f,.2f))
            };
            if(art.Path==AspectBranch.None)return baseCut;
            var cut=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(1.42f,
                    shaft+run*(1.62f+.48f*t)-.37f*Sin(PI*t),
                    .3f+.38f*(1-t)+1.14f*FoilStream(t,.66f,.29f)+.78f*FoilStream(t,.3f,.23f)),
                AspectBranch.Caldera=>new Vector3(.82f,
                    shaft+.42f*run+.91f*Max(0,t-.66f),
                    1.25f-.55f*FoilPoint(t,.44f,.1f)-.44f*FoilPoint(t,.78f,.09f)+.24f*FoilPoint(t,.1f,.3f)),
                AspectBranch.Glacier=>new Vector3(1.31f,
                    shaft+.94f*run+.72f*Max(0,t-.58f),
                    .29f+1.23f*FoilPoint(t,.79f,.21f)+.97f*FoilPoint(t,.4f,.22f)+.42f*FoilPoint(t,0,.16f)),
                AspectBranch.Snowfall=>new Vector3(.86f,
                    shaft+.48f*run-.24f*Sin(PI*t),
                    .9f+.54f*FoilBay(t,.54f,.46f)+.27f*FoilBay(t,0,.19f)),
                AspectBranch.Orchard=>new Vector3(1.09f,
                    shaft+.32f*run,
                    .49f+.91f*FoilBay(t,.69f,.31f)+1.18f*FoilBay(t,.14f,.24f)-.21f*FoilPoint(t,.69f,.08f)),
                AspectBranch.Briar=>new Vector3(1.44f,
                    shaft+run*(.84f+.71f*t)-.15f*FoilPoint(t,.79f,.14f),
                    slash+.9f*FoilStream(t,.73f,.19f)+.78f*FoilStream(t,.42f,.2f)+.6f*FoilStream(t,.13f,.16f)),
                AspectBranch.Tempest=>new Vector3(1.23f,
                    shaft+run*(1.2f+.82f*t)+.56f*Sin(Tau*q+.45f)*t,
                    slash+.83f*FoilBay(q,.82f,.18f)+.62f*FoilBay(q,-.4f,.31f)),
                AspectBranch.Lightning=>new Vector3(1.2f,
                    shaft+.99f*run+.29f*FoilPoint(t,.57f,.23f),
                    .31f+.31f*(1-t)+1.38f*FoilPoint(t,.65f,.17f)+.85f*FoilPoint(t,.25f,.17f)),
                AspectBranch.Aurora=>new Vector3(1.17f,
                    shaft+run*(1.39f+1.03f*t)+.34f*Sin(8*q)*t,
                    .58f+.66f*FoilBay(t,.62f,.32f)+.48f*FoilBay(t,0,.26f)),
                AspectBranch.Eclipse=>new Vector3(1.47f,
                    shaft+run*(2.16f-.82f*p)+.33f*Sin(PI*2.5f*t)*t,
                    .24f+.36f*(1-t)+1.31f*FoilStream(t,.76f,.17f)+1.01f*FoilStream(t,.41f,.2f)),
                AspectBranch.Daybreak=>new Vector3(.93f,
                    shaft+.18f*run,
                    .85f+1.12f*(1-p)+.12f*Cos(17*t)),
                _=>new Vector3(.98f,shaft+.46f*run+.61f*(1-a)*p,
                    .48f+1.76f*FoilStream(q,-.28f,.52f)+.78f*FoilBay(q,.28f,.38f)+.74f*FoilPoint(t,.82f,.17f))
            };
            return Vector3.Lerp(baseCut,cut,art.At(.68f+.32f*t));
        }

        // Fan fins grow by unfurling the angle of the supporting rays and
        // changing their relative lengths. The third component is a bend
        // shared across the entire fan at a given radius.
        static Vector3 FanCut(TailArt art,float q)
        {
            float t=Abs(q);
            float fringe=FoilPoint(t,.56f,.16f);
            var baseCut=art.Family switch {
                Aspect.Fire=>new Vector3(.875f,
                    .95f+.94f*FoilStream(q,.28f,.51f)+.77f*FoilPoint(q,-.49f,.37f)+.55f*FoilPoint(q,.91f,.27f),.2f),
                Aspect.Frost=>new Vector3(1.24f,
                    .96f+.5f*FoilPoint(t,.66f,.31f)+.61f*FoilPoint(t,0,.37f),0),
                Aspect.Bloom=>new Vector3(1.35f,
                    .82f+.77f*FoilBay(t,.65f,.35f)+.65f*FoilBay(t,0,.29f),.035f),
                Aspect.Storm=>new Vector3(.96f,
                    1.23f+.47f*Sin(7*q)+.16f*Cos(12*q),-.28f),
                Aspect.Moon=>new Vector3(.83f,
                    .77f+1.29f*Pow(t,2.47f),0),
                _=>new Vector3(1.41f,1.53f-.33f*t*t+.13f*Cos(7*PI*q),0)
            };
            if(art.Path==AspectBranch.None)return baseCut;
            var cut=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(.82f,
                    .83f+1.42f*FoilStream(t,0,.49f)+.94f*fringe+.92f*FoilStream(t,.92f,.31f),.11f),
                AspectBranch.Caldera=>new Vector3(1.17f,
                    1.31f-.57f*FoilPoint(t,.32f,.14f)-.44f*FoilPoint(t,.78f,.1f)-.26f*FoilPoint(t,1,.12f),-.04f),
                AspectBranch.Glacier=>new Vector3(1.1f,
                    .8f+1.1f*FoilPoint(t,.79f,.23f)+.91f*FoilPoint(t,.36f,.19f)+.54f*FoilPoint(t,0,.17f),0),
                AspectBranch.Snowfall=>new Vector3(1.26f,
                    1.14f+.43f*Cos(q*PI*.73f)+.087f*Cos(19*q),-.11f),
                AspectBranch.Orchard=>new Vector3(1.43f,
                    .85f+.97f*FoilBay(t,0,.2f)+.85f*FoilBay(t,.405f,.2f)+.71f*FoilBay(t,.81f,.2f)-.19f*Cos(5*PI*t),0),
                AspectBranch.Briar=>new Vector3(1.31f,
                    .78f+.97f*FoilStream(t,.92f,.31f)+1.13f*FoilStream(t,.53f,.24f)+.94f*FoilStream(t,.16f,.18f),-.12f),
                AspectBranch.Tempest=>new Vector3(.83f,
                    1.41f+.44f*Sin(5*q+.81f)-.33f*Cos(11*q),-.34f),
                AspectBranch.Lightning=>new Vector3(1.16f,
                    .79f+.88f*FoilPoint(t,0,.23f)+1.23f*FoilPoint(t,.54f,.23f)+.57f*FoilPoint(t,1,.29f),.09f),
                AspectBranch.Aurora=>new Vector3(.91f,
                    1.18f+.67f*t*t+.31f*Cos(t*Tau*1.18f)+.12f*Sin(q*6),.24f),
                AspectBranch.Eclipse=>new Vector3(.84f,
                    .71f+1.56f*Pow(t,5)+.92f*FoilStream(t,.55f,.27f)+.68f*FoilStream(t,0,.21f),-.08f),
                AspectBranch.Daybreak=>new Vector3(1.49f,1.51f+.18f*Cos(PI*t)-.19f*FoilPoint(t,.81f,.11f),0),
                _=>new Vector3(.86f,
                    .99f+1.23f*FoilStream(q,-.2f,.42f)+.84f*FoilPoint(q,.46f,.21f)+.91f*FoilPoint(t,.87f,.26f),-.19f)
            };
            return Vector3.Lerp(baseCut,cut,art.At(.9f));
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
            RigFoil(fork);
            float height=.659f+.628f*rank;
            float keep=HasLegs?.046f:.126f+.041f*L(Trait.Sinuous);
            float lower=Max(.045f,Min(.809f*height,fork.y-keep));
            float spread=Lerp(1,ForkCut(art,1).x,art.Strength);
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
                float heightAt=i<0?Min(lower,spread*.809f*height):height*spread;
                float y=q*heightAt;
                float arc=size*Ease(0,.71f,t);
                var cut=ForkCut(art,q);
                float weight=k*(.43f+.57f*k);
                lead=Lerp(lead,cut.y*size,weight);
                float bow=arc*spar.Sweep*.16f;
                float breadth=Lerp(chord,size*cut.z,weight);
                float roll=arc*spar.Fold*(.28f+.52f*t);
                var skin=FoilWeight(q);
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
                    mesh.Point(fork+new Vector3(x,y,z),web.Color,skin,Finish.Enamel,q,2*u-1,station);
                }
                // Leave the fork fixed. The lower arm has a shorter lever
                // and much less room to flex above the ground.
                float flex=(i<0?.017f:.045f)*size*k*t;
                DetailRange(ring,Detail.TailFoil,.5f+.5f*q,flex);
                if(i>-slices)mesh.Band(ring-sides,sides);
                if(Abs(i)==slices)mesh.Pole(ring,sides,new Vector3(0,y,reach+bow).normalized);
            }
            for(int j=0;j<6;j++)
                PolarLine(first+slices*sides+j*sides/6,slices,j%2==0?sides:-sides,2.4f*j,.073f*size);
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
            RigFoil(seat);
            float width=.523f+.566f*rank;
            var silhouette=FanCut(art,0);
            float weight=k*(.42f+.58f*k);
            width=Lerp(width,silhouette.x*(.73f+.27f*rank),weight);
            var ink=Mix(Colors.Ink,Hex(0x15243c),.31f);
            var tint=Mix(Colors.Accent,Colors.Base,.26f);
            var pearl=Mix(Colors.Glow,Colors.Belly,.52f);
            float shrink=1;
            if(!genes.Swims)
            {
                float room=Max(.11f,seat.y-.16f);
                float fall=.062f+size*(1+.113f+.243f*mature+1.037f*k)*Sin(Min(PI*.5f,width+.28f*k));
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
                var tip=FanCut(art,q);
                float fringe=.113f*q*q-.054f*flute*(1-k)+mature*(.243f*q*q-.169f*Sin(PI*lane));
                float extent=Lerp(1+fringe,tip.y,weight);
                // Root and trailing hem remain in register. The rays bow
                // gently in the middle without crossing the next ray.
                float angle=q*width;
                float bend=weight*tip.z;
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
                    float radius=t*extent;
                    float radial=size*radius+.05f;
                    float theta=angle+bend*Sin(1.37f*radius);
                    float split=Ease(.43f,.76f,t)*Pow(1-ribs,3);
                    float spine=Max(crest,.66f*split);
                    float fold=size*t*(.184f*web.Sweep+web.Fold+.034f*flute*(1-k));
                    float relief=size*(.012f+.046f*spine)*Sqrt(Max(0,belly));
                    // Lift the whole fan as the ground approaches. Crushing
                    // only the lower half puts a kink across the middle ray.
                    float y=Lerp(Sin(theta)*radial,radial-.05f,.5f*(1-shrink));
                    float z=Cos(theta)*radial-.05f;
                    var skin=t<.24f?Chain(tail,.76f+.24f*Ease(0,.24f,t)):FoilWeight(q*Ease(.24f,.5f,t));
                    float shine=art.Path is AspectBranch.Eclipse or AspectBranch.Caldera ? .18f : .39f;
                    var color=Mix(web.Color,art.Light,shine*spine*k*(.38f+.62f*t));
                    mesh.Point(seat+new Vector3(fold+relief,y,z),color,skin,Finish.Membrane,q,flute,t);
                    mesh.Point(seat+new Vector3(fold-relief,y,z),color,skin,Finish.Membrane,q,flute,t);
                }
                // Opposite vertices share the same phase. A ray bends
                // through both surfaces and carries its little forks.
                float flex=size*k*(.073f+.038f*edge);
                DetailRange(start,Detail.TailFoil,lane,flex);
                if(j%10==0)PolarLine(start,rows,2,j*.24f,.079f*size);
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
