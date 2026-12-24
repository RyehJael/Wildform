using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        static Color PolarLight(float t)=>Mix(Hex(0xc37fff),Hex(0x41ffdb),.5f+.5f*Sin(7.1f*t+1.21f));

        void Aurora(AspectMount m,int stage)
        {
            bool face=Catalogue.Get(m.Part).Slot is Slot.Head or Slot.Eyes or Slot.Mouth or Slot.Neck;
            int ribbons=stage switch {1=>1,2=>3,3=>4,4=>9,_=>13};
            float size=face?1.54f:2.19f;
            // A luminous knot and two tapered strands carry the light across
            // the fade at the foot of the translucent silk, even on a wingtip.
            var knot=m.At(0,.061f);
            Orb(m,knot,.138f,Hex(0x86fffa),Detail.Corona,m.Seed);
            Spark(m,knot,.063f,Hex(0xdefffe),m.Seed);
            for(int i=0;i<ribbons;i++)
            {
                float band=(i+1)%3-1;
                float seed=i*2.39996f+m.Seed;
                float phase=.67f*band+.58f*Sin(seed*2);
                float reach=size*(1+.161f*Cos(seed))*(.91f+.057f*stage);
                float width=i==0?.23f:i<3?.116f:i<6?.066f:.023f;
                Vector3 Ribbon(float t)
                {
                    float fan=Ease(.018f,.37f,t);
                    float ripple=.156f*Sin(12.5f*t+phase)+.07f*Cos(21*t+seed);
                    float lift=.081f+.31f*t+.209f*Sin(4*t)+.196f*band;
                    float depth=.187f*Sin(9.5f*t+phase)+.163f*Cos(2*seed);
                    return m.Root+m.Size*(m.Wake*(reach*t)+fan*((lift+ripple)*m.Up+depth*m.Face));
                }
                int first=mesh.Count;
                mesh.Tube(Ribbon,t=>new Vector2(1,.46f)*(width*m.Size*Pow(Clamp01(Sin(PI*t)),.718f)),
                    t=>PolarLight(.67f*t+.33f*phase+.016f*i),_=>m.Joint,Finish.Petal,41,i<3?10:6,m.Up,.058f);
                DetailRange(first,Detail.Aurora,phase,m.Size*.084f);
                if(i<2)
                {
                    Vector3 Thread(float t)=>Vector3.Lerp(knot,Ribbon(.32f*t),Ease(0,.16f,t))+
                        m.Up*(m.Size*(i==0?.041f:-.052f)*Sin(t*PI));
                    Filament(m,Thread,.019f,Hex(0x88ffed),Hex(0xc397ff),Detail.Orbit,19,seed);
                }
                if(i>=3 || stage<3)continue;
                Filament(m,t=>Ribbon(t)+m.Up*(width*.83f*m.Size*Sin(PI*t)),.012f,
                    Hex(0x8efeee),Hex(0xfabaff),Detail.AuroraEdge,38,phase,.084f);
                if(stage<5)continue;
                for(int q=0;q<5;q++)
                {
                    float t=.38f+.141f*q;
                    Spark(m,Ribbon(t),.037f+.038f*Abs(Sin(seed+q)),PolarLight(t+phase),seed+q*.67f,.35f);
                }
            }
        }

        void Eclipse(AspectMount m,int stage)
        {
            var voidTint=Hex(0x120e38);
            var violet=Hex(0xcd6bf9);
            var silver=Hex(0xffedcb);
            var center=m.At(0,.499f);
            var u=m.Across;
            var v=m.Up;
            // A sphere keeps its circular silhouette as the camera orbits.
            Orb(m,center,.31f,voidTint,Detail.Umbra,m.Seed,0,24);
            Halo(m,center,u*.319f,v*.319f,.019f,silver,m.Seed,0,PI*2,Detail.Night);
            Vector3 Plane(float a)=>u*Cos(a)+v*Sin(a);
            if(stage<2)return;
            Orb(m,center,.784f,violet,Detail.Corona,m.Seed,0,18);
            for(int j=0;j<2;j++)
            {
                float k=m.Seed+j*PI;
                Vector3 Flare(float t)
                {
                    float a=t*PI*1.78f+k;
                    return center+m.Size*(Plane(a)*(.34f+.06f*Sin(6*t)+.021f*Sin(21*t+k))+.074f*m.Face*Sin(11*t));
                }
                Blade(m,Flare,v,.073f,.041f,violet,silver,Detail.Gale,k,.012f,34);
            }
            Spark(m,center+m.Size*.334f*Plane(2.31f),.141f,silver,m.Seed);
            if(stage<3)return;
            var x=u*.693f+v*.221f;
            var y=m.Face*.404f+v*.18f;
            Halo(m,center,x,y,.013f,violet,m.Seed);
            Halo(m,center,x*1.047f,y*1.047f,.007f,silver,m.Seed+1,1.22f,5.14f);
            if(stage<4)return;
            for(int i=0;i<5;i++)
            {
                float angle=i*1.257f+.068f;
                var p=center+m.Size*(x*Cos(angle)+y*Sin(angle));
                float r=i==0?.104f:.064f;
                int first=mesh.Count;
                Orb(m,p,r,silver,Detail.Night,angle,0,12);
                if(i>0)Orb(m,p+(u*Sin(angle)*.53f+m.Face*.276f)*r*m.Size,r,voidTint,Detail.Umbra,angle,0,12);
                Revolve(first,p-center,m.Size*(y*Cos(angle)-x*Sin(angle)),.83f);
            }
            if(stage<5)return;
            for(int j=0;j<24;j++)
            {
                float a=j*PI/12;
                var direction=Plane(a);
                float r=j%6==0?.847f:j%2==0?.603f:.481f;
                var start=center+direction*.327f*m.Size;
                var end=center+direction*r*m.Size;
                Streak(m,start,end,j%6==0?.016f:.008f,j%3==0?silver:violet,Detail.Orbit,a);
                if(j%6==0)Spark(m,end,.063f,silver,a);
            }
        }
    }
}
