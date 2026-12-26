using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        int flowerStem;
        int[] corolla, flameJoints;
        static Vector3 RadialBlade(float a)=>new Vector3(Cos(a),0,Sin(a));

        void AnimateBotany(float time,float travel,float shine)
        {
            if(corolla!=null)
            {
                bones[flowerStem].localRotation=Quaternion.Euler(
                    2.21f*Sin(time*2.17f)-travel*(3.61f+2.84f*Sin(gait)),0,2.36f*Sin(time*1.79f));
                for(int i=0;i<corolla.Length;i++)
                {
                    float angle=i*2*PI/corolla.Length;
                    float bend=2.74f*Sin(time*2.42f-angle)+travel*2.23f*Sin(gait+angle)-7*shine;
                    bones[corolla[i]].localRotation=Quaternion.AngleAxis(bend,Vector3.Cross(Vector3.up,RadialBlade(angle)));
                }
            }
            if(flameJoints==null)return;
            bool sculpted=tailArt.Strength>0 && Has(Trait.TuftTail);
            for(int i=0;i<flameJoints.Length;i++)
            {
                if(sculpted)
                {
                    PoseElementLock(i,time,travel,shine);
                    continue;
                }
                float flick=Sin(time*(9.13f+i*.437f)+i*2.34f);
                var tongue=bones[flameJoints[i]];
                tongue.localScale=new Vector3(1+.102f*flick,1-.179f*flick+.218f*shine,1);
                tongue.localRotation=Quaternion.Euler(8.1f*flick+17*travel,0,10*Sin(time*11.38f+i*4));
            }
        }
    }
}
