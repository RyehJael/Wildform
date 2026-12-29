using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        sealed partial class CrestCanvas
        {
            // Each flame starts along a seam. As the plate burns away the
            // tongue behind it separates, leaving a sliver of air between.
            public void Fire()
            {
                bool plume=Path==AspectBranch.Phoenix;
                float heat=K*(1-P*(plume?.69f:1));
                void Lick(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float r,float bud)
                {
                    float growth=heat*Ease(bud,bud+.28f,K);
                    if(growth<.01f)return;
                    // The first lick peels off the exposed lip, clear of
                    // the solid plate. It straightens as that edge recedes.
                    if(bud==0)
                    {
                        var outward=Blade?YZ(.16f,-.41f):Chamber?YZ(.37f,-.28f):
                            Spur?YZ(.36f,.065f):V(.13f,.29f,-.31f);
                        var bend=outward*(1-Ease(.36f,.77f,K));
                        b+=bend; c+=.54f*bend; d+=bend;
                    }
                    Vector3 Flame(float t)=>Vector3.Lerp(a,Curve(a,b,c,d,t),growth);
                    Sweep(Flame,r*growth,.55f*r*growth,Cut.Flame,.015f,.36f-.86f*bud,.77f);
                    // The thin, hotter fold curls away from the leading edge.
                    float peel=Ease(bud+.28f,bud+.62f,K)*growth*Ease(.57f,.18f,P);
                    if(peel<=0)return;
                    var flick=Spur?YZ(.21f,.12f):V(.05f,.23f,-.19f);
                    Vector3 Wick(float t)=>Flame(.23f+.54f*t)+peel*t*(
                        flick+V(.08f*Sin(PI*t),.07f*Sin(7*t),.11f*Sin(5*t+bud)));
                    Sweep(Wick,r*.42f*peel,r*.23f*peel,Cut.Flame,.26f,.24f,.94f);
                }
                if(Blade)
                {
                    // A high twisted flame arches back on itself. The low
                    // returning tongue passes under the hook of the sabre.
                    Lick(At(.74f,-.7f),YZ(.9f,.04f),YZ(.72f,.64f),YZ(1.25f,.54f),.107f,0);
                    Lick(At(.23f),YZ(.35f,-.37f),YZ(.87f,.39f),YZ(1.07f,.15f),.148f,.11f);
                    Lick(At(.36f,.56f),YZ(.54f,.75f),YZ(.37f,.59f),YZ(.83f,.97f),.106f,.28f);
                    Lick(At(.5f,-.54f),YZ(.43f,-.07f),YZ(.52f,-.29f),YZ(.74f,-.17f),.054f,.48f);
                    Lick(At(.72f,.41f),YZ(.63f,.65f),YZ(.78f,.48f),YZ(.94f,.79f),.073f,.66f);
                }
                else if(Chamber)
                {
                    // A broad, forward-rolling breaker with a sheltered
                    // tongue inside the curl.
                    Lick(At(.76f,-.7f),YZ(.85f,-.05f),YZ(1.06f,-.53f),YZ(.75f,-.61f),.119f,0);
                    Lick(At(.29f),YZ(.48f,.43f),YZ(.99f,.09f),YZ(1.09f,-.31f),.141f,.11f);
                    Lick(At(.28f,-.79f),YZ(.38f,-.41f),YZ(.62f,-.14f),YZ(.68f,-.48f),.097f,.31f);
                    Lick(At(.52f,.59f),YZ(.42f,.33f),YZ(.62f,.12f),YZ(.78f,.32f),.065f,.53f);
                    Lick(At(.42f,-.64f),YZ(.19f,-.21f),YZ(.36f,-.42f),YZ(.49f,-.31f),.052f,.69f);
                }
                else if(Spur)
                {
                    Lick(At(.68f,.84f),YZ(.51f,.69f),YZ(.08f,.94f),YZ(.42f,1.23f),.094f,0);
                    Lick(At(.18f),YZ(-.2f,.43f),YZ(.21f,.63f),YZ(.03f,.92f),.085f,.22f);
                    Lick(At(.46f,.8f),YZ(.42f,.42f),YZ(.24f,.75f),YZ(.56f,.79f),.065f,.53f);
                }
                else
                {
                    // Short flames at the bridge, taller at the temples.
                    // Only the outer fold rolls sideways into the wind.
                    Lick(At(.51f,1),V(.33f,.72f,.61f),V(.07f,.9f,.19f),V(.39f,1.18f,.61f),.13f,0);
                    Lick(At(.21f,.37f),V(.04f,.46f,-.29f),V(.23f,.43f,.17f),V(.18f,.82f,-.06f),.1f,.12f);
                    Lick(At(.74f,.6f),V(.38f,.46f,.84f),V(.23f,.66f,.38f),V(.54f,.88f,.96f),.108f,.33f);
                    Lick(At(.45f,.48f),V(.46f,.33f,.13f),V(.26f,.47f,.37f),V(.53f,.76f,.19f),.072f,.55f);
                    Lick(At(.83f,.51f),V(.34f,.08f,.65f),V(.22f,.4f,.91f),V(.44f,.34f,1.04f),.064f,.67f);
                }
                if(P<=0)return;
                if(plume)SolarPinions();
                else Vent();
            }

            // Broad overlapping pinions open first. Curled quills emerge
            // from their shafts and a second row folds over the sockets.
            void SolarPinions()
            {
                int count=Blade?6:Spur?3:5;
                for(int i=0;i<count;i++)
                {
                    float s=i/(count-1f),arc=Sin(PI*s);
                    float unfold=Ease(.51f*s,.51f*s+.49f,P);
                    if(unfold<=0)continue;
                    Vector3 a,b,c,d;
                    if(Blade)
                    {
                        // A swept flight feather splits lengthwise, from
                        // long, trailing primaries down to small coverts.
                        a=At(.87f-.67f*s,.23f);
                        b=YZ(.55f-.31f*s,.1f+.53f*arc);
                        c=YZ(.94f-.64f*s,.73f+.25f*arc);
                        d=YZ(1.17f-.86f*s,.97f+.27f*arc-.21f*s);
                    }
                    else if(Chamber)
                    {
                        // The forelock folds forwards over the bridge.
                        a=At(.78f-.62f*s,-.44f);
                        b=YZ(.57f-.4f*s,-.27f-.08f*arc);
                        c=YZ(.76f-.54f*s,-.72f+.28f*s);
                        d=YZ(1.13f-.79f*s,-.4f-.25f*arc-.09f*s);
                    }
                    else if(Spur)
                    {
                        // The prong peels up into a long lyre edge.
                        a=At(.42f-.28f*s,.29f);
                        b=YZ(.52f-.48f*s,.26f);
                        c=YZ(.84f-.87f*s,.91f-.27f*s);
                        d=YZ(.14f-.24f*s,1.19f-.34f*s);
                    }
                    else
                    {
                        // The temple vanes roll outwards like opening wings.
                        a=At(.22f+.5f*s,.37f);
                        b=V(.19f,.55f-.36f*s,-.14f+.8f*s);
                        c=V(.48f,.86f-.73f*s,.03f+.93f*s);
                        d=V(.52f+.1f*arc,.97f-.53f*s+.13f*arc,.25f+.9f*s);
                    }
                    float size=(Spur?.082f:.1f)*unfold*(1-.32f*s);
                    Vector3 Shaft(float t)=>Vector3.Lerp(a,Curve(a,b,c,d,t),unfold)+
                        V(unfold*(.11f*s+.032f)*Sin(PI*t),0,0);
                    Sweep(Shaft,size,.34f*size,Cut.Leaf,-.065f,.28f-.6f*s,.47f);
                    float split=Ease(.23f+.26f*s,.77f+.23f*s,P);
                    if(split<=0)continue;
                    // The outer primaries carry two extended gilded filaments.
                    var tail=Spur?V(.055f,-.15f,.07f):V(.06f,.15f,Chamber?-.1f:.12f);
                    Vector3 Tip(float t)=>Shaft(.38f+.62f*t)+t*split*(
                        (i<2?.84f:.37f)*tail+V(.037f,.051f*Sin(Tau*t),.055f*Sin(PI*t)));
                    Sweep(Tip,.32f*size*split,.17f*size*split,Cut.Quill,.27f,.41f,.71f);
                    float r=.82f*size*split;
                    Vector3 Covert(float t)=>Shaft(.57f*t)+t*split*V(.085f,.075f,Chamber?-.06f:.08f);
                    Sweep(Covert,r,.47f*r,Cut.Quill,.03f,.38f,.32f,Hex(0xd3164c));
                }
            }

            // A lava seam heaves the bone apart. Banks of cooled crust
            // overlap at the foot but break into separate shelves above it.
            void Vent()
            {
                var basalt=Hex(0x452637);
                var hot=Hex(0xff5104);
                var whiteHot=Hex(0xffc635);
                if(Spur)
                {
                    // Magma runs down the underside of the old spur,
                    // with a lip that turns over into hanging drops.
                    var a=At(.18f);
                    Vector3 Flow(float t)=>Vector3.Lerp(a,Curve(a,YZ(.36f,.28f),
                        YZ(.18f,.71f),YZ(-.05f,.93f),t),P);
                    Sweep(Flow,.137f*P,.096f*P,Cut.Chisel,-.04f,pigment:basalt);
                    Vector3 River(float t)=>Flow(.14f+.77f*t)+P*YZ(-.048f+.021f*Sin(9*t),0);
                    Sweep(River,.046f*P,.142f*P,Cut.Reed,.16f,pigment:hot);
                    for(int j=0;j<3;j++)
                    {
                        float grow=Ease(.16f+.23f*j,.54f+.23f*j,P);
                        if(grow<=0)continue;
                        float s=.66f-.16f*j;
                        Vector3 Drip(float t)=>Flow(s+.21f*t*grow)+
                            grow*V(.048f*Sin(2.47f*t),-.062f-(.134f+.025f*j)*t*t,.02f*t);
                        Sweep(Drip,.047f*grow,.046f*grow,Cut.Petal,.12f,0,.21f,hot);
                        Sweep(Drip,.021f*grow,.056f*grow,Cut.Petal,.23f,0,.21f,whiteHot);
                    }
                    return;
                }
                int banks=Twin?5:4;
                for(int j=0;j<banks;j++)
                {
                    float s=j/(banks-1f);
                    float k=Ease(.56f*s,.44f+.56f*s,P);
                    if(k<=0)continue;
                    Vector3 a,b,d;
                    if(Blade)
                    {
                        // Sliding plates shear backwards along a sloping
                        // fault, leaving an overhang below the upper stratum.
                        a=At(.8f-.6f*s);
                        b=YZ(.85f-.61f*s,.15f+.23f*s);
                        d=YZ(.99f-.76f*s,.59f+.51f*Sin(PI*s)-.06f*s);
                    }
                    else if(Chamber)
                    {
                        // A deep cleft divides the high front wall from
                        // the rear shoulder of the resonating chamber.
                        a=At(.36f,-.74f+1.49f*s);
                        b=YZ(.4f+.09f*s,-.31f+.52f*s);
                        d=YZ(.98f-.38f*Sin(PI*s)-.09f*s,-.58f+.88f*s);
                    }
                    else
                    {
                        // The two nasal rails lift into uneven banks with
                        // lava running between the outcrops, like a rift.
                        a=At(.22f+.62f*s,.17f);
                        b=V(.17f,.31f,-.05f+.69f*s);
                        d=V(.26f+.037f*j,.53f+.28f*Sin(PI*s)+.094f*Cos(PI*j),-.22f+1.21f*s);
                    }
                    float r=(Twin?.127f:.153f)*k;
                    Vector3 Rock(float t)=>Vector3.Lerp(a,Curve(a,b,b,d,t),k);
                    Sweep(Rock,r,.77f*r,Cut.Chisel,-.12f,.16f*Cos(5*j),0,basalt);
                    // A blunt transverse cap breaks the smooth taper.
                    var axis=Blade?YZ(.091f,-.046f):YZ(.012f,.101f);
                    var brow=Rock(.83f);
                    var right=brow+k*axis;
                    var left=brow-k*axis;
                    Sweep(left,brow,brow,right,.69f*r,.76f*r,Cut.Chisel,-.16f,pigment:basalt);
                    float melt=Ease(.12f+.41f*s,.59f+.41f*s,P);
                    if(melt<=0)continue;
                    // Expose the molten interior on both faces. The upper
                    // fissure spreads across the underside of the basalt
                    // cap before flowing through a jagged neck to the foot.
                    var sill=Rock(.74f);
                    Sweep(sill-k*axis,sill,sill,sill+k*axis,
                        .043f*melt,1.02f*r,Cut.Chisel,.12f,pigment:hot);
                    Vector3 Vein(float t)=>Rock(.83f-.73f*t)+k*YZ(
                        .025f*Sin(10*t+3*j),.056f*(Abs(Sin(9*t+1.37f*j))-.54f));
                    Sweep(Vein,.042f*melt,1.15f*r*melt,Cut.Reed,.12f,pigment:hot);
                    if(P>.8f && (!Twin || j>0 && j<banks-1))
                        Sweep(Vein,.017f*melt,1.21f*r*melt,Cut.Reed,.20f,pigment:whiteHot);
                }
            }

            // The gilded margins draw away from the midrib to make open
            // lancets. Daybreak fills the arch. Starfall pulls it into silk.
            public void Sun()
            {
                var upper=At(Twin?.32f:.24f,Twin?.81f:-.51f);
                var lower=At(Twin?.79f:.32f,Twin?.61f:.56f);
                // tip, two high handles and two low handles
                Vector3 tip,b,c,e,f;
                if(Blade)
                {
                    tip=YZ(.95f,1.12f);
                    b=YZ(.85f,-.37f); c=YZ(1.09f,.32f);
                    e=YZ(.43f,.38f); f=YZ(.13f,.87f);
                }
                else if(Chamber)
                {
                    tip=YZ(1.02f,-.51f);
                    b=YZ(.38f,-.81f); c=YZ(.63f,-.33f);
                    e=YZ(.24f,.33f); f=YZ(.94f,.45f);
                }
                else if(Spur)
                {
                    tip=YZ(.33f,1.02f);
                    b=YZ(.36f,.41f); c=YZ(.53f,.47f);
                    e=YZ(-.08f,.34f); f=YZ(-.12f,.58f);
                }
                else
                {
                    tip=V(.24f,.8f,.81f);
                    b=V(.13f,.74f,-.26f); c=V(.32f,1.16f,.36f);
                    e=V(.34f,.1f,.82f); f=V(.46f,.55f,1.04f);
                }
                bool dawn=Path==AspectBranch.Daybreak;
                float keep=1-P*(dawn?.43f:.78f);
                float stretch=Ease(.09f,.86f,K)*keep;
                var peak=Vector3.Lerp(At(1),tip,stretch);
                var start=At(.86f,Twin?.85f:-.23f);
                var end=Vector3.Lerp(start,peak+(tip-c).normalized*(.18f*stretch),K);
                Sweep(start,Vector3.Lerp(start,peak,.49f),peak,end,.062f*K*keep,.045f*K*keep,Cut.Quill,.16f);
                void Arch(Vector3 a,Vector3 u,Vector3 v,float age,bool leading)
                {
                    if(age<=0)return;
                    float radius=(Spur?.054f:.078f)*age*keep;
                    float bow=keep*age;
                    // First lift a strip of the existing rim, still joined
                    // at both ends. When the core retracts the whole strip
                    // rises into a free arch and carries the point with it.
                    float release=Ease(.39f,.76f,K);
                    Vector3 Rib(float t)
                    {
                        var arch=Vector3.Lerp(a,Curve(a,Vector3.Lerp(a,u,bow),
                            Vector3.Lerp(peak,v,bow),peak,t),age);
                        if(release>=1 || !leading)return arch;
                        float station=Lerp(Twin?.32f:.24f,.59f+.37f*age,t);
                        float edge=Lerp(Twin?.81f:-.51f,Twin || Spur?.98f:-.98f,Ease(0,.25f,t));
                        var lift=Blade?YZ(.23f,-.19f):Chamber?YZ(.11f,-.32f):YZ(.31f,.03f);
                        var lip=At(station,edge)+lift*((.36f+.64f*age)*Sin(PI*t));
                        return Vector3.Lerp(lip,arch,release);
                    }
                    Sweep(Rib,radius,.61f*radius,Cut.Leaf,-.06f,.16f,.22f);
                    float inlay=Ease(.31f,.98f,age);
                    if(inlay<=0)return;
                    Vector3 Chase(float t)=>Rib(t)+Sin(PI*t)*inlay*
                        (V(.05f,0,0)+.34f*bow*(Vector3.Lerp(a,peak,t)-Rib(t)));
                    Sweep(Chase,.37f*radius*inlay,.23f*radius*inlay,Cut.Reed,.24f);
                }
                Arch(upper,b,c,Ease(.08f,.79f,K),true);
                Arch(lower,e,f,Ease(.24f,.9f,K),false);
                // A final tine glances off the inner spine, crossing the
                // openwork on the short diagonal before joining the point.
                float rib=Ease(.49f,1,K);
                if(rib>0)
                {
                    var fork=Vector3.Lerp(start,peak,rib);
                    Sweep(start,Vector3.Lerp(start,c,.49f*rib),fork,fork+(tip-f).normalized*.16f*rib*keep,
                        .036f*rib*keep,.025f*rib*keep,Cut.Hook,.12f,.28f,.37f);
                }
                if(P<=0)return;
                if(dawn)DawnFold();
                else AmberWake();
            }

            void DawnFold()
            {
                int count=Spur?4:Twin?6:7;
                for(int j=0;j<count;j++)
                {
                    // Open from the middle out. The rose folds show first,
                    // then narrower golden seams separate and overtake them.
                    float s=j/(count-1f),rise=Sin(PI*s);
                    float unfurl=Ease(.54f*Abs(2*s-1),1-.37f*rise,P);
                    if(unfurl<=0)continue;
                    Vector3 a,b,c,d;
                    if(Blade)
                    {
                        a=At(.19f+.23f*s);
                        b=YZ(.41f,-.14f+.89f*s);
                        c=YZ(.65f+.35f*rise,-.39f+1.33f*s);
                        d=YZ(1.08f-.57f*s+.33f*rise,-.08f+1.27f*s);
                    }
                    else if(Chamber)
                    {
                        a=At(.29f,-.75f+1.51f*s);
                        b=YZ(.41f,-.44f+.72f*s);
                        c=YZ(.58f+.39f*rise,-.66f+.96f*s);
                        d=YZ(.64f+.48f*rise,-.64f+.95f*s);
                    }
                    else if(Spur)
                    {
                        a=At(.24f,.65f);
                        b=YZ(.39f-.47f*s,.32f);
                        c=YZ(.35f-.47f*s,.51f+.27f*s);
                        d=YZ(.48f-.52f*s,.56f+.38f*rise);
                    }
                    else
                    {
                        a=At(.14f+.62f*s,.29f);
                        b=V(.31f,.44f,-.12f+.77f*s);
                        c=V(.57f,.77f,-.21f+1.07f*s);
                        d=V(.41f+.16f*rise,.82f+.26f*rise,-.08f+1.09f*s);
                    }
                    var start=Vector3.Lerp(At(.68f),a,unfurl);
                    float r=(Spur?.092f:.137f)*unfurl;
                    Vector3 Fold(float t)=>Vector3.Lerp(start,Curve(start,b,c,d,t),unfurl)+
                        V(.035f*Cos(PI*j)*unfurl*t,0,0);
                    Sweep(Fold,r,.41f*r,Cut.Petal,-.15f,.43f*(s-.5f),.24f,Hex(0xe54253));
                    float beam=Ease(.14f,.91f,unfurl);
                    if(beam<=0)continue;
                    var axis=(d-a).normalized*(.09f+.078f*rise);
                    Vector3 Beam(float t)=>Fold(t)+beam*(axis*t*t*t+V(.072f*Sin(PI*t),0,0));
                    Sweep(Beam,.39f*r*beam,.26f*r*beam,Cut.Quill,.25f,.21f,.39f);
                }
            }

            // One burnished head leads each wake. Long copper ribbons part
            // on the turn, throwing finer streaks from the exposed underside.
            void AmberWake()
            {
                Vector3 a,b,c,d;
                if(Blade)
                {
                    a=At(.13f); b=YZ(.88f,-.19f);
                    c=YZ(.74f,.57f); d=YZ(.43f,1.28f);
                }
                else if(Chamber)
                {
                    a=At(.25f); b=YZ(.79f,-.78f);
                    c=YZ(1.05f,-.23f); d=YZ(.65f,.54f);
                }
                else if(Spur)
                {
                    a=At(.21f); b=YZ(.48f,.27f);
                    c=YZ(.12f,.95f); d=YZ(.14f,1.21f);
                }
                else
                {
                    a=At(.19f,.78f); b=V(.07f,.71f,.01f);
                    c=V(.44f,.78f,.81f); d=V(.31f,.39f,1.23f);
                }
                float head=Ease(0,.61f,P);
                float r=(Spur?.081f:Chamber?.165f:.137f)*head;
                Vector3 Head(float t)=>Vector3.Lerp(a,Curve(a,b,c,d,.74f*t),head);
                Sweep(Head,r,r*.59f,Cut.Leaf,.1f,.23f,.29f,Hex(0xbf5825));
                int count=Spur?3:4;
                for(int j=0;j<count;j++)
                {
                    float s=j/(count-1f);
                    float fall=Ease(.05f+.59f*s,.77f+.23f*s,P);
                    if(fall<=0)continue;
                    var root=Head(.69f-.42f*s);
                    float drop=Chamber?.46f:Spur?.23f:.35f;
                    var mid=V(.08f,.19f-(.37f+drop)*s,.08f*s);
                    var end=d+V(.11f*s,(.23f-drop*1.54f*s),-.34f*s);
                    Vector3 Trail(float t)=>Vector3.Lerp(root,Curve(root,c+mid,end+YZ(-.25f+.39f*s,-.34f),end,t),
                        fall)+fall*Sin(PI*t)*V(.09f,.053f*Sin(6*t+7*s),0);
                    float w=fall*(.085f-.036f*s);
                    Sweep(Trail,w,.47f*w,Cut.Silk,-.18f,.83f-s,.72f,Hex(0x481936));
                    Vector3 Gleam(float t)=>Trail(t)+fall*t*V(.03f,.08f*Sin(9*t+2*s),.089f*t);
                    Sweep(Gleam,.34f*w,.23f*w,Cut.Hook,.34f,.68f,.94f);
                }
            }
        }
    }
}
