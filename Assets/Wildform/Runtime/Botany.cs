using UnityEngine;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        int flowerStem;
        int[] corolla;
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
        }
    }
}
