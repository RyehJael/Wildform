using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Profiles in the plane of a fin. The three coordinates are lateral
        // curl, rise and travel aft, measured from each ray's own socket.
        // Carving the edge and laying in the ribs both use the same map.
        static class FinContours
        {
            static float Peak(float u,float center,float width)=>Rounded((u-center)/width);
            static float Tooth(float u,float center,float width)=>Max(0,1-Abs(u-center)/width);
            static float Facet(float u,float center,float width)=>Clamp01(2-2*Abs(u-center)/width);
            static float Lobe(float u,float n)=>Sqrt(Abs(Sin(u*PI*n)));

            // Single hydrofoil. Sweep is a function of actual height, so the
            // trailing notches follow the curve of the leading blade.
            public static Vector3 Keel(SurfaceArt a,float u,float t)
            {
                float arch=Sin(PI*u),h;
                switch(a.Family)
                {
                    case Aspect.Fire:
                        h=.24f+1.04f*Peak(u,.24f,.182f)+.62f*Peak(u,.68f,.15f)+.21f*Peak(u,.94f,.07f);
                        break;
                    case Aspect.Frost:
                        h=.3f+1.04f*Tooth(u,.42f,.44f)+.46f*Tooth(u,.89f,.19f);
                        break;
                    case Aspect.Bloom:
                        h=.21f+1.02f*Pow(Max(0,arch),.42f)*(1-.079f*Abs(Sin(u*PI*6)));
                        break;
                    case Aspect.Storm:
                        h=.27f+.94f*Peak(u,.11f,.285f)+.46f*Peak(u,.67f,.22f)-.14f*Tooth(u,.52f,.13f);
                        break;
                    case Aspect.Moon:
                        h=.13f+1.03f*Pow(1-u,1.91f)+.22f*Peak(u,1,.14f);
                        break;
                    default:
                        h=.21f+(.32f+.72f*arch)*(.65f+.35f*Abs(Cos(4*u*PI)));
                        break;
                }
                // Phoenix opens a great swept pinion with separated fingers.
                // Caldera cuts the foil into a dark lip and a jagged cleft.
                float edge=a.Path switch {
                    AspectBranch.Phoenix=>.21f+(1.16f-.49f*u)*(.32f+.68f*Lobe(u,4)),
                    AspectBranch.Caldera=>.24f+.24f*arch+.44f*Facet(u,.23f,.206f)+.29f*Facet(u,.76f,.225f)+.14f*Tooth(u,.16f,.08f),
                    AspectBranch.Glacier=>.34f+.64f*Facet(u,.34f,.39f)+.51f*Tooth(u,.21f,.136f)+.57f*Tooth(u,.85f,.242f),
                    AspectBranch.Snowfall=>.16f+.77f*Pow(Max(0,arch),.38f)*(.79f+.21f*Lobe(u,3)),
                    AspectBranch.Orchard=>.21f+(.57f+.27f*arch)*Lobe(u,3)+.18f*arch,
                    AspectBranch.Briar=>.175f+.9f*Peak(u,.77f,.177f)+.53f*Tooth(u,.37f,.16f)+.32f*Tooth(u,.1f,.08f),
                    AspectBranch.Tempest=>.21f+.3f*Peak(u,.62f,.48f)+.19f*Peak(u,.186f,.201f)+.217f*Lobe(u,3),
                    AspectBranch.Lightning=>.138f+1.33f*Tooth(u,.299f,.248f)+.88f*Tooth(u,.776f,.217f),
                    AspectBranch.Aurora=>.223f+.482f*(1-u)+.21f*Cos(3*PI*u)+.315f*arch,
                    AspectBranch.Eclipse=>.27f+.92f*Peak(u,.177f,.14f)+.81f*Peak(u,.829f,.118f),
                    AspectBranch.Daybreak=>.38f+(.63f+.39f*u)*(.34f+.66f*Abs(Cos(PI*5*u))),
                    AspectBranch.Starfall=>.165f+1.09f*Peak(u,.096f,.148f)+(.66f-.44f*u)*Abs(Cos(u*PI*6)),
                    _=>h
                };
                float branch=a.At(t), y=t*Lerp(h,edge,branch);
                float flute=Sin(PI*u*5);
                float z=a.Family switch {
                    Aspect.Fire=>.371f*y+.14f*Sin(6.53f*y),
                    Aspect.Frost=>-.102f*y,
                    Aspect.Bloom=>.277f*y*y-.231f*Sin(PI*y),
                    Aspect.Storm=>.724f*y+.111f*Sin(3.6f*PI*y),
                    Aspect.Moon=>.57f*y-.473f*Sin(PI*y),
                    _=>.19f*y
                };
                float rake=a.Path switch {
                    AspectBranch.Phoenix=>.63f*y*y+.11f*y,
                    AspectBranch.Caldera=>.16f*y+.089f*PingPong(6*y,1),
                    AspectBranch.Glacier=>.478f*y,
                    AspectBranch.Snowfall=>.29f*y*y-.12f*y,
                    AspectBranch.Orchard=>.12f*y,
                    AspectBranch.Briar=>.152f*y-.71f*y*y,
                    AspectBranch.Tempest=>.94f*y+.178f*Sin(6.2f*y),
                    AspectBranch.Lightning=>.274f*y+.253f*PingPong(4.26f*y,1),
                    AspectBranch.Aurora=>1.28f*y*y,
                    AspectBranch.Eclipse=>.71f*y-.264f*Sin(6.04f*y),
                    AspectBranch.Daybreak=>-.296f*y,
                    AspectBranch.Starfall=>.876f*y,
                    _=>z
                };
                float x=a.Family switch {
                    Aspect.Fire=>.094f*Sin(8*y+13*u),
                    Aspect.Frost=>.087f*(2*PingPong(u*6,1)-1),
                    Aspect.Bloom=>.133f*Sin(Tau*u)+.033f*flute,
                    Aspect.Storm=>.121f*Sin(4*PI*y+6*u),
                    Aspect.Moon=>.115f*Sin(PI*y+8*u),
                    _=>.075f*flute
                };
                float fold=a.Path switch {
                    AspectBranch.Phoenix=>.135f*Sin(4*PI*u),
                    AspectBranch.Caldera=>.12f*Sin(PI*u*3),
                    AspectBranch.Glacier=>.22f*(PingPong(u*5,1)-.5f),
                    AspectBranch.Snowfall=>.057f*Sin(6*PI*u),
                    AspectBranch.Orchard=>.159f*Sin(3*PI*u),
                    AspectBranch.Briar=>.19f*Cos(3*PI*u+y),
                    AspectBranch.Tempest=>.087f*Sin(8*u+5*y),
                    AspectBranch.Lightning=>.079f*Sin(9*u),
                    AspectBranch.Aurora=>.15f*Sin(8*u+9*y),
                    AspectBranch.Eclipse=>.237f*Sin(2*PI*u+2*y),
                    AspectBranch.Daybreak=>.085f*Cos(5*PI*u),
                    AspectBranch.Starfall=>.127f*Sin(PI*6*u),
                    _=>x
                };
                return new Vector3(t*Lerp(x,fold,branch),y,Lerp(z,rake,branch));
            }

            // A rorqual has a long waterline and very little vertical reach.
            // Use the length of the root to open low steps, shoals and flukes
            // instead of scaling down the tall triangular dorsal.
            public static Vector3 Sickle(SurfaceArt a,float u,float t)
            {
                float s=Sin(PI*u),h;
                switch(a.Family)
                {
                    case Aspect.Fire:h=.36f+1.46f*Peak(u,.38f,.26f)+.76f*Peak(u,.84f,.135f);break;
                    case Aspect.Frost:h=.18f+1.75f*Tooth(u,.63f,.56f)+.59f*Tooth(u,.226f,.145f);break;
                    case Aspect.Bloom:h=.14f+1.26f*Lobe(u,2)+.34f*u;break;
                    case Aspect.Storm:h=.26f+.72f*Peak(u,.31f,.241f)+1.35f*Peak(u,.859f,.194f);break;
                    case Aspect.Moon:h=.17f+1.55f*Peak(u,.27f,.201f)+.48f*Peak(u,.94f,.16f);break;
                    default:h=.32f+1.41f*s*(.55f+.45f*Abs(Cos(PI*4*u)));break;
                }
                float edge=a.Path switch {
                    AspectBranch.Phoenix=>.24f+(.81f+1.37f*u)*(.257f+.743f*Lobe(u,4)),
                    AspectBranch.Caldera=>.28f+.98f*Facet(u,.324f,.25f)+.661f*Facet(u,.77f,.22f)+.12f*PingPong(14*u,1),
                    AspectBranch.Glacier=>.5f+1.54f*Facet(u,.46f,.314f)+.76f*Tooth(u,.84f,.112f),
                    AspectBranch.Snowfall=>.32f+(.48f+.71f*s)*(.66f+.34f*Lobe(u,5)),
                    AspectBranch.Orchard=>.32f+(1.04f+.777f*s)*Lobe(u,3),
                    AspectBranch.Briar=>.23f+.92f*Tooth(u,.32f,.124f)+1.49f*Tooth(u,.62f,.184f)+1.97f*Tooth(u,.89f,.15f),
                    AspectBranch.Tempest=>.28f+.48f*s+.286f*Lobe(u,4),
                    AspectBranch.Lightning=>.28f+1.89f*Tooth(u,.18f,.17f)+1.4f*Tooth(u,.52f,.171f)+.67f*Tooth(u,.79f,.108f),
                    AspectBranch.Aurora=>.37f+.44f*Sin(2.38f*PI*u)+1.26f*s,
                    AspectBranch.Eclipse=>.21f+1.22f*Peak(u,.104f,.104f)+1.94f*Peak(u,.721f,.147f),
                    AspectBranch.Daybreak=>.46f+(.57f+1.16f*u)*(.32f+.68f*Abs(Cos(6*PI*u))),
                    AspectBranch.Starfall=>.22f+(.346f+1.51f*Pow(1-u,1.93f))*(.58f+.42f*Abs(Cos(7*PI*u))),
                    _=>h
                };
                float b=a.At(t),y=t*Lerp(h,edge,b);
                float z=a.Family switch {
                    Aspect.Fire=>.39f*y+.18f*Sin(y*5),
                    Aspect.Frost=>.37f*y,
                    Aspect.Bloom=>.18f*y-.36f*Sin(2.33f*y),
                    Aspect.Storm=>.75f*y+.21f*Sin(5*y),
                    Aspect.Moon=>.47f*y-.67f*Sin(2.3f*y),
                    _=>-.057f*y
                };
                float rake=a.Path switch {
                    AspectBranch.Phoenix=>.84f*y,
                    AspectBranch.Caldera=>.046f*y,
                    AspectBranch.Glacier=>-.18f*y,
                    AspectBranch.Snowfall=>.17f*y*y,
                    AspectBranch.Orchard=>.145f*y,
                    AspectBranch.Briar=>.36f*y-.44f*y*y,
                    AspectBranch.Tempest=>1.03f*y+.182f*Sin(5.74f*y),
                    AspectBranch.Lightning=>.57f*y+.31f*PingPong(y*3,1),
                    AspectBranch.Aurora=>.73f*y*y,
                    AspectBranch.Eclipse=>.57f*y-.39f*Sin(3.21f*y),
                    AspectBranch.Daybreak=>-.32f*y,
                    AspectBranch.Starfall=>1.33f*y,
                    _=>z
                };
                float x=a.Family switch {
                    Aspect.Frost=>.22f*(PingPong(6*u,1)-.5f),
                    Aspect.Storm=>.23f*Sin(10*u+y*4),
                    Aspect.Bloom=>.365f*Sin(2*PI*u),
                    Aspect.Moon=>.195f*Sin(7*u-y*2),
                    Aspect.Fire=>.135f*Sin(5*y-12*u),
                    _=>.19f*Sin(4*PI*u)
                };
                float fold=a.Path switch {
                    AspectBranch.Orchard=>.42f*Sin(3*PI*u),
                    AspectBranch.Briar=>.216f*Sin(y*2+9*u),
                    AspectBranch.Tempest=>.143f*Cos(11*u-4*y),
                    AspectBranch.Aurora=>.3f*Sin(4*y-11*u),
                    AspectBranch.Eclipse=>.36f*Cos(PI*u),
                    AspectBranch.Phoenix=>.31f*Sin(4*PI*u),
                    _=>.19f*(PingPong(u*9,1)-.5f)
                };
                return new Vector3(t*Lerp(x,fold,b),y,Lerp(z,rake,b));
            }

            // Long leather webs. A saddle is cut between the tall fore-ribs
            // and a second display on the rump. Wind loads the whole cloth.
            public static Vector3 Sail(SurfaceArt a,float u,float t,int cells)
            {
                float s=Sin(PI*u),arch=.39f+.59f*s;
                float flute=Abs(Sin(PI*cells*u)), tooth=Abs(2*PingPong(cells*u,1)-1);
                float h=a.Family switch {
                    Aspect.Fire=>.26f+1.4f*Peak(u,.257f,.121f)+.94f*Peak(u,.552f,.095f)+.55f*Peak(u,.812f,.087f)+.18f*(1-flute),
                    Aspect.Frost=>.24f+1.41f*Tooth(u,.42f,.324f)+.66f*Tooth(u,.817f,.216f)+.27f*tooth,
                    Aspect.Bloom=>.19f+(.54f+.81f*s)*Lobe(u,3)+.07f*flute,
                    Aspect.Storm=>.26f+1.13f*Peak(u,.134f,.19f)+.956f*Peak(u,.784f,.23f)+.21f*Cos(PI*6*u),
                    Aspect.Moon=>.24f+1.38f*Peak(u,.135f,.142f)+.78f*Peak(u,.904f,.167f),
                    _=>.29f+(.4f+1.03f*s)*(.65f+.35f*Abs(Cos(8*PI*u)))
                };
                float edge=a.Path switch {
                    AspectBranch.Phoenix=>.29f+(.55f+1.18f*Pow(1-u,.666f))*(.22f+.78f*Lobe(u,6)),
                    AspectBranch.Caldera=>.3f+.75f*Facet(u,.314f,.311f)+.55f*Facet(u,.77f,.174f)+.21f*tooth-.32f*Peak(u,.31f,.073f),
                    AspectBranch.Glacier=>.35f+.86f*Facet(u,.427f,.43f)+.87f*Tooth(u,.6f,.15f)+.46f*Tooth(u,.172f,.11f)+.14f*tooth,
                    AspectBranch.Snowfall=>.162f+(.53f+.44f*s)*(.72f+.28f*Lobe(u,6))+.22f*Peak(u,.782f,.12f),
                    AspectBranch.Orchard=>.21f+(.54f+1.237f*Peak(u,.46f,.244f))*(.15f+.85f*Lobe(u,5)),
                    AspectBranch.Briar=>.19f+(.49f+1.19f*u)*Pow(Abs(Sin(u*5*PI)),3),
                    AspectBranch.Tempest=>.28f+.39f*Peak(u,.63f,.31f)+.258f*Peak(u,.17f,.193f)+.36f*Lobe(u,4),
                    AspectBranch.Lightning=>.212f+1.74f*Tooth(u,.147f,.128f)+1.18f*Tooth(u,.441f,.174f)+.83f*Tooth(u,.864f,.235f),
                    AspectBranch.Aurora=>.23f+.77f*s+.663f*Peak(u,.227f,.13f)+.17f*Sin(PI*5*u),
                    AspectBranch.Eclipse=>.17f+1.52f*Peak(u,.234f,.112f)+1.26f*Peak(u,.681f,.099f)+.67f*Peak(u,.91f,.041f),
                    AspectBranch.Daybreak=>.21f+(.43f+1.14f*u)*(.49f+.51f*Abs(Cos(PI*9*u))),
                    AspectBranch.Starfall=>.286f+(1.61f*Pow(1-u,2)+.21f)*(.54f+.46f*Abs(Cos(PI*11*u))),
                    _=>h
                };
                float b=a.At(t),y=t*Lerp(h,edge,b);
                float z=a.Family switch {
                    Aspect.Fire=>.349f*y+.107f*Sin(6.27f*y),
                    Aspect.Frost=>.076f*y,
                    Aspect.Bloom=>.228f*y*y-.16f*Sin(PI*y),
                    Aspect.Storm=>.463f*y+.11f*Sin(PI*3*y),
                    Aspect.Moon=>.53f*y*y-.26f*y,
                    _=>.168f*y
                };
                float rake=a.Path switch {
                    AspectBranch.Phoenix=>.52f*y*y,
                    AspectBranch.Caldera=>.12f*y,
                    AspectBranch.Glacier=>.31f*y,
                    AspectBranch.Snowfall=>.47f*y*y,
                    AspectBranch.Orchard=>.14f*y,
                    AspectBranch.Briar=>.25f*y-.397f*y*y,
                    AspectBranch.Tempest=>.62f*y+.157f*Sin(5.72f*y),
                    AspectBranch.Lightning=>.38f*y+.238f*PingPong(y*3,1),
                    AspectBranch.Aurora=>.581f*y,
                    AspectBranch.Eclipse=>.45f*y-.17f*Sin(6*y),
                    AspectBranch.Daybreak=>-.236f*y,
                    AspectBranch.Starfall=>.89f*y,
                    _=>z
                };
                float x=a.Family switch {
                    Aspect.Frost=>.093f*tooth,
                    Aspect.Bloom=>.256f*Sin(3*PI*u),
                    Aspect.Storm=>.18f*Sin(6*y-4*PI*u),
                    Aspect.Moon=>.115f*Sin(13*u-2*y),
                    Aspect.Fire=>.155f*Sin(7*y-6*PI*u),
                    _=>.104f*Sin(8*PI*u)
                };
                float fold=a.Path switch {
                    AspectBranch.Phoenix=>.221f*Sin(PI*u*6),
                    AspectBranch.Caldera=>.13f*(flute-.42f),
                    AspectBranch.Glacier=>.24f*(PingPong(u*7,1)-.5f),
                    AspectBranch.Snowfall=>.144f*Sin(6*PI*u),
                    AspectBranch.Orchard=>.357f*Sin(5*PI*u),
                    AspectBranch.Briar=>.216f*Sin(y*3+15*u),
                    AspectBranch.Tempest=>.155f*Cos(11*u-4*y),
                    AspectBranch.Lightning=>.127f*Sin(11*u),
                    AspectBranch.Aurora=>.27f*Sin(6*y-13*u),
                    AspectBranch.Eclipse=>.297f*Cos(PI*u*3+3*y),
                    AspectBranch.Daybreak=>.13f*Cos(9*PI*u),
                    AspectBranch.Starfall=>.147f*Sin(11*PI*u),
                    _=>x
                };
                return new Vector3(t*arch*Lerp(x,fold,b),y,Lerp(z,rake,b));
            }

            // A veil is free to stream behind its socket. The longer anterior
            // rays pull the short anal and dorsal lobes into the same current.
            public static Vector3 Veil(SurfaceArt a,float u,float t,float sign)
            {
                float front=Pow(1-u,2.28f);
                float h=a.Family switch {
                    Aspect.Fire=>.19f+.92f*front+.39f*Peak(u,.367f,.107f)+.194f*Peak(u,.749f,.127f),
                    Aspect.Frost=>.17f+1.006f*Tooth(u,.139f,.374f)+.441f*Tooth(u,.654f,.288f),
                    Aspect.Bloom=>.175f+(.41f+.544f*front)*Lobe(u,3),
                    Aspect.Storm=>.18f+.606f*Peak(u,.134f,.44f)+.262f*Peak(u,.797f,.114f)+.138f*Sin(5*PI*u),
                    Aspect.Moon=>.188f+1.104f*Pow(1-u,3.39f)+.28f*Peak(u,.959f,.188f),
                    _=>.239f+(.46f+.52f*front)*(.37f+.63f*Abs(Cos(PI*6*u)))
                };
                float edge=a.Path switch {
                    AspectBranch.Phoenix=>.193f+(.45f+.857f*front)*(.31f+.69f*Abs(Cos(PI*4*u))),
                    AspectBranch.Caldera=>.16f+.676f*Facet(u,.204f,.285f)+.41f*Facet(u,.745f,.267f)+.086f*PingPong(11*u,1),
                    AspectBranch.Glacier=>.19f+.814f*Facet(u,.439f,.41f)+.367f*Tooth(u,.145f,.145f),
                    AspectBranch.Snowfall=>.159f+(.26f+.668f*front)*(.69f+.31f*Lobe(u,7)),
                    AspectBranch.Orchard=>.165f+(.382f+.813f*Peak(u,.278f,.233f))*Lobe(u,4),
                    AspectBranch.Briar=>.19f+.41f*Tooth(u,.08f,.08f)+.77f*Tooth(u,.422f,.179f)+1.02f*Tooth(u,.86f,.157f),
                    AspectBranch.Tempest=>.148f+.427f*Peak(u,.377f,.374f)+.184f*Lobe(u,4),
                    AspectBranch.Lightning=>.15f+1.235f*Tooth(u,.05f,.178f)+.821f*Tooth(u,.402f,.14f)+.571f*Tooth(u,.773f,.129f),
                    AspectBranch.Aurora=>.194f+.618f*(1-u)+.226f*Sin(PI*3.48f*u),
                    AspectBranch.Eclipse=>.129f+.766f*Peak(u,.086f,.104f)+.828f*Peak(u,.614f,.087f),
                    AspectBranch.Daybreak=>.276f+(.41f+.58f*(1-u))*(.42f+.58f*Abs(Cos(7*PI*u))),
                    AspectBranch.Starfall=>.169f+1.24f*Pow(1-u,5.3f)+.229f*Abs(Cos(PI*6*u)),
                    _=>h
                };
                float b=a.At(t),y=t*Lerp(h,edge,b);
                float z=a.Family switch {
                    Aspect.Fire=>1.48f*y+.141f*Sin(6.28f*y),
                    Aspect.Frost=>.88f*y,
                    Aspect.Bloom=>.75f*y*y+.23f*y,
                    Aspect.Storm=>1.76f*y+.096f*Sin(9*y),
                    Aspect.Moon=>1.04f*y*y-.09f*y,
                    _=>1.153f*y
                };
                float rake=a.Path switch {
                    AspectBranch.Phoenix=>1.54f*y,
                    AspectBranch.Caldera=>.42f*y,
                    AspectBranch.Glacier=>.81f*y,
                    AspectBranch.Snowfall=>1.02f*y+.49f*y*y,
                    AspectBranch.Orchard=>.244f*y+.417f*y*y,
                    AspectBranch.Briar=>.63f*y-.866f*y*y,
                    AspectBranch.Tempest=>1.73f*y+.21f*Sin(6*y),
                    AspectBranch.Lightning=>.766f*y+.183f*PingPong(y*4,1),
                    AspectBranch.Aurora=>2.1f*y+.44f*y*y,
                    AspectBranch.Eclipse=>1.51f*y-.219f*Sin(6.28f*y),
                    AspectBranch.Daybreak=>.16f*y,
                    AspectBranch.Starfall=>1.424f*y,
                    _=>z
                };
                float x=a.Family switch {
                    Aspect.Moon=>.117f*Sin(8*u-4*y),
                    Aspect.Bloom=>.154f*Sin(PI*u*3),
                    Aspect.Frost=>.08f*(PingPong(7*u,1)-.5f),
                    Aspect.Storm=>.134f*Sin(7*u+6*y),
                    Aspect.Fire=>.089f*Sin(5*PI*u+7*y),
                    _=>.095f*Sin(6*PI*u)
                };
                float fold=a.Path switch {
                    AspectBranch.Phoenix=>.165f*Cos(PI*u*4),
                    AspectBranch.Caldera=>.12f*Sin(5*PI*u),
                    AspectBranch.Glacier=>.17f*(PingPong(5*u,1)-.5f),
                    AspectBranch.Snowfall=>.086f*Sin(7*PI*u),
                    AspectBranch.Orchard=>.227f*Sin(4*PI*u),
                    AspectBranch.Briar=>.182f*Sin(8*u-3*y),
                    AspectBranch.Tempest=>.213f*Cos(11*u-4*y),
                    AspectBranch.Lightning=>.123f*Sin(9*u),
                    AspectBranch.Aurora=>.184f*Sin(9*u+6*y),
                    AspectBranch.Eclipse=>.27f*Cos(PI*u*2+2*y),
                    AspectBranch.Daybreak=>.071f*Cos(7*PI*u),
                    AspectBranch.Starfall=>.158f*Sin(6*PI*u),
                    _=>x
                };
                return new Vector3(sign*t*Lerp(x,fold,b),y,Lerp(z,rake,b)+t*u*.312f);
            }
        }
    }
}
