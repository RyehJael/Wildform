using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // A large shield is a whole course of small scales turning up together.
        // Keep the turn shallow at the spine and open it into a fan on the side.
        static CoatContour ScaleContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),turn=1-Cos(v);
            float spine=MantleBell(v,0,1.29f),side=MantleBell(v,1.26f,1.07f);
            float course=t+.08f*turn-.018f*Sin(4*v);
            CoatContour Lip(float h,float rake,float glint)
            {
                h*=Ease(2.62f,1.49f,v)*(1+.055f*c.Plate);
                return new CoatContour(h,h*rake,Clamp01(glint*(1+.15f*c.Mirror)));
            }

            switch(a.Path)
            {
                case AspectBranch.Phoenix: // One rising train splits into long slotted vanes.
                {
                    float x=t-.15f*turn;
                    float split=.5f+.5f*Cos(11*v-4*turn+5*t-3);
                    float train=MantleRake(x,.59f,.54f,.086f)*(.68f+.32f*split);
                    float quill=MantleRake(x,.803f,.184f,.071f);
                    return Lip((.81f*train+.41f*quill)*(spine+.57f*side),.31f,train*split+.59f*quill);
                }
                case AspectBranch.Caldera: // Broken basalt terraces. Heat lives in the trough.
                {
                    float x=course+.021f*Cos(6*v);
                    float crust=.62f*MantleBank(x,.361f,.202f,.61f)+.39f*MantleBank(x,.764f,.157f);
                    float vent=MantleBell(x,.393f,.094f);
                    return Lip((crust-.39f*vent)*(.95f*spine+.68f*side),.04f,vent);
                }
                case AspectBranch.Glacier: // A frozen slope shears into a tall stern cliff.
                {
                    float x=t+.12f*turn;
                    float ice=Min(Ease(.09f,.74f,x),Ease(.831f,.759f,x));
                    float shelf=MantleBank(x,.505f,.192f)*MantleBell(v,.83f,.71f);
                    return Lip(.79f*ice*spine+.31f*shelf+.18f*ice*side,-.08f,shelf+ice*ice);
                }
                case AspectBranch.Snowfall: // Deep soft banks spill down into hanging scallops.
                {
                    float drift=MantleRake(course,.268f,.212f,.357f)+.84f*MantleBell(course,.738f,.246f);
                    float hem=MantleBell(v,1.13f+.17f*Cos(26*t),.47f);
                    return Lip(.51f*drift*(spine+.41f*side)+.25f*hem,.045f,.6f*hem);
                }
                case AspectBranch.Orchard:
                {
                    // Successive scales unfurl from the braid itself, with
                    // alternating tips drawn back along the water flow.
                    float row=5.15f*t+.126f*Sin(3*v)+.06f*Cos(7*v);
                    float cell=Repeat(row,1);
                    float flap=MantleRake(cell,.633f,.584f,.341f);
                    float fold=Rounded((v-.31f-.23f*Sin(4.2f*row))/.51f);
                    float offset=flap*fold*Ease(.04f,.28f,t);
                    float keel=.5f+.5f*Cos(7*v-24*t);
                    float skirt=MantleBell(v,1.95f,.42f)*MantleBell(Repeat(row+.44f,1),.42f,.39f);
                    return Lip(.101f*keel+.78f*offset+.39f*skirt,.29f+.79f*offset,.29f*offset);
                }
                case AspectBranch.Briar: // Two courses twist past one another, hooks pointing forward.
                {
                    float x=t+.09f*Sin(2.72f*v);
                    float spinelet=MantlePeak(x,.247f,.08f)+.72f*MantlePeak(x,.409f,.067f)
                        +1.17f*MantlePeak(x,.62f,.092f)+.75f*MantlePeak(x,.797f,.071f);
                    float cane=MantleBell(v,.52f-.39f*Cos(16*t-4),.58f);
                    return Lip(.62f*spinelet*(spine+.39f*side)+.156f*cane,-.23f*spinelet,.63f*spinelet);
                }
                case AspectBranch.Tempest: // A counter-current turns back on the billowing wave.
                {
                    float x=t+.148f*Sin(2.7f*v-.31f);
                    float swell=MantleBank(x,.566f,.215f,.18f);
                    float roll=MantleBell(t-.084f*Sin(3*v),.276f,.128f);
                    return Lip((.64f*swell+.37f*roll)*(spine+.57f*side),.22f*(roll-swell),.69f*swell+.47f*roll);
                }
                case AspectBranch.Lightning: // Angular faults fork around the rib cage.
                {
                    float x=t-.074f*Abs(2*Repeat(.86f*v+.5f,1)-1);
                    float flash=MantlePeak(x,.399f,.122f)+.79f*MantlePeak(x,.565f,.142f);
                    float fork=MantlePeak(t+.18f*turn,.399f,.084f)+MantlePeak(t-.14f*turn,.735f,.103f);
                    return Lip(.79f*flash*spine+.44f*fork*side,.24f,flash+fork*side);
                }
                case AspectBranch.Aurora: // Veils sweep from one flank over the spine to the other.
                {
                    float veil=MantleBell(c.V-.64f*Sin(9*t-1),0,.86f);
                    float wake=MantleBell(c.V+.79f*Sin(9*t-1),0,.57f);
                    float hem=MantleBell(v,1.19f+.341f*Cos(9*t-1),.526f);
                    float arch=MantleBell(t,.502f,.458f);
                    return Lip(arch*(.51f*veil+.25f*wake+.26f*hem)+.1f*spine,.2f,arch*(.55f*veil+wake+.43f*hem));
                }
                case AspectBranch.Eclipse: // Paired fangs at the nape. The lower row sinks like talons.
                {
                    float x=t+.038f*turn;
                    float fang=MantleRake(x,.219f,.107f,.058f)+.83f*MantleRake(x,.361f,.128f,.061f);
                    float claw=MantleRake(t-.26f*turn,.354f,.27f,.064f);
                    return Lip(.75f*fang*spine+.51f*claw*side,.31f,.68f*fang*fang+.54f*claw);
                }
                case AspectBranch.Daybreak: // Each ray opens farther away from the previous one.
                {
                    float x=t-.086f*turn;
                    float fan=.31f*MantleBell(x,.187f,.121f)+.57f*MantleBell(x,.342f,.117f)
                        +.8f*MantleBell(x,.51f,.144f);
                    return Lip(fan*(spine+.6f*side),.27f*Sin((x-.284f)*7),fan);
                }
                case AspectBranch.Starfall: // Long, narrowing wakes follow a bright impact at the hip.
                {
                    float track=MantleRake(t-.076f*turn,.683f,.428f,.102f);
                    float rim=MantleBell(v,.23f+2.32f*Abs(t-.683f),.398f);
                    float trail=MantleBell(v,.36f+1.58f*t,.391f)*MantleBell(t,.586f,.421f);
                    return Lip(track*(.5f*spine+.36f*rim)+.35f*trail,-.17f,track*rim+.63f*track*track+trail);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float x=course+.046f*Sin(5*v+.8f);
                    float blaze=.53f*MantleRake(x,.328f,.175f,.063f)+.79f*MantleRake(x,.548f,.224f,.073f)
                        +.41f*MantleRake(x,.704f,.144f,.052f)+.34f*MantleRake(x,.879f,.154f,.06f);
                    return Lip(blaze*(spine+.51f*side),.25f,blaze);
                }
                case Aspect.Frost:
                {
                    float x=t+.109f*v;
                    float keel=.78f*MantlePeak(x,.346f,.228f)+.56f*MantlePeak(x,.631f,.181f)
                        +.34f*MantlePeak(x,.835f,.115f);
                    return Lip(keel*(spine+.43f*side),-.095f,keel);
                }
                case Aspect.Bloom:
                {
                    float x=t-.091f*turn;
                    float leaf=.68f*MantleRake(x,.314f,.207f,.138f)+.59f*MantleRake(x,.619f,.258f,.095f);
                    float rib=MantleBell(v,.17f+.53f*Sin(10*x),.53f);
                    return Lip(leaf*(spine+.58f*side+.22f*rib),.21f,leaf*rib);
                }
                case Aspect.Storm:
                {
                    float x=t-.174f*turn;
                    float gust=.48f*MantleRake(x,.171f,.086f,.309f)+.68f*MantleRake(x,.568f,.108f,.338f);
                    return Lip(gust*(spine+.63f*side),-.22f,gust);
                }
                case Aspect.Moon:
                {
                    float cup=MantleRake(course,.182f,.109f,.318f)+MantleRake(course,.804f,.236f,.092f);
                    float rim=MantleBell(v,.48f+.6f*Sin(3.2f*t),.43f);
                    return Lip(.696f*cup*spine+.32f*rim,.215f*Cos(PI*t),.55f*rim+.44f*cup);
                }
                default: // Sun. A single coronet flares around the shoulders.
                {
                    float frill=MantleBank(t-.148f*turn,.364f,.176f,.176f);
                    float rib=.5f+.5f*Cos(12*v);
                    return Lip(frill*(.62f+.17f*rib)*(spine+.79f*side),.09f,frill*rib);
                }
            }
        }

        // A course runs continuously under the next one. Bend its border
        // around a keel, stagger the keels half a width on the next row,
        // then turn the upper lip back into the underlying skin.
        static CoatSample ScaleSurface(CoatSite c,SurfaceArt a)
        {
            float u=c.U, v=Abs(c.V);
            float k=a.Strength, p=a.Power;
            float crest=Ease(1.56f,.05f,v);
            float arc=Sin(v), back=Cos(v);
            float sweep=Sin(u*1.77f-2.4f*v+.55f*Sin(u+v));
            float y=u+.22f*back-.13f*Cos(2*v)+.086f*sweep;
            float x=v+.116f*arc*Sin(1.54f*u-3*v);
            float length=.87f, width=.72f, lap=.36f;
            // Bend the entire course before cutting the individual scales.
            // Higher ranks alter how the plate sits, curls and divides.
            switch(a.Family)
            {
                case Aspect.Fire:
                    x+=.104f*k*Sin(4*u+2*v);
                    length+=.17f*k;
                    lap+=.14f*k;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        length+=.48f*p; x+=.21f*p*y; lap+=.16f*p;
                    }
                    if(a.Path==AspectBranch.Caldera)
                    {
                        width+=.37f*p; length-=.26f*p; lap-=.27f*p;
                    }
                    break;
                case Aspect.Frost:
                    length-=.12f*k;
                    lap+=.15f*k;
                    if(a.Path==AspectBranch.Glacier)
                    {
                        x-=.23f*p*y; length+=.24f*p; width+=.24f*p;
                    }
                    if(a.Path==AspectBranch.Snowfall)
                    {
                        lap-=.29f*p; width+=.39f*p;
                    }
                    break;
                case Aspect.Bloom:
                    y+=.25f*k*Cos(3*v+u);
                    x+=.14f*k*Sin(3*u-2*v);
                    lap+=.18f*k;
                    if(a.Path==AspectBranch.Orchard)
                    {
                        width+=.44f*p; length+=.13f*p; lap-=.31f*p;
                    }
                    if(a.Path==AspectBranch.Briar)
                    {
                        x+=.34f*p*y; length-=.19f*p;
                    }
                    break;
                case Aspect.Storm:
                    y-=.62f*k*v; x-=.13f*k*y;
                    if(a.Path==AspectBranch.Tempest)
                    {
                        length+=.44f*p; x+=.35f*p*sweep; y+=.48f*p*Sin(2*v+1.85f*u);
                    }
                    if(a.Path==AspectBranch.Lightning)
                    {
                        y+=.34f*p*Abs(2*Repeat(1.4f*v+.32f*y,1)-1); lap+=.26f*p;
                    }
                    break;
                case Aspect.Moon:
                    width+=.28f*k;
                    lap-=.18f*k;
                    if(a.Path==AspectBranch.Aurora)
                    {
                        length+=.82f*p; x+=p*(.34f*Sin(2*u+3*v)+.27f*y);
                    }
                    if(a.Path==AspectBranch.Eclipse)lap+=.3f*p;
                    break;
                case Aspect.Sun:
                    width+=.12f*k;
                    y+=.25f*k*back;
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        width+=.42f*p; y-=.35f*p*v; lap-=.24f*p;
                    }
                    if(a.Path==AspectBranch.Starfall)
                    {
                        length+=1.19f*p; x-=.19f*p*y; lap+=.34f*p;
                    }
                    break;
            }
            float along=y/(length*(c.Limb?1:.84f)*(1+.17f*c.Plate));
            float across=x/(width*(c.Limb?1.44f:.76f)*(1+.27f*c.Plate));
            float w=2*Repeat(across+.5f*along+.5f,1)-1;
            float edge=Abs(w);
            float round=Lerp(edge,edge*edge,a.Family==Aspect.Frost?.05f:.72f);
            float cup=a.Family==Aspect.Moon?k*(1-p*.58f):a.Path==AspectBranch.Orchard?p:0;
            float t=Repeat(along+lap*round+cup*.23f*Cos(PI*w),1);
            float buried=Ease(0,.2f,t)*Ease(1,.84f,t);
            float dome=buried*(1-round);
            float blade=1-edge;
            float ridge=blade*blade;
            float rim=Ease(.51f,.84f,t)*Ease(1,.84f,t);
            float vein=Ease(.36f,.01f,edge)*buried;
            float notch=Ease(.45f,1,k);
            float fork=Ease(.46f,.05f,Abs(edge-.58f))*buried;
            float accent=.5f+.5f*Cos(6*x-1.4f*u);
            float spark=.03f, h=.02f, tone=.26f;
            float coat=.38f+.62f*k;
            float plate=.25f+.75f*Ease(.05f,.95f,c.Plate);
            float progression=p*(1+.95f*(1-p)*buried*(t-.5f));
            void Turn(float lift,float shade,float light)
            {
                h=Lerp(h,lift,progression);
                tone=Lerp(tone,shade,progression);
                spark=Lerp(spark,light,progression);
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float tongue=Ease(-.15f,.95f,sweep)*blade;
                    h=.061f*dome+.097f*rim*blade+.123f*tongue*buried;
                    spark=vein*(.39f+.61f*tongue)+rim*.5f;
                    tone=.17f+.33f*dome+.33f*spark+.21f*tongue;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        float barbs=Ease(.27f,.87f,Cos(15*t+7*edge))*dome;
                        Turn(.08f*barbs+.18f*vein*t+.087f*rim*blade,
                            .23f+.37f*dome+.27f*barbs+.31f*vein,vein+.45f*barbs);
                    }
                    if(a.Path==AspectBranch.Caldera)
                    {
                        float lava=1-buried*Ease(1,.57f,edge);
                        Turn(.126f*buried+.07f*fork-.018f*lava,.045f+.12f*dome+
                            (.61f+.22f*accent)*lava*lava,lava*lava);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float lens=Max(0,1-Abs(t*2-1)-edge*.84f);
                    h=.087f*blade*buried+.108f*lens;
                    tone=.21f+.48f*lens+.24f*rim+.22f*Max(0,w)*buried;
                    spark=lens+.31f*vein;
                    if(a.Path==AspectBranch.Glacier)
                        Turn(.246f*blade*buried+.113f*lens-.018f*rim,.1f+.32f*dome+
                            .43f*vein+.15f*rim,.86f*vein+.48f*lens);
                    if(a.Path==AspectBranch.Snowfall)
                    {
                        float fringe=rim*(.68f+.32f*Cos(3*PI*w));
                        Turn(.062f*dome+.074f*fringe,.34f+.34f*dome+.38f*fringe,.74f*fringe);
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float rib=dome*Ease(.05f,.97f,Cos(14*t+6*edge));
                    h=.047f*dome+.056f*vein+.071f*rim+.029f*notch*rib;
                    tone=.17f+.22f*dome+.21f*vein+.13f*rim+.14f*rib;
                    spark=.42f*vein+.18f*rib;
                    if(a.Path==AspectBranch.Orchard)
                        Turn(.066f*fork+.112f*rim+.028f*dome,.12f+.27f*fork+.53f*rim+.18f*vein,.38f*rim+.2f*fork);
                    if(a.Path==AspectBranch.Briar)
                    {
                        float thorn=Max(0,1-2.71f*Abs(t-.68f)-1.25f*edge)*buried;
                        Turn(.274f*thorn+.057f*ridge*buried,.12f+.49f*thorn+.24f*vein+.14f*rib,.46f*thorn);
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    float curl=Ease(-.69f,.85f,w)*buried*Ease(1,.6f,w);
                    h=.054f*dome+.149f*curl;
                    tone=.18f+.45f*curl+.21f*rim;
                    spark=.68f*curl;
                    if(a.Path==AspectBranch.Tempest)
                        Turn(.09f*curl+.162f*rim*(.7f+.3f*sweep),.16f+.58f*rim+.18f*curl,.83f*rim);
                    if(a.Path==AspectBranch.Lightning)
                    {
                        float bolt=Max(vein,rim*Ease(.66f,.18f,edge));
                        Turn(.184f*bolt+.051f*fork,.13f+.28f*dome+.57f*bolt,bolt);
                    }
                    break;
                }
                case Aspect.Moon:
                    h=.104f*dome+.052f*fork+.049f*rim;
                    tone=.17f+.41f*dome+.24f*rim+.12f*fork;
                    spark=.42f*fork+.39f*rim;
                    if(a.Path==AspectBranch.Aurora)
                        Turn(.05f*dome+.089f*blade+.054f*rim,.32f+.29f*accent+.18f*vein+.21f*rim,.51f*accent+.35f*rim);
                    if(a.Path==AspectBranch.Eclipse)
                    {
                        float fang=fork*Ease(.24f,.88f,t);
                        Turn(.079f*fork+.203f*fang-.012f*vein,.02f+.34f*fork+.37f*fang+.19f*rim,.43f*fork+.45f*fang);
                    }
                    break;
                case Aspect.Sun:
                    h=.118f*dome+.066f*vein+.072f*rim;
                    tone=.19f+.27f*dome+.25f*vein+.37f*rim;
                    spark=.41f*vein+.48f*rim;
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        float ray=Max(fork,vein)*(.39f+.61f*t);
                        Turn(.059f*dome+.185f*ray+.047f*rim,.23f+.49f*ray+.23f*rim,.82f*ray);
                    }
                    if(a.Path==AspectBranch.Starfall)
                    {
                        float streak=ridge*t*buried;
                        Turn(.177f*streak+.064f*dome,.055f+.26f*dome+.78f*streak,1.2f*streak);
                    }
                    break;
            }
            // Bring the ridges up gradually from the scale underdrawing.
            float lift=Lerp(.04f*dome,h,coat)+.043f*plate*buried;
            lift*=.73f+.39f*crest+.08f*sweep;
            if(lift>.26f)lift=.26f+.62f*(lift-.26f);
            // The fluted rim runs across the boundary of every scale.
            // Heat and frost follow the same cut as the underlying plate.
            float hem=Ease(.66f,.88f,t)*Ease(1,.88f,t);
            float linework=1-Ease(.018f,.19f,Min(t,1-t));
            float exposed=.54f+.46f*(1-crest);
            tone+=exposed*(.16f*hem-.123f*linework)*(1-.87f*spark);
            lift+=.024f*hem-.012f*linework;
            Color dye=a.Paint(tone);
            if(a.Path==AspectBranch.Orchard)
            {
                float braid=.5f+.5f*Cos(9*v-28*c.Arc+1.26f*Sin(13*c.Arc+v));
                float cut=Pow(braid,3);
                float thread=Rounded((v-1.48f-.09f*Sin(12*c.Arc))/.11f);
                float pulse=118*c.Arc+17*c.U;
                // Body and tail pores are resolved together in the shader.
                float bead=c.Limb?thread*Pow(.5f+.5f*Cos(pulse),3)*Ease(.023f,.083f,c.Arc):0;
                var teal=Mix(Hex(0x031e2a),Hex(0x236755),.19f*dome+.68f*cut);
                var tip=Mix(Hex(0x354d19),Hex(0xdb9120),.56f*cut+.44f*vein);
                var grain=Mix(teal,tip,Ease(1.29f,.32f,v)*(.63f+.3f*rim));
                grain=Mix(grain,Hex(0x85fff8),Clamp01(1.95f*bead));
                dye=Mix(dye,grain,Ease(.05f,.92f,p));
                spark=Lerp(spark,Clamp01(.095f*cut+2.86f*bead),p);
                lift+=p*(.078f*cut+.058f*bead);
            }
            if(a.Path==AspectBranch.Aurora)
                dye=Mix(dye,Hex(0x77efd2),p*.32f*accent);
            return new CoatSample(lift,dye,Clamp01(spark+.24f*c.Mirror*dome));
        }

        // Extend the same six-sided cuts across many cells. Table is the
        // uncut fraction of a facet, from a point to a broad polished plane.
        static CoatContour GeodeContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),turn=1-Cos(v);
            float spine=Clamp01(1.24f-.96f*v),side=MantleBell(v,1.24f,1.12f);
            float Facet(float x,float width,float angle,float span,float table=0)
            {
                float u=Abs(x)/width;
                float hex=Max(u,.5f*u+.8660254f*Abs(v-angle)/span);
                return Clamp01((1-hex)/(1-table));
            }
            CoatContour Cut(float h,float lean,float glint)
            {
                h*=Ease(2.43f,1.67f,v);
                return new CoatContour(h,h*lean,Clamp01(glint));
            }
            switch(a.Path)
            {
                case AspectBranch.Phoenix: // Raked vanes grow successively taller and wider.
                {
                    float x=t-.154f*turn;
                    float pinion=Max(.54f*Facet(x-.42f,.173f,0,.72f,.12f),
                        Max(.74f*Facet(x-.608f,.163f,0,.97f),.84f*Facet(x-.79f,.163f,0,1.26f)));
                    float barb=Facet(t-.31f-.21f*v,.161f,1.03f,.83f,.28f);
                    return Cut(pinion+.27f*barb,.285f,pinion+.39f*barb);
                }
                case AspectBranch.Caldera: // A collapsed vent spills through a breach in its wall.
                {
                    float x=t-.575f-.064f*Sin(3*v);
                    float cone=Facet(x,.346f,0,1.77f,.412f);
                    float throat=Facet(x,.126f,0,.53f,.34f);
                    float seam=MantlePeak(x,0,.065f)*Ease(.14f,.89f,v);
                    return Cut(.712f*cone-.434f*throat-.186f*seam*cone,.03f,throat+.94f*seam);
                }
                case AspectBranch.Glacier: // An upland splits into descending steps of blue ice.
                {
                    float x=t+.091f*v;
                    float shelf=Max(.798f*Facet(x-.316f,.194f,0,1.18f,.61f),
                        Max(.53f*Facet(x-.552f,.202f,0,1.39f,.54f),.34f*Facet(x-.774f,.167f,0,.89f,.46f)));
                    float wall=Facet(t-.36f-.146f*turn,.266f,1.22f,.53f,.22f);
                    return Cut(Max(shelf,.41f*wall),-.04f,.6f*shelf+.5f*wall);
                }
                case AspectBranch.Snowfall: // The faces round over above a cut fringe of frost.
                {
                    float drift=MantleBank(t+.084f*turn,.494f,.388f,.476f);
                    float lip=Facet(t-.497f,.451f,1.197f+.153f*Cos(23*t),.523f,.3f);
                    return Cut(.56f*drift*spine+.366f*lip,.1f,.59f*lip);
                }
                case AspectBranch.Orchard: // A chalice of crystal petals around a faceted seed.
                {
                    float x=t-.357f+.047f*Cos(5*v);
                    float bloom=Facet(x,.213f,0,1.46f,.56f);
                    float cup=Facet(x,.116f,0,.56f);
                    float petal=Facet(t-.64f+.062f*Cos(5*v),.183f,.43f,1.07f,.2f);
                    return Cut(.74f*bloom-.44f*cup+.35f*petal,.27f*Sin(11*x),.59f*bloom+.42f*cup+.54f*petal);
                }
                case AspectBranch.Briar: // Thorn tips follow a skew vine as it coils across the facets.
                {
                    float x=t-.094f*v;
                    float thorn=Max(Facet(x-.333f,.098f,0,.68f),.8f*Facet(x-.487f,.081f,0,.79f));
                    float hook=Facet(x-.804f,.137f,0,.86f);
                    float root=MantlePeak(v,.651f-.54f*Cos(13*x+2),.524f);
                    return Cut(.709f*thorn+.742f*hook+.116f*root,-.28f,.8f*thorn+.67f*hook);
                }
                case AspectBranch.Tempest: // A broad curling pressure front with a second outer roll.
                {
                    float x=t+.124f*Sin(turn*4.73f);
                    float cloud=MantleBell(x,.691f,.203f);
                    float roll=Facet(x-.378f,.177f,.35f,1.71f,.41f);
                    return Cut(.752f*cloud*(spine+.75f*side)+.422f*roll,-.18f,.84f*cloud);
                }
                case AspectBranch.Lightning: // Two sharply bent cleavages share a point of contact.
                {
                    float x=t+.125f*Abs(2*Repeat(.74f*v+.5f,1)-1);
                    float charge=Facet(x-.5f,.115f,0,1.41f);
                    float strike=Facet(x-.626f,.109f,0,.887f,.18f);
                    float fork=Facet(t-.498f-.147f*v,.102f,1.075f,.91f);
                    return Cut(Max(.86f*charge,.57f*strike)+.415f*fork,.23f,charge+strike+fork);
                }
                case AspectBranch.Aurora: // Thin sheets twist, alternating broad faces and knife edges.
                {
                    float veil=MantleBell(c.V,.979f*Sin(9.55f*t+.42f),.791f);
                    float fold=MantlePeak(c.V,-.994f*Cos(9.55f*t+.42f),.523f);
                    float bed=Facet(t-.469f,.441f,0,1.394f,.68f);
                    return Cut(bed*(.12f+.493f*veil+.362f*fold-.17f*veil*fold),.12f,bed*(fold+.61f*veil));
                }
                case AspectBranch.Eclipse: // Inward sloping obsidian facets enclose a dark hollow.
                {
                    float x=t+.05f*turn;
                    float fang=Facet(Abs(x-.43f)-.218f,.154f,0,1.406f);
                    float ring=Facet(x-.43f,.257f,1.045f,.412f,.39f);
                    return Cut(.78f*fang+.367f*ring,.28f*Cos(7*(x-.21f)),fang*fang+.41f*ring);
                }
                case AspectBranch.Daybreak: // Amber flutes fan out from a low central stone.
                {
                    float x=t+.146f*turn;
                    float fan=Facet(x-.679f,.264f,0,1.767f,.617f);
                    float flutes=Abs(2*Repeat(8*x+.061f*v,1)-1);
                    return Cut(fan*(.378f+.472f*flutes),.27f*Sin(8*(x-.679f)),fan*flutes);
                }
                case AspectBranch.Starfall: // Narrow comet heads, tapering into long tilted planes.
                {
                    float x=t+.161f*turn;
                    float impact=Facet(x-.353f,.16f,0,.743f,.132f);
                    float wake=MantleRake(x,.371f,.139f,.51f)*MantlePeak(v,.13f+.38f*t,.804f);
                    float shard=Facet(t-.643f+.143f*turn,.248f,1.22f,.516f,.13f);
                    return Cut(.431f*impact+.37f*wake+.48f*shard,-.153f,impact+.41f*wake+shard);
                }
            }

            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float x=t+.07f*Sin(3*v);
                    float vent=Max(.52f*Facet(x-.256f,.148f,0,1.05f,.24f),
                        .74f*Facet(x-.545f,.221f,0,1.54f,.186f));
                    float overflow=Facet(t-.722f+.094f*v,.191f,.948f,.837f,.25f);
                    return Cut(vent+.3f*overflow,.176f,vent+.65f*overflow);
                }
                case Aspect.Frost:
                {
                    float x=t-.082f*v;
                    float spear=Max(.82f*Facet(x-.397f,.221f,0,1.123f),.61f*Facet(x-.734f,.211f,0,1.123f));
                    float frost=Facet(x-.552f,.188f,1.085f,.916f);
                    return Cut(spear+.383f*frost,-.086f,spear+frost);
                }
                case Aspect.Bloom:
                {
                    float x=t+.118f*turn;
                    float leaf=Facet(x-.534f,.196f,.236f,1.43f,.146f);
                    float split=Facet(x-.771f,.153f,.53f,1.025f,.24f);
                    float bud=Facet(t-.255f,.14f,0,1.21f,.21f);
                    return Cut(.697f*leaf+.45f*split+.457f*bud,.236f,.49f*leaf+.45f*split);
                }
                case Aspect.Storm:
                {
                    float x=t-.161f*turn;
                    float swell=MantleRake(x,.39f,.139f,.47f);
                    float wake=Facet(t-.289f-.14f*v,.187f,.692f,.847f,.316f);
                    return Cut(.59f*swell*(spine+.467f*side)+.31f*wake,-.206f,swell*.42f+wake*.63f);
                }
                case Aspect.Moon:
                {
                    float lens=Facet(t-.542f,.388f,0,1.556f,.138f);
                    float rim=MantleBell(lens,.424f,.198f);
                    return Cut(.583f*lens+.146f*rim,.035f,rim);
                }
                default: // Sunstone. Broad faces split into rays all around the mantle.
                {
                    float crown=Facet(t-.423f-.12f*turn,.292f,0,1.854f,.39f);
                    float ray=Abs(2*Repeat(2.07f*v,1)-1);
                    return Cut(crown*(.522f+.253f*ray),.104f,crown*ray);
                }
            }
        }

        // Two staggered rows of six-sided mineral cells share every edge.
        // Warp the whole lattice with the body grain before cleaving a cell.
        // All face-specific terms fade at its boundaries so adjacent facets
        // can meet even where the relief runs across several cells.
        static CoatSample GeodeSurface(CoatSite c,SurfaceArt a)
        {
            float u=c.U, v=Abs(c.V);
            float k=a.Strength, p=a.Power;
            float tide=Sin(1.83f*u-2.98f*v+.62f*Sin(v*2));
            float shelf=Cos(3.16f*v+.56f*Sin(2.83f*u));
            float x=u+.22f*Cos(2*v)+.054f*tide;
            float y=v+.069f*Sin(1.95f*u+v);
            float length=1.09f, width=1.01f;
            switch(a.Family)
            {
                case Aspect.Fire:
                    x+=.11f*k*shelf;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        x-=.81f*p*v; length+=.62f*p; width-=.2f*p;
                    }
                    if(a.Path==AspectBranch.Caldera)
                    {
                        length+=.43f*p; width+=.25f*p;
                    }
                    break;
                case Aspect.Frost:
                    y+=.24f*k*x; width-=.16f*k;
                    if(a.Path==AspectBranch.Glacier)length+=1.23f*p;
                    if(a.Path==AspectBranch.Snowfall)
                    {
                        x+=.49f*p*Cos(2*v); width+=.35f*p;
                    }
                    break;
                case Aspect.Bloom:
                    x+=.27f*k*shelf; y+=.147f*k*tide;
                    if(a.Path==AspectBranch.Orchard)
                    {
                        length+=.31f*p; width+=.28f*p;
                    }
                    if(a.Path==AspectBranch.Briar)
                    {
                        y-=.38f*p*u; length-=.16f*p;
                    }
                    break;
                case Aspect.Storm:
                    y+=.17f*k*u; x+=.31f*k*v;
                    if(a.Path==AspectBranch.Tempest)
                    {
                        x+=.39f*p*tide; y+=.46f*p*Sin(u*2.13f+v*2);
                        length+=.43f*p; width+=.19f*p;
                    }
                    if(a.Path==AspectBranch.Lightning)
                    {
                        y+=.32f*p*Abs(2*Repeat(u*.94f,1)-1);
                        x-=.78f*p*v;
                    }
                    break;
                case Aspect.Moon:
                    width+=.21f*k;
                    if(a.Path==AspectBranch.Aurora)
                    {
                        y+=.26f*p*(tide-u); length+=1.1f*p;
                    }
                    if(a.Path==AspectBranch.Eclipse)length+=.21f*p;
                    break;
                case Aspect.Sun:
                    x+=.13f*k*Cos(3*v);
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        length+=.31f*p; width+=.34f*p;
                    }
                    if(a.Path==AspectBranch.Starfall)
                    {
                        length+=1.21f*p; width-=.26f*p; y-=.16f*p*u;
                    }
                    break;
            }
            x/=length*(c.Limb?1:.8f); y/=width*(c.Limb?1.39f:.66f);
            const float span=1.7320508f;
            float xx=2*(x-Round(x)), yy=2*(y-span*Round(y/span));
            float tx=xx-Sign(xx), ty=yy-span*Sign(yy);
            if(tx*tx+ty*ty<xx*xx+yy*yy){xx=tx;yy=ty;}

            float ax=Abs(xx), ay=Abs(yy);
            float r=Max(ax,.5f*ax+.8660254f*ay);
            float depth=1-Clamp01(r);
            float face=Ease(1,.62f,r);
            float lip=Ease(.31f,.68f,r)*Ease(1,.72f,r);
            float twin=Max(0,1-1.33f*ax-1.95f*Abs(ay-.36f))*face;
            float cleft=Ease(.25f,.01f,ay)*face;
            float split=Ease(.27f,.035f,Abs(.8660254f*ax-.5f*ay))*face;
            float wall=Clamp01(depth*2.63f);
            float facet=Min(1,.56f+.34f*xx+.39f*yy);
            float light=face*facet;
            float brilliance=Ease(.28f,.91f,k);
            float h=.04f, tone=.2f, spark=.02f;
            float growth=p*(1+.73f*(1-p)*(r-.5f));
            void Recut(float relief,float tint,float glint)
            {
                h=Lerp(h,relief,growth);
                tone=Lerp(tone,tint,growth);
                spark=Lerp(spark,glint,growth);
            }
            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float magma=Ease(.54f,.06f,r);
                    // Lava threads through the fault between adjoining cells.
                    // Intermittent overflow cuts across the lips of the vents.
                    float seam=Ease(.68f,1,r)*(.62f+.38f*tide);
                    float fault=Ease(.39f,.04f,Abs(Sin(3.4f*v-1.17f*u+.52f*shelf)));
                    h=.106f*wall+.087f*magma+.073f*lip*brilliance-.018f*fault;
                    tone=.12f+.21f*light+.48f*magma+.14f*split+.24f*seam+.21f*fault;
                    spark=.71f*magma+.15f*split+.45f*seam+.34f*fault;
                    if(a.Path==AspectBranch.Phoenix)
                    {
                        float fan=Max(split,cleft)*Ease(-.81f,.63f,xx);
                        Recut(.096f*wall+.213f*fan,.17f+.31f*light+.51f*fan,.26f*face+.69f*fan);
                    }
                    if(a.Path==AspectBranch.Caldera)
                    {
                        float hollow=Ease(.61f,.23f,r);
                        float heat=Max(hollow*(.81f+.19f*tide)+.23f*split,.87f*fault+.56f*seam);
                        Recut(.219f*lip*(1-.48f*fault)-.019f*hollow+.044f*wall,.024f+.78f*heat+.14f*lip*facet,heat);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float fracture=Ease(.31f,.05f,Abs(xx+.48f*yy))*face;
                    h=.26f*depth+.082f*fracture*brilliance;
                    tone=.12f+.55f*depth+.21f*light+.16f*fracture;
                    spark=.73f*depth+.22f*fracture;
                    if(a.Path==AspectBranch.Glacier)
                    {
                        float glacier=Max(0,1-1.3f*ay-.27f*ax)*Ease(1,.67f,r);
                        float mass=Max(0,shelf);
                        Recut(.185f*glacier+.059f*wall+.114f*mass,.14f+.22f*mass+
                            .46f*glacier+.19f*light,.22f*mass+.42f*glacier+.26f*cleft);
                    }
                    if(a.Path==AspectBranch.Snowfall)
                    {
                        float snow=Max(split,fracture);
                        Recut(.047f*wall+.12f*snow+.038f*lip,.45f+.2f*light+.36f*snow,.45f*snow+.23f*lip);
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float stem=Ease(.33f,.02f,Abs(shelf));
                    float leaf=Max(0,1-1.2f*ax-1.65f*Abs(ay-.34f))*face;
                    h=.052f*wall+.145f*leaf+.065f*stem;
                    tone=.11f+.32f*leaf+.18f*light+.23f*stem;
                    spark=.36f*leaf+.27f*stem;
                    if(a.Path==AspectBranch.Orchard)
                    {
                        float petal=Max(split,cleft)*Ease(.07f,.42f,r);
                        Recut(.126f*lip+.12f*petal+.078f*depth,.11f+.22f*light+.47f*petal+
                            .42f*Ease(.39f,.13f,r),.4f*petal+.34f*depth);
                    }
                    if(a.Path==AspectBranch.Briar)
                    {
                        float thorn=Max(0,1-1.44f*Abs(xx+.13f)-1.86f*ay)*face;
                        Recut(.33f*thorn+.073f*leaf+.047f*stem,.077f+.64f*thorn+.23f*leaf+.18f*stem,.75f*thorn);
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    float head=Ease(-.79f,.42f,xx)*face;
                    h=.083f*wall+.188f*twin+.039f*head;
                    tone=.099f+.38f*light+.42f*twin+.093f*head;
                    spark=.72f*twin+.18f*head;
                    if(a.Path==AspectBranch.Tempest)
                    {
                        float wave=Ease(-.47f,.64f,tide);
                        Recut(.132f*wave+.15f*twin+.067f*lip,.16f+.26f*wave+.23f*light+.27f*lip,.39f*wave+.24f*lip);
                    }
                    if(a.Path==AspectBranch.Lightning)
                    {
                        float bolt=Max(cleft*Ease(.19f,-.27f,xx),split*Ease(-.38f,.07f,xx));
                        float contact=Ease(.7f,.971f,r);
                        Recut(.07f*wall+.219f*bolt,.13f+.2f*light+.56f*bolt+.37f*contact,bolt+.56f*contact);
                    }
                    break;
                }
                case Aspect.Moon:
                    h=.142f*lip+.071f*twin+.023f*wall;
                    tone=.23f+.35f*lip+.19f*light+.14f*split;
                    spark=.47f*lip+.23f*split;
                    if(a.Path==AspectBranch.Aurora)
                    {
                        float beam=Max(0,1-1.24f*ay)*Ease(1,.64f,r);
                        Recut(.105f*beam+.126f*twin,.31f+.13f*tide+.24f*beam+.23f*twin,.59f*beam+.32f*twin);
                    }
                    if(a.Path==AspectBranch.Eclipse)
                    {
                        float fang=Max(0,1-1.57f*ax-2.6f*Abs(ay-.59f))*Ease(1,.79f,r);
                        Recut(.283f*fang+.062f*lip-.018f*depth,.024f+.29f*lip+.48f*fang,.72f*fang+.24f*lip);
                    }
                    break;
                default:
                    h=.124f*wall+.055f*depth;
                    tone=.22f+.29f*wall+.28f*light;
                    spark=.22f*face+.36f*light;
                    if(a.Path==AspectBranch.Daybreak)
                    {
                        float burst=Max(split,cleft);
                        Recut(.101f*wall+.137f*burst,.24f+.18f*light+.48f*burst,.71f*burst);
                    }
                    if(a.Path==AspectBranch.Starfall)
                    {
                        float shard=Max(0,1-.79f*ax-1.86f*ay)*face;
                        Recut(.048f*wall+.223f*shard,.049f+.21f*light+.67f*shard,.94f*shard);
                    }
                    break;
            }
            float lift=Lerp(.076f*depth,h,.27f+.45f*k+.28f*brilliance);
            lift*=.89f+.14f*Cos(v)+.084f*tide;
            // Alternating light and dark fracture faces share a single
            // mineral wall. Keep the faces legible below a luminous seam.
            float plane=Clamp(.66f*xx-.47f*yy,-1,1);
            float rimLight=Ease(.6f,.9f,r)*Ease(1,.93f,r);
            lift+=.038f*Abs(plane)*face+.025f*rimLight;
            tone+=.134f*plane+.172f*rimLight-.133f*Ease(.87f,1,r)*(1-spark);
            var dye=a.Paint(tone);
            if(a.Path==AspectBranch.Orchard)
                dye=Mix(dye,Mix(Hex(0x143a32),Hex(0x8ec855),.52f+.43f*tide),Ease(.72f,1,r)*p);
            if(a.Path==AspectBranch.Aurora)
                dye=Mix(dye,Hex(0x62ebcd),p*.5f*(.5f+.5f*Cos(3.16f*v-1.93f*u)));
            return new CoatSample(lift,dye,Clamp01(spark));
        }
    }
}
