using UnityEngine;
using static Wildform.Tints;
using static UnityEngine.Mathf;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Carry a flexible whip in three dimensions. A paddle instead keeps
        // a deep, load-bearing keel, free to bank across its direction of travel.
        // Coordinates here are fractions of the original length, before the
        // player's reach, tip curl and flex modifiers are applied.
        static Vector3 SailArc(TailArt art,Vector3 original,Vector3 seat,float length,float t,bool paddle)
        {
            float a=PI*t, b=Sin(a), d=t*t, end=d*d, wave=Sin(2*a);
            Vector3 Arc(float x,float y,float z)=>new(x*t,y,z);
            var body=paddle?art.Family switch {
                Aspect.Fire=>Arc(.09f*b,-.09f*b+.186f*end,t-.086f*end),
                Aspect.Frost=>Arc(-.054f*d,.065f*b-.15f*d,t),
                Aspect.Bloom=>Arc(.19f*wave,-.048f*b+.18f*t,t-.143f*end),
                Aspect.Storm=>Arc(.21f*Sin(a*2.4f),.106f*wave*t+.087f*d,t),
                Aspect.Moon=>Arc(-.11f*b,-.144f*b+.264f*end,t-.16f*end),
                _=>Arc(.063f*b,.159f*b-.064f*t,t-.052f*d)
            }:art.Family switch {
                Aspect.Fire=>Arc(.118f*Sin(3*a),-.063f*b+.399f*end,t-.217f*end),
                Aspect.Frost=>Arc(-.08f*b,.073f*t+.04f*b,t),
                Aspect.Bloom=>Arc(.24f*wave,.27f*d-.147f*t*Sin(2.42f*a),t-.28f*end*t),
                Aspect.Storm=>Arc(.27f*Sin(2.51f*a),.118f*Sin(3.31f*a)*t+.169f*d,t-.076f*d),
                Aspect.Moon=>Arc(-.21f*b,.31f*b+.086f*t,t-.061f*d),
                _=>Arc(.12f*wave,.21f*d-.082f*wave,t)
            };
            var design=paddle?art.Path switch {
                AspectBranch.Phoenix=>Arc(-.115f*b,.34f*d-.09f*b,t-.212f*end),
                AspectBranch.Caldera=>Arc(.105f*wave,-.12f*t,t-.18f*d),
                AspectBranch.Glacier=>Arc(-.075f*t,.14f*d,t-.039f*end),
                AspectBranch.Snowfall=>Arc(.162f*b,.119f*wave+.125f*d,t-.045f*d),
                AspectBranch.Orchard=>Arc(-.18f*wave,-.07f*wave+.12f*d,t-.27f*end),
                AspectBranch.Briar=>Arc(.18f*Sin(2.7f*a),.076f*wave-.06f*t,t),
                AspectBranch.Tempest=>Arc(-.238f*wave,.188f*t*Sin(2.48f*a)+.086f*d,t-.15f*end),
                AspectBranch.Lightning=>Arc(.22f*Sin(2.16f*a),.073f*t-.107f*Sin(3*a)*t,t+.098f*d),
                AspectBranch.Aurora=>Arc(-.202f*Sin(2.34f*a),.112f*wave+.13f*d,t+.101f*d),
                AspectBranch.Eclipse=>Arc(.236f*b,-.104f*b+.434f*end,t-.384f*end),
                AspectBranch.Daybreak=>Arc(.11f*wave,.071f*b+.077f*d,t-.23f*d),
                AspectBranch.Starfall=>Arc(-.09f*wave,.139f*b-.134f*d,t+.069f*d),
                _=>body
            }:art.Path switch {
                AspectBranch.Phoenix=>Arc(.164f*wave,.503f*d+.066f*wave*t,t-.096f*d),
                AspectBranch.Caldera=>Arc(-.09f*b,.104f*b-.104f*t,t-.124f*d),
                AspectBranch.Glacier=>Arc(.064f*t,.296f*d-.011f*b,t-.041f*d),
                AspectBranch.Snowfall=>Arc(.19f*Sin(2.6f*a),.184f*b+.093f*wave-.048f*d,t-.083f*d),
                AspectBranch.Orchard=>Arc(.144f*Sin(2.42f*a),.105f*t+.243f*t*Sin(1.51f*a),t-.129f*end),
                AspectBranch.Briar=>Arc(-.229f*b,.491f*d-.121f*Sin(2.21f*a)*t,t-.381f*end),
                AspectBranch.Tempest=>Arc(.317f*Sin(2.67f*a),.086f*t+.157f*Sin(2.48f*a)*t,t-.151f*end),
                AspectBranch.Lightning=>Arc(.194f*Sin(3.16f*a),.118f*d-.077f*Sin(4.41f*a)*t,t+.086f*d),
                AspectBranch.Aurora=>Arc(.26f*Sin(2.63f*a),.169f*wave+.192f*d,t+.086f*d),
                AspectBranch.Eclipse=>Arc(-.236f*b,.452f*d-.109f*b,t-.46f*end),
                AspectBranch.Daybreak=>Arc(.058f*b,.295f*b+.246f*end,t-.156f*d),
                AspectBranch.Starfall=>Arc(-.14f*wave,.225f*b-.128f*d,t+.085f*d),
                _=>body
            };
            var target=seat+length*Vector3.Lerp(body,design,art.At(t));
            // Ease out of downward arcs on low slung or legless bodies.
            if(target.y<seat.y)target.y=Lerp(seat.y,target.y,Ease(.25f,1.28f,seat.y));
            return Vector3.Lerp(original,target,art.Strength*Ease(.012f,.4f,t));
        }

        static Vector2 SailSize(TailArt art,Vector2 r,float t,bool paddle)
        {
            float strength=art.Strength*Ease(.09f,.68f,t);
            float narrow=art.Family switch {
                Aspect.Fire=>.49f,Aspect.Frost=>.61f,Aspect.Bloom=>.44f,
                Aspect.Storm=>.28f,Aspect.Moon=>.21f,_=>.64f
            };
            float thickness=art.Path switch {
                AspectBranch.Caldera=>1.18f,AspectBranch.Glacier=>.83f,AspectBranch.Snowfall=>.68f,
                AspectBranch.Lightning=>.17f,AspectBranch.Daybreak=>.71f,AspectBranch.Orchard=>.39f,
                _=>.67f*narrow
            };
            float spine=Lerp(narrow,thickness,art.At(t));
            return Vector2.Scale(r,Vector2.Lerp(Vector2.one,paddle?
                new Vector2(.62f+spine,.49f+.42f*spine):new Vector2(spine,.79f*spine+.04f),strength));
        }

        // Unequal dorsal and ventral lobes grow directly from the skin loft.
        // Wide strokes establish the profile, then the smaller cuts open up.
        static float SailEdge(TailArt art,float t,int sign,bool paddle)
        {
            bool top=sign>0;
            float Bell(float c,float w)=>Rounded((t-c)/w);
            float Ray(float c,float w)=>FoilPoint(t,c,w);
            float sharp=Ease(.34f,.99f,art.Strength);
            float branch=art.At(t);
            float lobe=Sin(PI*t);
            float cut=Abs(Sin(PI*(6*t+.12f*sign)));
            float crest=top?1:.19f;
            float body=paddle?art.Family switch {
                Aspect.Fire=>top?.27f*lobe+.62f*Bell(.59f,.18f)+.48f*Bell(.81f,.091f)*sharp:.25f*Bell(.75f,.25f),
                Aspect.Frost=>.76f*Ray(top?.73f:.88f,.41f)+.23f*sharp*Ray(.5f,.16f),
                Aspect.Bloom=>.712f*Bell(top?.571f:.73f,.319f)+.136f*sharp*cut*lobe,
                Aspect.Storm=>.18f*lobe+.73f*Bell(top?.39f:.66f,.16f)+.47f*sharp*Bell(top?.846f:.93f,.116f),
                Aspect.Moon=>top?.121f*lobe:.733f*Bell(.537f,.28f),
                _=>top?1.17f*Bell(.487f,.284f)+sharp*.21f*lobe*cut:.176f*Bell(.676f,.209f)
            }:art.Family switch {
                Aspect.Fire=>crest*(.28f*lobe+.69f*Bell(.49f,.11f)+sharp*(.77f*Bell(.667f,.094f)+.48f*Bell(.8f,.065f))),
                Aspect.Frost=>.42f*Ray(.64f,.376f)+.12f*sharp*cut*lobe,
                Aspect.Bloom=>.43f*Bell(top?.42f:.59f,.161f)+.254f*sharp*Bell(top?.656f:.789f,.111f),
                Aspect.Storm=>.19f*Bell(top?.621f:.338f,.151f)+.31f*Bell(top?.374f:.816f,.097f),
                Aspect.Moon=>.184f*Bell(top?.526f:.722f,.29f),
                _=>crest*(1.08f*Bell(.53f,.314f)+.174f*sharp*cut*lobe)
            };
            float shape=paddle?art.Path switch {
                AspectBranch.Phoenix=>top?.89f*Ray(.51f,.26f)+.71f*Ray(.711f,.138f):.57f*Bell(.68f,.239f),
                AspectBranch.Caldera=>top?(.963f-.216f*cut)*Bell(.53f,.46f):.289f*Bell(.62f,.294f),
                AspectBranch.Glacier=>.54f*Ray(.39f,.17f)+1.02f*Ray(top?.69f:.779f,.29f),
                AspectBranch.Snowfall=>.064f*lobe+.52f*Bell(.382f,.147f)+.48f*Bell(.764f,.151f),
                AspectBranch.Orchard=>.414f*Bell(top?.38f:.489f,.178f)+.78f*Bell(top?.73f:.79f,.248f),
                AspectBranch.Briar=>crest*(.27f*lobe+.76f*Ray(.38f,.117f)+.82f*Ray(.602f,.116f)+.65f*Ray(.79f,.088f)),
                AspectBranch.Tempest=>.91f*Bell(top?.469f:.765f,.219f)+.29f*Bell(top?.739f:.418f,.151f),
                AspectBranch.Lightning=>.089f*lobe+.76f*Ray(top?.684f:.471f,.156f)+.426f*Ray(top?.443f:.803f,.136f),
                AspectBranch.Aurora=>.456f*Bell(top?.641f:.411f,.198f)+.277f*Bell(top?.38f:.839f,.138f),
                AspectBranch.Eclipse=>top?.18f*Bell(.423f,.12f):.861f*Bell(.703f,.272f),
                AspectBranch.Daybreak=>.913f*Bell(.593f,.378f)+.079f*lobe*cut,
                AspectBranch.Starfall=>top?.276f*Bell(.473f,.174f):.633f*Ray(.587f,.227f)+.339f*Ray(.816f,.142f),
                _=>body
            }:art.Path switch {
                AspectBranch.Phoenix=>crest*(.55f*Bell(.35f,.14f)+.91f*Ray(.552f,.167f)+1.07f*Ray(.738f,.154f)),
                AspectBranch.Caldera=>crest*(1-.38f*cut)*Bell(.521f,.397f),
                AspectBranch.Glacier=>.724f*Ray(top?.679f:.515f,.279f)+.45f*Ray(top?.408f:.834f,.163f),
                AspectBranch.Snowfall=>.39f*Bell(.378f,.14f)+.253f*Bell(.64f,.133f)+.17f*Bell(.831f,.08f),
                AspectBranch.Orchard=>.62f*Bell(top?.51f:.455f,.216f)+.432f*Bell(top?.792f:.733f,.119f),
                AspectBranch.Briar=>crest*(.572f*Ray(.373f,.108f)+.448f*Ray(.56f,.089f)+.391f*Ray(.747f,.065f)),
                AspectBranch.Tempest=>.62f*Bell(top?.483f:.699f,.183f)+.15f*lobe*cut,
                AspectBranch.Lightning=>.454f*Ray(top?.442f:.59f,.084f)+.29f*Ray(top?.71f:.86f,.077f),
                AspectBranch.Aurora=>.217f*lobe*(1+.67f*sign*Sin(13*t)),
                AspectBranch.Eclipse=>top?.262f*Bell(.35f,.181f):.415f*Bell(.593f,.237f),
                AspectBranch.Daybreak=>.67f*Bell(top?.528f:.599f,.353f)+.169f*cut*lobe,
                AspectBranch.Starfall=>top?.097f*lobe:.64f*Ray(.469f,.156f)+.42f*Ray(.663f,.141f)+.21f*Ray(.817f,.093f),
                _=>body
            };
            return art.Strength*Ease(.27f-.19f*art.Strength,.73f-.31f*art.Strength,t)*
                Ease(1,.901f,t)*Lerp(body,shape,branch);
        }

        // Joint-space pitch, sweep and bank. The travelling wave in the
        // paddle starts at the hip. The whip stores the turn until its tip.
        void PoseSail(float time,float travel,float u,bool paddle,ref float pitch,ref float wag,ref float roll)
        {
            var a=tailArt;
            float t=time+.114f*travel*Sin(Tau*motion.wave);
            float Pulse(float x)=>Pow(.5f+.5f*Sin(x),6);
            float s=u*u;
            var body=paddle?a.Family switch {
                Aspect.Fire=>new Vector3(-1.9f*Pulse(3*t-3*u),4.8f*Sin(2.8f*t-3*u),3*Sin(3*t-4*u)),
                Aspect.Frost=>new Vector3(.42f*Sin(t),3.7f*(1-s)*Sin(t*1.28f-u),-1.9f*Cos(t)),
                Aspect.Bloom=>new Vector3(1.3f*Cos(t-3*u),3*Sin(1.7f*t-4*u),4.8f*Sin(1.7f*t-2*u)),
                Aspect.Storm=>new Vector3(.69f*Sin(4*t-u),6*Sin(3.24f*t-5*u),3*Cos(3.24f*t-6*u)),
                Aspect.Moon=>new Vector3(-1.73f*Sin(.92f*t-2*u),4.1f*Cos(.92f*t-3*u),-4.6f*Cos(.92f*t-2*u)),
                _=>new Vector3(-1.41f*Pulse(1.42f*t),2.7f*Sin(1.41f*t-u),5.1f*Sin(1.41f*t-4*u))
            }:a.Family switch {
                Aspect.Fire=>new Vector3(-4*s*Pulse(3.7f*t-6*u),3.6f*Sin(3.7f*t-6*u),4*u*Cos(5*t-7*u)),
                Aspect.Frost=>new Vector3(.66f*Sin(1.4f*t),3*(1-s)*Sin(1.51f*t-u),1.7f*Sin(1.5f*t+u)),
                Aspect.Bloom=>new Vector3(3.8f*s*Cos(1.31f*t-4*u),4.4f*Sin(1.31f*t-4*u),4*Cos(1.31f*t-4*u)),
                Aspect.Storm=>new Vector3(2*Sin(3.6f*t-7*u),6.4f*Sin(3.6f*t-7.1f*u),-4*Cos(3.6f*t-7*u)),
                Aspect.Moon=>new Vector3(2.6f*Sin(.98f*t-3*u),4.1f*Cos(.98f*t-3*u),2.7f*Sin(.98f*t-2*u)),
                _=>new Vector3(-2.7f*Pulse(1.86f*t-3*u),3*Sin(1.86f*t-u),4*Cos(1.86f*t-2*u))
            };
            float snap=Pulse(2.71f*t-1.64f*u);
            var path=paddle?a.Path switch {
                AspectBranch.Phoenix=>new Vector3(-2.64f*Pulse(2.73f*t-2*u),4.1f*Cos(2.73f*t-3*u),4.8f*Sin(2.73f*t-2*u)),
                AspectBranch.Caldera=>new Vector3(.39f*Cos(t),5*(1-s)*Sin(1.12f*t),-1.2f*Sin(t-u)),
                AspectBranch.Glacier=>new Vector3(-1.8f*Pulse(1.7f*t),2.8f*Cos(1.7f*t)*(.96f-s),3.4f*Cos(1.7f*t)),
                AspectBranch.Snowfall=>new Vector3(1.4f*Sin(1.3f*t-3*u),2*Cos(1.3f*t-5*u),-4.6f*u*Sin(2*t-4*u)),
                AspectBranch.Orchard=>new Vector3(-1.7f*Pulse(t*1.8f-3*u),4*Cos(1.8f*t-4*u),5.2f*Sin(t-3*u)),
                AspectBranch.Briar=>new Vector3(-.71f*snap,8.6f*snap*(1-1.62f*s),-4.3f*snap),
                AspectBranch.Tempest=>new Vector3(1.6f*Sin(2.43f*t-5*u),7.8f*Sin(2.43f*t-4*u),6*Cos(2.43f*t-5*u)),
                AspectBranch.Lightning=>new Vector3(-1.6f*snap,(1+9*snap)*Sin(8*t-6*u),6*u*snap),
                AspectBranch.Aurora=>new Vector3(1.8f*Sin(1.61f*t-6*u),4.2f*Sin(1.61f*t-6*u),6*Cos(1.61f*t-5*u)),
                AspectBranch.Eclipse=>new Vector3(-4*s*Pulse(1.4f*t-2*u),3.3f*Cos(t-2*u),-4*Sin(1.4f*t-u)),
                AspectBranch.Daybreak=>new Vector3(-1.3f*Pulse(t),2.5f*Sin(t-u),6*Cos(t-u)),
                AspectBranch.Starfall=>new Vector3(-1.8f*Pulse(2*t-3*u),4.7f*Cos(2*t-2*u),-7*u*Pulse(2*t-4*u)),
                _=>body
            }:a.Path switch {
                AspectBranch.Phoenix=>new Vector3(-3.2f*Sin(3*t-4*u),5*u*Sin(4*t-5*u),6*Cos(3*t-3*u)),
                AspectBranch.Caldera=>new Vector3(-1.5f*Pulse(t-u),4.6f*Sin(t-1.5f*u)*(1-s),-1.1f*Cos(t)),
                AspectBranch.Glacier=>new Vector3(-1.74f*Pulse(1.42f*t),3*Sin(1.42f*t)*(1-u),4*Cos(1.42f*t)),
                AspectBranch.Snowfall=>new Vector3(2.2f*Sin(1.32f*t-5*u),3.2f*Cos(1.32f*t-4*u),-2.4f*Sin(t-4*u)),
                AspectBranch.Orchard=>new Vector3(-2.4f*Pulse(t*1.6f-3*u),3.9f*Sin(1.6f*t-2.4f*u),3*u*Cos(t-u)),
                AspectBranch.Briar=>new Vector3(-5*s*snap,6.1f*snap*(1-2.6f*s),-3.1f*snap),
                AspectBranch.Tempest=>new Vector3(3.5f*Sin(2.56f*t-5*u),6.3f*Cos(2.56f*t-5*u),5*Sin(2.56f*t-5*u)),
                AspectBranch.Lightning=>new Vector3(-2.7f*u*snap,(2+14*snap)*u*Sin(8*t-7*u),6*snap),
                AspectBranch.Aurora=>new Vector3(3.8f*Sin(1.77f*t-6*u),5.1f*Cos(1.77f*t-6*u),3.9f*Cos(1.77f*t-4*u)),
                AspectBranch.Eclipse=>new Vector3(-6.3f*s*Pulse(1.1f*t-u),3.4f*Sin(t-4*u),4.9f*Sin(t-u)),
                AspectBranch.Daybreak=>new Vector3(-2.7f*Pulse(1.54f*t),3*Cos(1.54f*t-u),6.2f*Sin(1.54f*t-2*u)),
                AspectBranch.Starfall=>new Vector3(3.2f*s*Pulse(2*t-3*u)-1,5.2f*Sin(2*t-3*u),-4*u*Cos(2*t-5*u)),
                _=>body
            };
            var gesture=Vector3.Lerp(body,path,a.At(u))*(a.Strength*(1+.28f*travel));
            pitch=pitch*(1-.7f*a.Strength)+gesture.x;
            wag=wag*(1-.68f*a.Strength)+gesture.y;
            roll+=gesture.z;
        }
    }
}
