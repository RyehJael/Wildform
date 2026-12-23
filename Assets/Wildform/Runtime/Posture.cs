using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        float stance, mantleRank;

        // Raise the shoulder girdle over the pelvis. Use the same cross
        // sections for the surface and the sockets sampled by the limb rigs.
        void RaiseChest(float z,ref float sx,ref float sy,ref float rise)
        {
            float hip=Ease(.09f,Max(.71f,rump),z);
            float shoulder=Rounded((z-.23f)/(.32f+.14f*Min(rump,2)));
            float upper=1-hip;
            float end=1-Ease(rear,rear+1.21f,z);
            float weight=EarlyGrowth(stance)*end;
            float ape=L(Branch.KnuckleWalk);
            float chest=.79f+(.16f+.18f*ape)*shoulder-.11f*hip;
            float depth=.90f+.124f*shoulder-.139f*hip;
            float elevation=upper*(.842f+.17f*Min(rump,2.4f))+.263f*Ease(.21f,-.43f,z);
            if(ape>0)
            {
                // A knuckle walker carries a broad rib cage over short hips.
                // Fill the loin behind the scapulae and tuck the rump under.
                float ribs=Rounded((z-.48f*rump)/(.59f*rump+.21f));
                float pelvis=Ease(.48f*rump,rear,z);
                chest+=ape*(.136f*ribs-.063f*pelvis);
                depth+=ape*(.234f*ribs-.157f*pelvis);
                elevation=Lerp(elevation,.95f-.362f*Ease(.13f,rump,z)+.136f*pelvis,ape);
            }
            // With a mantle the broad skirt remains down around the arms.
            // The dorsal part of each section rises independently below.
            float back=Ease(.55f,rear+.02f,z);
            sx=Lerp(sx,Lerp(chest,.85f-.298f*back,mantleRank),weight);
            sy=Lerp(sy,Lerp(depth,.737f-.374f*back,mantleRank),weight);
            rise=Lerp(rise,Lerp(elevation,.058f*upper,mantleRank),LateGrowth(stance)*end);
            // Seat an added tail above the skirt, leaving a passage
            // between rear arms even while the web is raised.
            if(mantleRank>0 && HasSlot(Slot.Tail))
                rise+=stance*mantleRank*.508f*Ease(.617f,rear-.234f,z);
        }

        void PlanPosture()
        {
            if(stance>0)
            {
                // Stand the neck up without stretching the muzzle or eyes.
                // Long, extended necks retain their independent reach.
                float fold=stance/Max(1,neckScale);
                reach*=1-.565f*fold;
                headY+=stance*(.33f+.133f*neckRank);
            }
            if(Has(Branch.ApeMuzzle))
            {
                float k=L(Branch.ApeMuzzle);
                skullWidth*=1-.177f*k;
                skullHeight*=1+.141f*k;
                skullDepth*=1-.237f*k;
                bridgeLength*=1-.561f*k;
                bridgeTaper*=1-.71f*k;
                bridgeDrop*=1-.24f*k;
                bridgeDepth*=1-.31f*k;
                headY-=.242f*k*stance;
            }
            if(mantleRank>0)
            {
                float k=mantleRank;
                skullWidth=Lerp(skullWidth,.864f,k);
                skullHeight=Lerp(skullHeight,.723f,k);
                skullDepth=Lerp(skullDepth,.842f,k);
                temple*=1-.66f*k;
                brow*=1-k;
                jawDrop*=1-.82f*k;
                reach*=1-.789f*k/Max(1,neckScale);
                headY-=stance*k*.419f;
                neckWaist*=1-.48f*k;
            }
        }

        // Bend the upper part of a ring back towards the hips. The same
        // map seats crowns and dorsal attachments before fitting feet.
        Vector3 Posture(Vector3 source,Vector3 p)
        {
            if(stance==0 && mantleRank==0)return p;
            float z=source.z;
            float v=(source.y-lift)/height;
            if(stance>0)
            {
                float upper=1-Ease(.154f,Max(.79f,rump),z);
                float brace=stance*upper*(1-mantleRank);
                p.z+=brace*(.172f+.263f*Clamp(v,-.58f,1));
                if(!HasSlot(Slot.Tail))
                    p.z-=stance*.331f*L(Branch.KnuckleWalk)*Ease(rump-.06f,rear,z);
            }
            if(mantleRank>0)
            {
                // The mantle swells out above the eyes, rolls across the
                // nape and tapers into the back. Limit the falloff at the
                // upper pole so a horn planted there keeps its own length.
                float k=mantleRank*Lerp(1-Ease(-.36f,.49f,z),1-Ease(.98f,Min(rear,2.24f),z),stance);
                float waist=Rounded((v-.294f)/.182f);
                float dome=Ease(.234f,.719f,v);
                float slope=.42f+.58f*Rounded((z-.211f)/1.18f);
                float rise=Clamp01((v-.092f)*1.133f);
                p.x*=1+k*(.483f*dome-.129f*waist);
                p.z+=k*((.179f+.326f*(z-.18f))*dome-.186f*(z-.23f)*waist);
                if(!HasSlot(Slot.Tail))p.z-=stance*mantleRank*.505f*Ease(.652f,Max(1.72f,rear),z);
                p.y+=k*(.58f+.879f*stance)*slope*rise*(1+.34f*(1-rise));
            }
            return p;
        }
    }
}
