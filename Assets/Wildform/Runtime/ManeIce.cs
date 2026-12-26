using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A Glacier is one fluted solid. Neighbouring prisms share their
        // valleys, the fold continues across the centre, and only the broken
        // ends of the ridges can part. A separate vertex on each face lets
        // the bevel catch a sharp reflection even in a moving pose.
        readonly struct IceFace
        {
            public readonly Vector3 P;
            public readonly Skin Joint;
            public readonly float Across,Height,Station;

            public IceFace((Vector3 p,Skin joint) at,float x,float h,float t)
            {
                (P,Joint)=at;
                Across=x;
                Height=h;
                Station=t;
            }
        }

        delegate (Vector3,Skin) IceSurface(float x,float t,float h);

        void IceFold(ManeStyle style,IceSurface surface,int count,float scale,
            int mistStride,bool closed=false)
        {
            const int columns=5,rows=7;
            var front=new IceFace[rows,columns];
            var back=new IceFace[rows,columns];
            float growth=style.Branch;

            void Pane(IceFace a,IceFace b,IceFace c,IceFace d)
            {
                int Paint(IceFace v)
                {
                    float l=Clamp01(.43f*Max(0,v.Height)+.42f*v.Station+.28f*Ease(.7f,1,v.Station));
                    var blue=Mix(Hex(0x092c7d),Hex(0x40c4f3),l);
                    var color=Mix(blue,Color.white,.851f*Ease(.72f,1,v.Station));
                    return mesh.Point(v.P,color,v.Joint,Finish.Satin,v.Across,v.Height,v.Station);
                }
                // At the lip and the root a side panel closes to a point.
                int first=Paint(a);
                if(a.P!=b.P)Paint(b);
                Paint(c);
                if(c.P!=d.P)Paint(d);
                if(mesh.Count-first>=3)mesh.Tri(first,first+1,first+2);
                if(mesh.Count-first==4)mesh.Tri(first,first+2,first+3);
            }

            for(int i=0;i<count;i++)
            {
                float phase=(i+.5f)*2.39996f;
                float cut=.72f+.11f*Cos(2*phase)+.08f*Sin(phase);
                // Long, nearly flat planes taper into narrower end facets.
                // The shared columns depend on the seam index alone.
                for(int j=0;j<columns;j++)
                {
                    float x=j switch {
                        0=>-1,1=>-.57f,2=>.16f*Sin(phase),3=>.53f,_=>1
                    };
                    float ridge=1-Abs(x);
                    float u=(2*i+x+1)/count-1;
                    if(closed && i==count-1 && j==columns-1)u=-1;
                    float seam=Cos(u*PI*6);
                    float peak=.72f+.063f*seam+ridge*cut*(.137f+.321f*growth);
                    float cross=j switch {1=>.61f,2=>1,3=>.78f,_=>.38f};
                    for(int k=0;k<rows;k++)
                    {
                        float f=k switch {0=>0,1=>.154f,2=>.322f,3=>.547f,4=>.73f,5=>.884f,_=>1};
                        float h=cross*Pow(Clamp01(Sin(f*PI)),.48f);
                        if(k==rows-1)h=0;
                        float t=f*Lerp(.94f+.037f*seam,peak,f*f*f);
                        t+=.056f*ridge*Sin(phase+3*f)*Sin(f*PI);
                        if(k==rows-1)t=peak;
                        front[k,j]=new IceFace(surface(u,t,h),x,h,f);
                        back[k,j]=new IceFace(surface(u,t,-h),x,-h,f);
                    }
                }
                int begin=mesh.Count;
                for(int k=1;k<rows;k++)
                {
                    for(int j=1;j<columns;j++)
                    {
                        Pane(front[k-1,j-1],front[k,j-1],front[k,j],front[k-1,j]);
                        Pane(back[k-1,j-1],back[k-1,j],back[k,j],back[k,j-1]);
                    }
                    if(!closed && i==0)
                        Pane(front[k-1,0],back[k-1,0],back[k,0],front[k,0]);
                    if(!closed && i==count-1)
                        Pane(back[k-1,4],front[k-1,4],front[k,4],back[k,4]);
                }
                DetailRange(begin,Detail.Glacier,phase);
                // Fine reflected edges run only along the bevels. Their end
                // points are vertices of the crystal with matching bones.
                if(style.Step>=3 && i%3<=style.Step-3)
                {
                    int side=Sin(phase)>0?3:1;
                    int edge=mesh.Count;
                    for(int k=2;k<rows;k++)
                    {
                        var a=front[k,2];
                        var b=front[k,side];
                        float t=(k-2f)/(rows-3);
                        mesh.Point(a.P,Color.white,a.Joint,Finish.Petal,-1,0,t);
                        mesh.Point(Vector3.Lerp(a.P,b.P,.081f*Sin(PI*t)),Color.white,a.Joint,Finish.Petal,1,0,t);
                        if(k>2)mesh.Band(mesh.Count-4,2,side==3,false);
                    }
                    DetailRange(edge,Detail.ManeLight,phase);
                }
                if(mistStride>0 && i%mistStride==0)
                {
                    var node=front[4+i%2,2];
                    var breeze=new Vector3(Sign(node.P.x),-.083f,.34f);
                    FrostFall(style,node.P,node.Joint,breeze.normalized,phase,scale);
                }
            }
        }

        // The collar samples the same bindings and clearance envelope as the
        // natural ruff. Its cross-section curves from the ears under the jaw.
        void FreezeCollar(ManeStyle style,Func<float,float,float,Vector3> point,float arc,float loft)
        {
            float scale=.4f+.6f*L(Trait.Mane);
            float k=style.Branch;
            (Vector3,Skin) Collar(float x,float t,float h)
            {
                float angle=x*arc;
                float sweep=Sin(angle)*scale*t*t;
                float a=angle+sweep*.337f;
                float radius=loft*((.87f+.43f*k)*t+.117f*Sin(PI*t)+.123f*h);
                float depth=.116f+.691f*t*t-(.266f+.114f*k)*h;
                var p=point(a,radius-.084f,depth);
                int n=maneJoints.Length;
                int joint=maneJoints[(RoundToInt(angle*n/(2*PI))+n)%n];
                return (p,new Skin(head,joint,Ease(.21f,.946f,t)));
            }
            int flutes=Max(5,RoundToInt((15+style.Step*2)*arc/PI));
            IceFold(style,Collar,flutes,scale,flutes>18?2:1,arc>=PI);
        }

        // On a full ruff the back of the collar continues onto the shoulders.
        void FreezeNape(ManeStyle style,Vector3 poll,float crest,float wide,float back,
            float lift,float sweep,float volume)
        {
            float k=style.Branch;
            (Vector3,Skin) Nape(float x,float t,float h)
            {
                float theta=x*1.71f;
                float side=Sin(theta),temple=Abs(side);
                float roll=Ease(0,.43f,t);
                float r=.43f*volume+h*(.149f+.212f*k)*volume;
                float dx=side*(wide*(.63f+.45f*roll)+r*roll);
                float dy=Lerp(crest*.846f,lift,roll)-temple*(crest+.21f*roll);
                dy-=Ease(.26f,1.21f,t)*(lift-back+.53f*temple);
                dy+=Cos(theta)*h*volume*.275f;
                float dz=t*sweep*(1-.19f*temple)*(.87f+.34f*k);
                var p=poll+new Vector3(dx,dy,dz);
                p.y=Max(.32f,p.y);
                return (p,new Skin(head,body,Ease(.02f,.514f,t)));
            }
            IceFold(style,Nape,9+style.Step,1,2);
        }

        // Capture the three fitted rows at build time. A lock's root, curl
        // and tip share mutable joint indices during construction, so sample
        // the skin immediately, before the next lock is laid out.
        sealed class FrozenCurtain
        {
            const int samples=12;
            readonly Vector3[,] paths=new Vector3[3,samples+1];
            readonly Vector3[,] hairline=new Vector3[3,samples+1];
            readonly Skin[,] joints=new Skin[3,samples+1];
            readonly int count;
            public float Thickness { get; private set; }

            public FrozenCurtain(int lockCount)=>count=lockCount;

            public void Sample(int row,int j,Func<float,Vector3> path,Func<float,Skin> skin,float size)
            {
                for(int i=0;i<=samples;i++)
                {
                    float t=i/(float)samples;
                    var p=path(t);
                    paths[row,i]+=p/count;
                    if(j==0)
                    {
                        hairline[row,i]=p;
                        joints[row,i]=skin(t);
                    }
                }
                Thickness+=size/(3*count);
            }

            public Vector3 At(int row,float t)
            {
                float u=t*samples;
                int i=Clamp((int)u,0,samples-1);
                // The first root follows the poll. Fade into the average
                // arc only once the mantle has cleared the skull.
                var edge=Vector3.LerpUnclamped(hairline[row,i],hairline[row,i+1],u-i);
                var span=Vector3.LerpUnclamped(paths[row,i],paths[row,i+1],u-i);
                return Vector3.Lerp(edge,span,.63f*Ease(.14f,1,t));
            }

            public Skin Joint(int row,float t)=>joints[row,Clamp(RoundToInt(t*samples),0,samples)];
        }

        void FreezeCurtain(ManeStyle style,FrozenCurtain ice)
        {
            float k=style.Branch;
            float scale=.4f+.6f*L(Trait.FlowMane);
            float breadth=ice.Thickness;
            // The central facets extrapolate beyond the last lock sample.
            // Turn that overhang up before it meets a raised, swaying tail.
            float stop=HasSlot(Slot.Tail)?TailJoin()-.58f:float.PositiveInfinity;
            (Vector3,Skin) Curtain(float x,float t,float h)
            {
                float f=Abs(x);
                float turn=f*PI*.58f;
                float s=Sign(x);
                int row=x<0?1:0;
                float along=t*(1.094f-.193f*f);
                var crest=ice.At(2,along);
                var hem=ice.At(row,along);
                var p=Vector3.Lerp(crest,hem,Pow(f,1.47f));
                float roll=Ease(.012f,.37f,t);
                float bow=Sin(PI*Clamp01(t));
                float radius=breadth*(.87f+.77f*k);
                p.x=s*Sin(turn)*(Abs(hem.x)+radius*(.79f+h)*roll);
                p.y+=scale*bow*(.53f-1.14f*f)+Cos(turn)*h*radius;
                p.y-=scale*roll*.47f*f*f;
                p.z+=scale*(k*t*t*(.43f-.64f*f)-.36f*f*bow);
                if(p.z>stop)
                {
                    float past=p.z-stop;
                    float turnUp=past*past/(.15f+past)*Ease(.16f,.82f,t);
                    p.z-=turnUp;
                    p.y+=.64f*turnUp;
                }
                p.y=Max(.42f,p.y);
                return (p,ice.Joint(f<.46f?2:row,along));
            }
            IceFold(style,Curtain,8+style.Step,scale,1);
        }
    }
}
