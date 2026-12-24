using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Coordinates within one side of a surface, measured along its length.
        static Vector3 TrimStation(Slot slot,float t)=>slot switch {
            Slot.Crown=>new Vector3(.44f+.64f*t,1.05f,t),
            Slot.Sides=>new Vector3(.134f+.921f*t,.72f,1.06f),
            Slot.Back=>new Vector3(.87f,.97f,t),
            Slot.Build=>new Vector3(1.016f,.699f,t),
            Slot.Tail=>new Vector3(.84f,.84f,.136f+.886f*t),
            Slot.Neck=>new Vector3(1.08f,.27f,.74f),
            _=>new Vector3(1.08f,.68f,.93f)
        };

        void TrimAspect(AspectMount m,AspectBranch path,int stage)
        {
            var sun=Hex(0xffdc72);
            var cold=Hex(0xa8fbff);
            var green=Hex(0x279654);
            var violet=Hex(0xb27ffb);
            var k=m.Seed;
            var p=m.Root;
            var v=m.Up;
            var u=m.Across;
            var n=m.Face;
            var f=m.Wake;
            var scale=m.Size;
            switch(path)
            {
                case AspectBranch.Phoenix:
                {
                    // Split red and gold barbs follow the grain of the part.
                    var fire=Hex(0xeb2753);
                    for(int j=0;j<2;j++)
                    {
                        var tip=p+scale*((.47f-.22f*j)*v+.82f*f+u*(.18f-.33f*j));
                        var bow=p+scale*(.41f*v+.16f*f+.13f*n);
                        Vector3 Quill(float t)=>Curve(p,bow,tip,t);
                        Blade(m,Quill,u,.106f,.044f,fire,sun,Detail.Plume,k,.046f);
                        Filament(m,t=>Quill(t)+n*(.042f*scale*Sin(t*PI)),.017f,sun,Color.white,Detail.Magma,10,k,.046f);
                        if(stage==5)Orb(m,tip,.027f,sun,Detail.Cinder,k+j,.32f);
                    }
                    break;
                }
                case AspectBranch.Caldera:
                {
                    var rock=Hex(0x24182f);
                    var lava=Hex(0xfe450a);
                    var tip=m.At(.094f,.39f);
                    Shard(m,p,tip,.172f,rock,rock,Detail.Coal,k,5,.69f);
                    Orb(m,tip,.069f,lava,Detail.Magma,k);
                    Orb(m,tip,.26f,lava,Detail.Corona,k);
                    if(stage==5)Orb(m,tip,.038f,sun,Detail.Cinder,k,.42f);
                    break;
                }
                case AspectBranch.Glacier:
                {
                    var blue=Hex(0x1639ae);
                    for(int j=-1;j<=1;j++)
                    {
                        var tip=p+scale*(v*(j==0?.798f:.38f)+u*(j*.31f)+f*.32f);
                        Shard(m,p,tip,j==0?.134f:.092f,blue,cold,Detail.Prism,k+j,5);
                        if(j==0)Spark(m,tip,.092f,cold,k);
                    }
                    break;
                }
                case AspectBranch.Snowfall:
                {
                    var center=m.At(.014f,.36f,.092f);
                    for(int j=0;j<3;j++)
                    {
                        float a=k+j*PI/3;
                        var ray=scale*.31f*(Cos(a)*u+Sin(a)*v);
                        Streak(m,center-ray,center+ray,.041f,cold,Detail.Snow,k,.086f);
                    }
                    Orb(m,center,.095f,Color.white,Detail.Snow,k,.086f);
                    if(stage==5)Orb(m,center,.054f,cold,Detail.Drift,k,.452f);
                    break;
                }
                case AspectBranch.Orchard:
                {
                    var center=m.At(.073f,.201f,.166f);
                    Blade(m,t=>p+scale*t*(.37f*u+.62f*v-.03f*n),u,.168f,.051f,green,Hex(0xbeea5b),Detail.Sap);
                    Filament(m,t=>Vector3.Lerp(p,center,t),.047f,green,green,Detail.Sap,5,0,0,false);
                    Flower(m,center,.397f,k,1);
                    break;
                }
                case AspectBranch.Briar:
                {
                    var point=m.At(.17f,.46f,.25f);
                    Vector3 Hook(float t)=>Curve(p,m.At(-.43f,.72f,.16f),point,t);
                    Blade(m,Hook,v,.123f,.072f,Hex(0x12594b),Hex(0xb53766),Detail.Sap,k);
                    Shard(m,Hook(.52f),m.At(-.43f,.69f,.07f),.09f,green,Hex(0xc6385c),Detail.Sap,k,4,.27f);
                    if(stage>=5)
                    {
                        var dew=Hex(0xd6ff5b);
                        Orb(m,point,.078f,dew,Detail.Sap,k);
                        Orb(m,point,.064f,dew,Detail.Dew,k,.39f);
                        Orb(m,point,.16f,dew,Detail.Glint,k,.39f);
                    }
                    break;
                }
                case AspectBranch.Tempest:
                {
                    Vector3 Wind(float t)=>p+scale*(t*1.31f*f+Sin(PI*t)*(.26f*v+.217f*n*Sin(k+7*t)));
                    Blade(m,Wind,v,.112f,.04f,violet,cold,Detail.Gale,k,.095f,19);
                    Filament(m,Wind,.014f,violet,cold,Detail.Orbit,24,k,.095f);
                    if(stage>=4)Streak(m,Wind(.61f),Wind(.61f)+scale*v*.229f,.018f,cold,Detail.Rain,k,.48f);
                    break;
                }
                case AspectBranch.Lightning:
                {
                    var tip=m.At(.138f,.574f,.116f);
                    Flash(m,p,tip,k,false);
                    Shard(m,tip-v*(.107f*scale),tip+v*(.124f*scale),.098f,violet,cold,Detail.Prism,k,4,.39f);
                    if(stage==5)Spark(m,tip,.109f,cold,k);
                    break;
                }
                case AspectBranch.Aurora:
                {
                    // Slim streamers curl off the vanes behind the main veil.
                    Vector3 Silk(float t)=>p+scale*(2.36f*t*f+Sin(PI*t)*(.294f*v+.233f*n*Sin(9*t+k)));
                    Blade(m,Silk,v,.183f,.063f,PolarLight(k),PolarLight(k+.45f),Detail.Aurora,k,.129f,25);
                    Filament(m,t=>Silk(t)+v*(.144f*scale*Sin(t*PI)),.022f,cold,violet,Detail.AuroraEdge,27,k,.129f);
                    if(stage==5)Spark(m,Silk(.693f),.092f,cold,k,.41f);
                    break;
                }
                case AspectBranch.Eclipse:
                {
                    var center=m.At(0,.297f,.084f);
                    Vector3 Arc(float t)
                    {
                        float a=1.43f+4.786f*t+.51f*Sin(k);
                        return center+.26f*scale*(u*Cos(a)+v*Sin(a));
                    }
                    Blade(m,Arc,u,.073f,.056f,violet,cold,Detail.Night,k,0,18);
                    Spark(m,center,.103f,Color.white,k);
                    break;
                }
                case AspectBranch.Daybreak:
                {
                    SunFan(m,p,3,.731f,.091f,.61f,k);
                    Spark(m,p+scale*.731f*(v+.118f*n),.104f,sun,k);
                    break;
                }
                case AspectBranch.Starfall:
                {
                    float depth=Clamp((p.y-.1f)/scale,.1f,.73f);
                    var pendant=p+scale*(.38f*n+.196f*f-Vector3.up*depth);
                    Filament(m,t=>Curve(p,m.At(.127f,.29f,.396f),pendant,t),.017f,sun,Color.white,Detail.Solar,13,k,0,false);
                    Spark(m,pendant,.122f,sun,k);
                    if(stage==5)Spark(m,pendant,.085f,sun,k,.56f*depth);
                    break;
                }
            }
        }
    }
}
