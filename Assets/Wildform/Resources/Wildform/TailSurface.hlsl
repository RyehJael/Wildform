// Coordinates follow each articulated strand or blade. Sway is a distance
// supplied by that structure. Roots, scutes and supported seams stay fixed.
void TailBend(inout float3 p,float4 detail,float element,float path)
{
    float age=_AspectCue.z, u=detail.y, phase=detail.z*6.283185;
    float wave=age*2.2+phase-u*6.17;
    float3 d=float3(sin(wave),.56*cos(wave),.33*sin(wave*.71));
    if(element==1)d+=float3(.36*sin(wave*2),.55+.41*sin(age*6+phase-9*u),0);
    if(element==2)d*=.22;
    if(element==3)d*=.46;
    if(element==4)d+=.45*float3(cos(4*age-8*u),sin(wave*2),0);
    if(path==10)
    {
        float drift=age*1.13+phase-u*6.9;
        float pull=smoothstep(.47,.97,cos(age*.8+phase))*smoothstep(.64,.99,u);
        d=float3(sin(drift-2.7*pull),-.49+.68*cos(drift),-.95*pull);
    }
    else if(path==9)d=float3(.72*cos(wave),sin(wave)+.24*sin(2*wave),.31*sin(.9*wave));
    else if(path==3)d=0;
    else if(path==2 || path==6)d*=.22;
    p+=detail.w*smoothstep(.07,1,u)*d;
}

float TailThread(float x,float size)
{
    // The filament fades into the underlying pigment at long distances.
    float w=max(.002,fwidth(x));
    return (1-smoothstep(size,size+w,abs(x)))*(1-smoothstep(.18,.55,w));
}

float3 TailSurface(float3 paint,float3 n,float3 v,float4 data,float4 uv,float4 detail,float2 path,inout float glow)
{
    int type=(int)round(detail.x);
    int family=(int)round(data.x), id=(int)round(path.x);
    float age=_AspectCue.z, u=detail.y, lane=detail.z;
    float across=uv.x, depth=uv.y;
    bool hair=type==54 || type==56;
    bool feather=type==55;
    bool foil=type==57 || type==58;
    bool ridge=type>=59;
    float power=saturate(data.y);
    float stage=path.y;
    float front=smoothstep(.73-stage,1.39-stage,u);
    float mixPath=stage*(.27+.73*stage+1.17*(1-stage)*front);
    float reveal=power*(.17+.83*smoothstep(.71-power,1.14-.82*power,u));
    if(type==53)reveal*=smoothstep(.13,.34,u);
    float rim=pow(1-saturate(abs(dot(n,v))),2.45);
    float lip=smoothstep(.63,.985,abs(across));
    if(type==53)lip*=.41;
    float phi=u*7.9+lane*5.57;
    float roll=sin(1.7*age-phi);
    float crosswave=sin(6.28*across+lane*3+depth*.66);
    float grain=across*(hair?113:foil?55:83)+depth*21+3.5*sin(phi+.9*depth);
    if(feather)grain=142*u-27*abs(across)+4*sin(12*u);
    float fiber=sin(grain)*(1-smoothstep(.48,3.1,fwidth(grain)));
    float vein=TailThread(across,.035);
    float glint=TailThread(across-.52*sin(phi+.46*depth),.023);
    float edge=saturate(.32*lip+.72*rim);
    float streak=.5+.5*cos(6*across+depth*3+phi*.47);
    float3 natural=paint;
    paint*=1+(hair || feather?.093:.039)*fiber+.065*streak;
    if(feather || ridge)paint+=.065*vein;
    if(foil)paint*=1+.078*cos(across*16+.53*sin(6*u));
    float3 c=paint;
    float light=0;
    if(family==1)
    {
        // Hot pigment wells up between the ridges, then travels outwards.
        float ember=pow(.5+.5*sin(12*u+crosswave*1.4+lane*9-4.31*age),3);
        c+=float3(.32,.21,.038)*(.58*ember+glint+edge);
        light=.18+.28*ember;
        if(id==1)
        {
            float quill=TailThread(across-.23*sin(13*u+roll),.065);
            float blaze=quill+.66*edge+.72*ember*smoothstep(.39,.91,u);
            c=lerp(c,paint*float3(1.14,.85,.92)+blaze*float3(.71,.51,.12),mixPath);
            light+=mixPath*(.24+.33*blaze);
        }
        if(id==2)
        {
            float fault=abs(sin(8*across+depth*3+floor(u*8)*.56+u*3.7+lane*2));
            float seam=TailThread(fault,.052)+.57*glint;
            float heat=seam*(.63+.42*ember)+edge*.18;
            float3 glass=paint*float3(.55,.61,.74)+float3(.075,.055,.09)*streak;
            c=lerp(c,glass+float3(1.2,.32,.029)*heat,mixPath);
            light=lerp(light,.66*heat,mixPath);
        }
    }
    else if(family==2)
    {
        float cut=.5+.5*cos(6.6*across+depth*5+lane*3.5+2*u);
        float prism=smoothstep(.54,.61,cut);
        c+=float3(.14,.21,.26)*(.62*prism+glint+rim);
        light=.07+.2*rim;
        if(id==3)
        {
            float face=sin(across*8.7+depth*4+u*3+lane*7);
            float facet=.23+.44*step(0,face)+.27*step(.72,face);
            float flare=TailThread(face,.026)+glint*.58;
            c=lerp(c,paint*(.5+.68*facet)+float3(.47,.88,1)*(.45*edge+.52*flare+.11*prism),mixPath);
            light+=mixPath*.24*(flare+rim);
        }
        if(id==4)
        {
            float pearl=.61+.14*roll+.21*depth+.23*rim;
            c=lerp(c,lerp(paint,float3(.94,.96,1),.41*pearl)+.048*fiber+.083*edge,mixPath);
        }
    }
    else if(family==3)
    {
        // Leaf veins fork out from the shaft. In wood these become grain.
        float rib=TailThread(sin(32*u-4*abs(across)+lane),.073);
        c+=float3(.19,.24,.055)*(.34*rib+vein+.32*lip);
        if(id==5)
        {
            float blush=smoothstep(.13,.93,.67*u+.46*lip+.11*crosswave);
            c=lerp(c,paint+float3(.29,.13,.093)*blush+float3(.22,.17,.08)*(.74*vein+.28*rib+rim),mixPath);
        }
        if(id==6)
        {
            float groove=pow(.5+.5*sin(32*across+4*depth+1.68*sin(phi*1.3)),5);
            c=lerp(c,paint*(.91-.38*groove)+float3(.26,.117,.052)*(.45*streak+edge+glint),mixPath);
        }
    }
    else if(family==4)
    {
        float gust=.5+.5*sin(4*across+phi+depth*3-3.3*age);
        c+=float3(.096,.132,.25)*(gust+glint+.74*rim);
        light=.08+.14*gust*rim;
        if(id==7)
        {
            float jet=TailThread(across-.53*sin(phi-1.2*age+depth),.086);
            c=lerp(c,paint*(.74+.47*gust)+float3(.13,.51,.52)*(.48*jet+edge+gust*.27),mixPath);
        }
        if(id==8)
        {
            float charge=pow(saturate(.5+.5*cos(4.6*age-5*u+lane*2)),6);
            float bolt=.29*(4*abs(frac(4.1*u+.32*lane)-.5)-1)+.1*sin(u*47+lane);
            float arc=TailThread(across-bolt,.035)+.23*glint+.46*vein;
            // Spirit tails conduct a narrow warm current to the tip.
            if(abs(data.z-64*data.w)<.01 && data.w>.01)
            {
                float spark=smoothstep(.68,.97,paint.r);
                c=lerp(c,paint+float3(1,.47,.09)*(.09*edge+.26*arc*charge),mixPath);
                light+=mixPath*(.24*arc+spark*(.87+.6*charge));
            }
            else
            {
                c=lerp(c,paint+float3(.44,.59,1.21)*(edge*.58+arc*(.47+.82*charge)),mixPath);
                light+=mixPath*.6*arc*(.5+charge);
            }
        }
    }
    else if(family==5)
    {
        float drift=age*1.39-phi+across*2.1+depth*1.8;
        float satin=.5+.5*cos(drift);
        c+=float3(.18,.21,.31)*(.51*satin+rim+glint*.56);
        light=.14+.21*rim;

        if(id==10)
        {
            float fringe=pow(lip,3)+rim*1.23+.35*glint+.12*vein;
            float3 shadow=paint*float3(.43,.32,.59)+float3(.035,.01,.061)*satin;
            c=lerp(c,shadow+float3(.52,.13,.88)*fringe*(.71+.29*satin),mixPath);
            light=lerp(light,.38*fringe,mixPath);
        }
    }
    else
    {
        float sun=.5+.5*cos(4*across+depth*2+lane*2+u*8-age*1.3);
        c+=float3(.28,.18,.052)*(.45*sun+edge+.7*vein);
        light=.16+.18*edge;
        if(id==11)
        {
            float day=smoothstep(.16,.88,.42*u+.68*sun);
            c=lerp(c,lerp(paint,float3(.97,.3,.25),.39*(1-day))+float3(.47,.32,.14)*(day+edge+glint*.39),mixPath);
            light+=mixPath*.18*day;
        }
        if(id==12)
        {
            float run=frac(.79*u-.37*age+lane+.21*across);
            float gold=pow(run,4)*(1-smoothstep(.87,.99,run));
            c=lerp(c,paint*(.71+.22*sun)+float3(.97,.63,.19)*(gold+.45*glint+.5*edge),mixPath);
            light+=mixPath*.52*gold;
        }
    }
    glow+=reveal*light;
    return lerp(natural,c,reveal);
}

// Like the mane's polar veil, the light is carried by fine strands inside
// a wave. Use material coordinates so it follows a moving lock or fin.
float4 TailAurora(float3 pigment,float3 n,float3 v,float4 uv,float4 detail,float stage)
{
    int mode=(int)round(detail.x);
    bool dock=mode==53;
    bool web=mode==57 || mode==58;
    bool hair=mode==54 || mode==55 || mode==56;
    // Tuft fibres may start very near the last joint. Fade over the
    // length of the fibre itself, independent of its station on the stem.
    float t=mode==56?abs(uv.w):detail.y;
    float lane=detail.z, age=_AspectCue.z;
    bool bridge=dock && lane>.25;
    float phase=lane*6.283;
    float across=uv.x;
    float face=saturate(abs(dot(n,v)));
    float path=stage*(.48+.52*smoothstep(.71-stage,1.34-stage,t));
    float veil=dock?smoothstep(.17,.42,t):1;
    float fade=smoothstep(.72,1,t);

    // On a foil the filaments radiate from the stock. Each brush or
    // plume has a separate slip of light with its own travelling crest.
    float flow=(web?6.5:12.0)*t-1.35*age+phase;
    float strand=across+(web?.053:.19)*(sin(flow)+.36*sin(1.8*flow+.69*age+phase));
    float ribbon=strand*(web?3:1);
    float core=pow(saturate(1-abs(ribbon+.18)),5);
    float coarse=42*ribbon+1.7*uv.y;
    float fine=101*ribbon+8*t-.84*age;
    float silk=lerp(.24,pow(.5+.5*cos(coarse),5),1-smoothstep(.65,3,fwidth(coarse)));
    float fibre=lerp(.19,pow(.5+.5*sin(fine),8),1-smoothstep(.65,3,fwidth(fine)));
    float dust=Sparkle(float2(49*t-age*.93,4*ribbon+phase),age);
    float aurora=.5+.5*sin(4.8*t+phase+.78*strand-.58*age+.35*cos(flow));
    float3 polar=lerp(float3(.77,.55,.97),float3(.36,.96,.87),aurora);
    float gleam=.26*core+.13*silk+.19*fibre+.06*sin(flow);
    float3 mist=lerp(polar,float3(.95,.94,1),.095+gleam+.61*dust);
    float body=hair?(mode==56?.108:.23):web?.34:dock?.39:.19;
    float coverage=(body+gleam*.82+.83*dust)*pow(face,.83);
    coverage*=1-(web?.76:.92)*fade;
    if(dock)coverage=max(coverage,bridge?.39:.47*(1-smoothstep(.36,.82,t)));
    if(web)coverage=max(coverage,.4*(1-smoothstep(.04,.24,t)));
    float dissolve=path*veil;
    float alpha=lerp(1,saturate(coverage),dissolve);
    return float4(lerp(pigment,mist,veil*saturate(1.29*path)),alpha);
}
