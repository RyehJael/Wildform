using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Every brush or feather has its own path and bone chain. The center
        // strand also carries the body loft, so use the same curve there and
        // in the surrounding fan. Distances here are in natural tail lengths.
        Vector3 TrainCenter(Trait kind,TailArt art,Vector3 seat,float length,float t,Vector3 natural)
            =>TrainLane(art,kind==Trait.SpiritTails,seat,length,t,natural,0,0,false);

        static float TrainGrowth(TailArt art,float t)
        {
            float strength=art.Strength;
            float spread=Ease(.66f-.97f*strength,1.07f-.88f*strength,t);
            return strength*(.69f+.31f*spread)*Ease(-.12f,.204f,t);
        }

        Vector3 TrainLane(TailArt art,bool brush,Vector3 seat,float length,float t,Vector3 natural,
            float side,float lane,bool covert)
        {
            // Outer display coverts grow between the longer eye feathers.
            // Their stalks move with the nearest guard's shorter set of joints.
            bool display=!brush && Has(Branch.EyeFan);
            float reach=covert?.674f:1;
            Vector3 arc=brush?SpiritArc(art,t,side,lane):
                display?EyeFanArc(art,t,side,lane,covert):
                PlumeArc(art,t,side,lane);
            if(display)
            {
                float gap=HasSlot(Slot.Sides)?1.046f:0;
                arc.z+=gap*t*(2-t)/length;
                // Tilt the second course toward the outer face.
                if(covert)arc.z+=.24f*t;
            }
            // The lower locks of a trailing train can droop only as far as
            // the raised dock allows. Turn surplus droop backwards.
            Vector3 target=seat+length*reach*arc;
            // The extra length of a hanging plume falls with the quill.
            // On a low frame the floor instead directs it into the wake.
            float train=!brush && !display && art.Path==AspectBranch.Snowfall?art.At(t):0;
            target.y-=.74f*train*tailExtension*t*(1-.21f*Abs(side));
            float drop=Max(0,seat.y-target.y);
            if(drop>0)
            {
                float clearance=Max(.09f,seat.y-.23f);
                float permitted=clearance*drop/(clearance+drop);
                if(train>0)permitted=Lerp(permitted,clearance*(1-Exp(-drop/clearance)),train);
                target.z+=.72f*(drop-permitted);
                target.y=seat.y-permitted;
            }
            target.z+=tailExtension*t*(covert?.756f:1-train*(.38f+.21f*Abs(side)));
            return Vector3.Lerp(natural,target,TrainGrowth(art,t));
        }

        // Sculpt a volume around the hips. In rear view each field has a
        // different rhythm of light and negative space. The aft sweep is
        // composed independently so that it also reads well in profile.
        static Vector3 SpiritArc(TailArt art,float t,float s,float lane)
        {
            float e=Abs(s),x=Sin(s*1.49f),a=Cos(s*1.49f);
            float pair=.5f+.5f*Cos(PI*lane);
            float curl=Sin(PI*t),bend=Sin(Tau*t),tip=t*t;
            float phase=lane*2.418f;
            float heat=Sin(t*8.76f+phase*.55f);
            float drift=Sin(5.05f*t+1.41f*s);
            float lift=.17f*Sin(7.13f*t+phase);
            float shard=.77f+.39f*pair;
            float flare=1.33f-.54f*e+.29f*pair;
            float halo=Sin(PI*e);
            Vector3 root=art.Family switch {
                // A bonfire alternates short and tall tongues which lean
                // inwards, with the broad part of each flame low in the brush.
                Aspect.Fire=>new Vector3(.88f*s*t+.28f*x*curl+.076f*t*heat,
                    flare*t+.093f*t*heat,.84f*t+.083f*bend+.15f*t*Cos(phase)),
                // Step the straight spear tips at two heights.
                Aspect.Frost=>new Vector3(1.46f*x*t*shard,
                    (.14f+1.26f*a)*t*shard,(1.02f-.41f*a+.44f*pair)*t),
                // Nest each leaf in the next. Their edges fold over a
                // suspended cluster, spreading broadly before closing again.
                Aspect.Bloom=>new Vector3(.69f*s*t+.42f*x*curl,
                    (.49f+.51f*a+.14f*pair)*t+.29f*curl,
                    (.83f+.26f*a)*t+.115f*t*Sin(phase)),
                // The central brush carries the dock. Keep it on the spine
                // and let the wind fan the outer pairs out in matching waves.
                Aspect.Storm=>new Vector3(s*(1.18f*t-.105f*bend),
                    t*(.57f+.39f*a+.11f*pair)+.13f*curl-.094f*e*bend,
                    t*(1.17f+.15f*a+.11f*pair)+.063f*e*bend),
                // Two upswept arms, with a deep notch above the middle tail.
                Aspect.Moon=>new Vector3(1.06f*s*t+.49f*x*curl-.23f*s*tip*tip,
                    t*(.52f+.92f*e)+.116f*t*Sin(phase)-.22f*e*curl,
                    t*(1.03f+.23f*a)+.21f*bend-.12f*pair*t),
                // Alternating rays spread out from the hip at a shallow rake.
                _=>new Vector3(1.58f*x*t*(.68f+.27f*pair),
                    t*(.21f+1.09f*a)*(.67f+.51f*pair),
                    t*(1.05f+.22f*pair-.34f*a*curl))
            };
            if(art.Path==AspectBranch.None)return root;
            float elbow=Asin(Sin(t*13+phase*.3f))*.637f;
            float hook=Ease(.67f,1,t);
            float wave=Sin(7*t-3.04f*s);
            var branch=art.Path switch {
                // Outer flames lift into two much taller pinions.
                AspectBranch.Phoenix=>new Vector3(1.46f*s*t-.21f*s*bend+.11f*tip*heat,
                    t*(.92f+.71f*e*e+.17f*pair)+.23f*bend,
                    t*(1.38f-.55f*e)+.26f*curl+.14f*tip*heat),
                AspectBranch.Caldera=>new Vector3(.98f*x*t+.11f*s*curl,
                    (.21f+.52f*a+.16f*pair)*t+.28f*curl,
                    t*(.79f+.18f*a+.19f*pair)+.059f*t*elbow),
                AspectBranch.Glacier=>new Vector3(1.25f*s*t*shard,
                    (.46f+1.06f*a)*t+.21f*pair*t,
                    (.63f+.44f*e+.41f*pair)*t-.14f*curl),
                AspectBranch.Snowfall=>new Vector3(1.28f*s*t+.17f*x*curl,
                    .59f*curl+.38f*t*a-.19f*e*t+.083f*t*pair,
                    t*(1.39f-.27f*e)+.11f*t*Sin(phase)),
                AspectBranch.Orchard=>new Vector3(1.13f*x*t+.18f*s*curl-.29f*s*hook,
                    (.19f+.59f*a+.46f*pair)*t+.39f*curl-.34f*e*hook,
                    (.99f+.31f*e-.29f*pair)*t+.125f*curl),
                AspectBranch.Briar=>new Vector3((1.01f*s+.15f*Sin(8*t+phase))*t+.21f*x*curl,
                    (.45f+.66f*a+.2f*pair)*t+.21f*curl+t*lift,
                    1.24f*t+.12f*t*Sin(9*t+phase)+.17f*e*t),
                // Twin breakers curl back in over a longer central wake.
                AspectBranch.Tempest=>new Vector3(s*(t*(1.25f+.47f*curl)-.43f*hook),
                    t*(.67f+.24f*e+.12f*pair)+e*(.18f*curl+.29f*hook),
                    t*(1.36f-.36f*e+.07f*pair)+.13f*bend),
                // Draw the fan out into trailing conductors. Stagger the
                // lengths and crests so the sparks separate in profile too.
                AspectBranch.Lightning=>new Vector3(
                    t*(.51f*s+.068f*Sin(7*t+1.31f*s))+.085f*x*curl,
                    t*(.18f+.13f*s+.075f*pair)+.081f*curl*Sin(9*t+1.18f*s)+.042f*t*drift,
                    t*(1.33f+.28f*pair-.09f*s)),
                AspectBranch.Aurora=>new Vector3(1.41f*s*t+.33f*t*wave,
                    t*(.91f+.47f*Sin(4*s+1.1f))+.29f*t*wave+.13f*curl,
                    t*(1.34f+.19f*halo+.14f*Cos(9*t+s*3))),
                AspectBranch.Eclipse=>new Vector3(1.54f*s*t+.28f*t*Sin(7*t+phase)-.53f*s*hook,
                    .62f*curl+.46f*t*a+.19f*t*Cos(8*t+phase)+.26f*hook,
                    (1.6f-.47f*e+.19f*pair)*t+.18f*t*Sin(7*t+phase)),
                AspectBranch.Daybreak=>new Vector3(1.29f*x*t+.071f*s*bend,
                    (.38f+.79f*a)*t+.28f*curl,
                    t*(.62f+.66f*e)+.21f*curl),
                // Starfall sends long slender brushes over a high arch.
                _=>new Vector3(1.31f*s*t-.27f*s*hook+.1f*t*Sin(phase),
                    .79f*curl+.46f*a*t-.26f*e*t+.18f*t*pair,
                    t*(1.17f+.64f*pair+.23f*halo))
            };
            return Vector3.Lerp(root,branch,art.At(t));
        }

        // The train reads from above as well as from the side. A quill's
        // position in the fan determines length, horizontal rake and camber.
        static Vector3 PlumeArc(TailArt art,float t,float s,float lane)
        {
            float e=Abs(s),curl=Sin(PI*t),wave=Sin(Tau*t),tip=t*t;
            float pair=.5f+.5f*Cos(PI*lane);
            float lean=Sin(8*t+2*s);
            float heat=Sin(t*10.83f-3.9f*lane);
            float hinge=Ease(.54f,1,t);
            float spike=.71f+.36f*pair;
            float central=1-Ease(0,.47f,e);
            float arm=Ease(.61f,1,e);
            float belt=Sin(e*PI);
            float split=Asin(Sin(14*t-1.41f*s))*.637f;
            var root=art.Family switch {
                Aspect.Fire=>new Vector3(.67f*s*t+.13f*t*heat,
                    t*(.12f+.52f*pair+.15f*heat)+.11f*wave,
                    t*(1+.52f*pair-.26f*e)),
                // A slim ice lance, with each shorter spike clear of its neighbour.
                Aspect.Frost=>new Vector3(.86f*s*t*spike,
                    t*(.28f-.18f*e+.13f*pair),
                    t*(1.41f-.76f*e+.26f*central)*spike),
                // A rounded box of leaves, short outside and longer within.
                Aspect.Bloom=>new Vector3(.69f*s*t+.19f*s*curl,
                    t*(.23f-.21f*e)+.28f*curl,
                    t*(1.04f-.36f*e*e)),
                // Longest vanes sit downwind of the short side.
                Aspect.Storm=>new Vector3(.57f*s*t-.33f*curl+.47f*tip,
                    t*(.2f-.26f*s)+.21f*t*lean,
                    t*(1.06f-.51f*s)),
                // Paired swept sickles surround a small floor of silver feathers.
                Aspect.Moon=>new Vector3(.94f*s*t+.13f*s*curl-.37f*s*hinge,
                    t*(.09f+.26f*arm)+.15f*wave,
                    t*(.59f+.97f*e*e)),
                _=>new Vector3(1.15f*s*t*spike,
                    t*(.27f+.19f*pair-.14f*e),
                    t*(1.24f-.84f*e*e)*spike)
            };
            if(art.Path==AspectBranch.None)return root;
            float crank=Max(0,t-.76f);
            var branch=art.Path switch {
                // The outer pair becomes a pair of long recurved fire trails.
                AspectBranch.Phoenix=>new Vector3(.81f*s*t+.094f*t*heat+.29f*s*crank,
                    t*(.37f+.24f*arm)+.22f*t*heat,
                    t*(.73f+.5f*belt+.94f*arm+.39f*central)),
                AspectBranch.Caldera=>new Vector3(.73f*s*t+.11f*s*curl,
                    t*(.21f-.18f*e)+.16f*curl,
                    t*(.73f+.21f*pair+.07f*split)),
                // Two tiers of broad, cut facets, swept forwards on the outer pair.
                AspectBranch.Glacier=>new Vector3(.92f*s*t+.18f*s*hinge,
                    t*(.32f+.16f*central-.21f*e),
                    t*(1.03f+.22f*pair-.41f*e)+.12f*s*s*curl),
                // The rigid frost lances soften into a trailing fan. The
                // short outer feathers peel away from the two long layers.
                AspectBranch.Snowfall=>new Vector3(s*(.36f*t+.115f*curl+.067f*wave),
                    t*(-1.42f+.71f*e-.16f*belt)+.1f*wave+.115f*t*Sin(9*t+3*e),
                    t*(.92f-.19f*e-.14f*belt+.18f*central)+.078f*wave+.12f*curl),
                // Alternate an upright cup of petals with a longer ring
                // folding over the lip. Their tips fall at different heights.
                AspectBranch.Orchard=>new Vector3(1.08f*s*t+.22f*s*curl-.34f*s*hinge,
                    .27f*curl+t*(.72f*pair-.13f*e)+.11f*tip*central-.23f*hinge*(1-pair),
                    t*(1.16f+.25f*belt-.32f*arm-.44f*pair)),
                AspectBranch.Briar=>new Vector3(.81f*s*t+.13f*t*Sin(11*t+lane*2.33f),
                    t*(.29f+.18f*lean+.13f*pair-.1f*e),
                    t*(1.02f+.38f*pair-.33f*e+.051f*split)),
                AspectBranch.Tempest=>new Vector3(.66f*s*t+.84f*t-(.26f+.21f*t)*wave,
                    t*(.34f-.37f*s)+.23f*t*Cos(6*t+.73f*lane),
                    t*(1.36f-.48f*s)-.08f*wave),
                AspectBranch.Lightning=>new Vector3(.92f*s*t+.21f*t*split,
                    t*(.22f+.18f*split+.12f*pair-.15f*e),
                    t*(.94f+.39f*central+.32f*pair-.22f*e)),
                AspectBranch.Aurora=>new Vector3(.67f*s*t+.25f*t*Sin(7.26f*t+1.69f*s),
                    .19f*t+.26f*t*Sin(7.81f*t-3.61f*s),
                    t*(1.46f+.29f*belt-.17f*e+.094f*Sin(lane*2.18f))),
                AspectBranch.Eclipse=>new Vector3(.88f*s*t+.18f*t*Sin(9*t+lane)-.19f*s*hinge,
                    .24f*curl-.21f*tip+.16f*t*Sin(10*t-2.3f*lane),
                    t*(.97f+.48f*pair+.32f*arm)-.29f*crank),
                AspectBranch.Daybreak=>new Vector3(1.04f*s*t+.11f*s*curl,
                    t*(.18f+.31f*tip-.22f*e)+.13f*curl,
                    t*(1.07f-.63f*e*e)),
                _=>new Vector3(.57f*s*t+.19f*s*curl,
                    .35f*curl-.28f*tip+.16f*t*pair,
                    t*(1.03f+.49f*pair+.42f*central-.24f*e))
            };
            return Vector3.Lerp(root,branch,art.At(t));
        }

        // Model the section of the lock along the whole curve. The old
        // cross-section remains under the paint until the wave reaches it.
        Vector2 TrainSection(TailArt art,bool brush,bool display,float t,float side,float phase,float width,Vector2 natural)
        {
            float bell=Clamp01(Sin(PI*t));
            float point=1-t;
            float split=Sin(12*t+phase);
            float cut=Abs(Sin(PI*t*4));
            float leaf=Pow(bell,.61f);
            float needle=Min(.26f+2.13f*t,1.29f*point);
            float outer=Abs(side);
            float heart=Sin(PI*t*t);
            float hook=Ease(.59f,.94f,t);
            float flame=leaf*(1.24f-.61f*t+.18f*split);
            float cloud=Pow(bell,.39f);
            float fir=1+.11f*Sin(PI*7*t);
            var envelope=art.Family switch {
                Aspect.Fire=>new Vector2(flame,.84f),
                Aspect.Frost=>new Vector2(needle,.89f),
                Aspect.Bloom=>new Vector2(1.54f*leaf*(.69f+.53f*t),.72f),
                Aspect.Storm=>new Vector2(leaf*(1+.14f*split),.7f),
                Aspect.Moon=>new Vector2(leaf*(.97f-.54f*t),.74f),
                _=>new Vector2(needle*(1+.24f*cut),.82f)
            };
            var target=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(flame*(1.13f-.26f*t),.71f),
                AspectBranch.Caldera=>new Vector2(1.24f*cloud*fir,1.11f),
                AspectBranch.Glacier=>new Vector2(Min(.5f+2.82f*t,Min(1.22f,3.1f*point)),1.03f),
                AspectBranch.Snowfall when !brush && !display=>new Vector2(
                    leaf*(.49f-.29f*t+.056f*split),.79f),
                AspectBranch.Snowfall=>new Vector2(cloud*(1.14f+.16f*t),1.07f),
                AspectBranch.Orchard=>new Vector2(cloud*(.83f+.97f*Max(0,heart)),.62f),
                AspectBranch.Briar=>new Vector2(.64f*leaf,.82f),
                AspectBranch.Tempest=>new Vector2(.91f*leaf*(1+.18f*split),.63f),
                // The charge swells the last two rings into a seed of
                // light. The tip is continuous with its own moving strand.
                AspectBranch.Lightning when brush=>new Vector2(
                    (.039f+.097f*point*point+.17f*Pow(point,9)+.098f*Ease(.925f,.977f,t))
                    *Ease(1,.978f,t),.91f),
                AspectBranch.Lightning=>new Vector2(.77f*needle,.74f),
                AspectBranch.Aurora=>new Vector2(leaf*(1+.28f*hook+.21f*split),.54f),
                AspectBranch.Eclipse=>new Vector2(leaf*(.82f-.5f*t),.76f),
                AspectBranch.Daybreak=>new Vector2(1.46f*cloud*(1-.16f*outer),.66f),
                _=>new Vector2(.72f*leaf*(1-.34f*t),.8f)
            };
            var section=Vector2.Lerp(envelope,target,art.At(t));
            float span=section.x*width;
            if(display)span=Max(span*EyeFanBarbs(art,t,side,phase),natural.x*.65f);
            float depth=span*section.y*(brush?1:.247f);
            return Vector2.Lerp(natural,new Vector2(span,depth),TrainGrowth(art,t));
        }

        // Angular accents are integrated along the articulated chains.
        // The brushes speak in opposing pairs. A feather train instead
        // responds like a surface, propagating pressure from side to side.
        void PoseTrain(float time,float travel,float offset,float u,ref float pitch,ref float wag,ref float roll)
        {
            bool brush=Has(Trait.SpiritTails);
            float k=tailArt.Strength;
            float change=tailArt.At(u);
            var response=Has(Branch.EyeFan)?EyeFanMotion(tailArt,time,u,offset):
                TrainMotion(brush,time,offset,u,change);
            // A stiff formation banks from the hip. Avoid transmitting
            // the normal animal wag all the way down every prismatic spike.
            float rigid=tailArt.Path switch {
                AspectBranch.Glacier=>1,AspectBranch.Caldera=>.83f,AspectBranch.Briar=>.57f,
                _=>0f
            };
            float resistance=Lerp(tailArt.Family==Aspect.Frost?.81f:.2f,rigid,change);
            wag*=1-resistance*k*(1-.72f*travel);
            pitch*=1-.71f*resistance*k*(1-travel);
            float weight=k*(.35f+.65f*u)*(1-.43f*travel);
            pitch+=response.x*weight*(brush?.64f:1);
            wag+=response.y*weight*(brush?1:.65f);
            roll+=response.z*weight;
        }

        Vector3 TrainMotion(bool brush,float time,float offset,float u,float change)
        {
            float s=offset,e=Abs(s);
            float delay=u*(brush?4.2f:5.3f);
            float gap=brush?e*4.71f:s*2.8f;
            float phase=time*(brush?1.41f:1.87f)-delay;
            float heat=Sin(time*5.1f-1.31f*delay+gap);
            float open=Sin(phase*.78f+.21f*gap);
            float drift=Sin(phase+gap);
            float gust=Sin(phase*1.94f+1.21f*s);
            float crest=Sin(time*1.77f-2.7f*u-3.91f*s);
            var parent=tailArt.Family switch {
                Aspect.Fire=>new Vector3(3.4f*heat,2.9f*Sin(4*time-delay+gap),2.1f*heat),
                Aspect.Frost=>new Vector3(.59f*open,.84f*s*open,.46f*drift),
                Aspect.Bloom=>new Vector3(-2.6f*open,4.13f*s*open,2.3f*s*drift),
                Aspect.Storm=>new Vector3(2.14f*crest,6.07f*gust,5.6f*Cos(phase*1.94f+s)),
                Aspect.Moon=>new Vector3(3.27f*drift,4.17f*s*Sin(phase*.81f),3.43f*open),
                _=>new Vector3(-1.92f*open,2.25f*s*open,3.55f*crest)
            };
            float catchTip=Pow(Max(0,Cos(.97f*time+gap-1.71f*u)),4)*Ease(.38f,1,u);
            float flash=Pow(Max(0,Cos(time*3.39f-u*1.64f+s)),8);
            float wave=Sin(time*3.5f-4.2f*u+2.13f*s);
            var specialized=tailArt.Path switch {
                AspectBranch.Phoenix=>new Vector3(-5.6f*wave,3.45f*s*heat,3.25f*gust),
                AspectBranch.Caldera=>new Vector3(-.98f*open,.79f*s*drift,.59f*open),
                AspectBranch.Glacier=>new Vector3(.26f*open,.42f*s*open,.19f*crest),
                AspectBranch.Snowfall=>new Vector3(2.9f*drift,2.1f*open,1.28f*crest),
                AspectBranch.Orchard=>new Vector3(-3.61f*open,5.52f*s*open,4.37f*s*Cos(phase*.78f)),
                AspectBranch.Briar=>new Vector3(-1.73f*crest,1.79f*s*drift,2.33f*gust),
                AspectBranch.Tempest=>new Vector3(5.21f*wave,6.87f*Cos(3.5f*time-4.2f*u+2.13f*s),7.4f*gust),
                AspectBranch.Lightning=>new Vector3(-4.51f*flash,7.81f*gust*flash,6.73f*s*flash),
                AspectBranch.Aurora=>new Vector3(5.99f*crest,4.27f*drift,7.19f*Sin(phase-3.47f*s)),
                AspectBranch.Eclipse=>new Vector3(4.66f*drift+13.7f*catchTip,
                    4.23f*open-11.9f*s*catchTip,5.94f*crest),
                AspectBranch.Daybreak=>new Vector3(-3.27f*open,3.51f*s*open,2.23f*drift),
                AspectBranch.Starfall=>new Vector3(3.64f*Sin(phase*1.38f+gap),2.33f*open,1.8f*drift),
                _=>parent
            };
            return Vector3.Lerp(parent,specialized,change);
        }
    }
}
