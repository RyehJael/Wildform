using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    // The profile is derived, never saved. A change of host keeps the
    // same growth steps while selecting a different fitted construction.
    // Values are also used by SideSurface.hlsl.
    public enum FinProfile { None, Fan, PufferFan, DiscFan, Blade, Flipper, Paddle, Frill, Mantle, Veiled }

    public sealed partial class Genome
    {
        public FinProfile FittedFin(Trait part)=>part switch {
            Trait.Fins=>Has(Trait.PuffBody)?FinProfile.PufferFan:Has(Trait.DiscBody)?FinProfile.DiscFan:FinProfile.Fan,
            Trait.BladeFins when this[Branch.Rorqual]>0=>FinProfile.Flipper,
            Trait.BladeFins when this[Modifier.ShellProfile]==1 && !Equipped(Slot.Legs).HasValue=>FinProfile.Paddle,
            Trait.BladeFins=>FinProfile.Blade,
            Trait.GillFrills=>FinProfile.Frill,
            Trait.MantleFins=>FinProfile.Mantle,
            Trait.VeiledFins=>FinProfile.Veiled,
            _=>FinProfile.None
        };
    }

    public sealed partial class Creature
    {
        Vector4 FinStyle()
        {
            if(genes.Equipped(Slot.Fins) is not Trait part || Power(part)==0)return Vector4.zero;
            return new Vector4((int)genes.FittedFin(part),Power(part),
                genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank,1+(int)part);
        }

        // Local pitch, sweep and opening. The joint leads, the flexible
        // outer third follows. Use continuous time for slow body rhythms
        // and integer harmonics of the stroke for water-driven responses.
        Vector3 FinImpulse(Trait part,float lag)
        {
            float stroke=Tau*motion.fin-lag;
            float swell=age*1.29f-lag;
            float crest=Sin(stroke);
            float after=Sin(2*stroke-.57f);
            var basic=genes.AspectOf(part) switch {
                Aspect.Fire=>new Vector3(.64f*after,-.31f*crest,.41f+.74f*Sin(4.7f*age-lag)),
                Aspect.Frost=>new Vector3(.21f*Sin(swell),.26f*crest,-.32f*crest),
                Aspect.Bloom=>new Vector3(.42f*Cos(swell),-.49f*Sin(swell),.37f+.58f*Sin(swell)),
                Aspect.Storm=>new Vector3(.64f*after,.44f*crest,.89f*Cos(stroke-.3f)),
                Aspect.Moon=>new Vector3(.53f*Sin(.72f*swell),.61f*Cos(swell),.73f*Sin(swell)),
                _=>new Vector3(.34f*crest,-.21f*Cos(swell),.58f+.52f*crest)
            };
            float k=genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank;
            if(k==0)return basic;
            float breath=.5f+.5f*Sin(.87f*age-lag);
            float release=Pow(.5f+.5f*Sin(age*3.02f-lag),14);
            var target=genes.AspectBranchOf(part) switch {
                AspectBranch.Phoenix=>new Vector3(-.91f*crest,.74f*after,.54f+.9f*crest),
                AspectBranch.Caldera=>new Vector3(.17f*Cos(swell),.35f*breath,-.47f+.44f*release),
                AspectBranch.Glacier=>new Vector3(.13f*crest,-.19f*Sin(swell),-.54f*crest+.14f),
                AspectBranch.Snowfall=>new Vector3(.48f*after,.51f*Cos(swell),.47f*Sin(swell)-.4f),
                AspectBranch.Orchard=>new Vector3(.77f*breath,-.84f*breath,.13f+1.24f*breath),
                AspectBranch.Briar=>new Vector3(-.48f*crest,.62f*release,.41f-.69f*release),
                AspectBranch.Tempest=>new Vector3(Cos(stroke),Sin(stroke),.54f*after+.45f*crest),
                AspectBranch.Lightning=>new Vector3(.23f*after+release,-.77f*release,1.17f*release-.16f*crest),
                AspectBranch.Aurora=>new Vector3(.79f*Sin(swell),.74f*Cos(swell),.87f*Sin(swell-.63f)),
                AspectBranch.Eclipse=>new Vector3(-.37f*Cos(swell),1.07f*breath,-.33f-.68f*breath),
                AspectBranch.Daybreak=>new Vector3(.61f*crest,-.55f*Cos(swell),.63f+.59f*Cos(swell)),
                _=>new Vector3(-.37f*after,.83f-.37f*crest,-.31f+.67f*after)
            };
            return Vector3.Lerp(basic,target,k);
        }

        void PoseSideFins(float glide)
        {
            if(genes.Equipped(Slot.Fins) is not Trait part || Power(part)==0)return;
            var profile=genes.FittedFin(part);
            float effort=Max(walk,glide);
            // A long flipper banks very little. A respiratory fan can
            // pulse even while the animal is completely at rest.
            var amount=profile switch {
                FinProfile.PufferFan=>new Vector3(4.3f,3.6f,4.4f),
                FinProfile.DiscFan=>new Vector3(3.8f,3.1f,5.1f),
                FinProfile.Fan=>new Vector3(3.7f,4.8f,6),
                FinProfile.Blade=>new Vector3(2.3f,1.3f,2.6f),
                FinProfile.Flipper=>new Vector3(1.5f,1.1f,1.75f),
                FinProfile.Paddle=>new Vector3(2.2f,2.6f,3.8f),
                _=>new Vector3(5.6f,3.1f,4.3f)
            };
            float lag=profile switch {
                FinProfile.Frill=>1.43f,FinProfile.Flipper=>.55f,FinProfile.Paddle=>.89f,
                FinProfile.Blade=>.71f,FinProfile.DiscFan=>1.13f,FinProfile.PufferFan=>.76f,_=>1.21f
            };
            amount*=Power(part)*(.8f+.2f*effort)*(HasLegs?.52f:1);
            var root=Vector3.Scale(amount,FinImpulse(part,0));
            var end=Vector3.Scale(amount,FinImpulse(part,lag));
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                bones[FinRoots[i]].localRotation*=Quaternion.Euler(root.x,s*root.y,s*root.z);
                bones[FinTips[i]].localRotation*=Quaternion.Euler(end.x,s*end.y,s*end.z);
            }
        }
    }
}
