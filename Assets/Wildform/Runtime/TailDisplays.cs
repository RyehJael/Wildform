using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Design the raised display in its own plane. Keep the short second row
        // legible behind the longer feathers, even where the outer eyes hook in.
        static Vector3 EyeFanArc(TailArt art,float t,float s,float lane,bool covert)
        {
            float e=Abs(s),b=Sin(PI*t),rim=t*t,peak=1-e;
            float spoke=covert?.5f:.5f+.5f*Cos(PI*lane);
            float shoulder=Sin(PI*e),fold=Ease(.59f,1,t);
            float tongue=Sin(8*t+2*e),cut=Asin(Sin(10*t))*.63662f;
            float fin=Sin(1.46f*s),crown=Cos(1.46f*s);
            // x,y form the outline. The third component cups the quills
            // forward or back and keeps overlapping rows at different depths.
            Vector3 face=art.Family switch {
                Aspect.Fire=>new Vector3(s*(.98f+.19f*Sin(6*t))+.09f*rim,
                    .29f+.92f*(1-e*e)+.21f*spoke+.12f*tongue,.42f+.16f*e+.13f*tongue),
                Aspect.Frost=>new Vector3(s*(.91f-.21f*b),
                    .49f+.29f*crown+.52f*spoke,.31f+.28f*e-.11f*spoke),
                Aspect.Bloom=>new Vector3(fin*(.83f+.22f*b+.23f*fold),
                    .23f+.58f*crown+.46f*shoulder,.37f+.42f*b+.21f*spoke),
                Aspect.Storm=>new Vector3(1.03f*s+.48f*rim-.26f*b,
                    .89f+.43f*s-.41f*e*e+.17f*Sin(7*s+4*t),.68f-.31f*s+.24f*Sin(5*t)),
                Aspect.Moon=>new Vector3(s*(1.18f+.24f*b-.45f*fold),
                    .48f+.83f*e*e+.11f*spoke,.58f-.27f*e+.18f*Cos(5*t+3*e)),
                _=>new Vector3(1.21f*fin,.09f+1.17f*crown,.37f+.19f*spoke+.16f*rim)
            };
            float change=art.At(t);
            if(change==0)return face*t;
            Vector3 next=art.Path switch {
                // Double crest over an open throat, vs. a low rim of flared basalt.
                AspectBranch.Phoenix=>new Vector3(s*(1.18f-.51f*b)+.16f*fin*Sin(7*t),
                    .28f+1.21f*shoulder+.27f*peak+.12f*spoke,.65f-.32f*shoulder+.21f*tongue),
                AspectBranch.Caldera=>new Vector3(s*(.8f+.46f*fold),
                    .37f+.36f*e+.13f*spoke,.54f+.33f*e-.24f*spoke),
                AspectBranch.Glacier=>new Vector3(.82f*s,
                    .25f+1.21f*peak+.23f*spoke,.26f+.4f*e+.22f*(1-spoke)),
                AspectBranch.Snowfall=>new Vector3(fin*(1.01f+.16f*b),
                    .64f+.52f*crown-.59f*rim+.17f*spoke,.37f+.8f*rim+.21f*e),
                AspectBranch.Orchard=>new Vector3(fin*(1.14f+.14f*b-.18f*fold),
                    .32f+.54f*crown+.39f*spoke+.13f*b,.44f+.36f*(1-spoke)-.16f*b),
                AspectBranch.Briar=>new Vector3(s*(1.13f-.22f*cut),
                    .22f+.44f*peak+.64f*spoke+.16f*s*cut,.53f+.18f*cut+.13f*e),
                // Roll the fin into a single breaking wave. Lightning opens
                // the two halves in opposite directions at each elbow.
                AspectBranch.Tempest=>new Vector3(1.06f*s+.65f*b-.66f*fold,
                    .69f+.57f*s+.33f*b+.17f*spoke,.76f-.39f*s+.32f*fold),
                AspectBranch.Lightning=>new Vector3(s*(.97f+.24f*cut),
                    .23f+.93f*crown+.32f*spoke,.48f-.18f*cut+.15f*e),
                AspectBranch.Aurora=>new Vector3(1.21f*s+.24f*Sin(6*t+3*s),
                    .92f+.36f*Sin(4*s+3*t)-.27f*e,.69f+.37f*Cos(4*s+3*t)),
                AspectBranch.Eclipse=>new Vector3(fin*(1.09f+.21f*b-.25f*fold),
                    .44f+1.03f*crown-.77f*rim+.21f*spoke,.42f+.57f*b+.37f*rim),
                AspectBranch.Daybreak=>new Vector3(s*(1.24f+.16f*b),
                    .19f+.91f*(1-s*s)+.31f*spoke,.24f+.42f*e+.24f*rim),
                _=>new Vector3(s*(.78f+.22f*b),
                    .57f+.38f*crown-.47f*rim*spoke,.48f+rim*(1.17f*spoke+.42f*peak))
            };
            return Vector3.Lerp(face,next,change)*t;
        }

        // Flame trains have a long trailing spine. Each pair can split,
        // braid, or flare away from it, still running from the same dock.
        static Vector3 FlameTrainArc(TailArt art,float t,float s,float lane)
        {
            float e=Abs(s),b=Sin(PI*t),rim=t*t,peak=1-e;
            float longPair=.5f+.5f*Cos(PI*lane),lobe=Sin(PI*e);
            float wind=Sin(7*t-3*e),flick=Cos(7*t-3*e);
            float blade=Asin(Sin(12*t))*.63662f;
            float hook=Ease(.61f,1,t);
            Vector3 core=art.Family switch {
                Aspect.Fire=>new Vector3(s*(.63f+.19f*wind),
                    .14f+.62f*rim*peak+.13f*flick+.12f*longPair,1.46f-.57f*e+.08f*wind),
                Aspect.Frost=>new Vector3(s*(.87f-.19f*b),
                    .45f-.53f*e+.19f*longPair,1.38f-.72f*e+.27f*longPair),
                Aspect.Bloom=>new Vector3(s*(1.19f-.56f*hook),
                    .12f+.41f*longPair+.25f*b-.35f*rim,1.02f-.52f*e+.42f*lobe),
                Aspect.Storm=>new Vector3(.47f*s+.52f*wind,
                    .19f+.39f*flick+.29f*s,1.39f-.32f*e+.21f*s),
                Aspect.Moon=>new Vector3(s*(.56f+.39f*b),
                    .48f*Sin(5*t+3*e)+.14f,1.09f+.69f*e),
                _=>new Vector3(1.15f*s,.18f+.24f*b+.16f*rim,1.41f-.94f*e*e+.16f*longPair)
            };
            float change=art.At(t);
            if(change==0)return core*t;
            Vector3 path=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(s*(.98f+.16f*wind),
                    .13f+rim*(.42f+.76f*lobe)-.11f*wind,1.19f+.28f*peak-.49f*lobe*hook),
                AspectBranch.Caldera=>new Vector3(s*(.59f+.21f*hook),
                    .19f+.18f*b-.39f*rim+.14f*longPair,.72f+.24f*longPair+.11f*peak),
                AspectBranch.Glacier=>new Vector3(s*(.34f+.08f*rim),
                    .24f+.11f*longPair+.34f*peak,1.85f-.97f*e),
                AspectBranch.Snowfall=>new Vector3(s*(.68f+.31f*b),
                    .49f*b-.4f*rim+.27f*longPair,.81f+.33f*longPair+.28f*lobe),
                AspectBranch.Orchard=>new Vector3(s*(.89f-.34f*b+.21f*hook),
                    .41f+.53f*longPair*rim+.34f*b-.48f*e,.87f+.39f*lobe+.08f*wind),
                AspectBranch.Briar=>new Vector3(s*(.92f+.25f*blade-.48f*hook),
                    .07f+.18f*blade+.39f*longPair,.73f+.59f*longPair+.36f*peak-.25f*hook),
                // Teeth spiralling around the train's axis leave a clear
                // current through the middle. Keep the spine as its axis.
                AspectBranch.Tempest=>new Vector3(.76f*s*Cos(5*t)+.16f*wind,
                    .29f+.77f*s*Sin(5*t),1.62f-.47f*e),
                AspectBranch.Lightning=>new Vector3(s*(.81f+.23f*blade),
                    .09f+.15f*blade+.24f*longPair,1.13f+.62f*peak-.29f*longPair*e),
                AspectBranch.Aurora=>new Vector3(.69f*s+.43f*Sin(6*t+1.3f*s),
                    .31f+.38f*Sin(6.3f*t-2.5f*s),1.77f-.47f*s+.18f*lobe),
                AspectBranch.Eclipse=>new Vector3(s*(.89f+.18f*wind-.35f*hook),
                    .49f*b-.41f*rim+.23f*flick,1.31f+.33f*longPair-.58f*hook-.31f*e),
                AspectBranch.Daybreak=>new Vector3(s*(1.18f-.26f*b),
                    .22f+.69f*rim-.44f*e,.66f+.34f*peak+.16f*b),
                _=>new Vector3(s*(.43f+.17f*b),.51f*b-.32f*rim+.21f*longPair,
                    1.17f+.83f*longPair+.34f*peak-.37f*e)
            };
            return Vector3.Lerp(core,path,change)*t;
        }

        static float TrainBarbs(TailArt art,bool eye,float t,float s,float phase)
        {
            float rim=Ease(.56f,.72f,t)*(1-Ease(.82f,.97f,t));
            float tip=Ease(.38f,.9f,t);
            float pulse=Sin(21*t+phase);
            float scale=eye?.74f+1.21f*rim:1.36f-.39f*tip;
            float accent=art.Family switch {
                Aspect.Fire=>1+.22f*pulse,
                Aspect.Frost=>eye?1.04f+.93f*tip:.94f+.68f*tip,
                Aspect.Bloom=>eye?.77f+.11f*rim:.86f+.29f*rim,
                Aspect.Storm=>1.11f-.38f*tip,
                Aspect.Moon=>.89f+.61f*rim,
                _=>1.21f-.31f*Abs(s)
            };
            float next=art.Path switch {
                AspectBranch.Phoenix=>(eye?.89f:1.07f+.94f*tip)+.39f*rim+.17f*pulse,
                AspectBranch.Caldera=>1.22f+.19f*Abs(pulse),
                AspectBranch.Glacier=>.74f+.38f*tip,
                AspectBranch.Snowfall=>.87f+.56f*tip,
                AspectBranch.Orchard=>.69f+.4f*tip,
                AspectBranch.Briar=>1.21f+.89f*Pow(Max(0,pulse),4),
                AspectBranch.Tempest=>1.52f-.68f*tip,
                AspectBranch.Lightning=>(eye?.96f:1.16f+1.54f*tip)+.43f*Abs(pulse),
                AspectBranch.Aurora=>1.17f+.16f*Sin(9*t+phase),
                AspectBranch.Eclipse=>1.44f-.57f*tip,
                AspectBranch.Daybreak=>.74f+.48f*rim,
                _=>1.09f+.93f*rim
            };
            return scale*Lerp(accent,next,art.At(t));
        }

        // The eyes move in ordered rows. Pitch tips them towards the viewer,
        // roll opens the fan and a touch of yaw shivers the barbs.
        Vector3 EyeFanMotion(TailArt art,float time,float u,float s)
        {
            float e=Abs(s);
            float row=Cos(PI*s*(3+genes[Branch.EyeFan]));
            float crest=Sin(time*1.82f-1.48f*u-1.73f*e);
            float gust=Sin(time*3.27f-2.1f*u+3.14f*s);
            float quiver=Sin(time*9.31f-4.3f*u-4.5f*e);
            float flare=Pow(Max(0,Cos(time*3.26f-u-2.74f*e)),6);
            float coax=Pow(Max(0,Cos(time*1.19f-.87f*u-1.86f*e)),3);
            float wind=Cos(time*2.83f-u+2.79f*s);
            float sway=Sin(time*1.37f-2.9f*u);
            Vector3 lift=art.Family switch {
                Aspect.Fire=>new Vector3(3*quiver,2.3f*gust,-3*s*flare),
                Aspect.Frost=>new Vector3(.76f*row*crest,.3f*wind,-.56f*s*crest),
                Aspect.Bloom=>new Vector3(-3*coax,1.6f*crest,-2.9f*s*sway),
                Aspect.Storm=>new Vector3(3*wind,5*gust,4.1f*wind),
                Aspect.Moon=>new Vector3(2*sway,3*crest,3*s*crest),
                _=>new Vector3(-2.4f*crest,1.63f*quiver,-1.74f*s*sway)
            };
            Vector3 next=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-4*flare,3*quiver,-4.2f*s*crest),
                AspectBranch.Caldera=>new Vector3(1.3f*coax,.56f*row*crest,-.38f*s*coax),
                AspectBranch.Glacier=>new Vector3(.4f*sway,.27f*crest,.19f*wind),
                AspectBranch.Snowfall=>new Vector3(2.3f*crest,2*wind,1.9f*sway),
                AspectBranch.Orchard=>new Vector3(3*row*crest,2*gust,-3.4f*s*coax),
                AspectBranch.Briar=>new Vector3(-1.7f*row*wind,1.8f*crest,2*s*coax),
                AspectBranch.Tempest=>new Vector3(4.3f*gust,5*wind,4.6f*gust),
                AspectBranch.Lightning=>new Vector3(-4*flare,7*quiver*flare,-4*s*flare),
                AspectBranch.Aurora=>new Vector3(4*Sin(time*1.91f-u*2.8f+4*s),3*sway,2*crest),
                AspectBranch.Eclipse=>new Vector3(7*coax+2*sway,2*crest,4*s*coax),
                AspectBranch.Daybreak=>new Vector3(-3.3f*crest,.91f*wind,-3.8f*s*sway),
                _=>new Vector3(3.4f*Sin(2.78f*time-4*u-4*e),2.1f*row*crest,-1.7f*s*crest)
            };
            return Vector3.Lerp(lift,next,art.At(u));
        }

        static Vector3 FlameTrainMotion(TailArt art,float time,float u,float s)
        {
            float e=Abs(s),lag=u*5.6f;
            float flare=Sin(5.7f*time-lag*1.4f-4*e);
            float unfold=Sin(1.62f*time-lag*.61f-2*e);
            float drift=Sin(1.94f*time-lag+3*s);
            float gust=Sin(3.9f*time-lag+3*s);
            float eddy=Cos(3.9f*time-lag+3*s);
            float fold=Pow(Max(0,Cos(1.14f*time-lag*.46f-1.7f*e)),4);
            float spark=Pow(Max(0,Cos(4.27f*time-u*1.8f-1.32f*e)),11);
            // Components represent nod, lateral sweep and radial opening.
            Vector3 motion=art.Family switch {
                Aspect.Fire=>new Vector3(4*flare,2*gust,3*s*flare),
                Aspect.Frost=>new Vector3(.67f*unfold,.34f*drift,.79f*s*unfold),
                Aspect.Bloom=>new Vector3(-2*unfold,1.49f*drift,5*s*unfold),
                Aspect.Storm=>new Vector3(3*eddy,6*gust,4*eddy),
                Aspect.Moon=>new Vector3(3*drift,3*unfold,4*s*drift),
                _=>new Vector3(-2*unfold,2*drift,2.47f*s*Sin(time*2-lag))
            };
            Vector3 branch=art.Path switch {
                AspectBranch.Phoenix=>new Vector3(-7*fold+2*flare,4*gust,5*s*unfold),
                AspectBranch.Caldera=>new Vector3(1.47f*fold,.3f*drift,.83f*s*fold),
                AspectBranch.Glacier=>new Vector3(.41f*unfold,.22f*unfold,.15f*drift),
                AspectBranch.Snowfall=>new Vector3(2*drift,3*unfold,2*drift),
                AspectBranch.Orchard=>new Vector3(-4*fold,2*drift,7*s*fold),
                AspectBranch.Briar=>new Vector3(-1.7f*gust,.83f*drift,-3*s*fold),
                AspectBranch.Tempest=>new Vector3(5*gust,6*eddy,6*gust),
                AspectBranch.Lightning=>new Vector3(-7*spark,5*spark*flare,8*s*spark),
                AspectBranch.Aurora=>new Vector3(5*drift,5*Cos(1.94f*time-lag+3*s),4*unfold),
                AspectBranch.Eclipse=>new Vector3(9*fold+3*drift,3*unfold,-9*s*fold),
                AspectBranch.Daybreak=>new Vector3(-4*unfold,.93f*drift,5*s*Sin(time*1.3f-lag*.3f)),
                _=>new Vector3(5*Sin(2.8f*time-lag*1.47f-5*e),2*drift,1.7f*s*unfold)
            };
            Vector3 v=Vector3.Lerp(motion,branch,art.At(u));
            return new Vector3(v.x,v.z+.61f*v.y,v.y);
        }
    }
}
