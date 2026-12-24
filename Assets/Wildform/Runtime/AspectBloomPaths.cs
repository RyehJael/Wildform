using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void Flower(AspectMount m,Vector3 center,float radius,float phase,int stage)
        {
            var dusk=Hex(0xb11265);
            var pink=Hex(0xff70a1);
            var blush=Hex(0xffcec3);
            var gold=Hex(0xffdc56);
            var normal=(m.Face+.361f*m.Up+.194f*Sin(phase)*m.Across).normalized;
            var x=Vector3.Cross(normal,m.Up).normalized;
            var y=Vector3.Cross(x,normal);
            int layers=stage>=4?3:1;
            float size=m.Size*radius;
            for(int row=0;row<layers;row++)
            for(int j=0;j<5;j++)
            {
                float turn=phase+row*.619f+2*PI*j/5;
                var outwards=Cos(turn)*x+Sin(turn)*y;
                var side=Vector3.Cross(normal,outwards);
                float breadth=1-.21f*row;
                Vector3 Petal(float t)
                {
                    float cup=(.33f+.061f*Sin(turn*2))*t*t+.17f*row*t-.143f*Sin(PI*t);
                    return center+size*(outwards*t*breadth+normal*cup+.057f*side*Sin(t*4.6f));
                }
                Blade(m,Petal,side,radius*.435f*breadth,.107f*radius,row==0?dusk:pink,
                    Mix(pink,blush,.48f+.37f*Cos(2*turn)),Detail.Petal,turn,.028f*radius,10);
            }
            Orb(m,center+normal*.148f*size,radius*.214f,gold,Detail.Solar,phase);
            if(stage<2)return;
            for(int n=0;n<8;n++)
            {
                float k=phase+2.4f*n;
                var tip=center+size*(.263f*(x*Cos(k)+y*Sin(k))+normal*(.48f+.103f*Cos(k*3)));
                Streak(m,center,tip,.027f*radius,gold,Detail.Solar,k);
                Orb(m,tip,radius*.057f,Hex(0xfff19f),Detail.Solar,k,0,6);
            }
        }

        void Orchard(AspectMount m,int stage)
        {
            var wood=Hex(0x722143);
            var jade=Hex(0x177c55);
            var green=Hex(0xb2ef60);
            Vector3 Main(float t)=>m.At(.124f*Sin(t*5),-.079f+.663f*t,.071f*Sin(t*7));
            Filament(m,Main,.036f,wood,jade,Detail.Sap,18,m.Seed,0,false);
            Flower(m,Main(1),.359f,m.Seed,stage);
            if(stage<3)return;
            for(int j=-1;j<=1;j+=2)
            {
                float k=m.Seed+1.3f*j;
                var p=Main(j==1?.41f:.68f);
                var tip=m.At(.467f*j,.54f+.17f*j,.073f*Cos(k));
                Vector3 Stem(float t)=>Curve(p,p+m.Size*(.39f*j*m.Across-.016f*m.Up),tip,t);
                Filament(m,Stem,.024f,wood,jade,Detail.Sap,11,k,0,false);
                Flower(m,tip,.226f,k,stage);
                for(int n=0;n<2;n++)
                {
                    var start=Stem(.33f+.19f*n);
                    var end=start+m.Size*(m.Across*(.271f*j)+m.Up*(n==0?-.216f:.24f)-m.Face*.084f);
                    var mid=(start+end)*.5f+m.Up*.171f*m.Size;
                    Blade(m,t=>Curve(start,mid,end,t),m.Up,.096f,.027f,jade,green,Detail.Sap,k,.021f);
                }
            }
            if(stage<5)return;
            for(int n=0;n<19;n++)
            {
                float k=m.Seed+2.39996f*n;
                var p=m.At(.76f*Cos(k),.628f+.34f*Sin(2*k),.43f*Sin(k));
                float travel=Min(.9f,Max(.08f,(p.y-.045f)/m.Size));
                Blade(m,t=>p+m.Size*(.081f*t*m.Across+.067f*Sin(3.8f*t+k)*m.Up),
                    m.Face+Cos(k)*m.Up,.036f,.011f,Hex(0xe63d85),Hex(0xffcac5),Detail.Drift,k,travel,6);
            }
        }

        void Briar(AspectMount m,int stage)
        {
            var bark=Hex(0x30183c);
            var leaf=Hex(0x10634c);
            var hook=Hex(0xc0576a);
            var venom=Hex(0xcaff27);
            for(int j=0;j<(stage>=3?2:1);j++)
            {
                float side=j==0?1:-1;
                float height=j==0?1:.736f;
                Vector3 Tendril(float t)
                {
                    if(t<.47f)
                    {
                        float u=t/.47f;
                        return m.At(.234f*side*Sin(u*1.57f),height*(.91f*u-.091f),side*.136f*Sin(2*PI*u));
                    }
                    float a=(t-.47f)*9.82f;
                    float r=.374f-.221f*Ease(.47f,1,t);
                    return m.At(side*(r*Cos(a)-.14f),height*(.819f+r*Sin(a)),side*.095f*Sin(a));
                }
                int start=mesh.Count;
                mesh.Tube(Tendril,t=>Vector2.one*(.083f*m.Size*Pow(1-t,.619f)),
                    t=>Mix(bark,t>.89f?hook:leaf,t),_=>m.Joint,Finish.Petal,42,8,m.Face,.073f);
                DetailRange(start,Detail.Sap,j);
                if(stage<2)continue;
                for(int n=0;n<10;n++)
                {
                    float u=.127f+.083f*n;
                    var p=Tendril(u);
                    var tangent=(Tendril(u+.01f)-Tendril(u-.01f)).normalized;
                    var away=(side*Vector3.Cross(m.Face,tangent)+m.Face*(.51f*Sin(1.75f*n))).normalized;
                    float scale=.189f*(1-.65f*u);
                    var tip=p+m.Size*scale*(away-tangent*.63f);
                    var mid=p+m.Size*scale*(away*.94f+tangent*.23f);
                    int root=mesh.Count;
                    mesh.Tube(t=>Curve(p,mid,tip,t),t=>Vector2.one*(m.Size*scale*(1-t)*.389f),
                        t=>Mix(bark,hook,t),_=>m.Joint,Finish.Petal,7,6);
                    DetailRange(root,Detail.Petal,n);
                    if(stage>=4 && n%3==0)
                    {
                        var q=p+(.273f*away+.18f*tangent)*m.Size;
                        Blade(m,t=>Curve(p,q+.061f*m.Up*m.Size,q,t),tangent,.086f,.024f,
                            leaf,Hex(0x8db441),Detail.Sap,n,.022f);
                    }
                    if(stage>=5 && n%3==1)
                    {
                        Orb(m,tip,.035f,venom,Detail.Sap,n);
                        Orb(m,tip,.12f,venom,Detail.Corona,n);
                        Orb(m,tip,.022f,venom,Detail.Scatter,n*.219f,.286f);
                    }
                }
            }
        }
    }
}
