using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Rounded ridges, broad troughs and an occasional sharp lip. Use the
        // same curve for pigment and relief so a highlight can turn with it.
        static float CrestLine(float phase,float width)
        {
            float x=(1-Cos(phase))*width;
            return 1/(1+x*x);
        }

        // On sleek skin the outline is pulled into continuous membranes.
        // Their keels and returning edges are sections of the same sheet.
        static CoatContour LiquidContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V);
            float keel=MantleBell(v,0,.87f),wrap=Ease(2.29f,.8f,v);
            float flank=MantleBell(v,1.25f,.88f);
            float h;
            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // One long jet separates into two high, laid-back edges.
                    float fin=MantleRake(t,.705f-.13f*v,.52f,.096f);
                    float split=MantleBell(v,.38f*fin,.49f);
                    float wake=MantleBell(v,.83f+1.07f*(1-t),.34f)*MantleBell(t,.66f,.42f);
                    h=fin*(.79f*split+.22f*wrap)+.35f*wake;
                    return new CoatContour(h,.33f*h,.82f*split*fin+wake);
                }
                case AspectBranch.Caldera:
                {
                    // The cooled edge rolls outward around the sunken pool.
                    float x=(t-.47f)*4.25f,y=v*.93f;
                    float shore=Sqrt(x*x+y*y)+.055f*Cos(12*y+3*x);
                    float lip=MantleRake(shore,.69f,.31f,.68f);
                    h=.48f*lip+.12f*MantleBell(shore,1,1.2f);
                    return new CoatContour(h,.15f*x*lip,MantleBell(shore,.41f,.34f));
                }
                case AspectBranch.Glacier:
                {
                    float u=t+.082f*v;
                    float ledge=Min(Ease(.19f,.34f,u),Ease(.78f,.73f,u));
                    float slab=ledge*(.33f+.39f*InverseLerp(.31f,.73f,u)-.15f*MantlePeak(u,.51f,.058f));
                    float seam=MantlePeak(v,.28f+.32f*Cos(t*7),.68f);
                    h=slab*(.79f*keel+.42f*seam+.28f*wrap);
                    return new CoatContour(h,.12f*h,seam*ledge);
                }
                case AspectBranch.Snowfall:
                {
                    float drift=MantleRake(t,.33f+.045f*v,.26f,.48f);
                    float hem=MantleBell(v,1.44f+.33f*Cos(23*t),.58f);
                    h=.46f*drift*wrap+.33f*hem*MantleBank(t,.5f,.46f);
                    return new CoatContour(h,.12f*h,.47f*hem*drift);
                }
                case AspectBranch.Orchard:
                {
                    // Two cupped corollas. Each petal rises out of a throat
                    // and turns away from the center, trailing under the ribs.
                    float Cup(float center,float offset,float span,float twist)
                    {
                        float x=(t-center)/span,y=v-offset;
                        float vein=Cos(5*Atan2(y,x)+twist);
                        float r=Sqrt(x*x+y*y);
                        return MantleRake(r,.62f+.125f*vein,.57f,.56f)*(.86f+.14f*vein);
                    }
                    float front=Cup(.34f,.14f,.218f,0);
                    float rear=Cup(.654f,.62f,.205f,1.7f);
                    h=.7f*front+.54f*rear;
                    return new CoatContour(h,.71f*(front*(t-.34f)+rear*(t-.654f)),front+rear);
                }
                case AspectBranch.Briar:
                {
                    float rake=t+.088f*Sin(3.7f*v);
                    float teeth=Max(MantlePeak(rake,.258f,.119f),.72f*MantlePeak(rake,.41f,.09f));
                    teeth=Max(teeth,Max(1.2f*MantlePeak(rake,.63f,.147f),.58f*MantlePeak(rake,.8f,.089f)));
                    float cord=MantleBell(v,.54f+.51f*Sin(10*t),.38f);
                    h=.66f*teeth*teeth*(.76f*keel+.24f*wrap)+.17f*cord;
                    return new CoatContour(h,-.44f*h*h,teeth*cord);
                }
                case AspectBranch.Tempest:
                {
                    // The two sides roll past one another toward the eye.
                    float swirl=t+.099f*Sin(2.9f*c.V+8*t);
                    float breaker=MantleRake(swirl,.55f,.31f,.24f);
                    float curl=MantleBell(v,.42f+.51f*Cos(7*t),.62f);
                    h=breaker*(.42f*wrap+.39f*curl)+.21f*flank*MantleBell(t,.46f,.4f);
                    return new CoatContour(h,.29f*h*Cos(3*c.V+7*t),breaker*curl);
                }
                case AspectBranch.Lightning:
                {
                    float fold=.063f*Abs(Sin(v*4));
                    float flash=MantlePeak(t,.44f-fold,.145f);
                    float fork=MantlePeak(t,.57f+fold,.09f);
                    float barb=MantlePeak(v,Abs(3*t-1.23f),.42f);
                    h=Max(.36f*flash,.27f*fork)*(.58f*keel+.42f*wrap)+.09f*barb;
                    return new CoatContour(h,-.18f*h,.29f*(flash+fork+barb));
                }
                case AspectBranch.Aurora:
                {
                    // The fabric narrows where it folds away from the spine.
                    float ribbon=MantleBell(c.V,.47f*Sin(13*t+.25f),.51f);
                    float trail=MantleBell(v,1.04f+.32f*Sin(12*t),.42f);
                    float billow=MantleRake(t,.71f,.65f,.24f);
                    h=billow*(.14f*wrap+.62f*ribbon+.31f*trail);
                    return new CoatContour(h,.29f*h,billow*(ribbon+.61f*trail));
                }
                case AspectBranch.Eclipse:
                {
                    float shade=MantleRake(t,.23f,.17f,.54f);
                    float lobe=MantleBell(v,.21f+2.12f*t,.47f);
                    float scallop=.5f+.5f*Cos(34*t-4*v);
                    h=.61f*keel*shade+lobe*(.21f+.46f*scallop)*Ease(.98f,.72f,t);
                    return new CoatContour(h,.31f*h,.59f*scallop*lobe);
                }
                case AspectBranch.Daybreak:
                {
                    float rays=Pow(.5f+.5f*Cos(v*10+6*t-2),2);
                    float fan=MantleRake(t,.305f+.159f*v,.22f,.08f);
                    h=fan*(.41f+.45f*rays)*wrap;
                    return new CoatContour(h,-.19f*fan,fan*rays);
                }
                case AspectBranch.Starfall:
                {
                    float head=MantleRake(t,.65f,.128f,.29f);
                    float line=MantleBell(v,.19f+.76f*(1-t),.26f);
                    float rail=MantleRake(t,.37f,.14f,.51f);
                    h=.65f*head*keel+.32f*rail*line+.25f*flank*MantleRake(t,.29f,.14f,.5f);
                    return new CoatContour(h,.3f*h,head*keel+line*rail);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                    float f=t-.077f*Sin(3*v);
                    float flame=MantleRake(f,.34f,.185f,.08f)+1.35f*MantleRake(f,.53f,.17f,.082f)
                        +.74f*MantleRake(f,.72f,.149f,.09f);
                    h=flame*(.38f*keel+.17f*wrap);
                    return new CoatContour(h,.41f*h*h,flame*keel);
                case Aspect.Frost:
                    float blade=MantlePeak(t,.42f,.36f);
                    float strake=MantlePeak(v,.59f+.22f*Sin(6*t),.39f);
                    h=blade*(.72f*MantlePeak(v,0,.71f)+.41f*strake)+.13f*flank;
                    return new CoatContour(h,.14f*h,blade*(keel+strake));
                case Aspect.Bloom:
                    float leaf=MantleRake(t,.558f-.25f*v,.28f,.29f);
                    float edge=MantleRake(t,.745f-.17f*v,.26f,.095f);
                    h=(.55f*leaf+.29f*edge)*wrap+.18f*flank*Sin(PI*t);
                    return new CoatContour(h,.18f*edge,edge*wrap);
                case Aspect.Storm:
                    float gust=t+.084f*v;
                    float fold=MantleRake(gust,.45f,.32f,.125f)+.82f*MantleRake(gust,.77f,.25f,.094f);
                    h=fold*(.37f*keel+.26f*wrap);
                    return new CoatContour(h,.31f*h,fold*wrap);
                case Aspect.Moon:
                    float arc=MantleBell(t,.51f,.417f);
                    float rim=MantleBell(v,.32f+1.4f*(1-arc),.54f);
                    h=arc*(.26f*wrap+.43f*rim);
                    return new CoatContour(h,0,rim*arc);
                default:
                    float disk=MantleRake(t,.352f+.07f*Cos(5*v),.262f,.131f);
                    float flare=MantleBell(v,.87f+.57f*Sin(7*t),.26f);
                    h=.63f*disk*wrap+.26f*flare*MantleBell(t,.39f,.38f);
                    return new CoatContour(h,-.13f*h,disk*wrap);
            }
        }

        static CoatSample LiquidSurface(CoatSite c,SurfaceArt a)
        {
            float u=c.U,v=Abs(c.V),h=Cos(v);
            float k=a.Strength,p=a.Power;
            float ridge=c.Limb?4:10;
            float sweep=Sin(2.4f*u-2*h)+.51f*Cos(3*u+4*h);
            float back=Ease(.31f,1,h);
            float x=ridge*v+1.43f*sweep+.8f*Sin(4*v+u);
            float y=3.3f*u-5*h;
            float vein=CrestLine(x,2.7f);
            float flow=.5f+.5f*Cos(x-.92f);
            float tide=Cos(2*u-3*h);
            float cut=.5f+.5f*Cos(y+.7f*sweep);
            float height=0,tone=0,spark=0;
            switch(a.Family)
            {
                case Aspect.Fire:
                    // Split the river of molten pigment as it crests a rib.
                    float fork=CrestLine(x+Sin(y)*1.9f,3)*Ease(-.3f,1,tide)*k;
                    height=.065f*flow+.075f*vein+.078f*fork;
                    tone=.14f+.28f*flow+.48f*vein+.32f*fork;
                    spark=vein+.54f*fork;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        float flare=CrestLine(ridge*(v+.32f*Sin(1.72f*u+2*h))+.91f*y,2);
                        float tip=Pow(cut,3);
                        height=Lerp(height,.044f*flow+flare*(.1f+.21f*tip)+back*tip*.16f,p);
                        tone=Lerp(tone,.24f+flare*(.43f+.28f*cut)+.13f*tide,p);
                        spark=Lerp(spark,flare*cut+.24f*vein,p);
                    }
                    else if(a.Path==AspectBranch.Caldera)
                    {
                        float shore=Abs(Sin(x*.53f+.55f*tide)+.68f*Cos(y));
                        float bank=Ease(.08f,.48f,shore);
                        float rim=Ease(.9f,.29f,shore);
                        height=Lerp(height,.113f*bank+.131f*rim*bank-.018f,p);
                        tone=Lerp(tone,.07f+.9f*(1-bank)+.13f*rim+.04f*cut,p);
                        spark=Lerp(spark,1-bank,p);
                    }
                    break;
                case Aspect.Frost:
                    // The waterline freezes into knife-edged parallel strakes.
                    float rime=1-Abs(Sin(.5f*(ridge*v+.4f*sweep+1.6f*u)));
                    float ice=Pow(rime,2);
                    height=.023f+.161f*ice;
                    tone=.32f+.44f*rime+.19f*cut;
                    spark=ice;
                    if(a.Path==AspectBranch.Glacier)
                    {
                        float keel=Max(0,1-Abs(v-.43f+.183f*Sin(2*u))*3);
                        float sail=Ease(-.9f,.7f,tide)*keel;
                        height=Lerp(height,.21f*ice+.32f*sail+.024f*cut,p);
                        tone=Lerp(tone,.16f+.53f*rime+.36f*sail+.11f*Sign(Sin(x)),p);
                        spark=Lerp(spark,ice+.42f*sail,p);
                    }
                    else if(a.Path==AspectBranch.Snowfall)
                    {
                        float lace=Pow(.5f+.5f*Cos(2*y+2.1f*Abs(Sin(x))),3);
                        float pad=Ease(-.68f,.61f,Cos(x*.5f-1.2f*sweep));
                        height=Lerp(height,.117f*pad+.071f*lace+.049f*vein,p);
                        tone=Lerp(tone,.36f+.32f*pad+.32f*lace+.13f*vein,p);
                        spark=Lerp(spark,.64f*lace,p);
                    }
                    break;
                case Aspect.Bloom:
                    // A submerged branching midrib and the two curled edges
                    // of a leaf share one supple sheet.
                    float runner=CrestLine(x-1.4f*Sin(2*u),2.3f);
                    float blade=flow*Ease(-.92f,.64f,tide);
                    float stem=CrestLine(x+1.7f*Abs(Sin(y)),3.3f);
                    height=.054f*blade+.105f*runner+.046f*stem;
                    tone=.14f+.28f*blade+.37f*runner+.18f*stem;
                    spark=.34f*runner;
                    if(a.Path==AspectBranch.Orchard)
                    {
                        float bud=Pow(cut,3)*flow;
                        float heart=Ease(.69f,.97f,bud);
                        float petal=Ease(.07f,.49f,bud)*(1-.51f*heart);
                        float veinlet=Cos(3*x)*petal;
                        // Green cane on a limb gives way to a waxy corolla
                        // around the trunk. Fine red veins follow its folds.
                        var cane=Mix(Hex(0x53602a),Hex(0xb3c45b),.32f+.26f*runner+.47f*flow);
                        var seam=Ease(.83f,.99f,stem)+.39f*Ease(.52f,.93f,runner);
                        var silk=Mix(Hex(0xfff1dc),Hex(0xffb6bb),.29f+.54f*tide-.19f*petal);
                        var petalColor=Mix(silk,Hex(0x94173d),.58f*seam);
                        var flower=c.Limb?Mix(cane,Hex(0x702041),.83f*Ease(.26f,.01f,Min(c.Along,1-c.Along))):
                            Mix(petalColor,Hex(0xffcd60),.63f*heart);
                        var young=Mix(Hex(0x103f34),Hex(0x97cc51),.65f*runner+.35f*flow);
                        return new CoatSample(height+p*petal*(.171f+.037f*veinlet),
                            Mix(young,flower,p),spark+heart*p);
                    }
                    if(a.Path==AspectBranch.Briar)
                    {
                        float hook=Pow(CrestLine(x+1.32f*Sin(y),3)*cut,2);
                        height=Lerp(height,.125f*runner+.062f*stem+.25f*hook,p);
                        tone=Lerp(tone,.13f+.28f*runner+.31f*stem+.47f*hook,p);
                    }
                    break;
                case Aspect.Storm:
                    float wind=x+.66f*Sin(x+u)+1.59f*Sin(y);
                    float lip=CrestLine(wind,1.5f);
                    height=.129f*lip+.056f*cut;
                    spark=CrestLine(wind-.8f,4);
                    tone=.19f+.38f*lip+.29f*spark;
                    if(a.Path==AspectBranch.Tempest)
                    {
                        float wave=ridge*.625f*v+3.6f*u+1.71f*sweep;
                        float curl=CrestLine(wave+1.45f*Sin(wave-.78f),1.2f);
                        height=Lerp(height,(.21f+.08f*back)*curl+.042f*flow,p);
                        tone=Lerp(tone,.15f+.45f*curl+.24f*CrestLine(wave+1,4),p);
                        spark=Lerp(spark,.61f*curl,p);
                    }
                    else if(a.Path==AspectBranch.Lightning)
                    {
                        float bolt=x+2.73f*Abs(Sin(3.9f*u+2*h));
                        float hot=Max(CrestLine(bolt,5),CrestLine(bolt-2.2f*cut,7)*cut);
                        height=Lerp(height,.09f*hot+.044f*lip,p);
                        float current=Pow(hot,4);
                        tone=Lerp(tone,.09f+.84f*current+.19f*flow,p);
                        spark=Lerp(spark,current,p);
                    }
                    break;
                case Aspect.Moon:
                    float pool=.5f+.5f*Cos(.5f*x-1.73f*tide);
                    height=.093f*pool+.025f*vein;
                    tone=.2f+.42f*pool+.16f*vein;
                    spark=flow*pool;
                    if(a.Path==AspectBranch.Aurora)
                    {
                        float ribbon=CrestLine(x-.63f*Sin(y),.93f);
                        height=Lerp(height,.137f*ribbon+.071f*pool*flow,p);
                        tone=Lerp(tone,.19f+.49f*ribbon+.26f*vein,p);
                        spark=Lerp(spark,.76f*ribbon,p);
                    }
                    else if(a.Path==AspectBranch.Eclipse)
                    {
                        float silk=x+1.35f*Cos(x*.5f-y*.3f)+1.7f*Sin(.84f*y);
                        float coil=CrestLine(silk,.98f);
                        float thread=CrestLine(silk+1.27f,5);
                        height=Lerp(height,.186f*coil+.041f*thread,p);
                        tone=Lerp(tone,.036f+.29f*coil+.52f*thread,p);
                        spark=Lerp(spark,thread,p);
                    }
                    break;
                default:
                    float ray=CrestLine(x*.75f-.41f*u,2);
                    height=.094f*ray+.051f*flow;
                    tone=.22f+.44f*ray+.26f*flow;
                    spark=ray;
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        float fan=Cos(ridge*v+3.72f*Cos(.92f*u-3*h));
                        float silk=Pow(.5f+.5f*fan,2);
                        height=Lerp(height,.071f*flow+(.123f+.09f*cut)*silk,p);
                        tone=Lerp(tone,.19f+.45f*silk+.24f*cut,p);
                        spark=Lerp(spark,silk,p);
                    }
                    else if(a.Path==AspectBranch.Starfall)
                    {
                        float streak=CrestLine(x-.73f*sweep,5);
                        float bead=Pow(cut,4)*streak;
                        height=Lerp(height,.081f*streak+.134f*bead,p);
                        tone=Lerp(tone,.043f+.145f*flow+.61f*streak+.52f*bead,p);
                        spark=Lerp(spark,streak+bead,p);
                    }
                    break;
            }
            // A hairline caustic rides the trailing side of a wave.
            float wake=CrestLine(2*x+.86f*Sin(y)+.41f*Cos(3*u),3.74f);
            float foam=Ease(.21f,.86f,flow)*wake;
            height+=.027f*foam;
            tone+=.18f*foam-.059f*flow;
            spark+=.32f*foam;
            return new CoatSample(height,a.Paint(tone),spark);
        }

        // Thick hide bends into heavy gathered folds. A fold is indexed by
        // its crossing at the spine, then turns toward the chest or hip.
        // Bloom has a living network of roots in place of these folds.
        static CoatContour HideContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),u=t+.087f*Sin(v*2.5f);
            float shoulder=Ease(2.3f,.43f,v),top=MantleBell(v,0,1.11f);
            float side=MantleBell(v,1.24f,.89f);
            float h;
            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // Heat lifts the backs of three broad, overlapping pleats.
                    float s=t-.053f*Sin(6*v);
                    float curl=MantleRake(s,.315f,.235f,.06f)+
                        1.4f*MantleRake(s,.55f,.22f,.088f)+.94f*MantleRake(s,.76f,.18f,.053f);
                    h=curl*(.24f*top+.31f*shoulder);
                    return new CoatContour(h,.31f*h,top*curl);
                }
                case AspectBranch.Caldera:
                {
                    float bank=MantleBank(u,.51f,.355f,.59f);
                    float pit=MantleBank(u,.523f,.167f,.51f)*MantleBell(v,0,.76f);
                    float scarp=bank*(1-.79f*pit);
                    h=.58f*scarp*(.64f*top+.36f*shoulder);
                    return new CoatContour(h,(t-.5f)*h*.63f,pit);
                }
                case AspectBranch.Glacier:
                {
                    float glacier=Max(.77f*MantleBank(u,.38f,.16f,.64f),
                        MantleBank(u,.618f,.12f,.37f));
                    float strata=Max(MantlePeak(v,0,1.12f),.7f*MantlePeak(v,.83f,.68f));
                    h=glacier*(.64f*strata+.14f*shoulder);
                    return new CoatContour(h,-.22f*h,glacier*strata);
                }
                case AspectBranch.Snowfall:
                {
                    float muff=MantleBell(t,.26f+.05f*v,.218f);
                    float train=MantleRake(t,.72f,.32f,.185f);
                    h=(.54f*muff+.42f*train)*shoulder+.28f*side*MantleBell(u,.46f,.38f);
                    return new CoatContour(h,.13f*train,.54f*muff*shoulder);
                }
                case AspectBranch.Tempest:
                {
                    float roll=t+.12f*Sin(2*c.V+.5f);
                    float bank=MantleBank(roll,.558f,.27f,.38f);
                    float curl=.5f+.5f*Sin(18*t+3.6f*c.V);
                    h=bank*(.36f+.27f*curl)*shoulder+.24f*MantleBell(roll,.32f,.26f)*side;
                    return new CoatContour(h,.25f*h*Sin(c.V*2),curl*bank*shoulder);
                }
                case AspectBranch.Lightning:
                {
                    float s=t-.082f*Abs(Sin(4*v));
                    float rift=MantlePeak(s,.289f,.142f);
                    float fork=Max(MantlePeak(s,.48f,.102f),MantlePeak(s,.64f,.077f));
                    h=Max(.85f*rift,.43f*fork)*shoulder;
                    return new CoatContour(h,-.22f*h,rift+fork);
                }
                case AspectBranch.Aurora:
                {
                    float ribbon=MantleBell(v,.53f+.48f*Cos(12*t),.55f);
                    float sheet=MantleRake(t,.711f,.6f,.255f);
                    h=sheet*(.57f*ribbon+.21f*shoulder);
                    return new CoatContour(h,.25f*h,sheet*ribbon);
                }
                case AspectBranch.Eclipse:
                {
                    // The high collar sinks in three irregular, scalloped
                    // points, drawn down the ribs like a heavy velvet train.
                    float veil=MantleRake(u,.27f,.16f,.62f);
                    float hem=MantleBell(v,.9f+t-.36f*Cos(29*t),.55f);
                    h=veil*(.51f*shoulder+.4f*hem)+.21f*hem*Sin(PI*t);
                    return new CoatContour(h,.25f*h,hem*veil);
                }
                case AspectBranch.Daybreak:
                {
                    float fan=MantleRake(t,.459f-.14f*v,.24f,.19f);
                    float ribs=.5f+.5f*Cos(11*v-7*t+3);
                    h=fan*(.46f+.32f*ribs)*shoulder;
                    return new CoatContour(h,.26f*h,fan*ribs);
                }
                case AspectBranch.Starfall:
                {
                    float scar=MantleRake(t,.61f,.095f,.32f);
                    float wake=MantleRake(t,.37f,.17f,.55f)*MantleBell(v,.73f-.22f*Sin(7*t),.4f);
                    h=.72f*scar*top+.46f*wake;
                    return new CoatContour(h,-.21f*h,scar*top+wake);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                    float fissure=MantleRake(u,.42f,.22f,.093f)+.71f*MantleRake(u,.64f,.131f,.15f);
                    h=.54f*fissure*shoulder+.16f*side*MantleBell(t,.49f,.36f);
                    return new CoatContour(h,.18f*h,top*fissure);
                case Aspect.Frost:
                    float shelf=Max(MantlePeak(t+.041f*v,.51f,.276f),
                        .71f*MantlePeak(t-.039f*v,.73f,.154f));
                    float frame=Max(MantlePeak(v,0,.87f),.79f*MantlePeak(v,.94f,.49f));
                    h=.78f*frame*shelf;
                    return new CoatContour(h,-.11f*h,frame*shelf);
                case Aspect.Storm:
                    float gale=MantleRake(u,.32f,.19f,.26f)+1.19f*MantleRake(u,.682f,.214f,.126f);
                    h=gale*(.32f*shoulder+.17f*top);
                    return new CoatContour(h,.31f*h,top*gale*.62f);
                case Aspect.Moon:
                    float arch=MantleBell(t,.45f,.39f);
                    float lip=MantleBell(v,.61f+.51f*Cos(t*7),.68f);
                    h=arch*(.39f*shoulder+.23f*lip);
                    return new CoatContour(h,0,arch*lip);
                default:
                    float band=MantleRake(u,.31f,.19f,.135f)+.54f*MantleRake(u,.482f,.114f,.13f);
                    h=.69f*band*shoulder;
                    return new CoatContour(h,-.23f*h,band*shoulder);
            }
        }

        static CoatSample HideSurface(CoatSite c,SurfaceArt a)
        {
            // Opposing creases turn at the shoulder. The raised portions
            // remain connected under the belly and flex around a joint.
            float v=Abs(c.V),u=c.U,h=Cos(v),p=a.Power;
            float span=c.Limb?4.12f:6.81f;
            float line=u*span+3.52f*h+.76f*Sin(u*2.1f+4*h)+.46f*Sin(4.9f*v+2*u);
            float across=(c.Limb?5:9)*v+1.63f*Sin(1.87f*u-2*h);
            float grain=.5f+.5f*Sin(across+.45f*Cos(line));
            float fold=.5f+.5f*Cos(line+1.15f*Sin(line-.74f));
            float joint=Ease(.64f,1,Cos(line))+.72f*Ease(.71f,1,Cos(across));
            float groove=1-Clamp01(joint);
            float lip=CrestLine(line-.79f,2.2f);
            float high=Ease(-.25f,.92f,h);
            float swell=.5f+.5f*Cos(3.25f*u+3*h);
            float relief,tone,light;
            switch(a.Family)
            {
                case Aspect.Fire:
                    float hearth=CrestLine(line+.36f*Sin(across),3.1f);
                    relief=.135f*groove+.065f*lip+.052f*grain;
                    tone=.19f+.19f*grain+.56f*hearth+.12f*lip;
                    light=hearth+.13f*joint;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        float flare=across+.66f*line+1.1f*Sin(2.2f*u+h);
                        float feather=CrestLine(flare,1.48f)*(.46f+.54f*fold);
                        relief=Lerp(relief,.066f*groove+(.15f+.121f*high)*feather+.064f*lip,p);
                        tone=Lerp(tone,.24f+.52f*feather+.173f*lip,p);
                        light=Lerp(light,feather,p);
                    }
                    if(a.Path==AspectBranch.Caldera)
                    {
                        float fault=line+.83f*Abs(Sin(across+.46f*Sin(2*u)));
                        float feeder=across+2.1f*Sin(.62f*line);
                        float fissure=Clamp01(CrestLine(fault,8.3f)+
                            CrestLine(feeder,7)*(.31f+.66f*swell)+.44f*CrestLine(2*feeder+.47f*line,8)*fold);
                        relief=Lerp(relief,.164f*groove+.083f*high*lip+.05f*grain-.019f*fissure,p);
                        tone=Lerp(tone,.08f+.119f*grain+.86f*fissure,p);
                        light=Lerp(light,fissure,p);
                    }
                    break;
                case Aspect.Frost:
                    float scarp=Ease(-.72f,.73f,Sin(line+.61f*grain));
                    relief=.112f*scarp+.065f*groove+.033f*lip;
                    tone=.18f+.3f*scarp+.25f*groove+.193f*lip;
                    light=lip;
                    if(a.Path==AspectBranch.Glacier)
                    {
                        float shear=1-Abs(Sin(.5f*line+.47f*Abs(Sin(across*.5f))));
                        float face=Ease(.25f,.46f,shear);
                        relief=Lerp(relief,.121f*face+shear*(.108f+.147f*high)*(.55f+.45f*swell),p);
                        tone=Lerp(tone,.14f+.222f*face+.395f*shear+.194f*grain,p);
                        light=Lerp(light,shear*shear,p);
                    }
                    if(a.Path==AspectBranch.Snowfall)
                    {
                        float drift=.5f+.5f*Cos(line*.7f+.83f*Sin(across*.61f));
                        relief=Lerp(relief,.121f*drift+.104f*swell+.049f*grain,p);
                        tone=Lerp(tone,.41f+.27f*drift+.19f*high+.104f*swell,p);
                        light=Lerp(light,drift*.37f,p);
                    }
                    break;
                case Aspect.Storm:
                    float billow=across+1.33f*Sin(line*.65f);
                    float cloud=CrestLine(billow,1);
                    relief=.12f*cloud+.058f*fold+.078f*lip;
                    tone=.165f+.26f*fold+.29f*cloud+.136f*lip;
                    light=lip*.68f;
                    if(a.Path==AspectBranch.Tempest)
                    {
                        float wave=across*.75f+2.4f*Sin(1.74f*u+3*h);
                        float roll=CrestLine(wave+1.27f*Sin(wave+1.1f),1.6f);
                        relief=Lerp(relief,(.158f+.104f*high)*roll+.105f*swell,p);
                        tone=Lerp(tone,.158f+.32f*roll+.22f*swell+.16f*CrestLine(wave-.9f,3),p);
                        light=Lerp(light,roll*.59f,p);
                    }
                    if(a.Path==AspectBranch.Lightning)
                    {
                        float fork=across+.37f*line+1.8f*Abs(Sin(4*u+3*h));
                        float crack=Max(CrestLine(fork,5),CrestLine(line+Abs(Sin(fork)),5)*swell);
                        relief=Lerp(relief,.131f*(1-crack)*fold+.105f*groove,p);
                        tone=Lerp(tone,.059f+.159f*fold+.083f*groove+.81f*crack,p);
                        light=Lerp(light,crack,p);
                    }
                    break;
                case Aspect.Moon:
                    float pearl=.5f+.5f*Cos(.82f*line+1.4f*grain);
                    relief=.18f*pearl+.037f*lip;
                    tone=.173f+.366f*pearl+.153f*grain+.17f*lip;
                    light=pearl*.75f;
                    if(a.Path==AspectBranch.Aurora)
                    {
                        float veil=CrestLine(across-1.99f*Sin(u+2*h),.9f);
                        relief=Lerp(relief,.111f*pearl+.16f*veil,p);
                        tone=Lerp(tone,.16f+.47f*veil+.23f*pearl,p);
                        light=Lerp(light,veil,p);
                    }
                    if(a.Path==AspectBranch.Eclipse)
                    {
                        float twist=across+1.54f*Sin(.7f*line+2*h);
                        float cord=.5f+.5f*Cos(twist);
                        float edge=CrestLine(twist-1.73f,4.1f);
                        relief=Lerp(relief,.044f+.187f*cord*cord+.067f*pearl,p);
                        tone=Lerp(tone,.05f+.28f*cord+.44f*edge,p);
                        light=Lerp(light,edge,p);
                    }
                    break;
                default:
                    relief=.13f*fold+.054f*lip+.084f*groove;
                    tone=.17f+.31f*fold+.25f*groove+.25f*lip;
                    light=lip+.163f*fold;
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        float fan=CrestLine(line-.76f*across+1.67f*Sin(2*u+2*h),1.48f);
                        relief=Lerp(relief,.073f*groove+.188f*fan+.056f*fold,p);
                        tone=Lerp(tone,.23f+.48f*fan+.215f*fold,p);
                        light=Lerp(light,fan,p);
                    }
                    if(a.Path==AspectBranch.Starfall)
                    {
                        float track=CrestLine(across+1.2f*u,2.72f);
                        float wake=track*(.29f+.71f*Pow(swell,3));
                        relief=Lerp(relief,.118f*groove+.104f*fold+.068f*track,p);
                        tone=Lerp(tone,.064f+.21f*groove+.36f*track+.46f*wake,p);
                        light=Lerp(light,wake,p);
                    }
                    break;
            }
            // Tension lines fork and close around the large folds. Vary
            // the width of a crease with the amount of stretched tissue.
            float seam=across+.63f*Sin(2*u+5*h);
            float wrinkling=CrestLine(line*1.64f+1.63f*Sin(seam),2.7f);
            float gouge=Max(CrestLine(seam,3),wrinkling*grain)*(1-.77f*Clamp01(light));
            float lipLight=CrestLine(seam-.91f,4)*fold;
            relief+=.016f*lipLight-.033f*gouge;
            tone+=.136f*lipLight-.14f*gouge;
            return new CoatSample(relief,a.Paint(tone),light);
        }

        // A twig sprouts from between adjacent roots. The calyx and flower
        // open in stages, or the runner curls into a renewed row of hooks.
        void RootSprout(Vector3 root,Vector3 normal,Vector3 along,Skin bind,float size,float phase,SurfaceArt a)
        {
            var sideAxis=Vector3.Cross(normal,along).normalized;
            float p=a.Power;
            bool orchard=a.Path==AspectBranch.Orchard;
            int stage=genes.AspectBranchRank(Trait.Hide);
            float open=Ease(.38f,1,p);
            Vector3 Stem(float t)=>root+size*(along*((.43f+(orchard?0:.65f)*open)*t+.19f*Sin(3*t))+
                sideAxis*(.17f*Sin(t*4+phase))+normal*(.05f+t*(.67f+.36f*p)));
            mesh.Tube(Stem,t=>Vector2.one*(size*.13f*(1-.68f*t)),t=>Mix(Hex(0x472515),Hex(0x647133),t),
                t=>bind,Finish.Leaf,6,6);
            if(!orchard)
            {
                for(int j=0;j<1+stage/2;j++)
                {
                    float side=j==1?-1:1;
                    var joint=Stem(1-j*.31f);
                    mesh.Tube(t=>joint+size*((.72f*t-(.98f+open)*t*t)*along+side*.42f*t*t*sideAxis+
                        (.33f+.59f*p+open*(1.02f-.28f*j))*t*normal),t=>Vector2.one*((.193f+open*.13f)*size*(1-t)*(1-t*.63f)),
                        t=>a.Paint(.23f+.68f*t),t=>bind,Finish.Satin,8,6);
                }
                return;
            }
            for(int petal=0;petal<stage+2;petal++)
            {
                float yaw=2*PI*petal/(stage+2)+phase;
                var axis=along*Cos(yaw)+sideAxis*Sin(yaw);
                var side=Vector3.Cross(axis,normal);
                for(int j=0;j<=6;j++)
                {
                    int first=mesh.Count;
                    float t=j/6f,b=Pow(Clamp01(Sin(t*PI)),.56f);
                    for(int k=0;k<8;k++)
                    {
                        float x=Cos(k*PI/4),y=Sin(k*PI/4);
                        var pet=axis*(t*(.17f+.54f*p+.43f*open))+side*(x*b*(.12f+.18f*p+.15f*open))+
                            normal*((.44f+.26f*open)*t+.24f*b*(x*x-.45f)+.053f*y*b-p*.39f*t*t*t);
                        mesh.Point(Stem(1)+pet*size,a.Paint(.36f+.49f*t+.08f*x),bind,Finish.Petal,x,y,t);
                    }
                    if(j>0)mesh.Band(first-8,8);
                }
            }
            mesh.Oval(Stem(1)+normal*(.14f*size),Vector3.one*(.146f*size),Hex(0xffbc3a),bind,Finish.Gold,Quaternion.identity,7,4);
        }
    }
}
