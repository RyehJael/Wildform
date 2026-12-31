using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A coloured inner layer and an edge facing the light. Dark stops
        // stay distinct even when two ranks of blades overlap in profile.
        internal readonly struct SurfaceArt
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly float Strength,Power;
            public readonly Color Ink,Body,Tip,Light;

            public SurfaceArt(Genome g,Trait part,bool baseOnly=false)
            {
                Family=g.AspectOf(part);
                Path=baseOnly?AspectBranch.None:g.AspectBranchOf(part);
                Strength=g.AspectRank(part)/(float)Catalogue.MaxRank;
                Power=baseOnly?0:g.AspectBranchRank(part)/(float)AspectBranches.MaxRank;
                var baseTone=Family switch {
                    Aspect.Fire=>(0x481129,0xc72e20,0xff8525,0xffe589),
                    Aspect.Frost=>(0x193467,0x357cbc,0x88dfff,0xf5fffe),
                    Aspect.Bloom=>(0x112f2b,0x287447,0xa0ca48,0xffef91),
                    Aspect.Storm=>(0x151934,0x48477d,0x938fdc,0xbbfaff),
                    Aspect.Moon=>(0x201745,0x6154a2,0xbbbafa,0xdeffff),
                    _=>(0x59211e,0xc66b1c,0xffc850,0xfff7bd)
                };
                var mature=Path switch {
                    AspectBranch.Phoenix=>(0x620c39,0xe02045,0xff9931,0xfff7bc),
                    AspectBranch.Caldera=>(0x110f1c,0x3d2935,0xef441d,0xffbe45),
                    AspectBranch.Glacier=>(0x072452,0x096998,0x58e0e3,0xecffff),
                    AspectBranch.Snowfall when part==Trait.Feathers=>(0x141f35,0x4a658b,0xd3e1f7,0xfaffff),
                    AspectBranch.Snowfall=>(0x534778,0xaba9d6,0xe6edff,0xffffff),
                    AspectBranch.Orchard=>(0x49182a,0xc63858,0xff979b,0xffefae),
                    AspectBranch.Briar=>(0x24141a,0x693023,0xb56c35,0xf1bf79),
                    AspectBranch.Tempest=>(0x0e1d39,0x295876,0x74b5cb,0xd2f6ff),
                    AspectBranch.Lightning when part==Trait.Sleek=>(0x130f20,0x372139,0xb76529,0xffda76),
                    AspectBranch.Lightning=>(0x150b39,0x5425a5,0x8c7bff,0xd7ffff),
                    AspectBranch.Aurora=>(0x433e6a,0x9e90cf,0x96e3d3,0xf4e1ff),
                    AspectBranch.Eclipse=>(0x060310,0x1e0a34,0x6923a9,0xd486ff),
                    AspectBranch.Daybreak=>(0x80254d,0xe95b52,0xffba6a,0xffffce),
                    AspectBranch.Starfall=>(0x160f37,0x663352,0xf19036,0xffecae),
                    _=>baseTone
                };
                Color Dye(int a,int b,float w)=>Color.Lerp(Hex(a),Hex(b),w);
                Ink=Dye(baseTone.Item1,mature.Item1,Power);
                Body=Dye(baseTone.Item2,mature.Item2,Power);
                Tip=Dye(baseTone.Item3,mature.Item3,Power);
                Light=Dye(baseTone.Item4,mature.Item4,Power);
            }

            // The growing edge transforms first. At maturity the whole
            // plate or barb belongs to the new form, all the way to its root.
            static float Spread(float k,float t)=>k*(.36f+.64f*k+1.37f*(1-k)*Ease(.8f-.72f*k,1.2f-.72f*k,t));
            public float At(float t)=>Spread(Power,t);
            public float Grow(float t)=>Spread(Strength,t);
            public Color Paint(float u)=>u<.39f?Color.Lerp(Ink,Body,u/.39f):
                u<.82f?Color.Lerp(Body,Tip,(u-.39f)/.43f):Color.Lerp(Tip,Light,(u-.82f)/.18f);

            // On a pleated frill or a dorsal sail, heat wells up in the
            // middle of each bay. Starlight follows the ribs to the hem.
            public Color RadiantWeb(Color lining,float t,float fold,float phase)
            {
                float bay=Abs(fold);
                if(Family==Aspect.Fire)
                {
                    float tongue=.25f+.42f*bay+.21f*phase;
                    float core=Ease(tongue+.12f,tongue-.19f,t);
                    var hot=Mix(Hex(0xff7214),Hex(0xfff4ac),core*bay);
                    var flame=Mix(Hex(0xd41c0d),hot,.16f+.82f*core);
                    return Mix(lining,flame,Grow(t)*(1-At(t))*Ease(.02f,.29f,t)*.88f);
                }
                if(Path!=AspectBranch.Starfall)return lining;
                float taper=Ease(.03f,.65f,t);
                var silk=Mix(Hex(0x542139),Hex(0xee7342),taper*(.54f+.46f*bay));
                float streak=Pow(1-bay,5)*Ease(.22f,.85f,t);
                float dust=Pow(phase,12)*Pow(bay,5)*t;
                var gold=Mix(silk,Hex(0xffebb1),streak+dust+.52f*Ease(.89f,1,t));
                return Mix(lining,gold,At(t)*(.54f+.36f*t));
            }
        }

        // A membrane spans several independently skinned rays. Give the
        // fabric and its seams the same phase at the same position.
        List<(int,Vector4)> surfaceSamples;
        void SurfaceRange(int start,Detail type,Func<int,Vector4> values)
        {
            surfaceSamples??=new();
            for(int i=start;i<mesh.Count;i++)
            {
                var d=values(i);
                d.x=(int)type;
                surfaceSamples.Add((i,d));
            }
        }

        // A mane and the dorsal attachment can have different wind responses.
        // Keep each set of growth weights in both the lit and shadow passes.
        Vector4 BackStyle(Slot socket)
        {
            if(genes.AtSocket(socket) is not Trait part || Power(part)==0)return Vector4.zero;
            int style=part switch {
                Trait.Spines=>Has(Branch.CrystalSpines)?2:Has(Branch.QuillRows)?3:1,
                Trait.Quills=>4,
                Trait.Plates=>Has(Branch.KitePlates)?6:Has(Branch.RidgeArmor)?7:genes.AspectOf(part)==Aspect.Bloom?8:5,
                Trait.DorsalFin=>Has(Branch.Rorqual)?10:9,
                Trait.Sail=>11, Trait.VeilFins=>12, Trait.Mane=>13, Trait.FlowMane=>14,
                _=>0
            };
            return new Vector4(style,Power(part),genes.AspectBranchRank(part)/(float)AspectBranches.MaxRank,1+(int)part);
        }
    }
}
