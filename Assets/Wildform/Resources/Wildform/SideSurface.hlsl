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
