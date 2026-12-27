using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Upper and lower sensors can have unrelated paths and timing.
        // Their left and right chains must keep separate roots.
        sealed class SensorPair
        {
            public readonly int[][] chains=new int[2][];
            public readonly CrownArt art;
            public readonly bool ivory;
            public SensorPair(Genome g,Trait part)
            {
                art=new CrownArt(g,part);
                ivory=part==Trait.Tusks;
            }
        }
        SensorPair antennae,tusks;

        // The first segment shares its socket with the natural antenna.
        // Changes to Crown length, thickness and spread carry these same
        // pivots along with the fitted surface through ShapeRange.
        int[] SensorRig(SensorPair pair,int side,int antenna,Func<float,Vector3> stem)
        {
            var chain=pair.chains[side>0?1:0]=new int[6];
            chain[0]=head;
            string label=pair.ivory && Has(Trait.Feelers)?"Sensor tusk ":"Sensor ";
            for(int i=1;i<chain.Length;i++)
                chain[i]=i==1 && !pair.ivory?antenna:Joint(label+side+"."+i,stem((i-.73f)/5),chain[i-1]);
            return chain;
        }

        // The same impulses travel differently in enamel and living feelers.
        // A pressure pulse should throw a comb open but only gently flex a
        // cutting edge. Keep the oscillation continuous through speed changes.
        static Vector3 SensorMotion(CrownArt a,float time,float u,int s)
        {
            float t=time+.079f*s;
            float pulse(float phase)=>Pow(.5f+.5f*Sin(phase),6);
            float rush=3.61f*t-5.61f*u;
            float drift=1.36f*t-3.64f*u;
            float roll=2.42f*t-4.72f*u;
            float snap=pulse(3.31f*t-2.12f*u);
            float crest=pulse(2.58f*t-3.93f*u);
            var parent=a.Family switch {
                Aspect.Fire=>new Vector3(3*Sin(rush)+5*crest,2*Cos(rush),-3*Sin(rush)),
                Aspect.Frost=>new Vector3(.89f*Sin(drift),1.71f*Cos(t),2*Sin(t-u)),
                Aspect.Bloom=>new Vector3(2*Cos(drift),3*Sin(drift),-4*Cos(t*1.3f-2*u)),
                Aspect.Storm=>new Vector3(4*Sin(rush),6*Cos(rush),-3*Sin(4*t-7*u)),
                Aspect.Moon=>new Vector3(3*Sin(drift),-3*Cos(drift),2*Cos(drift)),
                _=>new Vector3(3*Sin(roll),1.54f*Cos(roll),-4*pulse(1.61f*t-2*u))
            };
            var path=a.Path switch {
                AspectBranch.Phoenix=>new Vector3(7*crest-2,3*Sin(rush),-5*crest),
                AspectBranch.Caldera=>new Vector3(-2*pulse(1.42f*t),1.6f*Sin(t),1.17f*Cos(2*t-u)),
                AspectBranch.Glacier=>new Vector3(.61f*Cos(t),.91f*Sin(.94f*t),1.8f*pulse(t-u)),
                AspectBranch.Snowfall=>new Vector3(-3*Sin(drift),1.42f*Sin(t-u),3*Cos(1.42f*t-5*u)),
                AspectBranch.Orchard=>new Vector3(-4*pulse(1.7f*t-2*u),2*Cos(drift),-4*Sin(drift)),
                AspectBranch.Briar=>new Vector3(3.21f*snap,-7*snap,1.96f*Sin(roll)),
                AspectBranch.Tempest=>new Vector3(5*Cos(roll),-6*Sin(roll),6*Cos(roll)),
                AspectBranch.Lightning=>new Vector3(6*snap,9*snap*Sin(14*t-5*u),-5*snap),
                AspectBranch.Aurora=>new Vector3(4*Sin(1.83f*t-6*u),5*Cos(1.83f*t-6*u),3*Sin(drift)),
                AspectBranch.Eclipse=>new Vector3(-4*pulse(t-2*u),-4*Sin(t-2*u),5*pulse(1.37f*t-3*u)),
                AspectBranch.Daybreak=>new Vector3(4*pulse(t-u),-2.24f*Cos(t),-4.86f*Sin(1.46f*t-u)),
                AspectBranch.Starfall=>new Vector3(-5*pulse(roll),4*Cos(roll),3*Sin(2.21f*t-4*u)),
                _=>parent
            };
            return Vector3.Lerp(parent,path,a.At(u));
        }

        void PoseSensors(SensorPair pair,float time,float travel)
        {
            var a=pair.art;
            bool ivory=pair.ivory;
            float fan=L(Branch.FanFeelers),club=L(Branch.ClubFeelers),lure=L(Branch.BeaconFeelers);
            float blade=L(Branch.BladeTusks),curl=L(Branch.CurledTusks);
            for(int k=0;k<2;k++)
            {
                int s=2*k-1;
                var rig=pair.chains[k];
                for(int i=1;i<rig.Length;i++)
                {
                    float u=i/(rig.Length-1f);
                    float lag=u*(ivory?.14f*curl:.12f*fan+.26f*lure+.16f*club);
                    var force=SensorMotion(a,time-lag,u,s);
                    if(ivory)
                    {
                        // Curl inward on a hook. Hold a blade stiff along
                        // its strong axis and let it ring across the flat.
                        force.x*=1-.74f*blade;
                        force.z+=curl*force.x;
                        force.y*=1+.43f*blade;
                        force*=.136f+.19f*u*u;
                    }
                    else
                    {
                        // The hanging lure lags behind during recovery.
                        // Clubs flick at the wrist, fans turn edge-on.
                        force.x+=lure*(u*2-1)*(3*Sin(3*time-5*u)+2*travel);
                        force.y+=fan*force.z;
                        force.z+=club*u*2.43f*Cos(time*2.81f-3*u);
                        force*=.59f+.42f*u;
                    }
                    float load=a.Strength*(1+.28f*travel);
                    var q=Quaternion.Euler(force.x*load,s*force.y*load,s*force.z*load);
                    var bone=bones[rig[i]];
                    bone.localRotation=i==1 && !ivory?bone.localRotation*q:q;
                }
                if(ivory || lures[k]==0)continue;
                var f=SensorMotion(a,time-.29f,1,s);
                bones[lures[k]].localRotation*=Quaternion.Euler(f.x*2.1f,s*f.y*1.46f,s*f.z*1.7f);
            }
        }

        static float SensorRipple(CrownArt a,float t)
        {
            float wave=a.Family switch {
                Aspect.Fire=>.074f*Sin(12*t),Aspect.Bloom=>.057f*Sin(7*t),
                Aspect.Storm=>.16f*Sin(11*t),_=>0
            };
            float path=a.Path switch {
                AspectBranch.Phoenix=>.098f*Sin(14*t),AspectBranch.Caldera=>.039f*Cos(21*t),
                AspectBranch.Orchard=>.084f*Cos(8*t),AspectBranch.Briar=>.069f*Sin(15*t),
                AspectBranch.Tempest=>.21f*Sin(9*t),AspectBranch.Lightning=>.21f*Asin(Sin(15*t)),
                AspectBranch.Aurora=>.195f*Sin(9*t),AspectBranch.Eclipse=>.071f*Sin(11*t),
                AspectBranch.Starfall=>-.069f*Cos(7*t),_=>wave
            };
            return Lerp(wave,path,a.At(t))*t;
        }

        // Each branch describes a growing edge from base to tip. First two
        // values set spread and rake. The others bend the midrib and lip.
        static Vector4 SensorBarb(CrownArt a,float u)
        {
            float bow=Sin(PI*u);
            float alternation=Cos(u*PI*4);
            var stem=a.Family switch {
                Aspect.Fire=>new Vector4(.57f+.27f*bow,.54f,.19f,.92f*u),
                Aspect.Frost=>new Vector4(.81f-.24f*u,.46f,.02f,.11f),
                Aspect.Bloom=>new Vector4(.72f+.32f*bow,.19f,.37f,-.14f),
                Aspect.Storm=>new Vector4(.64f,.69f,.51f*alternation,.32f),
                Aspect.Moon=>new Vector4(.86f,.73f,-.64f,.83f),
                _=>new Vector4(.85f+.28f*bow,.87f*u-.31f,.09f,.46f)
            };
            var path=a.Path switch {
                AspectBranch.Phoenix=>new Vector4(.42f+.52f*bow,.92f,-.16f,1.41f),
                AspectBranch.Caldera=>new Vector4(.42f+.16f*alternation,-.21f,.16f,.06f),
                AspectBranch.Glacier=>new Vector4(.61f+.43f*u,.93f,.03f,.26f),
                AspectBranch.Snowfall=>new Vector4(.73f,.22f,.24f,-.57f*u),
                AspectBranch.Orchard=>new Vector4(.59f+.31f*bow,.36f,.36f,.52f),
                AspectBranch.Briar=>new Vector4(.94f-.29f*u,-.71f,.17f,.08f),
                AspectBranch.Tempest=>new Vector4(.56f+.29f*bow,.86f,.67f,-.72f),
                AspectBranch.Lightning=>new Vector4(.87f+.29f*alternation,.98f,-.14f,.21f),
                AspectBranch.Aurora=>new Vector4(.53f,1.06f,.34f*alternation,-.37f),
                AspectBranch.Eclipse=>new Vector4(.64f-.29f*u,.74f,-.62f,.32f),
                AspectBranch.Daybreak=>new Vector4(.91f+.37f*bow,.63f*u,.22f,.58f),
                AspectBranch.Starfall=>new Vector4(.41f+.29f*u,1.23f,-.17f,-1.04f),
                _=>stem
            };
            return Vector4.Lerp(stem,path,a.At(.28f+.62f*u));
        }

        static float SensorTaper(CrownArt a,float t)
        {
            float q=1-t;
            float lobe=Sin(t*PI);
            float natural=a.Family switch {
                Aspect.Fire=>.81f*Pow(q,.73f),Aspect.Frost=>Min(1,q*1.61f),
                Aspect.Bloom=>Sqrt(q)*(.53f+1.29f*lobe),Aspect.Storm=>.63f*Pow(q,.59f),
                Aspect.Moon=>.74f*q,_=>Min(1,q*2.17f)*(.91f+.34f*lobe)
            };
            float path=a.Path switch {
                AspectBranch.Caldera=>1.13f*Min(1,q*4),
                AspectBranch.Glacier=>Min(1,q*2.7f),
                AspectBranch.Snowfall=>1.44f*Sqrt(1-t*t),
                AspectBranch.Orchard=>Sqrt(1-t*t)*(.43f+1.62f*lobe),
                AspectBranch.Briar=>.89f*Pow(q,1.48f),
                AspectBranch.Lightning=>.56f*q,
                AspectBranch.Eclipse=>.74f*q,
                AspectBranch.Daybreak=>(1+.66f*lobe)*Sqrt(q),
                AspectBranch.Starfall=>.67f*Pow(q,.81f),
                _=>natural
            };
            return Lerp(natural,path,a.At(t));
        }
    }
}
