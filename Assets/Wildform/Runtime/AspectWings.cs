using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Rib endpoints and cells are sampled on the transformed membrane.
        // The weight at a vein fork is exactly the weight of the underlying film.
        void AspectSail(Trait part,Func<float,float,Vector3> surface,Func<float,float,Skin> skin,
            int cells,float scale=1,bool rearLobe=false)
        {
            var a=genes.AspectOf(part);
            float k=Power(part);
            bool moth=part==Trait.MothWings, bat=part==Trait.BatWings, back=part==Trait.Sail;
            bool small=part==Trait.Fins;
            bool vertical=back || part is Trait.VeilFins or Trait.FanTail;
            float reach=moth?.88f:bat?.61f:back?.72f:.91f;
            float scaleRib=scale*(small?.81f:back?.77f:1);
            float phase=rearLobe?1.43f:.3f;
            Vector3 Web(float u,float t)
            {
                float station=u*cells;
                float scallop=Abs(Sin(station*PI));
                float split=Abs(2*Repeat(station,1)-1);
                float wave=Sin(PI*u);
                float tip=rearLobe?.68f:.33f;
                float peak=Exp(-Pow((u-tip)/.155f,2));
                float gap=a switch {
                    Aspect.Fire=>.166f*scallop+.184f*Sin(7*PI*u+phase),
                    Aspect.Frost=>.192f*(1-split)+.093f*Cos(u*PI*6),
                    Aspect.Bloom=>.117f*scallop*scallop-.26f*peak,
                    Aspect.Storm=>.168f*(1-split)+.089f*Sin(11*u*PI),
                    Aspect.Moon=>.031f*scallop*scallop+.138f*Sin(PI*u*1.29f)-.188f*peak,
                    _=>.259f*(1-split)+.132f*Sin(u*PI*2)
                };
                float strength=k*reach*(bat||back?wave:1);
                float v=Clamp01(t*(1-strength*gap*t*t));
                var p=surface(u,v);
                var arm=p-surface(u,0);
                if(moth && a==Aspect.Moon)
                {
                    // A round pearly forewing stretches into high pointed
                    // arches. The trailing lobe opens as the film thins.
                    float arch=rearLobe?.23f:.14f;
                    p+=arm*((k-.52f)*arch+k*k*(.119f*peak-.028f*scallop*scallop)*t*t);
                }
                if(gap<0)p-=arm*(gap*strength*t*t);
                float flute=a switch {
                    Aspect.Bloom=>.146f*scallop-.074f,
                    Aspect.Storm=>.133f*Sin(9*PI*u+6*t),
                    Aspect.Frost=>.094f*split,Aspect.Fire=>.136f*Sin(9*t+21*u),
                    Aspect.Sun=>.059f*split,_=>.089f*Sin(PI*t+6*u)
                };
                return p+(vertical?Vector3.right:Vector3.up)*(scale*k*flute*wave*t);
            }
            Color Panel(float u,float t)
            {
                float line=Abs(Sin(u*cells*PI));
                float pulse=Sin(7*t-3*Sin(6*u+phase));
                float brightness=.39f+.22f*line+.42f*t+.13f*pulse;
                if(a==Aspect.Storm)brightness*=.41f;
                var field=Mix(Deep(a),Mid(a),brightness);
                float border=.71f*Ease(.823f,1,t)+.51f*Ease(.15f,0,line);
                if(moth)
                {
                    float eye=Pow((u-.53f)*2.7f,2)+Pow((t-.65f)*2.79f,2);
                    float inner=Has(Branch.EyedWings)?.281f:.143f;
                    if(a==Aspect.Moon)
                    {
                        float cut=Pow((u-.578f)*2.7f,2)+Pow((t-.692f)*2.79f,2);
                        border+=Ease(inner+.036f,inner,eye)*Ease(inner-.024f,inner,cut);
                    }
                    else border+=Ease(.045f,0,Abs(eye-inner))*.72f;
                }
                // The cells nearest the hinge retain the membrane
                // while the exposed rim and raised ribs grow out first.
                float open=Ease(.965f-1.32f*k,1.18f-.824f*k,t);
                var web=Mix(Colors.Base,Colors.Ink,.16f+.34f*t);
                return Mix(web,Mix(field,Light(a),border),Max(open,k*k));
            }
            int first=mesh.Count;
            int columns=Max(40,cells*10);
            Sheet(Web,Panel,skin,columns,moth?39:24,Finish.Petal,true);
            DetailRange(first,a==Aspect.Moon?Detail.Veil:SurfaceOf(a),phase);
            var rim=a==Aspect.Moon?Hex(0xd5fbff):Light(a);
            var dark=Mix(Deep(a),Mid(a),.49f);
            float weight=(.009f+.008f*k)*scaleRib;
            Thread(u=>Web(u,1),u=>skin(u,1),weight,Mid(a),rim,Detail.Inlay,columns,0);
            for(int j=0;j<=cells;j++)
            {
                float lane=j/(float)cells;
                bool split=moth && j>0 && j<cells;
                float join=split?.28f+.46f*lane:lane;
                float start=split?.46f+.141f*Sin(lane*PI):0;
                float At(float t)=>Lerp(start,1,t);
                float U(float t)
                {
                    float kink=a==Aspect.Storm?.43f*Sin(5*PI*t)*Sin(PI*t)/cells:0;
                    return Clamp01(Lerp(join,lane,t)+kink);
                }
                Vector3 Rib(float t)=>Web(U(t),At(t));
                Skin Binding(float t)=>skin(U(t),At(t));
                Thread(Rib,Binding,weight*(split?.82f:1.28f),dark,rim,
                    a==Aspect.Storm?Detail.Bolt:Detail.Inlay,24,.52f,j);
                if(a==Aspect.Bloom && !split && !bat)
                {
                    for(int n=0;n<3;n++)
                    {
                        float u=lane+.77f/cells, t=.28f+.17f*n;
                        if(u<=1)Thread(f=>Web(Lerp(lane,u,f),t+.19f*f),f=>skin(Lerp(lane,u,f),t+.19f*f),
                            weight*.59f,rim,Mid(a),Detail.Inlay,9);
                    }
                }
                if((moth || back || small) && j%2==1 && k>.36f && a is Aspect.Sun or Aspect.Moon or Aspect.Frost)
                    Jewel(Web(lane,.859f),Vector3.one*weight*2.52f,skin(lane,.859f),a);
            }
            if(!moth)return;
            float Inner(float t)=>.46f+.141f*Sin(t*PI);
            Thread(t=>Web(.28f+.46f*t,Inner(t)),t=>skin(.28f+.46f*t,Inner(t)),weight,
                Mid(a),rim,Detail.Inlay,31,0);
            for(int side=0;side<2;side++)
            {
                float u=.28f+.46f*side;
                Thread(t=>Web(u,.46f*t),t=>skin(u,.46f*t),weight,dark,rim,Detail.Inlay,17,0);
            }
            if(rearLobe && (a==Aspect.Moon || Has(Branch.RibbonWings)))
            {
                float u=.71f;
                var p=Web(u,1);
                var outwards=(p-Web(u,.84f)).normalized;
                var side=(Web(u+.02f,1)-Web(u-.02f,1)).normalized;
                float span=(.064f+1.21f*k*k+.41f*L(Branch.RibbonWings))*scale;
                Vector3 Train(float t)
                {
                    var d=outwards*t+side*(.23f*Sin(t*PI*1.467f));
                    d.y=Max(d.y,-.064f*t);
                    return p+span*(d+Vector3.forward*t*.48f);
                }
                Vane(a,Train,_=>skin(u,1),side,span*.128f,span*.026f,k,0,.041f*k,a==Aspect.Moon);
                Thread(Train,_=>skin(u,1),weight,rim,rim,Detail.Inlay);
                if(a==Aspect.Moon && k>.62f)
                {
                    // A second filigree peels away from the swallowtail.
                    Vector3 Stream(float t)=>Train(t*.79f)-side*(span*.22f*t*Sin(2.71f*t));
                    Thread(Stream,_=>skin(u,1),weight*.78f,rim,Mid(a),Detail.Inlay,25,.48f);
                    Jewel(Stream(1),Vector3.one*weight*2.07f,skin(u,1),a);
                }
            }
        }

        void Primary(int i,int j,int row,float u,float size,float scale,Vector3 across,Vector3 up,
            Func<float,Vector3> shaft,Func<float,Skin> skin)
        {
            const Trait part=Trait.Wings;
            var a=genes.AspectOf(part);
            float k=Power(part),phase=j*2.4f+row;
            float free=Ease(.16f,.7f,u)*(row==0?1:.24f);
            var dir=(shaft(1)-shaft(.61f)).normalized;
            float length=a switch {
                Aspect.Fire=>.37f+.31f*Sin(phase),Aspect.Frost=>j%2==0?.51f:.11f,
                Aspect.Sun=>j%2==0?.872f:.036f,Aspect.Storm=>.19f+.16f*Sin(phase),
                Aspect.Moon=>.82f*Sin(u*PI),_=>.47f*Sin(PI*u)
            };
            Vector3 Shaft(float t)
            {
                float curve=a switch {
                    Aspect.Storm=>.14f*Sin(10*t+phase),Aspect.Fire=>.21f*Sin(7*t+phase),
                    Aspect.Moon=>.52f*Sin(PI*t),Aspect.Bloom=>.18f*Sin(PI*t),_=>0
                };
                return shaft(t)+k*free*scale*t*(dir*length+up*curve);
            }
            if(a==Aspect.Fire && row==0)
                Blaze(Shaft,skin,across,size*.831f,k,phase,1,false);
            else
                Vane(a,Shaft,skin,across,size*(.91f+.25f*k),.054f*scale,k,phase,0,
                    a==Aspect.Moon && row<2,null,21,12);
            if(row==0 && a is Aspect.Sun or Aspect.Storm or Aspect.Moon)
                Thread(t=>Shaft(t)+up*(.053f*scale*Sin(t*PI)),skin,.021f*scale,
                    Mid(a),Light(a),a==Aspect.Storm?Detail.Bolt:Detail.Inlay,19,.87f,phase);
        }
    }
}
