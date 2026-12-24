using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Normalized paths use the same skin and local scale as their mount.
        // A thin, tapered filament costs very little even around a long arc.
        void Filament(AspectMount m,Func<float,Vector3> path,float width,Color a,Color b,Detail material,
            int rings=12,float phase=0,float drift=0,bool tapered=true)
        {
            int start=mesh.Count;
            mesh.Tube(path,t=>Vector2.one*(width*m.Size*(tapered?Pow(Max(0,Sin(t*PI)),.52f):1)),
                t=>Mix(a,b,t),_=>m.Joint,Finish.Petal,rings,5);
            DetailRange(start,material,phase,drift*m.Size);
        }

        void Streak(AspectMount m,Vector3 a,Vector3 b,float width,Color dye,Detail detail,
            float phase=0,float motion=0)
        {
            if((a-b).sqrMagnitude<1e-8f)return;
            Filament(m,t=>Vector3.Lerp(a,b,t),width,dye,dye,detail,4,phase,motion);
        }

        void Orb(AspectMount m,Vector3 center,float radius,Color dye,Detail detail,
            float phase=0,float motion=0,int sides=8)
        {
            int start=mesh.Count;
            mesh.Oval(center,Vector3.one*(radius*m.Size),dye,m.Joint,Finish.Petal,default,sides,Max(4,sides*2/3),
                Shade(dye,.64f));
            DetailRange(start,detail,phase,motion*m.Size);
        }

        void Spark(AspectMount m,Vector3 p,float radius,Color tint,float phase,float drift=0)
        {
            // A bright four-point core seen from the side or overhead.
            int start=mesh.Count;
            float size=radius*m.Size;
            foreach(var axis in new[]{m.Up,m.Across,m.Face})
            {
                float half=(axis==m.Up?1.41f:.81f)*size;
                mesh.Tube(t=>p+axis*((2*t-1)*half),
                    t=>Vector2.one*(.193f*size*Pow(Clamp01(1-Abs(2*t-1)),2.36f)),_=>tint,_=>m.Joint,
                    Finish.Petal,6,4);
            }
            DetailRange(start,drift>0?Detail.Scatter:Detail.Spark,phase,m.Size*drift);
            if(drift<=0)Orb(m,p,radius*1.03f,tint,Detail.Corona,phase);
        }

        void Halo(AspectMount m,Vector3 center,Vector3 u,Vector3 v,float width,Color dye,
            float phase=0,float start=0,float span=PI*2,Detail material=Detail.Orbit)
        {
            Vector3 Path(float t)
            {
                float angle=start+t*span;
                return center+m.Size*(u*Cos(angle)+v*Sin(angle));
            }
            bool open=Abs(span)<PI*2-.01f;
            Filament(m,Path,width,dye,Color.Lerp(dye,Color.white,.35f),material,42,phase,0,open);
        }

        // Closed, keeled blades with a changing section. Fine vanes, leaves,
        // flames and petals share topology but have different profiles.
        void Blade(AspectMount m,Func<float,Vector3> line,Vector3 across,float half,float depth,
            Color a,Color b,Detail material,float phase=0,float wind=0,int rings=13)
        {
            float Width(float t)
            {
                float bell=Clamp01(Sin(t*PI));
                return material switch {
                    Detail.Petal or Detail.Drift=>Pow(bell,.43f)*(.49f+.98f*t),
                    Detail.Plume=>Pow(bell,.59f)*(1.15f-.35f*t)*(.91f+.09f*Cos(14*PI*t)),
                    Detail.Sap=>Pow(bell,.72f)*(1.37f-.79f*t)*(.9f+.1f*Cos(t*12*PI)),
                    Detail.Solar=>Min(.35f+1.4f*t,2.11f*(1-t)),
                    Detail.Flame=>Pow(bell,.52f)*(1.68f-1.36f*t),
                    _=>Pow(bell,.73f)
                };
            }
            int first=mesh.Count;
            mesh.Tube(line,t=>new Vector2(half,depth)*(m.Size*Width(t)),t=>Mix(a,b,Ease(0,.93f,t)),
                _=>m.Joint,Finish.Petal,rings,8,across);
            DetailRange(first,material,phase,wind*m.Size);
        }

        // A cut crystal has flat side faces, a narrow bevel and a separate
        // pyramidal termination. Duplicate the edges so the normals stay sharp.
        void Shard(AspectMount m,Vector3 a,Vector3 b,float radius,Color rootTint,Color tipTint,
            Detail material,float phase,int faces=6,float cut=.74f,float lift=0)
        {
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Abs(axis.z)>.92f?Vector3.right:Vector3.forward).normalized;
            var v=Vector3.Cross(axis,u);
            float w=radius*m.Size;
            int start=mesh.Count;
            for(int j=0;j<faces;j++)
            {
                var startAngle=2*PI*j/faces+phase;
                var endAngle=startAngle+2*PI/faces;
                Vector3 Corner(float angle)=>w*(Cos(angle)*u+Sin(angle)*v);
                var l=Corner(startAngle);
                var r=Corner(endAngle);
                float gleam=.63f+.37f*Cos(3.26f*j+.8f);
                void Edge(float t,float size,float shade,float tint)
                {
                    var p=Vector3.Lerp(a,b,t);
                    var c=Shade(Mix(rootTint,tipTint,tint),shade);
                    mesh.Point(p+size*l,c,m.Joint,Finish.Petal,-1,gleam,t);
                    mesh.Point(p+size*r,c,m.Joint,Finish.Petal,1,gleam,t);
                }
                void Quad()
                {
                    int i=mesh.Count-4;
                    mesh.Tri(i,i+1,i+2);
                    mesh.Tri(i+1,i+3,i+2);
                }
                Edge(0,.003f,.61f,0);
                Edge(.17f,.9f,gleam,0);
                Quad();
                Edge(cut,1,gleam,.61f);
                Quad();
                Edge(cut,1,.77f+.23f*gleam,.88f);
                Edge(1,.002f,1,1);
                Quad();
            }
            DetailRange(start,material,phase,lift*m.Size);
        }
    }
}
