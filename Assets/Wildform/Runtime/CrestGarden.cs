using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        sealed partial class CrestCanvas
        {
            float Flowering=>Path==AspectBranch.Orchard?P:0;
            float Wood=>Path==AspectBranch.Briar?P:0;
            Color Stem=>Mix(Hex(0x476e25),Hex(0x662738),Wood);
            Color Gold=>Hex(0xffaf18);

            // A leaflet unfurls along its parent, then folds across its
            // midrib. Retain small, dark sepals at the base of newer paths.
            void Frond(Vector3 a,Vector3 elbow,Vector3 tip,float width,float growth,float turn,float sun)
            {
                if(growth<=0)return;
                var leaf=Mix(Hex(0x006442),Hex(0xabe52e),sun);
                var half=Vector3.Lerp(a,elbow,growth);
                var end=Vector3.Lerp(a,tip,growth);
                var curl=(end-half)*.26f+V(.026f*Sin(turn),.047f*growth,0);
                Sweep(a,half,end-curl,end,width*growth,.033f*growth,Cut.Leaf,
                    .03f,turn,.63f,leaf);
            }

            void Garden()
            {
                // Each crest carries foliage on a different scaffold:
                // an unrolling fern, a pitcher and its runner, two fans.
                float leaf=K*(1-.66f*Flowering-.85f*Wood);
                // The first pair of bracts breaks through the margin.
                // It stays cupped against the new stem as taller leaves open.
                for(int j=0;j<2;j++)
                {
                    var bud=At((Twin?.32f:.49f)+.23f*j,Chamber?-.94f:.94f);
                    float s=Chamber?-1:1;
                    float spread=Ease(.02f+j*.18f,.55f+j*.17f,K)*(1-.63f*P);
                    var fold=V(Twin?.06f:.041f*(1-2*j),Spur?.19f:.24f,s*(.145f-.084f*j));
                    Frond(bud,bud+fold*.58f+YZ(.01f,-.08f*s),bud+fold,.05f,spread,.34f*s,.46f+.31f*j);
                }
                if(Blade)
                {
                    var bud=At(.16f);
                    // A crozier grows continuously into its inturned end.
                    Vector3 Fern(float t)
                    {
                        float u=t*Lerp(.46f,1,K);
                        if(u<=.59f)return Curve(bud,YZ(.49f,-.09f),YZ(.91f,.23f),YZ(.91f,.58f),u/.59f);
                        float f=(u-.59f)/.41f;
                        float r=.227f*(1-.85f*f);
                        return YZ(.683f+r*Cos(7.5f*f),.58f+r*Sin(7.5f*f));
                    }
                    Vector3 Shoot(float t)=>Vector3.Lerp(bud,Fern(t),leaf);
                    Sweep(Shoot,.038f*leaf,.032f*leaf,Cut.Reed,.14f,pigment:Stem,samples:78);
                    for(int i=0;i<6;i++)
                    {
                        float u=i*.182f;
                        var p=Shoot(.112f+.438f*u);
                        float open=Ease(.09f+.51f*u,.57f+.43f*u,K)*(1-.64f*Flowering-.94f*Wood);
                        float size=(1-.52f*u)*open;
                        Frond(p,p+V(.034f,.19f,-.27f),p+V(.039f,.43f,-.32f+.47f*u),
                            .074f,size,.52f,.34f+.64f*u);
                        Frond(p,p+V(-.03f,.14f,.22f),p+V(-.016f,.26f-.42f*u,.47f),
                            .067f,size,-.39f,.18f+.68f*u);
                    }
                }
                else if(Chamber)
                {
                    var neck=At(.16f);
                    // A folded hood with a rolled lip over the forward wall.
                    for(int j=-2;j<=2;j++)
                    {
                        float x=j*.113f;
                        float u=Abs(j)*.5f;
                        float opening=Ease(.18f*u,.72f+.28f*u,K);
                        Frond(neck,V(x*.48f,.81f,.37f),V(x,.98f-.41f*u,-.38f-.12f*u),
                            .208f-.056f*u,opening*(1-.56f*Flowering-.88f*Wood),j*.38f,.67f-.26f*u);
                    }
                    var lip=At(.21f);
                    Frond(lip,YZ(.43f,-.47f),YZ(.7f,-.6f),.127f,leaf,.57f,.75f);
                    Frond(lip,V(.143f,.26f,.22f),V(.22f,.48f,.39f),.123f,leaf,-.69f,.33f);
                    Sweep(lip,lip+YZ(.32f,-.28f)*leaf,lip+YZ(.48f,-.41f)*leaf,
                        lip+YZ(.52f,-.32f)*leaf,.047f*leaf,.044f*leaf,Cut.Petal,.05f,pigment:Hex(0xefe343));
                }
                else if(Spur)
                {
                    var p=At(0);
                    Vector3 Runner(float u)=>Curve(p,YZ(.43f,.26f),YZ(-.18f,.89f),YZ(.49f,1.02f),u*leaf);
                    Sweep(Runner,.037f*leaf,.038f*leaf,Cut.Reed,pigment:Stem);
                    for(int i=0;i<5;i++)
                    {
                        int flip=1-2*(i%2);
                        var a=Runner(.16f+i*.183f);
                        Frond(a,a+V(.04f*flip,.22f*flip,.19f),a+V(.1f*flip,.27f*flip,.34f),
                            .107f,leaf*Ease(.03f*i,.54f+.108f*i,K),flip*.65f,.18f+.13f*i);
                    }
                }
                else
                {
                    for(int j=0;j<7;j++)
                    {
                        float u=j/6f;
                        var a=At(.21f+.48f*u,-.47f);
                        float spread=Ease(.41f*Abs(2*u-1),.6f+.4f*u,K);
                        float height=.39f+.57f*Sin(2.69f*u);
                        float fold=spread*(1-.64f*Flowering-.87f*Wood);
                        Frond(a,V(.2f,.45f+.29f*u,-.13f+.62f*u),
                            V(.122f+.24f*Sin(PI*u),height,-.31f+1.37f*u),
                            .116f,fold,.59f-.96f*u,.61f-.39f*u+.10f*(j%2));
                    }
                }

                if(Flowering>0)Orchard();
                if(Wood>0)Bramble();
            }

            void Orchard()
            {
                float age=Flowering;
                var blush=Hex(0xffc2a5);
                var coral=Hex(0xf05b73);
                var wine=Hex(0xa21955);
                // Staggering the opening leaves buds on the lower tiers.
                void Petal(Vector3 p,Vector3 elbow,Vector3 tip,float radius,float open,float twist,Color color)
                {
                    var end=Vector3.Lerp(p,tip,open);
                    var bend=Vector3.Lerp(p,elbow,open);
                    Sweep(p,bend,Vector3.Lerp(bend,end,.54f),end,radius*open,.042f*open,
                        Cut.Petal,.06f,twist,.63f,color);
                }

                if(Blade || Spur)
                {
                    // Pendulous racemes. The longest bells open nearest
                    // the thick end of the arch, just below their calyx.
                    var foot=At(Blade?.14f:.04f);
                    Vector3 Arch(float t)
                    {
                        var p=Blade?Curve(foot,YZ(1.11f,-.02f),YZ(1.21f,.82f),YZ(.77f,1.02f),t):
                            Curve(foot,YZ(.49f,.29f),YZ(.67f,.92f),YZ(.34f,1.14f),t);
                        return Vector3.Lerp(foot,p,age);
                    }
                    Sweep(Arch,.044f*age,.039f*age,Cut.Reed,.04f,pigment:Stem);
                    int blooms=Blade?4:3;
                    for(int i=0;i<blooms;i++)
                    {
                        float q=i/(blooms-1f);
                        float open=Ease(.47f*q,.66f+.34f*q,age);
                        if(open==0)continue;
                        float size=(1-.34f*q)*(Spur?.68f:1);
                        var p=Arch(.51f+.454f*q);
                        var stem=V(.043f*Sin(i*3.86f),-(.14f+.084f*(i%2))*size,.061f)*open;
                        var baseBud=p+stem;
                        Sweep(p,p+stem*.46f,baseBud,baseBud,.025f*open,.024f*open,Cut.Reed,pigment:Stem);
                        for(int side=-1;side<=1;side++)
                        {
                            var delta=V((side==0?.09f:-.025f),side==0?-.33f:-.29f,.062f+side*.147f*open);
                            Petal(baseBud,baseBud+V(.018f,-.24f,.035f*side)*size,baseBud+delta*size,.093f*size,
                                open,.42f*side,side==0?coral:side==1?blush:wine);
                        }
                        var end=baseBud+YZ(-.386f,.05f)*open*size;
                        Sweep(baseBud,baseBud,end,end,.024f*open,.023f*open,Cut.Petal,.1f,pigment:Gold);
                        Frond(p,p+YZ(.11f,-.02f),p+YZ(.18f,.13f),.058f,open*size,.43f,.49f);
                    }
                    if(Blade)
                    {
                        Frond(foot,YZ(.48f,-.27f),YZ(.63f,-.34f),.123f,age,.4f,.49f);
                        Frond(foot,V(.16f,.34f,.15f),V(.15f,.32f,.48f),.11f,age,-.57f,.21f);
                    }
                }
                else if(Chamber)
                {
                    // Forward-facing orchid. A broad folded standard, a
                    // pair of wings and a drooping lip around its column.
                    var baseBud=At(.31f);
                    var p=Vector3.Lerp(baseBud,YZ(.55f,-.19f),age);
                    Sweep(baseBud,At(.53f),p,p,.09f*age,.064f*age,Cut.Reed,pigment:Stem);
                    Petal(p,YZ(1.22f,.11f),YZ(1.04f,-.42f),.239f,age,-.47f,coral);
                    Petal(p,YZ(.99f,-.45f),YZ(.87f,-.59f),.145f,Ease(.16f,.91f,age),.39f,blush);
                    for(int s=-1;s<=1;s+=2)
                    {
                        float open=Ease(.06f,.85f,age);
                        Petal(p,V(.48f*s,.88f,.27f),V(.45f*s,.63f,.28f),.182f,open,s*.61f,blush);
                        Petal(p,V(.34f*s,.28f,-.32f),V(.17f*s,.18f,-.54f),.135f,open,s*.91f,wine);
                        Petal(p,V(.22f*s,.49f,-.48f),V(.25f*s,.66f,-.68f),.094f,Ease(.34f,1,age),.7f*s,coral);
                    }
                    Petal(p,YZ(.46f,-.61f),YZ(.29f,-.69f),.09f,age,.16f,blush);
                    Petal(p,YZ(.63f,-.62f),YZ(.68f,-.52f),.072f,age,-.25f,Gold);
                    Petal(p,YZ(.53f,-.43f),YZ(.49f,-.61f),.103f,age,.39f,wine);
                }
                else
                {
                    // Two irises. Raised standards are held between low
                    // cascading falls, leaving a channel down the skull.
                    var p=At(.44f,-.45f);
                    for(int j=0;j<3;j++)
                    {
                        float open=Ease(.08f*j,.76f+.12f*j,age);
                        float z=-.16f+.38f*j;
                        Petal(p,V(.04f,.73f,.12f),V(.13f+.08f*j,1.16f-.29f*Abs(j-1),z),
                            .16f,open,.49f*(j-1),j==1?blush:coral);
                        Petal(p,V(.39f,.85f,z),V(.46f,.26f+.09f*j,z+.23f),.144f,open,-.72f,wine);
                        Petal(p,V(.42f,.78f,z),V(.45f,.51f,z+.11f),.046f,
                            Ease(.25f+.11f*j,.77f+.11f*j,age),-.49f,Gold);
                    }
                }
            }

            void Bramble()
            {
                var bark=Hex(0x6e3932);
                var thorn=Hex(0xc65036);
                float age=Wood;
                void Cane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius,int count,float sign,float size)
                {
                    if(size<.01f)return;
                    Vector3 Shaft(float t)=>Vector3.Lerp(a,Curve(a,b,c,d,t),size);
                    Sweep(Shaft,radius*size,radius*.79f*size,Cut.Quill,-.04f,pigment:bark);
                    // A sinuous strip of living cambium turns around the
                    // cane and disappears under the bark at the tip.
                    Vector3 Runner(float t)
                    {
                        float angle=12*t+3*sign;
                        return Shaft(t)+radius*size*Profile(Cut.Quill,t)*
                            V(.71f*Cos(angle),.75f*Sin(angle),.49f*Sin(angle));
                    }
                    Sweep(Runner,.26f*radius*size,.23f*radius*size,Cut.Reed,.17f,pigment:Hex(0xae5932),samples:36);
                    // Curl backwards from the outside of each elbow.
                    for(int i=0;i<count;i++)
                    {
                        float t=.18f+.64f*i/count;
                        float hook=Ease(.04f+.41f*t,.6f+.39f*t,age)*size;
                        var p=Shaft(t);
                        var axis=(Shaft(t+.05f)-Shaft(t-.05f)).normalized;
                        var side=V(0,axis.z,-axis.y)*sign;
                        float length=(.23f+.054f*Cos(2.1f*i))*hook;
                        var bend=side*length;
                        if(i==1 || i==count-1)
                            Frond(p,p+V(.06f,.14f,0)-.09f*side,p-axis*.21f-side*.19f+V(.049f,.09f,0),
                                .059f,hook,.79f*sign,.36f);
                        var claw=p+bend-axis*(length*.64f);
                        Sweep(p,p+bend*.78f,p+bend*1.19f,claw,.062f*hook,.052f*hook,
                            Cut.Hook,.17f,pigment:thorn);
                    }
                }

                if(Blade)
                {
                    var stem=At(.14f);
                    Cane(stem,YZ(.32f,-.53f),YZ(1.28f,-.11f),YZ(1.17f,.47f),.106f,5,1,age);
                    Cane(At(.21f),YZ(.39f,.51f),YZ(.77f,1.04f),YZ(1.04f,.64f),
                        .112f,5,-1,Ease(.19f,.89f,age));
                    Cane(At(.4f),V(.16f,.4f,.38f),V(.04f,.96f,.54f),YZ(.84f,.16f),
                        .085f,3,1,Ease(.35f,1,age));
                }
                else if(Chamber)
                {
                    var hinge=At(.43f);
                    Cane(hinge,YZ(.89f,.34f),YZ(1.19f,-.42f),YZ(.72f,-.62f),.158f,5,-1,age);
                    Cane(hinge,YZ(.11f,-.27f),YZ(.12f,-.61f),YZ(.54f,-.72f),.109f,4,1,age);
                    Cane(hinge,V(.14f,.57f,.02f),V(.13f,1.16f,-.07f),YZ(1.14f,.3f),
                        .074f,3,-1,Ease(.43f,1,age));
                }
                else if(Spur)
                {
                    Cane(At(.08f),YZ(.41f,.52f),YZ(-.23f,.92f),YZ(.47f,1.24f),.088f,6,1,age);
                    Cane(At(.13f),V(.11f,-.19f,.31f),V(.12f,.74f,.63f),YZ(.66f,.96f),.067f,4,1,Ease(.25f,1,age));
                }
                else
                {
                    var p=At(.34f,-.48f);
                    Cane(p,V(.48f,.68f,-.15f),V(.37f,.96f,.91f),V(.12f,1.19f,.64f),.081f,5,1,age);
                    Cane(At(.47f,-.26f),V(.15f,.63f,.62f),V(.55f,.45f,.97f),
                        V(.49f,.85f,1.13f),.069f,4,-1,Ease(.15f,.9f,age));
                    Cane(p,V(.08f,.26f,-.14f),V(.24f,.63f,-.26f),V(.31f,.82f,.09f),
                        .071f,3,1,Ease(.39f,1,age));
                }
            }
        }
    }
}
