using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The collar is sculpted before fitting the skeleton. Its lower
        // boundary is in skull space until the nape and the curtain are made.
        float frostHem;

        void FrostFall(ManeStyle style,Vector3 anchor,Skin skin,Vector3 outward,float phase,float scale)
        {
            float floor=maneJoints!=null && maneLast==0?frostHem:.19f;
            float room=anchor.y-floor;
            if(maneJoints==null)scale*=1.12f;
            if(room<=.105f)return;
            float power=style.Power;
            float strength=power*(1-.29f*style.Branch);
            float depth=Min(room*.82f,(.93f+.43f*Cos(phase*2.1f))*strength*scale);
            Vector3 drift=new Vector3(outward.x,0,outward.z);
            if(drift.sqrMagnitude<.014f)drift=Vector3.forward;
            drift.Normalize();
            var transverse=Vector3.Cross(Vector3.up,drift);
            int count=style.Stage>=4 && Sin(phase)>0?2:1;
            for(int i=0;i<count;i++)
            {
                float seed=phase+2.4f*i;
                float fall=depth*(1-.27f*i);
                float width=Min(.52f*room,(.223f+.054f*Sin(seed))*scale*strength);
                Vector3 Spill(float t)
                {
                    float unfurl=Sin(PI*t);
                    float sweep=Sin(6.15f*t+seed);
                    return anchor+drift*(scale*(.31f*t+.13f*unfurl))+
                        transverse*(.131f*scale*(t*sweep+i*unfurl))+
                        new Vector3(0,-fall*Ease(.015f,.96f,t),scale*(.256f+.18f*Sin(seed))*t*t);
                }
                int start=mesh.Count;
                mesh.Tube(Spill,t=>new Vector2(1,.84f)*(width*(.62f+1.42f*t)*
                    Pow(Clamp01(Sin(PI*t)),.54f)),t=>Mix(Hex(0xdbffff),Hex(0x8dcaff),t),
                    _=>skin,Finish.Petal,18,9,transverse);
                DetailRange(start,Detail.Rime,seed,Min(.39f*strength,.3f*room));
            }
        }
    }
}
