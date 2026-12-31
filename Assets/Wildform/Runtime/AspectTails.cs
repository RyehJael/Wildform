using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Store paths through the real rings while each tail is built.
        // Resolve them after fitting so the veil follows the final silhouette.
        List<(int start,int rows,int stride,float phase,float width)> polarLines;

        void PolarLine(int start,int rows,int stride,float phase,float width)
        {
            if(tailArt.Path!=AspectBranch.Aurora || tailArt.Step<2)return;
            polarLines??=new();
            polarLines.Add((start,rows,stride,phase,width));
        }

        void TailVeils(Trait part)
        {
            if(polarLines==null)return;
            float growth=tailArt.Power;
            foreach(var (start,rows,stride,phase,width) in polarLines)
            {
                // The root stays woven into the parent. Near the end, a
                // light current slips across it and separates from the hem.
                float size=width*growth*Sqrt(genes.Scale(Modifier.TailThickness));
                Vector3 At(int j)=>mesh.Position(start+j*stride);
                Vector3 Veil(float t)
                {
                    float x=t*rows;
                    int j=Min(rows-1,(int)x);
                    var p=Vector3.Lerp(At(j),At(j+1),x-j);
                    float roll=phase+10*t;
                    float arc=size*Ease(.06f,.73f,t);
                    p+=arc*new Vector3(.72f*Cos(roll*.73f),.84f*Sin(roll),.68f*Cos(roll));
                    p.y=Max(p.y,.045f);
                    return p;
                }
                Skin Bind(float t)
                {
                    var w=mesh.WeightAt(start+RoundToInt(rows*t)*stride);
                    return new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
                }
                int first=mesh.Count;
                const int sides=7;
                mesh.Tube(Veil,t=>new Vector2(1,.58f)*(size*Clamp01(Sin(t*PI))),
                    t=>PolarLight(.83f*t+.37f*phase),Bind,Finish.Petal,rows,sides,Vector3.up);
                DetailRange(first,Detail.Aurora,phase,size*.74f);
                // A source per ring preserves the spine wave, wing tuck
                // and growth delta of a curved strand along its full length.
                for(int j=0;j<=rows;j++)
                {
                    int ring=first+j*sides;
                    effectRanges.Add((part,start+j*stride,ring,ring+sides));
                }
            }
        }

        // Shed light along the actual posed hairs, cutting edges and rays.
        // A fixed sequence keeps existing seeds in place as the path grows.
        // Following the source vertex also gives the dust the correct morph
        // and turn on a rolling fluke or an independently animated brush.
        void AuroraTail()
        {
            if(tailArt.Path!=AspectBranch.Aurora || tailArt.Step<2)return;
            var part=genes.Equipped(Slot.Tail).Value;
            TailVeils(part);
            int count=tailArt.Step switch {2=>12,3=>32,4=>59,_=>96};
            float scale=Clamp(.24f*tailReach,.56f,1.37f);
            for(int i=0;i<count;i++)
            {
                int source=tailStart+(int)((faceFirst-tailStart)*Repeat((i+1)*.618034f,1));
                if(source>=stock.End && (aspectOwners[source]!=part || aspectCoverage[source]<.99f))continue;
                float t=Clamp01(Abs(mesh.Parameters(source).w));
                if(t<.22f || t<.48f && i%3!=1)continue;
                float seed=i*2.39996f;
                var w=mesh.WeightAt(source);
                var skin=new Skin(w.boneIndex0,w.boneIndex1,w.weight1);
                float lift=(.24f+.21f*t)*scale*(.65f+.35f*tailArt.Power);
                float size=(.022f+.014f*Cos(3.11f*seed))*scale;
                var p=mesh.Position(source);
                int first=mesh.Count;
                mesh.Oval(p,Vector3.one*size,PolarLight(.4f*seed),skin,Finish.Petal,default,6,4);
                DetailRange(first,Detail.TailDust,seed,lift);
                effectRanges.Add((part,source,first,mesh.Count));
            }
        }

        // The shaft, its vanes and its secondary bones share one profile.
        // For a path, the mature parent remains underneath the new structure.
        readonly struct TailArt
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly int Step;
            public readonly float Strength,Power;
            public readonly Color Ink,Body,Tip,Light;

            public TailArt(Genome g,Trait kind)
            {
                Family=g.AspectOf(kind);
                Path=g.AspectBranchOf(kind);
                Strength=g.AspectRank(kind)/(float)Catalogue.MaxRank;
                Step=Path==AspectBranch.None?g.AspectRank(kind):g.AspectBranchRank(kind);
                Power=Path==AspectBranch.None?Strength:Step/(float)AspectBranches.MaxRank;
                var source=Family switch {
                    Aspect.Fire=>(0x57142e,0xd3381a,0xff8727,0xffef94),
                    Aspect.Frost=>(0x17386d,0x4996d1,0x90def6,0xedfcff),
                    Aspect.Bloom=>(0x14372d,0x328044,0xabcc4d,0xf4efa0),
                    Aspect.Storm=>(0x161b36,0x4e5182,0x8a9ada,0xc2edff),
                    Aspect.Moon=>(0x2c2259,0x726cc1,0xc0b5f8,0xe0fcff),
                    _=>(0x813314,0xdc771b,0xffcf5f,0xfff8cc)
                };
                var target=Path switch {
                    AspectBranch.Phoenix=>(0x690939,0xea2740,0xff9b28,0xfff5b4),
                    AspectBranch.Caldera=>(0x130f24,0x38223d,0xed481a,0xffc141),
                    AspectBranch.Glacier=>(0x093c77,0x067ebc,0x62e6f6,0xf4ffff),
                    AspectBranch.Snowfall=>(0x574d91,0xabaedc,0xe2f2ff,0xfffdff),
                    AspectBranch.Orchard=>(0x552241,0xbf4265,0xff9e94,0xffedbd),
                    AspectBranch.Briar=>(0x271a23,0x673030,0xbd7235,0xf0be73),
                    AspectBranch.Tempest=>(0x132346,0x22607c,0x47c8c5,0xc5ffff),
                    AspectBranch.Lightning when kind==Trait.SpiritTails=>(0x160e23,0x502842,0xff942c,0xffedac),
                    AspectBranch.Lightning=>(0x140f3f,0x502bab,0x8677ff,0xc2faff),
                    AspectBranch.Aurora=>(0x514783,0x9993ce,0x86d6d0,0xe8dafa),
                    AspectBranch.Eclipse=>(0x070414,0x200f32,0x641daa,0xd37bff),
                    AspectBranch.Daybreak=>(0x86254b,0xef6652,0xffbc69,0xfff4ce),
                    AspectBranch.Starfall=>(0x271736,0x904437,0xe08c32,0xfff3a1),
                    _=>source
                };
                Ink=Color.Lerp(Hex(source.Item1),Hex(target.Item1),Power);
                Body=Color.Lerp(Hex(source.Item2),Hex(target.Item2),Power);
                Tip=Color.Lerp(Hex(source.Item3),Hex(target.Item3),Power);
                Light=Color.Lerp(Hex(source.Item4),Hex(target.Item4),Power);
                if(Path==AspectBranch.Orchard)
                {
                    // Pass through straw and cream on the way to rose.
                    var spring=Sin(Power*PI);
                    Tip=Color.Lerp(Tip,Hex(0xffdc81),spring);
                    Body=Color.Lerp(Body,Hex(0xd18941),spring*.73f);
                }
            }

            public Color Paint(float stop)=>stop<.4f?Color.Lerp(Ink,Body,stop*2.5f):
                stop<.8f?Color.Lerp(Body,Tip,(stop-.4f)*2.5f):Color.Lerp(Tip,Light,(stop-.8f)*5);

            // The shaft, ridges and locks meet at different stations. Fade
            // once at the pelvis, never at the local root of every strand.
            public float RootDye(float station)=>Strength*Strength*Ease(0,.15f,station);

            // Pigment first blooms along the outer lengths. The shoulder of
            // the curve fills in at each step, then reaches the dock.
            public float At(float u)=>Path==AspectBranch.None?0:
                Power*(.27f+.73f*Power+1.17f*(1-Power)*Ease(.71f-Power,1.39f-Power,u));

            public float Wave(float t)
            {
                float body=Family switch {
                    Aspect.Fire=>Sin(10*t-.63f),Aspect.Frost=>.48f*Abs(Cos(11*t)),
                    Aspect.Bloom=>Sin(7*t+2),Aspect.Storm=>Sin(14*t),
                    Aspect.Moon=>Cos(6*t-.72f),_=>Sin(PI*t)
                };
                float path=Path switch {
                    AspectBranch.Phoenix=>Sin(9*t)+.31f*Cos(19*t),
                    AspectBranch.Caldera=>.33f*Sin(13*t),
                    AspectBranch.Glacier=>.13f*Abs(Sin(16*t)),
                    AspectBranch.Snowfall=>.51f*Cos(5*t),
                    AspectBranch.Orchard=>Cos(9*t+.73f),
                    AspectBranch.Briar=>Sin(13*t)+.29f*Sin(26*t),
                    AspectBranch.Tempest=>1.22f*Sin(8*t),
                    AspectBranch.Lightning=>1-4*Abs(Repeat(t*3.4f+.1f,1)-.5f),
                    AspectBranch.Aurora=>Sin(8*t-.5f)+.52f*Sin(14*t),
                    AspectBranch.Eclipse=>1.19f*Sin(10*t+1.7f),
                    AspectBranch.Daybreak=>Cos(5*t-.83f),
                    _=>.56f*Sin(6*t)
                };
                return Strength*Lerp(body,path,At(t));
            }

            public float Flute(float t,float a)
            {
                float ridge=Family switch {
                    Aspect.Fire=>Cos(4*a-12*t),Aspect.Frost=>2*Abs(Cos(3*a)) - 1,
                    Aspect.Bloom=>Sin(3*a+8*t),Aspect.Storm=>Cos(3*a+18*t),
                    Aspect.Moon=>Cos(2*a+3*Sin(6*t)),_=>Cos(6*a+3*t)
                };
                if(Path==AspectBranch.None)return ridge;
                float relief=Path switch {
                    AspectBranch.Phoenix=>Sin(5*a-13*t+Sin(11*t)),
                    AspectBranch.Caldera=>Abs(Cos(3*a-2*t))-.9f*Pow(Abs(Sin(19*t)),8),
                    AspectBranch.Glacier=>2.5f*Abs(Cos(2*a+2*t))-1.5f,
                    AspectBranch.Snowfall=>.54f*Cos(4*a-5*t),
                    AspectBranch.Orchard=>Cos(5*a+4*Sin(5*t)),
                    AspectBranch.Briar=>Cos(4*a+13*t)+.4f*Sin(24*t),
                    AspectBranch.Tempest=>1.23f*Sin(3*a+16*t),
                    AspectBranch.Lightning=>Cos(4*a+3*Abs(Sin(13*t))),
                    AspectBranch.Aurora=>Cos(3*a+4*Sin(7*t)),
                    AspectBranch.Eclipse=>Sin(5*a+2*Cos(11*t)),
                    AspectBranch.Daybreak=>Cos(7*a+Sin(4*t)),_=>Cos(3*a-6*t)
                };
                return Lerp(ridge,relief,At(t));
            }

            public float Width(float t)
            {
                float swell=Family switch {
                    Aspect.Fire=>.14f*Sin(9*t),Aspect.Frost=>.09f*Abs(Cos(13*t)),
                    Aspect.Bloom=>.17f*Sin(5*t),Aspect.Storm=>.12f*Cos(16*t),
                    Aspect.Moon=>-.16f*Sin(PI*t),_=>.14f*Sin(PI*t)
                };
                float shape=Path switch {
                    AspectBranch.Phoenix=>.17f*Sin(12*t)+.26f*t,
                    AspectBranch.Caldera=>.16f+.14f*Abs(Cos(19*t)),
                    AspectBranch.Glacier=>.11f+.18f*Abs(Sin(11*t)),
                    AspectBranch.Snowfall=>.25f+.07f*Sin(13*t),
                    AspectBranch.Orchard=>.31f*Sin(PI*t)+.09f*Cos(13*t),
                    AspectBranch.Briar=>-.14f+.2f*Pow(Abs(Sin(15*t)),5),
                    AspectBranch.Tempest=>-.07f+.23f*Sin(11*t),
                    AspectBranch.Lightning=>-.21f+.16f*Abs(Sin(21*t)),
                    AspectBranch.Aurora=>.18f*Cos(8*t)+.14f*t,
                    AspectBranch.Eclipse=>-.28f+.12f*Cos(16*t),
                    AspectBranch.Daybreak=>.27f*Sin(PI*t),_=>.26f*t*t-.09f*Sin(6*t)
                };
                return 1+Strength*Lerp(swell,shape,At(t));
            }
        }
    }
}
