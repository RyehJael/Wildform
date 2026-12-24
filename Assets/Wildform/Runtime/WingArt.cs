using UnityEngine;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Keep the same spectrum on scales, pinions and skin. The wing's
        // structure determines where each stop is exposed when it folds.
        readonly struct WingArt
        {
            public readonly Aspect Family;
            public readonly AspectBranch Path;
            public readonly int Step;
            public readonly float Power;
            public readonly Color Ink,Body,Tip,Light;

            public WingArt(Genome g,Trait part)
            {
                Family=g.AspectOf(part);
                Path=g.AspectBranchOf(part);
                Step=Path==AspectBranch.None?g.AspectRank(part):g.AspectBranchRank(part);
                Power=Step/(float)(Path==AspectBranch.None?Catalogue.MaxRank:AspectBranches.MaxRank);
                var baseColors=Family switch {
                    Aspect.Fire  => (0x541528,0xd53318,0xff8113,0xfff199),
                    Aspect.Frost => (0x1b407f,0x428ed5,0x83e4ff,0xf1ffff),
                    Aspect.Bloom => (0x0c332a,0x348253,0x96bd42,0xf5ee9f),
                    Aspect.Storm => (0x191833,0x51447e,0x9188d3,0xb0f5ff),
                    Aspect.Moon  => (0x282058,0x786dc2,0xbcb5f8,0xd7faff),
                    _            => (0x88320c,0xe68019,0xffcd52,0xfff9d3)
                };
                var (ink,body,tip,light)=Path switch {
                    AspectBranch.Phoenix   => (0x541343,0xe42744,0xff9425,0xfff5b9),
                    AspectBranch.Caldera   => (0x120f21,0x392039,0xe43913,0xffce4f),
                    AspectBranch.Glacier   => (0x092463,0x156fbb,0x40dbff,0xf5ffff),
                    AspectBranch.Snowfall  => (0x474584,0x95ade9,0xdbf3ff,0xfffaff),
                    AspectBranch.Orchard   => (0x392447,0xc74e70,0xffa6a1,0xffedbc),
                    AspectBranch.Briar     => (0x281720,0x713634,0xb3693e,0xf6cd83),
                    AspectBranch.Tempest   => (0x0e2249,0x225075,0x46b8c5,0xd9fafa),
                    AspectBranch.Lightning => (0x170e41,0x4c2f99,0x847aff,0xcaffff),
                    AspectBranch.Aurora    => (0x221856,0x5950bf,0x36e9ce,0xffbcfc),
                    AspectBranch.Eclipse   => (0x080514,0x241036,0x7827bf,0xe4a3ff),
                    AspectBranch.Daybreak  => (0x852548,0xe26358,0xffb668,0xfff4ce),
                    AspectBranch.Starfall  => (0x311535,0x964135,0xe89632,0xffed94),
                    _=>baseColors
                };
                // The first step keeps the mature family palette underneath
                // the new pigment. Each path reaches its own colors at five.
                Ink=Color.Lerp(Hex(baseColors.Item1),Hex(ink),Power);
                Body=Color.Lerp(Hex(baseColors.Item2),Hex(body),Power);
                Tip=Color.Lerp(Hex(baseColors.Item3),Hex(tip),Power);
                Light=Color.Lerp(Hex(baseColors.Item4),Hex(light),Power);
                if(Path==AspectBranch.Orchard)
                {
                    // Petals lighten through yellow and cream as the leaf
                    // pigment recedes. Keep the deepest green in the folds.
                    float blush=Ease(0,.55f,Power)*(1-Ease(.55f,1,Power));
                    Body=Color.Lerp(Body,Hex(0xc08649),.77f*blush);
                    Tip=Color.Lerp(Tip,Hex(0xffdb84),blush);
                    Light=Color.Lerp(Light,Hex(0xfff4d1),blush);
                }
            }

            // Initiate the change out on the fan. As it spreads down the
            // vane the last ranks transform the hinge and shoulder as well.
            public float At(float t)
            {
                if(Path==AspectBranch.None)return 0;
                float front=Ease(.71f-Power,1.32f-Power,t);
                return Power*(.22f+.78f*Power)+1.22f*Power*(1-Power)*front;
            }

            public Color Paint(float stop)=>stop<.4f?Color.Lerp(Ink,Body,stop*2.5f):
                stop<.78f?Color.Lerp(Body,Tip,(stop-.4f)/.38f):Color.Lerp(Tip,Light,(stop-.78f)/.22f);
        }
    }
}
