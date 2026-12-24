using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void Tempest(AspectMount m,int stage)
        {
            var breeze=Hex(0x79dff5);
            var pearl=Hex(0xe1efff);
            var cloud=Hex(0x9473fa);
            for(int j=0;j<(stage>=3?2:1);j++)
            {
                int first=mesh.Count;
                float dir=j==0?1:-1;
                Vector3 Wind(float t)
                {
                    float angle=dir*t*PI*4.63f+j*1.64f;
                    float w=.059f+.488f*Pow(t,.79f);
                    return m.At(w*Cos(angle),t*.994f-.054f,.81f*w*Sin(angle));
                }
                Blade(m,Wind,m.Up,.127f,.041f,j==0?cloud:breeze,pearl,Detail.Gale,j,.077f,54);
                Filament(m,t=>Wind(t)+m.Up*(.068f*Sin(PI*t)*m.Size),.011f,breeze,pearl,Detail.Orbit,58,j,.077f);
                Whirlpool(first,m,.81f,-dir*(j==0?2.13f:1.57f));
            }
            if(stage<2)return;
            // A connected cloud bank, with swelling turrets above its
            // flatter base and a gap at the centre for the eye of the storm.
            for(int i=0;i<9;i++)
            {
                float k=i*PI*2/9;
                var p=m.At(.357f*Cos(k),.864f+.037f*Sin(k*3),.279f*Sin(k));
                float r=.179f+.041f*Cos(2.9f*i);
                Cloud(p,m.Size*r*new Vector3(1.39f,.637f,1.209f),m.Joint,k,.67f);
                if(i%2==0)
                {
                    var qTop=p+m.Size*(m.Up*(.088f+.057f*Sin(4*k))+m.Across*(.09f*Sin(k)));
                    Cloud(qTop,m.Size*r*new Vector3(.87f,.72f,.83f),m.Joint,k+.8f,.54f);
                }
                if(stage<4)continue;
                for(int n=0;n<4;n++)
                {
                    var q=p+(m.Face*Sin(3*n+k)+m.Across*Cos(3*n+k))*.123f*m.Size;
                    Streak(m,q,q+m.Size*(.157f*m.Up-.054f*m.Wake),.009f,pearl,Detail.Rain,k+.61f*n,.69f);
                }
            }
            if(stage<5)return;
            var eye=m.At(0,.946f);
            Orb(m,eye,.18f,pearl,Detail.Arc,m.Seed);
            Orb(m,eye,.6f,breeze,Detail.Corona,m.Seed);
            Halo(m,eye,m.Across*.64f,m.Face*.32f+.142f*m.Up,.016f,pearl,m.Seed);
            Flash(m,m.At(0,.063f),eye,m.Seed,true);
        }

        void Flash(AspectMount m,Vector3 from,Vector3 to,float k,bool fork)
        {
            // A bolt is a continuous jagged stroke. Smaller forks begin at
            // an existing kink so the flash travels all the way to the tip.
            float length=(to-from).magnitude/m.Size;
            var normal=Vector3.Cross((to-from).normalized,m.Face);
            if(normal.sqrMagnitude<.06f)normal=m.Across;
            normal.Normalize();
            var tint=Hex(0x9a76ff);
            var cold=Hex(0x8afaff);
            var nodes=new Vector3[9];
            for(int i=0;i<nodes.Length;i++)
            {
                float t=i/8f;
                var scatter=normal*(.143f*Sin(i*2.92f+k)+.074f*Sin(i*3.23f+k))+
                    m.Face*(.066f*Cos(7*i+k));
                nodes[i]=Vector3.Lerp(from,to,t)+m.Size*length*Sin(PI*t)*scatter;
            }
            Vector3 Stroke(float t)
            {
                int i=Min(7,FloorToInt(t*8));
                return Vector3.Lerp(nodes[i],nodes[i+1],t*8-i);
            }
            // Keep the hot core and its light on the same moving stroke.
            Filament(m,Stroke,.018f,tint,cold,Detail.Arc,32,k,.053f*length);
            Filament(m,Stroke,.043f,tint,tint,Detail.Discharge,32,k,.053f*length);
            if(!fork)return;
            for(int i=2;i<8;i+=3)
            {
                var p=nodes[i];
                var ray=normal*(i==2?-.286f:.231f);
                var mid=p+m.Size*length*ray*.63f+(to-from)*.09f;
                var tip=p+m.Size*length*ray+(to-from)*.29f;
                Filament(m,t=>t<.5f?Vector3.Lerp(p,mid,t*2):Vector3.Lerp(mid,tip,t*2-1),
                    .013f,tint,cold,Detail.Arc,12,k,.021f*length);
                Spark(m,tip,.038f,cold,i+k);
            }
        }

        void Lightning(AspectMount m,int stage)
        {
            var violet=Hex(0x57277e);
            var metal=Hex(0x151732);
            var light=Hex(0xa6faff);
            var left=m.At(-.39f,.68f,-.061f);
            var right=m.At(.513f,.893f,.079f);
            void Magnet(Vector3 p,float phase,float scale)
            {
                var l=m.Size*scale*(m.Up+.41f*Sin(phase)*m.Across);
                Shard(m,p-.173f*l,p+.176f*l,.127f*scale,metal,violet,Detail.Coal,phase,5,.61f);
                Halo(m,p,m.Across*(.173f*scale),(.113f*m.Face+.037f*m.Up)*scale,.009f*scale,light,phase);
                Orb(m,p,.263f*scale,violet,Detail.Corona,phase);
            }
            Magnet(left,m.Seed,1);
            Flash(m,m.Root,left,m.Seed,stage>=2);
            if(stage<3)return;
            Magnet(right,m.Seed+1,.89f);
            Flash(m,m.Root,right,m.Seed+1,true);
            if(stage<4)return;
            for(int i=0;i<9;i++)
            {
                float k=m.Seed+2.4f*i;
                var p=m.At(.61f*Sin(k),.62f+.41f*Cos(k),.298f*Cos(k*2.84f));
                var end=p+m.Size*(.16f*m.Up+.06f*m.Across*Cos(k));
                Shard(m,p,end,.041f,violet,light,Detail.Prism,k,4,.47f,.102f);
                Orb(m,p,.052f,light,Detail.Corona,k);
            }
            if(stage<5)return;
            Flash(m,left,right,m.Seed+2,true);
            Halo(m,(left+right)*.5f,m.Across*.61f,m.Face*.35f+.187f*m.Up,.008f,
                Hex(0xc789ff),m.Seed);
            Spark(m,left,.134f,light,m.Seed);
            Spark(m,right,.155f,light,m.Seed+.92f);
        }
    }
}
