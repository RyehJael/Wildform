using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Place the new keratin directly on the top of each toe or nail.
        // Use the same local axes as the pad, including splayed and split toes.
        void NailCrest(Aspect a,float k,int joint,Vector3 toe,Quaternion frame,float w,float d,float h,
            bool broad,float phase)
        {
            var forward=frame*Vector3.back;
            var across=frame*Vector3.right;
            var up=Vector3.up;
            float size=.19f+.81f*k;
            float span=broad?.74f:1;
            float width=w*size*(broad?1.16f:.914f);
            var root=toe+forward*(d*(.908f-.789f*k))+up*(h*(.589f+.248f*k));
            var tip=toe+forward*d*(1+.25f*size)+up*h*.347f;
            var handle=toe+forward*d*(1.105f+.209f*size)+up*h*(.646f+.534f*k*span);
            Vector3 Crest(float t)
            {
                var p=Curve(root,handle,tip,t);
                float bow=a switch {
                    Aspect.Frost=>.317f*Abs(Sin(PI*2*t)),Aspect.Bloom=>.171f*Sin(PI*t),
                    Aspect.Storm=>.424f*Sin(4*PI*t),Aspect.Moon=>.538f*Sin(2*PI*t),
                    Aspect.Sun=>.245f*Sin(PI*t),_=>0
                };
                return p+(a is Aspect.Storm or Aspect.Moon?across:up)*width*bow;
            }
            if(a==Aspect.Fire)
            {
                // The flame rises from the claw and curls over the toe.
                Vector3 Flame(float t)=>Crest(1-t)+up*(h*size*.815f*t*t);
                Blaze(Flame,_=>joint,across,.829f*width,k,phase,0,false);
            }
            else
            {
                Vane(a,Crest,_=>joint,across,width,width*(broad?.633f:.469f),k,phase,0,false,null,17,12);
                if(a==Aspect.Storm || a==Aspect.Sun)
                    Thread(t=>Crest(t)+up*.42f*width*Sin(PI*t),_=>joint,
                        .141f*width,Mid(a),Light(a),a==Aspect.Storm?Detail.Bolt:Detail.Inlay,15,.854f,phase);
            }
        }

        // Distal ornaments grow after the nail, claw or hoof wall has
        // changed. Leave the ankle free for a separate leg transformation.
        void AspectFoot(Limb limb,Trait part,Quaternion turn)
        {
            int stage=genes.AspectRank(part);
            if(stage<3)return;
            var a=genes.AspectOf(part);
            float k=Power(part),size=limb.size;
            float spread=(stage-2)/3f;
            int joint=limb.sole;
            var center=limb.ankle-Vector3.up*(.87f*size);
            Vector3 At(float x,float y,float z)=>center+turn*new Vector3(x,y,z)*size;
            float phase=limb.side+(limb.hind?.78f:0);
            bool paw=part==Trait.Paws, broad=part==Trait.WideFeet;
            bool hoof=part==Trait.Hooves, hybrid=part==Trait.RaptorFeet;
            if(paw || broad)
            {
                // Broad nails meet in a low fan. On a paw the same material
                // arches from the central pair of toes, clear of the pads.
                float span=size*(broad?.944f:.872f)*spread;
                var root=At(0,broad?.683f:.786f,broad?-.972f:-1.04f);
                if(a==Aspect.Bloom)
                {
                    Daisy(root+Vector3.up*.261f*span,turn*new Vector3(0,.721f,-1),.818f*span,
                        joint,phase,broad?7:5);
                    return;
                }
                if(a==Aspect.Storm)
                {
                    Cloud(root,new Vector3(1.016f,.519f,.541f)*span,joint,phase,k,turn);
                    for(int sign=-1;sign<=1;sign+=2)
                        Cloud(root+turn*new Vector3(sign*.718f,-.06f,.223f)*span,
                            new Vector3(.449f,.462f,.411f)*span,joint,phase+sign,k);
                    return;
                }
                if(a==Aspect.Moon)
                {
                    var axis=turn*new Vector3(0,.79f,.613f);
                    var side=turn*Vector3.right;
                    Vector3 Moon(float t)=>root+span*(side*Sin((t-.5f)*PI)+
                        axis*(.672f-.532f*Sin(t*PI)));
                    Vane(a,Moon,_=>joint,axis,.297f*span,.174f*span,k,phase,0,false,null,19,12);
                    Jewel(root+axis*.66f*span,Vector3.one*span*.233f,joint,a);
                    return;
                }
                int n=broad?5:3;
                for(int j=0;j<n;j++)
                {
                    float u=2*j/(float)(n-1)-1;
                    float blade=1-.378f*Abs(u);
                    var seat=root+turn*Vector3.right*(u*span*.308f);
                    var tip=seat+turn*new Vector3(.816f*u,blade,.533f)*span;
                    Vector3 Fan(float t)=>Curve(seat,Vector3.Lerp(seat,tip,.45f)+Vector3.up*span*.268f,tip,t);
                    if(a==Aspect.Fire)Blaze(Fan,_=>joint,turn*Vector3.right,.25f*span,k,phase+j,0,false);
                    else Vane(a,Fan,_=>joint,turn*Vector3.right,span*.312f,span*.17f,k,phase,0,false,null,15,8);
                }
                return;
            }
            if(hoof || hybrid)
            {
                // A hoof carries two swept heel plates or a feathered
                // fetlock. The griffin grows winglets on its outside toes.
                int count=hoof?2:limb.hind?2:3;
                for(int j=0;j<count;j++)
                {
                    float s=hoof?j*2-1:limb.side;
                    float x=hoof?.577f:.77f;
                    var start=At(s*x,.601f,hoof?.448f:.161f);
                    float reach=hoof?.963f:1.396f-.318f*j;
                    var end=start+turn*new Vector3(s*.417f,reach*.889f+.39f,hoof?.767f:.552f+.305f*j)*size*spread;
                    var mid=Vector3.Lerp(start,end,.517f)+turn*new Vector3(.239f*s,.096f,.146f)*size*spread;
                    Vector3 Pinion(float t)=>Curve(start,mid,end,t);
                    var side=turn*new Vector3(0,.681f,-.847f);
                    float w=size*spread*(hoof?.441f:.329f);
                    if(a==Aspect.Fire) Blaze(Pinion,_=>joint,side,w*.715f,k,phase+j,1,false);
                    else if(a==Aspect.Storm)
                    {
                        for(int bank=0;bank<3;bank++)
                        {
                            float t=.17f+bank*.203f;
                            Cloud(Pinion(t),new Vector3(.84f,.91f,1.083f)*w*(1-.16f*bank),
                                joint,phase+j+bank,k);
                        }
                        Thread(t=>Pinion(t)+side*(.62f*w*Sin(12*t)),_=>joint,w*.221f,
                            Mid(a),Light(a),Detail.Bolt,16,.77f,phase+j);
                    }
                    else Vane(a,Pinion,_=>joint,side,w,w*.361f,k,j,0,
                        a==Aspect.Moon,null,15,10);
                }
            }
        }
    }
}
