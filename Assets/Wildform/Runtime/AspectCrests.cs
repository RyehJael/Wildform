using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A narrow projection can keep its root and joint while the whole
        // shaft changes section, bends and splits. Broad keels instead keep
        // their wide chord and reveal the branching structure in profile.
        void AspectQuill(Trait part,Func<float,Vector3> path,Func<float,Skin> skin,
            Vector3 across,float w,float depth,float phase=0)
        {
            var a=genes.AspectOf(part);
            float k=Power(part);
            bool keel=part is Trait.DorsalFin or Trait.CranialBlade;
            bool crown=part is Trait.Horn or Trait.SweptHorns;
            bool ivory=part is Trait.Tusks or Trait.Fangs;
            bool plume=part==Trait.PlumeCrest;
            bool plate=part==Trait.Plates;
            // The seam moves down the shaft. Only the tip is replaced at
            // first. Teeth keep their enamel sockets even at full power.
            bool tongue=part==Trait.ForkedTongue;
            float keep=Max(ivory?.25f:crown?.13f:0,.946f-.981f*k);
            if(keep>0)
            {
                var original=path;
                var weight=skin;
                var root=new Vector2(w,depth);
                float Taper(float t)=>Pow(plate?1-t*t:1-t,plate?.684f:.64f);
                Color Shade(float t)
                {
                    if(ivory)return Mix(Hex(0xc7b99c),Bone,Ease(.01f,.39f,t));
                    if(tongue)return Mix(Mouth,Hex(0xff837c),.77f);
                    if(plume)return Mix(Mix(Hex(0xff612b),Colors.Accent,.36f),Gold,t);
                    if(crown)return Mix(Mix(Colors.Ink,Mouth,.46f),Bone,t);
                    if(keel)return Mix(Colors.Base,Colors.Ink,.158f+.84f*Ease(.72f,.953f,t));
                    return Mix(Colors.Ink,plate?Colors.Accent:Colors.Glow,t);
                }
                // Overlap the cap so even a sharply bent vane has no gap
                // between its rounded root and the natural cut surface.
                float overhang=Min(.135f,(1-keep)*.47f);
                float Station(float t)=>t*(keep+overhang);
                mesh.Tube(t=>original(Station(t)),t=>root*(Taper(Station(t))*
                    (1-Ease(keep,keep+overhang,Station(t)))),t=>Shade(Station(t)),t=>weight(Station(t)),
                    plume?Finish.Feather:keel?Finish.Satin:Finish.Enamel,24,14,across);
                path=t=>original(Lerp(keep,1,t));
                skin=t=>weight(Lerp(keep,1,t));
                float joint=Taper(keep);
                w*=joint;
                depth*=joint;
            }
            float reach=(path(1)-path(0)).magnitude;
            var side=across.normalized;
            float space=Min(w*1.69f,reach*.234f);
            float turn=Sign(phase);
            float twist=L(Branch.SpiralHorn);
            Vector3 Axis(float t)
            {
                float curve=a switch {
                    Aspect.Fire=>.49f*t*Sin(7*t+phase),
                    Aspect.Frost=>.41f*t*t,
                    Aspect.Bloom=>.57f*Sin(2*PI*t)*t,
                    Aspect.Storm=>t<.44f?1.32f*t:t<.57f?Lerp(.58f,-.39f,(t-.44f)/.13f):1.88f*(t-.57f)-.39f,
                    Aspect.Moon=>-1.48f*Sin(PI*t)+.513f*t*t,
                    _=>-.48f*Sin(PI*t)
                };
                var extension=path(1)-path(.67f);
                if(ivory)extension.y=Max(0,extension.y);
                return path(t)+k*(side*(turn*curve*space)+extension*(.49f*t*t));
            }
            if(a==Aspect.Fire)
            {
                Blaze(Axis,skin,across,Min(w,depth*1.75f)*(keel?1.12f:.977f),k,phase,
                    ivory?1:keel?4:2,crown||keel);
                return;
            }
            if(a==Aspect.Bloom && (crown || ivory))
            {
                // Woody thorns split into a pair of leaves around a bud.
                Thread(Axis,skin,w*.76f,Hex(0x613329),Mid(a),Detail.Blossom,29,1);
                int nodes=ivory || k<.59f?1:3;
                for(int n=0;n<nodes;n++)
                {
                    float u=.287f+.387f*(n+1)/nodes;
                    float s=n%2==0?1:-1;
                    var start=Axis(u);
                    var p=Axis(1)+side*(w*s*(ivory?.87f:1.57f));
                    Vane(a,t=>Curve(start,Axis(u+.11f)+side*s*w,p,t),_=>skin(u),
                        Vector3.forward,w*.77f,w*.29f,k,phase,.024f*k);
                }
                if(!ivory && k>=.56f)Daisy(Axis(.926f),new Vector3(turn*.3f,.71f,-1),w*(1+.44f*k),skin(.926f),phase);
                return;
            }
            if(a==Aspect.Storm)
            {
                Vane(a,Axis,skin,side,w*.84f,depth*.67f,k,phase,0,false,t=>Pow(1-t,.579f),32);
                var axis=(path(1)-path(0)).normalized;
                var normal=Vector3.Cross(axis,side).normalized;
                for(int j=-1;j<=1;j+=2)
                    Thread(t=>Axis(t)+normal*(j*depth*.66f*(1-t)),skin,.29f*Min(w,depth),
                        Mid(a),Light(a),Detail.Bolt,32,1,phase);
                if((keel || crown) && k>=.59f)
                {
                    Vector3 Fork(float t)=>Axis(.46f)+t*(Axis(.92f)-Axis(.46f))+side*(1.61f*w*t*turn);
                    Vane(a,Fork,_=>skin(.6f),side,w*.53f,depth*.32f,k);
                    Thread(Fork,_=>skin(.6f),.14f*w,Light(a),Light(a),Detail.Bolt);
                }
                return;
            }
            float width=w*(1+(a==Aspect.Moon?.423f:a==Aspect.Bloom?.524f:.172f)*k);
            Vane(a,Axis,skin,side,width,depth,k,phase,0,a==Aspect.Moon && (keel || plume || plate),
                a==Aspect.Frost || plate || a==Aspect.Bloom?null:
                    t=>Pow(1-t,ivory?.73f:.552f)*(.89f+.336f*Sin(PI*t)),32,16);
            if(keel || crown || plate || ivory || a==Aspect.Sun)
            {
                var normal=Vector3.Cross((path(1)-path(0)).normalized,side).normalized;
                int threads=keel?5:plate?3:1;
                for(int j=0;j<threads;j++)
                {
                    float lane=threads==1?0:2*j/(float)(threads-1)-1;
                    Vector3 Trim(float t)
                    {
                        float theta=part==Trait.Horn?twist*t*PI*7:0;
                        float along=Sin(PI*t);
                        return Axis(t)+width*side*(lane*.76f*along+.89f*Sin(theta)*(1-t))+
                            normal*(depth*Cos(theta)*(.92f-.35f*Abs(lane))*Pow(1-t,.65f));
                    }
                    Thread(Trim,skin,Min(w,depth)*(threads>1?.091f:.133f),
                        Mid(a),Light(a),Detail.Inlay,31,1);
                }
            }
            if(a==Aspect.Frost && k>=.59f && (keel || crown))
            {
                for(int j=-1;j<=1;j+=2)
                {
                    Vector3 Facet(float t)=>Axis(.11f+.66f*t)+side*j*(width*1.24f*t);
                    Vane(a,Facet,skin,side,width*.51f,depth*.64f,k,j);
                }
            }
        }
    }
}
