using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the natural plate at first, then replace it from the tip
        // toward the socket. The skin underneath retains the animal's coat.
        float CaudalBase()=>genes.AspectRank(Trait.Tail) switch {1=>.916f,2=>.518f,_=>0};

        void CaudalScute(Aspect a,float t,float lane,float stride,float heightScute,
            Skin skin,int row,int column)
        {
            float k=Power(Trait.Tail);
            float keep=CaudalBase();
            var socket=TailSurface(t,lane);
            var normal=PlateNormal(TailSurface,t,lane);
            var along=(TailSurface(t+.006f,lane)-TailSurface(t-.006f,lane)).normalized;
            // The two longitudinal rows split and rake outward. After they
            // meet along the last third of a paddle, the blades stand upright.
            float seed=row*2.37f+column*3.48f;
            float stagger=.81f+.19f*Sin(seed+1.1f);
            float baseHeight=heightScute*1.107f;
            float rise=baseHeight*(1-keep+(.072f+1.676f*k)*stagger);
            float rake=stride*k*(.562f+.32f*Cos(seed));
            var root=socket+normal*(baseHeight*keep-.034f)+along*(.084f*stride*keep);
            var delta=normal*(rise+.028f)+along*rake;
            float end=1-.33f*Ease(.766f,.946f,t);
            float half=stride*end*(.499f-.282f*keep);
            CaudalCrest(a,root,delta,along,half,half*(.54f+.16f*Cos(seed)),skin,seed);
        }

        // Replace the actual protrusion along its own axis. A paired
        // thagomizer, an alternating kite and a low scute use these same
        // cuts at the scale and orientation of their original sockets.
        void CaudalCrest(Aspect a,Vector3 root,Vector3 delta,Vector3 across,
            float half,float thickness,Skin skin,float seed)
        {
            float k=Power(Trait.Tail);
            float reach=delta.magnitude;
            var side=Vector3.ProjectOnPlane(across,delta).normalized;
            if(side.sqrMagnitude<.01f)side=Vector3.right;
            var normal=Vector3.Cross(delta,side).normalized;
            if(a==Aspect.Frost)
            {
                // A raked chisel with separate long, cut faces. The fracture
                // plane varies from plate to plate, including paired rows.
                void Prism(Vector3 foot,Vector3 axis,float w,float depth,float cut)
                {
                    int first=mesh.Count;
                    Vector3 Path(float t)=>foot+axis*t+side*(w*cut*Max(0,t-.6f));
                    Vector2 Width(float t)
                    {
                        float span=t<.61f?1-.24f*t:(1-t)*2.194f;
                        return new Vector2(w*span,depth*Min(.92f+.183f*t,(1-t)*2.61f));
                    }
                    mesh.Tube(Path,Width,_=>Mid(a),_=>skin,Finish.Petal,10,6,side,0,
                        (t,angle)=>{
                            float edge=.51f+.49f*Cos(3*angle+seed);
                            var baseTint=Mix(Hex(0x153576),Mid(a),.32f*edge+.59f*t);
                            return Mix(baseTint,Light(a),Ease(.469f,.978f,t+.17f*edge));
                        });
                    DetailRange(first,Detail.Ice,seed);
                }
                float cut=.34f+Sin(seed)*.61f;
                Prism(root,delta,half,thickness,cut);
                if(k>=.8f)
                {
                    // The shorter blade cleaves off the main prism. It has
                    // the same bone pair as the parent, even during a lash.
                    float sign=Sin(seed)>0?1:-1;
                    var split=delta*(.44f+.19f*k)-side*(half*1.138f*k)
                        +normal*(thickness*.842f*sign);
                    Prism(root+.128f*delta,split,half*.467f,thickness*.564f,-cut);
                }
                return;
            }
            if(a==Aspect.Fire)
            {
                Vector3 Flame(float t)=>root+delta*t+Vector3.up*(reach*k*t*t*.34f);
                Blaze(Flame,_=>skin,side,half*.758f,k,seed,k>.54f?2:0,false);
                return;
            }
            if(a==Aspect.Bloom)
            {
                Vector3 Leaf(float t)=>root+delta*t+side*(half*t*(1.066f*t-.69f))
                    +normal*(half*.42f*k*Sin(PI*t+seed)*t);
                Vane(a,Leaf,_=>skin,side,half*1.287f,thickness*.47f,k,seed,.134f*half*k);
                Thread(Leaf,_=>skin,.123f*half,Mid(a),Light(a),Detail.Leaf,13);
                if(k>.7f && Cos(seed)>.75f)
                    Daisy(Leaf(.842f),normal+Vector3.up*.41f,half*k*.796f,skin,seed);
                return;
            }
            if(a==Aspect.Storm)
            {
                Vector3 Bolt(float t)
                {
                    float kink=t<.38f?1.69f*t:t<.57f?Lerp(.642f,-.47f,(t-.38f)/.19f):2.046f*t-1.636f;
                    return root+delta*t+side*(kink*half*1.36f*k);
                }
                int plate=mesh.Count;
                Vane(a,Bolt,_=>skin,side,half*.76f,thickness*.68f,k,seed,0,false,t=>1-t*t);
                StormVein(plate,23,16,_=>skin,half*.17f,seed);
                return;
            }
            if(a==Aspect.Moon)
            {
                Vector3 Sickle(float t)=>root+delta*t+side*(half*k*(1.61f*t*t-.862f*Sin(PI*t)));
                Vane(a,Sickle,_=>skin,side,half*1.285f,thickness*.739f,k,seed,0,true);
                Thread(Sickle,_=>skin,half*.15f,Mid(a),Light(a),Detail.Pearl);
                return;
            }
            // Fluted solar rays broaden into a fan as the ridges fuse.
            int rays=k>.66f?3:1;
            for(int i=0;i<rays;i++)
            {
                float f=i==0?0:i==1?-1:1;
                Vector3 Ray(float t)=>root+(delta*(1-.21f*Abs(f))+side*(f*half*k*1.13f))*t;
                Vane(a,Ray,_=>skin,side,half*(i==0?.81f:.518f),thickness*.756f,k,seed,0,false,
                    t=>Min(.86f+.18f*t,(1-t)*2.45f),15,10);
            }
        }

        // A smooth brush has no scutes. Its tuft grows directly from the
        // final vertebra. Long whips split the terminal into swept streamers.
        void ThickTailTip(Aspect a,Func<float,Vector3> path,Func<float,Vector2> size,
            float rank,float stretched)
        {
            int first=mesh.Count;
            float k=Power(Trait.Tail);
            float seat=.984f-.181f*k;
            var tip=path(1);
            var root=path(seat);
            var axis=(tip-root).normalized;
            var side=Vector3.Cross(axis,Vector3.right).normalized;
            float reach=(.282f+.648f*rank)*(.194f+k)*(.83f+.33f*stretched);
            float radius=size(seat).y;
            int count=a switch {
                Aspect.Bloom=>k<.4f?3:7,Aspect.Sun=>k<.4f?4:10,
                Aspect.Fire=>k<.4f?1:4,Aspect.Frost=>k<.4f?1:5,_=>3
            };
            if(a==Aspect.Storm)
            {
                for(int j=0;j<count;j++)
                {
                    var p=tip+axis*(j*.26f*reach)+side*(.32f*radius*Cos(3*j));
                    var scale=radius*(1.14f+.49f*k-.14f*j);
                    Cloud(p,Vector3.one*scale,Chain(tail,1),j,k);
                }
                CaudalCrest(a,tip,axis*reach*1.28f,side,radius*.8f,radius*.55f,Chain(tail,1),1);
                StormFork(tip+axis*(.26f*reach),axis*(.26f*reach+radius),
                    side*radius,Vector3.Cross(axis,side)*radius*(1.14f+.49f*k),Chain(tail,1));
            }
            else
            {
                for(int i=0;i<count;i++)
                {
                    float phi=i*2*PI/count;
                    var radial=side*Cos(phi)+Vector3.right*Sin(phi);
                    var across=Vector3.Cross(axis,radial);
                    float opening=a==Aspect.Bloom?1.051f:a==Aspect.Sun?1.24f:a==Aspect.Moon?.741f:.46f;
                    float span=.893f+.199f*Cos(phi*3.61f);
                    var basePoint=root+radial*radius*.61f;
                    var aim=tip+reach*(axis*span+radial*(opening*k*(1-.64f*stretched)));
                    float breadth=a==Aspect.Bloom?1.14f:a==Aspect.Sun?.72f:.91f;
                    if(a==Aspect.Moon)
                    {
                        Vector3 Ribbon(float t)=>Vector3.Lerp(basePoint,aim,t)+side*(.451f*reach*Sin(2*PI*t+phi)*t);
                        Vane(a,Ribbon,_=>Chain(tail,1),across,radius,.421f*radius,k,phi,.147f*k,true);
                        Thread(Ribbon,_=>Chain(tail,1),radius*.114f,Mid(a),Light(a),Detail.Pearl);
                    }
                    else CaudalCrest(a,basePoint,aim-basePoint,across,radius*breadth,radius*.61f,Chain(tail,1),i);
                }
                if(a is Aspect.Bloom or Aspect.Sun)
                    Jewel(tip+axis*reach*.63f,Vector3.one*.338f*reach,Chain(tail,1),Aspect.Sun);
            }
            Bud(Trait.Tail,first,root);
        }

        // Separate wisps spill off the two flanks. They start under the
        // crystal line, travel down and curl backward into the wake. Each
        // ribbon uses its own phase and is weighted to the nearest vertebrae.
        void ColdWake(float length,bool paddle)
        {
            int wisps=paddle?7:Max(3,RoundToInt(length*1.23f));
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<wisps;i++)
            {
                int first=mesh.Count;
                float u=(i+(s>0?.66f:.31f))/wisps;
                float t=paddle?Lerp(.214f,.879f,u):Lerp(.673f,.953f,u);
                float phase=2.17f*i+1.64f*s;
                var socket=TailSurface(t,s*(1.055f+.188f*Sin(phase)));
                float trail=Min(length*.37f,1.021f+.22f*Cos(phase));
                float roll=.24f+.067f*Sin(phase);
                // Fall past the belly before the wake fans out. Measure this
                // separately at each station on the gently sloping paddle.
                float belly=TailSurface(t,-PI).y;
                float drop=Max(.686f,socket.y-belly+.341f)+.131f*Sin(phase);
                float fall=Min(Max(0,socket.y-.255f),drop);
                float girth=(.164f+.088f*Sin(PI*u))*(paddle?1:.78f);
                Vector3 Mist(float v)
                {
                    float curl=Sin(v*PI*2.62f+phase)*Sin(v*PI);
                    var p=socket+new Vector3(s*(roll*Sin(v*PI*.911f)+.264f*v+.063f*curl),
                        .074f-.069f*v-fall*Ease(.041f,.673f,v)+.072f*curl,
                        trail*(v*v*.74f+.26f*v+.069f*curl));
                    p.y=Max(.265f,p.y);
                    return p;
                }
                Skin At(float v)=>Chain(tail,Min(1,t+v*trail/length*.713f));
                mesh.Tube(Mist,v=>new Vector2(.93f,.642f)*girth*Pow(Max(0,Sin(PI*v)),.642f),
                    v=>Mix(Hex(0xd0ffff),Hex(0x82c5fa),v),At,Finish.Petal,19,10,Vector3.right);
                DetailRange(first,Detail.Mist,phase,.117f+.047f*Sin(phase));
                Bud(Trait.Tail,first,socket);
            }
        }
    }
}
