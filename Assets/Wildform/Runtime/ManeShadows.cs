using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The last third of each lock has closely spaced joints. Curl the
        // tangent successively along that length so the tip can fold back
        // on itself, while the weight of the whole strand still hangs down.
        readonly List<(int[] joints,Vector3 axis,float seed,float power)> shadows=new();

        void EclipseLocks(ManeStyle style,Trait part,Vector3 poll,float crest,float wide,float back,
            float rank,float length,float volume)
        {
            bool collar=part==Trait.Mane;
            bool wingsHere=HasSlot(Slot.Sides);
            int count=3+style.Step+(rank>.72f?2:0);
            float power=style.Branch;
            float span=(.42f+.58f*rank)*(.61f+.39f*power);
            float reach=span*length*(1+.16f*genes[Modifier.HairFlow]/16f);
            float sweep=Min(4.2f,Max(1.6f,rear-poll.z))*(collar?.68f:.93f);
            if(wingsHere)sweep*=.49f;
            for(int i=0;i<count;i++)
            for(int sign=-1;sign<=1;sign+=2)
            {
                // Interleave the new locks between existing ones as the
                // path grows, keeping a gap for the ears and a clear gaze.
                float u=Repeat(i*.618034f+.041f,1);
                float seed=2.39996f*i+sign*.76f;
                float drift=Sin(3.26f*seed);
                float loose=Cos(1.24f*seed);
                float width=(.099f+.044f*Sin(seed*1.8f)+.037f*power)*volume*(.61f+.39f*rank);
                float spread=wide*(collar?.904f:.79f)+((collar?.61f:.735f)+.21f*Cos(seed))*span*volume;
                float run=(u*sweep+.143f*drift)*reach;
                run+=collar?-.38f*Ease(.52f,0,u):.13f;
                float seat=.5f+.5f*Sin(seed*4.73f);
                float rootY=crest*(collar?.24f+.58f*seat:.69f+.13f*loose);
                float shoulder=collar?
                    crest*(.27f+.51f*seat)+span*(.21f*u-.16f):
                    Lerp(crest,back,.63f*u)+span*(.14f+.13f*loose);
                float fall=(collar?2.49f:3.21f)*(.89f+.154f*Sin(seed*3.36f))*reach;
                float depth=Min(fall,Max(.32f,poll.y+shoulder-.37f-.21f*u));
                float roll=(.142f+.073f*power)*span;
                var root=poll+new Vector3(sign*wide*(.41f+.21f*loose),rootY,.26f*u);
                Vector3 Lock(float t)
                {
                    float drape=Ease(.01f,collar?.49f:.52f,t);
                    float start=collar?.047f+.094f*u:.21f;
                    float down=Max(0,t-start)/(1-start);
                    float wave=Sin(8.6f*t+seed);
                    float x=spread+roll*wave+.15f*span*Sin(4.7f*t+seed)+span*down*(.18f+.23f*seat);
                    float y=shoulder-.092f*drift*wave+(collar?.047f:.136f)*Sin(t*PI);
                    float z=run*Ease(.01f,.66f,t)+roll*Cos(8.9f*t+seed)*drape;
                    var p=poll+new Vector3(sign*x,y,z);
                    p.x=Lerp(root.x,p.x,drape);
                    p.y=Lerp(root.y,p.y,Ease(0,.29f,t))-depth*Pow(down,1.23f);
                    p.z+=.26f*u*(1-drape);
                    return p;
                }

                const float release=.292f;
                var joints=new int[9];
                int parent=u<.23f?head:body;
                for(int j=0;j<joints.Length;j++)
                {
                    float t=Lerp(release,1,j/(float)(joints.Length-1));
                    joints[j]=Joint("Eclipse "+shadows.Count+"."+j,Lock(t),parent);
                    parent=joints[j];
                }
                var axis=new Vector3(.83f*sign*Sign(drift),0,.72f*loose+.35f*sign).normalized;
                shadows.Add((joints,axis,seed,power));
                Skin Follow(float t)=>t<release?new Skin(head,joints[0],Ease(.026f,release,t)):
                    Chain(joints,(t-release)/(1-release));
                float waveSeed=seed+.16f*sign;
                for(int k=0;k<(style.Step>=3?3:2);k++)
                {
                    float strand=k==0?1:k==1?.37f:.159f;
                    Vector3 Trace(float t)
                    {
                        var p=Lock(t);
                        if(k==0)return p;
                        float theta=seed+8*t+2.74f*k;
                        float r=width*(k==1?.96f:1.43f)*Sin(PI*t);
                        return p+r*new Vector3(Cos(theta),.146f*Sin(theta),Sin(theta));
                    }
                    int first=mesh.Count;
                    mesh.Tube(Trace,t=>new Vector2(1,.84f)*(strand*width*Pow(1-t,.65f)*
                            (1.08f+.41f*Sin(t*PI)+.054f*Sin(12*t+seed))),
                        t=>Color.white,Follow,LockFinish,40,k==0?10:6,Vector3.forward,.018f);
                    DetailRange(first,Detail.Shadow,waveSeed,.106f*span);
                }
            }
        }

        void AnimateShadows()
        {
            foreach(var (joints,axis,seed,power) in shadows)
            {
                float phase=age*(.78f+.163f*Sin(seed))+seed*2.73f;
                for(int j=0;j<joints.Length;j++)
                {
                    float t=j/(float)(joints.Length-1);
                    float ripple=age*1.21f+seed-t*6.9f;
                    float grip=Ease(.38f,.96f,Sin(phase-.76f*t));
                    float coil=Ease(.29f,.75f,t)*(.32f+.68f*power)*(9+45*grip);
                    var wave=Quaternion.Euler(6.8f*Sin(ripple)-walk*1.1f,2*Cos(ripple),6.41f*Cos(ripple+.35f*seed));
                    bones[joints[j]].localRotation=wave*Quaternion.AngleAxis(coil,axis);
                }
            }
        }
    }
}
