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
            int cells,float scale=1)
        {
            var a=genes.AspectOf(part);
            float k=Power(part);
            bool back=part==Trait.Sail;
            bool small=part==Trait.Fins;
            bool vertical=back || part is Trait.VeilFins or Trait.FanTail;
            float reach=back?.72f:.91f;
            float scaleRib=scale*(small?.81f:back?.77f:1);
            float phase=.3f;
            Vector3 Web(float u,float t)
            {
                float station=u*cells;
                float scallop=Abs(Sin(station*PI));
                float split=Abs(2*Repeat(station,1)-1);
                float wave=Sin(PI*u);
                const float tip=.33f;
                float peak=Exp(-Pow((u-tip)/.155f,2));
                float gap=a switch {
                    Aspect.Fire=>.166f*scallop+.184f*Sin(7*PI*u+phase),
                    Aspect.Frost=>.192f*(1-split)+.093f*Cos(u*PI*6),
                    Aspect.Bloom=>.117f*scallop*scallop-.26f*peak,
                    Aspect.Storm=>.168f*(1-split)+.089f*Sin(11*u*PI),
                    Aspect.Moon=>.031f*scallop*scallop+.138f*Sin(PI*u*1.29f)-.188f*peak,
                    _=>.259f*(1-split)+.132f*Sin(u*PI*2)
                };
                float strength=k*reach*(back?wave:1);
                float v=Clamp01(t*(1-strength*gap*t*t));
                var p=surface(u,v);
                var arm=p-surface(u,0);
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
                // The cells nearest the hinge retain the membrane
                // while the exposed rim and raised ribs grow out first.
                float open=Ease(.965f-1.32f*k,1.18f-.824f*k,t);
                var web=Mix(Colors.Base,Colors.Ink,.16f+.34f*t);
                return Mix(web,Mix(field,Light(a),border),Max(open,k*k));
            }
            int first=mesh.Count;
            int columns=Max(40,cells*10);
            Sheet(Web,Panel,skin,columns,24,Finish.Petal,true);
            DetailRange(first,a==Aspect.Moon?Detail.Veil:SurfaceOf(a),phase);
            var rim=a==Aspect.Moon?Hex(0xd5fbff):Light(a);
            var dark=Mix(Deep(a),Mid(a),.49f);
            float weight=(.009f+.008f*k)*scaleRib;
            Thread(u=>Web(u,1),u=>skin(u,1),weight,Mid(a),rim,Detail.Inlay,columns,0);
            for(int j=0;j<=cells;j++)
            {
                float lane=j/(float)cells;
                float U(float t)
                {
                    float kink=a==Aspect.Storm?.43f*Sin(5*PI*t)*Sin(PI*t)/cells:0;
                    return Clamp01(lane+kink);
                }
                Vector3 Rib(float t)=>Web(U(t),t);
                Skin Binding(float t)=>skin(U(t),t);
                Thread(Rib,Binding,weight*1.28f,dark,rim,
                    a==Aspect.Storm?Detail.Bolt:Detail.Inlay,24,.52f,j);
                if(a==Aspect.Bloom)
                {
                    for(int n=0;n<3;n++)
                    {
                        float u=lane+.77f/cells, t=.28f+.17f*n;
                        if(u<=1)Thread(f=>Web(Lerp(lane,u,f),t+.19f*f),f=>skin(Lerp(lane,u,f),t+.19f*f),
                            weight*.59f,rim,Mid(a),Detail.Inlay,9);
                    }
                }
                if((back || small) && j%2==1 && k>.36f && a is Aspect.Sun or Aspect.Moon or Aspect.Frost)
                    Jewel(Web(lane,.859f),Vector3.one*weight*2.52f,skin(lane,.859f),a);
            }
        }
    }
}
