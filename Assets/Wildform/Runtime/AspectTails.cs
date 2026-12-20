using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A twisting lock can roll through a half turn. Follow the actual
        // vertices of its two faces so the lightning never slips inside it.
        void StormVein(int start,int rings,int sides,Func<float,Skin> skin,float width,float phase)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Spark(float t)
                {
                    float beat=Repeat(phase*.237f+2.073f*t,1);
                    float zig=beat<.39f?Lerp(-.33f,1,beat/.39f):beat<.51f?
                        Lerp(1,-1,(beat-.39f)/.12f):Lerp(-1,-.33f,(beat-.51f)/.49f);
                    float arc=((s>0?.25f:.75f)+.103f*zig)*sides;
                    int j=FloorToInt(arc);
                    float row=t*rings;
                    int i=Min(FloorToInt(row),rings-1);
                    Vector3 Face(int r)
                    {
                        int p=start+r*sides+j;
                        return Vector3.Lerp(mesh.Position(p),mesh.Position(p+1),arc-j);
                    }
                    return Vector3.Lerp(Face(i),Face(i+1),row-i);
                }
                Thread(Spark,skin,width,Mid(Aspect.Storm),Light(Aspect.Storm),
                    Detail.Bolt,rings,.919f,phase);
            }
        }

        // A pair of forks wraps the cloudy tip from the base to the far lobe.
        void StormFork(Vector3 center,Vector3 axis,Vector3 side,Vector3 depth,Skin joint)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Arc(float t)
                {
                    float zig=t<.45f?Lerp(-.62f,.51f,t/.45f):t<.55f?
                        Lerp(.51f,-.54f,(t-.45f)/.1f):Lerp(-.54f,.64f,(t-.55f)/.45f);
                    return center+axis*(2*t-1)+side*zig+
                        depth*(s*1.064f*Pow(Max(0,Sin(t*PI)),.293f));
                }
                Thread(Arc,_=>joint,depth.magnitude*.082f,Mid(Aspect.Storm),Light(Aspect.Storm),
                    Detail.Bolt,24,.83f,s);
            }
        }

        // Each brush still owns its entire articulated chain, including the
        // central one. A train lies flat and fans out, a spirit rises upright.
        void AspectFan(Trait part,Func<float,Vector3> path,Func<float,Skin> skin,
            Vector3 across,float spread,int number,float length)
        {
            var a=genes.AspectOf(part);
            float k=Power(part),phase=number*1.79f;
            bool brush=part==Trait.SpiritTails;
            float w=(brush?.119f*length:.139f+.128f*L(part))*(.78f+.28f*k);
            if(Has(Branch.EyeFan))w*=1+.31f*L(Branch.EyeFan);
            if(brush && a==Aspect.Fire)w*=.86f;
            Vector3 Arc(float t)
            {
                float flick=a switch {
                    Aspect.Fire=>.39f*Sin(t*8+phase),Aspect.Frost=>-.36f,
                    Aspect.Moon=>1.41f*Sin(PI*t),Aspect.Bloom=>.57f*Sin(6*t),
                    Aspect.Storm=>.66f*Sin(12*t+phase),_=>-.23f*Sin(PI*t)
                };
                float rise=brush?1.15f:.66f;
                var p=path(t)+w*k*(across*(flick*t)+Vector3.up*(rise*t*t*t));
                if(brush)p+=Vector3.up*(length*.064f*k*t*Sin(PI*t));
                if(brush && a==Aspect.Fire)
                    p+=Vector3.up*(t*t*length*k*(.095f+.21f*Abs(spread)));
                return p;
            }
            if(a==Aspect.Fire)
            {
                Blaze(Arc,skin,across,w,k,phase,brush?2:1,brush);
                return;
            }
            if(a==Aspect.Storm && brush)
            {
                Vane(a,Arc,skin,across,w*1.11f,w*.96f,k,phase,0,false,
                    t=>Pow(Max(.001f,Sin(t*PI)),.64f)*(1.33f-.44f*t),39);
                for(int j=0;j<5;j++)
                {
                    float t=(j+.83f)/6.96f;
                    float r=w*(.85f+.34f*Sin(PI*t)+.13f*Sin(j*4));
                    Cloud(Arc(t)+across*w*.46f*Sin(3.35f*j+1),new Vector3(.94f,1.18f,1.22f)*r,skin(t),phase+j*.66f,k);
                }
                for(int s=-1;s<=1;s+=2)
                    Thread(t=>Arc(t)+w*Sin(PI*t)*(across*.59f*Sin(PI*t*8+phase)+Vector3.forward*1.49f*s),
                        skin,.116f*w,Mid(a),Light(a),Detail.Bolt,35,.85f,phase);
                return;
            }
            float spreadWidth=w*(brush?1.19f:1);
            int quill=mesh.Count;
            Vane(a,Arc,skin,across,spreadWidth,w*(brush?.64f:.243f),k,phase,
                a==Aspect.Moon?.137f*k:0,a==Aspect.Moon && !brush,
                brush?null:t=>PlumeWidth(t)*(a==Aspect.Sun?.61f+.39f*Sin(PI*t):1),41,20);
            if(a==Aspect.Bloom && brush)
            {
                var tip=Arc(.78f);
                Daisy(tip+new Vector3(.02f,.04f,-.12f),new Vector3(spread,.58f,-1),w*.65f,skin(.78f),phase);
            }
            if(!brush || a==Aspect.Sun || a==Aspect.Moon)
            {
                var normal=Vector3.Cross(Vector3.forward,across).normalized;
                float offset=brush?.57f:.24f;
                if(a==Aspect.Storm)StormVein(quill,41,20,skin,.084f*w,phase);
                else Thread(t=>Arc(t)+normal*(offset*w*Sin(t*PI)),skin,.088f*w,Deep(a),Light(a),Detail.Inlay,36);
                if(Has(Branch.EyeFan) || a==Aspect.Sun)
                    Jewel(Arc(.74f)+normal*.24f*w,Vector3.one*w*.32f,skin(.74f),a);
            }
        }

        void AspectTail(Trait part,Aspect a,Func<float,Vector3> path,float rank,float k)
        {
            int first=mesh.Count;
            var tip=path(1);
            var joint=tail[^1];
            float phase=rank*1.3f;
            float reach=(.63f+.41f*rank)*(.58f+.59f*k);
            if(part is Trait.SpadeTail or Trait.TuftTail)
            {
                bool spade=part==Trait.SpadeTail;
                float span=reach*(spade?1.15f:.91f);
                var socket=path(spade?.911f:.858f);
                var axis=(tip-socket).normalized;
                var top=Vector3.up;
                var across=spade?Vector3.forward:Vector3.right;
                if(Has(Branch.FlameTail) || Has(Branch.FrostTail))span*=1.22f;
                if(a==Aspect.Fire)
                {
                    // Replace the entire blade with a torch, tilted into the
                    // slipstream. A brush instead burns in a low spreading fan.
                    if(spade)
                    {
                        Vector3 Flame(float t)=>Curve(socket,tip+top*.06f,tip+span*(.49f*axis+.56f*top),
                            tip+span*(1.364f*top+Vector3.forward*.173f),t);
                        Blaze(Flame,_=>joint,Vector3.right,.259f*span,k,phase,5);
                        for(int s=-1;s<=1;s+=2)
                        {
                            var edge=span*Vector3.forward*s;
                            var start=Flame(.214f);
                            Vector3 Fork(float t)=>Curve(start,Flame(.333f)+edge*.372f,
                                Flame(.497f)+edge*.262f,Flame(.711f+s*.081f)+edge*.413f,t);
                            Blaze(Fork,_=>joint,Vector3.right,.137f*span,k,s*1.73f,0,false);
                        }
                    }
                    else
                        for(int j=-2;j<=2;j++)
                        {
                            var end=tip+span*new Vector3(.253f*j,1.2f-.233f*Abs(j),.26f+.19f*Cos(4*j));
                            Blaze(t=>Curve(socket,tip,end,t),_=>joint,across,span*(j==0?.26f:.169f),k,2.17f*j,1,j==0);
                        }
                }
                else if(a==Aspect.Storm)
                {
                    if(spade)
                    {
                        Vector3 Zig(float t)
                        {
                            float offset=t<.5f?t*.63f:t<.6f?.315f-(t-.5f)*4.28f:(t-.6f)*1.13f-.113f;
                            return socket+span*new Vector3(0,offset+.43f*t,t*1.39f);
                        }
                        Vane(a,Zig,_=>joint,top,.232f*span,.085f*span,k,0,0,false,
                            t=>.36f+.69f*Sin(t*PI)-.36f*t,30);
                        for(int s=-1;s<=1;s+=2)Thread(t=>Zig(t)+Vector3.right*s*(.07f*span*Sin(PI*t)),
                            _=>joint,.048f*span,Light(a),Light(a),Detail.Bolt,30);
                    }
                    else
                    {
                        for(int j=0;j<8;j++)
                        {
                            var p=tip+span*(RadialBlade(j*2.4f)*.246f+top*(.134f+.133f*Cos(j*3)));
                            Cloud(p,new Vector3(.295f,.328f,.31f)*span,joint,j,k);
                        }
                        StormFork(tip+top*.135f*span,Vector3.forward*.397f*span,
                            top*.338f*span,Vector3.right*.518f*span,joint);
                    }
                }
                else if(spade && a==Aspect.Moon)
                {
                    Vector3 Moon(float t)=>tip+span*new Vector3(0,.612f*Sin(4.65f*(t-.35f))+.226f,
                        .578f*(1-Cos(4.65f*(t-.35f))));
                    Vane(a,Moon,_=>joint,Vector3.forward,.234f*span,.102f*span,k,0,0,false,null,41);
                    Jewel(tip+span*new Vector3(0,.262f,.62f),Vector3.one*.128f*span,joint,a);
                }
                else
                {
                    int count=spade?a==Aspect.Sun?9:a==Aspect.Bloom?1:3:a==Aspect.Moon?5:8;
                    for(int j=0;j<count;j++)
                    {
                        float f=count==1?0:j/(float)(count-1)-.5f;
                        float angle=f*(a==Aspect.Sun?3.97f:1.62f);
                        var dir=spade?(axis*Cos(angle)+new Vector3(0,axis.z,-axis.y)*Sin(angle)).normalized:
                            (top*(.65f+.32f*Cos(2*j))+RadialBlade(2.4f*j)*(.27f+.46f*Abs(f))).normalized;
                        var end=tip+dir*span*(1-.61f*Abs(f));
                        float w=(spade?count==1?.422f:a==Aspect.Frost?.183f:.126f:.201f)*span;
                        Vector3 Blade(float t)=>Curve(socket,tip+dir*span*.32f,end,t);
                        Vane(a,Blade,_=>joint,spade?top:across,w,w*.49f,k,j,a==Aspect.Moon?.07f*k:0);
                    }
                    if(a==Aspect.Bloom && !spade)Daisy(tip+top*.52f*span,top+Vector3.right,.53f*span,joint);
                    if(a==Aspect.Sun)Jewel(tip+(spade?axis:top)*.21f*span,Vector3.one*.254f*span,joint,a);
                }
                Bud(part,first,socket);
                return;
            }
            if(part==Trait.CrescentTail)
            {
                // Two asymmetric flukes, cut as opposing scythes, leaves,
                // jagged lightning, crystal fans, solar rays or tongues of fire.
                for(int s=-1;s<=1;s+=2)
                {
                    int count=a switch { Aspect.Sun=>5,Aspect.Frost=>3,Aspect.Fire=>2,_=>1 };
                    float h=s>0?.66f+.64f*rank:Min(.54f+.47f*rank,Max(.15f,tip.y-.21f));
                    for(int j=0;j<count;j++)
                    {
                        float f=j/(float)count;
                        Vector3 Fluke(float t)
                        {
                            float bow=a switch {
                                Aspect.Moon=>-.47f*Sin(PI*t),Aspect.Storm=>.16f*Sin(PI*3*t),
                                Aspect.Bloom=>-.28f*Sin(PI*t),_=>-.096f*Sin(PI*t)
                            };
                            return tip+new Vector3(0,s*h*t*(1-.78f*f),
                                -.127f+t*(.53f+.39f*rank+.38f*f)+k*bow);
                        }
                        if(a==Aspect.Fire)Blaze(Fluke,_=>joint,Vector3.forward,.169f*reach,k,s+j,2,false);
                        else
                        {
                            int blade=mesh.Count;
                            Vane(a,Fluke,_=>joint,Vector3.forward,(count>1?.154f:.344f)*reach,.089f*reach,k,
                                j,0,a==Aspect.Moon && j>0);
                            if(a==Aspect.Storm)StormVein(blade,23,16,_=>joint,.035f*reach,s);
                        }
                    }
                }
                Bud(part,first,tip);
                return;
            }
            bool silk=part==Trait.SilkenTail;
            int locks=silk?9:a==Aspect.Sun?5:3;
            float girth=silk?.18f:.165f;
            for(int j=0;j<locks;j++)
            {
                float theta=j*2*PI/locks;
                float f=j/(float)(locks-1);
                var radial=new Vector3(Cos(theta),Sin(theta),0);
                float start=silk?.127f:.437f;
                float U(float t)=>Lerp(start,1,t);
                Vector3 Sweep(float t)
                {
                    float u=U(t);
                    var p=path(u);
                    var tangent=(path(Min(1,u+.002f))-path(u-.002f)).normalized;
                    var upright=Vector3.Cross(tangent,Vector3.right).normalized;
                    float angle=theta+t*(a switch {Aspect.Bloom=>4.36f,Aspect.Storm=>7.28f,Aspect.Frost=>0,Aspect.Moon=>3.84f,_=>1.03f});
                    float r=(silk?.24f:.104f)*Ease(0,.18f,t);
                    r+=girth*k*(a==Aspect.Storm?.97f:.72f)*t;
                    var sweep=(Vector3.right*Cos(angle)+upright*Sin(angle))*r;
                    if(silk)sweep+=Vector3.up*.128f*t*Sin(9*t+theta);
                    float extension=(silk?.76f:.41f)*reach*(.71f+.273f*Cos(3*j));
                    p+=sweep+t*t*extension*(silk?Vector3.forward:tangent);
                    if(!silk)
                    {
                        float fork=2*f-1;
                        p.y+=k*t*t*(a switch {
                            Aspect.Frost=>fork*.652f,Aspect.Sun=>fork*.517f,
                            Aspect.Fire=>.57f+.41f*fork,Aspect.Storm=>.28f*Sin(9*t+theta),
                            _=>.46f*Cos(6*t+theta)
                        });
                    }
                    if(a==Aspect.Fire)p.y+=k*.59f*t*t*t;
                    if(a==Aspect.Moon)p.y+=k*.44f*Sin(2*PI*t)*t;
                    p.y=Max(p.y,.186f);
                    return p;
                }
                Skin JointAt(float t)=>Chain(tail,U(t));
                float w=girth*(.57f+.32f*k);
                if(a==Aspect.Fire)Blaze(Sweep,JointAt,radial,w,k,theta,1,j==0);
                else if(a==Aspect.Bloom && silk)
                {
                    Thread(Sweep,JointAt,w*.32f,Deep(a),Mid(a),Detail.Leaf,36);
                    for(int n=0;n<4;n++)
                    {
                        float t=.19f+.211f*n;
                        var p=Sweep(t);
                        Blade(p,RadialBlade(theta),.37f*reach,.16f*reach,.137f*reach,.127f,
                            _=>JointAt(t),Deep(a),Mid(a),Light(a));
                    }
                    if(j%3==0)Daisy(Sweep(.95f),Vector3.up+radial,reach*.136f,JointAt(.95f),theta);
                }
                else
                {
                    int lockStart=mesh.Count;
                    Vane(a,Sweep,JointAt,radial,w,.43f*w,k,theta,a==Aspect.Moon?.093f*k:0,
                        a==Aspect.Moon && silk,null,38);
                    if(a==Aspect.Storm)StormVein(lockStart,38,16,JointAt,w*.143f,theta);
                }
            }
            Bud(part,first,path(.39f));
        }
    }
}
