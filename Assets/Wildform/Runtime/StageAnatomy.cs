using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Most of the circumference of a ring shares these four measurements.
        // Sample once per station so the flank, back and sockets all agree.
        float shoulderVolume,backLine,bellyTuck,flankRoll;

        void BodyContours(float z)
        {
            shoulderVolume=backLine=bellyTuck=flankRoll=0;
            if(z<=-.14f || z>=rear || rorqual>0)return;
            float u=Clamp01(z/rear);
            float envelope=Ease(-.14f,.23f,z)*Ease(rear+.018f,rear-.17f,z);
            float ridge=Rounded((u-.21f)/.23f);
            float waist=Rounded((u-.544f)/.213f);
            float rumpMuscle=Rounded((u-.741f)/.162f);
            // The long frame develops a ribcage, a concave saddle, then
            // distinct hips. The stout frame builds a broad muscular yoke.
            float run=LateGrowth(L(Trait.Length))*envelope;
            float stout=LateGrowth(L(Trait.Bulk))*envelope;
            shoulderVolume+=run*(.13f*ridge-.134f*waist+.116f*rumpMuscle);
            backLine+=run*(.054f*ridge-.062f*waist+.086f*rumpMuscle);
            bellyTuck+=run*(.086f*waist+.042f*rumpMuscle);
            // The shoulders build first. The hanging brisket and broad
            // haunches only fill out once the animal has a powerful front.
            float ox=EarlyGrowth(L(Trait.Bulk))*envelope;
            shoulderVolume+=ox*(.191f*ridge-.086f*waist)+stout*(.196f*waist+.138f*rumpMuscle);
            bellyTuck+=ox*(.104f*waist-.127f*ridge)-stout*.099f*waist;
            flankRoll+=stout*(.138f*ridge+.064f*rumpMuscle);
            backLine+=ox*(.148f*ridge-.083f*waist)+stout*(.118f*ridge+.106f*rumpMuscle);
            if(genes[Trait.Bulk]>=4)
            {
                float fold=Sin(u*22.1f-.116f)*ridge;
                shoulderVolume+=stout*.036f*fold;
                backLine+=stout*.061f*fold;
            }
            if(Has(Trait.Lithe))
            {
                float k=LateGrowth(L(Trait.Lithe))*envelope;
                shoulderVolume+=k*(.13f*ridge-.112f*waist+.18f*rumpMuscle);
                bellyTuck+=.113f*k*waist;
                backLine+=k*(.062f*rumpMuscle+.032f*ridge);
            }
            if(Has(Trait.Upright))
            {
                float k=LateGrowth(L(Trait.Upright))*envelope;
                shoulderVolume+=k*(.251f*ridge-.123f*waist);
                flankRoll+=.129f*k*ridge;
                backLine+=.091f*k*ridge;
            }
            if(Has(Trait.Streamlined) || Has(Trait.Mantled))
            {
                float k=LateGrowth(Max(L(Trait.Streamlined),L(Trait.Mantled)))*envelope;
                shoulderVolume+=k*(.107f*ridge-.143f*rumpMuscle);
                flankRoll-=.088f*k*waist;
                backLine+=.079f*k*waist;
            }
            if(Has(Trait.DiscBody) || Has(Trait.PuffBody))
            {
                float k=LateGrowth(Max(L(Trait.DiscBody),L(Trait.PuffBody)))*envelope;
                bool disc=Has(Trait.DiscBody);
                shoulderVolume+=k*(disc?-.142f*waist:.152f*waist-.134f*rumpMuscle);
                backLine+=k*(disc?.161f*ridge-.224f*rumpMuscle:.126f*waist-.163f*rumpMuscle);
                if(!disc)
                {
                    float puff=EarlyGrowth(L(Trait.PuffBody))*envelope;
                    bellyTuck+=puff*(.103f*rumpMuscle-.184f*waist);
                    flankRoll+=puff*.138f*waist;
                }
            }
        }

        void SkullContours(float u,float up,ref float lateral,ref float y)
        {
            if(headRank<.4f || u<=.14f || baleen>0)return;
            float baseWidth=lateral;
            float age=LateGrowth(headRank);
            float cap=Rounded((u-.59f)/.263f);
            float temple=Rounded((u-.477f)/.176f);
            float cheek=Rounded((up+.176f)/.394f);
            float roof=Ease(.22f,.91f,up);
            float brow=Rounded((u-.741f)/.14f)*Ease(.078f,.47f,up);
            // These transitions move along the head as it develops.
            // The brow and sockets share this map with the facial loft.
            float early=Ease(.21f,.65f,headRank);
            float mature=Ease(.57f,1,headRank);
            float chin=Ease(-.15f,-.81f,up);
            float crown=Rounded((u-.432f)/.129f)*roof;
            float jawline=Rounded((u-.56f)/.215f)*chin;
            float bridge=Ease(.64f,.958f,u);
            float crest=0;
            switch(skullType)
            {
                case Trait.WedgeHead:
                    // A low stop and flared cheekbones turn the round
                    // juvenile profile into a tapering wedge.
                    lateral*=1+early*.184f*temple*cheek-age*.249f*bridge
                        +mature*.102f*temple*Ease(.35f,-.46f,up);
                    crest=.091f*brow-.149f*cap*roof-.123f*jawline+.093f*mature*bridge*chin;
                    break;
                case Trait.DomedHead:
                    lateral*=1+age*(.137f*cap*roof-.104f*temple*cheek);
                    crest=.284f*cap*roof-.058f*brow;
                    break;
                case Trait.FineHead:
                    // Round poll, dished bridge and tucked, fine jaw.
                    lateral*=1+.137f*early*temple-.252f*age*bridge-.189f*mature*chin*temple;
                    crest=.134f*cap*roof+.137f*crown-.132f*brow+.156f*jawline
                        -.101f*mature*bridge*roof;
                    break;
                case Trait.RidgedHead:
                    float ridge=Pow(.5f+.5f*Cos(32*u-1.53f*up),2);
                    crest=.136f*brow+(.093f+.217f*ridge)*roof*cap-.131f*jawline;
                    lateral*=1+.226f*age*temple*cheek+.094f*early*cap*ridge;
                    break;
                case Trait.DiamondHead:
                    lateral*=1+age*(.224f*cheek*temple-.17f*roof*cap);
                    crest=.079f*brow-.081f*roof*cap;
                    break;
                case Trait.BroadHead:
                    float jowl=1-.682f*felineRank;
                    lateral*=1+jowl*(.218f*early*temple*cheek+.162f*age*cap*(1-roof)
                        -.104f*mature*cap*roof);
                    crest=jowl*(.184f*brow-.129f*roof*cap-.209f*jawline+.088f*mature*chin*bridge);
                    break;
                case Trait.EquineHead:
                    lateral*=1+.12f*age*cheek*temple;
                    crest=.109f*brow-.044f*cap*roof;
                    break;
                case Trait.ReefHead:
                    lateral*=1+age*(.189f*temple-.21f*cheek*bridge);
                    crest=.163f*cap*roof+.091f*crown-.114f*jawline+.142f*mature*bridge*chin;
                    break;
            }
            // The rear of the cheek crosses into a flush swimmer's neck.
            // Bring the brow and jowls in gradually from the contour cutoff.
            if(streamlinedNeck>0 && u < -Occiput/nose)
            {
                float blend=Lerp(1,Ease(.14f,-Occiput/nose,u),streamlinedNeck);
                lateral=Lerp(baseWidth,lateral,blend);
                crest*=blend;
            }
            y+=height*skullHeight*age*crest;
        }

        void ThroatContours(float s,float collar,float up,ref float horizontal,ref float vertical)
        {
            if(neckRank<.4f || towerRank>0 || baleen>0)return;
            float age=LateGrowth(neckRank)*collar;
            float ridge=Ease(.18f,.97f,up);
            float keel=Ease(-.081f,-.82f,up);
            float chest=1-Ease(.19f,.78f,s);
            float roll=Rounded((up-.396f*s+.18f)/.416f);
            switch(neckType)
            {
                case Trait.TaperNeck:
                    horizontal*=1+age*(.169f*chest-.113f*s+.057f*roll);
                    vertical+=age*height*(.084f*ridge-.123f*keel*chest);
                    break;
                case Trait.ArchNeck:
                    horizontal*=1+age*(.129f*roll-.091f*ridge);
                    vertical+=age*height*(.263f*ridge-.088f*keel*chest);
                    break;
                case Trait.HeavyNeck:
                    horizontal*=1+age*(.129f*chest+.104f*roll);
                    vertical+=age*height*(.136f*ridge-.092f*keel*(1-chest));
                    break;
                case Trait.HighNeck:
                    horizontal*=1+age*(.211f*chest-.136f*s+.056f*roll);
                    vertical+=age*height*(.151f*ridge+.091f*keel*s);
                    break;
                case Trait.NarrowNeck:
                    horizontal*=1+age*(.092f*roll-.213f*collar);
                    vertical+=age*height*(.166f*ridge*s+.154f*keel*chest-.084f*keel*s);
                    break;
                case Trait.FlushNeck:
                    // Fade the transverse folds as the body streamlines.
                    age*=1-streamlinedNeck;
                    horizontal*=1+age*(.163f*roll-.104f*s+.063f*Cos(9*PI*s+up));
                    vertical+=age*height*(.177f*ridge*chest+.096f*keel-.061f*Sin(5*PI*s));
                    break;
            }
        }
    }
}
