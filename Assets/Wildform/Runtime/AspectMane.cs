using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void FlowAspect(Aspect aspect,Func<float,Vector3> path,Func<float,Skin> skin,
            int row,int index,int s,float size,float wave)
        {
            float k=Power(Trait.FlowMane);
            float seed=index*2.417f+row;
            float w=size*(.84f+.47f*k);
            Vector3 Stream(float t)
            {
                var p=path(t);
                float curl=Sin(6.81f*t+seed);
                float wind=k*t*t*(HasSlot(Slot.Sides)?.22f:.74f);
                return aspect switch {
                    Aspect.Fire=>p+new Vector3(.09f*s,.71f+.16f*wave,.28f)*k*t,
                    Aspect.Frost=>Vector3.Lerp(p,Vector3.Lerp(path(0),path(1),t),.48f*k),
                    Aspect.Bloom=>p+new Vector3(.179f*curl*s,.227f*wave,.34f)*k*t,
                    Aspect.Moon=>p+new Vector3(.05f*curl*s,.47f*Sin(5.21f*t+seed),1.12f)*wind,
                    _=>p+new Vector3(.08f*s,.29f+.28f*wave,.96f)*wind
                };
            }
            if(aspect==Aspect.Fire)
            {
                Blaze(Stream,skin,Vector3.forward,.92f*w,k,seed,1,false);
                return;
            }
            if(aspect==Aspect.Bloom)
            {
                // Wind a runner around the main stem. Leaves alternate at the
                // nodes and are skinned to the same lock as their petiole.
                Thread(Stream,skin,.34f*w,Deep(aspect),Mid(aspect),Detail.Leaf,26,.77f);
                if(index%2==0)
                    Thread(t=>Stream(t)+w*.28f*(1-.71f*t)*new Vector3(s*Cos(13*t),0,Sin(13*t)),
                        skin,w*.121f,Mid(aspect),Light(aspect),Detail.Inlay,31);
                int count=1+genes.AspectRank(Trait.FlowMane)/2;
                for(int j=0;j<count;j++)
                {
                    float u=.271f+.563f*j/Max(1,count-1);
                    var p=Stream(u);
                    var end=Stream(Min(1,u+.16f))+w*new Vector3(s*.78f,-1.23f,.91f*(j%2==0?1:-1));
                    Vector3 Leaf(float t)=>Curve(p,p+new Vector3(s*.123f,.061f,0),end,t);
                    Vane(aspect,Leaf,_=>skin(u),Vector3.forward,.521f*w,.102f*w,k,seed,.021f*k,false,null,12,10);
                }
                if((index+row)%4==0)
                    Daisy(Stream(.83f)+Vector3.right*s*w*.57f,new Vector3(s,.43f,-.71f),w*.76f,skin(.83f),seed);
                return;
            }
            Vane(aspect,Stream,skin,Vector3.forward,w,w*.37f,k,seed,aspect==Aspect.Moon?.083f*k:0,
                aspect==Aspect.Moon && row!=2,null,25,14);
            if(aspect==Aspect.Sun || aspect==Aspect.Moon)
                Thread(t=>Stream(t)+Vector3.right*s*w*.29f*Sin(PI*t),skin,w*.104f,
                    Light(aspect),Mid(aspect),Detail.Inlay,21);
        }

        void Thunderhead(float rank)
        {
            // A contiguous high bank follows the poll, then rolls over the
            // shoulders. The outer wisps can peel away from the moving neck.
            const Trait part=Trait.FlowMane;
            float k=Power(part);
            int first=mesh.Count;
            bool wingsHere=HasSlot(Slot.Sides);
            float from=HasSlot(Slot.Crown)?-.119f:Occiput;
            float to=wingsHere?.075f:.35f;
            int stage=genes.AspectRank(part);
            float radius=(.223f+.16f*rank)*(.41f+.74f*k)*Ease(-.09f,.54f,k);
            float run=(.31f+.53f*rank)*(.33f+.9f*k)*(wingsHere?.43f:1);
            int sections=3+genes[part]+stage/2;
            var source=Reshape(Surface(from,PI*.5f));
            // A narrow leading bank follows the actual spine under the
            // billows, even at the first rank on a very long neck.
            to+=genes[Modifier.HairCoverage]*.009f;
            radius*=Sqrt(genes.Scale(Modifier.HairVolume));
            run*=genes.Scale(Modifier.HairLength)*(1+.035f*genes[Modifier.HairFlow]);
            float Along(float t)=>Lerp(from,to,t);
            Vector3 Bank(float t)=>Reshape(Surface(Along(t),PI*.5f))+Vector3.up*(radius*.28f);
            mesh.Tube(Bank,t=>new Vector2(1,.71f)*radius*Pow(Max(0,Sin(PI*t)),.319f),
                _=>Deep(Aspect.Storm),t=>Backbone(Along(t)),Finish.Petal,36,16,Vector3.right);
            DetailRange(first,Detail.Nimbus,1.4f,radius*.061f*k);
            for(int i=0;i<sections;i++)
            {
                float u=i/(float)(sections-1);
                float z=Lerp(from,to,u);
                var start=Reshape(Surface(z,PI*.5f));
                var anchor=Backbone(z);
                int parent=anchor.T<.5f?anchor.A:anchor.B;
                int joint=Joint("Rolling cloud "+i,start,parent);
                maneLocks.Add((joint,u,0,-1,-1));
                Skin Drift(float t)=>new Skin(parent,joint,Ease(0,.86f,t));
                float h=radius*(.63f+.133f*Cos(u*8.19f)+.64f*Sin(PI*u));
                var center=start+new Vector3(0,h*(.61f+.4f*Sin(PI*u)),run*u*.94f);
                Cloud(start,new Vector3(h*.92f,h*.72f,h+.43f*run*u),anchor,2*u,k);
                Cloud(center,new Vector3(h*1.08f,.991f*h,h+.239f*k),Drift(.58f),u*4,k);
                for(int s=-1;s<=1;s+=2)
                {
                    var side=Vector3.right*s;
                    var c=center+side*h*.84f+Vector3.up*(h*(.37f*Sin(i*3.9f)-.42f));
                    var lobe=new Vector3(h*.754f,h*.753f,h*1.21f);
                    Cloud(c,lobe,Drift(.72f),u*4+s*.39f,k);
                    if(i%3==1 && stage>=2)
                    {
                        Vector3 Spiral(float t)
                        {
                            float theta=t*(2.76f+.093f*genes[Modifier.HairCurl])*PI;
                            float r=h*(.059f+.923f*t);
                            return c+side*h*(.769f-.48f*t*t)+
                                new Vector3(0,Sin(theta)*r,Cos(theta)*r+.37f*t*t);
                        }
                        Thread(Spiral,_=>Drift(.72f),h*.162f,Hex(0x6045ad),Hex(0xc9d6ff),Detail.Blossom,42,.68f);
                    }
                    if(i%2==1 && !wingsHere && stage>=3)
                    {
                        Vector3 Wisp(float t)=>c+new Vector3(s*h*.31f*t,h*(.46f*Sin(5*t)-.29f*t),run*1.13f*t);
                        Vane(Aspect.Storm,Wisp,Drift,Vector3.up,.52f*h,.39f*h,k,i,.057f*k,false,t=>1-t);
                    }
                    if(i%3==0 && i>0 && (stage>=4 || stage==3 && i==3))
                    {
                        Vector3 Bolt(float t)
                        {
                            float zig=t<.4f?1.13f*t:t<.52f?Lerp(.452f,-.21f,(t-.4f)/.12f):1.47f*t-.974f;
                            return c+side*h*(.87f+.259f*t)+h*new Vector3(0,.48f-1.84f*t,zig-.34f);
                        }
                        Thread(Bolt,_=>Drift(.72f),h*.084f,Light(Aspect.Storm),Hex(0xefeaff),Detail.Bolt,25,1,i);
                    }
                }
            }
            Bud(part,first,source);
        }
    }
}
