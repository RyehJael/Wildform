using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        readonly List<(int joint,float sway,float phase,float mirror)> crestLeaves=new();
        // Lift, torsion and opening each have their own phase. 'lag' measures
        // the distance from the first raised quill, rather than its bone index.
        static Vector3 CrestBeat(CrownArt a,float t,float lag,float lane,float u)
        {
            float phase=lag+u;
            float flick=Sin(5.21f*t-3.11f*phase)+.38f*Sin(8.11f*t+1.8f*lane-3.6f*u);
            float surge=Sin(2.63f*t-2.44f*phase);
            float drift=Sin(1.33f*t-2.96f*phase);
            float press=Pow(.5f+.5f*Sin(2.14f*t-phase),5);
            float spark=Pow(.5f+.5f*Sin(3.17f*t-1.33f*phase),9);
            float roll=Cos(1.91f*t-1.81f*phase);
            float bank=Cos(2.62f*t-2.76f*phase);
            float close=Pow(.5f+.5f*Sin(1.41f*t-1.23f*phase),4);
            var body=a.Family switch {
                Aspect.Fire=>new Vector3(-5*flick,3*surge,4*Sin(4.71f*t-3*phase)),
                Aspect.Frost=>new Vector3(-1.21f*press,.63f*roll,.92f*surge),
                Aspect.Bloom=>new Vector3(2.18f*drift,4.113f*roll,5.42f*Cos(1.33f*t-2.96f*phase)),
                Aspect.Storm=>new Vector3(6.11f*surge,8*bank,7.32f*Sin(3.1f*t-2.18f*phase)),
                Aspect.Moon=>new Vector3(2.74f*drift,3.28f*Sin(t-lag),-4.79f*close),
                _=>new Vector3(-3.07f*press,2.18f*bank,5.81f*press)
            };
            var path=a.Path switch {
                AspectBranch.Phoenix=>new Vector3(-8*press+2*flick,-5*bank,7*surge),
                AspectBranch.Caldera=>new Vector3(.86f*drift,.55f*surge,2.46f*press),
                AspectBranch.Glacier=>new Vector3(.43f*roll,1.16f*drift,-.88f*press),
                AspectBranch.Snowfall=>new Vector3(3.88f*drift,3.19f*roll,2.42f*Sin(1.64f*t-2.31f*phase)),
                AspectBranch.Orchard=>new Vector3(3.72f*roll,5.36f*drift,8.71f*close-2.15f),
                AspectBranch.Briar=>new Vector3(-1.71f*bank,2.52f*press,-5.77f*spark),
                AspectBranch.Tempest=>new Vector3(8.11f*surge,9.36f*bank,7.77f*Sin(2.63f*t-2.44f*phase+1)),
                AspectBranch.Lightning=>new Vector3(-3*flick*spark,6*bank*spark,10*spark-1.5f),
                AspectBranch.Aurora=>new Vector3(6.32f*Sin(1.59f*t-2.01f*phase),7.21f*roll,5.22f*drift),
                AspectBranch.Eclipse=>new Vector3(-8*close+3.41f*drift,6.37f*Sin(t-3.19f*phase),-8.61f*close+1.4f),
                AspectBranch.Daybreak=>new Vector3(-3.53f*close,1.74f*roll,6.88f*close),
                AspectBranch.Starfall=>new Vector3(5.67f*press,3.87f*bank,-4.87f*Sin(2.31f*t-2.96f*phase)),
                _=>body
            };
            return Vector3.Lerp(body,path,a.At(u))*a.Strength;
        }

        void PoseCrests(float time,float travel)
        {
            bool plume=Has(Trait.PlumeCrest),hatchet=Has(Branch.HatchetCrest);
            var art=crestArt;
            float t=time+.112f*travel*Sin(Tau*motion.wave);
            foreach(var (joint,end,lane,delay) in crestRays)
            {
                Vector3 Angles(float u)
                {
                    var beat=CrestBeat(art,t,delay,lane,u);
                    if(plume)
                    {
                        // Flowing plumes follow the slipstream. Mirror the
                        // display arcs; gusts are shared across the whole fan.
                        bool gust=art.Family==Aspect.Storm;
                        float spread=gust?1:lane;
                        float bank=art.Path==AspectBranch.Aurora?art.At(u)*beat.y*.36f:0;
                        return new Vector3(beat.x+3.56f*travel*art.Strength,beat.y,-beat.z*spread+bank);
                    }
                    float wind=travel*art.Strength*u;
                    if(hatchet)
                    {
                        // The solid chamber rocks first. The light rear
                        // prong follows it and springs back on the next beat.
                        return delay>0?
                            new Vector3(-.83f*beat.x-.42f*beat.z+wind,.67f*beat.y,.31f*beat.z):
                            new Vector3(.39f*beat.x+wind,.21f*beat.z,.28f*beat.y);
                    }
                    // Both sails tilt out from the nasal seam. The free
                    // rims flutter a little out of phase and fold in at speed.
                    if(lane!=0)
                        return new Vector3(.6f*beat.x+wind,-.4f*lane*beat.y,lane*(2*wind-.93f*beat.z));
                    // A single sickle flexes in its own plane under load.
                    return new Vector3(.68f*beat.z-.51f*beat.x+2*wind,.42f*beat.y,.31f*beat.x);
                }
                var q=Quaternion.Euler(Angles(.29f)*(plume?.78f:.61f));
                bones[joint].localRotation=plume?bones[joint].localRotation*q:q;
                bones[end].localRotation=Quaternion.Euler(Angles(.92f)*(plume?1.23f:1));
            }
            // Flex the free ends after the load-bearing crest has moved.
            // Their own weight and delay keep neighboring layers apart.
            foreach(var (joint,sway,phase,mirror) in crestLeaves)
            {
                float rate=art.Family switch {
                    Aspect.Fire=>5.8f, Aspect.Storm=>3.8f, Aspect.Frost=>1.09f,
                    Aspect.Moon=>1.31f, Aspect.Bloom=>1.67f, _=>2.07f
                };
                float cycle=t*rate+phase;
                float open=Sin(cycle)+.33f*Cos(phase+1.78f*t);
                float roll=Cos(.73f*cycle);
                float lift=Sin(cycle*.88f+.46f);
                var pulse=CrestBeat(art,t,.18f*phase,mirror,.84f);
                bones[joint].localRotation=Quaternion.Euler(sway*(.56f*pulse+
                    new Vector3(4*lift+3*travel,mirror*3*roll,-mirror*5*open)*art.Strength));
            }
        }
    }
}
