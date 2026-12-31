// The wing pair uses a shared clock. Coordinates run outwards from
// the hinge, so a passing band crosses both wings on the same beat.
void WingBend(inout float3 p,float4 detail,float element,float path,float across)
{
    float u=detail.y, age=_AspectCue.z, phase=detail.z*5.27;
    float flex=detail.w*smoothstep(.025,.89,u)*lerp(1,.235,_FeatherFold);
    // Each fold of skin stretches between two fingers. The middle
    // can breathe but the two seams stay locked to their supports.
    if(detail.x==48)
    {
        float bay=across*(detail.z<0?7:1);
        float hinge=sin(3.14159265*bay);
        flex*=hinge*hinge;
        phase+=bay*.79;
    }
    float beat=age*2.42+phase-u*7.4;
    float3 offset=float3(.46*cos(beat),.91*sin(beat),.31*sin(beat*.57));
    if(path==10)
    {
        // Travel inwards at the end of the reach. A slow second wave
        // brings the last third back towards the wrist and releases it.
        float wave=age*1.27-6.6*u+phase;
        float hook=smoothstep(.33,.97,sin(age*.82+phase))*smoothstep(.52,1,u);
        float a=wave+hook*2.4;
        offset=float3(.62*cos(a)-.81*hook,.78*sin(a)-.47+.74*hook,.36*cos(wave)-.8*hook);
    }
    else if(path==7)
    {
        float billow=age*3.69-7.5*u+phase;
        offset=float3(.56*cos(billow),sin(billow)+.22*sin(2*billow),-.43*cos(billow));
    }
    else if(path==9 || element==5)
    {
        float ripple=age*1.6+phase-8*u;
        offset=float3(.55*sin(ripple*.75),sin(ripple)+.23*cos(2.3*ripple),.45*cos(ripple));
    }
    else if(element==1)
    {
        float f=age*5.1-9*u+phase;
        offset=float3(.52*sin(f),.43+.48*sin(f*1.3)+.21*cos(2*f),.38*cos(f));
    }
    else if(element==2)
        offset=path==3?0:offset*.32+float3(0,-.46*u,0);
    else if(element==3)
        offset*=.29;
    else if(element==4)
        offset+=.28*float3(sin(1.5*beat),cos(1.73*beat),0);
    else if(path==12)
        offset=float3(.42*sin(beat*.61),-.56-.29*cos(beat),.28*sin(beat*.83));
    offset.x*=sign(p.x);
    p+=flex*offset;
}

float FlightWave(float a) { return .5+.5*cos(a); }

// Filter fine barbs and insect scales away at a distance.
float FlightGrain(float a)
{
    return sin(a)*(1-smoothstep(.63,3.1,fwidth(a)));
}

// Each fork starts on its parent channel. Use the same coordinates on the
// upper and lower surfaces, with a filtered core and a wider copper penumbra.
float SurgeNoise(float t)
{
    float4 peaks=abs(frac(t*float4(5.3,13.7,31.3,73.1)+float4(.11,.47,.29,.63))-.5)-.25;
    return dot(peaks,float4(.18,.094,.045,.022));
}
float4 ChargedFoil(float3 paint,float2 uv,float rank,inout float glow)
{
    float u=uv.x, v=uv.y;
    float y=v-.43-.076*sin(6.6*u)-SurgeNoise(u);
    float thickness=.002+.0052*(1-u);
    float d=abs(y);
    float reach=smoothstep(.01,.32,rank);
    // Alternating leaders run toward the front and trailing edges.
    // Two short daughter branches leave each one at different heights.
    float2 h=max(float2(y,-y),0);
    float2 lane=4.7*(u-h*float2(.63,.49))+float2(.35,.79);
    lane+=1.28*SurgeNoise(abs(y)*1.25+.47*u)-1.28*SurgeNoise(.47*u);
    float2 gap=abs(frac(lane)-.5);
    float fork=min(gap.x+step(y,0),gap.y+step(0,y));
    float high=abs(y);
    float secondary=abs(fork-max(0,high-.13)*1.56)+max(0,.13-high)*3;
    float tertiary=abs(fork-max(0,high-.26)*2.27)+max(0,.26-high)*3;
    float tips=smoothstep(.24,.78,rank);
    float branch=min(fork*1.44,min(secondary*1.82,tertiary*2.4)+.38*(1-tips));
    d=min(d,.83*branch+.32*(1-smoothstep(.09,.48,rank)));
    float width=max(.0015,.47*fwidth(v)+fwidth(u));
    float core=(1-smoothstep(max(0,thickness-width),thickness+width,d))*saturate(1.72*thickness/width);
    float rim=1-smoothstep(.001,.01+width,min(v,1-v));
    float heat=exp2(-47*d);
    float pulse=pow(FlightWave(7*u-3.4*_AspectCue.z+2*y),8);
    float live=reach*(.71+.29*pulse);
    float3 c=paint+float3(.45,.141,.025)*(heat+.58*rim)*live;
    c=lerp(c,float3(1,.64,.19),live*saturate(core+.19*rim));
    glow=live*(core*(.79+.76*pulse)+.23*heat);
    return float4(c,1);
}

float4 WingSurface(float3 paint,float3 n,float3 view,float4 data,float4 uv,float4 detail,float2 path,inout float glow)
{
    int id=(int)round(path.x), element=(int)round(data.x);
    int mode=(int)round(detail.x);
    bool feather=mode==47, web=mode==48, scale=mode==49 || mode==50;
    bool silk=mode==52, rib=mode==51;
    float t=saturate(detail.y), x=uv.x, lane=detail.z;
    if(web && id==8 && lane>1.5)return ChargedFoil(paint,uv.xy,path.y,glow);
    float station=web?(lane<0?x:1.2-lane-.2*x):scale?x+.33*lane:lane;
    float time=_AspectCue.z;
    float intensity=saturate(data.y);
    float face=saturate(abs(dot(n,view)));
    float angle=1-face;
    float3 c=paint;
    float edge=smoothstep(.73,.994,t);
    float shine=0, filigree=0;
    float exposure=1;
    if(feather)
    {
        float width=abs(x*2-1);
        float grain=178*t-15*width+1.86*sin(14*t+lane*9);
        float cut=FlightGrain(grain)+.42*FlightGrain(grain*1.93);
        float shaft=1-smoothstep(.017,.068+fwidth(x),width);
        c*=.89+.077*cut+.15*(1-width);
        filigree=.47*shaft+.38*smoothstep(.78,1,width);
        edge=max(edge,.69*smoothstep(.81,.999,width)*smoothstep(.28,.74,t));
        shine=.22*angle+.14*shaft;
    }
    else if(web)
    {
        // Stretched, fine grain bends across the tension of the digits.
        float pleat=cos(6.28*x+1.2*sin(4.2*t));
        float grain=FlightGrain(381*station+4*pleat+53*t)*FlightGrain(304*t-20*x);
        float fibre=FlightGrain(242*station+19*t+pleat*3);
        c*=.97+.044*fibre+.059*grain+.047*pleat;
        shine=.12*angle;
        filigree=.58*edge+.08*pleat+.08;
    }
    else if(scale)
    {
        float arc=t+.087*sin(5*x+lane);
        float comb=FlightGrain(182*arc+1.9*FlightGrain(x*268));
        float scales=FlightGrain(266*x+3.7*comb);
        float nacre=FlightWave(8.4*arc+1.5*sin(7*x)+4.83*angle);
        c*=.93+.055*scales+.068*comb+.116*nacre;
        shine=.22*angle*nacre;
        filigree=.56*edge+.13*nacre;
        if(mode==50)exposure=.57+.22*angle+.13*nacre+.068*edge;
    }
    else
    {
        // Painted relief and the narrow, flexible margin beyond it.
        filigree=rib?.6:1;
        shine=.14*angle;
        if(silk)
        {
            float streak=FlightWave(14*t-2.28*time+6.4*station);
            exposure=(.4+.25*streak+.18*angle)*(1-smoothstep(.76,1,t));
        }
    }

    // A new path starts with the complete mature parent's light and
    // grain. Use the same advancing front as WingArt.At so the finish
    // reaches the shoulder with the relief beneath it.
    float rank=saturate(path.y);
    float depth=id==0?0:rank*(.22+.78*rank)+1.22*rank*(1-rank)*smoothstep(.71-rank,1.32-rank,t);
    float wave=FlightWave(7*t+4*station-2*time);
    float current=pow(saturate(wave),4);
    float gleam=0;
    float3 tint=1;
    float arc=feather?abs(x*2-1):web?abs(frac(x*(lane<0?7:1))*2-1):x;
    [branch] if(element==1)
    {
        float fire=FlightWave(14*t+12*station-4*time+1.43*sin(17*station+2.2*time-9*t));
        float heat=fire*(.16+.68*t)+.28*current;
        gleam=heat*(.13+.51*filigree+.31*edge);
        tint=float3(1,.5,.079);
        if(id==1)
        {
            // A wave of pale heat rolls up each scarlet fold.
            float curl=FlightWave(10*t+5*station+arc*1.8-3.8*time+1.4*fire);
            c=lerp(c,float3(1,.72,.25),depth*curl*curl*(.09+.22*t)*saturate(c.r));
            gleam+=depth*(.36*current*edge+.28*curl*(.32+filigree));
            tint=lerp(tint,float3(1,.74,.34),depth);
        }
        else if(id==2)
        {
            // Dark glass insulates the core, revealing heat in the cracks.
            float seam=smoothstep(.21,.65,c.r-c.b);
            float facet=pow(FlightWave(6*angle+5*station+arc*1.7),9);
            c=lerp(c,c*(.79+.22*seam)+float3(.1,.067,.132)*facet*(1-seam),depth);
            gleam=lerp(gleam,seam*(.21+.49*fire),depth);
            tint.g-=depth*.13;
        }
    }
    else if(element==2)
    {
        float ice=FlightWave(18*station+9*t+6*angle-.81*time);
        tint=float3(.65,.94,1);
        gleam=ice*(.3*edge+.29*filigree)+.06*angle;
        if(id==3)
        {
            float bevel=FlightWave(angle*14+arc*6.28+8*station+2*t);
            float flash=pow(saturate(ice),18);
            c*=lerp(1,.8+.12*ice+.15*bevel,depth);
            gleam=lerp(gleam,(.18+filigree)*flash+.14*edge+.17*pow(bevel,9),depth);
        }
        else if(id==4)
        {
            // The powder scatters light and softens the hard glints.
            float velvet=smoothstep(.17,.83,.4*angle+.6*t);
            c=lerp(c,float3(.97,.976,1),depth*velvet*.18);
            shine*=1-.69*depth;
            gleam=lerp(gleam,.094*angle+.069*edge+.054*ice,depth);
            tint=lerp(tint,float3(.91,.84,1),depth);
        }
    }
    else if(element==3)
    {
        float vein=FlightGrain(85*t+21*station+4*x);
        c*=.991+.045*vein;
        shine*=.14;
        c+=angle*(.046+.027*filigree)*float3(1,.82,.41)*(id==6?1-depth:1);
        if(id==5)
        {
            // Warm, paper-thin margins over a deeper folded blush.
            float blush=saturate(2*(paint.r-paint.g));
            float lip=angle*angle+.49*edge;
            c+=blush*depth*(float3(.115,.082,.048)*lip-float3(.019,.073,.04)*(1-t));
        }
        else if(id==6)
        {
            float grain=FlightGrain(77*arc+7*sin(5*t+station*11)+36*station);
            c*=1+depth*(.081*grain-.079*(1-edge));
            shine*=1-depth;
        }
    }
    else if(element==4)
    {
        float eddy=FlightWave(16*station-4.4*time+6.7*t+1.88*cos(6*t+time));
        tint=float3(.47,.92,1);
        gleam=.37*eddy*(.17+.58*edge+filigree);
        if(id==7)
        {
            float jet=FlightWave(8*t+14*station+2.8*sin(6*t+4*station-time)-2.73*time);
            gleam+=depth*(.15*eddy*filigree+.18*jet*jet);
            c+=depth*float3(.025,.09,.12)*jet;
        }
        else if(id==8)
        {
            float phase=frac(time*.52-.24*t-.24*station);
            float discharge=1-smoothstep(.015,.1,phase)+.56*(1-smoothstep(.004,.037,abs(phase-.113)));
            float charge=smoothstep(.33,.9,c.b);
            gleam=lerp(gleam,charge*(.18+.86*discharge)*(.26+filigree+.53*edge),depth);
        }
    }
    else if(element==5)
    {
        tint=lerp(float3(.68,.65,1),float3(.59,1,1),angle);
        gleam=.15*angle+.29*current*(.3+edge+filigree);
        if(id==10)
        {
            float purple=smoothstep(.105,.54,c.b-c.g);
            float pulse=FlightWave(7*t+8*station-1.3*time);
            c*=lerp(1,.7+.23*purple,depth);
            shine*=1-.87*depth;
            tint=lerp(tint,float3(.64,.14,1),depth);
            gleam=lerp(gleam,purple*(.07+.19*pulse+.31*edge+.23*filigree),depth);
        }
        else if(id==9)
        {
            float f=10*t+9*station+1.49*sin(7*t+3*x-time)-1.26*time+2.5*angle;
            float stripe=FlightWave(f);
            float3 polar=lerp(float3(.29,1,.83),float3(.98,.41,.87),FlightWave(f*.56+.47*time));
            tint=lerp(tint,polar,depth);
            c=lerp(c,polar,depth*(.1+.46*stripe)*(.49+.51*t));
            gleam=lerp(gleam,.09+.37*stripe*(.42+filigree+.42*edge),depth);
        }
    }
    else
    {
        float sun=FlightWave(6.6*t+6.3*station-time*1.61);
        tint=float3(1,.78,.29);
        gleam=.18*edge+sun*(.1+.24*filigree);
        if(id==11)
        {
            float dawn=FlightWave(4.4*t+2*station-1.3*time);
            tint=lerp(tint,float3(1,.79,.63),depth);
            c+=depth*float3(.063,.037,.085)*dawn;
            gleam+=depth*.19*current;
        }
        else if(id==12)
        {
            float bead=frac(1.51*t-time*.49+station*2.76);
            float auric=smoothstep(.25,.86,c.r);
            gleam=lerp(gleam,.065+auric*(.3*edge+.84*filigree+.27*wave)*pow(bead,7),depth);
        }
    }
    float live=intensity;
    if(abs(data.z-_AspectChange.x)<.43)
    {
        live*=lerp(.52,1,_AspectChange.w);
        if(silk)exposure*=_AspectChange.w;
    }
    glow=live*(shine+gleam*.74);
    c+=tint*(gleam*.34*live);
    return float4(c,saturate(exposure));
}
