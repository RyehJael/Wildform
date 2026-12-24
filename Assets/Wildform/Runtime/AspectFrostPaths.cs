using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void Glacier(AspectMount m,int stage)
        {
            var blue=Hex(0x174db1);
            var aqua=Hex(0x3ee0fa);
            var pearl=Hex(0xd6ffff);
            void Spire(int j,bool baseRow)
            {
                float angle=.46f*j;
                float size=baseRow?.43f+.094f*Cos(j*6.76f):j==0?1.09f:.79f;
                var axis=m.Up*Cos(angle)+m.Across*Sin(angle);
                var width=m.Across*Cos(angle)-m.Up*Sin(angle);
                var a=m.At(.07f*j,-.121f,baseRow?.098f:-.014f);
                var b=a+m.Size*size*(axis+(baseRow?.35f:.097f*Sin(j*1.3f))*m.Face);
                float radius=baseRow?.086f:j==0?.179f:.119f;
                Shard(m,a,b,radius,baseRow?aqua:blue,pearl,Detail.Prism,angle);
                if(stage<3 || baseRow)return;
                for(int q=0;q<3;q++)
                {
                    float along=.32f+.119f*q;
                    Vector3 Seam(float x,float y)=>Vector3.Lerp(a,b,along+y)+
                        radius*m.Size*(.92f*m.Face+width*x);
                    var p=Seam(-.82f,-.056f);
                    var v=Seam(-.17f,.043f);
                    var w=Seam(.36f,.004f);
                    Streak(m,p,v,.009f,pearl,Detail.Orbit,q);
                    Streak(m,v,w,.008f,aqua,Detail.Orbit,q);
                    Streak(m,w,Seam(.87f,.111f),.012f,pearl,Detail.Orbit,q);
                }
                Spark(m,b,.083f,pearl,m.Seed+j);
            }
            Spire(0,false);
            if(stage>=2){Spire(-1,false);Spire(1,false);}
            if(stage>=4)for(int i=-2;i<=2;i++)Spire(i,true);
            if(stage<5)return;
            for(int j=0;j<9;j++)
            {
                float t=(j+.5f)*PI/9;
                var p=m.At(.81f*Cos(t),.27f+.91f*Sin(t),.29f*Sin(3*t));
                var axis=(m.Up*Sin(t)+m.Across*Cos(t))*(.096f+.05f*Cos(j*3))*m.Size;
                Shard(m,p-axis,p+axis,.048f,aqua,pearl,Detail.Prism,j+.77f,5,.5f,.064f);
                if(j%2==0)
                    Blade(m,u=>p-axis+m.Size*(m.Wake*(.56f*u)+m.Up*(.081f*Sin(7*u)-.39f*u)),
                        m.Across,.062f,.04f,pearl,aqua,Detail.Mist,j,.046f,17);
            }
        }

        void Snowfall(AspectMount m,int stage)
        {
            var ice=Hex(0x90eaff);
            var white=Hex(0xf2ffff);
            void Flake(Vector3 p,float size,float turn,bool fern)
            {
                var u=m.Across;
                var v=m.Up;
                for(int i=0;i<6;i++)
                {
                    float angle=turn+i*PI/3;
                    var axis=u*Cos(angle)+v*Sin(angle);
                    var side=v*Cos(angle)-u*Sin(angle);
                    var radius=size*m.Size;
                    var end=p+axis*radius;
                    Shard(m,p,end,.073f*size,ice,white,Detail.Snow,turn,4,.84f);
                    if(!fern)continue;
                    for(int j=0;j<2;j++)
                    for(int s=-1;s<=1;s+=2)
                    {
                        var start=p+axis*radius*(.34f+j*.29f);
                        var tip=start+radius*(axis*.186f+side*(s*(.266f-j*.081f)));
                        Streak(m,start,tip,.049f*size,white,Detail.Snow,turn);
                    }
                    Orb(m,end,size*.05f,ice,Detail.Snow,turn);
                }
                Orb(m,p,size*.18f,white,Detail.Snow,turn);
                Orb(m,p,size*.83f,ice,Detail.Corona,turn);
            }
            var center=m.At(0,.576f);
            Flake(center,.466f,.53f,stage>=2);
            if(stage<3)return;
            for(int j=0;j<(stage>=5?2:1);j++)
            {
                int first=mesh.Count;
                float k=m.Seed+j*PI;
                Vector3 Spiral(float u)
                {
                    float angle=u*9.96f+k;
                    float radius=.18f+.54f*Sin(u*PI*.78f);
                    return m.At(radius*Cos(angle),.017f+u*1.035f,.69f*radius*Sin(angle));
                }
                Filament(m,Spiral,.012f,ice,white,Detail.Orbit,47,k,.051f);
                for(int i=0;i<17;i++)
                {
                    float t=(i+.5f)/17;
                    var p=Spiral(t)+m.Up*(.107f*m.Size*Cos(i*4.1f));
                    Orb(m,p,.011f+.015f*Abs(Sin(i*1.7f)),white,Detail.Drift,k+i*.26f,.23f);
                    if(stage>=4 && i%6==4)Flake(p,.134f+.037f*Sin(i),k+i,stage>=5);
                }
                Whirlpool(first,m,.69f,.742f);
            }
        }
    }
}
