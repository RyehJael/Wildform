using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Build the whole membrane in the coordinates of the butterfly's
        // forewing or hindwing. The two forms run round the rim in opposite
        // directions. The discal cell, nervures and their translucent scales
        // must all share the radial weights of the underlying lobe.
        void AspectLobe(Func<float,float,Vector3> wing,Func<float,float,Color> natural,
            Func<float,Skin> skin,int cells,float scale,bool rear,bool broad,int side)
        {
            var art=new WingArt(genes,Trait.MothWings);
            var path=art.Path;
            var family=art.Family;
            int step=art.Step;
            float k=art.Power;
            bool fork=path!=AspectBranch.None;
            float mature=fork?1:k;
            float narrow=LobeTaper;
            float frost=L(Branch.FrostWings);
            float eyes=L(Branch.EyedWings);
            float ribbon=rear?L(Branch.RibbonWings):0;
            float apex=Lerp(broad?(rear?.668f:.393f):(rear?.354f:.742f),.5f,narrow);
            float sign=broad?1:-1;
            var normal=Vector3.Lerp(broad?Vector3.up:Vector3.forward,Vector3.up,narrow).normalized;
            var ink=art.Ink;
            var tip=art.Tip;
            var light=art.Light;
            // This is a single two-sided sheet. The branches change the
            // planform, grain, colour and camber of that sheet, together
            // with the direction of its load-bearing veins. Keep the
            // original, fully-grown lobe as the starting shape.
            bool cut=path is AspectBranch.Glacier or AspectBranch.Lightning or AspectBranch.Caldera;
            bool glass=family==Aspect.Moon && (path!=AspectBranch.Eclipse || step<=2)
                || path==AspectBranch.Snowfall && step>=3;
            int slices=cells*(fork?12:10);
            float flex=scale*k*k*(path switch {
                AspectBranch.Eclipse=>.153f, AspectBranch.Aurora=>.146f, AspectBranch.Phoenix=>.104f,
                AspectBranch.Tempest=>.094f, AspectBranch.Starfall=>.067f, AspectBranch.Snowfall=>.053f,
                AspectBranch.Daybreak=>.04f, AspectBranch.Orchard=>.033f, _=>0
            });
            float creaseCount=Max(3,cells/2);
            float roll=sign*(rear?-.77f:1);
            float Peak(float n)=>Abs(2*Repeat(n,1)-1);
            float Round(float n)=>.5f+.5f*Cos(2*PI*n);
            float Bell(float x)=>Exp(-x*x);
            float Plait(float u,float t)=>u*creaseCount+roll*(.31f*Sin(t*PI)+.16f*t);

            // Bend the whole fan, including the cells by its hinge. Warp
            // only the interior of the domain to leave the two seams fixed.
            float Sweep(float u,float t)
            {
                float drag=path switch {
                    AspectBranch.Phoenix=>.061f*Sin(7*t)-.071f*t,
                    AspectBranch.Caldera=>.036f*(2*Peak(t*2.6f)-1),
                    AspectBranch.Glacier=>.033f-.093f*t,
                    AspectBranch.Snowfall=>.072f*Sin(PI*t),
                    AspectBranch.Orchard=>-.087f*Sin(PI*t),
                    AspectBranch.Briar=>.139f*t*t-.053f*Sin(1.39f*PI*t),
                    AspectBranch.Tempest=>.174f*Sin(PI*(t-.39f)),
                    AspectBranch.Lightning=>.065f*(Peak(t*3.6f)-.5f)-.053f*t,
                    AspectBranch.Aurora=>.09f*Sin(6.24f*t+1.4f*u),
                    AspectBranch.Eclipse=>.13f*Sin(6.62f*t-1.7f*u),
                    AspectBranch.Daybreak=>-.085f*Sin(PI*t),
                    AspectBranch.Starfall=>.109f*t*t,
                    _=>0
                };
                return Clamp01(u+sign*Sin(PI*u)*drag*art.At(t));
            }

            // The wing rim is continuous even at the deepest notches. The
            // high points of each pleat carry the pattern on both faces.
            void Shape(float u,float t,ref float profile,ref float crease)
            {
                float lane=u*cells;
                float pleat=u*creaseCount;
                float fold=Plait(u,t);
                float crown=Bell((u-apex)/.216f);
                float tip=Round(pleat);
                float barb=Peak(lane);
                float ridge=Peak(fold);
                float shape=profile, relief=crease;
                switch(path)
                {
                    case AspectBranch.Phoenix:
                        shape=.258f*crown+.255f*Pow(tip,1.9f)-.118f+.082f*Sin(PI*pleat);
                        relief=.185f*Sin(2*PI*fold-4*t)+.076f*Sin(11*t+17*u);
                        break;
                    case AspectBranch.Caldera:
                        shape=.127f*Min(1,2.1f*barb)+.101f*Peak(pleat*.6f)-.107f+.074f*crown;
                        relief=.235f*Min(.72f,Peak(pleat+.123f*Peak(t*3)))-.081f;
                        break;
                    case AspectBranch.Glacier:
                        shape=.337f*Peak(pleat)+.114f*barb+.21f*crown-.218f;
                        relief=.297f*(Peak(pleat+.071f*t)-.41f)+.061f*barb;
                        break;
                    case AspectBranch.Snowfall:
                        shape=.136f*Sin(PI*u)+.058f*tip-.048f*Round(lane);
                        relief=.067f*Cos(2*PI*fold)+.043f*Sin(17*t+8*u);
                        break;
                    case AspectBranch.Orchard:
                        shape=.172f*Sin(PI*u)+.163f*Pow(tip,.46f)-.104f+.014f*barb;
                        relief=.165f*Round(fold)+.076f*Sin(PI*t*3.2f)-.094f;
                        break;
                    case AspectBranch.Briar:
                        shape=.397f*barb*barb+.089f*Cos(2*PI*pleat)-.149f;
                        relief=.212f*(ridge-.46f)+.053f*Sin(17*t+12*u);
                        break;
                    case AspectBranch.Tempest:
                        shape=.258f*crown+.177f*Sin(PI*6*u)-.107f+.072f*Round(lane);
                        relief=.19f*Sin(9*u-11*t)+.085f*Cos(PI*fold);
                        break;
                    case AspectBranch.Lightning:
                        shape=.317f*barb+.152f*Peak(pleat*1.4f)+.089f*crown-.196f;
                        relief=.212f*(Peak(lane+.21f*Peak(t*4))-.41f);
                        break;
                    case AspectBranch.Aurora:
                        shape=.261f*crown+.177f*Cos(PI*6*u)+.041f*tip;
                        relief=.212f*Sin(PI*6*u+3*t)+.056f*Sin(PI*fold*2);
                        break;
                    case AspectBranch.Eclipse:
                        shape=.201f*crown+.438f*Pow(tip,1.33f)-.254f;
                        relief=.179f*Sin(PI*fold*2+2*t)+.088f*Sin(11*t-8*u);
                        break;
                    case AspectBranch.Daybreak:
                        shape=.195f*crown+.114f*tip+.061f*Sin(PI*pleat)-.032f;
                        relief=.117f*(ridge-.51f)+.083f*Sin(PI*u*4+3*t);
                        break;
                    case AspectBranch.Starfall:
                        shape=.362f*Pow(tip,1.67f)+.157f*crown-.13f+.078f*Sin(PI*pleat);
                        relief=.194f*Round(fold)-.083f;
                        break;
                }
                float grow=art.At(t);
                profile=Lerp(profile,shape,grow);
                crease=Lerp(crease,relief,grow);
            }

            // A swallowtail is a drawn-out section of the hindwing itself.
            // It starts as a wide band at midspan and narrows as it leaves
            // the fan, carrying both the membrane and veins with it.
            Vector3 TailFold(float u,float t)
            {
                float reach=Ease(.41f,1,t);
                float merge=family==Aspect.Moon?Ease(.13f,.83f,k):1;
                float width=Lerp(Lerp(.052f,.112f,merge),Lerp(.021f,.042f,merge),reach);
                float fan=Bell((u-apex)/width);
                float next=Bell((u-apex+sign*.103f)/width);
                float taper=fan+.67f*next;
                float depth=family==Aspect.Moon?1.06f:0;
                float curl=.18f*Sin(8*t+13*u);
                if(path==AspectBranch.Eclipse)
                {
                    curl+=k*.44f*Sin(4.51f*reach-10*u);
                    depth+=k*(.31f-.56f*Ease(.86f,1,t));
                }
                if(path==AspectBranch.Aurora)
                {
                    taper+=.59f*k*Bell((u-apex+sign*.218f)/width);
                    depth+=k*.51f;
                    curl+=k*.24f*Sin(6*t+8*u);
                }
                if(path==AspectBranch.Starfall)depth=.69f*k;
                float extra=depth+(ribbon>0?.65f*ribbon+(family==Aspect.Moon?0:.79f):0);
                if(merge<1)
                {
                    float pulse=Sin(6.4f*reach+7*u);
                    curl=Lerp(.137f+.13f*next+.191f*pulse,curl,merge);
                }
                return scale*taper*reach*extra*new Vector3(side*curl,.051f,1);
            }

            // An entire bay pulls back between two vein tips. The long
            // deformations sit at the apex, leaving room at both hinges.
            Vector3 Lamina(float u,float t)
            {
                var p=wing(fork?Sweep(u,t):u,t);
                float lane=u*cells;
                float rib=Abs(2*Repeat(lane,1)-1);
                float flute=Cos(2*PI*lane);
                float major=Cos(PI*lane);
                float sail=Sin(PI*u);
                float feather=Sin(PI*t)*sail;
                float lobe=(u-apex)/.174f;
                float crown=Exp(-lobe*lobe);
                float hook=Sin(3*PI*u);
                float profile=family switch {
                    Aspect.Fire=>.041f*flute+.081f*Sin(PI*lane+.65f*hook)+.122f*crown,
                    Aspect.Frost=>.113f*rib-.052f+.066f*major,
                    Aspect.Bloom=>.054f*major-.032f*flute+.153f*crown,
                    Aspect.Storm=>.114f*hook+.032f*flute+.089f*crown,
                    Aspect.Moon=>.267f*crown-.087f*hook-.023f*flute,
                    _=>.201f*rib+.012f*major-.081f+.083f*crown
                };
                float crease=family switch {
                    Aspect.Fire=>.089f*Sin(PI*(lane+3*t)),
                    Aspect.Frost=>.136f*Abs(major)-.066f,
                    Aspect.Bloom=>.094f*flute,
                    Aspect.Storm=>.123f*Sin(17*u-11*t),
                    Aspect.Moon=>.083f*Sin(9*u+7*t),
                    _=>.15f*(rib-.5f)
                };
                if(fork)Shape(u,t,ref profile,ref crease);
                float shape=Max(fork?-.226f:-.149f,profile+.056f*frost*rib);
                float relief=shape*mature*t*t*sail;
                float camber=(.36f+.64f*t)*t*crease*sail+feather*.068f*hook;
                // Keep the low inner hindwing from expanding downwards.
                Vector3 radial=(p-wing(u,0))*relief;
                if(fork && family!=Aspect.Moon && step<4)
                {
                    // Preserve the parent's alternating long and short
                    // scale tips as scallops within the new web. The gaps
                    // fill progressively as the first ridges spread.
                    float height=family switch {
                        Aspect.Fire=>.38f, Aspect.Frost=>.22f, Aspect.Bloom=>.17f,
                        Aspect.Storm=>.294f, _=>.347f
                    };
                    float bay=Pow(Round(lane),.83f)*(.765f+.235f*major);
                    float fade=1-Ease(.12f,.8f,k);
                    float reach=scale*height*bay*fade*Ease(.588f,1,t)*Ease(0,.249f,sail);
                    radial+=(p-wing(u,0)).normalized*(reach*(.51f+.49f*sail));
                }
                if(rear)radial.y=Max(-.023f*t*scale,radial.y);
                if(fork && rear && (family==Aspect.Moon || path==AspectBranch.Starfall || ribbon>0))
                    radial+=TailFold(u,t);
                return p+radial+normal*(mature*scale*camber);
            }

            // The discal cell closes in a long arch. Its branching veins
            // continue into the scallops, so the markings stay registered
            // when the surface is pulled into a narrow damselfly blade.
            float Join(float u)=>.239f+.502f*u;
            float Arch(float u)
            {
                float arch=.359f+.181f*Sin(PI*u)+.046f*sign*Cos(PI*u);
                if(!fork)return arch;
                float bow=path switch {
                    AspectBranch.Glacier or AspectBranch.Caldera=>.334f+.221f*Peak(2*u),
                    AspectBranch.Eclipse or AspectBranch.Aurora=>.446f+.105f*Sin(PI*3*u),
                    AspectBranch.Tempest or AspectBranch.Starfall=>.279f+.279f*u,
                    AspectBranch.Lightning=>.323f+.211f*Peak(3.5f*u),
                    _=>.41f+.137f*Sin(PI*u)+.065f*Cos(6*PI*u)
                };
                return Lerp(arch,bow,art.At(arch));
            }
            float Arc(float u)
            {
                float baseBand=.713f+.082f*Sin(PI*2*u)+.043f*Cos(PI*u*cells);
                if(!fork)return baseBand;
                float split=Peak(u*creaseCount);
                float crown=Sin(PI*u);
                float line=path switch {
                    AspectBranch.Phoenix=>.663f+.085f*Cos(2*PI*Plait(u,.735f)),
                    AspectBranch.Caldera=>.507f+.185f*split+.111f*Peak(5.76f*u),
                    AspectBranch.Glacier=>.842f-.224f*split,
                    AspectBranch.Snowfall=>.687f+.119f*crown-.056f*Round(cells*u),
                    AspectBranch.Orchard=>.595f+.153f*Round(Plait(u,.78f)),
                    AspectBranch.Briar=>.5f+.179f*split+.053f*Sin(12*u),
                    AspectBranch.Tempest=>.668f+.171f*Sin(6.7f*u),
                    AspectBranch.Lightning=>.628f+.143f*Peak(u*cells)+.102f*Sin(15*u),
                    AspectBranch.Aurora=>.712f+.103f*Sin(13*u),
                    AspectBranch.Eclipse=>.681f+.142f*Cos(2*PI*Plait(u,.83f)),
                    AspectBranch.Daybreak=>.585f+.18f*crown,
                    _=>.661f+.113f*Cos(2*PI*Plait(u,.61f))
                };
                return Lerp(baseBand,line,art.At(baseBand));
            }

            // Each scale belongs to its cell. The long markings run down
            // the same folded lanes as the scallops rather than sitting
            // above the wing when it closes.
            Color Pigment(float u,float t,float band,float arc)
            {
                float lane=u*cells;
                float pleat=Plait(u,t);
                float cup=Round(pleat);
                float keel=Peak(pleat);
                float grain=Cos(2*PI*lane);
                float curl=Sin(9*u+7*t);
                float fade=Ease(.02f,.24f,t);
                float crescent=Bell((arc-t)/.049f);
                float pearl=Bell((t-.85f)/.059f);
                float ray=Ease(.18f,.91f,t);
                Color shade;
                switch(path)
                {
                    case AspectBranch.Phoenix:
                    {
                        float fire=Round(pleat-.163f*Sin(11*t+3*u));
                        float heat=fire*(.25f+.52f*ray);
                        shade=art.Paint(.177f+.32f*ray+.088f*grain+heat+.156f*crescent);
                        return Mix(shade,Hex(0xffecae),fade*fire*fire*Ease(.52f,.81f,t));
                    }
                    case AspectBranch.Caldera:
                    {
                        float plane=Sin(Floor(2*lane)*2.4f+Floor(4*(t-arc))*.92f);
                        float lava=Ease(.037f,.004f,Abs(arc-t));
                        float split=Ease(.86f,.999f,grain)*Ease(.36f,.81f,t);
                        shade=art.Paint(.124f+.073f*plane+.072f*grain+.082f*curl);
                        return Mix(shade,art.Paint(.734f+.198f*Sin(16*u)),Max(lava,.92f*split));
                    }
                    case AspectBranch.Glacier:
                    {
                        float plane=Sin(1.47f*Floor(2*lane)+1.88f*Floor(4*t-1.5f*Peak(lane)));
                        float fracture=Bell((t-.447f-.131f*Peak(pleat))/.039f);
                        return art.Paint(.29f+.316f*t+.16f*plane+.143f*grain+.263f*fracture+.284f*band);
                    }
                    case AspectBranch.Snowfall:
                    {
                        float drifts=Cos(24*(t-arc)+2*Sin(9*u));
                        return art.Paint(.454f+.354f*ray+.085f*grain+.128f*drifts+.204f*pearl);
                    }
                    case AspectBranch.Orchard:
                    {
                        // Broad, cupped cells with a gold throat and a
                        // transparent blush over the old green midrib.
                        float whorl=Ease(.15f,.96f,cup);
                        float throat=Bell((t-.42f-.09f*whorl)/.057f);
                        float flush=.236f+.361f*ray+.231f*whorl+.19f*band+.164f*pearl;
                        shade=art.Paint(flush);
                        shade=Mix(Hex(0x426045),shade,Ease(.039f,.451f,t+.088f*whorl));
                        return Mix(shade,Hex(0xffc463),throat*whorl*.882f);
                    }
                    case AspectBranch.Briar:
                    {
                        float knot=Sin(41*t-17*u+.49f*grain);
                        shade=art.Paint(.242f+.313f*keel+.144f*knot+.124f*grain+.119f*t);
                        return Mix(shade,Hex(0x677437),(.73f-.621f*ray)*(1-cup));
                    }
                    case AspectBranch.Tempest:
                    {
                        float rush=Round(1.47f*t-.91f*u+.317f*Sin(6*u-2*t));
                        return art.Paint(.072f+.454f*rush+.203f*band+.181f*cup+.135f*t);
                    }
                    case AspectBranch.Lightning:
                    {
                        float ion=Ease(.24f,.916f,grain)*ray;
                        return art.Paint(.114f+.164f*keel+.196f*ray+.393f*crescent+.29f*ion+.079f*curl);
                    }
                    case AspectBranch.Aurora:
                    {
                        float lightWave=Round(2.23f*t-1.61f*u+.219f*Sin(14*u-6*t));
                        shade=art.Paint(.245f+.32f*cup+.298f*lightWave+.171f*band);
                        return Mix(shade,Hex(0xffb2ef),lightWave*lightWave*ray*.71f);
                    }
                    case AspectBranch.Eclipse:
                    {
                        float rim=Ease(.38f,.053f,keel)*Ease(.36f,.8f,t);
                        float tendril=.065f+.183f*cup+.097f*curl+.163f*band+.371f*rim;
                        return art.Paint(tendril);
                    }
                    case AspectBranch.Daybreak:
                    {
                        float glow=Bell((t-.293f-.056f*curl)/.151f);
                        shade=art.Paint(.353f+.319f*ray+.183f*cup+.15f*glow+.241f*crescent);
                        return Mix(shade,Hex(0xffc486),glow*.474f);
                    }
                    default:
                    {
                        float stream=Pow(cup,5)*ray;
                        float flash=Bell((t-.839f-.071f*Sin(7*u))/.077f);
                        return art.Paint(.076f+.224f*ray+.087f*grain+.571f*stream+.27f*band+.31f*flash*cup);
                    }
                }
            }
            Color Scales(float u,float t)
            {
                float lane=cells*u;
                float rib=Cos(2*PI*lane);
                float arc=Arc(u);
                float pool=Sin(11*u+4*t);
                float ripple=Sin(25*t-5*pool);
                float hue=.214f+.331f*t-.092f*rib+.087f*pool+.063f*ripple;
                float window=Ease(.37f,.79f,t)*(.5f-.5f*rib);
                float band=Ease(.074f,.011f,Abs(arc-t));
                float margin=Ease(.849f+.033f*rib,.967f,t);
                var pigment=art.Paint(hue+(.14f*band+.104f*window));
                float stepIn=art.At(t);
                if(fork)pigment=Mix(pigment,Pigment(u,t,band,arc),stepIn);
                if(path==AspectBranch.Orchard && step<5)
                {
                    // Green retreats towards the discal cell as the
                    // blush enters the broadest part of each petal.
                    float cup=Round(Plait(u,t));
                    float flush=Ease(1.09f-k,1.28f-k,t+.077f*cup);
                    var leaf=Mix(Hex(0x245434),Hex(0xc6df72),hue+.108f*band);
                    var pink=Mix(Hex(0xa02c55),Hex(0xffddbd),hue+.186f*cup+.095f*band);
                    pigment=Mix(pigment,Mix(leaf,pink,flush),3.17f*k*(1-k));
                }
                var border=Mix(ink,tip,.17f+.078f*rib);
                float edge=Max(margin,.9f*Ease(.069f,0,Sin(PI*u)));
                if(fork)
                {
                    float stripe=path switch {
                        AspectBranch.Orchard or AspectBranch.Snowfall=>.29f,
                        AspectBranch.Daybreak or AspectBranch.Phoenix or AspectBranch.Aurora=>.46f,
                        _=>.931f
                    };
                    edge*=Lerp(1,stripe,stepIn);
                }
                pigment=Mix(pigment,border,edge);
                float pearl=Ease(.036f,.008f,Abs(t-.917f+.031f*rib))*Ease(.1f,-.8f,rib);
                float sparkle=Max(pearl*mature,.73f*Ease(.979f,1,t));
                if(fork)sparkle*=1-.84f*stepIn;
                pigment=Mix(pigment,light,sparkle);
                if(eyes>0)
                {
                    float r=new Vector2(1.49f*(u-(rear?.62f:.72f)),1.35f*(t-.667f)).magnitude;
                    r/=.4f+.68f*eyes;
                    pigment=Mix(pigment,ink,Ease(.198f,.173f,r));
                    pigment=Mix(pigment,tip,Ease(.154f,.122f,r));
                    pigment=Mix(pigment,ink,Ease(.089f,.062f,r));
                    pigment=Mix(pigment,light,Ease(.023f,0,Abs(r-.14f)));
                }
                var baseHue=natural(u,t);
                float open=Ease(.708f-1.21f*mature,1.082f-.96f*mature,t);
                return Mix(baseHue,pigment,Max(open,mature*mature));
            }
            int start=mesh.Count;
            Sheet(Lamina,Scales,(u,t)=>skin(t),slices,40,Finish.Petal,true);
            DetailRange(start,glass?Detail.LobeGlass:Detail.Lobe,rear?1:0,flex);

            float width=scale*Lerp(.01f,.017f,mature)*(1-.52f*narrow);
            bool dark=path is AspectBranch.Briar or AspectBranch.Eclipse;
            bool fissure=path is AspectBranch.Lightning or AspectBranch.Caldera;
            float rootChange=art.At(.28f);
            float rimChange=art.At(.85f);
            Color mid=Mix(ink,art.Body,.38f);
            Color end=Mix(art.Body,tip,.326f+.62f*mature);
            Color glint=light;
            if(fork)
            {
                mid=Mix(mid,fissure?tip:dark?ink:art.Body,rootChange);
                end=Mix(end,fissure?light:dark?art.Body:tip,rimChange);
                glint=Mix(light,dark?tip:cut?light:Mix(tip,light,.47f),rimChange);
                width*=Lerp(1,dark?1.17f:fissure?.94f:.857f,k);
            }

            void Vein(Func<float,float> lane,Func<float,float> reach,float size,Color a,Color b,
                int rings,float phase,float taper=0)
            {
                if(!fork)
                {
                    Thread(t=>Lamina(lane(t),reach(t)),t=>skin(reach(t)),width*size,a,b,Detail.FlightLine,rings,taper,phase);
                    return;
                }

                // A tapering vein inherits the radial coordinate of the
                // sheet below it. Every cross section therefore flexes
                // with the same point of the wing as it beats.
                int first=mesh.Count;
                const int sides=6;
                var x=normal;
                var point=Lamina(lane(0),reach(0));
                var before=point;
                for(int j=0;j<=rings;j++)
                {
                    float f=j/(float)rings;
                    float h=reach(f);
                    float next=Min(1,f+1f/rings);
                    var after=Lamina(lane(next),reach(next));
                    var direction=(after-before).normalized;
                    if(direction.sqrMagnitude<.1f)direction=Vector3.right*side;
                    x=Vector3.ProjectOnPlane(x,direction);
                    if(x.sqrMagnitude<.001f)
                        x=Vector3.Cross(direction,Abs(direction.y)>.8f?Vector3.forward:Vector3.up);
                    x.Normalize();
                    var y=Vector3.Cross(direction,x);
                    var joint=skin(h);
                    var pigment=Mix(a,b,f);
                    float r=width*size*(1-taper*f*f);
                    if(j==0 || j==rings)r*=.013f;
                    int ring=mesh.Count;
                    for(int n=0;n<sides;n++)
                    {
                        float angle=n*2*PI/sides;
                        float c=Cos(angle),s=Sin(angle);
                        mesh.Point(point+r*(c*x+s*y),pigment,joint,Finish.Petal,c,s,h);
                    }
                    if(j>0)mesh.Band(ring-sides,sides);
                    before=point;
                    point=after;
                }
                DetailRange(first,Detail.FlightLine,rear?1:0,flex);
            }

            float Lane(float u,float t)
            {
                if(u<=0 || u>=1)return u;
                float sway=family switch {
                    Aspect.Fire=>.342f*Sin(9*t+5*u),
                    Aspect.Moon=>.41f*Sin(5*t+4*u),
                    Aspect.Bloom=>.248f*Cos(5*u+7*t),
                    Aspect.Storm=>.589f*Sin(6*t+PI*u),
                    _=>0
                };
                if(fork)
                {
                    float stroke=path switch {
                        AspectBranch.Phoenix=>.517f*Sin(7*t+3*u),
                        AspectBranch.Caldera=>.34f*(Peak(3*t+u)-.5f),
                        AspectBranch.Glacier=>.12f*Sin(3*u),
                        AspectBranch.Snowfall=>.261f*Cos(7*t-u),
                        AspectBranch.Orchard=>.364f*Cos(4*u)*Sin(4*t),
                        AspectBranch.Briar=>.46f*Cos(7*t+3*u),
                        AspectBranch.Tempest=>.844f*Cos(PI*t),
                        AspectBranch.Lightning=>.957f*(Peak(3*t+u)-.5f),
                        AspectBranch.Aurora=>.432f*Sin(7*t),
                        AspectBranch.Eclipse=>.746f*Cos(5*t+2.17f*u),
                        AspectBranch.Daybreak=>.186f*Sin(4*u),
                        _=>.37f*Sin(5*t+u)
                    };
                    sway=Lerp(sway,stroke,art.At(Lerp(Arch(u),1,t)));
                }
                return Lerp(Join(u),u,t)+sign*Sin(PI*t)*mature*sway/cells;
            }
            // Strong costal and trailing veins run directly to the shoulder.
            // Slender branches end where the free scales split at the edge.
            for(int i=0;i<=cells;i++)
            {
                float u=i/(float)cells;
                bool outer=i==0 || i==cells;
                float Along(float x)=>Lerp(outer?0:Arch(u),1,x);
                Vein(t=>Lane(u,t),Along,outer?1.35f:1,mid,end,22,u,outer?.19f:.49f);
                if(outer)
                {
                    Vein(t=>Join(u),t=>Arch(u)*t,1,ink,mid,16,u);
                    continue;
                }
                if(!fork && (step<2 || step<4 && i%2==0))continue;
                bool leafy=family==Aspect.Bloom;
                int count=leafy?(fork?5:step):1;
                for(int j=0;j<count;j++)
                {
                    float attach=leafy?.286f+.448f*(j/(float)count):.252f+.173f*Sin(16*u);
                    float offset=(j%2==0?1:-1)*(leafy?.47f:.754f)/cells;
                    float V(float t)=>Lerp(attach,leafy?attach+.206f:.93f,t);
                    float U(float t)
                    {
                        float f=leafy?.22f*Sin(PI*t):-.216f*Sin(PI*t);
                        if(cut)f=Lerp(f,.21f*Sin(13*t),k);
                        if(path==AspectBranch.Briar)f+=k*.37f*Sin(3*t);
                        return Clamp01(Lane(u,V(t))+offset*(t+f));
                    }
                    float size=fork?Lerp(.57f,fissure?.83f:dark?.729f:.416f,k):.57f;
                    Vein(U,t=>Along(V(t)),size,end,glint,12,u,.91f);
                }
            }
            Vein(Join,Arch,1.12f,mid,end,36,.5f);
            Vein(t=>t,t=>1,1.21f,tip,glint,slices,1);
            if(fork || step>=3)
                Vein(t=>t,Arc,.68f,fissure?Mix(art.Body,tip,k):art.Body,glint,slices,.75f);
            if(fork || step>=4)
            {
                int rays=(family==Aspect.Sun?2:1)*(fork?5:step);
                for(int i=1;i<=rays;i++)
                {
                    float u=i/(rays+1f);
                    Vein(t=>Join(u)+.06f*Sin(t*PI)*Sin(6*u+3*t),t=>t*Arch(u),
                        .795f,end,mid,15,u,.94f);
                }
            }
            if(fork)return;

            // Grow scales directly from the outermost section. Beyond 0.7
            // both kinds of wing bind entirely to the moving tip, so even
            // a long swallowtail closes rigidly with its own hindwing.
            float spacing=scale*(1-.63f*narrow);
            void Margin(int i)
            {
                float u=i/(float)cells;
                float lane=(u-apex)/.227f;
                float crest=Exp(-lane*lane);
                float lift=.51f+.49f*Sin(PI*u);
                float pair=i%2==0?1:.53f;
                float reach=family switch {
                    Aspect.Fire=>.38f,
                    Aspect.Sun=>.347f,
                    Aspect.Frost=>.22f,
                    Aspect.Moon=>.332f*crest,
                    Aspect.Bloom=>.17f,
                    _=>.294f
                };
                float growth=k*pair*lift;
                float stem=scale*(reach*growth+.263f*frost*pair);
                bool frostEdge=family==Aspect.Frost;
                bool leaf=family==Aspect.Bloom;
                bool wind=family==Aspect.Storm;
                float flexion=family==Aspect.Fire?.061f:0;
                float curl=wind?.26f:.062f;
                var p=Lamina(u,1);
                var root=Lamina(u,.814f);
                var radial=(p-root).normalized;
                var across=(wing(u+.02f,.81f)-wing(u-.02f,.81f)).normalized*sign;
                var axis=Vector3.ProjectOnPlane(across,radial).normalized;
                // The two upper and lower surfaces carry their own contour.
                // Broad wings catch light along the ridges, while the tiny
                // spines below the rear lobe turn up clear of the ground.
                Vector3 Spine(float t)
                {
                    var d=radial*t+axis*(curl*t*Sin(PI*t))+normal*(.128f*t*Sin(PI*t));
                    if(wind)d+=Vector3.forward*(.826f*t*t)+axis*(.107f*t*Sin(8*t+13*u));
                    if(family==Aspect.Fire)d+=axis*(.298f*t*Sin(7*t+7*u));
                    if(rear || narrow>0)d.y=Max(d.y,-.036f*t);
                    return Vector3.Lerp(root,p,Ease(0,.721f,t))+d*stem;
                }
                float span=spacing*Lerp(.029f,.111f,k)*lift;
                span*=1.235f;
                float Blade(float t)
                {
                    if(frostEdge)return Min(.75f+.66f*t,(1-t)*1.37f);
                    if(leaf)return Pow(Max(0,Sin(PI*t)),.59f)*(1.46f-.39f*t);
                    return Pow(1-t,.72f)*(.812f+.72f*Sin(PI*t));
                }
                Color Facet(float t,float a)
                {
                    float bevel=Abs(Cos(a));
                    if(leaf)return Mix(art.Body,light,.311f*t+.62f*bevel);
                    return art.Paint(.238f+.543f*t+.254f*bevel);
                }
                int first=mesh.Count;
                mesh.Tube(Spine,t=>new Vector2(1,.245f)*(span*Blade(t)),
                    t=>Facet(t,0),_=>skin(1),Finish.Petal,10,8,axis,0,Facet);
                DetailRange(first,Detail.FlightLine,u,stem*flexion);
                if(step>=4 && (wind || family==Aspect.Fire))
                {
                    float peel=stem*.21f;
                    int thread=mesh.Count;
                    mesh.Tube(t=>Spine(t)+axis*(peel*t*Sin(3.91f*t)),t=>Vector2.one*width*(.561f-.55f*t),
                        t=>Mix(tip,glint,t),_=>skin(1),Finish.Petal,16,5);
                    DetailRange(thread,Detail.FlightSilk,u,stem*flexion);
                }
            }
            for(int i=1;i<cells;i++)
            {
                if(frost==0 && (step==1 || step==2 && i%3!=0 || step==3 && i%2==1))continue;
                if(family==Aspect.Moon)continue;
                Margin(i);
            }

            if(!rear || ribbon==0 && family!=Aspect.Moon)return;
            // The ordinary Moon and Ribbon wings carry paired tails.
            int trails=ribbon>0 || step>=4?2:1;
            for(int i=0;i<trails;i++)
            {
                float u=Clamp(apex-sign*.103f*i,.1f,.9f);
                float weight=i==0?1:.92f-.155f*i;
                float length=scale*weight*(.232f+.91f*k+.628f*ribbon);
                float size=spacing*(.028f+.097f*Max(k,ribbon))*weight;
                var p=Lamina(u,1);
                var radial=(p-Lamina(u,.821f)).normalized;
                var axis=new Vector3(side,0,0);
                Vector3 Train(float t)
                {
                    float pulse=Sin(6.4f*t+7*u);
                    var d=radial*t*(1-t)*.682f+Vector3.forward*t;
                    d+=axis*t*(.137f+.129f*i+.191f*pulse);
                    d.y=Max(.037f*t,d.y+.118f*t*(1+pulse));
                    return p+d*length;
                }
                float Breadth(float t)
                {
                    return (.429f+.562f*Cos(PI*t*1.188f))*.423f+.73f*Ease(.378f,.853f,t);
                }
                Color Ribbon(float t,float a)
                {
                    float edge=Abs(Cos(a));
                    return Mix(art.Body,Mix(tip,light,edge),Ease(.58f,.86f,t)+edge*.64f);
                }
                int train=mesh.Count;
                mesh.Tube(Train,t=>new Vector2(1,.177f)*(size*Breadth(t)*Ease(1,.842f,t)),
                    t=>Ribbon(t,0),_=>skin(1),Finish.Petal,29,10,axis,0,Ribbon);
                DetailRange(train,Detail.FlightLine,u,length*.109f);
            }
        }
    }
}
