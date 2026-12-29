using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        sealed partial class CrestCanvas
        {
            // Expose the first fold while there is still a full plate
            // beneath it. Later folds emerge from a progressively finer rib.
            static float Unfurl(float tier,float start)=>start==0?
                .19f+.81f*Ease(0,.82f,tier):Ease(start,1,tier);

            public void Moon()
            {
                // A raised edge separates into two curved lips. One turns
                // back through the other, leaving an opening between them.
                // The paths fold those lips down into a socket for the veil
                // or the hooked, grasping part of the crest.
                float fold=1-Ease(.05f,1,P)*(Spur?.55f:.60f);
                void Lip(float start,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius,float tone)
                {
                    float growth=Unfurl(K,start);
                    if(growth<=0)return;
                    float reach=growth*fold;
                    Vector3 Trace(float t)=>Vector3.Lerp(a,Curve(a,b,c,d,t),reach);
                    Sweep(Trace,radius*reach,.54f*radius*reach,Cut.Leaf,tone,.22f,.18f);
                    // The exposed rims of the largest plates roll over into
                    // silver rails, bracketing a narrow slit of open air.
                    float roll=Ease(.60f,1,K)*reach;
                    if(start>0 || roll<=0)return;
                    for(int s=Twin?1:-1;s<=1;s+=2)
                    {
                        Vector3 Rail(float t)=>Trace(t)+V(.098f*s,.029f,-.07f)*Sin(PI*t)*roll;
                        Sweep(Rail,.019f*roll,.012f*roll,Cut.Reed,.32f,0,.18f);
                    }
                }
                if(Blade)
                {
                    // The blade sweeps back, then folds toward the face.
                    Lip(0,At(.13f),YZ(.24f,.60f),YZ(.96f,1.06f),YZ(1.17f,.03f),.133f,-.04f);
                    Lip(.17f,At(.24f,-.63f),YZ(.36f,-.05f),YZ(.58f,.51f),YZ(.97f,-.10f),.092f,.09f);
                    Lip(.39f,At(.38f),YZ(.49f,.57f),YZ(.80f,.68f),YZ(1.03f,.25f),.045f,.23f);
                    Lip(.65f,At(.16f,.85f),YZ(.12f,.46f),YZ(.32f,.86f),YZ(.65f,.81f),.047f,.14f);
                }
                else if(Chamber)
                {
                    // Two vaults grow out from the throat of the chamber.
                    Lip(0,At(.14f),YZ(.45f,.31f),YZ(1.28f,.23f),YZ(.84f,-.64f),.159f,-.08f);
                    Lip(.16f,At(.13f,-.63f),YZ(.43f,-.04f),YZ(.48f,-.61f),YZ(.87f,-.57f),.103f,.06f);
                    Lip(.41f,At(.32f),YZ(.58f,.17f),YZ(.99f,.01f),YZ(.80f,-.40f),.049f,.15f);
                    Lip(.64f,At(.42f),YZ(.38f,-.32f),YZ(.47f,-.60f),YZ(.67f,-.66f),.043f,.24f);
                }
                else if(Spur)
                {
                    Lip(0,At(.02f),YZ(.33f,.35f),YZ(-.22f,.98f),YZ(.52f,1.06f),.081f,.02f);
                    Lip(.19f,At(.21f),YZ(.43f,.41f),YZ(.12f,.83f),YZ(.47f,.88f),.046f,.13f);
                    Lip(.56f,At(.06f),YZ(-.11f,.41f),YZ(-.12f,.73f),YZ(.10f,.88f),.029f,.24f);
                }
                else
                {
                    // A thin arch grows out of each nasal seam. The far
                    // end returns beneath the arch like a rolled shell.
                    Lip(0,At(.10f),V(.26f,1.29f,-.11f),V(.41f,1.52f,1.14f),V(.18f,.27f,.74f),.112f,-.02f);
                    Lip(.18f,At(.91f),V(.16f,.20f,.16f),V(.21f,.84f,.07f),V(.22f,.71f,.59f),.106f,.08f);
                    Lip(.37f,At(.76f),V(.19f,.18f,.98f),V(.33f,1.03f,.59f),V(.22f,.78f,.31f),.051f,.19f);
                    Lip(.62f,At(.19f),V(.21f,.51f,-.23f),V(.38f,.90f,-.15f),V(.38f,1.04f,.30f),.037f,.23f);
                }
                if(Path==AspectBranch.Aurora)UnfurlVeils();
                if(Path==AspectBranch.Eclipse)CloseHooks();
            }

            void UnfurlVeils()
            {
                // Separate folds grow from the old lips. A travelling bend
                // in both planes opens the curtain when viewed head-on.
                void Veil(float start,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float w,float phase)
                {
                    float age=Unfurl(P,start);
                    if(age<=0)return;
                    float ripple=Ease(.18f,.9f,P)*age;
                    Vector3 Train(float t)
                    {
                        float wave=t*10.9f+phase;
                        var gust=V(.071f*Sin(wave),.103f*Cos(wave),.022f*Sin(.67f*wave));
                        return Vector3.Lerp(a,Curve(a,b,c,d,t),age)+gust*(t*ripple);
                    }
                    var color=Mix(Hex(0x9891ed),Hex(0x8aeede),.5f+.48f*Sin(phase));
                    Sweep(Train,w*age,.33f*w*age,Cut.Silk,.02f,.89f*Sin(phase+.4f),.78f,color);
                    float fringe=age*Ease(.52f,1,P);
                    if(fringe<=0)return;
                    Vector3 Hem(float t)=>Train(t)+V(.037f,w*1.14f,.018f)*fringe*Sin(3.99f*t);
                    Sweep(Hem,.015f*fringe,.009f*fringe,Cut.Silk,.29f,.47f,.91f);
                }
                if(Blade)
                {
                    Veil(0,At(.15f),YZ(1.18f,-.25f),YZ(1.30f,.91f),YZ(.73f,1.32f),.149f,1);
                    Veil(.17f,At(.35f),V(.11f,.85f,.33f),V(.18f,.30f,.66f),V(.11f,.50f,1.26f),.100f,4);
                    Veil(.41f,At(.25f),V(-.15f,.14f,.49f),V(-.14f,.46f,.76f),V(-.04f,.10f,1.04f),.066f,2);
                    Veil(.62f,At(.14f),YZ(.97f,-.36f),YZ(1.38f,.63f),YZ(1.18f,.96f),.044f,5);
                }
                else if(Chamber)
                {
                    Veil(0,At(.12f),YZ(.55f,-.28f),YZ(1.01f,-.76f),YZ(1.03f,.31f),.18f,1);
                    Veil(.22f,At(.43f),YZ(.90f,.19f),YZ(1.07f,-.24f),YZ(.76f,.55f),.10f,5);
                    Veil(.47f,At(.23f),V(.07f,.32f,-.55f),V(.14f,.87f,-.59f),V(.09f,1.11f,-.51f),.058f,3);
                }
                else if(Spur)
                {
                    Veil(0,At(.03f),YZ(.31f,.50f),YZ(-.11f,.74f),YZ(.20f,1.25f),.103f,1);
                    Veil(.21f,At(.18f),V(-.14f,.79f,.39f),V(-.12f,.27f,.79f),V(-.10f,.63f,1.14f),.084f,3);
                    Veil(.5f,At(.05f),V(.10f,.52f,.26f),V(.12f,.04f,.92f),V(.14f,-.06f,1.04f),.059f,4);
                }
                else
                {
                    Veil(0,At(.10f),V(.36f,.75f,-.10f),V(.18f,.14f,.59f),V(.46f,1.09f,1.15f),.118f,1);
                    Veil(.19f,At(.36f),V(.13f,.49f,.42f),V(.40f,.20f,1.16f),V(.34f,.50f,1.31f),.081f,5);
                    Veil(.38f,At(.23f),V(.22f,.38f,.07f),V(.18f,1.25f,.37f),V(.12f,1.05f,.73f),.097f,2);
                    Veil(.69f,At(.67f),V(.38f,.23f,.54f),V(.44f,-.04f,.85f),V(.39f,.28f,1.19f),.055f,4);
                }
            }

            void CloseHooks()
            {
                // The growing outer claw curls first. Its inner fingers
                // reach into the gap on the last two Eclipse stages.
                void Hook(float start,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 e,float w)
                {
                    float age=Unfurl(P,start);
                    if(age<=0)return;
                    float grip=Ease(start+.08f,1,P);
                    Vector3 Finger(float t)
                    {
                        var knuckle=Vector3.Lerp(c,d,.36f);
                        var nail=Vector3.Lerp(d+(d-c)*.55f,e,grip);
                        var trace=t<.61f?Curve(a,b,c,knuckle,t/.61f):
                            Curve(knuckle,knuckle+(d-c)*.23f,d,nail,(t-.61f)/.39f);
                        return Vector3.Lerp(a,trace,age);
                    }
                    Sweep(Finger,w*age,.59f*w*age,Cut.Hook,-.085f,.32f,.34f+.67f*start);
                    if(start>.41f)return;
                    Vector3 Ridge(float t)=>Finger(t)+V(.54f*w,.012f,0)*age*Sin(PI*t);
                    Sweep(Ridge,.014f*age,.012f*age,Cut.Hook,.34f,0,.34f+.67f*start);
                }
                if(Blade)
                {
                    Hook(0,At(.12f),YZ(.30f,.98f),YZ(1.22f,.66f),YZ(.91f,-.51f),YZ(.63f,-.12f),.164f);
                    Hook(.17f,At(.26f),YZ(.20f,.08f),YZ(.66f,.22f),YZ(.55f,-.32f),YZ(.30f,-.14f),.066f);
                    Hook(.39f,At(.52f),YZ(.13f,.72f),YZ(.36f,1.01f),YZ(.73f,1.01f),YZ(.70f,.69f),.072f);
                    Hook(.61f,At(.31f),V(.11f,.27f,.59f),V(.16f,1.07f,.40f),V(.19f,.86f,-.06f),V(.13f,.54f,.10f),.043f);
                }
                else if(Chamber)
                {
                    Hook(0,At(.16f),YZ(.43f,-.78f),YZ(.98f,-.44f),YZ(.98f,.46f),YZ(.59f,.20f),.18f);
                    Hook(.17f,At(.29f),YZ(.55f,-.23f),YZ(.68f,-.09f),YZ(.78f,.18f),YZ(.42f,.05f),.075f);
                    Hook(.51f,At(.13f),YZ(.41f,-.64f),YZ(.16f,-.59f),YZ(.59f,-.71f),YZ(.49f,-.40f),.069f);
                }
                else if(Spur)
                {
                    Hook(0,At(.04f),YZ(.01f,.46f),YZ(-.04f,1.05f),YZ(.72f,.84f),YZ(.51f,.42f),.107f);
                    Hook(.25f,At(.15f),YZ(.20f,.25f),YZ(.12f,.72f),YZ(.55f,.60f),YZ(.31f,.34f),.068f);
                    Hook(.56f,At(.12f),YZ(-.14f,.56f),YZ(-.07f,.85f),YZ(.15f,1.07f),YZ(.42f,.99f),.043f);
                }
                else
                {
                    Hook(0,At(.78f),V(.41f,.17f,1.06f),V(.36f,1.22f,.76f),V(.03f,1.16f,.05f),V(.07f,.66f,.15f),.123f);
                    Hook(.21f,At(.13f),V(.22f,.24f,-.33f),V(.37f,.66f,-.09f),V(.35f,.53f,.19f),V(.28f,.26f,.11f),.076f);
                    Hook(.37f,At(.35f),V(.19f,.30f,.33f),V(.21f,.49f,1.05f),V(.14f,.78f,.73f),V(.07f,.57f,.52f),.066f);
                    Hook(.65f,At(.24f),V(.27f,.40f,.18f),V(.41f,.37f,.60f),V(.49f,.07f,.74f),V(.53f,.03f,.57f),.047f);
                }
            }
        }
    }
}
