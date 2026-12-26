// Spines, plates and fins share a growth coordinate, not a world-space
// effect. Both sides of a web use the same displacement as its ribs.
float BackFlash(float phase, float u)
{
    float beat=frac(.484*_AspectCue.z-.042*phase-.038*u);
    return (1-smoothstep(0,.042,beat))+.63*(1-smoothstep(.002,.021,abs(beat-.101)));
}

void BackBend(inout float3 p,float4 d,float element,float path)
{
    float u=saturate(d.y), seed=d.z, time=_AspectCue.z;
    float style=_BackStyle.x, k=_BackStyle.y, b=_BackStyle.z;
    // The wave travels from nape to tail. Short stiff structures rock
    // about their sockets. Long trailing tissue carries a second wave.
    float span=style==2?.47:style==4?.68:style==6?.74:style==7?.37:style==10?.71:1;
    float a=time*1.42-seed-3*u;
    float3 bend,branch;
    [branch] if(element<1.5)
    {
        float lick=time*5.76-8*u+seed+.74*sin(a);
        bend=float3(.67*sin(lick),.44*sin(lick*1.39)+.34,.46*cos(lick));
        // Feathered upstroke or the slow pressure of a molten core.
        branch=path==1?float3(.79*sin(a),.63*cos(a)+.19,.84*sin(.79*a)):
            float3(.08*sin(a),.29*sin(1.7*time-.48*seed),.07*cos(a));
    }
    else if(element<2.5)
    {
        float s=.88*time-.86*seed;
        bend=float3(.21*sin(s),.09*cos(1.6*s),.18*cos(s));
        branch=path==3?.23*bend:float3(.76*sin(s+u),-.32+.48*cos(1.36*s),.38*sin(1.17*s));
    }
    else if(element<3.5)
    {
        float curl=1.24*time-3*u-seed;
        bend=float3(.58*sin(curl),.36*cos(curl),.37*sin(curl*.63));
        float opening=.5+.5*sin(.81*time-.46*seed);
        branch=path==5?float3(.56*opening*sin(curl),.77*opening-.17,.34*cos(curl)):
            float3(.16*cos(curl),-.23*sin(curl),.31*cos(curl*1.37));
    }
    else if(element<4.5)
    {
        float gust=2.64*time-seed-5*u;
        bend=float3(.87*sin(gust),.39*cos(gust),.4+.37*cos(gust*.73));
        float turn=2.01*time-seed-2.72*u;
        branch=path==7?float3(.76*cos(turn),.58*sin(turn),.52*sin(turn+.51)):
            .18*bend+.76*BackFlash(seed,u)*float3(sin(seed),.91,cos(seed));
    }
    else if(element<5.5)
    {
        float tide=1.07*time-.87*seed-3.37*u;
        bend=float3(.69*cos(tide),.43*sin(tide),.44*cos(tide*.83));
        float coil=.81*time-seed-5.8*u+.55*sin(.73*time-2.4*u);
        branch=path==9?float3(.91*sin(tide-3*u),.72*cos(1.32*tide),.52*cos(tide)):
            float3(.57*cos(coil),-.27+.41*sin(coil),.62*sin(1.37*coil-3*u));
    }
    else
    {
        float rise=1.35*time-seed;
        bend=float3(.28*sin(rise),.21*cos(rise),.14*cos(.73*rise));
        branch=path==11?float3(.53*sin(rise),.38+.51*cos(rise),.28*cos(.68*rise)):
            float3(.64*sin(a-u),-.33+.49*cos(1.27*a),.74*sin(a));
    }
    float3 move=lerp(bend,branch,b);
    // Propagation differs with the attachment. Keep the amplitude small
    // on the puffer's face and the whale's very short swept keel.
    float roll=1.75*time-seed;
    if(style==2)move.z+=.16*sin(roll);
    else if(style==3)move.x+=.42*sin(roll-3.1*u);
    else if(style==4)move+=.33*sin(roll)*float3(sin(seed),.63,cos(seed));
    else if(style==5)move.z+=.21*cos(roll);
    else if(style==6)move.x+=.33*sin(roll);
    else if(style==7)move.y+=.24*sin(roll);
    else if(style==8)move.y+=.26*cos(.51*roll+u);
    else if(style==9)move.x+=.37*sin(roll-2*u);
    else if(style==10)move.x+=.22*sin(.74*roll);
    else if(style==11)move.x+=.46*sin(2.6*time-seed-2*u);
    else if(style==12)move+=float3(.62*sin(1.3*roll-4*u),.17*cos(roll),.34*sin(roll));
    float flare=abs(_AspectCue.x-_BackStyle.w)<.5?_AspectCue.y:0;
    p+=d.w*span*k*u*smoothstep(.0,.72,u)*(move*(1+.38*flare)+float3(0,.38*flare,0));
}

half4 BackSurface(float3 c,float3 n,float3 v,float3 pos,float2 uv,float4 d,float2 element,float2 path)
{
    float time=_AspectCue.z;
    float k=element.y, b=path.y, u=saturate(d.y), phase=d.z;
    float rim=pow(1-saturate(abs(dot(n,v))),2.4);
    float key=saturate(dot(n,normalize(float3(-.44,.8,-.53))));
    float gloss=pow(saturate(dot(reflect(normalize(float3(.44,-.8,.53)),n),v)),18);
    float ridge=1-smoothstep(.04,.29,abs(uv.x));
    float vein=sin(19*uv.x+7*u+.49*sin(pos.z*18+10*u));
    float edge=d.x>69.5?1:rim*.48+.22*ridge;
    float3 body=c*(.7+.39*key+.067*n.y+.023*vein);
    float3 light=0;
    float wave=7*u+phase;
    float pulse=.5+.5*cos(wave-1.67*time);
    float alpha=.35+.29*rim+.12*pulse;
    [branch] if(element.x<1.5)
    {
        float heat=.5+.5*sin(wave-4.69*time+1.11*vein);
        float seam=smoothstep(.38,.92,c.r)*(.73+.27*heat);
        light=float3(1,.41,.03)*(.12+.28*heat)*(.37+edge+u*.4);
        if(path.x==1)light+=b*float3(.38,.18,.04)*pow(pulse,4)*(.43+edge);
        if(path.x==2)
        {
            float flow=.5+.5*cos(13*u+phase+2.4*time+.84*vein);
            // Cold basalt catches blue skylight on the exposed planes.
            // Keep the ember colour confined to the actual cut channels.
            body=lerp(body,body*(.84+.16*seam)+float3(.064,.071,.102)*
                (key+.53*rim)*(1-seam),b);
            light=lerp(light,float3(1,.49,.088)*seam*(.27+.51*flow),b);
        }
    }
    else if(element.x<2.5)
    {
        float gleam=pow(.5+.5*cos(wave+2.9*n.z-1.42*time),7);
        light=float3(.43,.82,1)*(.19*rim+.33*gleam+.23*gloss);
        if(path.x==3)light+=b*float3(.23,.55,.69)*(gleam+.39*ridge)*(.39+edge);
        if(path.x==4)
        {
            float flurry=.5+.5*sin(22*u+2.13*time+phase+.83*vein);
            light=lerp(light,float3(.91,.93,1)*(.14*flurry+.17*edge+.09*pulse),b);
        }
    }
    else if(element.x<3.5)
    {
        float sprout=pow(pulse,3);
        light=float3(.59,.84,.17)*(.07+.28*sprout)*(.34+edge);
        if(path.x==5)light=lerp(light,float3(1,.51,.26)*(.13+sprout*.17)*(.37+edge),b);
        if(path.x==6)
        {
            body*=1+b*.06*vein;
            light=lerp(light,float3(1,.36,.09)*(.14*rim+.27*sprout*edge),b);
        }
    }
    else if(element.x<4.5)
    {
        float surge=.5+.5*cos(2.2*wave-4.7*time+.52*vein);
        light=float3(.39,.69,1)*(.16+surge*.32)*(.24+edge);
        if(path.x==7)
        {
            float wind=.5+.5*cos(phase+8*u-2.21*time+.62*sin(8*uv.x+time));
            body*=1+.14*b*(wind-.5);
            light=lerp(light,float3(.54,.85,1)*(.17*rim+.18*wind+.23*BackFlash(phase,u)),b);
        }
        if(path.x==8)light+=b*float3(.56,.78,1)*(.21+edge)*(.28*pow(surge,6)+BackFlash(phase,u));
    }
    else if(element.x<5.5)
    {
        light=float3(.47,.57,1)*(.14*pulse+.24*edge+.18*gloss);
        if(path.x==9)
        {
            float silk=.5+.5*sin(12*u+4*uv.x+phase-1.35*time+1.3*pulse);
            float3 pearl=lerp(float3(.81,.64,.98),float3(.48,.9,.85),silk);
            body=lerp(body,pearl,b*(.34+.29*silk));
            light=lerp(light,pearl*(.08*pulse+.19*rim),b);
            alpha=lerp(alpha,(.13+.24*silk+.17*rim)*(1-.62*u),b);
        }
        if(path.x==10)
        {
            float violet=.21+.59*pow(pulse,3);
            body*=1-b*.29;
            light=lerp(light,float3(.57,.079,1)*violet*(.17*ridge+.7*edge+.21*rim),b);
        }
    }
    else
    {
        float flash=pow(pulse,5);
        light=float3(1,.69,.21)*(.14*rim+.29*gloss+(.14+.25*edge)*flash);
        if(path.x==11)light+=b*float3(.35,.24,.13)*(.25+edge)*(.51+.49*sin(wave-time*1.23));
        if(path.x==12)
        {
            float streak=pow(.5+.5*cos(14*u+phase-time*4.8),9);
            light=lerp(light,float3(1,.63,.23)*(streak*(.32+.69*edge)+.13*rim),b);
        }
    }
    float3 color=SRGBToLinear(saturate(body+.082*gloss+k*light));
    if(d.x>70.5)return half4(color*(alpha+.04*rim),alpha);
    return half4(color,1);
}
