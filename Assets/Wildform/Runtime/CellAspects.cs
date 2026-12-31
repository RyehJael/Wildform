using UnityEngine;
using static UnityEngine.Mathf;
using static Wildform.Tints;

namespace Wildform
{
    public sealed partial class Creature
    {
        // Fold two staggered courses onto a single point in a hexagonal
        // pavement. X and Y turn over at a boundary. Bevel goes to zero
        // there, while the groove on the other side has exactly the same
        // depth. No separate geometry or mapping islands between pebbles.
        readonly struct NoduleGrid
        {
            public readonly float X,Y,Bevel,Core,Skirt,Ridge;
            public NoduleGrid(float u,float v)
            {
                float x=u-Round(u),y=(v-2*Round(.5f*v))*.8660254f;
                float a=u-Floor(u)-.5f,b=(v-1-2*Floor(.5f*v))*.8660254f;
                if(a*a+b*b<x*x+y*y){x=a;y=b;}
                X=x*2;
                Y=y*2;
                float wall=Max(Abs(X),.5f*Abs(X)+.8660254f*Abs(Y));
                float r2=X*X+Y*Y;
                Bevel=Ease(1,.58f,wall);
                Core=Clamp01(1-r2);
                Skirt=Ease(1,.35f,wall)*(1-Ease(.33f,.86f,1-wall));
                Ridge=Clamp01(1-wall);
            }
        }

        static float CellLine(float phase)
        {
            float band=.5f+.5f*Cos(phase);
            return band*band*band;
        }

        // Groups of nodules swell together, keeping the small bevels of the
        // original paving intact. Measure the radius along both skin axes.
        static float Cobble(float dx,float dy)=>Clamp01(1-dx*dx-dy*dy);

        static float BasaltBowl(float t,float v)
        {
            float x=(t-.58f)/.21f,y=v/.91f;
            return Sqrt(x*x+y*y)*(.95f+.07f*Cos(9*v+14*x));
        }

        static float BudRim(float x,float y)
        {
            float angle=Atan2(y,x);
            float d=Sqrt(x*x+y*y);
            return MantleBell(d,.66f+.16f*Cos(5*angle),.4f)*(.8f+.2f*Cos(5*angle));
        }

        static CoatContour PebbleContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),turn=1-Cos(v);
            float crown=Ease(1.52f,.08f,v),flank=MantleBell(v,1.18f,1.16f);
            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // A long spread of vanes folds tight beneath the haunch.
                    float q=t+.34f*turn;
                    float fan=MantleRake(q,.77f,.55f,.094f)*Ease(1.84f,.62f,v);
                    float quills=CellLine(13*v+3*Sin(5*t));
                    float h=fan*(.49f+.31f*quills)+.22f*MantleRake(q,.47f,.29f,.09f)*crown;
                    return new CoatContour(h,.29f*h,fan*(.4f+.58f*quills));
                }
                case AspectBranch.Caldera:
                {
                    // A collapsed cap of basalt; the glowing seam continues
                    // down channels in the fractured side of the cone.
                    float r=BasaltBowl(t,v);
                    float cone=Ease(1.73f,.4f,r);
                    float h=cone*(.66f-.4f*Ease(.58f,.14f,r)+.086f*Cos(13*v-19*t));
                    return new CoatContour(h,0,cone*Ease(.65f,.3f,r));
                }
                case AspectBranch.Glacier:
                {
                    float q=t-.19f*turn;
                    float cliff=MantleBank(q,.34f,.21f,.68f);
                    float fault=Ease(.33f,.49f,q)-.41f*MantleBell(q,.29f,.044f);
                    float ice=cliff*(.52f+.26f*fault)*Ease(1.33f,.59f,v);
                    float shelf=.32f*MantleBank(q,.63f,.14f)*(.62f*crown+flank);
                    return new CoatContour(ice+shelf,-.12f*ice,ice+.31f*shelf);
                }
                case AspectBranch.Snowfall:
                {
                    // Deep drifts over the hips sag into festoons below.
                    float drape=Ease(1.91f+.24f*Cos(32*t),1.17f,v);
                    float snow=.56f*Cobble((t-.71f+.15f*turn)/.35f,v/2.2f);
                    float folds=.21f*flank*CellLine(26*t+2*Cos(3*v));
                    float h=drape*(snow+folds+.16f*MantleBell(t,.17f,.2f));
                    return new CoatContour(h,.09f*h,folds);
                }
                case AspectBranch.Orchard:
                {
                    float rose=BudRim((t-.38f)/.23f,v/1.1f);
                    float bud=BudRim((t-.73f)/.16f,(v-1)/.85f);
                    float h=.68f*rose+.4f*bud+.12f*crown*MantleBell(t,.44f,.42f);
                    return new CoatContour(h,h*Clamp(1.8f*(t-.38f),-.26f,.26f),.42f*rose+.3f*bud);
                }
                case AspectBranch.Briar:
                {
                    float q=t+.102f*Sin(4*turn);
                    float cane=MantleBell(v,.69f-.65f*Cos(12*t-3),.55f);
                    float hook=.56f*MantlePeak(q,.24f,.1f)+.48f*MantlePeak(q,.77f,.096f);
                    float h=hook*crown+.26f*cane+.29f*flank*MantlePeak(q,.47f,.16f);
                    return new CoatContour(h,-.23f*h*h,.38f*hook*crown);
                }
                case AspectBranch.Tempest:
                {
                    // Spiral banks turn in opposite directions on each side.
                    float x=(t-.59f)/.36f,y=(v-.77f)/1.39f;
                    float r=Sqrt(x*x+y*y);
                    float roll=CellLine(9*r-2*Atan2(y,x));
                    float cloud=Ease(1.38f,.76f,r)*Ease(.04f,.46f,r);
                    float h=cloud*(.25f+.43f*roll);
                    return new CoatContour(h,-.22f*y*h,.67f*cloud*roll);
                }
                case AspectBranch.Lightning:
                {
                    float q=t+.13f*Abs(Sin(4*turn));
                    float jolt=Max(MantlePeak(q,.48f,.137f),.7f*MantlePeak(q,.29f,.091f));
                    float fork=MantlePeak(t-.21f*turn,.46f,.07f)*flank;
                    float h=.82f*jolt*Ease(1.86f,.21f,v)+.32f*fork;
                    return new CoatContour(h,-.19f*h,Clamp01(1.43f*h));
                }
                case AspectBranch.Aurora:
                {
                    float ripple=.53f+.42f*Sin(9*t)+.15f*Cos(17*t);
                    float curtain=MantleBell(v,ripple,.73f);
                    float h=Ease(.05f,.46f,t)*(.56f*curtain+.21f*MantleBell(v,ripple+.92f,.52f));
                    return new CoatContour(h,.29f*h,h);
                }
                case AspectBranch.Eclipse:
                {
                    // Opposed claws close over a dark saddle.
                    float gap=Abs(t-.55f)+.18f*turn;
                    float talon=MantleRake(gap,.27f,.058f,.22f);
                    float h=talon*(.54f+.21f*crown)*Ease(1.94f,.4f,v);
                    return new CoatContour(h,Clamp(.55f-t,-.31f,.31f)*h,.37f*h);
                }
                case AspectBranch.Daybreak:
                {
                    float q=t-.18f*turn;
                    float spread=MantleRake(q,.55f,.34f,.13f)*Ease(1.88f,.53f,v);
                    float flutes=.5f+.5f*Cos(13*v-1.8f*Sin(8*t));
                    float h=spread*(.53f+.26f*flutes)+.18f*MantleBell(q,.65f,.13f)*crown;
                    return new CoatContour(h,.17f*h,spread*flutes);
                }
                case AspectBranch.Starfall:
                {
                    float q=t+.27f*turn;
                    float head=Cobble((q-.29f)/.099f,v/.57f);
                    float streak=MantleRake(q,.31f,.11f,.56f)*Ease(1.91f,.53f,v);
                    float h=.39f*head+streak*(.11f+.23f*CellLine(10*v+3*t));
                    return new CoatContour(h,.18f*streak-.13f*head,.45f*streak+.55f*head);
                }
            }
            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float q=t+.09f*Sin(5*turn);
                    float fire=.41f*MantleRake(q,.29f,.16f,.076f)+.69f*MantleRake(q,.52f,.22f,.078f)
                        +.83f*MantleRake(q,.77f,.215f,.094f);
                    float h=fire*(.81f*crown+.59f*flank);
                    return new CoatContour(h,.26f*h*h,.75f*h);
                }
                case Aspect.Frost:
                {
                    float q=t+.14f*turn;
                    float step=.59f*MantleBank(q,.24f,.11f)+.44f*MantleBank(q,.45f,.13f)
                        +.26f*MantleBank(q,.68f,.17f);
                    float h=step*Ease(1.78f,.45f,v);
                    return new CoatContour(h,-.14f*h,.86f*h);
                }
                case Aspect.Bloom:
                {
                    float bud=Cobble((t-.69f)/.21f,v/1.24f);
                    float leaves=MantleBell(t+.18f*turn,.55f,.24f)*MantleBell(v,.89f,.83f);
                    float h=.64f*bud*(.84f+.16f*Cos(9*v))+.41f*leaves;
                    return new CoatContour(h,.18f*h,.43f*bud+.19f*leaves);
                }
                case Aspect.Storm:
                {
                    float cloud=.47f*Cobble((t-.18f)/.2f,v/1.32f)+.61f*Cobble((t-.4f)/.18f,v/.93f);
                    float puff=Cobble((t-.48f+.13f*turn)/.26f,(v-1.02f)/.84f);
                    float h=cloud+.38f*puff;
                    return new CoatContour(h,-.16f*h,.38f*h);
                }
                case Aspect.Moon:
                {
                    float q=t-.07f*Sin(3*turn);
                    float pearls=.29f*Cobble((q-.23f)/.112f,v/1.3f)+.62f*Cobble((q-.5f)/.19f,v/1.13f)
                        +.28f*Cobble((q-.77f)/.115f,v/1.48f);
                    float pearl=CellLine(22*q+PI)*flank;
                    return new CoatContour(pearls+.22f*pearl,0,.8f*pearls+.37f*pearl);
                }
                default:
                {
                    float fan=MantleRake(t+.056f*Cos(7*v),.35f,.14f,.32f);
                    float sun=fan*(.43f+.27f*CellLine(12*v))*Ease(1.92f,1.14f,v);
                    return new CoatContour(sun,-.24f*sun,.96f*sun);
                }
            }
        }

        // A low relief of joined grains. The flow of the entire field
        // changes first, then caps, channels and small colored inlays grow
        // out of that field. The same courses encircle the narrower limbs.
        static CoatSample PebbleSurface(CoatSite c,SurfaceArt art)
        {
            float u=c.U,v=Abs(c.V),l=art.Strength,p=art.Power;
            float grow=Ease(.18f,.82f,l),ripe=Ease(.54f,1,l);
            float open=Ease(.24f,1,p),roll=Sin(2.2f*u+1.1f*Cos(3*v));
            float shore=.5f+.5f*Cos(v),ridge=shore*shore*shore;
            float flow=Sin(4*v-2.1f*u+.57f*roll);
            float x=u*(c.Limb?1.17f:1.52f)+.12f*roll+.23f*Cos(2*v-.8f*u);
            float y=v*(c.Limb?3:6)/PI+Sin(v)*(.21f*flow+.17f*Cos(4.7f*u-2*v));
            float pull=Sin(v)*Sin(3*u+v);
            switch(art.Family)
            {
                case Aspect.Fire:
                    y+=.22f*grow*pull;
                    if(art.Path==AspectBranch.Phoenix){x*=1-.43f*p;y+=.39f*p*pull;}
                    if(art.Path==AspectBranch.Caldera)x*=1-.21f*p;
                    break;
                case Aspect.Frost:
                    y=Lerp(y,v*(c.Limb?3:6)/PI,.77f*grow);
                    x+=.36f*grow*Cos(2*v);
                    if(art.Path==AspectBranch.Glacier)x+=p*.51f*Cos(v);
                    if(art.Path==AspectBranch.Snowfall)y-=.35f*p*pull;
                    break;
                case Aspect.Bloom:
                    x+=.22f*grow*Sin(6*v+roll);
                    y+=.14f*grow*pull;
                    if(art.Path==AspectBranch.Orchard)x*=1-.29f*p;
                    if(art.Path==AspectBranch.Briar)x+=.48f*p*Cos(3*v);
                    break;
                case Aspect.Storm:
                    x-=.55f*grow*Cos(2*v+roll);
                    y+=.4f*grow*pull;
                    if(art.Path==AspectBranch.Tempest)x*=1-.29f*p;
                    if(art.Path==AspectBranch.Lightning)y+=.073f*p*Sin(2*PI*y);
                    break;
                case Aspect.Moon:
                    x*=1-.29f*grow;
                    if(art.Path==AspectBranch.Aurora){x*=1-.45f*p;y+=.62f*p*pull;}
                    if(art.Path==AspectBranch.Eclipse)x-=.47f*p*Cos(3*v-.7f*roll);
                    break;
                default:
                    x+=.54f*grow*shore;
                    if(art.Path==AspectBranch.Daybreak)y*=1-.34f*p;
                    if(art.Path==AspectBranch.Starfall){x*=1-.51f*p;y+=.37f*p*pull;}
                    break;
            }
            var grid=new NoduleGrid(x,y);
            float cap=grid.Core,lip=grid.Skirt,bevel=grid.Bevel;
            float line=1-bevel;
            float grain=.5f+.5f*Sin(6*v+3*u+roll);
            float swell=.65f+.19f*ridge+.16f*roll;
            float h=.051f*(cap+bevel),tone=.16f+.29f*bevel+.23f*cap,glow=0;
            float steep=grid.Ridge*grid.Ridge;
            float streak=Ease(.66f,.06f,Abs(grid.Y))*bevel;
            // Interlocking broad growth and smaller weathered rims. The
            // ledges follow the grain rather than a stack of dorsal rings.
            switch(art.Family)
            {
                case Aspect.Fire:
                {
                    float seam=line*(.32f+.68f*grain);
                    h+=grow*(.094f*bevel-.023f*seam)+ripe*.061f*cap*grain;
                    glow=seam*(.43f+.57f*grow);
                    tone+=grow*(.82f*glow-.23f*cap);
                    if(art.Path==AspectBranch.Phoenix)
                    {
                        float flare=(.5f+.5f*grid.X)*cap;
                        float fans=flare*(.72f+.28f*Cos(7*grid.Y+2*grid.X));
                        h=Lerp(h,.094f*bevel+.36f*fans+.044f*streak*roll,open);
                        glow=Lerp(glow,streak*.67f+fans,p);
                        tone=Lerp(tone,.16f+.64f*flare+.42f*glow,p);
                    }
                    else if(art.Path==AspectBranch.Caldera)
                    {
                        float pool=Ease(.54f,.23f,BasaltBowl(c.Arc,v));
                        h=Lerp(h,.14f*lip+.071f*bevel-.086f*cap+.062f*grain,open);
                        glow=Lerp(glow,Max(pool,.78f*line*grain+.96f*cap*cap),p);
                        tone=Lerp(tone,.025f+.23f*lip+.94f*glow,p);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float step=Ease(.19f,.44f,grid.Ridge);
                    h+=grow*(.067f*step+.032f*bevel)+.064f*ripe*Ease(.47f,.69f,grid.Ridge);
                    glow=.26f*lip+.35f*step;
                    tone+=grow*(.14f*step+.22f*grid.Y*bevel);
                    if(art.Path==AspectBranch.Glacier)
                    {
                        float tower=step*Ease(.11f,.78f,bevel*(.64f+.34f*grid.X));
                        h+=p*(.126f*tower+.054f*bevel*grain);
                        tone=Lerp(tone,.12f+.42f*step+.37f*tower+.21f*bevel*grid.X,p);
                        glow+=.27f*open*tower;
                    }
                    else if(art.Path==AspectBranch.Snowfall)
                    {
                        float drift=.5f+.5f*Sin(3*u+2*Cos(3*v+roll));
                        h=Lerp(h,.06f*bevel+.053f*cap+.12f*drift+.077f*ridge,open);
                        tone=Lerp(tone,.48f+.39f*Ease(.28f,.87f,shore+drift*.47f)+.13f*cap,p);
                        glow=Lerp(glow,.12f+.25f*drift,p);
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float lichens=.55f+.45f*Cos(6*grid.Y+2*grid.X+grain);
                    h+=grow*(.068f*lip*lichens+.05f*grain)+ripe*.065f*bevel*grain;
                    tone+=grow*(.24f*lip*lichens-.17f*cap+.16f*grain);
                    glow=.24f*grain*lip;
                    if(art.Path==AspectBranch.Orchard)
                    {
                        float petals=Max(BudRim((c.Arc-.38f)/.23f,v/1.1f),BudRim((c.Arc-.73f)/.16f,(v-1)/.85f));
                        float fruit=Max(Ease(.3f,.75f,grain+.1f*roll),open*petals);
                        h+=p*fruit*(lip*(.075f+.072f*lichens)-open*.084f*cap);
                        tone=Lerp(tone,.26f+.51f*lip+.17f*lichens*bevel,p);
                        glow+=.7f*open*fruit*cap*cap;
                        var bed=Mix(Hex(0x10332e),Hex(0x97bc3d),tone);
                        return new CoatSample(h*swell,Mix(art.Paint(tone+.38f*glow),bed,p*(1-Max(fruit*bevel,open*petals))),glow);
                    }
                    if(art.Path==AspectBranch.Briar)
                    {
                        float barb=steep*Clamp01(.75f+grid.X)*(.53f+.47f*grain);
                        h=Lerp(h,.05f*bevel+.4f*barb+.03f*flow*lip,open);
                        tone=Lerp(tone,.21f+.18f*grain+.82f*barb+.19f*lip,p);
                        glow=.19f*barb;
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    float bank=.5f+.5f*Cos(3.8f*u+2*flow+Cos(2*v));
                    float curl=.5f+.5f*Sin(5*grid.Y-3*grid.X+4*cap);
                    h+=grow*(.125f*bank+.05f*bevel*curl)+ripe*.036f*cap;
                    tone+=grow*(.25f*curl*lip-.21f+.21f*bank);
                    glow=.29f*lip*bank;
                    if(art.Path==AspectBranch.Tempest)
                    {
                        h+=p*(.082f*lip*curl+.06f*ridge*flow-.077f*cap);
                        tone=Lerp(tone,.15f+.22f*bank+.62f*lip*curl,p);
                        glow+=p*.37f*curl*lip;
                    }
                    if(art.Path==AspectBranch.Lightning)
                    {
                        float arc=CellLine(12*v+1.96f*Abs(Sin(4*u)));
                        float conductor=steep*Ease(.12f,.91f,grain);
                        h=Lerp(h,.043f*bevel+.26f*conductor+.05f*arc,open);
                        glow=Lerp(glow,Clamp01(.94f*arc+.76f*conductor),p);
                        tone=Lerp(tone,.085f+.21f*cap+.82f*glow,p);
                    }
                    break;
                }
                case Aspect.Moon:
                {
                    float pearl=cap*cap;
                    h+=grow*(.081f*pearl+.036f*bevel)+.034f*ripe*grain;
                    tone+=grow*(.22f*pearl-.18f*lip);
                    glow=.42f*pearl+.19f*lip;
                    if(art.Path==AspectBranch.Aurora)
                    {
                        float train=streak*(.62f-.37f*grid.X);
                        h=Lerp(h,.025f*cap+.085f*train+.052f*(1+flow),p);
                        tone=Lerp(tone,.32f+.35f*train+.25f*bevel,p);
                        glow=Lerp(glow,.67f*train+.16f*grain,p);
                        return new CoatSample(h*swell,Mix(art.Paint(tone),Hex(0x8becdd),train*open),glow);
                    }
                    if(art.Path==AspectBranch.Eclipse)
                    {
                        float hook=Ease(.52f,.09f,Abs(grid.X+.51f*grid.Y*grid.Y))*bevel;
                        h=Lerp(h,.21f*hook+.067f*lip-.019f*cap,open);
                        tone=Lerp(tone,.05f+.13f*cap+.47f*hook+.19f*lip,p);
                        glow=Lerp(glow,.67f*hook*grain,p);
                    }
                    break;
                }
                default:
                {
                    float flute=.5f+.5f*Cos(7*grid.Y+1.3f*grid.X);
                    h+=grow*(.028f*bevel+.094f*flute*lip+.063f*cap)+ripe*.034f*grain;
                    glow=.46f*bevel*flute+.24f*cap;
                    tone+=grow*.38f*glow;
                    if(art.Path==AspectBranch.Daybreak)
                    {
                        float fan=lip*flute*(.55f+.45f*grid.X);
                        h=Lerp(h,.05f*bevel+.16f*fan+.061f*(1+roll),p);
                        tone=Lerp(tone,.24f+.51f*fan+.27f*grain+.18f*lip,p);
                        glow+=.29f*p*fan;
                    }
                    if(art.Path==AspectBranch.Starfall)
                    {
                        float run=streak*(.44f-.45f*grid.X)+Ease(.4f,.11f,Abs(grid.X+.37f))*.55f*cap;
                        h=Lerp(h,.02f*bevel+.18f*run+.059f*ridge*grain,open);
                        glow=Lerp(glow,Clamp01(1.3f*run),p);
                        tone=Lerp(tone,.1f+.16f*lip+.76f*glow,p);
                    }
                    break;
                }
            }
            return new CoatSample(Clamp(h*swell,-.023f,.34f),art.Paint(tone),Clamp01(glow));
        }

        // A chromatophore can stretch a long way along the mantle. Lift
        // ribbons of connected sacs and pinch their margins into folds.
        static float InkFissure(float t,float v)=>t-.28f-.08f*Cos(3*v)-.027f*Cos(7*v);

        static float PetalHem(float t,float v)
        {
            float q=t+.22f*(1-Cos(v));
            float flute=.5f+.5f*Cos(11*v+1.6f*Sin(11*t));
            return MantleBell(q,.76f+.035f*flute,.14f)*(.52f+.48f*flute)*Ease(1.83f,.62f,v);
        }

        static CoatContour ColorCellContour(CoatSite c,SurfaceArt a)
        {
            float t=c.Arc,v=Abs(c.V),bend=1-Cos(v);
            float back=Ease(1.42f,.06f,v),side=MantleBell(v,1.25f,1.06f);
            switch(a.Path)
            {
                case AspectBranch.Phoenix:
                {
                    // Twin sheets open from a common root; the thinner one
                    // continues down the side as the pinion bends back.
                    float fan=Ease(1.79f,.4f,v)*(.67f+.33f*CellLine(10*v-7*t));
                    float q=t+.26f*bend;
                    float vane=MantleRake(q,.42f,.25f,.085f);
                    float train=MantleRake(q,.67f,.41f,.09f);
                    float h=fan*(.49f*vane+.78f*train);
                    return new CoatContour(h,.3f*h,.84f*h);
                }
                case AspectBranch.Caldera:
                {
                    // Blistered walls either side of a fault, pinched low
                    // on the outside and nearly vertical at the hot slit.
                    float d=InkFissure(t,v);
                    float wall=MantleRake(Abs(d),.069f,.056f,.22f);
                    float h=wall*Ease(1.8f,.61f,v)*(.57f+.16f*Sin(7*v+9*d));
                    return new CoatContour(h,.23f*h*Clamp(10*d,-1,1),Ease(.087f,.021f,Abs(d))*back);
                }
                case AspectBranch.Glacier:
                {
                    float q=t+.19f*bend;
                    float prism=MantlePeak(q,.62f,.31f);
                    float cut=Max(MantleBank(q,.55f,.16f),.64f*MantleBank(q,.77f,.094f));
                    float h=(.35f*cut+.44f*prism)*Ease(1.31f,.48f,v);
                    float face=MantlePeak(q,.69f,.13f)*side;
                    return new CoatContour(h+.38f*face,.14f*h,prism*back+.43f*face);
                }
                case AspectBranch.Snowfall:
                {
                    float ruffle=.57f+.43f*Cos(15*v-3*Cos(10*t));
                    float q=t-.088f*ruffle+.14f*bend;
                    float hem=MantleRake(q,.25f,.15f,.29f);
                    float h=hem*(.46f+.21f*ruffle)*Ease(1.96f,1.32f,v);
                    float lace=.21f*side*MantleBell(q,.48f,.13f);
                    return new CoatContour(h+lace,-.12f*h,ruffle*h+lace);
                }
                case AspectBranch.Orchard:
                {
                    float cup=PetalHem(t,v);
                    float inner=PetalHem(t+.2f,v*.67f)*back;
                    float h=.77f*cup+.43f*inner;
                    return new CoatContour(h,.23f*cup-.19f*inner,.63f*h);
                }
                case AspectBranch.Briar:
                {
                    float stem=MantleBell(v,.46f+.45f*Sin(17*t),.57f);
                    float q=t-.13f*Sin(3*bend);
                    float barbs=.62f*MantlePeak(q,.28f,.11f)+.41f*MantlePeak(q,.48f,.1f)
                        +.67f*MantlePeak(q,.67f,.14f);
                    float h=.19f*stem+barbs*Ease(1.43f,.18f,v);
                    return new CoatContour(h,-.31f*h*h,.31f*stem+.58f*barbs*back);
                }
                case AspectBranch.Tempest:
                {
                    float q=t-.19f*Sin(2.8f*v);
                    float breakers=.55f*MantleRake(q,.26f,.09f,.23f)+.61f*MantleRake(q,.66f,.11f,.28f);
                    float curl=MantleBell(v,1.12f+.42f*Sin(10*t),.59f);
                    float h=breakers*Ease(1.58f,.34f,v)+.21f*curl;
                    return new CoatContour(h,-.26f*h,.61f*h);
                }
                case AspectBranch.Lightning:
                {
                    float kink=.155f*Abs(Sin(2.9f*bend));
                    float line=MantlePeak(t+kink,.57f,.115f)*Ease(1.81f,.55f,v);
                    float fork=MantlePeak(t-kink,.57f,.118f)*MantleBell(v,.91f,.8f);
                    float spark=MantlePeak(t+.78f*kink,.84f,.074f)*back;
                    float h=.77f*line+.36f*fork+.53f*spark;
                    return new CoatContour(h,.23f*h,Clamp01(line+fork+spark));
                }
                case AspectBranch.Aurora:
                {
                    float wave=.53f+.39f*Sin(11*t-.4f);
                    float veil=MantleBell(v,wave,.85f);
                    float silk=MantleBell(v,1.22f+.28f*Cos(13*t),.52f);
                    float h=Ease(.05f,.32f,t)*(.62f*veil+.19f*silk);
                    return new CoatContour(h,.27f*h,.67f*h+.22f*silk);
                }
                case AspectBranch.Eclipse:
                {
                    // The dark membrane sinks between long hooked folds,
                    // which widen and droop as they curl around the ribs.
                    float q=t+.21f*bend-.084f*Sin(4*bend);
                    float shadow=MantleRake(q,.22f,.15f,.085f)+.79f*MantleRake(q,.5f,.145f,.072f);
                    float clasp=MantleBell(v,1.4f+.35f*Sin(8*t),.57f)*MantleBell(t,.6f,.38f);
                    float h=.71f*shadow*Ease(1.61f,.04f,v)+.44f*clasp;
                    return new CoatContour(h,.29f*h,.31f*h);
                }
                case AspectBranch.Daybreak:
                {
                    float ray=CellLine(16*v-2*Sin(8*t));
                    float arch=MantleBell(t-.22f*bend,.39f,.28f)*Ease(1.68f,.43f,v);
                    float h=arch*(.43f+.38f*ray);
                    return new CoatContour(h,h*Clamp(1.36f*(t-.39f),-.27f,.27f),arch*ray);
                }
                case AspectBranch.Starfall:
                {
                    float q=t-.23f*bend;
                    float veil=MantleRake(q,.74f,.52f,.073f);
                    float drops=CellLine(12*v+2*Cos(8*t));
                    float h=veil*(.41f+.34f*drops)*Ease(1.65f,.66f,v);
                    return new CoatContour(h,.24f*h,Clamp01(h*(.48f+1.1f*drops)));
                }
            }
            switch(a.Family)
            {
                case Aspect.Fire:
                {
                    float q=t-.12f*Sin(4*bend);
                    float twist=MantleBell(v,.48f+.43f*Sin(12*t),.69f);
                    float flame=MantleRake(q,.45f,.34f,.116f)*Ease(1.58f,.5f,v);
                    float h=.54f*flame+.21f*twist+.29f*MantleRake(q,.72f,.23f,.09f)*back;
                    return new CoatContour(h,.32f*h*h,.57f*twist+.39f*flame);
                }
                case Aspect.Frost:
                {
                    float q=t-.16f*bend;
                    float cut=.59f*MantlePeak(q,.31f,.21f)+.44f*MantlePeak(q,.54f,.19f)
                        +.27f*MantlePeak(q,.76f,.16f);
                    float h=cut*Ease(1.97f,.48f,v);
                    return new CoatContour(h,-.17f*h,.89f*h);
                }
                case Aspect.Bloom:
                {
                    float leaf=MantleRake(t+.16f*bend,.53f,.38f,.24f);
                    float vein=MantleBell(v,.56f+.48f*Cos(7*t),.64f);
                    float h=leaf*(.4f*back+.27f*vein+.23f*side);
                    return new CoatContour(h,.27f*h,.58f*vein*leaf);
                }
                case Aspect.Storm:
                {
                    float gust=MantleRake(t-.21f*bend,.21f,.11f,.5f);
                    float wave=CellLine(9*v-7*t);
                    float h=gust*(.51f+.19f*wave)*Ease(1.93f,.57f,v);
                    return new CoatContour(h,-.27f*h,h*wave);
                }
                case Aspect.Moon:
                {
                    float tide=MantleBell(t+.32f*bend,.69f,.29f);
                    float bowl=MantleBell(t+.29f*bend,.54f,.23f);
                    float h=(.64f*tide-.21f*bowl)*Ease(1.79f,.55f,v);
                    return new CoatContour(Max(-.035f,h),.16f*h,.91f*tide*back);
                }
                default:
                {
                    float collar=MantleRake(t+.19f*bend,.3f,.14f,.15f);
                    float pleat=.5f+.5f*Cos(14*v+2*Sin(8*t));
                    float h=collar*(.54f+.22f*pleat)*Ease(1.78f,.89f,v);
                    return new CoatContour(h,-.24f*h,h*(.43f+.57f*pleat));
                }
            }
        }

        // A chromatophore sheet shares one moving contour across many
        // pigment sacs. Neighboring sacs meet at saddles in a continuous
        // field. A different contour can be followed from nape to ankle
        // for each branch, without dotting the field with extra meshes.
        static CoatSample ColorCellSurface(CoatSite c,SurfaceArt art)
        {
            float u=c.U,v=Abs(c.V),l=art.Strength,p=art.Power;
            float grow=Ease(.15f,.88f,l),crest=Ease(.48f,1,l),split=Ease(.33f,1,p);
            float roll=Sin(2.4f*u+1.62f*Cos(2*v));
            float sweep=Cos(3*v-1.92f*u+.67f*roll);
            float x=4.26f*u+1.18f*Cos(2*v)+.51f*sweep;
            float y=(c.Limb?4:7)*v+.93f*roll+.63f*Sin(3*v+u);
            float hue=Cos(x+.72f*Sin(y))+Cos(y+.82f*Sin(x));
            float pool=.5f+.25f*hue;
            float seam=Ease(.52f,.05f,Abs(hue));
            float spine=.5f+.5f*Cos(v);
            float h=.04f*pool+.024f*seam,tone=.12f+.49f*pool+.18f*seam,glow=0;
            switch(art.Family)
            {
                case Aspect.Fire:
                {
                    // Molten veins stretch into a swept sheet. At the
                    // fork, scarlet vanes separate or the field chars.
                    float run=y-.76f*u+grow*1.14f*Sin(2*u+.83f*Cos(3*v));
                    float hot=CellLine(run);
                    float flame=CellLine(run+1.07f+2*pool)*pool;
                    h+=grow*(.14f*hot+.057f*pool)+crest*.097f*flame;
                    glow=.84f*hot+.5f*flame;
                    tone+=grow*(.52f*glow-.1f);
                    if(art.Path==AspectBranch.Phoenix)
                    {
                        float fan=CellLine(run+2.8f*Sin(.75f*x));
                        float part=CellLine(2*run+3*Sin(u+v))*pool;
                        h+=p*(.09f*fan-.044f*hot)+split*.084f*part;
                        tone=Lerp(tone,.22f+.45f*hot+.37f*fan+.37f*part,p);
                        glow+=.33f*p*part;
                    }
                    if(art.Path==AspectBranch.Caldera)
                    {
                        float crack=Ease(.48f,.08f,Abs(hue+.18f*Sin(3*run)));
                        float slit=Ease(.092f,.025f,Abs(InkFissure(c.Arc,v)))*Ease(1.8f,.55f,v);
                        h=Lerp(h,.013f+.134f*Ease(.06f,.66f,Abs(hue))+.05f*hot,p);
                        glow=Lerp(glow,Max(slit,crack+.47f*hot*split),p);
                        tone=Lerp(tone,.04f+.085f*pool+.93f*glow,p);
                    }
                    break;
                }
                case Aspect.Frost:
                {
                    float channel=x+.84f*Sin(y)-1.6f*Cos(v);
                    float fold=.5f+.5f*Cos(channel);
                    float ledge=Ease(.42f,.79f,fold);
                    h+=grow*(.054f*seam+.075f*ledge)+crest*.059f*ledge*pool;
                    glow=.46f*ledge+.21f*seam;
                    tone+=grow*(.37f*ledge-.11f*pool);
                    if(art.Path==AspectBranch.Glacier)
                    {
                        float step=Ease(.17f,.51f,Cos(channel+1.2f*Cos(y)));
                        h+=p*(.103f*step-.063f*seam)+split*.048f*ledge;
                        glow+=.35f*p*step;
                        tone=Lerp(tone,.075f+.37f*step+.24f*fold+.27f*seam,p);
                    }
                    if(art.Path==AspectBranch.Snowfall)
                    {
                        float lace=CellLine(2*y+2.6f*Cos(x)+1.35f*hue);
                        h=Lerp(h,.05f*fold+.064f*lace+.106f*seam+.041f*pool,p);
                        tone=Lerp(tone,.48f+.29f*lace+.22f*fold+.2f*seam,p);
                        glow+=.31f*p*lace;
                    }
                    break;
                }
                case Aspect.Bloom:
                {
                    float mid=y+1.5f*roll;
                    float rib=CellLine(mid);
                    float veins=CellLine(1.7f*x+3*Abs(Sin(mid*.5f)));
                    float leaf=Ease(-.4f,.78f,Cos(mid)+.75f*Sin(x));
                    h+=grow*(.073f*leaf+.073f*rib)+crest*.071f*leaf*veins;
                    glow=.47f*rib+.35f*leaf*veins;
                    tone+=grow*(.63f*glow-.12f*pool);
                    if(art.Path==AspectBranch.Orchard)
                    {
                        float blossom=Ease(.02f,1.61f,hue);
                        float lobe=.5f+.5f*Cos(2*x+1.8f*Cos(2*y)+hue);
                        float petal=Max(PetalHem(c.Arc,v),PetalHem(c.Arc+.2f,v*.67f)*Ease(1.42f,.06f,v));
                        h+=p*.105f*blossom*lobe-.043f*split*leaf;
                        glow+=.37f*p*blossom;
                        var pink=art.Paint(.31f+.35f*lobe+.31f*blossom);
                        var green=Mix(Hex(0x13403e),Hex(0xecdf69),tone);
                        var col=Mix(green,pink,Ease(.18f,.81f,blossom+.24f*lobe+split*petal));
                        return new CoatSample(h,Mix(art.Paint(tone),col,p),Clamp01(glow));
                    }
                    if(art.Path==AspectBranch.Briar)
                    {
                        float thorn=CellLine(mid+2*Abs(Sin(x)))*CellLine(1.38f*x);
                        h=Lerp(h,.047f*rib+.062f*seam+.217f*thorn,p);
                        glow=Lerp(glow,.2f*seam+.72f*thorn,p);
                        tone=Lerp(tone,.17f+.13f*leaf+.24f*rib+.52f*thorn,p);
                    }
                    break;
                }
                case Aspect.Storm:
                {
                    // Shear the whole membrane first, then roll the
                    // boundaries of its pigment pools into rotating wakes.
                    float eddy=Cos(x+1.94f*Sin(y)+grow*hue)+Sin(y-1.26f*Cos(x));
                    float loop=Ease(.9f,.02f,Abs(eddy));
                    float wind=.5f+.5f*Cos(y+1.2f*Cos(x)+eddy);
                    h+=grow*(.103f*loop+.034f*pool)+crest*.081f*wind;
                    tone+=grow*(.37f*loop-.14f*pool);
                    glow=.36f*loop*wind;
                    if(art.Path==AspectBranch.Tempest)
                    {
                        float spiral=.5f+.5f*Sin(2.57f*eddy+x-1.72f*y);
                        float bank=CellLine(y-.85f*x+1.66f*Sin(eddy));
                        h=Lerp(h,.103f*wind+.077f*spiral+.131f*bank,p);
                        tone=Lerp(tone,.1f+.51f*bank+.23f*spiral+.14f*wind,p);
                        glow+=.46f*p*bank;
                    }
                    if(art.Path==AspectBranch.Lightning)
                    {
                        float jag=y+1.7f*Abs(Sin(1.5f*x))-.55f*x;
                        float arc=CellLine(jag)+.92f*pool*CellLine(jag+2.3f*Cos(x));
                        h=Lerp(h,.056f*wind+.026f*loop+.14f*arc,p);
                        glow=Lerp(glow,arc+.17f*seam,p);
                        tone=Lerp(tone,.06f+.16f*wind+.84f*glow,p);
                    }
                    break;
                }
                case Aspect.Moon:
                {
                    float sheet=y-.41f*x+1.4f*pool;
                    float pearl=.5f+.5f*Cos(sheet);
                    float ribbon=CellLine(1.64f*sheet+2.7f*hue);
                    h+=grow*.081f*pearl+crest*.062f*ribbon;
                    glow=.36f*pearl+.32f*ribbon;
                    tone+=grow*(.34f*pearl+.12f*ribbon-.17f*pool);
                    if(art.Path==AspectBranch.Aurora)
                    {
                        float veil=CellLine(sheet+1.66f*Cos(1.8f*u+v));
                        float mint=.5f+.5f*Sin(sheet+roll);
                        h=Lerp(h,.122f*veil+.049f*pearl+.021f*(1+sweep),p);
                        glow=Lerp(glow,.55f*veil+.28f*pearl,p);
                        var color=Mix(Hex(0x545889),Hex(0xc4aef2),pearl);
                        color=Mix(color,Hex(0x84f4d6),mint*.82f);
                        color=Mix(color,Hex(0xdcfff7),veil*.51f);
                        return new CoatSample(h,Mix(art.Paint(tone),color,p),glow);
                    }
                    if(art.Path==AspectBranch.Eclipse)
                    {
                        float ink=CellLine(x+3*hue-1.1f*y);
                        h=Lerp(h,.1f*seam+.089f*ink-.023f*pool,p);
                        glow=Lerp(glow,.72f*ink*seam+.29f*ribbon,p);
                        tone=Lerp(tone,.018f+.14f*ink+.67f*glow,p);
                    }
                    break;
                }
                default:
                {
                    float rib=CellLine(1.32f*y+1.9f*Cos(x));
                    float amber=Ease(.29f,.85f,pool);
                    h+=grow*(.11f*amber+.055f*seam)+crest*.08f*rib;
                    glow=.56f*amber+.36f*rib;
                    tone+=grow*(.29f*amber+.23f*rib);
                    if(art.Path==AspectBranch.Daybreak)
                    {
                        float ray=CellLine(y-1.22f*x+1.14f*Cos(2*v));
                        float arch=.5f+.5f*Sin(x-2*Cos(v)+2*ray);
                        h=Lerp(h,.12f*arch+.1f*ray+.065f*seam,p);
                        tone=Lerp(tone,.16f+.39f*arch+.48f*ray+.18f*seam,p);
                        glow+=.27f*p*ray;
                    }
                    if(art.Path==AspectBranch.Starfall)
                    {
                        float sweepLine=CellLine(y+.44f*x+Sin(2*v));
                        float train=Ease(-1.35f,.77f,Cos(x-.36f*y)+sweepLine);
                        float light=sweepLine*(.23f+.77f*train);
                        h=Lerp(h,.024f*pool+.181f*light+.044f*spine*spine,p);
                        glow=Lerp(glow,light+.35f*amber*seam,p);
                        tone=Lerp(tone,.056f+.15f*train+.87f*glow,p);
                    }
                    break;
                }
            }
            // The sacs contract together into fine chromatophore rings.
            // A wave of color can cross them without hiding their borders.
            float pocket=Cos(1.72f*x+1.1f*roll)+Cos(1.83f*y+.68f*sweep);
            float edge=Ease(.68f,1.26f,pocket)*Ease(1.65f,1.31f,pocket);
            float pore=Ease(1.4f,1.92f,pocket);
            float outline=.74f*edge-.63f*pore;
            tone+=.18f*outline;
            h+=.035f*outline;
            return new CoatSample(h*(.82f+.18f*spine),art.Paint(tone),Clamp01(glow+.29f*edge));
        }
    }
}
