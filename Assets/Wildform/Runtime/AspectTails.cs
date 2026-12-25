using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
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
                    AspectBranch.Lightning=>(0x140f3f,0x502bab,0x8677ff,0xc2faff),
                    AspectBranch.Aurora=>(0x20195c,0x5b48c0,0x29dfcf,0xffbffa),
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

            public float Curl(float t)
            {
                float arc=Family switch {
                    Aspect.Fire=>.84f*t,Aspect.Frost=>-.13f*t,Aspect.Bloom=>.57f*Sin(t*4.2f),
                    Aspect.Storm=>.44f*t,Aspect.Moon=>.55f*Cos(5*t),_=>.46f*Sin(PI*t)
                };
                float shape=Path switch {
                    AspectBranch.Phoenix=>1.32f*t,AspectBranch.Caldera=>-.28f*t,
                    AspectBranch.Glacier=>.17f*t,AspectBranch.Snowfall=>-.48f*t,
                    AspectBranch.Orchard=>.84f*Sin(4*t),AspectBranch.Briar=>Sin(6*t),
                    AspectBranch.Tempest=>.88f*Sin(4*t),AspectBranch.Lightning=>.52f*t,
                    AspectBranch.Aurora=>.68f*Sin(7*t),AspectBranch.Eclipse=>-.62f*t+.94f*Ease(.8f,1,t),
                    AspectBranch.Daybreak=>1.1f*t,_=>-.53f*t
                };
                return Strength*Lerp(arc,shape,At(t));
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

            public float Motion(float time,float lag,float lane,float u)
            {
                // Rates are independent of the gait clock. The same wave
                // travels along the joints at rest, in a stride and in water.
                float phi=lag*.91f+lane*1.74f;
                float sway=Family switch {
                    Aspect.Fire=>Sin(4.2f*time-phi)+.29f*Sin(7.7f*time-2*phi),
                    Aspect.Frost=>.28f*Sin(1.6f*time-phi),
                    Aspect.Bloom=>.56f*Cos(1.72f*time-phi),
                    Aspect.Storm=>Sin(3.46f*time-1.5f*phi),
                    Aspect.Moon=>.87f*Sin(1.6f*time-phi),
                    _=>.72f*Cos(2.26f*time-.81f*phi)
                };
                if(Path==AspectBranch.None)return sway*Strength*u;
                float arc=time*1.18f-phi*1.28f;
                float rhythm=Path switch {
                    AspectBranch.Phoenix=>1.25f*Sin(4*time-phi)+.47f*Cos(8*time-phi),
                    AspectBranch.Caldera=>.31f*Sin(1.5f*time-phi*.51f),
                    AspectBranch.Glacier=>.07f*Sin(time-phi),
                    AspectBranch.Snowfall=>.76f*Cos(1.29f*time-phi),
                    AspectBranch.Orchard=>.84f*Sin(1.43f*time-phi),
                    AspectBranch.Briar=>.38f*Cos(1.9f*time-phi),
                    AspectBranch.Tempest=>1.41f*Sin(3.57f*time-1.83f*phi),
                    AspectBranch.Lightning=>.61f*sway+1.52f*Sin(12*time-phi)*Pow(Max(0,Cos(3*time-phi*.38f)),7),
                    AspectBranch.Aurora=>1.3f*Sin(2*time-phi)+.44f*Cos(3.16f*time-2*phi),
                    AspectBranch.Eclipse=>1.53f*Sin(arc)+1.74f*u*u*Pow(Max(0,Sin(arc*.72f)),5),
                    AspectBranch.Daybreak=>.94f*Sin(2*time-.61f*phi),
                    _=>.57f*Sin(1.9f*time-1.54f*phi)
                };
                return Lerp(sway,rhythm,At(u))*u;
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
