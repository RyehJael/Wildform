using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void MagicTuft(Func<float,Vector3> path)
        {
            bool fire=Has(Branch.FlameTail);
            float rank=fire?L(Branch.FlameTail):L(Branch.FrostTail);
            float size=.461f+.813f*rank;
            int count=fire?14:9;
            var seat=path(.966f);
            if(fire)flameJoints=new int[count];
            int first=mesh.Count;
            for(int i=0;i<count;i++)
            {
                float a=i*2.39996f;
                float f=Sqrt(i/(float)count);
                float h=size*(1.163f-.66f*f+.119f*Sin(i*4.187f));
                float w=size*(.224f-.129f*f);
                var axis=RadialBlade(a);
                var rootPoint=seat+axis*(.079f*f*size);
                int joint=fire?flameJoints[i]=Joint("Flame "+i,rootPoint,tail[^1]):tail[^1];
                Skin Binding(float t)=>new Skin(tail[^1],joint,Ease(.019f,.474f,t));
                if(fire)
                {
                    Vector3 Blaze(float t)
                    {
                        float trail=.336f*t+.084f*Sin(6.19f*t+a);
                        var bend=axis*(.224f*Sin(PI*t)+.15f*t)*f;
                        return rootPoint+Vector3.up*(h*t)+size*(bend+
                            new Vector3(.101f*Sin(PI*t*2.25f+a)*t,0,trail*t));
                    }
                    mesh.Tube(Blaze,t=>new Vector2(w,.74f*w)*Pow(1-t,.769f)*(.71f+.873f*Sin(t*PI)),
                        t=>Mix(Mix(Hex(0xfff48d),Hex(0xff8117),Ease(.041f,.621f,t+.21f*f)),
                            Hex(0xef2410),Ease(.511f,.946f,t)),Binding,Finish.Flame,23,13,Vector3.right,.061f);
                    if(i%2==0)
                        mesh.Oval(Blaze(1)+new Vector3(0,.177f*size,0),new Vector3(.021f,.057f,.023f)*size,
                            Hex(0xffb932),joint,Finish.Flame,default,8,7);
                }
                else
                {
                    var end=seat+h*(Vector3.up+Vector3.forward*.369f)+axis*(.646f*f*size);
                    var shade=Mix(Hex(0x192d87),Colors.Ink,.183f);
                    mesh.Tube(t=>Vector3.Lerp(rootPoint,end,t),t=>Vector2.one*w*(.72f+.37f*t)*
                            Min(1,(1-t)/.318f),_=>shade,Binding,Finish.Luminous,13,6,Vector3.right,0,
                        (t,angle)=>Mix(Mix(shade,Hex(0x55cfff),Ease(.062f,.711f,t)),
                            Hex(0xeaffff),Max(.417f+.318f*Cos(angle*3),Ease(.72f,1,t))));
                }
            }
            Bud(Trait.TuftTail,first,seat);
        }

        // Fluted brackets emerge in alternating tiers along the back. The
        // upper concentric color bands roll under the lip into radial gills.
        void Shelves()
        {
            float rank=L(Branch.FungalPlates);
            var element=genes.AspectOf(Trait.Plates);
            float power=Power(Trait.Plates);
            bool narrow=HasSlot(Slot.Sides);
            float span=Max(.41f,TailJoin()-.315f);
            // Grow the shelf as well as the row count on very long trunks.
            // Keep four samples per gill when the rows become small on screen.
            int rows=Max(3,RoundToInt((stretch<=11?span:span-stretch+DetailSpan)/.412f));
            int gills=rows<=32?22:15;
            int radial=gills*4,rings=rows<=32?30:18;
            float step=span/rows;
            for(int row=0;row<rows;row++)
            {
                float z=Slide(.141f+step*(row+.5f),Modifier.BackPosition);
                float u=(row+.5f)/rows;
                int sign=row%2==0?1:-1;
                var socket=Surface(z,PI*.5f-sign*(narrow?.096f:.223f));
                float size=(.538f+.462f*rank)*(.76f+.27f*Sin(PI*u));
                float h=(.214f+.228f*Sin(PI*u)+.068f*sign)*size;
                float w=(narrow?.314f:.567f)*size;
                var top=socket+new Vector3(sign*.34f*w,h,0);
                int first=mesh.Count;
                var skin=Backbone(z);
                Color cream=Mix(Colors.Belly,Hex(0xffcf87),.68f);
                Color rust=Mix(Hex(0xa7223c),Colors.Ink,.196f);
                mesh.Tube(t=>Vector3.Lerp(socket-Vector3.up*.094f,top,t),
                    t=>new Vector2(1,.824f)*size*(.092f+.061f*Pow(2*t-1,2)),
                    t=>Mix(Colors.Base,cream,Ease(.19f,.821f,t)),_=>skin,Finish.Petal,10,15);
                BlendSocket(first,.109f);
                for(int j=0;j<=rings;j++)
                {
                    float t=j/(float)rings;
                    float r=Sin(t*PI);
                    bool underside=t<.5f;
                    int start=mesh.Count;
                    for(int i=0;i<radial;i++)
                    {
                        float a=2*PI*i/radial;
                        float gill=.5f+.5f*Cos(gills*a+.649f*r);
                        float flute=1+.052f*r*Sin(7*a+row)+.041f*r*Sin(5*a);
                        float y=underside?-.094f*Cos(PI*t)-.036f*gill*r:
                            .171f*Pow(Clamp01(-Cos(PI*t)),.818f);
                        y+=r*(.036f*Sin(4*a+row)+.088f*sign*Cos(a));
                        if(element!=Aspect.None)
                        {
                            flute+=power*Fluting(element,t,a);
                            y+=power*(element switch {
                                Aspect.Fire=>.31f*(1-r),Aspect.Frost=>.16f*r*Abs(Cos(3*a)),
                                Aspect.Bloom=>.22f*Sin(5*a)*r,Aspect.Storm=>.12f*r*Sin(3*a),
                                Aspect.Moon=>.32f*r*Cos(a),_=>.15f*r*Cos(11*a)
                            });
                        }
                        var p=top+new Vector3(w*r*flute*Cos(a),y*size,step*.622f*r*flute*Sin(a));
                        float band=.5f+.5f*Cos(23*r+.59f*Sin(5*a));
                        Color c=underside?Mix(Hex(0xa05039),cream,.31f+.661f*gill):
                            Mix(rust,Hex(0xff8440),.244f+.53f*band);
                        c=Mix(c,cream,Ease(.926f,.998f,r));
                        mesh.Point(p,c,skin,Finish.Petal);
                    }
                    if(j>0)mesh.Band(start-radial,radial,true);
                }
                Bud(Trait.Plates,first,socket);
            }
        }
    }
}
