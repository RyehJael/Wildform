using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        enum BladeKind { Keel, Flipper, Paddle }

        // A chord measured in fractions of the natural span. The leading
        // and trailing halves can grow independently on the same skeleton.
        // The lip is the rise of the rear margin relative to the spine.
        readonly struct BladeProfile
        {
            public readonly Vector3 Shift;
            public readonly float Fore,Aft,Thick,Lip;
            public BladeProfile(float outboard,float rise,float sweep,float fore,float aft,float thick,float lip)
            {
                Shift=new Vector3(outboard,rise,sweep);
                Fore=fore;
                Aft=aft;
                Thick=thick;
                Lip=lip;
            }

            BladeProfile(BladeProfile a,BladeProfile b,float t)
            {
                Shift=Vector3.Lerp(a.Shift,b.Shift,t);
                Fore=Lerp(a.Fore,b.Fore,t);
                Aft=Lerp(a.Aft,b.Aft,t);
                Thick=Lerp(a.Thick,b.Thick,t);
                Lip=Lerp(a.Lip,b.Lip,t);
            }

            // A rounded scallop, a straight bevel and a taper with a
            // strong shoulder. Lay the relief into the living margin.
            static float Petal(float u)=>Sqrt(Max(0,1-u*u));
            static float Peak(float u)=>Max(0,1-Abs(u));
            static float Reed(float u)=>Pow(Peak(u),1.56f);

            // Shark. Keep a cutting edge, with the great changes of
            // section along the trailing side of the swept triangle.
            public static BladeProfile Keel(SurfaceArt a,float t)
            {
                float q=t*t, b=Sin(PI*t), w=Sin(11*t), h=1-t;
                float flame=Reed((t-.47f)*7)+1.28f*Reed((t-.73f)*6);
                float frost=Peak((t-.37f)*10)+Peak((t-.61f)*10)+Peak((t-.81f)*11);
                float leaf=Petal((t-.54f)*2.46f);
                float curl=Sin(Tau*t);
                var baseShape=a.Family switch {
                    Aspect.Fire=>new BladeProfile(.19f*t,.42f*q+.079f*w,-.12f*q,.245f*h,.087f+.28f*flame,.041f,.24f*flame),
                    Aspect.Frost=>new BladeProfile(.31f*t,.18f*t,-.472f*q,.134f+.088f*frost,.14f+.25f*frost,.064f,.031f),
                    Aspect.Bloom=>new BladeProfile(-.094f*t,.21f*b-.062f*t,.156f*q,.106f+.29f*leaf,.09f+.27f*leaf,.052f,.19f*b),
                    Aspect.Storm=>new BladeProfile(.11f*b,.186f*t+.124f*curl,.42f*q,.092f+.144f*b,.24f+.144f*w,.091f,.11f*w),
                    Aspect.Moon=>new BladeProfile(.116f*b+.26f*q,.395f*q,-.48f*q-.27f*b,.062f+.061f*b,.055f+.391f*h,.039f,-.094f*b),
                    _=>new BladeProfile(.152f*t,.205f*t,-.226f*b,.141f+.19f*b+.065f*frost,.145f+.282f*frost,.047f,.16f*frost)
                };
                if(a.Path==AspectBranch.None)return baseShape;
                float pinion=Reed((t-.34f)*8)+Reed((t-.545f)*9)+Reed((t-.766f)*8);
                float snow=Petal((t-.43f)*5)+Petal((t-.75f)*5.9f);
                float thrust=Reed((t-.34f)*11)+Reed((t-.59f)*11)+Reed((t-.79f)*11);
                float bolt=2*PingPong(4.19f*t+.81f,1)-1;
                var next=a.Path switch {
                    AspectBranch.Phoenix=>new BladeProfile(.15f*t,.261f*q,.34f*q,.09f+.074f*b,.113f+.55f*pinion,.033f,.12f*pinion),
                    AspectBranch.Caldera=>new BladeProfile(-.23f*q,.177f*flame,.06f*t,.224f+.05f*bolt,.237f+.13f*frost,.139f,.027f),
                    AspectBranch.Glacier=>new BladeProfile(.06f*t,.41f*t,-.17f*b,.17f+.153f*Peak((t-.59f)*3),.156f+.53f*Peak((t-.49f)*4),.127f,-.203f*b),
                    AspectBranch.Snowfall=>new BladeProfile(.023f*q,.067f*curl,.21f*b,.14f+.111f*snow,.109f+.23f*snow,.077f,-.212f*snow),
                    AspectBranch.Orchard=>new BladeProfile(-.19f*q,.21f*q+.13f*b,-.14f*q,.116f+.25f*Petal((t-.61f)*3),.136f+.28f*snow,.067f,.314f*snow),
                    AspectBranch.Briar=>new BladeProfile(.15f*t,.173f*b+.05f*w,-.085f*t,.061f+.281f*thrust,.094f+.393f*thrust,.045f,.217f*thrust),
                    AspectBranch.Tempest=>new BladeProfile(.06f*t,.26f*b+.043f*w,.278f*q,.14f+.13f*snow,.19f+.11f*snow,.11f,.156f*w),
                    AspectBranch.Lightning=>new BladeProfile(.319f*t,.216f*t+.082f*bolt,.155f*bolt,.104f+.094f*thrust,.092f+.238f*Reed((t-.65f)*9),.035f,.036f*bolt),
                    AspectBranch.Aurora=>new BladeProfile(.17f*t,.26f*t+.19f*curl,.311f*t,.072f,.19f+.459f*b,.035f,.18f*w),
                    AspectBranch.Eclipse=>new BladeProfile(.309f*b-.183f*q,.276f*q,.47f*q,.08f,.094f+.27f*Reed((t-.493f)*4),.044f,.122f*curl),
                    AspectBranch.Daybreak=>new BladeProfile(.27f*q,.292f*t,-.392f*t,.09f+.16f*h+.243f*thrust,.107f+(.341f+.449f*t)*thrust,.042f,.32f*thrust),
                    _=>new BladeProfile(.193f*t,-.08f*t+.21f*b,.42f*q,.06f+.128f*h,.051f+.66f*Reed((t-.69f)*5.7f),.034f,-.186f*b)
                };
                return new BladeProfile(baseShape,next,a.At(t));
            }

            // Rorqual. The narrow sickle tapers around a rolled shoulder.
            // Long folds follow its sweep. Small pressure ridges form on
            // the leading edge instead of widening the root into a web.
            public static BladeProfile Flipper(SurfaceArt a,float t)
            {
                float q=t*t, b=Sin(PI*t), h=1-t, w=Sin(13*t);
                float plume=Reed((t-.43f)*9)+Reed((t-.67f)*7);
                float land=Peak((t-.38f)*6)+Peak((t-.67f)*5);
                float tide=Sin(Tau*t);
                float lobe=Petal((t-.662f)*3.09f);
                float roll=Petal((t-.48f)*6)+.83f*Petal((t-.78f)*6.7f);
                var baseShape=a.Family switch {
                    Aspect.Fire=>new BladeProfile(.15f*t+.047f*w,.248f*q+.063f*w,.23f*q,.089f+.065f*h,.061f+.191f*plume,.036f,.177f*plume),
                    Aspect.Frost=>new BladeProfile(.413f*q,.134f*t,-.264f*q,.094f+.14f*land,.105f+.063f*land,.042f,-.02f),
                    Aspect.Bloom=>new BladeProfile(.31f*b,.174f*b,.109f*t,.074f+.133f*lobe,.074f+.112f*lobe,.031f,.137f*lobe),
                    Aspect.Storm=>new BladeProfile(.113f*t+.064f*tide,.098f*t+.088f*w,.329f*q,.13f+.029f*w,.108f+.08f*roll,.061f,.094f*w),
                    Aspect.Moon=>new BladeProfile(.256f*b-.21f*q,.213f*q,.214f*b,.069f+.058f*b,.044f+.148f*h,.032f,-.056f*b),
                    _=>new BladeProfile(.286f*t,.254f*t,-.083f*t,.141f+.127f*plume-.112f*q,.131f+.233f*plume,.046f,.124f*plume)
                };
                if(a.Path==AspectBranch.None)return baseShape;
                float fine=Reed((t-.412f)*10)+Reed((t-.598f)*10)+Reed((t-.784f)*10);
                float bolt=2*PingPong(4*t,1)-1;
                float scale=Petal((t-.39f)*6.8f)+Petal((t-.638f)*7.6f)+Petal((t-.857f)*9);
                var next=a.Path switch {
                    AspectBranch.Phoenix=>new BladeProfile(.276f*t,.322f*q,.17f*q,.119f-.067f*q,.063f+.448f*fine,.03f,.12f*fine),
                    AspectBranch.Caldera=>new BladeProfile(.067f*b,.078f*land,-.19f*q,.16f+.051f*bolt,.177f+.076f*land,.098f,.049f*land),
                    AspectBranch.Glacier=>new BladeProfile(.363f*t,.314f*t,-.028f*q,.168f+.04f*land,.107f+.37f*Peak((t-.59f)*4.7f),.079f,-.217f*land),
                    AspectBranch.Snowfall=>new BladeProfile(.104f*t,.107f*b-.089f*t,.13f*t,.094f+.078f*scale,.077f+.138f*scale,.049f,-.1f*scale),
                    AspectBranch.Orchard=>new BladeProfile(.183f*q,.112f*q+.178f*b,-.043f*b,.09f+.197f*roll,.089f+.21f*roll,.034f,.199f*roll),
                    AspectBranch.Briar=>new BladeProfile(.184f*t,.027f*w,.17f*t,.096f+.172f*plume,.053f+.299f*fine,.046f,.115f*fine),
                    AspectBranch.Tempest=>new BladeProfile(.116f*b,.163f*b+.054f*tide,.096f*q,.17f+.061f*roll,.147f+.148f*roll,.072f,.104f*w),
                    AspectBranch.Lightning=>new BladeProfile(.342f*t+.153f*bolt,.101f*t+.092f*bolt,.283f*t-.063f*bolt,.061f,.037f+.235f*plume,.027f,.047f),
                    AspectBranch.Aurora=>new BladeProfile(.319f*q,.31f*t+.113f*tide,.32f*q,.092f,.116f+.261f*b,.028f,.174f*w),
                    AspectBranch.Eclipse=>new BladeProfile(.198f*tide+.239f*t,.21f*t-.047f*w,.231f*q,.082f,.069f+.144f*plume,.043f,-.114f*plume),
                    AspectBranch.Daybreak=>new BladeProfile(.552f*q,.219f*q,-.411f*t,.093f+.112f*b,.08f+.429f*plume,.038f,.313f*plume),
                    _=>new BladeProfile(.138f*q,.106f*b-.054f*t,.518f*q,.037f+.116f*h,.029f+.352f*Reed((t-.471f)*7),.026f,-.113f*b)
                };
                return new BladeProfile(baseShape,next,a.At(t));
            }

            // Sea turtle. The wrist opens into a much wider oval. Folds
            // gather around the distal fan, and the short rear steering
            // paddles echo the rhythm of the front pair at a smaller scale.
            public static BladeProfile Paddle(SurfaceArt a,float t)
            {
                float q=t*t,b=Sin(PI*t),curl=Sin(Tau*t),w=Sin(13*t);
                float fan=Petal((t-.68f)*2.85f);
                float split=Petal((t-.414f)*6.1f)+Petal((t-.738f)*5.8f);
                float tooth=Peak((t-.43f)*6.4f)+Peak((t-.68f)*7)+Peak((t-.9f)*8);
                float wave=Reed((t-.59f)*5);
                var baseShape=a.Family switch {
                    Aspect.Fire=>new BladeProfile(.084f*t,.217f*q+.097f*curl,-.122f*t,.154f+.098f*fan,.1f+.282f*tooth,.056f,.236f*tooth),
                    Aspect.Frost=>new BladeProfile(.186f*t,.122f*q,-.3f*q,.152f+.112f*tooth,.16f+.151f*tooth,.062f,.042f*tooth),
                    Aspect.Bloom=>new BladeProfile(-.107f*q,.073f*b,.164f*b,.103f+.229f*fan,.119f+.286f*fan,.051f,.121f*fan),
                    Aspect.Storm=>new BladeProfile(.111f*b,.076f*t+.117f*w,.286f*q,.102f+.133f*b,.158f+.158f*split,.079f,.158f*w),
                    Aspect.Moon=>new BladeProfile(.181f*q,.213f*q,-.371f*q-.211f*b,.079f+.117f*b,.094f+.183f*split,.032f,-.058f*split),
                    _=>new BladeProfile(.114f*q,.113f*t,.128f*q,.182f+.143f*fan,.19f+.362f*wave,.042f,.18f*wave)
                };
                if(a.Path==AspectBranch.None)return baseShape;
                float beam=Reed((t-.417f)*8)+Reed((t-.652f)*8)+Reed((t-.868f)*8);
                float step=2*PingPong(4.49f*t+.51f,1)-1;
                float snow=Petal((t-.376f)*7.5f)+Petal((t-.633f)*8.3f)+Petal((t-.858f)*9);
                var next=a.Path switch {
                    AspectBranch.Phoenix=>new BladeProfile(.112f*q,.298f*q,.206f*t,.164f-.122f*q,.111f+.408f*beam,.032f,.12f*beam),
                    AspectBranch.Caldera=>new BladeProfile(-.169f*q,.028f*step,-.022f*q,.227f+.05f*step,.214f+.076f*tooth,.106f,.056f*step),
                    AspectBranch.Glacier=>new BladeProfile(.06f*t,.323f*t,-.069f*b,.11f+.166f*Peak((t-.67f)*4),.121f+.467f*Peak((t-.501f)*3.6f),.108f,-.19f*tooth),
                    AspectBranch.Snowfall=>new BladeProfile(-.017f*t,.054f*curl-.048f*q,.153f*q,.137f+.085f*snow,.196f+.148f*snow,.052f,-.156f*snow),
                    AspectBranch.Orchard=>new BladeProfile(-.044f*q,.141f*q,-.088f*b,.116f+.221f*split,.167f+.263f*snow,.053f,.261f*snow),
                    AspectBranch.Briar=>new BladeProfile(.092f*b,.138f*b,.279f*t,.101f+.129f*beam,.076f+.429f*beam,.043f,.077f*w),
                    AspectBranch.Tempest=>new BladeProfile(-.063f*b,.189f*b,.135f*q,.137f+.197f*split,.148f+.249f*split,.109f,.13f*curl),
                    AspectBranch.Lightning=>new BladeProfile(.247f*t,.103f*t+.079f*step,.124f*step,.093f+.087f*tooth,.083f+.317f*wave,.042f,.054f*step),
                    AspectBranch.Aurora=>new BladeProfile(.259f*q,.116f*q+.116f*curl,.237f*q,.129f,.179f+.382f*fan,.034f,.189f*w),
                    AspectBranch.Eclipse=>new BladeProfile(.27f*b-.141f*q,.179f*q,.298f*q,.09f,.089f+.218f*beam,.048f,.146f*beam),
                    AspectBranch.Daybreak=>new BladeProfile(.186f*t,.213f*t,-.218f*q,.166f+.231f*beam,.131f+.469f*beam,.043f,.189f*tooth),
                    _=>new BladeProfile(.204f*t,.124f*b,.447f*q,.067f+.112f*b,.039f+.379f*Reed((t-.587f)*6),.032f,-.12f*b)
                };
                return new BladeProfile(baseShape,next,a.At(t));
            }
        }
    }
}
