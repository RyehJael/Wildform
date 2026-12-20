using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        void AspectEar(int s,int index,Vector3 seat,int joint,Trait part,bool crown)
        {
            var a=genes.AspectOf(part);
            float k=Power(part), rank=L(part);
            bool tall=part==Trait.LongEars, fan=part==Trait.FanEars, tuft=part==Trait.TuftEars;
            bool round=part==Trait.RoundEars, frill=part==Trait.FrilledEars;
            if(fan && a==Aspect.Bloom)
            {
                LeafEar(s,index,seat,joint,rank);
                return;
            }
            var root=seat-new Vector3(s*.092f,.096f,0);
            var side=Vector3.right*s;
            float size=(.61f+.47f*rank)*(.707f+.351f*k);
            if(round)
            {
                // Small round cups become a complete rosette, a mirrored
                // lunar disc, a sun wheel or the eye of a spiral storm.
                float r=size*(.322f+.071f*k);
                var center=seat+(side*.52f+Vector3.up*.55f)*r;
                int first=mesh.Count;
                mesh.Oval(center,new Vector3(1,.99f,.31f)*r,Mid(a),joint,Finish.Petal,default,34,18,Deep(a));
                DetailRange(first,a==Aspect.Fire?Detail.Gilt:SurfaceOf(a));
                int rays=a switch { Aspect.Bloom=>6,Aspect.Frost=>6,Aspect.Sun=>12,Aspect.Storm=>4,Aspect.Fire=>5,_=>1 };
                for(int j=0;j<rays;j++)
                {
                    float theta=2*PI*j/rays;
                    Vector3 D(float angle)=>side*Cos(angle)+Vector3.up*Sin(angle);
                    var dir=D(theta);
                    var across=D(theta+PI*.5f);
                    if(a==Aspect.Moon)
                    {
                        Thread(t=>center+D(t*PI*1.68f+2.23f)*(.84f*r)+Vector3.back*r*.21f,
                            _=>joint,r*.17f,Light(a),Mid(a),Detail.Pearl,40);
                        Jewel(center+Vector3.back*.3f*r,new Vector3(.31f,.31f,.18f)*r,joint,a);
                    }
                    else if(a==Aspect.Storm)
                    {
                        Vector3 Swirl(float t)=>center+D(theta+t*3.77f)*r*(.08f+1.21f*t)
                            +Vector3.back*r*(.39f-.2f*t);
                        Vane(a,Swirl,_=>joint,across,r*.27f,r*.145f,k);
                        Thread(t=>Swirl(t)+Vector3.back*r*.15f,_=>joint,r*.037f,Light(a),Mid(a),Detail.Bolt);
                    }
                    else if(a==Aspect.Fire)
                    {
                        Blaze(t=>center+r*(D(theta+t*1.14f)*(.57f+.72f*t)+Vector3.up*t*t*.53f+
                            Vector3.back*.28f),_=>joint,across,r*.315f,k,theta,1,false);
                    }
                    else
                    {
                        float petal=a==Aspect.Sun?(j%2==0?1.48f:1.19f):a==Aspect.Frost?1.44f:1.31f;
                        Vane(a,t=>center+r*(dir*Lerp(.13f,petal,t)+Vector3.back*(.27f+.21f*Sin(PI*t))),
                            _=>joint,across,r*(a==Aspect.Sun?.214f:.48f),.12f*r,k,theta);
                    }
                }
                if(a!=Aspect.Moon)Jewel(center+Vector3.back*r*.39f,Vector3.one*.36f*r,joint,
                    a==Aspect.Bloom?Aspect.Sun:a);
                return;
            }

            int level=genes.AspectRank(part);
            int count=fan?4+(level+1)/2:frill?3+level/2:tuft?2+level/2:tall?level<3?1:3:1;
            if(part==Trait.Ears && Has(Branch.SplitEars))count=2;
            if(part==Trait.Ears && Has(Branch.LeafEars))count=3;
            float length=size*(fan?1.62f:frill?.99f:tuft?1.24f:tall?1.58f:1.03f);
            int firstBase=mesh.Count;
            mesh.Oval(seat,new Vector3(.191f,.172f,.143f)*size,Mid(a),joint,Finish.Petal,default,16,10,Deep(a));
            DetailRange(firstBase,Detail.Blossom);
            Skin Bind(float t)=>new Skin(head,joint,Ease(0,.22f,t));
            for(int j=0;j<count;j++)
            {
                float f=count==1?(tall?.5f:0):j/(float)(count-1);
                float slope=fan?Lerp(-.39f,1.16f,f):frill?Lerp(-.49f,1.12f,f):tuft?.41f+.74f*f:
                    tall?1.23f+(f-.5f)*(.31f+.23f*k):1.19f-.58f*f;
                if(crown)slope-=.139f;
                float h=length*(fan?.63f+.37f*Sin(PI*f*.88f):frill?1-.26f*Abs(.62f-f):
                    tall?1-.56f*Abs(f-.5f):tuft?.67f+.36f*f:1-.37f*f);
                float w=size*(fan?.33f:frill?.161f:tuft?.148f:tall?.114f:.284f);
                if(tall && a==Aspect.Bloom)w*=1.18f-.49f*k;
                if(tall && (count==1 || j==1))w*=count==1?2.03f:1.34f;
                var axis=side*Cos(slope)+Vector3.up*Sin(slope);
                var across=side*Sin(slope)-Vector3.up*Cos(slope);
                if(frill || tuft)h*=1-.09f*(j%2);
                float phase=j*2.44f;
                Vector3 Spine(float t)
                {
                    float bend=a switch {
                        Aspect.Bloom=>tall?(.22f*Sin(t*5.33f+f)*t+.065f*t*t):-.15f*Sin(PI*t),
                        Aspect.Fire=>.114f*Sin(2*PI*t+phase)*t,
                        Aspect.Storm=>t<.48f?.23f*t:t<.58f?Lerp(.11f,-.102f,(t-.48f)*10):-.102f+.38f*(t-.58f),
                        Aspect.Moon=>-.31f*Sin(PI*t)+.067f*t*t,
                        Aspect.Frost=>.016f*t,
                        _=>.14f*t*t-.062f*Sin(t*PI)
                    };
                    return root+h*(axis*t+across*(k*bend)+Vector3.forward*
                        ((fan?.18f:tall?.12f:.048f)*t*t-.093f*Sin(t*PI)));
                }
                if(a==Aspect.Fire)Blaze(Spine,Bind,across,w*(fan?.84f:1),k,phase,count==1?4:1,count==1);
                else if(a==Aspect.Storm)
                {
                    Vane(a,Spine,Bind,across,w,.49f*w,k,phase,0,false,null,30);
                    Thread(t=>Spine(t)+Vector3.back*w*(.426f+.154f*Sin(PI*t)),Bind,
                        .181f*w,Light(a),Light(a),Detail.Bolt,30,.84f,phase);
                }
                else
                {
                    Vane(a,Spine,Bind,across,w,w*(tall?.29f:.37f),k,phase,
                        a==Aspect.Bloom?.067f*length*k:0,a==Aspect.Moon && count>1,
                        a==Aspect.Bloom && tall?t=>Pow(1-t,.65f)*(.72f+.42f*Sin(PI*t)):null);
                    if(a==Aspect.Moon || a==Aspect.Sun)
                        Thread(t=>Spine(t)+Vector3.back*w*.26f*Sin(PI*t),Bind,w*.14f,
                            Light(a),Light(a),Detail.Inlay,22);
                }
                if(a==Aspect.Bloom && (tuft || part==Trait.Ears) && j==0)
                    Daisy(Spine(.32f)+Vector3.back*w*.39f,Vector3.back,w*(.58f+.38f*k),joint);
                if(a==Aspect.Storm && (fan || frill || tuft))
                    Cloud(Spine(.35f),Vector3.one*w*(.72f+.44f*k),joint,phase,k);
            }
        }
    }
}
