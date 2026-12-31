using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    // Derive the ear from its socket and the shape of the skull. No
    // extra setting or save field is needed. Also used by EarSurface.
    // Shader profile 2 is the leafy form of Bloom on Pointed ears.
    public enum EarProfile { None, Pointed, Split=3, Lateral, Round, Fan, Long, Frilled, Tufted }

    public sealed partial class Genome
    {
        public EarProfile FittedEar(Trait part)=>part switch {
            Trait.Ears when this[Branch.SplitEars]>0=>EarProfile.Split,
            Trait.Ears when this[Branch.HornBuds]>0 || this[Branch.BluntMuzzle]>0=>EarProfile.Lateral,
            Trait.Ears=>EarProfile.Pointed, Trait.RoundEars=>EarProfile.Round,
            Trait.FanEars=>EarProfile.Fan, Trait.LongEars=>EarProfile.Long,
            Trait.FrilledEars=>EarProfile.Frilled, Trait.TuftEars=>EarProfile.Tufted,
            _=>EarProfile.None
        };
    }

    public sealed partial class Creature
    {
        EarProfile earProfile;
        SurfaceArt earArt;

        bool LeafPinna=>earProfile==EarProfile.Pointed && earArt.Family==Aspect.Bloom;
        Vector4 EarStyle()=>earProfile==EarProfile.None?Vector4.zero:
            new Vector4(LeafPinna?2:(int)earProfile,earArt.Strength,earArt.Power,1+(int)genes.Equipped(Slot.Ears).Value);

        void AspectEar(int s,int index,Vector3 seat,int joint,Trait part,bool crown)
        {
            if(index==0)
            {
                earProfile=genes.FittedEar(part);
                earArt=new SurfaceArt(genes,part);
            }
            float rank=L(part);
            switch(earProfile)
            {
                case EarProfile.Fan:
                    SculptFan(s,seat,joint,rank,crown,earArt);
                    break;
                case EarProfile.Round:
                    SculptRound(s,seat,joint,rank,crown,earArt);
                    break;
                case EarProfile.Long when earArt.Path==AspectBranch.Orchard:
                    KelpPinna(s,seat,joint,rank,earArt);
                    break;
                case EarProfile.Long:
                case EarProfile.Tufted:
                    SculptSpire(s,seat,joint,rank,earProfile==EarProfile.Tufted,crown,earArt);
                    break;
                case EarProfile.Pointed when LeafPinna:
                case EarProfile.Split:
                    SculptSpray(s,seat,joint,rank,earProfile==EarProfile.Split,crown,earArt);
                    break;
                case EarProfile.Frilled:
                    SculptFrill(s,seat,joint,rank,earArt);
                    break;
                default:
                    CarvePinna(s,seat,joint,rank,earProfile==EarProfile.Lateral,crown,earArt);
                    break;
            }
        }

        // A pinna aims, rotates at the root and cups to catch sound.
        // The flesh of the rim follows on a delay in the vertex pass.
        Vector3 Listen(Vector3 native,int s,float breath,float stride,float look)
        {
            float tempo=earProfile switch {
                EarProfile.Fan=>.69f, EarProfile.Lateral=>.79f, EarProfile.Round=>1.2f,
                EarProfile.Long=>.85f, EarProfile.Pointed when LeafPinna=>.94f, EarProfile.Frilled=>1.13f,
                EarProfile.Tufted=>1.18f, EarProfile.Split=>1.07f,_=>1
            };
            float time=age*tempo;
            float slow=time*1.36f-.24f*s;
            float hush=Sin(slow);
            float catchUp=Sin(slow-.72f);
            float leap=Pow(.5f+.5f*Cos(3.81f*time-.43f*s),6);
            float tremor=Sin(7.2f*time+.56f*s);
            float turn=Sin(2.57f*time-.46f*s+.44f*hush);
            var pose=earArt.Family switch {
                Aspect.Fire=>new Vector3(-.42f*turn,.47f*tremor,.59f*leap-.47f*turn),
                Aspect.Frost=>new Vector3(-.23f-.22f*hush,.28f*catchUp,-.11f+.23f*hush),
                Aspect.Bloom=>new Vector3(.67f*hush,-.47f*catchUp,.74f*catchUp-.27f*breath),
                Aspect.Storm=>new Vector3(.69f*turn,.83f*Cos(2.57f*time),.48f*tremor+.35f*turn),
                Aspect.Moon=>new Vector3(.52f*catchUp,.94f*hush,-.34f+.55f*Cos(slow)),
                _=>new Vector3(-.4f*hush,.43f*turn,-.6f+.52f*turn)
            };
            float unfurl=.5f+.5f*Cos(.97f*slow);
            float twitch=Pow(.5f+.5f*Sin(time*2.8f-s*.12f),18);
            var grown=earArt.Path switch {
                AspectBranch.Phoenix=>new Vector3(.81f*turn,-.41f*leap,-.63f+.82f*leap),
                AspectBranch.Caldera=>new Vector3(.28f*unfurl,.37f*hush,.44f-.42f*twitch),
                AspectBranch.Glacier=>new Vector3(.19f*breath,-.24f*turn,-.58f-.19f*catchUp),
                AspectBranch.Snowfall=>new Vector3(.56f*turn,.41f*catchUp,.44f+.56f*Sin(slow+.92f)),
                AspectBranch.Orchard=>new Vector3(.49f*catchUp,.79f*unfurl,-.86f+.96f*unfurl),
                AspectBranch.Briar=>new Vector3(.21f*tremor,.31f-.91f*twitch,.31f*turn-.63f*leap),
                AspectBranch.Tempest=>new Vector3(.92f*turn,.82f*Sin(2.57f*time+1.33f),.66f*hush),
                AspectBranch.Lightning=>new Vector3(-.86f*twitch,.74f*leap,.22f-.94f*twitch),
                AspectBranch.Aurora=>new Vector3(.67f*Sin(slow+.42f),.82f*catchUp,.87f*hush),
                AspectBranch.Eclipse=>new Vector3(.66f*unfurl,-.72f*catchUp,.77f*unfurl+.16f),
                AspectBranch.Daybreak=>new Vector3(-.78f*unfurl,.74f*turn,-.89f*unfurl),
                AspectBranch.Starfall=>new Vector3(.55f*turn,-.6f*twitch,.26f-.54f*turn),
                _=>pose
            };
            var response=Vector3.Lerp(pose,grown,earArt.Power);
            var angles=earProfile switch {
                EarProfile.Lateral=>new Vector3(3,11,6),EarProfile.Round=>new Vector3(5,10,4),
                EarProfile.Long=>new Vector3(9,7,5),EarProfile.Fan=>new Vector3(4,9,3),
                EarProfile.Tufted=>new Vector3(6,7,8),EarProfile.Pointed when LeafPinna=>new Vector3(7,5,6),
                EarProfile.Split=>new Vector3(5,10,6),EarProfile.Frilled=>new Vector3(4,7,6),
                _=>new Vector3(7,6,8)
            };
            float space=CrownSpreadsEars?.46f:1;
            float alert=1+.21f*look+.11f*Abs(stride);
            var accent=Vector3.Scale(angles,new Vector3(response.x,s*response.y,s*response.z));
            bool rigid=earArt.Path is AspectBranch.Caldera or AspectBranch.Glacier;
            float damping=rigid?.56f*earArt.Power:0;
            return native*(1-damping)+accent*(space*earArt.Strength*alert);
        }
    }
}
