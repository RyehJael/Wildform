using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A design is fitted in its parent's coordinate system. These marks
        // describe material and movement along its actual stem, ray or vane.
        // Values are shared with AspectSurface.hlsl.
        enum Detail { Natural, Ember, Ice, Leaf, Nimbus, Pearl, Gilt, Bolt, Blossom, Veil, Halo, Cinder, Inlay, Mist, Antler, Dew, Aurora, Glint, Breeze,
            Coal, Magma, Plume, Prism, Snow, Petal, Sap, Gale, Arc, Umbra, Corona,
            Spark, Orbit, Rain, Drift, Flame, AuroraEdge, Solar, Night, Scatter, Discharge,
            Mane, ManeVeil, ManeLight, Vine, Glacier, Rime, Shadow,
            Quill, Patagium, Lobe, LobeGlass, FlightLine, FlightSilk,
            TailDock, TailLock, TailPlume, TailFiber, TailFoil, TailRay, TailRidge, TailBlade, TailScale, TailDust, Crown, Shell, ShellFilm, ShellPlate, Lava, Tempest,
            Back, BackEdge, BackFilm, Side, SideEdge, SideFilm, Pinna, Helix, EarFilm, TideFilm, Cuticle, Bark }
        readonly List<(int start,int end,Detail type,float phase,float sway,float from,float to)> details=new();
        Material veil;
        float Power(Trait part)=>genes.AspectRank(part)/(float)Catalogue.MaxRank;
        // Shorter strands inherit the motion of the section they grow on.
        // The unscaled parameter remains in UV0.w for their own shading.
        void DetailRange(int start,Detail type,float phase=0,float sway=0,float from=0,float to=1)
            => details.Add((start,mesh.Count,type,phase,sway,from,to));

        static Color Deep(Aspect a) => Hex(a switch {
            Aspect.Fire=>0x72152d, Aspect.Frost=>0x214394, Aspect.Bloom=>0x105847,
            Aspect.Storm=>0x302056, Aspect.Moon=>0x36246e, _=>0xa1421a
        });
        static Color Mid(Aspect a) => Hex(a switch {
            Aspect.Fire=>0xff5613, Aspect.Frost=>0x33beef, Aspect.Bloom=>0x42b660,
            Aspect.Storm=>0x8558cc, Aspect.Moon=>0x7f83ef, _=>0xffb020
        });
        static Color Light(Aspect a) => Hex(a switch {
            Aspect.Fire=>0xffed65, Aspect.Frost=>0xc8ffff, Aspect.Bloom=>0xe8fa78,
            Aspect.Storm=>0x91edff, Aspect.Moon=>0xcefaff, _=>0xfff7b2
        });
        // Solid structures (claws, fins and wing panels) have a fixed
        // finish. Only Blaze and Cloud opt into the moving materials.
        static Detail SurfaceOf(Aspect a)=>a switch {
            Aspect.Fire=>Detail.Gilt, Aspect.Storm=>Detail.Blossom, _=>(Detail)a
        };

        static bool Translucent(Detail type)=>type is
            Detail.Veil or Detail.Halo or Detail.Mist or Detail.Aurora or Detail.Glint or
            Detail.Gale or Detail.Corona or Detail.Spark or Detail.Orbit or Detail.Rain or
            Detail.Drift or Detail.AuroraEdge or Detail.Scatter or Detail.Discharge or
            Detail.ManeVeil or Detail.ManeLight or Detail.Rime or Detail.LobeGlass or Detail.FlightSilk or
            Detail.TailDust or Detail.ShellFilm or Detail.BackFilm or Detail.SideFilm or Detail.EarFilm or Detail.TideFilm;

        void BindAspectDetails()
        {
            // A branch in UV6 also enables the shader's UV5 read. A fitted
            // surface without secondary motion needs an explicit zero field,
            // otherwise some GPUs read unrelated data as a bend or material.
            if(details.Count==0 && surfaceSamples==null &&
                !model.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord6))return;
            var field=new Vector4[mesh.Count];
            // A translucent tail can grow around an opaque, living stock.
            bool aurora=tailArt.Path==AspectBranch.Aurora;
            // A single mesh may carry several crowns. Only the Aurora
            // owner sends its outer surfaces to the transparent pass.
            bool Polar(int i)=>aspectOwners[i] is Trait owner &&
                owner!=Trait.Antlers && genes.AspectBranchOf(owner)==AspectBranch.Aurora;
            bool glass=aurora;
            foreach(var (start,end,type,phase,sway,from,to) in details)
            {
                glass|=Translucent(type) || type==Detail.Crown && start<end && Polar(start);
                for(int i=start;i<end;i++)
                    field[i]=new Vector4((int)type,Lerp(from,to,Abs(mesh.Parameters(i).w)),phase,sway);
            }
            if(tailStart>0)
            {
                ClearStockMaterial(stock,field);
                if(brushes!=null)foreach(var brush in brushes)ClearStockMaterial(brush,field);
            }
            if(surfaceSamples!=null)
            {
                foreach(var (index,value) in surfaceSamples)
                {
                    field[index]=value;
                    glass|=Translucent((Detail)(int)value.x);
                }
                surfaceSamples=null;
            }
            model.SetUVs(5,field);
            if(!glass)return;
            // Keep the skeleton, blend shape and opaque ribs in one renderer.
            // Only the film, mist and fire glow are drawn after opaque objects.
            var solid=new List<int>(mesh.Triangles.Count);
            var film=new List<int>();
            var indices=mesh.Triangles;
            for(int i=0;i<indices.Count;i+=3)
            {
                var type=(Detail)(int)field[indices[i]].x;
                bool polar=aurora && type>=Detail.TailDock && type<=Detail.TailScale &&
                    (type!=Detail.TailDock || field[indices[i]].y>.13f);
                bool polarCrown=type==Detail.Crown && field[indices[i]].y>.19f && Polar(indices[i]);
                var group=polar || polarCrown || Translucent(type)?film:solid;
                group.Add(indices[i]);
                group.Add(indices[i+1]);
                group.Add(indices[i+2]);
            }
            if(film.Count==0)return;
            model.subMeshCount=2;
            model.SetTriangles(solid,0,false);
            model.SetTriangles(film,1,false);
        }

        // A thread follows the same joint interpolation as the structure
        // beneath it. Give metal edges and branching veins their own sheen.
        void Thread(Func<float,Vector3> path,Func<float,Skin> skin,float radius,Color from,Color to,
            Detail type=Detail.Inlay,int rings=18,float taper=.91f,float phase=0)
        {
            int start=mesh.Count;
            mesh.Tube(path,t=>Vector2.one*(radius*(1-taper*t*t)),t=>Mix(from,to,t),skin,
                Finish.Petal,rings,7);
            DetailRange(start,type,phase);
        }

        // Closed lamina with a folded midrib, cambered faces and a rolled
        // lip. Transport the local frame so even a curled tip remains solid.
        void Vane(Aspect a,Func<float,Vector3> path,Func<float,Skin> skin,Vector3 across,
            float width,float thickness,float k,float phase=0,float sway=0,bool film=false,
            Func<float,float> outline=null,int rings=23,int sides=16)
        {
            int start=mesh.Count;
            var u=across;
            width*=.668f+.332f*k;
            thickness*=.786f+.214f*k;
            for(int i=0;i<=rings;i++)
            {
                float t=i/(float)rings;
                var p=path(t);
                var tangent=(path(Min(1,t+.002f))-path(Max(0,t-.002f))).normalized;
                if(tangent.sqrMagnitude<.01f)tangent=Vector3.forward;
                u=Vector3.ProjectOnPlane(u,tangent).normalized;
                if(u.sqrMagnitude<.01f)u=Vector3.Cross(tangent,Abs(tangent.y)>.8f?Vector3.forward:Vector3.up).normalized;
                var v=Vector3.Cross(tangent,u);
                float bell=Max(.0001f,Sin(PI*t));
                float blade=outline!=null?outline(t):a switch {
                    Aspect.Fire=>Pow(bell,.63f)*(1.45f-1.17f*t+.14f*Sin(13*t+phase)),
                    Aspect.Frost=>Min(.45f+.86f*t,(1-t)*3.5f),
                    Aspect.Bloom=>Pow(bell,.69f)*(1.18f-.44f*t+.067f*k*Sin(t*8*PI)),
                    Aspect.Storm=>Pow(bell,.55f)*(.94f+.18f*Cos(t*PI*6)),
                    Aspect.Moon=>Pow(bell,.77f)*(.94f+.18f*t),
                    _=>Min(.47f+1.08f*t,(1-t)*2.15f)
                };
                float curl=a switch {
                    Aspect.Bloom=>-.32f,Aspect.Moon=>.24f,Aspect.Fire=>-.15f, _=>.036f
                };
                var weight=skin(t);
                int ring=mesh.Count;
                for(int j=0;j<sides;j++)
                {
                    float phi=j*2*PI/sides,x=Cos(phi),y=Sin(phi),edge=Abs(x);
                    float keel=a is Aspect.Frost or Aspect.Sun?Sign(y)*(1-edge):y;
                    float depth=thickness*keel+width*curl*x*x;
                    var point=p+Max(.00015f,blade)*(u*(x*width)+v*depth);
                    float mid=1-Ease(.02f,.19f,edge);
                    float border=Ease(.8f,.99f,edge);
                    var pigment=Mix(Deep(a),Mid(a),Ease(-.16f,.75f,t)+.18f*y);
                    pigment=Mix(pigment,Light(a),Max(Ease(.64f,1,t),.73f*border+.52f*mid));
                    mesh.Point(point,pigment,weight,Finish.Petal,x,y,t);
                }
                if(i>0)mesh.Band(ring-sides,sides);
                if(i==0 || i==rings)mesh.Pole(ring,sides,i==0?-tangent:tangent);
            }
            DetailRange(start,film?Detail.Veil:SurfaceOf(a),phase,sway);
        }

        void Jewel(Vector3 p,Vector3 radii,Skin skin,Aspect a,Quaternion rot=default,float phase=0)
        {
            int first=mesh.Count;
            mesh.Oval(p,radii,Light(a),skin,Finish.Petal,rot,a==Aspect.Frost?6:14,9,Mid(a));
            DetailRange(first,a==Aspect.Frost?Detail.Ice:Detail.Inlay,phase);
        }

        // The profile grows from a broad burn front into a twisting tongue.
        // The hot core is view dependent so it stays inside the orange edge
        // even when a tail turns end-on. The outer skin is alpha blended.
        void Blaze(Func<float,Vector3> path,Func<float,Skin> skin,Vector3 across,
            float radius,float k,float phase,int tongues=3,bool halo=true)
        {
            Vector3 tangent=(path(.63f)-path(.24f)).normalized;
            Vector3 side=Vector3.ProjectOnPlane(across,tangent).normalized;
            if(side.sqrMagnitude<.01f)side=Vector3.Cross(tangent,Vector3.right).normalized;
            Vector3 normal=Vector3.Cross(tangent,side);
            float envelope=radius*(.53f+.47f*k);
            tongues=RoundToInt(tongues*(.35f+.65f*k));
            for(int j=halo?-1:0;j<=tongues;j++)
            {
                bool main=j<=0;
                float angle=(j-1)*2.39996f+.46f*phase;
                float offset=main?0:.09f+.038f*Cos(3.7f*j);
                float span=main?1:.477f+.191f*Sin(1.17f+4.18f*j)+.101f*k;
                float firePhase=phase+(main?0:j*2.64f);
                var outwards=side*Cos(angle)+normal*Sin(angle);
                float w=main?envelope*(j<0?1.81f:1):envelope*(.34f+.064f*Cos(j*3));
                float U(float t)=>Clamp01(offset+span*t);
                Vector3 Tongue(float t)
                {
                    float u=U(t);
                    var center=path(u)+envelope*k*u*(side*(.46f*Sin(8.7f*u+phase))+
                        normal*(.24f*Sin(7*u+.73f*phase)));
                    if(!main)center+=outwards*envelope*(.47f+.618f*Sin(PI*t)+.739f*t*t+
                        .19f*Sin(7*t+j))+tangent*(.34f*envelope*t*t);
                    return center;
                }
                float Width(float t)=>Pow(Max(0,Sin(t*PI)),.59f)*(1.69f-1.44f*t+
                    .107f*Sin(14*t+firePhase));
                int first=mesh.Count;
                mesh.Tube(Tongue,t=>new Vector2(w,w*.9f)*Width(t),_=>Hex(0xffbc32),
                    t=>skin(U(t)),Finish.Petal,main?32:20,main?20:11,side,.088f);
                DetailRange(first,j<0?Detail.Halo:Detail.Ember,firePhase,envelope*(main?.49f:.67f));
            }
            if(!halo || k<.39f)return;
            for(int j=0;j<RoundToInt(5*k);j++)
            {
                float angle=phase+j*2.4f;
                var p=path(.57f+.069f*j)+(side*Cos(angle)+normal*Sin(angle))*(1.21f*envelope);
                int first=mesh.Count;
                mesh.Oval(p,new Vector3(.035f,.088f+.027f*Sin(angle),.035f)*envelope,Light(Aspect.Fire),skin(.84f),
                    Finish.Petal,default,7,5);
                DetailRange(first,Detail.Cinder,angle,envelope);
            }
        }

        // A bank of connected lobes with scalloped margins and curling
        // contours. The phase shift passes along the bank like a rolling cloud.
        void Cloud(Vector3 p,Vector3 radii,Skin skin,float phase,float k,Quaternion rot=default)
        {
            int first=mesh.Count;
            mesh.Oval(p,radii,Hex(0xc6cafa),skin,Finish.Petal,rot,20,13,Hex(0x281846));
            DetailRange(first,Detail.Nimbus,phase,Min(radii.x,radii.y)*k*.18f);
        }

        void Daisy(Vector3 p,Vector3 face,float size,Skin skin,float phase=0,int petals=5)
        {
            var normal=face.normalized;
            var u=Vector3.Cross(normal,Abs(normal.y)>.85f?Vector3.forward:Vector3.up).normalized;
            var v=Vector3.Cross(normal,u);
            int first=mesh.Count;
            for(int j=0;j<petals;j++)
            {
                float a=j*2*PI/petals+phase;
                var axis=u*Cos(a)+v*Sin(a);
                var tint=Mix(Hex(0xff6590),Hex(0xffcfa3),.5f+.4f*Sin(phase));
                mesh.Oval(p+axis*(.54f*size),new Vector3(.34f,.57f,.17f)*size,
                    tint,skin,Finish.Petal,Quaternion.LookRotation(normal-.3f*axis,axis),10,7,Hex(0xc62e63));
            }
            mesh.Oval(p+normal*(.158f*size),Vector3.one*(.32f*size),Hex(0xffed86),skin,
                Finish.Petal,default,10,7,Hex(0xff910c));
            DetailRange(first,Detail.Blossom,phase);
        }
    }
}
