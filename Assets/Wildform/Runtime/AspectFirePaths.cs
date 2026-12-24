using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void Phoenix(AspectMount m,int stage)
        {
            // The rachis bows away from the socket. Each barb is swept
            // backwards along that bend, leaving gaps between the tips.
            var coral=Hex(0xff3851);
            var gold=Hex(0xffbb27);
            var cream=Hex(0xfff5af);
            void Plume(int j,bool lining)
            {
                float k=m.Seed+.91f*j+(lining?2.04f:0);
                float f=j/(lining?2.5f:2);
                float span=(lining?.66f:1.21f)*(1-.26f*Abs(f));
                var tilt=(m.Up+.91f*f*m.Across).normalized;
                var across=(m.Across-.91f*f*m.Up).normalized;
                Vector3 Shaft(float t)
                {
                    var bow=m.Wake*(.435f*t*t+.12f*Sin(5*t));
                    bow+=m.Face*((lining?.176f:-.067f)*Sin(2.46f*t)+.058f*Cos(k)*t*t);
                    return m.Root+m.Size*(span*(tilt*t+bow)-.063f*m.Up);
                }
                float w=lining?.112f:.155f;
                Blade(m,Shaft,across,w,.40f*w,lining?Hex(0x8b164c):Hex(0xd52b2e),
                    lining?coral:gold,Detail.Plume,k,.054f,25);
                Filament(m,t=>Shaft(t)+m.Face*m.Size*(.383f*w*Sin(PI*t)),.013f,gold,cream,Detail.Magma,22,k,.054f);
                if(stage>=3 && !lining)
                    for(int n=0;n<5;n++)
                    for(int s=-1;s<=1;s+=2)
                    {
                        float q=.132f+.119f*n;
                        float reach=(.187f-.013f*n)*s;
                        Blade(m,t=>Shaft(q+.296f*t)+m.Size*(across*(t*reach)+m.Face*(.042f*Sin(PI*t))),
                            across,.035f,.013f,coral,gold,Detail.Plume,k+.22f*n,.028f,8);
                    }
                if(stage<5 || lining)return;
                Vector3 Tip(float t)=>Shaft(.72f+.28f*t)+m.Size*(m.Wake*(.34f*t*t)+tilt*.22f*t);
                Blade(m,Tip,across,.068f,.044f,gold,cream,Detail.Flame,k,.071f);
                for(int n=0;n<3;n++)
                {
                    var p=Tip(.71f+n*.135f)+across*(.083f*m.Size*Sin(k+n));
                    Orb(m,p,.021f,cream,Detail.Cinder,k+n*.49f,.22f);
                }
                Orb(m,Tip(.54f),.147f,gold,Detail.Corona,k);
                // The outermost barbs leave a thin, fading tongue of fire.
                if(Abs(j)==2)
                {
                    Vector3 Stream(float t)=>Tip(.58f+.42f*t)+m.Size*
                        (.78f*t*m.Wake+(.112f*Sin(9*t)+.17f*t)*m.Up+.12f*Sin(6*t)*m.Face);
                    Blade(m,Stream,m.Up,.087f,.031f,gold,coral,Detail.Gale,k,.12f,23);
                    Filament(m,Stream,.014f,cream,gold,Detail.Orbit,23,k,.12f);
                }
            }
            Plume(0,false);
            if(stage>=2)for(int j=1;j<=2;j++){Plume(j,false);Plume(-j,false);}
            if(stage>=4)for(int j=-2;j<=2;j++)Plume(j,true);
            Orb(m,m.At(0,.19f),.383f,gold,Detail.Corona,m.Seed);
        }

        void Caldera(AspectMount m,int stage)
        {
            var basalt=Hex(0x1b1328);
            var stone=Hex(0x614052);
            var ember=Hex(0xff5015);
            var light=Hex(0xffd343);
            for(int i=0;i<7;i++)
            {
                float a=i*PI*2/7;
                var side=m.Across*Cos(a)+m.Face*Sin(a);
                var basePoint=m.At(0,-.106f)+m.Size*.069f*side;
                var lip=m.At(0,.24f+.118f*Cos(a*3+.5f))+.259f*m.Size*side;
                Shard(m,basePoint,lip,.12f,basalt,stone,Detail.Coal,a,5,.83f);
                if(stage>=2)
                    Streak(m,basePoint,lip+.027f*m.Size*side,.017f,ember,Detail.Magma,a);
            }
            var well=m.At(0,.18f);
            if(stage<2)return;
            Orb(m,well,.191f,ember,Detail.Magma,m.Seed,0,13);
            Orb(m,well,.458f,ember,Detail.Corona,m.Seed);
            if(stage<3)return;
            for(int j=0;j<(stage>=4?7:3);j++)
            {
                float k=m.Seed+j*2.39996f;
                var side=m.Across*Cos(k)+m.Face*Sin(k);
                float rise=.73f+.243f*Cos(5.28f*j)+.163f*Sin(k);
                Vector3 Jet(float t)=>well+m.Size*(rise*m.Up*(t*(2.28f-1.27f*t))+side*(.41f*t*t+.024f*Sin(7*t)));
                Filament(m,Jet,.023f+.023f*Cos(3.1f*j)*.46f,light,ember,Detail.Magma,21,k,.027f);
                if(stage>=4)
                {
                    var drop=Jet(1);
                    Orb(m,drop,.041f,light,Detail.Dew,k,.52f);
                    Orb(m,drop,.116f,ember,Detail.Glint,k,.52f);
                    Orb(m,Jet(.59f),.018f,light,Detail.Cinder,k,.147f);
                }
                if(stage>=5 && j%2==0)
                {
                    var p=Jet(.917f)+side*.199f*m.Size;
                    Shard(m,p-m.Up*.123f*m.Size,p+side*.137f*m.Size,.086f,basalt,stone,Detail.Coal,k,5,.73f,.083f);
                }
            }
        }
    }
}
