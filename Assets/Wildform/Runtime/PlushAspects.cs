using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // U follows the spine or the length of a limb. The parting at
        // the nape sends matching currents down the left and right flanks.
        // Every channel is continuous across a band of muscle rings.
        static float NapWave(float x)=>.5f+.5f*Cos(x);
        static float NapLine(float x)
        {
            float w=NapWave(x);
            return w*w*w;
        }

        // Keep strongly lifted fibres supple at their tips. Wide, low
        // folds retain their full relief even under other attachments.
        static float RaisedNap(float lift)
        {
            float tip=Max(0,lift-.208f);
            return lift-tip*tip/(.4f+tip);
        }

        // Bundles of hair part around the shoulder and rejoin over the hip.
        // Use the angular distance from the spine to comb the folds into
        // the sides, so a raised lock has a broad, continuous root.
        static CoatContour FurContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),bend=1-Cos(v);
            float top=Ease(1.55f,.16f,v),side=MantleBell(v,1.59f,1.03f);
            float grain=NapWave((c.Limb?5:9)*v-1.8f*Sin(7*t)+.7f*Sin(4*v));
            float wool=1+.11f*c.Shag-.09f*c.Quill;
            CoatContour Locks(float loft,float comb,float light)
            {
                float h=loft*Ease(2.86f,1.81f,v)*(.91f+.09f*grain)*wool;
                return new CoatContour(h,h*comb,light*(.61f+.39f*grain));
            }

            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // A rising fan of hot guard hairs, parted on the ribs.
                    float x=t+.18f*bend-.038f*Sin(5*v);
                    float flare=MantleRake(x,.79f,.48f,.103f);
                    float fork=MantleRake(x,.61f,.36f,.071f);
                    float barb=NapWave(11*v-4*x);
                    return Locks((.79f*flare+.29f*fork)*(.6f+.4f*barb)
                        +.31f*MantleRake(x,.32f,.22f,.097f)*top,.29f,flare*barb+.44f*fork);
                }
                case AspectBranch.Caldera:
                {
                    // A burnt hollow bordered by two banks of clotted ash.
                    float pit=Abs(t-.425f+.028f*Cos(v*5))+.115f*bend;
                    float bank=MantleBank(pit,.155f,.151f,.49f);
                    float wall=bank*(.48f+.21f*NapLine(25*t+v*3));
                    float seam=MantleBell(pit,.058f,.061f);
                    return Locks(wall+.22f*MantleBank(t,.806f,.102f)*top,.09f,.91f*seam);
                }
                case AspectBranch.Glacier:
                {
                    // Flatten and fuse the outer fibres into a split ice face.
                    float x=t+.113f*bend;
                    float ridge=Max(.83f*MantlePeak(x,.575f,.207f),.61f*MantlePeak(x,.722f,.131f));
                    float plane=Max(.36f*MantleBank(x,.37f,.156f),Min(.72f,ridge));
                    float split=1-.37f*MantlePeak(v,.69f,.185f);
                    return Locks(plane*split*Ease(2.22f,.55f,v),.165f,.74f*ridge*split);
                }
                case AspectBranch.Snowfall:
                {
                    // The down accumulates in a deep drift and spills over
                    // the shoulders in rounded scallops under its own weight.
                    float x=t+.074f*bend;
                    float drift=.69f*MantleBank(x,.348f,.346f,.33f)+.31f*MantleBell(x,.774f,.208f);
                    float hem=MantleBell(v,1.71f+.23f*Cos(18*t),.59f);
                    return Locks(drift*(.88f+.12f*grain)+.142f*hem,.039f,.24f*hem);
                }
                case AspectBranch.Orchard:
                {
                    // Open the rosy ends of the wool around a recessed heart.
                    float x=t-.346f,y=.27f*Sin(v*.63f);
                    float r=Sqrt(x*x+y*y),petal=NapWave(6*Atan2(y,x)-8*r);
                    float rose=MantleBell(r,.136f+.049f*petal,.131f)*(.43f+.337f*petal);
                    float bud=MantleBell(t-.08f*bend,.728f,.163f)*(.21f+.15f*grain);
                    return Locks(rose+bud,x*1.04f,.79f*rose+.27f*bud);
                }
                case AspectBranch.Briar:
                {
                    float x=t-.081f*Sin(3*v)+.036f*bend;
                    float hook=.61f*MantleRake(x,.217f,.063f,.145f)+.74f*MantleRake(x,.471f,.067f,.177f)
                        +.48f*MantleRake(x,.82f,.061f,.134f);
                    float cane=NapLine(v*5-8*t+1.8f*Cos(8*t));
                    return Locks(hook*Max(top,cane)+.16f*cane,-.24f*hook,.31f*hook);
                }
                case AspectBranch.Tempest:
                {
                    // A vortex drawn down into the curls on either flank.
                    float x=t-.597f,y=.188f*(v-1.051f),r=Sqrt(x*x+y*y);
                    float roll=NapWave(3*Atan2(y,x)+25*r);
                    float cloud=MantleBell(r,.22f,.196f)*(.48f+.31f*roll);
                    return Locks(cloud+.082f*side*grain,.23f*Sin(8*x),.61f*roll*cloud);
                }
                case AspectBranch.Lightning:
                {
                    // Hard breaks in direction at each kink in the charge.
                    float x=t+.089f*Abs(Sin(3.4f*v))*Ease(0,.86f,v);
                    float bolt=Max(.432f*MantlePeak(x,.258f,.103f),.647f*MantlePeak(x,.393f,.111f));
                    bolt=Max(bolt,Max(.848f*MantlePeak(x,.545f,.108f),.45f*MantlePeak(x,.693f,.089f)));
                    float fork=MantlePeak(t-.09f*Abs(Sin(3*v)),.46f,.111f);
                    return Locks(bolt*(.62f+.38f*top)+.36f*fork*side,.16f,bolt*bolt+.79f*fork*side);
                }
                case AspectBranch.Aurora:
                {
                    float wave=.54f*Sin(8*t-1.56f)+.22f*Cos(12*t);
                    float ribbon=MantleBell(v-.43f,wave,.65f);
                    float trail=MantleBell(v-.17f,-wave,.724f);
                    float length=MantleBank(t,.567f,.47f,.46f);
                    return Locks((.48f*ribbon+.44f*trail+.16f*side*grain)*length,.255f,.48f*ribbon*length);
                }
                case AspectBranch.Eclipse:
                {
                    float coil=NapLine(25*t-3.9f*v+1.36f*Sin(5*v+t));
                    float hood=MantleRake(t-.14f*bend,.192f,.156f,.111f);
                    float drape=MantleBell(v,1.95f,.96f);
                    float veil=drape*(.27f+.42f*coil);
                    return Locks(.74f*hood+.94f*veil*(1-.72f*hood),-.153f+.33f*side,.44f*veil+.29f*hood);
                }
                case AspectBranch.Daybreak:
                {
                    float x=t+.074f*bend;
                    float fan=MantleBell(x,.648f,.343f);
                    float rays=NapWave(24*x+1.52f*bend-1.12f);
                    return Locks(fan*(.29f+.56f*rays)*(.66f+.34f*top),.26f*Sin(7*x-3.7f),fan*rays);
                }
                case AspectBranch.Starfall:
                {
                    float x=t-.071f*bend;
                    float streak=NapWave(8*v-4.9f*x+1.5f*Sin(5*x));
                    float wake=MantleRake(x,.395f,.147f,.528f)*(.25f+.424f*streak);
                    return Locks(wake+.116f*side*NapLine(21*t-3*v),.249f,streak*wake);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float x=t+.064f*bend+.042f*Sin(5*v);
                    float flame=.49f*MantleRake(x,.251f,.167f,.083f)+.77f*MantleRake(x,.437f,.188f,.081f)
                        +.43f*MantleRake(x,.594f,.138f,.069f)+.61f*MantleRake(x,.784f,.159f,.089f);
                    return Locks(flame*(.46f+.54f*top),.21f,.84f*flame);
                }
                case Aspect.Frost:
                {
                    float x=t-.093f*bend;
                    float rime=MantlePeak(x,.335f,.279f)*(.487f+.32f*Abs(Cos(30*x)));
                    float fringe=MantlePeak(x,.718f,.188f);
                    return Locks(rime+.36f*fringe+.077f*side*grain,-.13f,.87f*rime+.34f*fringe);
                }
                case Aspect.Bloom:
                {
                    float x=t-.104f*Sin(2*v);
                    float moss=.44f*MantleBell(x,.294f,.196f)+.64f*MantleBell(x,.675f,.178f);
                    float leaf=.27f*MantleBell(t+.076f*bend,.496f,.185f);
                    return Locks(moss*(.72f+.28f*grain)+leaf,.112f,.29f*moss);
                }
                case Aspect.Storm:
                {
                    float x=t-.09f*Sin(3*v);
                    float gust=.763f*MantleRake(x,.403f,.126f,.256f)+.48f*MantleRake(x,.79f,.108f,.203f);
                    return Locks(gust*(.64f+.36f*grain),-.25f,.49f*gust);
                }
                case Aspect.Moon:
                {
                    float silk=MantleBell(t+.16f*bend,.692f,.338f);
                    float crescent=MantleBell(v,.96f+.4f*Sin(8*t),.659f);
                    return Locks(.597f*silk+.238f*crescent,.115f,.4f*silk+.28f*crescent);
                }
                default:
                {
                    // A leonine sunburst around the entire collar.
                    float x=t+.048f*bend;
                    float halo=MantleRake(x,.304f,.196f,.158f);
                    float ray=NapWave(13*v-1.9f*Sin(13*x));
                    return Locks(halo*(.62f+.184f*ray)+.127f*ray*top,.22f*Sin(11*x-3.3f),halo*ray);
                }
            }
        }

        static CoatSample FurSurface(CoatSite c,SurfaceArt art)
        {
            float u=c.U,v=Abs(c.V),k=art.Strength,p=art.Power;
            // Bunch the hairs above the shoulder, then brush them over
            // the ribs. Use broader locks on the narrower limb rings.
            float bunch=Sin(1.84f*u+.89f*Sin(2*v));
            float drape=v-(.27f+.085f*bunch)*Sin(1.76f*u-.41f*v)-.16f*Sin(2*v-u);
            float yarn=drape*(c.Limb?6.2f:11.3f)*(1-.16f*c.Shag+.11f*c.Quill);
            float guard=NapLine(yarn+.58f*Sin(3.4f*u-2*v));
            float wool=NapWave(.49f*yarn-1.47f*u);
            float crest=Ease(1.71f,0,v);
            float ridge=.029f+.038f*wool+.036f*guard;
            float gleam=.36f*guard;
            Color dye=art.Paint(.28f+.31f*wool+.18f*guard);

            // The parent layer continues through the growing branch.
            // Different regions part at different stages, leaving the
            // darkest undercoat visible until the final stage.
            float open=art.At(.24f*crest+.46f*wool+.3f*guard);
            float lift,glint;
            Color color;
            switch(art.Family)
            {
                case Aspect.Fire:
                {
                    // On the sides the hairs converge upwards. Broad tongues
                    // divide into two smaller tangles as their tips heat up.
                    float pull=yarn+u*3.8f+1.26f*Sin(3*u+1.6f*v);
                    float tongue=NapWave(pull);
                    float fork=NapLine(1.62f*pull+2.1f*Sin(3.1f*u));
                    float flame=tongue*(.54f+.33f*k*fork+.2f*bunch);
                    lift=.048f+.13f*flame+.093f*crest*guard;
                    color=art.Paint(.19f+.71f*flame+.16f*guard);
                    glint=flame;
                    if(art.Path==AspectBranch.Phoenix)
                    {
                        float fan=NapLine(.62f*yarn+3.43f*u-.96f*Sin(1.8f*u+v));
                        float tooth=NapWave(yarn+6.4f*u-3*fan);
                        float brush=fan*(.59f+.41f*tooth);
                        lift=Lerp(lift,.042f+.051f*tooth+(.19f+.117f*crest)*brush,open);
                        color=Mix(color,art.Paint(.17f+.23f*tooth+.64f*brush),open);
                        glint=Lerp(glint,brush,open);
                    }
                    else if(art.Path==AspectBranch.Caldera)
                    {
                        float split=Abs(Sin(.38f*yarn+.89f*u+.57f*Sin(4*u+v)));
                        float lava=Ease(.42f,.036f,split)*(.68f+.32f*guard);
                        float ash=Ease(.06f,.57f,split);
                        lift=Lerp(lift,.018f+ash*(.072f+.039f*wool+.037f*guard),open);
                        color=Mix(color,art.Paint(.058f+.25f*ash*guard+.89f*lava),open);
                        glint=Lerp(glint,lava,open);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float rime=yarn*.83f+3.1f*u+.67f*Abs(Sin(3.8f*u));
                    float point=NapLine(rime),cross=NapLine(rime*.58f-5*u);
                    lift=.056f+.15f*point+.06f*cross+.049f*point*crest;
                    color=art.Paint(.3f+.54f*point+.18f*cross);
                    glint=point;
                    if(art.Path==AspectBranch.Glacier)
                    {
                        float seam=Abs(Sin(.34f*yarn+1.6f*u+.34f*Sin(u*4+v)));
                        float spear=Ease(.72f,0,seam);
                        float face=NapWave(6*u-1.68f*v);
                        lift=Lerp(lift,.044f+spear*(.129f+.105f*face+.104f*crest),open);
                        color=Mix(color,art.Paint(.23f+.25f*face+.38f*spear+.14f*cross),open);
                        glint=Lerp(glint,.52f*spear+.4f*cross,open);
                    }
                    else if(art.Path==AspectBranch.Snowfall)
                    {
                        float snow=NapWave(.51f*yarn-2.3f*u-1.5f*wool);
                        float fern=NapWave(rime-3.2f*Abs(Sin(2.7f*u+.69f*v)));
                        lift=Lerp(lift,.081f+.105f*snow+.036f*fern,open);
                        color=Mix(color,art.Paint(.39f+.38f*snow+.24f*fern),open);
                        glint=Lerp(glint,.33f*fern,open);
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float twist=.62f*yarn-1.42f*Sin(2.8f*u+.4f*v);
                    float moss=NapWave(twist)*.55f+.45f*NapWave(5*u+1.4f*v+1.27f*wool);
                    float tuft=Ease(.2f,.91f,moss);
                    lift=.059f+.119f*tuft+.039f*guard;
                    color=art.Paint(.16f+.51f*tuft+.12f*guard);
                    glint=.12f*tuft;
                    if(art.Path==AspectBranch.Orchard)
                    {
                        // Rose tips open along winding seams in green moss.
                        float tips=NapWave(twist+.81f*Sin(5*u));
                        float bud=Ease(.84f-.37f*p,.98f,tips)*Ease(.17f,.83f,moss);
                        float lip=NapWave(7.9f*u-1.8f*v+3*bud);
                        var green=Mix(Hex(0x14372c),Hex(0x85b84b),.77f*tuft+.2f*guard);
                        lift+=open*bud*(.047f+.082f*lip);
                        color=Mix(color,Mix(green,art.Paint(.33f+.49f*lip+.19f*bud),Ease(.04f,.57f,bud)),open);
                        glint=Lerp(glint,bud*lip*.56f,open);
                    }
                    else if(art.Path==AspectBranch.Briar)
                    {
                        float cord=NapLine(twist+.84f*Sin(5*u-2*v));
                        float thorn=cord*NapLine(5.7f*u+1.61f*v-1.47f*cord);
                        lift=Lerp(lift,.032f+.085f*cord+.205f*thorn+.034f*guard,open);
                        color=Mix(color,art.Paint(.14f+.39f*cord+.34f*thorn+.12f*guard),open);
                        glint=Lerp(glint,.24f*thorn,open);
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    float squall=.71f*yarn-2.16f*u+1.3f*bunch;
                    float crimp=NapWave(squall+1.16f*Sin(5.62f*u-2*v));
                    float billow=NapWave(.63f*squall-2.3f*v);
                    lift=.042f+.123f*crimp+.074f*billow;
                    color=art.Paint(.18f+.35f*crimp+.28f*billow+.11f*guard);
                    glint=.52f*crimp;
                    if(art.Path==AspectBranch.Tempest)
                    {
                        float roll=NapWave(.47f*yarn-3.5f*u+2.24f*Sin(3*v+u));
                        float foam=NapLine(.87f*yarn-3.28f*u-2.7f*roll);
                        lift=Lerp(lift,.065f+.125f*roll+.091f*foam+.057f*crest*roll,open);
                        color=Mix(color,art.Paint(.21f+.42f*roll+.39f*foam),open);
                        glint=Lerp(glint,.56f*foam,open);
                    }
                    else if(art.Path==AspectBranch.Lightning)
                    {
                        float kink=Abs(Sin(3.16f*u+.61f*v));
                        float arc=NapLine(.67f*yarn-3.6f*kink+.82f*u);
                        float fork=NapLine(.87f*yarn+2.6f*kink-2.1f*u);
                        float charge=Max(arc,.7f*fork);
                        lift=Lerp(lift,.048f+.12f*charge+.103f*charge*guard,open);
                        color=Mix(color,art.Paint(.1f+.14f*wool+.81f*charge),open);
                        glint=Lerp(glint,charge,open);
                    }
                    break;
                }
                case Aspect.Moon:
                {
                    float silk=.64f*yarn-.84f*u;
                    float pearl=NapWave(silk);
                    float thread=NapLine(1.56f*silk+.59f*Sin(2*u+.43f*v));
                    lift=.042f+.073f*pearl+.043f*thread;
                    color=art.Paint(.26f+.38f*pearl+.25f*thread);
                    glint=thread*.62f;
                    if(art.Path==AspectBranch.Aurora)
                    {
                        float ribbon=.61f*yarn-.84f*u+1.53f*Sin(1.93f*u-.68f*v);
                        float haze=NapWave(.5f*ribbon+.43f*Sin(2.74f*u));
                        float polar=NapLine(ribbon+1.18f*haze);
                        lift=Lerp(lift,.034f+.083f*haze+.072f*polar,open);
                        var silkColor=Mix(Hex(0x525a91),Hex(0x9bdfd5),haze);
                        color=Mix(color,Mix(silkColor,Hex(0xece4ff),.55f*polar+.22f*thread),open);
                        glint=Lerp(glint,.43f*polar+.16f*haze,open);
                    }
                    else if(art.Path==AspectBranch.Eclipse)
                    {
                        float tendril=.48f*yarn-4.85f*u-1.66f*Sin(2.94f*v+u);
                        float coil=NapWave(tendril+.74f*Sin(tendril+u));
                        float rim=Ease(.35f,.016f,Abs(coil-.34f));
                        lift=Lerp(lift,.034f+.154f*coil+.041f*thread,open);
                        color=Mix(color,art.Paint(.041f+.12f*coil+.65f*rim),open);
                        glint=Lerp(glint,.72f*rim,open);
                    }
                    break;
                }
                default:
                {
                    float ray=yarn+.96f*v*Sin(1.66f*u);
                    float sun=NapLine(ray+.5f*Sin(3.6f*u));
                    float halo=NapWave(.38f*ray+1.81f*u);
                    lift=.045f+.128f*sun+.069f*halo+.041f*crest;
                    color=art.Paint(.23f+.38f*sun+.32f*halo);
                    glint=.63f*sun;
                    if(art.Path==AspectBranch.Daybreak)
                    {
                        float fan=NapWave(.64f*ray+2.14f*u+2*Sin(2*v-u));
                        float crown=NapLine(.92f*ray+4.8f*fan);
                        lift=Lerp(lift,.062f+.113f*fan+.075f*crown+.08f*crest*fan,open);
                        color=Mix(color,art.Paint(.19f+.53f*fan+.28f*crown),open);
                        glint=Lerp(glint,.64f*crown,open);
                    }
                    else if(art.Path==AspectBranch.Starfall)
                    {
                        float streak=NapLine(.9f*yarn+.73f*u);
                        float comet=streak*NapWave(2.81f*u-.94f*v);
                        lift=Lerp(lift,.038f+.053f*streak+.078f*comet,open);
                        color=Mix(color,art.Paint(.097f+.13f*wool+.31f*streak+.49f*comet),open);
                        glint=Lerp(glint,comet,open);
                    }
                    break;
                }
            }
            float rise=.14f+.86f*Ease(.1f,1,k);
            lift+=.057f*c.Shag*wool+.076f*c.Quill*guard;
            color=Mix(color,art.Tip,.19f*c.Quill*guard);
            return new CoatSample(RaisedNap(Lerp(ridge,lift,rise)),Mix(dye,color,rise),Lerp(gleam,glint,rise));
        }

        // Feather rows lift together at their free edges. Curving each row
        // around the breast lets its shoulder stay nested under the row
        // ahead, even on a compact body with only a few long coverts.
        static CoatContour FeatherContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),bend=1-Cos(v);
            float top=Ease(1.34f,.07f,v),side=MantleBell(v,1.45f,.872f);
            float quill=v*(c.Limb?5:9)-3*t+1.06f*Sin(3*v-7*t);
            float vane=NapWave(quill),web=Ease(2.59f,1.47f,v);
            CoatContour Plumes(float loft,float comb,float light)
            {
                float h=loft*web*(.891f+.109f*vane);
                return new CoatContour(h,h*comb,(light+.21f*c.Jewel*loft)*web);
            }

            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // The shoulders open into a long fork of high pinions.
                    float x=t+.17f*bend;
                    float pinion=Max(.68f*MantleRake(x,.528f,.314f,.089f),
                                     .831f*MantleRake(x,.804f,.29f,.086f));
                    float split=1-.35f*MantleBell(v,.57f+.22f*Sin(7*t),.237f);
                    return Plumes(pinion*split+.065f*side*vane,.269f,pinion*(.59f+.41f*vane));
                }
                case AspectBranch.Caldera:
                {
                    // Scorched, boxy tips lift along a hot fault down the keel.
                    float x=t+.078f*bend;
                    float coal=.48f*MantleBank(x,.275f,.185f,.61f)+.67f*MantleBank(x,.571f,.16f,.55f);
                    float fault=MantleBell(x,.427f,.083f);
                    float crack=NapLine(5*v-11*x);
                    return Plumes(coal*(1-.43f*crack)+.25f*MantleBank(x,.824f,.105f),.092f,fault+.64f*crack*coal);
                }
                case AspectBranch.Glacier:
                {
                    float x=t+.19f*bend;
                    float facet=Max(.91f*MantlePeak(x,.588f,.226f),.603f*MantlePeak(x,.382f,.146f));
                    float spur=.521f*MantlePeak(x,.763f,.118f);
                    float prism=Min(.796f,Max(facet,spur));
                    return Plumes(prism*(.65f+.35f*top),.093f,.8f*prism);
                }
                case AspectBranch.Snowfall:
                {
                    float x=t-.046f*Sin(3*v);
                    float down=Max(.74f*MantleBell(x,.228f,.235f),.53f*MantleBell(x,.591f,.256f));
                    float cap=.451f*MantleBell(x,.832f,.175f);
                    float lace=MantleBell(v,1.73f-.175f*Cos(21*t),.392f);
                    // Low, close-set coverts on the throat open into deeper
                    // down at the shoulder. The bare shin stays smooth.
                    float depth=c.Limb?.12f:Lerp(1,.046f+.51f*Ease(.29f,.57f,t),c.Neck);
                    return Plumes(depth*(down+cap+.082f*lace),.047f,depth*(.39f*lace+.18f*down));
                }
                case AspectBranch.Orchard:
                {
                    // The inner coverts part into nested petals. The large
                    // outer feathers fold back around the cup on each hip.
                    float x=t-.633f,y=.317f*Sin(v*.61f);
                    float r=Sqrt(x*x+y*y),flute=NapWave(8*Atan2(y,x)+5*r);
                    float cup=MantleBell(r,.133f+.036f*flute,.131f);
                    float petal=cup*(.442f+.382f*flute);
                    float calyx=.29f*MantleBell(r,.288f,.128f);
                    return Plumes(petal+calyx,.26f*Sin(8*x),.71f*petal);
                }
                case AspectBranch.Briar:
                {
                    float x=t+.082f*Sin(2*v);
                    float thorn=.831f*MantleRake(x,.336f,.184f,.072f)+.61f*MantleRake(x,.721f,.145f,.077f);
                    float barb=.34f*MantlePeak(x,.496f,.117f)+.32f*MantlePeak(x,.864f,.095f);
                    return Plumes((thorn+barb)*Max(top,NapLine(5*v+14*t)),.26f*thorn-.31f*barb,.29f*thorn);
                }
                case AspectBranch.Tempest:
                {
                    float x=t+.139f*Sin(2.7f*v-5*t);
                    float roll=MantleBell(x,.326f,.248f);
                    float gust=MantleRake(x,.709f,.353f,.184f);
                    float curl=NapWave(5*v+2.4f*Sin(8*t));
                    return Plumes((.76f*roll+.59f*gust)*(.623f+.377f*curl),.272f*Sin(9*t),.45f*curl);
                }
                case AspectBranch.Lightning:
                {
                    float x=t-.114f*Abs(Sin(4*v))*Ease(0,1.24f,v);
                    float flash=Max(.78f*MantlePeak(x,.272f,.131f),.364f*MantlePeak(x,.439f,.085f));
                    float fork=Max(.645f*MantlePeak(x,.621f,.098f),.384f*MantlePeak(x,.76f,.087f));
                    return Plumes((flash+fork)*(.51f+.49f*top),.22f*Cos(22*t),flash+fork);
                }
                case AspectBranch.Aurora:
                {
                    // Silken rows part over the shoulder, ripple along the
                    // sides, then gather into a trailing veil over the hip.
                    float arc=.54f+.59f*Sin(7.7f*t-1.69f);
                    float fold=MantleBell(v,arc,.731f);
                    float silk=MantleBell(v,arc+.63f,.587f);
                    float flow=MantleBank(t,.596f,.49f,.48f);
                    return Plumes((.792f*fold+.409f*silk)*flow,.282f,.54f*flow*(fold+.58f*silk));
                }
                case AspectBranch.Eclipse:
                {
                    float hook=MantleRake(t-.078f*bend,.39f,.084f,.273f);
                    float curtain=MantleBell(v,1.84f+.396f*Sin(11*t),.721f);
                    float shadow=NapWave(22*t-2*v+2.74f*Sin(4*v));
                    return Plumes(.837f*hook*top+curtain*(.34f+.434f*shadow),-.19f*top+.28f*side,
                                  .32f*hook+.46f*curtain*shadow);
                }
                case AspectBranch.Daybreak:
                {
                    float x=t+.153f*bend;
                    float dawn=.44f*MantleRake(x,.369f,.269f,.086f);
                    float rise=.633f*MantleRake(x,.546f,.183f,.092f);
                    float crown=.808f*MantleRake(x,.735f,.181f,.121f);
                    float ray=NapWave(10*v+6*bend-7.9f*x);
                    return Plumes((dawn+rise+crown)*(.83f+.17f*ray),.182f,(.54f+ray*.46f)*(rise+crown+dawn));
                }
                case AspectBranch.Starfall:
                {
                    float tress=NapWave(7*v+2.5f*Sin(5*t));
                    float x=t+.192f*bend;
                    float trail=MantleRake(x,.684f,.598f,.103f);
                    float star=MantleBell(x,.665f,.119f);
                    float streak=MantleRake(t-.12f*v,.287f,.111f,.36f);
                    return Plumes(trail*(.38f+.26f*tress)+.14f*star+.5f*streak,.27f,
                        .62f*tress*trail+.41f*star+.61f*streak);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float x=t+.125f*bend+.022f*Sin(5*v);
                    float ember=.52f*MantleRake(x,.31f,.213f,.086f);
                    float flame=.84f*MantleRake(x,.479f,.178f,.072f)+.39f*MantleRake(x,.667f,.196f,.083f);
                    return Plumes((ember+flame)*(.67f+.33f*top),.232f,flame+.63f*ember);
                }
                case Aspect.Frost:
                {
                    float x=t+.092f*bend;
                    float ice=Max(.714f*MantleRake(x,.303f,.185f,.096f),.514f*MantleRake(x,.495f,.208f,.092f));
                    float fringe=.36f*MantleRake(x,.663f,.151f,.074f)+.191f*MantlePeak(x,.817f,.122f);
                    return Plumes((ice+fringe)*(.8f+.2f*vane),.146f,.87f*ice+.62f*fringe);
                }
                case Aspect.Bloom:
                {
                    // Split a row into overlapping leaf blades as they open.
                    float x=t-.14f*Sin(2*v);
                    float leaf=.703f*MantleRake(x,.442f,.258f,.141f);
                    float sprout=.54f*MantleRake(x,.74f,.183f,.135f);
                    float midrib=NapLine(8*v-7*t);
                    return Plumes((leaf+sprout)*(.76f+.24f*midrib),.125f,.28f*midrib);
                }
                case Aspect.Storm:
                {
                    float x=t-.124f*bend;
                    float front=.789f*MantleRake(x,.226f,.103f,.341f);
                    float slip=.477f*MantleRake(x,.623f,.129f,.286f);
                    return Plumes(front+slip,-.252f,.46f*(front+slip)*vane);
                }
                case Aspect.Moon:
                {
                    float shell=MantleBell(t+.167f*bend,.505f,.391f);
                    float rim=MantleBell(v,.89f-.22f*Cos(8*t),.51f);
                    return Plumes(.563f*shell+.229f*rim,.105f,.29f*shell+.51f*rim);
                }
                default:
                {
                    float corona=MantleRake(t+.065f*bend,.329f,.127f,.166f);
                    float rays=NapWave(12*v+3.25f*Sin(6*t-2));
                    return Plumes(corona*(.589f+.24f*rays)+.154f*side*vane,.266f*Sin(14*t-4.3f),corona*rays);
                }
            }
        }

        // Wrapped rows of coverts. The vane tips and the next row's
        // shoulders share a fold. Their common shaft is always tangent
        // to the animal, including through a flexed joint.
        static CoatSample FeatherSurface(CoatSite c,SurfaceArt art)
        {
            float u=c.U,v=Abs(c.V),k=art.Strength,p=art.Power;
            float mantle=Ease(1.46f,0,v);
            float roll=Sin(1.71f*u-.74f*v);
            float sweep=v-.22f*u+.173f*roll-.11f*Sin(2.67f*v+.83f*u);
            float pitch=c.Limb?5.6f:9.7f;
            float length=5.22f*u+.79f*Sin(2.3f*v+.52f*u)+.54f*Cos(2.4f*u);
            float quill=pitch*sweep+.74f*Sin(length*.5f);
            float barb=.89f,flute=1.26f;
            // Different families direct the rows themselves. Extending
            // a path carries the same sweep and spacing down the flank.
            switch(art.Family)
            {
                case Aspect.Fire:
                    quill+=.74f*k*Sin(3.36f*u-1.7f*v);
                    length*=1+k*.11f;
                    if(art.Path==AspectBranch.Phoenix){length*=1-.39f*p;quill+=p*(1.65f*u+roll);}
                    if(art.Path==AspectBranch.Caldera){quill*=1-.28f*p;flute-=.71f*p;}
                    break;
                case Aspect.Frost:
                    quill+=k*1.14f*u;flute+=.62f*k;
                    if(art.Path==AspectBranch.Glacier)quill*=1-.26f*p;
                    if(art.Path==AspectBranch.Snowfall){barb+=p*.72f;length*=1-.21f*p;}
                    break;
                case Aspect.Bloom:
                    quill*=1-.22f*k;
                    quill+=k*.81f*Sin(2.67f*u+.82f*v);
                    if(art.Path==AspectBranch.Orchard){length*=1+.21f*p;flute-=.6f*p;}
                    if(art.Path==AspectBranch.Briar)quill+=p*1.33f*Sin(2.4f*v-2.2f*u);
                    break;
                case Aspect.Storm:
                    quill-=k*(.97f*Cos(3.2f*u+v)+u*1.24f);
                    if(art.Path==AspectBranch.Tempest){length+=p*1.38f*Sin(u*2+v*3);quill*=1-.31f*p;}
                    if(art.Path==AspectBranch.Lightning)quill+=p*2.35f*Abs(Sin(u*2.52f+v*.74f));
                    break;
                case Aspect.Moon:
                    length*=1-.18f*k;quill*=1-.21f*k;
                    if(art.Path==AspectBranch.Aurora){length*=1-.56f*p;quill+=p*1.16f*Sin(2*u-v);}
                    if(art.Path==AspectBranch.Eclipse){quill-=p*(1.53f*u+1.2f*Cos(v*2.43f+u));flute+=.91f*p;}
                    break;
                default:
                    quill+=k*Sin(2.7f*v+1.37f*u);flute-=.54f*k;
                    if(art.Path==AspectBranch.Daybreak){quill*=1-.29f*p;barb+=p*.67f;}
                    if(art.Path==AspectBranch.Starfall){length*=1-.58f*p;flute+=p*1.3f;}
                    break;
            }
            float shaft=NapLine(quill);
            float web=NapWave(quill);
            float edge=length+flute*(1-web)+.87f*Sin(.5f*quill);
            float shingle=NapWave(edge);
            float lip=NapLine(edge-1.18f);
            float striae=NapWave(length*barb+2.89f*(1-web));
            float tip=lip*(.42f+.58f*web);
            float open=art.At(.23f*mantle+.41f*lip+.36f*web);
            float rise=.04f+.046f*shaft+.044f*shingle+.041f*tip;
            float tone=.21f+.16f*web+.15f*shingle+.071f*striae;
            float glint=.19f*shaft;
            Color color;
            switch(art.Family)
            {
                case Aspect.Fire:
                {
                    float fire=NapLine(quill+.67f*Sin(1.7f*length));
                    float feather=fire*(.57f+.43f*shingle);
                    rise+=k*(.079f*feather+.055f*lip);
                    color=art.Paint(tone+.33f*fire+.18f*tip);
                    glint+=.65f*feather;
                    if(art.Path==AspectBranch.Phoenix)
                    {
                        float stream=NapLine(edge+.92f*Sin(quill))*web;
                        rise+=open*(.103f*stream+.068f*mantle*tip);
                        color=Mix(color,art.Paint(.21f+.22f*striae+.52f*lip+.14f*stream),open);
                        glint=Lerp(glint,.88f*lip,open);
                    }
                    else if(art.Path==AspectBranch.Caldera)
                    {
                        float hot=NapLine(quill+.48f*Sin(edge))*NapWave(edge+.72f);
                        float plate=Ease(.04f,.73f,shingle);
                        rise=Lerp(rise,.032f+.105f*plate+.04f*lip-.045f*hot,open);
                        color=Mix(color,art.Paint(.08f+.21f*plate+.78f*hot+.28f*lip),open);
                        glint=Lerp(glint,Max(hot,.41f*lip),open);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float ice=1-Abs(Sin(.5f*quill));
                    rise+=k*ice*(.037f+.075f*shingle);
                    glint+=.47f*ice;
                    color=art.Paint(tone+.28f*ice+.16f*lip);
                    if(art.Path==AspectBranch.Glacier)
                    {
                        float prism=ice*(1-Abs(Sin(.5f*edge)));
                        rise+=open*(.097f*prism+.053f*tip);
                        color=Mix(color,art.Paint(.18f+.45f*ice+.29f*prism+.13f*striae),open);
                        glint+=open*.29f*prism;
                    }
                    else if(art.Path==AspectBranch.Snowfall)
                    {
                        float lace=NapLine(barb*length+3.95f*(1-web));
                        float barbLight=.47f*web+.26f*lace+.17f*lip+.10f*shaft;
                        // Map the gorget along the fitted throat, independent
                        // of neck length. The face keeps its white cap.
                        float gorget=c.Neck*Ease(0,.037f,c.Arc)*(1-Ease(.158f,.247f,c.Arc));
                        float shadow=c.Limb?Ease(.055f,.275f,c.Along):gorget;
                        float blue=c.Limb?.026f+.096f*barbLight:.118f+.174f*barbLight+.057f*(1-Cos(v));
                        float pearl=.72f+.263f*barbLight+.064f*mantle;
                        float loft=(.08f+.064f*shaft+.074f*lace+.042f*lip)*(1-.78f*shadow);
                        loft*=1-.68f*c.Neck*(1-Ease(.23f,.44f,c.Arc));
                        rise=Lerp(rise,loft,open);
                        color=Mix(color,art.Paint(Lerp(pearl,blue,shadow)),open);
                        glint=Lerp(glint,.43f*lace*(1-.78f*shadow),open);
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float vein=NapLine(length+.94f*Sin(2*quill)+2.18f*(1-web));
                    rise+=k*(.067f*vein+.034f*shingle);
                    glint*=.61f;
                    var leaf=Mix(Hex(0x113b33),Hex(0xa4ca4e),.16f*shaft+.37f*shingle+.32f*vein+.21f*lip);
                    color=leaf;
                    if(art.Path==AspectBranch.Orchard)
                    {
                        float rose=NapWave(.5f*length+.87f*v-1.6f*web);
                        float bloom=Ease(.83f-.39f*p,.97f,rose);
                        float petal=NapWave(edge-.72f*Sin(2*quill));
                        rise+=open*bloom*(.096f*lip+.057f*(1-petal));
                        color=Mix(leaf,art.Paint(.23f+.41f*lip+.29f*petal+.14f*vein),open*bloom);
                        glint+=.44f*open*bloom*lip;
                    }
                    else if(art.Path==AspectBranch.Briar)
                    {
                        float thorn=NapLine(edge+2*web)*NapWave(1.74f*quill);
                        rise=Lerp(rise,.032f+.077f*shaft+.05f*shingle+.188f*thorn,open);
                        color=Mix(color,art.Paint(.16f+.31f*vein+.49f*thorn+.11f*shaft),open);
                        glint+=open*.23f*thorn;
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    float gust=NapLine(edge-.93f*Sin(quill+.8f));
                    rise+=k*(.089f*gust+.039f*web);
                    color=art.Paint(tone+.29f*gust+.12f*web);
                    glint+=.35f*gust;
                    if(art.Path==AspectBranch.Tempest)
                    {
                        float curl=NapWave(quill+1.86f*Sin(length+.68f*quill));
                        rise=Lerp(rise,.075f+.118f*curl+.111f*lip,open);
                        color=Mix(color,art.Paint(.16f+.38f*curl+.4f*lip+.09f*striae),open);
                        glint+=open*.3f*lip;
                    }
                    else if(art.Path==AspectBranch.Lightning)
                    {
                        float spark=Max(shaft,.81f*NapLine(quill+3.8f*shingle));
                        rise+=open*(.032f*shaft+.059f*spark*lip);
                        color=Mix(color,art.Paint(.086f+.18f*shingle+.76f*spark),open);
                        glint=Lerp(glint,spark,open);
                    }
                    break;
                }
                case Aspect.Moon:
                {
                    float pearl=NapLine(edge+.94f*web);
                    rise+=k*(.058f*lip-.038f*pearl);
                    color=art.Paint(tone+.39f*lip+.11f*pearl);
                    glint+=.48f*lip;
                    if(art.Path==AspectBranch.Aurora)
                    {
                        float curtain=NapWave(.47f*quill+1.2f*roll);
                        rise=Lerp(rise,.032f+.089f*web+.056f*lip+.037f*curtain,open);
                        var tint=Mix(Hex(0x5d5b95),Hex(0x92e6cf),.63f*curtain+.34f*web);
                        color=Mix(color,Mix(tint,Hex(0xf9e7ff),.51f*lip+.21f*shaft),open);
                        glint=Lerp(glint,.38f*lip+.25f*web,open);
                    }
                    else if(art.Path==AspectBranch.Eclipse)
                    {
                        float hook=NapLine(edge+1.41f*Sin(quill));
                        rise=Lerp(rise,.042f+.086f*web+.128f*hook,open);
                        color=Mix(color,art.Paint(.037f+.11f*web+.56f*hook+.15f*lip),open);
                        glint=Lerp(glint,.67f*hook,open);
                    }
                    break;
                }
                default:
                {
                    float gold=NapLine(quill+1.14f*shingle);
                    rise+=k*(.047f*gold+.067f*lip);
                    color=art.Paint(tone+.28f*lip+.18f*gold);
                    glint+=.49f*gold;
                    if(art.Path==AspectBranch.Daybreak)
                    {
                        float pleat=NapWave(quill*1.44f+1.67f*shingle);
                        rise+=open*(.071f*pleat+.054f*mantle*lip);
                        color=Mix(color,art.Paint(.17f+.57f*lip+.24f*pleat+.13f*web),open);
                        glint=Lerp(glint,.33f*pleat+.33f*lip,open);
                    }
                    else if(art.Path==AspectBranch.Starfall)
                    {
                        float trail=NapLine(quill+.4f*roll);
                        float flash=trail*NapWave(edge-.66f);
                        rise=Lerp(rise,.046f+.088f*trail+.064f*flash+.028f*shingle,open);
                        color=Mix(color,art.Paint(.097f+.15f*shingle+.33f*trail+.47f*flash),open);
                        glint=Lerp(glint,.24f*trail+.75f*flash,open);
                    }
                    break;
                }
            }
            if(c.Jewel>0)
            {
                float flash=c.Jewel*NapLine(.57f*quill+length)*web;
                rise+=.028f*flash;
                glint+=.31f*flash;
                color=Mix(color,art.Light,.31f*flash);
            }
            return new CoatSample(RaisedNap(rise),color,Clamp01(glint));
        }
    }
}
