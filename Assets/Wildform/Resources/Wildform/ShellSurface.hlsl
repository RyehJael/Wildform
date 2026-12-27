// The wave travels around the fitted shell. Faster little rolls catch
// the leading face of each larger swell as it clears the shadow.
float CloudRoll(float angle,float origin,float time)
{
    float turn=angle-.58*time;
    return .62*cos(5*turn+origin+.61*sin(3*turn))+
           .27*cos(9*turn-origin-.41*time)+.14*sin(17*turn+origin);
}

half4 TempestSurface(float3 n,float3 v,float2 uv,float4 d)
{
    float time=_AspectCue.z;
    float head=uv.x-.58*time;
    float roll=CloudRoll(uv.x,d.z,time);
    float crest=saturate(d.y+.23*roll);
    float rim=pow(1-saturate(abs(dot(n,v))),2.3);
    float key=saturate(dot(n,normalize(float3(-.44,.82,-.42))));
    float curl=sin(4*head+.9*roll+uv.y*4.2);
    float folds=.5+.5*cos(8*head+.75*curl+uv.y*6);
    float wisp=.5+.5*cos(12*uv.y+2.3*curl+2.7*roll);
    float bright=saturate(.56*crest+.27*key+.13*folds+.075*wisp-.09*uv.y);
    float3 cloud=lerp(float3(.071,.104,.22),float3(.24,.43,.57),smoothstep(.04,.7,bright));
    cloud=lerp(cloud,float3(.74,.88,.96),smoothstep(.52,1.11,bright));
    // Scattered light shows through a break in the bank for a moment.
    float flash=pow(saturate(.5+.5*cos(1.73*time+1.22*sin(time*.79))),17);
    float gap=pow(saturate(.5+.5*cos(head*2.0+.3*curl)),5);
    cloud+=float3(.28,.78,.87)*(.2*rim+.46*flash*gap)*(1-.56*crest);
    return half4(SRGBToLinear(saturate(cloud)),1);
}

// The distal coordinate belongs to each individual lamina, spine or
// ribbon. The same deformation runs in the visible and shadow passes.
void ShellBend(inout float3 p,float4 d,float element,float path)
{
    float u=saturate(d.y),a=frac(d.z)*6.34665;
    float time=_AspectCue.z;
    float t=time*1.86+a-3.71*u;
    float beat=.5+.5*sin(t);
    float gust=sin(.86*time+a)+.43*sin(3.57*time-5*u);
    float3 offset;
    if(element<1.5)
    {
        float fire=time*6.1+a-4.5*u;
        offset=float3(sin(fire)+.34*cos(2.3*fire),.73*cos(fire*.87),.51*sin(1.41*fire));
        if(path==1)offset=offset*.68+float3(sin(a+time*2),1.21*beat,.97*gust);
        if(path==2)offset*=.35;
    }
    else if(element<2.5)
    {
        offset=float3(.34*sin(t),.46*beat,.16*cos(a+t));
        if(path==3)offset=float3(.16*gust,.79*pow(beat,5),.24*beat);
        if(path==4)offset=float3(.92*gust,-.93*beat,.32*cos(t));
    }
    else if(element<3.5)
    {
        float curl=sin(time*1.32+a);
        offset=float3(.69*gust,cos(t*.79),.82*curl);
        if(path==5)offset=float3(cos(a)*curl,.74*beat,sin(a)*curl);
        if(path==6)offset=float3(-cos(a)*beat,.61*sin(t),-sin(a)*beat);
    }
    else if(element<4.5)
    {
        offset=float3(gust,.44*cos(2*t),1.4*beat);
        if(path==7)offset=float3(cos(t),.79*gust,sin(t));
        if(path==8)offset=float3(sin(27*time+a),1,cos(31*time+a))*pow(.5+.5*sin(5*time+a*.17),10);
    }
    else if(element<5.5)
    {
        offset=float3(.42*sin(t),.62*cos(t),.41*beat);
        if(path==9)offset=float3(gust,.96*sin(t),.79*cos(t*.61));
        if(path==10)offset=float3(cos(a)*sin(t*.67),-.87*beat,sin(a)*cos(t*.69));
    }
    else
    {
        offset=float3(.19*gust,.71*beat,.37*sin(t));
        if(path==11)offset=float3(cos(a)*beat,sin(.99*time+a*.17),.57*cos(t));
        if(path==12)offset=float3(.63*sin(t),-.92*beat,1.28*gust);
    }
    p+=d.w*u*u*offset;
}

half4 ShellFold(float3 c,float3 n,float4 uv,float4 d,float2 element,float2 path,
    float grain,float sun,float gloss,float edge)
{
    float time=_AspectCue.z;
    int mode=(int)round(d.x);
    // Phase occupies [0,.99) above an integer glow level. Use the same
    // boundary for both so interpolation cannot wrap a zero phase to one.
    float level=floor(d.z+.001);
    float u=saturate(d.y),a=max(0,d.z-level)*6.34665;
    float weight=level/31.0;
    float t=1.36*time-7*u+a;
    float pulse=.5+.5*cos(t);
    float shine=.21+.34*pulse;
    // The cross section is local to a single fold, from its root at the
    // spine to its free end. Keep fine inlays locked to the animated mesh.
    if(round(uv.z)==6)
    {
        float x=uv.x,r=abs(x);
        float midrib=1-smoothstep(.018,.068,r);
        float border=smoothstep(.83,.96,r);
        float3 inlay=0;
        if(element.x<1.5)
        {
            float core=abs(x+.29*sin(11*u+a)*sin(3.14159*u));
            float heat=.5+.5*sin(7*u+2*grain-4*time+a);
            inlay=float3(1,.51,.08)*(.4+.6*heat)*(1-smoothstep(.03,.32,core));
        }
        else if(element.x<2.5)
        {
            float cut=abs(frac(4.2*u+.33*x+.14*sin(a))-.5);
            inlay=float3(.58,.96,1)*(.38*border+.42*(1-smoothstep(0,.045,cut)));
        }
        else if(element.x<3.5)
        {
            float vein=abs(sin(16*u-3.5*r+r*r));
            float branch=(1-smoothstep(.02,.16,vein))*(1-border);
            inlay=float3(.8,1,.32)*(.68*midrib+.33*branch+.19*border);
            if(path.x==6)inlay=lerp(inlay,inlay.rbg,path.y);
        }
        else if(element.x<4.5)
        {
            float arc=path.x==8?path.y:0;
            float flash=pow(.5+.5*cos(4*t+x),6);
            float crack=abs(x-.53*arc*(abs(frac(3*u)*2-1)-.5));
            inlay=float3(.69,.88,1)*(.31*border+(1-smoothstep(.02,.09,crack))*(.3+1.3*flash));
        }
        else if(element.x<5.5)
        {
            float stria=.5+.5*cos(27*u+6*x*x-time);
            inlay=lerp(float3(.98,.51,.99),float3(.35,.98,1),stria)*(.27+.54*edge+.37*border);
            if(path.x==10)inlay*=1-.74*path.y;
        }
        else
        {
            float flare=pow(.5+.5*cos(14*u-2*time+a),5);
            inlay=float3(1,.85,.37)*(.39*border+midrib*(.7+.72*flare));
        }
        c+=inlay*(.34+.31*element.y)*saturate(.26+uv.y);
    }
    if(element.x<1.5)shine=.68+.38*sin(t*3.5+grain*1.2);
    else if(element.x<2.5)shine=.22+.33*pulse+edge*.51;
    else if(element.x<3.5)shine=.21+.29*pulse+.16*sun;
    else if(element.x<4.5)shine=.29+.57*pow(.5+.5*sin(4*t),3);
    else if(element.x<5.5)shine=.32+.26*cos(.71*t)+.61*edge;
    else shine=.36+.64*pow(pulse,4)+.31*gloss;
    if(path.x==3)shine+=path.y*.72*pow(.5+.5*cos(2.4*time-10*u),7);
    if(path.x==8)shine+=1.5*path.y*pow(.5+.5*sin(5*time-.84*u+.17*a),12);
    if(path.x==10)shine*=.47+edge;
    if(path.x==12)shine+=.84*path.y*pow(.5+.5*sin(4.4*time-17*u+a),8);
    float3 shaded=c*(.64+.44*sun+.07*n.y+.045*grain);
    float3 light=lerp(c,sqrt(saturate(c)),.46);
    shaded+=light*(weight*(shine+.21*edge)+.14*edge)+gloss*(element.x==3?.09:.19);
    float alpha=1,brightness=1;
    if(mode==65)
    {
        float ribbon=.5+.5*sin(14*u+3.7*uv.x+a-1.69*time+grain*.32);
        alpha=.13+.22*ribbon+.17*edge;
        if(path.x==9)
        {
            shaded=lerp(shaded,lerp(float3(.78,.61,1),float3(.51,.95,.91),ribbon),.53);
            alpha*=.85-.36*u;
        }
        brightness=alpha+.037*edge;
    }
    return half4(SRGBToLinear(saturate(shaded))*brightness,alpha);
}

half4 ShellSurface(float3 c,float3 n,float3 v,float3 pos,float4 uv,float4 d,float2 element,float2 path)
{
    float time=_AspectCue.z;
    int mode=(int)round(d.x);
    float u=saturate(d.y);
    float edge=pow(1-saturate(abs(dot(n,v))),2.1);
    float sun=saturate(dot(n,normalize(float3(-.51,.86,-.46))));
    float gloss=pow(saturate(dot(n,normalize(float3(-.4,.84,-.63)+v))),21);
    float grain=sin(pos.x*32+sin(pos.z*29)+pos.y*14);
    half4 result=0;
    [branch] if(mode==68)
        result=TempestSurface(n,v,uv.xy,d);
    else if(mode==67)
    {
        // Heat advects out of the lake, across the lip and through each
        // channel. The narrow banks cool much faster than the core.
        float rush=19*u-time*3.6;
        float boil=.5+.5*cos(rush+sin(uv.y*19+uv.x*8)+1.25*grain);
        float lake=1-step(.01,abs(d.z));
        float core=lerp(1-smoothstep(.44,.98,abs(uv.x)),1-.36*u,lake);
        float heat=core*(.39+.41*boil+.26*sin(1.71*rush+uv.y*4));
        c=lerp(c*.88,float3(1,.89,.32),saturate(heat));
        c.r+=.29*core;
        result=half4(SRGBToLinear(saturate(c)),1);
    }
    else if(mode==66)
    {
        // Light follows the ridges in the continuous belly lining.
        float live=.5+.5*cos(time*2.24-12*uv.y-u*4);
        float3 color=c*(.72+.37*sun+.06*n.y+.032*grain);
        color+=element.y*(c+.28)*uv.x*(.04+.13*live)+.09*gloss;
        result=half4(SRGBToLinear(saturate(color)),1);
    }
    else result=ShellFold(c,n,uv,d,element,path,grain,sun,gloss,edge);
    return result;
}
