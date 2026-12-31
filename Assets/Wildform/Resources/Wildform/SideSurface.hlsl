// The same span, phase and stroke weights are sampled for a membrane,
// its ribs and its edge. Independent chord stations carry the wave down
// the fin even when the host rig is resting.
void FinBend(inout float3 p,float4 d,float family,float path)
{
    float t=saturate(d.y), phase=d.z, age=_AspectCue.z;
    float style=_FinStyle.x, q=_FinStyle.z;
    float side=p.x<0?-1:1;
    float beat=2.34*age-4*t-phase;
    float ripple=sin(beat);
    float drift=1.26*age-phase-4.7*t;
    // The three components are spreading, cupping and trailing.
    float3 a,b;
    [branch] if(family==1)
    {
        float fire=5.37*age+phase-9*t+.49*sin(drift);
        a=float3(.29*cos(fire),.53*sin(fire)+.27*sin(1.91*fire),.33*ripple);
        b=path==1?float3(.45*ripple,.84*cos(beat),.48*sin(beat-3*t)):
            float3(.07*sin(drift),.19*cos(drift+2*t),.11*ripple);
    }
    else if(family==2)
    {
        a=float3(.12*cos(drift),.21*ripple,.15*sin(drift));
        b=path==3?.19*a:float3(.46*cos(drift),.68*sin(drift)-.28,.42*cos(1.27*drift));
    }
    else if(family==3)
    {
        float bud=.5+.5*cos(.94*age-phase-2*t);
        a=float3(.29*ripple,.5*sin(drift),.35*cos(drift));
        b=path==5?float3(.69*bud,.82*bud-.33,.42*sin(drift)):
          float3(.21*cos(drift),.28*sin(drift-3*t),.23*cos(drift-5*t));
    }
    else if(family==4)
    {
        float arc=2.56*age-phase-2.35*t;
        a=float3(.44*cos(arc),.69*ripple,.55*sin(beat-2*t));
        b=path==7?float3(.77*cos(arc),.83*sin(arc),.54*cos(arc-2*t)):
            a*.18+float3(.45,.72,.46)*BackFlash(phase,t);
    }
    else if(family==5)
    {
        float curl=age*.89-6*t-phase+.68*sin(.56*age-phase);
        a=float3(.41*cos(drift),.72*sin(drift),.59*cos(drift+.83));
        b=path==9?float3(.64*sin(drift),.88*cos(drift-3*t),.73*sin(1.13*drift)):
            float3(.53*cos(curl),.61*sin(curl)-.38,.66*sin(curl-2*t));
    }
    else
    {
        float gleam=.5+.5*sin(drift);
        a=float3(.4*gleam,.41*ripple,.17*cos(drift));
        b=path==11?float3(.8*gleam,.57*cos(drift),-.42*gleam):
            float3(.17*ripple,.62*cos(beat-2*t)-.23,.58*sin(beat));
    }
    float3 move=lerp(a,b,q);
    // A flipper banks, a fan changes its cup, a gill comb streams
    // backward and a mantle ripples across the animal's length.
    if(style==1)move=float3(move.y,.78*move.x+.31*move.y,move.z);
    else if(style==2)move=float3(.79*move.y,.65*move.x,.41*move.z);
    else if(style==3)move=float3(move.y,.52*move.x,.83*move.z);
    else if(style==4)move*=float3(.23,.82,.62);
    else if(style==5)move*=float3(.18,.51,.43);
    else if(style==6)move*=float3(.38,.81,.76);
    else if(style==7)move=float3(move.x+.37*move.z,move.y,move.z-.42*move.y);
    else move=float3(.52*move.x,move.y+.39*move.z,.39*move.z);
    float cue=abs(_AspectCue.x-_FinStyle.w)<.5?_AspectCue.y:0;
    float amp=d.w*_FinStyle.y*t*smoothstep(0,.63,t);
    p+=float3(side,1,1)*amp*(move*(1+.42*cue)+float3(.23*cue,.26*cue,0));
}

// Transmitted light follows the thin edge, with streaks running along
// the growth of a blade and across the pleats of the mantle. Keep the
// same colour stops as the dorsal surfaces on a mixed design.
void FinLight(inout float3 c,float3 n,float3 v,float2 uv,inout float4 d,float2 family,float2 path)
{
    float t=saturate(d.y),station=d.z;
    float angle=.5+.5*sin(station+1.9*t);
    float time=_AspectCue.z,style=_FinStyle.x;
    float flow=style<=3?1.7:style==7?2.2:style==8?1.4:1.11;
    float stripe=station*1.7+12*t-time*flow;
    float turn=sin(stripe*.64+2.7*uv.x)+.54*sin(stripe*.9-4.1*uv.y);
    float skim=pow(.5+.5*cos(stripe+1.56*turn),5);
    float rim=1-saturate(abs(dot(n,v)));
    float edge=smoothstep(.15,.98,t)*family.y;
    float shine=.075*skim+.054*angle+.14*rim*rim;
    float3 tint=sqrt(saturate(c));
    if(path.x==10)shine*=.3;
    if(path.x==9)
    {
        float glow=.5+.5*sin(4.1*t+station-1.46*time+turn);
        tint=lerp(tint,lerp(float3(.94,.69,1),float3(.37,.91,.85),glow),path.y);
    }
    if(path.x==7)shine+=.12*path.y*turn;
    if(path.x==12)shine+=.33*path.y*pow(saturate(skim),3);
    c+=tint*edge*shine;
    d.z+=.22*turn;
    // Translate the three lateral finishes to the matching surface
    // finishes only after deformation. Depth and shadow retain their IDs.
    d.x-=3;
}

// Thin web drawn between the opaque ribs. Work in stations along each ray
// so the fibres and caustics move with the cloth, including curled lobes.
half4 TideSurface(float3 dye,float3 n,float3 v,float4 uv,float4 web,float2 element,float2 path)
{
    float reach=saturate(web.y);
    float incidence=1-saturate(abs(dot(n,v)));
    float age=_AspectCue.z;
    float u=web.z;
    float across=6.2831853*u;
    float wave=4.3*reach-.93*age+1.6*sin(across*.71);
    float pleat=across*3.0+.54*sin(wave+across)+.24*sin(11*reach+across);
    float fibre=pleat*4.5+.63*sin(2.7*pleat-.75*reach);
    float visible=1-smoothstep(.42,3.1,fwidth(fibre));
    float silk=pow(saturate(.5+.5*cos(fibre)),5)*visible;
    float ripple=.5+.5*sin(pleat+.83*sin(wave));
    float glimmer=pow(saturate(.5+.5*cos(14*reach-1.9*age+.57*pleat+1.3*ripple)),7);
    float hem=smoothstep(.91,1,reach);
    float rim=incidence*incidence;
    float k=element.y;
    float3 pigment=dye*(.82+.14*ripple+.13*silk);
    float3 light=sqrt(saturate(dye));
    float alpha=.86-.19*reach+.08*ripple+.15*rim+.14*hem;
    // The fluke is skinned down its midrib (one lane across either side).
    // Each bay of a pectoral fan spans an integer interval between rays.
    bool fan=web.w>0;
    float lane=fan?u:2*u-1;
    float starfall=path.x==12?path.y:0;
    float fire=element.x==1?k:0;
    float copper=starfall+fire*path.y;
    if(copper>0)
    {
        float heat=smoothstep(.18,.84,reach)*(.39+.47*ripple+.27*glimmer);
        light=lerp(light,float3(1,.72,.37),.78*copper);
        pigment+=float3(.21,.071,.023)*heat*copper;
        alpha+=.065*heat*copper;
    }
    if(starfall>0)
    {
        // Stagger the passage of glints along individual fibres. Each
        // glint leaves a taper of softer light all the way into the hem.
        float thread=lane*(fan?7:21)+.14*sin(wave+.57*across);
        float id=floor(thread);
        float seed=frac(52.982*frac((id+31)*.06711));
        float width=abs(frac(thread)-.5);
        float ahead=frac(.19*age+seed-.63*reach+.027*sin(wave));
        float trail=1-smoothstep(0,.22,ahead);
        float gleam=1-smoothstep(.015,.16,width);
        float head=1-smoothstep(.002,.033,min(ahead,1-ahead));
        float pulse=gleam*trail*trail+.93*head*(1-smoothstep(0,.47,width));
        float wash=smoothstep(.09,.55,reach)*(.22+.78*smoothstep(.14,.83,seed));
        float3 radiance=lerp(float3(1,.43,.16),float3(1,.92,.76),head);
        pigment+=starfall*wash*(radiance*pulse+.085*light*silk);
        alpha+=starfall*(.12*pulse-.085*ripple);
    }
    if(fire>0)
    {
        // Hot gas rises from the ribs. Wider tongues split into narrower
        // streams near their tips, where scorched gaps open in the web.
        float ascent=10.8*reach-5.24*age;
        float phase=lane*(fan?6.2831853:10.5);
        float licks=phase+reach*(1.49*sin(ascent+.63*phase)+.53*sin(1.61*ascent-phase));
        float seam=.5+.5*cos(licks);
        float centre=fan?seam:lerp(seam,1-abs(lane),.57);
        float eddy=sin(1.68*ascent+1.7*licks)+.44*sin(3.7*ascent-2*phase);
        float coal=saturate(.74+.51*centre-.93*reach+.118*eddy+.13*ripple);
        float strength=fire*fire*(1-path.y);
        float3 flame=lerp(float3(.82,.039,.008),float3(1,.39,.015),smoothstep(0,.55,coal));
        flame=lerp(flame,float3(1,.96,.53),smoothstep(.52,1,coal));
        pigment=lerp(pigment,flame,.67*strength);
        light=lerp(light,float3(1,.56,.08),strength);
        alpha=lerp(alpha,.34+.65*smoothstep(.05,.51,coal),strength);
    }
    if(path.x==9)
    {
        float wash=.5+.5*cos(wave+across*.38);
        alpha*=1-path.y*(.39+.37*wash);
        light=lerp(light,lerp(float3(.83,.68,1),float3(.48,1,.91),wash),path.y);
    }
    if(path.x==10)light*=1-.68*path.y;
    if(path.x==5)
    {
        // Kelp. Interrupted capillaries fan out from the midrib into
        // progressively thinner, light-transmitting amber margins.
        float t=uv.w,x=uv.x,e=abs(x);
        float row=7*t-1.74*e+.31*x+.114*sin(16*t+9*x);
        float fork=row*2.56+1.18*e+.31*sin(8*row+16*e);
        float ridge=abs(frac(row)-.5);
        float spine=1-smoothstep(.008,.044,abs(x));
        float crosscut=(1-smoothstep(.009,.088,ridge))*(1-smoothstep(.13,.63,fwidth(row)));
        float capillary=(1-smoothstep(.004,.09,abs(frac(fork)-.5)))*
            (1-smoothstep(.18,.83,fwidth(fork)))*smoothstep(.17,.54,e);
        float gold=smoothstep(.017,.43,t)*(1-smoothstep(.56,.989,e));
        float caustic=.5+.5*sin(9*t+6*x+1.52*sin(13*x-6*t)+.78*age);
        float radiance=gold*(.31+.69*caustic);
        float lip=smoothstep(.915,1,e);
        float streak=smoothstep(.9,1,.5+.5*sin(37*t+9*x+3*sin(15*t+11*x)-.7*age));
        float3 tissue=dye*float3(.87,.71,.53)*(.78+.22*caustic);
        tissue+=float3(.41,.39,.042)*radiance+float3(.32,.2,.08)*rim;
        tissue*=1-.57*spine-.43*crosscut-.22*capillary;
        tissue+=float3(.98,.65,.23)*(.43*lip+.2*streak*rim+.27*capillary+.21*crosscut);
        float glass=.63+.16*gold+.17*rim+.14*lip-.16*streak*e;
        pigment=lerp(pigment,tissue,path.y);
        alpha=lerp(alpha,glass,path.y);
        silk*=1-path.y;
        glimmer=lerp(glimmer,.7*streak*lip,path.y);
    }
    float glitter=.13*silk+.082*glimmer+.21*rim+.17*hem;
    pigment+=light*glitter*(.19+.81*reach)*(.64+.36*k);
    alpha=saturate(alpha);
    return half4(SRGBToLinear(saturate(pigment))*alpha,alpha);
}
