using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void SunFan(AspectMount m,Vector3 center,int count,float radius,float width,float spread,float seed)
        {
            var amber=Hex(0xef751a);
            var straw=Hex(0xffdf67);
            for(int i=0;i<count;i++)
            {
                float f=i*2f/(count-1)-1;
                float a=f*spread;
                var axis=m.Up*Cos(a)+m.Across*Sin(a);
                float reach=radius*(1-.31f*Abs(f));
                var across=m.Across*Cos(a)-m.Up*Sin(a);
                var tip=center+m.Size*reach*(axis+m.Face*.118f);
                var mid=center+(tip-center)*.56f-m.Size*reach*.29f*m.Face;
                Blade(m,t=>Curve(center,mid,tip,t),across,width,.34f*width,amber,straw,Detail.Solar,seed+i*.7f);
            }
        }

        void Daybreak(AspectMount m,int stage)
        {
            var gold=Hex(0xffb336);
            var white=Hex(0xfff7cc);
            var center=m.At(0,.034f);
            Vector3 Ray(float a)=>m.Up*Cos(a)+m.Across*Sin(a);
            SunFan(m,center,7,.926f,.088f,1.37f,m.Seed);
            if(stage<2)return;
            for(int i=0;i<6;i++)
            {
                float a=(i-2.5f)*.455f;
                var p=center+m.Size*Ray(a)*(.768f+.109f*Cos(a));
                Streak(m,center,p,.023f,white,Detail.Solar,a);
                Spark(m,p,.049f,white,a);
            }
            if(stage<3)return;
            var rim=center+m.Face*.05f*m.Size;
            Halo(m,rim,m.Across*.551f,m.Up*.551f,.019f,gold,0,.16f,PI-.32f,Detail.Solar);
            Halo(m,rim,m.Across*.497f,m.Up*.497f,.012f,white,.26f,.16f,PI-.32f);
            if(stage<4)return;
            var sun=center+m.Size*(m.Up*.244f+m.Face*.066f);
            Orb(m,sun,.226f,gold,Detail.Solar,m.Seed,0,18);
            Orb(m,sun,.586f,gold,Detail.Corona,m.Seed,0,14);
            Halo(m,sun,m.Across*.264f,m.Up*.264f,.016f,white,m.Seed);
            if(stage<5)return;
            // Pinpricks of light chase each other around the rising sun.
            for(int j=0;j<3;j++)
            {
                float k=m.Seed+j*2*PI/3;
                float radius=.264f*m.Size;
                var radial=Ray(k)*radius;
                int start=mesh.Count;
                Spark(m,sun+radial,j==0?.087f:.051f,white,k);
                Revolve(start,radial,Ray(k+.5f*PI)*radius,1.24f);
            }
            for(int j=-3;j<=3;j++)
            {
                var edge=Ray(j*.4567f);
                float d=.95f-.088f*Abs(j);
                var point=center+m.Size*(edge*(d+.193f)+m.Face*.124f);
                Shard(m,point-m.Size*edge*.357f,point,.052f,gold,white,Detail.Solar,j,4,.39f);
                Spark(m,point,.084f,white,j);
            }
        }

        void Starfall(AspectMount m,int stage)
        {
            var gold=Hex(0xffb237);
            var silver=Hex(0xfff1ad);
            // Keep hanging stars above ground on ankles and short tails.
            // The arches lean out from the surface then sag under each bead.
            bool low=m.Root.y<.89f*m.Size;
            float rise=low?.66f:.156f;
            float depth=Min(.96f,Max(.21f,(m.Root.y-.063f)/m.Size+rise));
            int count=stage==1?1:5;
            Vector3 previous=default;
            for(int j=0;j<count;j++)
            {
                float f=count==1?0:(j-2)*.5f;
                float k=m.Seed+j*.745f;
                float fall=depth*(.735f-.283f*Abs(f)+.111f*Cos(j*2.83f));
                Vector3 Chain(float t)
                {
                    float slack=t*(2-t);
                    return m.At(.578f*f*slack,rise*slack+.163f*Sin(PI*t),.245f*slack)
                        +m.Size*(m.Wake*(.243f*slack)+Vector3.down*(fall*t*t));
                }
                Filament(m,Chain,.008f,gold,silver,Detail.Solar,21,k,0,false);
                var star=Chain(1);
                Spark(m,star,.117f-.041f*Abs(f),silver,k);
                Orb(m,star,.039f,gold,Detail.Solar,k);
                if(stage>=3)
                {
                    for(int n=0;n<4;n++)
                    {
                        var p=Chain(.41f+.154f*n);
                        Orb(m,p,n==2?.027f:.016f,gold,Detail.Dew,n+k);
                    }
                    Orb(m,star,.179f,gold,Detail.Corona,k);
                }
                if(stage>=4)
                {
                    float drop=Clamp((star.y-.028f)/m.Size,.03f,.93f);
                    for(int n=0;n<3;n++)
                    {
                        var p=star+m.Size*(.072f*Sin(k+n)*m.Across+.064f*Cos(k+n)*m.Face);
                        Spark(m,p,.035f*(1+.56f*Cos(k+n)),gold,k+n*.37f,drop);
                        Streak(m,p,p+.184f*m.Size*m.Up,.006f,silver,Detail.Scatter,k+n*.37f,drop);
                    }
                }
                if(j>0 && stage>=5)
                {
                    var bend=(star+previous)*.5f-Vector3.up*Min(.16f*m.Size,.55f*star.y);
                    Filament(m,t=>Curve(previous,bend,star,t),.008f,gold,silver,Detail.Orbit,13,k,0,false);
                }
                previous=star;
            }
        }
    }
}
