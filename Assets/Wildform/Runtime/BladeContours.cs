using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Model in the frame of one plate. A curve can start on the current
        // growing surface or branch from an earlier curve at its exact center.
        sealed partial class CrestCanvas
        {
            readonly Creature owner;
            readonly CrestBlade panel;
            readonly Vector3 origin,scale,offset;
            readonly Func<float,BladeSection> section;
            readonly Func<float,Skin> bind;
            bool Blade=>panel==CrestBlade.Scimitar;
            bool Chamber=>panel==CrestBlade.Chamber;
            bool Spur=>panel==CrestBlade.Spur;
            bool Twin=>panel is CrestBlade.Left or CrestBlade.Right;
            CrownArt Art=>owner.crestArt;
            // Expose the first fold while most of the juvenile plate
            // still covers the growth point. Tier five remains full size.
            float K=>.14f+.86f*Art.Strength;
            float P=>Art.Power<=0?0:.096f+.904f*Art.Power;
            AspectBranch Path=>Art.Path;

            public CrestCanvas(Creature creature,CrestBlade shape,Vector3 start,Vector3 units,
                Func<float,BladeSection> surface,Vector3 delta,Func<float,Skin> skin)
            {
                owner=creature;panel=shape;origin=start;scale=units;
                section=surface;offset=delta;bind=skin;
            }

            public void Grow()
            {
                switch(Art.Family)
                {
                    case Aspect.Fire:Fire();break;
                    case Aspect.Frost:Frost();break;
                    case Aspect.Bloom:Garden();break;
                    case Aspect.Storm:Storm();break;
                    case Aspect.Moon:Moon();break;
                    case Aspect.Sun:Sun();break;
                }
            }
            static Vector3 V(float x,float y,float z)=>new(x,y,z);
            static Vector3 YZ(float y,float z)=>new(0,y,z);
            Vector3 At(float t,float v=0)
            {
                var p=section(Clamp01(t)).At(v)-offset;
                return V(p.x/scale.x,p.y/scale.y,p.z/scale.z);
            }
            Vector3 World(Vector3 p)=>origin+Vector3.Scale(p,scale);

            // Cross-section, taper and venation are independent of the
            // centerline. Mitered crystal and folded leaves share no profile.
            enum Cut { Leaf,Flame,Quill,Reed,Chisel,Petal,Hook,Silk }
            public const float Stalk=2+(int)Cut.Reed;

            static float Profile(Cut cut,float t)
            {
                float f=1-t,s=Max(0,Sin(PI*t));
                return cut switch {
                    Cut.Reed=>Sqrt(Ease(0,.045f,t)*Ease(1,.94f,t))*(1-.28f*t),
                    Cut.Chisel=>Min(1,Min(t*8,f*4.26f))*(.74f+.26f*t),
                    Cut.Quill=>Pow(s,.49f)*Pow(f,.78f)*1.51f,
                    Cut.Flame=>Pow(s,.61f)*Pow(f,.64f)*(1.31f+.24f*Sin(4*PI*t)),
                    Cut.Hook=>Sqrt(Ease(0,.16f,t))*Pow(f,1.28f)*1.19f,
                    Cut.Petal=>Pow(s,.48f)*(.38f+1.04f*t),
                    Cut.Silk=>Pow(s,.58f)*(.92f+.13f*Sin(3*PI*t)),
                    _=>Pow(s,.79f)*(1.34f-.76f*t)
                };
            }

            void Sweep(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float width,float depth,
                Cut cut=Cut.Leaf,float tint=0,float twist=0,float sway=0,Color? pigment=null)
                =>Sweep(t=>Curve(a,b,c,d,t),width,depth,cut,tint,twist,sway,pigment);

            void Sweep(Func<float,Vector3> curve,float width,float depth,
                Cut cut=Cut.Leaf,float tint=0,float twist=0,float sway=0,Color? pigment=null,int samples=0)
            {
                if(width<.00035f || depth<.0001f)return;
                var mesh=owner.mesh;
                int start=mesh.Count;
                bool crystal=cut==Cut.Chisel;
                bool reed=cut==Cut.Reed;
                bool leaf=cut==Cut.Leaf;
                bool petal=cut==Cut.Petal;
                int sides=crystal?6:reed?8:12;
                int rings=samples>0?samples:crystal?12:reed?18:22;
                var root=curve(0);
                var art=Art;
                int joint=-1,parent=-1;
                Skin Support(Vector3 p)=>bind(Clamp01(Spur?p.z*1.47f:
                    Twin?(p.y+.035f)*1.75f:(p.y+.06f)*(Chamber?1.69f:1.49f)));
                var baseSkin=Support(root);
                if(sway>0)
                {
                    parent=baseSkin.T>.5f?baseSkin.B:baseSkin.A;
                    int layer=owner.crestLeaves.Count;
                    joint=owner.Joint("Crest fold "+layer,World(root),parent);
                    owner.crestLeaves.Add((joint,sway,layer*2.394f,Sign(scale.x)));
                }

                var axis=Vector3.right;
                for(int i=0;i<=rings;i++)
                {
                    float t=i/(float)rings;
                    var p=curve(t);
                    var dir=(curve(Min(1,t+.007f))-curve(Max(0,t-.007f))).normalized;
                    if(dir.sqrMagnitude<.1f)dir=Vector3.up;
                    // Carry a normal through a full curl, including places
                    // where the tangent turns directly across the nose.
                    if(Abs(Vector3.Dot(axis,dir))>.987f)axis=Abs(dir.y)<.8f?Vector3.up:Vector3.forward;
                    var across=Vector3.Cross(dir,axis).normalized;
                    axis=Vector3.Cross(across,dir);
                    float angle=twist*t;
                    var normal=axis*Cos(angle)+across*Sin(angle);
                    var span=across*Cos(angle)-axis*Sin(angle);
                    float r=i==0 || i==rings?0:Profile(cut,t);
                    float w=r*width;
                    float h=depth*(reed || crystal?r:Sqrt(r)*Pow(1-t,.26f));
                    var skin=Support(p);
                    if(joint>=0)skin=t<.29f?
                        new Skin(baseSkin.A,baseSkin.B,Lerp(baseSkin.T,parent==baseSkin.A?0:1,Ease(0,.29f,t))):
                        new Skin(parent,joint,Ease(.29f,.97f,t));
                    int ring=mesh.Count;
                    for(int j=0;j<sides;j++)
                    {
                        float a=Tau*j/sides;
                        float u=Cos(a),v=Sin(a);
                        float lip=Abs(v);
                        float rib=1-Ease(.02f,.42f,lip);
                        float curl=leaf?.32f:petal?-.52f:cut==Cut.Silk?.38f*Sin(9*t):0;
                        float ridge=leaf?.66f:cut==Cut.Quill?.39f:crystal?.28f:0;
                        var q=p+span*(w*v)+normal*(h*(u*(1+ridge*rib)+curl*v*v));
                        float value=.16f+.53f*t+.09f*rib+.13f*lip*lip+tint;
                        var color=art.Paint(value);
                        if(pigment.HasValue)
                        {
                            var paint=pigment.Value;
                            color=Mix(Shade(paint,.38f),paint,Ease(.0f,.70f,value));
                            color=Mix(color,Mix(paint,art.Light,.76f),Ease(.64f,1.08f,value));
                        }
                        if(Path==AspectBranch.Eclipse)
                            color=Mix(color,Hex(0xd780ff),P*(.79f*Ease(.81f,1,lip)+.22f*rib));
                        if(Path==AspectBranch.Lightning && tint>.25f)
                            color=Mix(color,Hex(0xe0fbff),P*.91f);
                        mesh.Point(World(q),color,skin,Finish.Enamel,u,v,t);
                    }
                    if(i>0)mesh.Band(ring-sides,sides,scale.x<0);
                    if(i==0 || i==rings)
                        mesh.Pole(ring,sides,Vector3.Scale(dir,scale).normalized*(i==0?-1:1));
                }
                // The plate uses 0..1 for enamel. Separate fields from two
                // onward describe growing tissue and have no shader wind.
                owner.DetailRange(start,Detail.Crown,(float)panel,2+(int)cut);
            }
        }
    }
}
