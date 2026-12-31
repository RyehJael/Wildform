using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keratin, enamel and vane carry the same four stops. The part
        // chooses where the pigment breaks through and how the edges grow.
        readonly struct CrownArt
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly float Strength,Power;
            public readonly Color Ink,Body,Tip,Light;

            public CrownArt(Genome g,Trait part)
            {
                Family=g.AspectOf(part);
                Path=g.AspectBranchOf(part);
                Strength=g.AspectRank(part)/(float)Catalogue.MaxRank;
                Power=g.AspectBranchRank(part)/(float)AspectBranches.MaxRank;
                var a=Family switch {
                    Aspect.Fire=>(0x401132,0xcd3021,0xff8b27,0xffeb94),
                    Aspect.Frost=>(0x172f62,0x367cca,0x8be4ff,0xeeffff),
                    Aspect.Bloom=>(0x162e25,0x2f7844,0xaaca4c,0xffec94),
                    Aspect.Storm=>(0x121833,0x494584,0x979fd8,0xc8eeff),
                    Aspect.Moon=>(0x251947,0x695fab,0xc6beff,0xdaffff),
                    _=>(0x6a291e,0xd67925,0xffd474,0xfff7c2)
                };
                var b=Path switch {
                    AspectBranch.Phoenix=>(0x65063b,0xdf2142,0xff9c35,0xfff8ac),
                    AspectBranch.Caldera=>(0x120e21,0x402636,0xeb5325,0xffb140),
                    AspectBranch.Glacier=>(0x082963,0x1169bc,0x59dae9,0xedffff),
                    AspectBranch.Snowfall=>(0x544986,0xb5afdc,0xe6f0fe,0xfffaff),
                    AspectBranch.Orchard=>(0x481938,0xb74257,0xffa39a,0xffedbf),
                    AspectBranch.Briar=>(0x250f1b,0x74312a,0xb6693a,0xf9ca85),
                    AspectBranch.Tempest=>(0x0f2040,0x126781,0x52cfcb,0xc9ffff),
                    AspectBranch.Lightning when part==Trait.SweptHorns=>(0x170e1e,0x552639,0xd17430,0xffe894),
                    AspectBranch.Lightning=>(0x130c3a,0x5530ac,0x977fff,0xceffff),
                    AspectBranch.Aurora=>(0x453964,0x9689c9,0x8fdad3,0xf3d9ff),
                    AspectBranch.Eclipse=>(0x060411,0x1c0b2f,0x6020ab,0xdb85ff),
                    AspectBranch.Daybreak=>(0x75214b,0xf16252,0xffb968,0xffface),
                    AspectBranch.Starfall=>(0x210e33,0x894039,0xdf9026,0xffefa6),
                    _=>a
                };
                Ink=Color.Lerp(Hex(a.Item1),Hex(b.Item1),Power);
                Body=Color.Lerp(Hex(a.Item2),Hex(b.Item2),Power);
                Tip=Color.Lerp(Hex(a.Item3),Hex(b.Item3),Power);
                Light=Color.Lerp(Hex(a.Item4),Hex(b.Item4),Power);
            }

            // Each stage takes in another section of the existing shaft.
            static float Front(float k,float t)=>k*(.21f+.79f*k+
                (1-k)*1.31f*Ease(.72f-.68f*k,1.13f-.72f*k,t));
            public float At(float t)=>Front(Power,t);
            public float Grow(float t)=>Front(Strength,t);
            public Color Paint(float u)=>u<.41f?Color.Lerp(Ink,Body,u/.41f):
                u<.8f?Color.Lerp(Body,Tip,(u-.41f)/.39f):Color.Lerp(Tip,Light,5*(u-.8f));
        }

        void PoseCrown()
        {
            if(antennae!=null)PoseSensors(antennae,age,walk);
            if(tusks!=null)PoseSensors(tusks,age,walk);
            if(genes.AtSocket(Slot.Crown) is not Trait part || genes.AspectRank(part)==0)return;
            switch(part)
            {
                case Trait.Antlers: PoseRack(age,walk);break;
                case Trait.Horn:
                case Trait.SweptHorns: PoseHorns(age,walk);break;
                case Trait.PlumeCrest:
                case Trait.CranialBlade: PoseCrests(age,walk);break;
            }
        }
    }
}
