using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Apply the same edge and hook to upper and lower mandibles. The
        // nares, lips and nail all use this function before jaw articulation.
        Vector3 AspectBill(Vector3 v,float t,float angle,bool lower)
        {
            const Trait part=Trait.Beak;
            var a=genes.AspectOf(part);
            if(a==Aspect.None)return v;
            float power=Power(part);
            float k=power*Ease(.04f,.45f,t);
            float swell=Sin(PI*t);
            float cheek=Abs(Cos(angle));
            float ridge=Abs(Sin(angle));
            float side=lower?-1:1;
            float flute=a switch {
                Aspect.Fire=>.32f*Sin(15*t+2*ridge),Aspect.Frost=>.19f*Cos(6*angle),
                Aspect.Bloom=>.44f*swell-.37f*t,Aspect.Storm=>.26f*Sin(t*PI*5),
                Aspect.Moon=>-.42f*Sin(PI*t),_=>.289f*Cos(4*angle)
            };
            float hook=a switch {
                Aspect.Fire=>.131f*t*t,Aspect.Frost=>-.072f*t*t,
                Aspect.Bloom=>.127f*swell,Aspect.Storm=>.062f*Sin(3*PI*t),
                Aspect.Moon=>-.27f*t*t+.094f*swell,_=>.068f*Sin(2*PI*t)
            };
            v.x*=1+k*flute;
            v.y+=k*(hook+.123f*side*swell*ridge*(1-cheek)*(.71f+flute));
            v.z*=1+k*(a==Aspect.Frost?.42f:a==Aspect.Moon?.33f:.179f);
            return v;
        }

        void BillInlays(Func<float,float,bool,Vector3> surface)
        {
            var a=genes.AspectOf(Trait.Beak);
            if(a==Aspect.None)return;
            float k=Power(Trait.Beak);
            for(int s=-1;s<=1;s+=2)
            {
                float angle=s<0?-PI+.99f:-.99f;
                Vector3 Edge(float t)=>surface(.21f+t*.773f,angle+.396f*Sin(PI*t)*s,false);
                Thread(Edge,_=>head,.021f*k+.009f,Mid(a),Light(a),a==Aspect.Storm?Detail.Bolt:Detail.Inlay);
                if(a==Aspect.Fire)
                    Blaze(t=>Edge(t)+Vector3.up*t*.083f*k,_=>head,Vector3.up,.067f*k,k,s,1,false);
                if(a==Aspect.Bloom)
                {
                    for(int j=0;j<4;j++)
                    {
                        float u=.27f+.093f*j;
                        Thread(t=>surface(u+.212f*t,Lerp(-PI*.5f,angle,t),false),
                            _=>head,.012f,Light(a),Mid(a),Detail.Inlay,10);
                    }
                }
            }
        }

        void AspectNose(Trait part,Vector3 seat,float r)
        {
            var a=genes.AspectOf(part);
            float k=Power(part);
            bool button=part==Trait.ButtonSnout;
            float size=r*(.64f+.46f*k);
            var tip=seat+Vector3.back*size*(button?.383f:.39f);
            if(a==Aspect.Bloom)
            {
                if(button)Daisy(tip,Vector3.back,size*.789f,head,PI*.5f);
                else
                    for(int s=-1;s<=1;s+=2)
                    {
                        var side=Vector3.right*s;
                        Vector3 Leaf(float t)=>tip+size*(side*t*1.64f+Vector3.forward*t*t*.711f+
                            Vector3.up*(.29f*Sin(t*PI)+.318f*t));
                        Vane(a,Leaf,_=>head,Vector3.up,size*.516f,size*.18f,k);
                    }
            }
            else if(a==Aspect.Fire)
            {
                for(int s=-1;s<=1;s+=2)
                    Blaze(t=>seat+size*new Vector3(s*(.29f+1.29f*t),.397f*t+.66f*t*t,
                        -.29f+1.384f*t*t),_=>head,Vector3.up,.373f*size,k,s,2,false);
            }
            else if(a==Aspect.Moon)
            {
                Vector3 Bow(float t)=>tip+size*new Vector3(1.32f*Sin(3.97f*(t-.5f)),
                    .728f-1.087f*Cos(3.97f*(t-.5f)),.59f*Pow(2*t-1,2));
                Vane(a,Bow,_=>head,Vector3.up,size*.331f,size*.149f,k);
            }
            else
            {
                int count=a==Aspect.Storm?2:a==Aspect.Frost?5:9;
                for(int j=0;j<count;j++)
                {
                    float f=j/(float)(count-1)-.5f;
                    var end=tip+size*new Vector3(1.49f*Sin(PI*f),.79f*Cos(PI*f),.642f);
                    Vector3 Ray(float t)=>Vector3.Lerp(tip,end,t)+Vector3.up*
                        (a==Aspect.Storm?.39f*size*Sin(3*PI*t):0);
                    Vane(a,Ray,_=>head,Vector3.up,.328f*size,.19f*size,k);
                    if(a==Aspect.Storm)Thread(Ray,_=>head,.146f*size,Mid(a),Light(a),Detail.Bolt);
                }
            }
            if(a!=Aspect.Bloom || !button)
                Jewel(tip,Vector3.Scale(new Vector3(.71f,.51f,.357f),Vector3.one*size),head,a);
        }

        void Trumpet(Func<float,float,Vector3> section,Func<float,Vector3> axis,float blend)
        {
            const Trait part=Trait.Trunk;
            var a=genes.AspectOf(part);
            float power=Power(part);
            float r=.091f+.092f*power;
            int ribs=a switch {
                Aspect.Bloom=>3,Aspect.Storm=>2,Aspect.Fire=>4,Aspect.Frost=>6,Aspect.Moon=>2,_=>8
            };
            for(int j=0;j<ribs;j++)
            {
                float phi=2*PI*j/ribs;
                float winding=a switch {
                    Aspect.Bloom=>10.71f,Aspect.Sun=>1.21f,Aspect.Frost=>0,
                    Aspect.Moon=>6.27f,Aspect.Storm=>4.66f,_=>4.38f
                };
                float U(float t)=>Lerp(blend,1,t);
                Skin Grip(float t)=>Chain(trunk,t);
                Vector3 Runner(float t)
                {
                    float pulse=a==Aspect.Storm?.619f*Sin(19*t):0;
                    return section(U(t),phi+winding*t+pulse);
                }
                Thread(Runner,Grip,.032f+.024f*power,Deep(a),Light(a),
                    a==Aspect.Storm?Detail.Bolt:Detail.Inlay,58,.53f,phi);
                var root=Runner(.883f);
                var dir=(Runner(1)-axis(1)).normalized;
                var reach=(axis(1)-axis(.946f)).normalized;
                Vector3 Bell(float t)=>Curve(root,Runner(1)+reach*r*.61f,axis(1)+
                    (reach*1.42f+dir*1.23f)*r,t);
                var side=Vector3.Cross(dir,reach);
                if(a==Aspect.Fire)Blaze(Bell,_=>trunk[^1],side,.466f*r,power,phi,1,false);
                else Vane(a,Bell,_=>trunk[^1],side,r*(a==Aspect.Bloom?.81f:.46f),r*.21f,power,
                    phi,0,a==Aspect.Moon);
            }
        }
    }
}
