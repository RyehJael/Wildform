using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        enum HornForm { Lance, Spiral, Fork, Velvet, Swept }
        List<(HornForm form,int side,int[] joints)> hornFlexors;

        // Preserve the undivided root of a fork. Its two tongues turn from a
        // common socket, so they can recoil independently without opening a gap.
        void HornStock(Func<float,Vector3> stem,float split,float w)
        {
            var art=new CrownArt(genes,Trait.Horn);
            int start=mesh.Count;
            Vector2 Section(float t)
            {
                var crotch=new Vector2(1+.33f*art.Grow(t)*Sin(PI*t),1)*
                    (1-.286f*t+.093f*Sin(PI*t*3)*t)*(1-Ease(.692f,1,t));
                return Vector2.Lerp(HornSection(HornForm.Lance,art,t),crotch,Ease(.04f,.42f,t))*w;
            }
            mesh.Tube(t=>stem(t*(split+.149f)),Section,
                t=>Mix(Bone,art.Paint(.13f+.34f*t),art.Grow(t)),_=>head,Finish.Enamel,30,26,
                Vector3.right,.052f*art.Strength);
            DetailRange(start,Detail.Crown,0,0,0,.41f);
        }

        // Displacements from the natural centreline in units of local length.
        // A lance can lean in profile, a spiral winds around its own axis,
        // fork arms make a negative space, velvet buds retain a rounded head,
        // and paired horns sweep outside the ears before they turn back.
        Vector3 HornBow(HornForm form,CrownArt art,float t)
        {
            float d=t*t,b=Sin(PI*t),r=t*b,u=t*d;
            float wave=Sin(PI*2*t)*t,kink=.42f*Cos((2.85f*t+.18f)*2*PI);
            float rise=Ease(0,.46f,t);
            var parent=form switch {
                HornForm.Lance=>art.Family switch {
                    Aspect.Fire=>new Vector3(.127f*wave,.34f*t,.27f*d),
                    Aspect.Frost=>new Vector3(0,.38f*d,-.33f*d),
                    Aspect.Bloom=>new Vector3(.161f*wave,.19f*d,.373f*r),
                    Aspect.Storm=>new Vector3(.17f*Sin(8*t)*t,.19f*t,-.113f*r),
                    Aspect.Moon=>new Vector3(0,.147f*t,-.476f*b+.964f*d),
                    _=>new Vector3(0,.267f*t,-.34f*r)
                },
                HornForm.Spiral=>art.Family switch {
                    Aspect.Fire=>new Vector3(.097f*wave,.277f*t,.321f*u),
                    Aspect.Frost=>new Vector3(0,.449f*t,-.13f*d),
                    Aspect.Bloom=>new Vector3(-.228f*wave,.249f*t-.33f*u,.467f*d),
                    Aspect.Storm=>new Vector3(.198f*t*Sin(7*t),.142f*t,-.296f*d),
                    Aspect.Moon=>new Vector3(.243f*r,.324f*t,-.233f*b+.716f*u),
                    _=>new Vector3(.053f*wave,.1f*t,.032f*b)
                },
                HornForm.Fork=>art.Family switch {
                    Aspect.Fire=>new Vector3(.124f*wave+.157f*d,.551f*t,.38f*u),
                    Aspect.Frost=>new Vector3(.27f*t,.33f*t,-.35f*d),
                    Aspect.Bloom=>new Vector3(.331f*b-.306f*d,.28f*t,.27f*r),
                    Aspect.Storm=>new Vector3(-.207f*wave+.252f*d,.08f*t,-.313f*d),
                    Aspect.Moon=>new Vector3(.405f*b-.53f*d,.51f*t,.087f*d),
                    _=>new Vector3(.516f*d,.112f*t,.118f*d)
                },
                HornForm.Velvet=>art.Family switch {
                    Aspect.Fire=>new Vector3(.162f*wave+.221f*d,.461f*t,.293f*u),
                    Aspect.Frost=>new Vector3(.109f*t,.417f*d,-.44f*d),
                    Aspect.Bloom=>new Vector3(.425f*d,.177f*b,-.108f*r),
                    Aspect.Storm=>new Vector3(.196f*wave+.342f*d,.259f*t,-.13f*b),
                    Aspect.Moon=>new Vector3(.331f*b-.19f*d,.253f*t,-.057f*d),
                    _=>new Vector3(.479f*d,.167f*t,.29f*d)
                },
                _=>art.Family switch {
                    Aspect.Fire=>new Vector3(.102f*wave+.21f*d,.303f*d,.277f*d),
                    Aspect.Frost=>new Vector3(.09f*t,.401f*t,-.224f*d),
                    Aspect.Bloom=>new Vector3(.51f*r+.201f*d,.244f*t-.33f*u,.243f*u),
                    Aspect.Storm=>new Vector3(.184f*wave+.436f*d,-.195f*d,.39f*t),
                    Aspect.Moon=>new Vector3(.552f*r-.17f*d,.279f*d,-.641f*u),
                    _=>new Vector3(.52f*d,.182f*d,-.266f*r)
                }
            };
            if(art.Path==AspectBranch.None)return parent*rise;
            var path=form switch {
                HornForm.Lance=>art.Path switch {
                    AspectBranch.Phoenix  =>new Vector3(0,.511f*d,.662f*u),
                    AspectBranch.Caldera  =>new Vector3(0,-.329f*d,-.233f*t),
                    AspectBranch.Glacier  =>new Vector3(.064f*d,.142f*t,.299f*t),
                    AspectBranch.Snowfall =>new Vector3(-.203f*wave,-.06f*t,.447f*d),
                    AspectBranch.Orchard  =>new Vector3(.21f*r,.33f*t-.481f*u,.49f*u),
                    AspectBranch.Briar    =>new Vector3(.177f*wave,.633f*r-.101f*t,-.699f*u),
                    AspectBranch.Tempest  =>new Vector3(.396f*wave,.366f*t,.584f*r),
                    AspectBranch.Lightning=>new Vector3(.38f*kink,.453f*d,-.307f*t),
                    AspectBranch.Aurora   =>new Vector3(.291f*wave,.267f*d,.83f*u),
                    AspectBranch.Eclipse  =>new Vector3(.157f*r,.65f*r-.061f*d,.336f*b-.726f*u),
                    AspectBranch.Daybreak =>new Vector3(0,.036f*d,.527f*d),
                    _=>new Vector3(0,.487f*t,-.81f*d)
                },
                HornForm.Spiral=>art.Path switch {
                    AspectBranch.Phoenix  =>new Vector3(.117f*wave,.509f*d,.476f*u),
                    AspectBranch.Caldera  =>new Vector3(.049f*b,-.26f*d,-.19f*t),
                    AspectBranch.Glacier  =>new Vector3(-.096f*r,.16f*t,-.551f*d),
                    AspectBranch.Snowfall =>new Vector3(.169f*wave,-.173f*u,.679f*u),
                    AspectBranch.Orchard  =>new Vector3(.156f*b,.227f*t,.156f*u),
                    AspectBranch.Briar    =>new Vector3(.26f*wave,.289f*r,-.377f*u),
                    AspectBranch.Tempest  =>new Vector3(.392f*r,.41f*t-.346f*u,.797f*d),
                    AspectBranch.Lightning=>new Vector3(.237f*kink,.541f*d,-.53f*d),
                    AspectBranch.Aurora   =>new Vector3(.217f*wave,.212f*d,.173f*wave+.642f*d),
                    AspectBranch.Eclipse  =>new Vector3(-.262f*wave,.498f*r-.176f*d,-.361f*r+.907f*d),
                    AspectBranch.Daybreak =>new Vector3(0,.116f*d,.431f*d),
                    _=>new Vector3(.081f*r,.424f*t,-.82f*d)
                },
                HornForm.Fork=>art.Path switch {
                    AspectBranch.Phoenix  =>new Vector3(-.153f*wave+.361f*d,.688f*t,.628f*u),
                    AspectBranch.Caldera  =>new Vector3(.191f*d,-.163f*d,-.173f*t),
                    AspectBranch.Glacier  =>new Vector3(-.286f*d,.671f*t,.231f*d),
                    AspectBranch.Snowfall =>new Vector3(.62f*d,.476f*r-.294f*d,.247f*u),
                    AspectBranch.Orchard  =>new Vector3(.129f*r+.253f*d,.206f*t,.281f*d),
                    AspectBranch.Briar    =>new Vector3(.738f*r-.34f*d,.272f*t,-.687f*u),
                    AspectBranch.Tempest  =>new Vector3(-.338f*wave-.157f*d,.423f*t,.467f*u),
                    AspectBranch.Lightning=>new Vector3(.427f*kink+.436f*t,.436f*t,-.293f*t),
                    AspectBranch.Aurora   =>new Vector3(.357f*wave+.194f*d,.706f*d,.808f*u),
                    AspectBranch.Eclipse  =>new Vector3(.88f*b-.497f*d,.434f*t-.383f*u,-.5f*d),
                    AspectBranch.Daybreak =>new Vector3(.721f*d,.531f*r,-.297f*d),
                    _=>new Vector3(-.38f*r+.183f*d,.917f*d,-.749f*d)
                },
                HornForm.Velvet=>art.Path switch {
                    AspectBranch.Phoenix  =>new Vector3(.096f*t,.698f*d,.754f*u),
                    AspectBranch.Caldera  =>new Vector3(.34f*d,-.116f*d,-.084f*d),
                    AspectBranch.Glacier  =>new Vector3(.289f*t,.771f*t,.047f*d),
                    AspectBranch.Snowfall =>new Vector3(.073f*b+.047f*t,-.037f*d,.119f*r),
                    AspectBranch.Orchard  =>new Vector3(.336f*d,.217f*t,-.346f*t),
                    AspectBranch.Briar    =>new Vector3(.644f*r-.242f*d,.442f*t,-.349f*d),
                    AspectBranch.Tempest  =>new Vector3(.57f*t-.237f*wave,.411f*t,.447f*u),
                    AspectBranch.Lightning=>new Vector3(.401f*kink+.601f*d,.579f*d,-.303f*r),
                    AspectBranch.Aurora   =>new Vector3(.311f*wave+.354f*d,.51f*t,.918f*u),
                    AspectBranch.Eclipse  =>new Vector3(.674f*b-.224f*d,.462f*r,-.577f*d),
                    AspectBranch.Daybreak =>new Vector3(.228f*d,.302f*t,.077f*b),
                    _=>new Vector3(.13f*r+.172f*d,.59f*t,-.467f*d)
                },
                _=>art.Path switch {
                    AspectBranch.Phoenix  =>new Vector3(-.131f*wave+.378f*u,.457f*d,.473f*d),
                    AspectBranch.Caldera  =>new Vector3(.604f*r+.327f*d,-.31f*d,-.039f*t),
                    AspectBranch.Glacier  =>new Vector3(.224f*t,.281f*t,-.511f*d),
                    AspectBranch.Snowfall =>new Vector3(.404f*r-.109f*d,.161f*d,.49f*d),
                    AspectBranch.Orchard  =>new Vector3(.381f*d,.413f*r,-.294f*d),
                    AspectBranch.Briar    =>new Vector3(.574f*b-.071f*d,.166f*t,-.83f*u),
                    AspectBranch.Tempest  =>new Vector3(-.338f*wave+.363f*d,.217f*r,.604f*d),
                    AspectBranch.Lightning=>new Vector3(.378f*kink+.37f*d,.351f*d,.21f*d),
                    AspectBranch.Aurora   =>new Vector3(.202f*wave+.071f*d,.258f*t,.846f*u),
                    AspectBranch.Eclipse  =>new Vector3(.842f*r-.195f*d,.47f*r-.23f*d,-.921f*u),
                    AspectBranch.Daybreak =>new Vector3(.563f*t,.063f*d,-.214f*t),
                    _=>new Vector3(.018f*t,.481f*t,.183f*d)
                }
            };
            var bow=rise*Vector3.Lerp(parent,path,art.At(t));
            if(form==HornForm.Swept)
            {
                // A flat brow gives the pair more separation at the root.
                // Let the elemental carving follow the upright shaft rather
                // than pulling its tip down and out over the wing socket.
                float flat=FlatBrow;
                bow.x*=1-.69f*flat;
                bow.z*=1-.76f*flat;
                if(bow.y<0)bow.y*=1-.78f*flat;
                if(art.Family==Aspect.Storm)bow.y+=.26f*flat*d*(1-art.At(t));
            }
            return bow;
        }

        // Cross sections are shared across the two cheeks of a fork and
        // across the three starts of a helix. Wide and shallow makes a leaf,
        // angular makes a prism, while the velvet form keeps a soft bulb.
        static Vector2 HornSection(HornForm form,CrownArt art,float t)
        {
            float b=Sin(PI*t),r=1-t;
            bool velvet=form==HornForm.Velvet;
            float growth=art.Grow(t);
            float ridge=.5f+.5f*Cos(39*t);
            var parent=art.Family switch {
                Aspect.Fire=>new Vector2(.65f+.33f*Sin(10*t)*b,.91f+.16f*Sin(11*t)),
                Aspect.Frost=>new Vector2(.82f+.4f*b,.87f),
                Aspect.Bloom=>new Vector2(.71f+.45f*Sin(9*t)*b,.67f+.26f*b),
                Aspect.Storm=>new Vector2(.64f+.24f*Cos(13*t),.67f+.21f*Sin(13*t)),
                Aspect.Moon=>new Vector2(.69f+.21f*b,.84f-.44f*t),
                _=>new Vector2(.91f+.37f*b,.84f+.28f*b)
            };
            var path=art.Path switch {
                AspectBranch.Phoenix=>new Vector2(.741f-.34f*t,.91f+.31f*Sin(9*t)),
                AspectBranch.Caldera=>new Vector2(1.09f+.23f*ridge,1.13f+.26f*ridge)*(1+(velvet?.13f:.36f)*t),
                AspectBranch.Glacier=>new Vector2(1.14f+.54f*b,.88f+.3f*b),
                AspectBranch.Snowfall=>new Vector2(.98f+.31f*Sin(16*t),.97f+.29f*Sin(16*t)),
                AspectBranch.Orchard=>new Vector2(.72f+.79f*t*t,.69f+.68f*t*t),
                AspectBranch.Briar=>new Vector2(.67f+.14f*ridge,.72f+.23f*ridge),
                AspectBranch.Tempest=>new Vector2(.53f+.36f*Cos(11*t),.71f-.31f*Cos(11*t)),
                AspectBranch.Lightning=>new Vector2(.41f+.13f*Sin(17*t),.59f),
                AspectBranch.Aurora=>new Vector2(.46f+.34f*b,.46f),
                AspectBranch.Eclipse=>new Vector2(.76f-.49f*t,.94f-.49f*t),
                AspectBranch.Daybreak=>new Vector2(.91f+.57f*b,.93f+.31f*b),
                _=>new Vector2(.67f-.17f*t,.79f-.21f*t)*(velvet?1.46f:1)
            };
            float flare=Lerp(art.Family==Aspect.Frost?.53f:.66f,art.Path switch {
                AspectBranch.Glacier=>.4f,AspectBranch.Caldera=>.39f,
                AspectBranch.Snowfall=>.41f,AspectBranch.Eclipse=>.84f,_=>.67f
            },art.At(t));
            float taper=Pow(r,flare);
            // The first rings of the carved shaft flare directly into the
            // skull. A fork shares this root below its two moving prongs.
            if(form is HornForm.Lance or HornForm.Spiral or HornForm.Swept)
                taper*=1+.19f*(1-Ease(0,.22f,t));
            if(velvet)
            {
                float bulb=.65f+.54f*Pow(r,4)+.67f*Rounded((t-.84f)/.154f);
                taper=Lerp(bulb*Sqrt(1-Pow(t,17)),taper,.19f*growth);
            }
            var natural=form==HornForm.Lance?
                new Vector2(1-.31f*t,1.27f)*(1+.13f*Cos(48*t)*Ease(.65f,.31f,t)):Vector2.one;
            var infused=Vector2.Lerp(parent,path,art.At(t));
            if(form==HornForm.Spiral)infused*=.62f+.38f*Pow(1-t,5);
            if(form==HornForm.Swept)infused*=1+.123f*ridge;
            return Vector2.Lerp(natural,infused,growth)*taper;
        }

        int[] HornRig(HornForm form,int side,Func<float,Vector3> axis)
        {
            var joints=new int[4];
            joints[0]=head;
            for(int i=1;i<joints.Length;i++)
                joints[i]=Joint("Horn "+side+"."+i,axis(.08f+.31f*(i-1)),joints[i-1]);
            (hornFlexors??=new()).Add((form,side,joints));
            return joints;
        }

        void CarveHorn(HornForm form,Func<float,Vector3> shaft,float width,float length,int side)
        {
            var art=new CrownArt(genes,form==HornForm.Swept?Trait.SweptHorns:Trait.Horn);
            bool spiral=form==HornForm.Spiral,velvet=form==HornForm.Velvet;
            bool paired=velvet || form is HornForm.Fork or HornForm.Swept;
            bool angular=art.Family==Aspect.Frost && art.Path!=AspectBranch.Snowfall;
            float phase=side<0?.73f:.22f;
            // The tangent and the collar stay in the old socket. Long crests
            // sweep more narrowly on a head already occupied by pinnae.
            float lateral=paired && HasSlot(Slot.Ears)?.85f:1;
            float flex=art.Strength*(form==HornForm.Spiral?.667f:1);
            Vector3 Axis(float t)
            {
                var d=HornBow(form,art,t);
                d.x*=side*lateral;
                if(form==HornForm.Swept && HasSlot(Slot.Back))d.z*=.64f;
                return shaft(t)+d*(flex*length);
            }
            var joints=HornRig(form,side,Axis);
            Skin Bind(float t)=>Chain(joints,Ease(.061f,.294f,t)*t);
            Vector2 Section(float t)=>HornSection(form,art,t)*width;
            var natural=form==HornForm.Swept?Mix(Colors.Ink,Mouth,.43f):
                velvet?Mix(Colors.Base,Colors.Ink,.62f):Mix(Bone,Colors.Ink,.29f);
            Color Paint(float t,float a)
            {
                float spiralLine=spiral?.32f*Ease(.47f,.98f,-Sin(3*a-7*PI*t)):0;
                float line=Pow(Abs(Cos(3*a+1.1f*t)),11);
                float grain=.097f*Sin(44*t-Sin(a)*1.7f)+.19f*line;
                var baseTint=Mix(natural,velvet?Colors.Ink:Bone,Ease(.014f,.71f,t));
                return Mix(Mix(baseTint,Gold,spiralLine),art.Paint(.14f+.64f*t+grain+spiralLine),art.Grow(t));
            }
            int first=mesh.Count;
            mesh.Tube(Axis,Section,t=>Paint(t,0),Bind,velvet?Finish.Velvet:Finish.Enamel,64,
                angular?12:24,Vector3.right,spiral?.129f:0,Paint);
            DetailRange(first,Detail.Crown,phase);
            if(spiral)HornHelix(art,Axis,Bind,width,length);
            else HornFolds(form,art,Axis,Bind,width,length,side,lateral);
        }

        // Three interleaved starts follow the original thread of the spiral
        // horn. Loosen their pitch into openwork or let them lock back into
        // the central lance. All three sink into the same root and point.
        void HornHelix(CrownArt art,Func<float,Vector3> axis,Func<float,Skin> bind,float width,float length)
        {
            float pitch=art.Family switch {
                Aspect.Fire=>1.21f,Aspect.Frost=>.71f,Aspect.Bloom=>1.07f,
                Aspect.Storm=>1.66f,Aspect.Moon=>.63f,_=>1.43f
            };
            float path=art.Path switch {
                AspectBranch.Phoenix=>.73f,AspectBranch.Caldera=>2.18f,AspectBranch.Glacier=>.44f,
                AspectBranch.Snowfall=>1.63f,AspectBranch.Orchard=>1.38f,AspectBranch.Briar=>2.17f,
                AspectBranch.Tempest=>1.17f,AspectBranch.Lightning=>.86f,AspectBranch.Aurora=>.87f,
                AspectBranch.Eclipse=>.52f,AspectBranch.Daybreak=>.68f,AspectBranch.Starfall=>1.69f,
                _=>pitch
            };
            float turns=Lerp(7/6f,Lerp(pitch,path,art.Power),art.Strength);
            // The tangent can point straight forward partway up a hooked
            // shaft. Transport the thread around the full horn's direction
            // there, instead of flipping the cord across the centre.
            var spindle=(axis(1)-axis(0)).normalized;
            var right=Vector3.ProjectOnPlane(Vector3.right,spindle).normalized;
            float start=.41f-.34f*art.Strength;
            for(int j=0;j<3;j++)
            {
                float phase=j/3f;
                // The helix has separate high and low crests rather than
                // three coincident copies. Each path sculpts its own channel.
                float U(float t)=>Lerp(start,1,t);
                Vector2 Cut(float t)
                {
                    float ripple=Sin(13*t+phase*2*PI);
                    float bow=Sin(PI*t);
                    float tooth=1-Abs(2*PingPong(4.3f*t+phase,1)-1);
                    var parent=art.Family switch {
                        Aspect.Fire=>new Vector2(1.13f+.71f*ripple,.63f-.28f*ripple),
                        Aspect.Frost=>new Vector2(.68f+.72f*tooth,.56f),
                        Aspect.Bloom=>new Vector2(.79f+.47f*ripple,.71f+.38f*ripple),
                        Aspect.Storm=>new Vector2(1.34f+.74f*ripple,.42f+.21f*ripple),
                        Aspect.Moon=>new Vector2(1.68f+.27f*bow,.34f+.15f*ripple),
                        _=>new Vector2(.75f+.41f*tooth,.71f-.27f*tooth)
                    };
                    var branch=art.Path switch {
                        AspectBranch.Phoenix=>new Vector2(.74f+2.61f*t+.44f*ripple,.67f-.29f*t),
                        AspectBranch.Caldera=>new Vector2(1.11f+.33f*tooth,.62f+.32f*tooth),
                        AspectBranch.Glacier=>new Vector2(.69f+1.24f*Pow(tooth,2),.75f),
                        AspectBranch.Snowfall=>new Vector2(.61f+.45f*bow,.88f+.31f*ripple),
                        AspectBranch.Orchard=>new Vector2(.74f+1.83f*t,.77f+.36f*ripple),
                        AspectBranch.Briar=>new Vector2(.59f+1.27f*Pow(tooth,3),.34f+.17f*tooth),
                        AspectBranch.Tempest=>new Vector2(.46f+3.37f*t,.83f-.42f*t),
                        AspectBranch.Lightning=>new Vector2(.59f+1.69f*tooth,.31f),
                        AspectBranch.Aurora=>new Vector2(1.42f+1.02f*ripple,.48f+.24f*ripple),
                        AspectBranch.Eclipse=>new Vector2(2.46f-.35f*ripple,.57f-.28f*t),
                        AspectBranch.Daybreak=>new Vector2(1.22f+1.41f*bow,.89f+.16f*ripple),
                        _=>new Vector2(.45f+1.31f*Pow(1-t,2),.52f-.46f*t)
                    };
                    return Vector2.Lerp(parent,branch,art.At(U(t)));
                }
                Vector3 Helix(float t)
                {
                    float u=U(t);
                    var heading=(axis(Min(1,u+.046f))-axis(u-.046f)).normalized;
                    var tangent=Vector3.Lerp(spindle,heading,.24f).normalized;
                    var x=Vector3.ProjectOnPlane(right,tangent).normalized;
                    var z=Vector3.Cross(tangent,x);
                    float twist=t*turns;
                    if(art.Path==AspectBranch.Tempest)twist+=t*(1-t)*art.At(u)*.64f;
                    float a=(phase+twist)*2*PI;
                    float radius=width*.55f*Pow(1-u,.65f)+Min(width*1.62f,length*.163f)*
                        Cut(t).x*Sin(PI*t)*art.Grow(u);
                    return axis(u)+radius*(Cos(a)*x+Sin(a)*z);
                }
                Vector2 Section(float t)
                {
                    float u=U(t);
                    float w=Cut(t).y*width*art.Grow(u)*Pow(Clamp01(Sin(PI*t)),.617f);
                    return new Vector2(1,.574f)*w;
                }
                int first=mesh.Count;
                mesh.Tube(Helix,Section,t=>art.Paint(.35f+t*.576f),t=>bind(U(t)),
                    Finish.Enamel,94,13,Vector3.right,0,
                    (t,a)=>art.Paint(.284f+.554f*t+.33f*Pow(Abs(Cos(a)),6)));
                DetailRange(first,Detail.Crown,phase,0,start,1);
            }
        }

        // An axial flute opens into connected lamellae on a lance, raised
        // scales on the outside of swept horns, a fringe on a fork or the
        // calyx of the short velvet form. The root always lies inside the
        // original shaft and uses exactly its two skin weights.
        void HornFolds(HornForm form,CrownArt art,Func<float,Vector3> axis,Func<float,Skin> bind,
            float width,float length,int side,float lateral)
        {
            bool velvet=form==HornForm.Velvet;
            bool swept=form==HornForm.Swept;
            bool fork=form==HornForm.Fork;
            int ranks=velvet?9:swept?5:fork?3:4;
            int rows=velvet?1:2;
            float amount=art.Strength;
            for(int row=0;row<rows;row++)
            for(int j=0;j<ranks;j++)
            {
                float lane=j/(float)(ranks-1);
                float drift=velvet?Cos(2.4f*j):2*lane-1;
                float theta=velvet?2*PI*j/ranks:row*PI;
                float outwards=Cos(theta);
                float azimuth=Sin(theta);
                float front=velvet?.47f+.17f*drift:.109f+lane*(swept?.603f:.536f);
                float from=Lerp(.77f,front,amount);
                float range=Min(1-from,(velvet?.51f:swept?.33f:fork?.47f:.49f)*(1-.41f*lane));
                float U(float t)=>from+range*t;
                float offset=(j+.63f*row)/ranks;
                float spread=velvet?.35f:fork?(row==0?.34f:.122f):swept?(row==0?.39f:.153f):.337f;
                float gain=velvet?1:1-.39f*lane;
                float upper=art.At(U(.6f));
                // Vary the sweep, spread, thickness and roll of the whole
                // section, including its leading edge against the shaft.
                Vector4 Cut(float t)
                {
                    float b=Sin(PI*t),d=t*t;
                    float crest=Pow(Clamp01(b),.59f);
                    float wave=Sin(6*t+1.91f*drift)*t;
                    float plume=Pow(Clamp01(1-t),.74f);
                    float barb=SmoothStep(0,1,1-Abs(2*PingPong(1.88f*t,1)-1));
                    var root=art.Family switch {
                        Aspect.Fire=>new Vector4(.71f*b+.57f*t+.231f*wave,.45f*d,.72f*d+.23f*wave,.92f*plume),
                        Aspect.Frost=>new Vector4(.83f*t,.39f*t,-.39f*t,1.09f*Min(1,3*plume)),
                        Aspect.Bloom=>new Vector4(.96f*b+.29f*t,.41f*t,.34f*wave,1.32f*crest),
                        Aspect.Storm=>new Vector4(1.14f*t+.383f*wave,-.29f*wave,.53f*t+.52f*wave,.55f*plume),
                        Aspect.Moon=>new Vector4(.52f*b+.13f*t,.22f*d,-.41f*b+.72f*d,.46f*crest),
                        _=>new Vector4(1.33f*t,.43f*t*(.59f+drift),.251f*t,.66f*plume)
                    };
                    var path=art.Path switch {
                        AspectBranch.Phoenix=>new Vector4(1.19f*b+.73f*t,.88f*d,1.57f*d+.33f*b,.72f*crest),
                        AspectBranch.Caldera=>new Vector4(.72f*t+.18f*b,-.29f*d,.21f*t,1.04f*Min(1,3.24f*plume)),
                        AspectBranch.Glacier=>new Vector4((1.12f+.41f*drift)*t,.77f*t,.37f*t,1.13f*Min(1,2*plume)),
                        AspectBranch.Snowfall=>new Vector4(.78f*b+.26f*t,-.48f*d,.71f*t+.16f*wave,1.08f*Pow(Clamp01(1-t*t),.39f)),
                        AspectBranch.Orchard=>new Vector4((.77f+.21f*drift)*b+.72f*t,.77f*t-.29f*d,.49f*t,1.64f*Pow(Clamp01(b),.42f)),
                        AspectBranch.Briar=>new Vector4(1.34f*t,-1.23f*d,.37f*wave,.73f*plume),
                        AspectBranch.Tempest=>new Vector4(1.24f*b+.42f*wave,.39f*t,1.41f*d-.47f*b,.79f*crest),
                        AspectBranch.Lightning=>new Vector4(1.09f*t+.34f*barb*t,.61f*t-.31f*barb*t,-.41f*t,.43f*plume),
                        AspectBranch.Aurora=>new Vector4(.74f*t+.511f*wave,.42f*b+.29f*t,1.67f*d,.87f*crest),
                        AspectBranch.Eclipse=>new Vector4(1.38f*b+.21f*t,.26f*t-.58f*d,-1.06f*d,.68f*plume),
                        AspectBranch.Daybreak=>new Vector4(1.27f*t+.341f*b,.46f*t*(1+drift),.52f*t,1.47f*crest),
                        _=>new Vector4(.41f*t+.256f*b,-.39f*t,1.82f*d,(velvet?.71f:.49f)*plume)
                    };
                    return Vector4.Lerp(root,path,upper);
                }
                // Velvet fringes circle a dome, a fork keeps its bay clear
                // and a swept pair lays the second row behind the shoulder.
                var across=new Vector3(side*outwards*lateral,0,azimuth);
                var back=velvet?new Vector3(-azimuth*side,0,outwards):Vector3.forward;
                if(swept && row>0)
                {
                    across=new Vector3(.17f*side,.13f,1);
                    back=new Vector3(side,0,0);
                }
                float influence=art.Grow(U(.62f))*(.48f+.52f*Ease(.27f,.9f,amount+lane*.29f));
                float relative=length*influence*gain;
                // Leave air between the lifted brow and the outer ridges.
                if(swept && art.Family==Aspect.Storm)relative*=1-.33f*FlatBrow;
                float widthScale=width*influence*(velvet?.51f:.576f)*gain;
                Vector3 Blade(float t)
                {
                    var cut=Cut(t);
                    float outward=cut.x*spread;
                    if(velvet)outward+=.071f*t;
                    return axis(U(t))+relative*(across*outward+Vector3.up*(cut.y*.33f)+back*(.33f*cut.z));
                }
                Vector2 Section(float t)
                {
                    var fold=Cut(t);
                    float w=widthScale*fold.w;
                    return new Vector2(1,velvet?.81f:.45f)*w;
                }
                int first=mesh.Count;
                mesh.Tube(Blade,Section,t=>art.Paint(.29f+.62f*t),
                    t=>bind(U(t)),velvet?Finish.Velvet:Finish.Enamel,22,12,back,0,
                    (t,a)=>art.Paint(.312f+.584f*t+.227f*Pow(Abs(Cos(a)),4)+.043f*drift));
                DetailRange(first,Detail.Crown,offset,0,from,U(1));
            }
        }

        // Rooted responses: a horn follows the skull. Movement builds
        // toward the lighter cutting edge and passes down both sides of
        // a fork in mirror, with soft structures taking longer to settle.
        void PoseHorns(float time,float travel)
        {
            if(hornFlexors==null)return;
            var art=new CrownArt(genes,Has(Trait.SweptHorns)?Trait.SweptHorns:Trait.Horn);
            foreach(var (form,side,joints) in hornFlexors)
            for(int i=1;i<joints.Length;i++)
            {
                float v=i/3f;
                float delay=form switch {
                    HornForm.Spiral=>2.32f,HornForm.Fork=>1.16f,HornForm.Velvet=>1.97f,
                    HornForm.Swept=>1.52f,_=>.93f
                };
                float lag=delay*v;
                float fast=Sin(4.1f*time-2.49f*lag);
                float drift=Sin(1.14f*time-1.62f*lag);
                float breathe=Cos(1.71f*time-lag);
                float toss=Sin(2.74f*time-2.13f*lag);
                float cant=Cos(2.74f*time-2.13f*lag);
                float flare=Pow(.5f+.5f*Sin(2.37f*time-lag),5);
                var body=art.Family switch {
                    Aspect.Fire=>new Vector3(3*fast,2*toss,2.1f*cant),
                    Aspect.Frost=>new Vector3(.46f*breathe,.37f*drift,.67f*cant),
                    Aspect.Bloom=>new Vector3(1.61f*drift,1.84f*breathe,2.23f*drift),
                    Aspect.Storm=>new Vector3(3.1f*toss,3.36f*fast,-3.6f*cant),
                    Aspect.Moon=>new Vector3(2.68f*drift,1.83f*breathe,1.14f*Sin(time-lag)),
                    _=>new Vector3(.77f*breathe,1.17f*cant,-2.21f*flare)
                };
                float snap=Pow(.5f+.5f*Sin(3.86f*time-lag),10);
                var branch=art.Path switch {
                    AspectBranch.Phoenix=>new Vector3(5.41f*flare,3*toss,-3.7f*fast),
                    AspectBranch.Caldera=>new Vector3(-.86f*flare,.88f*drift,.42f*breathe),
                    AspectBranch.Glacier=>new Vector3(.23f*drift,-.58f*cant,.37f*flare),
                    AspectBranch.Snowfall=>new Vector3(2.37f*breathe,1.41f*drift,1.67f*Sin(1.64f*time-2*lag)),
                    AspectBranch.Orchard=>new Vector3(-1.63f*breathe,2.62f*drift,-3.76f*flare),
                    AspectBranch.Briar=>new Vector3(-2.87f*flare,1.43f*cant,1.37f*toss),
                    AspectBranch.Tempest=>new Vector3(3.71f*cant,5.37f*toss,3.24f*toss),
                    AspectBranch.Lightning=>new Vector3(2.31f*snap,2.62f*fast*snap,5.51f*snap),
                    AspectBranch.Aurora=>new Vector3(3.11f*drift,4.42f*breathe,3.67f*Sin(1.97f*time-2.67f*lag)),
                    AspectBranch.Eclipse=>new Vector3(-4.26f*drift,1.76f*breathe,3.14f*Pow(.5f+.5f*drift,4)),
                    AspectBranch.Daybreak=>new Vector3(2.18f*flare,-1.36f*breathe,-2.94f*drift),
                    _=>new Vector3(2.52f*toss,1.43f*cant,.97f*fast)
                };
                var motion=Vector3.Lerp(body,branch,art.At(v));
                motion.z*=side;
                motion.y*=side;
                // Helical filaments wind and unwind around the spar. An
                // ossicone nods, while the long backswept horn banks.
                motion=form switch {
                    HornForm.Spiral=>new Vector3(.63f*motion.x,2.46f*motion.y,.67f*motion.z),
                    HornForm.Fork=>new Vector3(.73f*motion.x,.61f*motion.y,1.36f*motion.z),
                    HornForm.Velvet=>new Vector3(1.57f*motion.x,.84f*motion.y,1.21f*motion.z),
                    HornForm.Swept=>new Vector3(.63f*motion.x,1.26f*motion.y,.86f*motion.z),
                    _=>motion
                };
                float load=(.16f+.84f*v*v)*art.Strength*(1+.31f*travel);
                bones[joints[i]].localRotation=Quaternion.Euler(motion*load);
            }
        }
    }
}
