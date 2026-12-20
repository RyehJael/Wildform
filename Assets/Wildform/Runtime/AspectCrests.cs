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
            bool tine=part==Trait.Antlers;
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
                    if(tine)return Mix(Hex(0x915433),Gold,.43f+.35f*t);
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
                    ivory||tine?1:keel?4:2,crown||keel);
                return;
            }
            if(a==Aspect.Bloom && (tine || crown || ivory))
            {
                // Woody thorns split into a pair of leaves around a bud.
                Thread(Axis,skin,w*.76f,Hex(0x613329),Mid(a),Detail.Blossom,29,1);
                int nodes=tine || ivory || k<.59f?1:3;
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

        void AspectFeeler(int s,int joint,Vector3 start,float length)
        {
            var a=genes.AspectOf(Trait.Feelers);
            float k=Power(Trait.Feelers);
            var skin=new Skin(joint);
            float bulb=(.064f+.091f*k)*(.816f+.32f*length);
            float height=length*(1+.28f*L(Branch.ClubFeelers));
            var side=Vector3.right*s;
            Vector3 Stem(float t)
            {
                float curl=a switch {
                    Aspect.Moon=>.36f*Sin(t*PI),Aspect.Storm=>.107f*Sin(11*t),
                    Aspect.Bloom=>-.14f*Sin(PI*t),_=>.064f*Sin(7*t)
                };
                return start+height*(side*(.46f*t*t+k*curl)+Vector3.up*(t+.071f*Sin(PI*t))+
                    Vector3.back*(.34f*t+.28f*L(Branch.BeaconFeelers)*t*t));
            }
            Thread(Stem,t=>new Skin(head,joint,Ease(0,.27f,t)),.037f,Deep(a),Light(a),
                a==Aspect.Storm?Detail.Bolt:Detail.Inlay,33,.684f);
            var tip=Stem(1);
            if(a==Aspect.Fire)Blaze(t=>Stem(.71f+.29f*t)+Vector3.up*t*t*bulb*1.86f,_=>skin,side,bulb,k,s,2);
            else if(a==Aspect.Bloom)Daisy(tip,new Vector3(s*.31f,.38f,-1),bulb*1.39f,skin,1.24f*s,6);
            else if(a==Aspect.Storm)Cloud(tip,Vector3.one*bulb*1.22f,skin,s,k);
            else
            {
                Jewel(tip,Vector3.one*bulb*.79f,skin,a);
                if(a==Aspect.Moon)
                    Thread(t=>tip+bulb*1.31f*(side*Sin(5*t)+Vector3.up*Cos(5*t)),_=>skin,bulb*.197f,
                        Mid(a),Light(a),Detail.Pearl,25);
                else
                    for(int j=0;j<6;j++)
                    {
                        float phi=PI*j/3;
                        var dir=side*Cos(phi)+Vector3.up*Sin(phi);
                        Vane(a,t=>tip+dir*t*bulb*1.57f,_=>skin,Vector3.Cross(dir,Vector3.forward),bulb*.32f,bulb*.16f,k);
                    }
            }
            if(Has(Branch.FanFeelers))
                for(int j=0;j<5;j++)
                {
                    float u=.23f+.125f*j;
                    Vane(a,t=>Stem(u)+(.11f+.246f*L(Branch.FanFeelers))*t*(side+.33f*Vector3.up),
                        _=>skin,Vector3.up,.051f,.023f,k);
                }
        }

        void ShellCrown(Func<float,float,Vector3> dome,float z0,float z1)
        {
            const Trait part=Trait.Shell;
            var a=genes.AspectOf(part);
            float k=Power(part);
            float size=(.43f+.37f*L(part))*(.49f+.64f*k);
            float depth=Min(.92f*size,(z1-z0)*.43f);
            Vector3 Center(float t,float angle)
            {
                float u=.5f+.418f*Sin(angle)*t;
                return dome(u,.84f*Cos(angle)*t);
            }
            var p=dome(.5f,0);
            Skin skin=Backbone(p.z);
            if(a==Aspect.Fire)
            {
                // Caldera with a dark scalloped mouth and an open furnace.
                Vector3 Vent(float u,float t)
                {
                    float phi=u*2*PI;
                    var rim=p+Vector3.Scale(RadialBlade(phi),new Vector3(.41f*size,0,.4f*depth))+
                        Vector3.up*size*(.36f+.063f*Sin(7*phi));
                    return Vector3.Lerp(Center(1,phi),rim,t);
                }
                int start=mesh.Count;
                Sheet(Vent,(u,t)=>Mix(Hex(0x351528),Hex(0xeb360a),t*t*t),(_,_)=>skin,66,17,Finish.Petal,true);
                DetailRange(start,Detail.Blossom);
                Blaze(t=>p+size*new Vector3(.087f*Sin(7*t),t*1.34f,.36f*t),_=>skin,Vector3.right,size*.36f,k,1,4);
                return;
            }
            if(a==Aspect.Storm)
            {
                for(int j=0;j<11;j++)
                {
                    float angle=j*2.4f;
                    var at=Center(.66f,angle)+Vector3.up*size*.12f;
                    Cloud(at,new Vector3(.43f,.29f,.419f)*size,Backbone(at.z),angle,k);
                }
                Cloud(p,new Vector3(.69f,.48f,.78f)*size,skin,0,k);
                return;
            }
            int rays=a==Aspect.Sun?16:8;
            for(int j=0;j<rays;j++)
            {
                float phi=j*2*PI/rays;
                Vector3 Strut(float t)
                {
                    var pt=Center(t,phi);
                    pt.y+=size*(a==Aspect.Sun?.16f*Sin(PI*t)+.246f*t*t:
                        (.21f+.41f*Sin(PI*t)+.256f*Cos(phi*3))*t);
                    return pt;
                }
                Vane(a,Strut,t=>Backbone(Strut(t).z),RadialBlade(phi+PI*.5f),size*(a==Aspect.Sun?.151f:.224f),
                    size*(a==Aspect.Sun?.076f:.173f),k);
            }
            Jewel(p+Vector3.up*.11f*size,new Vector3(.39f,.29f,.46f)*size,skin,a);
        }
    }
}
