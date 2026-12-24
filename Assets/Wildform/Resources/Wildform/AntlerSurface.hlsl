// Antlers.cs supplies the growth coordinates. Flutes follow each beam as
// it twists, then open into a fan on each palm. Only light travels along
// this grain. Cutting across it is reserved for fractures and side veins.
struct AntlerGrain
{
    float h, flute, rib, edge, rim;
    float light, gloss, fine, comb;
    float3 p;
};

float AntlerWave(float x) { return saturate(.5+.5*cos(x)); }

// Stages 2, 3, 4 and 5 introduce separate layers of workmanship. The base
// rank can interpolate during growth. Each path starts a new set of layers.
float4 AntlerLayers(float rank)
{
    return saturate(5*rank-float4(1,2,3,4));
}

float3 FireAntler(AntlerGrain g,float4 stage,int path,float4 layer)
{
    float t=_AspectCue.z, h=g.h, f=g.flute;
    float plume=f+.91*sin(7*h+sin(f)-1.6*t);
    float fire=AntlerWave(11*h-3.2*t+1.4*sin(plume));
    float ember=pow(AntlerWave(plume),6)*(.56+.44*g.comb);
    float heat=saturate(.64*h+.19*g.rib+stage.y*(.23*fire+.17*ember));
    float3 c=lerp(float3(.36,.092,.12),float3(1,.49,.12),heat);
    c*=.51+.51*g.light+.12*g.rib;
    c+=float3(1,.41,.08)*(.21*g.edge+stage.x*.31*ember);
    c*=1-.64*stage.z*pow(AntlerWave(f+2.9),2);
    c+=float3(1,.48,.12)*g.comb*(.19+.27*fire)*stage.x;
    c+=float3(1,.65,.16)*stage.w*ember*(.43+.55*fire);

    [branch] if(path==1) // Phoenix: swept barbs on either side of a gold quill
    {
        float vane=abs(sin(.5*(f-1.7*h)));
        float barbs=pow(AntlerWave(47*h-9*vane+layer.y*2.3*vane*vane),4)*g.fine;
        float shaft=1-smoothstep(.034,.16,vane);
        float split=pow(AntlerWave(2*plume+2*h),6)*layer.z;
        float3 rose=lerp(float3(.57,.032,.21),float3(1,.43,.057),.65*h+.32*fire);
        c=lerp(c,rose*(.53+.48*g.light+.21*g.rib),.72);
        c+=float3(1,.69,.18)*(.31*shaft+layer.x*.27*g.edge+layer.y*.34*barbs+.23*split);
        c+=float3(1,.86,.46)*layer.w*(shaft+.61*split)*(.29+.67*fire);
    }
    else if(path==2) // Caldera: broken plates lift away from the fissures
    {
        float fault=f+1.1*abs(sin(8*h+sin(f)))+.46*abs(sin(27*h+f));
        float seam=abs(sin(.5*fault));
        float crossCut=abs(sin(13*h+1.8*abs(sin(f))+.53*cos(25*h+f)));
        float crack=min(seam,lerp(1,crossCut*1.87,layer.y));
        float plate=smoothstep(.026,.21,crack);
        float3 basalt=float3(.097,.049,.11)+float3(.24,.16,.19)*g.light*(AntlerWave(fault+1.7)+.47*g.comb);
        c=lerp(c,basalt,(.72+.28*layer.x)*plate);
        float ooze=1-smoothstep(.025,.32+.09*layer.z,crack);
        c+=float3(1,.22,.021)*ooze*(.62+.52*fire);
        c+=float3(1,.81,.23)*layer.w*(1-smoothstep(.015,.097,crack))*(.46+.54*fire);
    }
    float flecks=SunDust(g.p*12.1,t*3.1);
    c+=float3(1,.684,.246)*stage.z*flecks*(.47+.62*fire);
    return c+float3(1,.58,.25)*(.39*g.rim+.23*g.gloss);
}

float3 FrostAntler(AntlerGrain g,float4 stage,int path,float4 layer)
{
    float h=g.h, f=g.flute, t=_AspectCue.z;
    float plane=sin(f+.81*h);
    float cut=smoothstep(-.09,.09,plane);
    float glint=pow(AntlerWave(11*h-1.45*t+sin(f)),5);
    float3 blue=lerp(float3(.32,.59,.79),float3(.042,.185,.472),stage.z);
    float3 c=lerp(blue,float3(.78,.955,1),.33*h+.23*g.light+.22*g.edge);
    c*=.49+.39*g.light+stage.x*(.21*cut-.092);
    c+=float3(.37,.79,1)*(.16*stage.y*glint*g.rib+.16*stage.w*g.edge);
    c+=float3(.58,.91,1)*g.comb*(.24+.34*glint);

    [branch] if(path==3) // Glacier: long cuts, split faces and refracted rims
    {
        float facet=sin(f+1.45*h+layer.z*abs(sin(f+3.8*h)));
        float fracture=abs(facet-.74*abs(sin(9*h+f))+.23);
        float seam=1-smoothstep(.015,.09,fracture);
        float bevel=1-smoothstep(.03,.21,abs(facet));
        c=lerp(c,float3(.045,.218,.61),(.31+.33*layer.x)*(1-cut));
        c+=float3(.39,.98,1)*(.23*bevel+.49*layer.y*seam*g.fine+.17*layer.z*step(.1,facet));
        float3 prism=.56+.44*cos(float3(0,2,4)+6*facet+4*g.rim+.42*t);
        c+=layer.w*(.28*bevel+.43*g.rim+.26*g.edge)*prism;
    }
    else if(path==4) // Snowfall: fine rime combed out from a satin spine
    {
        float spine=abs(sin(.5*f));
        float comb=AntlerWave(58*h-12*spine+1.9*sin(4*h+f));
        float lace=pow(comb,4)*AntlerWave(6*spine+12*h);
        float drift=smoothstep(.69-.37*layer.x,1,h+.23*g.rib+.14*sin(f));
        float dust=SunDust(g.p*16.1,t*1.9);
        float3 snow=lerp(float3(.33,.496,.737),float3(1,.984,.965),.41*g.light+.19*g.rib+.19*drift);
        c=lerp(c,snow,.26+.49*drift);
        c+=float3(.79,.92,1)*(.14*g.rim+g.fine*(.085*layer.y*comb+.25*layer.z*lace));
        c+=layer.w*drift*(.026+.85*dust);
    }
    return c+float3(.69,.925,1)*(.28*g.rim+.4*g.gloss);
}

float3 BloomAntler(AntlerGrain g,float4 stage,int path,float4 layer)
{
    float h=g.h, f=g.flute;
    float spine=abs(sin(.5*f+.26*sin(8*h)));
    float sap=1-smoothstep(.026,.21,spine);
    float pulse=pow(AntlerWave(10*h-1.91*_AspectCue.z+sin(f)),3);
    float leaf=pow(AntlerWave(34*h-8*spine),5)*g.fine;
    float3 jade=lerp(float3(.16,.286,.126),float3(.047,.382,.259),stage.x);
    float3 c=lerp(jade,float3(.71,.856,.294),.46*h+.23*g.rib+.24*sap);
    c*=.47+.55*g.light+.17*leaf*stage.y;
    c=lerp(c,float3(1,.44,.38),stage.z*.52*g.edge);
    c+=float3(.79,.99,.365)*(.17*sap*(.56+pulse)+stage.w*.21*g.edge);
    c+=float3(.86,.94,.56)*(.26*g.comb+.137*stage.y*leaf);

    [branch] if(path==5) // Orchard: translucent blush over nested leaf folds
    {
        float fold=AntlerWave(17*h-5*spine*spine+1.3*sin(f));
        float lip=pow(fold,8)*layer.z;
        float blush=smoothstep(.52-.29*layer.y,.99,h+.11*g.rib+.13*fold);
        float3 petal=lerp(float3(.73,.121,.33),float3(1,.728,.617),.42*h+.31*g.light+.21*fold);
        c=lerp(c,petal,blush);
        c+=float3(1,.75,.55)*(.14*layer.x*leaf+.22*lip*blush+.17*pulse*sap+.15*g.comb);
        c=lerp(c,float3(1,.93,.798),layer.w*saturate(.51*g.rim+.39*g.edge+.18*lip));
    }
    else if(path==6) // Briar: opposing twists meet under a dark lacquer
    {
        float outer=abs(sin(.5*f+4*h+.4*sin(9*h)));
        float inner=abs(sin(.5*f-5*h+2.3));
        float coils=min(outer,lerp(1,inner,layer.z));
        float vein=1-smoothstep(.008,.137,coils);
        float3 bark=lerp(float3(.064,.035,.107),float3(.476,.159,.221),.31*g.light+.29*g.edge+.4*g.rib);
        c=lerp(c,bark,(.71+.29*layer.x)*(1-.34*vein));
        c+=float3(.38,.69,.086)*(.39*vein+.19*layer.y*leaf*g.edge);
        c+=float3(.58,1,.27)*layer.w*pow(vein,3)*(.32+.59*pulse);
        c+=float3(.39,.287,.165)*g.comb*(.32+.51*pulse);
    }
    return c+float3(.963,.962,.66)*(.24*g.rim+.23*g.gloss);
}

float3 StormAntler(AntlerGrain g,float4 stage,int path,float4 layer)
{
    float h=g.h, f=g.flute, t=_AspectCue.z;
    float bend=f-3.5*h+.93*sin(7*h+.62*sin(f));
    float current=pow(AntlerWave(bend),6);
    float rush=pow(AntlerWave(12*h-3.1*t+sin(f)),4);
    float thread=pow(AntlerWave(2*bend+sin(19*h)),9)*g.fine;
    float3 c=lerp(float3(.28,.241,.53),float3(.099,.068,.294),stage.y);
    c+=float3(.28,.35,.61)*(.31*g.light+.28*current+.27*g.rib+.17*g.edge);
    c+=float3(.52,.79,1)*(.21*current*(.48+stage.x*rush)+.37*stage.z*thread);
    c+=float3(.68,.92,1)*stage.w*pow(current,5)*(.26+.54*rush)*(.49+.51*g.comb);
    c+=float3(.39,.72,.99)*g.comb*(.38+.49*rush);

    [branch] if(path==7) // Tempest: wrap the swept flutes in curling slipstreams
    {
        float swell=f-(4+4*layer.x)*h;
        float eddy=swell+(1+.81*layer.y)*sin(8*h+.94*sin(swell)-.8*t);
        float curl=AntlerWave(eddy);
        float crest=pow(curl,6)+.49*layer.z*pow(AntlerWave(2*eddy+.89),5);
        float3 wave=lerp(float3(.065,.128,.3),float3(.163,.624,.733),.52*curl+.37*g.light);
        c=lerp(c,wave,.72);
        c+=float3(.56,.91,1)*crest*(.27+.24*rush);
        c+=float3(.68,.97,1)*layer.w*(.34*g.rim+.18*g.edge+.23*curl*rush+.21*g.comb);
    }
    else if(path==8) // Lightning: a travelling surge through fixed, forked cracks
    {
        float tilt=abs(frac(4.8*h+.31*sin(f))-.5);
        float crack=f+3.91*tilt+layer.y*1.32*abs(frac(10*h)-.5);
        float fork=abs(sin(.5*crack+3.73*h+tilt));
        float vein=min(abs(sin(.5*crack)),lerp(1,1.52*fork,layer.z));
        float glow=1-smoothstep(.014,.31,vein);
        float arc=1-smoothstep(.012,.089,vein);
        float flash=pow(AntlerWave(8*h-5.3*t+.65*sin(f)),9);
        c=lerp(c,float3(.187,.056,.41)+.18*current,.57);
        c+=float3(.19,.49,1)*glow*(.43+.36*layer.x);
        c+=float3(.75,1,1)*arc*(.47+.71*layer.w*flash);
        c+=float3(.44,.71,1)*layer.w*flash*(.3*glow+.34*g.edge);
    }
    return c+float3(.65,.895,1)*(.31*g.rim+.32*g.gloss);
}

float3 MoonAntler(AntlerGrain g,float4 stage,int path,float4 layer)
{
    float h=g.h, f=g.flute, t=_AspectCue.z;
    float nacre=AntlerWave(f+.93*sin(5*h+.62*t)+3*g.rim);
    float lustre=.24*g.light+.22*g.rib+.16*nacre+.12*g.edge;
    float3 shell=lerp(float3(.409,.381,.62),float3(.083,.057,.25),stage.z);
    float3 c=lerp(shell,float3(.768,.875,1),lustre);
    c+=float3(.96,.72,.98)*(.12*stage.x*nacre*nacre+.146*stage.y*pow(g.rib,4));
    c+=float3(.63,.89,1)*stage.w*(.18*g.edge+.23*g.rim);
    float3 pearl=.65+.35*cos(float3(4.2,2.1,0)+4*g.rim+f+2.1*nacre);
    c+=pearl*(.14*stage.y*nacre+g.comb*(.26+.28*nacre));

    [branch] if(path==9) // Aurora: view-dependent iridescence between folds
    {
        float curtain=f+1.61*layer.x*sin(h*5.3+.48*t+sin(f))+.59*t;
        float sweep=AntlerWave(curtain+4*g.rim);
        float silk=pow(sweep,8)+layer.z*.73*pow(AntlerWave(2*curtain-1.25),5);
        float shift=AntlerWave(curtain+3*h+layer.w*(1.3*t+2.9*g.rim));
        float3 hue=lerp(float3(.55,.18,.946),float3(.078,.926,.792),shift);
        c=lerp(c,hue*(.33+.41*g.light+.27*sweep),.85);
        c+=float3(.64,1,.94)*(.18*g.rim+.26*silk+.22*layer.y*pow(sweep,12)+.19*g.comb);
        c+=hue*(.22*layer.w*g.edge+.31*layer.z*silk);
    }
    else if(path==10) // Eclipse: dark scoops, lit only along the opposing lips
    {
        float hook=3*h+layer.y*1.28*sin(4.72*h);
        float scoops=min(abs(sin(.5*f+hook)),lerp(1,abs(sin(.5*f-hook)),layer.z));
        float edge=1-smoothstep(.012,.111,scoops);
        float reflection=AntlerWave(8*h-.85*t+sin(f));
        float3 glass=lerp(float3(.028,.016,.063),float3(.247,.109,.362),.35*g.light+.44*g.rib);
        c=lerp(c,glass,.94);
        c+=float3(.56,.246,1)*(.084*reflection+.28*g.rim+.24*edge+.25*g.comb);
        c+=float3(1,.908,.758)*layer.x*(.17*g.edge+.17*edge*g.light);
        c+=float3(.927,.846,1)*layer.w*(.68*g.rim+.67*edge*reflection);
    }
    return c+float3(.823,.889,1)*(.28*g.rim+.32*g.gloss);
}

// Sunstone keeps the warm mineral grain and the shallow pool of light
// inside a palmate rack. Its smaller brow fan receives only the reflection.
float3 SunAntler(AntlerGrain g,float3 paint,float2 uv,int role,float4 stage,int path,float4 layer)
{
    bool palm=role==1 || role==2;
    float h=g.h, x=uv.x, t=_AspectCue.z;
    float ridge=palm ? x*30 : g.flute;
    float fluting=ridge+1.6*sin(h*6.9+(palm?ridge*.4:sin(ridge)))+.23*sin(h*19+ridge);
    float lines=cos(fluting*3)+.63*cos(fluting*7);
    float3 c=paint*(.584+.56*g.light+.081*lines);
    c+=float3(.94,.797,.56)*(.348*g.rim+.34*g.gloss);
    if(!palm)
    {
        float bark=sin(2*fluting)+.41*cos(5*fluting);
        float twine=pow(AntlerWave(ridge+1.35*sin(7.4*h)+bark*.419),4);
        c*=.79+.195*twine+.103*bark;
        c+=float3(.951,.878,.771)*(.268*twine+.184*g.rim)*g.light;
        c+=float3(1,.55,.15)*(.095*stage.x*twine+.123*stage.y*g.edge+.068*stage.z*g.rib);
        c+=float3(1,.91,.59)*stage.w*.19*twine*AntlerWave(10*h-1.7*t);
    }
    else
    {
        float hollow=1-smoothstep(.036,.41,abs(h-.36));
        float pool=role==1?hollow*(1-smoothstep(.35,.87,abs(x))):0;
        float gleam=pow(AntlerWave(65*h+5*x+.67*sin(t*1.8)+.33*lines-1.571),4);
        float dust=SunDust(g.p*9.3,t*2.4)+.82*SunDust(g.p*17.6+.03,t*-3.13);
        float ripple=sin(112*h+7*x+.83*sin(11*x-1.4*t));
        c+=float3(1,.55,.191)*(stage.y*pool*(1.05+.57*gleam+.12*ripple)+.28*stage.x*g.edge);
        c+=float3(1,.86,.51)*(dust*1.68*stage.w+.19*g.rim+.053*g.edge*lines);
        float frill=smoothstep(.883,.986,h)*(.73+.27*uv.y);
        c=lerp(c,float3(1,.779,.435)+float3(.47,.188,.147)*g.rim,.38*stage.z*frill);
    }
    [branch] if(path==11) // Daybreak: split the raised ridges into gilded blades
    {
        float dawn=AntlerWave(8*h-1.29*t+sin(ridge));
        float bevel=pow(AntlerWave(ridge),3);
        float blade=pow(AntlerWave(ridge*2+1.26),6)*g.fine;
        // Blush at the heel, then narrow paired rays of polished gold.
        float3 sunrise=lerp(float3(.67,.157,.188),float3(1,.693,.172),.62*h+.36*bevel);
        c=lerp(c,sunrise,.39+.34*layer.x*g.rib)*(.6+.32*g.light);
        c+=float3(1,.724,.274)*(.17*bevel+.12*layer.y*g.rib+.39*layer.z*blade+.26*g.comb);
        c+=float3(1,.953,.667)*layer.w*(.29*g.rim+.17*g.edge+.32*bevel*dawn);
    }
    else if(path==12) // Starfall: the light runs down the grain into the lip
    {
        float track=pow(AntlerWave(2*fluting),7);
        float fall=pow(AntlerWave(15*h+3.3*t+2*sin(ridge)),4);
        float run=track*(.15+.15*layer.x+(.21*layer.y+.39*layer.z)*fall);
        c=lerp(c,float3(.91,.403,.089),.1+.062*layer.w);
        c+=float3(1,.837,.53)*g.fine*(run+.11*layer.w*fall*g.rib)*(palm?.73:.34);
        if(!palm)c*=float3(.878,.834,.801);
    }
    return c;
}

float3 AntlerSurface(float3 paint,float3 p,float3 n,float3 view,float4 data,float2 uv,float4 detail,float2 path)
{
    float3 info=data.xyz/max(.001,data.w);
    int element=(int)round(info.x);
    int id=(int)round(path.x);
    // 0 beam, 1 palm, 2 brow palm, 3 tine, 4 spur, 5 burr.
    int role=(int)round(detail.z);
    bool palm=role==1 || role==2;
    float rank=info.y;
    if(abs(info.z-_AspectChange.x)<.43)rank=lerp(_AspectChange.z,rank,_AspectChange.w);
    float4 stage=AntlerLayers(rank), layer=AntlerLayers(path.y);
    float3 key=normalize(float3(-.32,.83,-.47));
    AntlerGrain g;
    g.p=float3(abs(p.x),p.yz);
    // A spur sprouts near the tip of a mature tine. Its base inherits the
    // parent's glaze instead of starting the wood-to-ivory gradient over.
    g.h=role==4?lerp(.63,1,saturate(detail.y)):saturate(detail.y);
    g.rim=1-saturate(abs(dot(n,view)));
    g.rim*=g.rim;
    g.light=saturate(.45+.55*dot(n,key));
    g.gloss=pow(saturate(dot(n,SafeNormalize(key+view))),19);

    // Integer winding counts meet across the tube seam. Tube caps have
    // no radial coordinates, so give the atan2 there a defined direction.
    float angle=atan2(uv.y,dot(uv,uv)<.00001?.001:uv.x);
    float winding=role==0?7:role==3?3:role==4?2:9;
    // Palm x traverses one scallop per unit, with its ridge at k + 1/2.
    // Sunstone retains the original -1..1 coordinate across the whole cup.
    float fan=element==6?uv.x*(role==1?30:10):(uv.x-.5)*6.2831853;
    float crosswise=palm?fan:angle*winding;
    float bend=palm?fan*.267:angle*2;
    float wander=.76*sin(6.2*g.h+bend)+.16*sin(17*g.h+crosswise);
    g.flute=crosswise+wander*(palm?1-saturate(uv.y):1);
    g.rib=palm?saturate(uv.y):pow(AntlerWave(g.flute),2);
    g.edge=palm?smoothstep(.807,1.053,g.h+.12*g.rib):smoothstep(.69,1,g.h+.08*g.rib);
    // Suppress the finest combs on distant crowns and on tapering points.
    g.fine=1-smoothstep(.91,2.9,fwidth(g.flute)+7*fwidth(g.h));
    // Strands wander around the relief. An intermittent second glint on
    // the shoulder of each groove makes the polished surface read in shade.
    float strand=g.flute*3+1.31*sin(8*g.h+bend)+.46*sin(21*g.h+g.flute);
    float grain=cos(strand)+.54*cos(g.flute*7+sin(strand));
    g.comb=pow(AntlerWave(strand+.76),6)*g.fine*(.42+.58*AntlerWave(9*g.h+bend));
    float3 horn=paint*(.59+.476*g.light+.089*g.rib+.074*grain*g.fine);
    horn+=float3(.97,.831,.684)*(.21*g.rim+.26*g.gloss+.125*g.rib*g.light);
    float3 c=horn;
    [branch] if(element==1)c=FireAntler(g,stage,id,layer);
    else if(element==2)c=FrostAntler(g,stage,id,layer);
    else if(element==3)c=BloomAntler(g,stage,id,layer);
    else if(element==4)c=StormAntler(g,stage,id,layer);
    else if(element==5)c=MoonAntler(g,stage,id,layer);
    else if(element==6)c=SunAntler(g,paint,uv,role,stage,id,layer);

    // Ivory at the skull, then pigment climbs the beam into its growing
    // tips. A fork already begins partway up its parent, never at the burr.
    float origin=role==0?0:.31;
    float growth=lerp(origin,1,g.h);
    float wash=smoothstep(.79-.77*rank,1,growth+.072*g.rib);
    float coverage=saturate(.36*rank+wash*(.71+.25*rank));
    if(role==5)coverage=.19*rank;
    else if(element==6 || role==3 || role==4)coverage=max(coverage,.95*rank);
    else if(role==0)coverage*=smoothstep(.012,.27,g.h);
    if(element!=6)
    {
        c*=.76+.16*g.light+.129*g.rib+.108*grain*g.fine;
        // Roll the highlights off gently so rime, nacre and silver veins
        // keep their relief even against a nearly white point.
        float3 hot=max(c-.727,0);
        c=min(c,.727)+hot/(1+3.43*hot);
    }
    float pulse=abs(info.z-_AspectCue.x)<.43?_AspectCue.y:0;
    return lerp(horn,c,coverage)+pulse*(.11+.17*g.rim);
}
