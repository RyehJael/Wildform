using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // The part's own sculpt and finish supply stage one. Later stages
        // introduce a new structure, motion or interaction at each step.
        void RootAspect(AspectMount m,Aspect a,int stage)
        {
            var ink=Deep(a);
            var hue=Mid(a);
            var lit=Light(a);
            float seed=m.Seed;
            switch(a)
            {
                case Aspect.Fire:
                {
                    for(int i=0;i<6;i++)
                    {
                        float k=seed+2.39996f*i;
                        var p=m.At(.14f*Sin(k),.06f+.09f*Cos(3*k),.12f*Cos(k));
                        Orb(m,p,.013f+.007f*Sin(k),lit,Detail.Cinder,k,.118f+.071f*stage);
                    }
                    if(stage<3)break;
                    Vector3 Tongue(float u)=>m.At(.27f*u*u+.08f*Sin(6*u),u*.61f-.081f,.043f*Sin(10*u));
                    Blaze(Tongue,_=>m.Joint,m.Across,.107f*m.Size,.77f,seed,stage>=4?3:0);
                    if(stage>=5)Blade(m,t=>Tongue(t*.74f)+m.Face*m.Size*.062f,m.Across,
                        .061f,.055f,lit,Color.white,Detail.Flame,seed,.03f);
                    break;
                }
                case Aspect.Frost:
                {
                    for(int j=stage>=3?-1:0;j<=(stage>=3?1:0);j++)
                    {
                        var tip=m.At(j*.226f,j==0?.49f:.26f,.06f*j);
                        Shard(m,m.At(0,-.085f),tip,j==0?.082f:.058f,ink,lit,Detail.Prism,seed+.4f*j);
                    }
                    if(stage>=4)
                        for(int i=0;i<5;i++)
                        {
                            float k=seed+i*2.4f;
                            var end=m.At(.347f*Cos(k),.29f+.17f*Sin(1.46f*k),.24f*Sin(k));
                            Shard(m,end-.106f*m.Up*m.Size,end,.027f,hue,lit,Detail.Prism,k,5,.51f,.042f);
                        }
                    if(stage>=5)
                        for(int j=0;j<2;j++)
                            Blade(m,t=>m.At((j-.5f)*.4f+.39f*Sin(t*6),.09f+.25f*t,.21f*Cos(t*6)),
                                m.Up,.107f,.052f,lit,hue,Detail.Mist,seed+j,.086f);
                    break;
                }
                case Aspect.Bloom:
                {
                    Vector3 Shoot(float t)=>m.At(.119f*Sin(5.9f*t),t*.51f-.046f,.056f*Cos(5*t));
                    Filament(m,Shoot,.029f,ink,hue,Detail.Leaf,14,seed,0,false);
                    if(stage>=3)
                        for(int j=-1;j<=1;j+=2)
                        {
                            var p=Shoot(j==1?.34f:.58f);
                            Blade(m,t=>p+m.Size*(m.Across*(.33f*j*t)+m.Up*(.154f*t+.078f*Sin(t*PI))),
                                m.Up,.089f,.032f,ink,lit,Detail.Sap,seed,.014f);
                        }
                    if(stage>=4)Flower(m,Shoot(1),.199f,seed,stage-3);
                    else Orb(m,Shoot(1),.047f,lit,Detail.Sap,seed);
                    if(stage>=5)
                        for(int j=0;j<8;j++)
                        {
                            float k=seed+j*2.4f;
                            Orb(m,m.At(.21f*Sin(k),.45f+.17f*Cos(2*k),.21f*Cos(k)),.018f,lit,Detail.Cinder,k,.11f);
                        }
                    break;
                }
                case Aspect.Storm:
                {
                    var cloud=m.At(.025f,.29f);
                    for(int i=-1;i<=1;i++)
                        Cloud(cloud+m.Size*(i*.146f*m.Across-Abs(i)*.059f*m.Up),
                            m.Size*new Vector3(.161f,.124f,.172f),m.Joint,seed+i,.62f);
                    Cloud(cloud+m.Size*(.041f*m.Across+.074f*m.Up),m.Size*new Vector3(.09f,.096f,.102f),
                        m.Joint,seed+.76f,.82f);
                    if(stage>=3)Flash(m,m.Root,cloud,seed,stage>=4);
                    if(stage>=5)Halo(m,cloud,.371f*m.Across,.27f*m.Face+.116f*m.Up,.014f,lit,seed);
                    break;
                }
                case Aspect.Moon:
                {
                    var center=m.At(0,.342f);
                    for(int j=-1;j<=1;j+=2)
                        Orb(m,m.At(.226f*j,.27f+.133f*j,.035f),.041f,lit,Detail.Night,seed+j,.059f);
                    if(stage>=3)
                    {
                        Vector3 Arc(float t)=>center+m.Size*.224f*(m.Across*Cos(1.88f+4.17f*t)+m.Up*Sin(1.88f+4.17f*t));
                        Blade(m,Arc,m.Across,.064f,.047f,hue,lit,Detail.Night,seed,0,24);
                        Spark(m,center,.091f,lit,seed);
                    }
                    if(stage>=4)Halo(m,center,.361f*m.Across+.079f*m.Up,.28f*m.Face,.013f,lit,seed);
                    if(stage>=5)
                        Blade(m,t=>center+m.Size*(m.Wake*(t*1.18f)+m.Up*.127f*Sin(6.46f*t)+m.Face*.111f*Cos(t*5)),
                            m.Up,.153f,.068f,hue,lit,Detail.Aurora,seed,.048f,29);
                    break;
                }
                case Aspect.Sun:
                {
                    var center=m.At(0,.126f);
                    Spark(m,center,.119f,lit,seed);
                    if(stage>=3)SunFan(m,center,5,.34f,.047f,.91f,seed);
                    if(stage>=4)
                    {
                        Orb(m,center,.119f,hue,Detail.Solar,seed,0,14);
                        Orb(m,center,.344f,lit,Detail.Corona,seed);
                    }
                    if(stage>=5)Halo(m,center,.21f*m.Across,.21f*m.Up,.016f,lit,seed);
                    break;
                }
            }
        }
    }
}
