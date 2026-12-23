// Only sculpted surfaces, optics and free-standing effects use these materials.
// The skin underneath them retains its natural pigment and markings.
float AspectHash(float2 p)
{
    float3 h=frac(p.xyx*float3(.1031,.11369,.13787));
    h+=dot(h,h.yzx+19.19);
    return frac((h.x+h.y)*h.z);
}

float3 AspectTint(int element)
{
    if(element==1)return float3(1,.255,.038);
    if(element==2)return float3(.38,.895,1);
    if(element==3)return float3(.51,.926,.265);
    if(element==4)return float3(.609,.414,1);
    if(element==5)return float3(.36,.6,1);
    return float3(1,.775,.183);
}

// Purpose-built lobes have anatomical UVs. Use the length of the tongue,
// petal or feather for the effect, independent of its orientation on screen.
float Sparkle(float2 q,float time)
{
    float seed=AspectHash(floor(q));
    float2 star=abs(frac(q)-.5+.39*(float2(seed,frac(seed*17))-.5));
    float rays=length(star)+4.8*sqrt(star.x*star.y);
    return (1-smoothstep(.07,.43,rays))*(.58+.42*sin(36*seed+3*time));
}

float4 DesignSurface(float3 paint,float3 p,float3 n,float3 v,float4 data,float4 param,float4 detail)
{
    float phase=detail.z;
    float time=_AspectCue.z;
    float h=detail.y;
    float x=param.x;
    float face=saturate(abs(dot(n,v)));
    float rim=(1-face)*(1-face);
    float3 info=data.xyz/max(data.w,.001);
    float rank=info.y;
    float pulse=(abs(info.z-_AspectCue.x)<.43)?_AspectCue.y:0;
    int mode=(int)round(detail.x);
    float3 key=normalize(float3(-.32,.83,-.47));
    float light=saturate(.45+.55*dot(n,key));
    float spec=saturate(dot(n,normalize(key+v)));
    float2 q=float2(abs(p.x)+p.z*.657,p.y-.61*p.z+.177*abs(p.x));
    float3 c=paint;
    float alpha=1;
    if(mode==13)
    {
        // A wide diffuse body carries thin curls of denser condensation.
        // Fade to zero around the silhouette and at the dissipating tip.
        float drift=phase+time*2.37-h*7.53;
        float swirl=sin(drift+2.1*x+1.38*param.y);
        float fine=cos(2.18*drift-3.6*param.y+1.21*swirl);
        float eddy=sin(.79*drift+4.7*param.y+2.9*x+1.13*fine);
        float vapor=saturate(.56+.29*swirl+.185*fine+.175*eddy);
        float plume=smoothstep(0,.095,h)*(1-smoothstep(.18,1,h));
        float opacity=(.052+.51*vapor)*plume*pow(face,2.19);
        if(abs(info.z-_AspectChange.x)<.43)opacity*=_AspectChange.w;
        c=lerp(float3(.49,.83,.99),float3(.96,1,1),vapor);
        alpha=opacity;
    }
    else if(mode==1 || mode==10)
    {
        float z=h*10.4-time*8.5;
        float turbulence=.066*sin(4*x+z+phase)+.044*sin(9*x+1.56*z+phase*2)
            +.027*cos(11*param.y+2.81*z+phase)+.044*sin(z*.64-phase);
        float eddy=sin(6.7*x+.59*sin(phase+z)+1.63*param.y+phase);
        float plume=sin(2*z+.83*eddy+3.53*param.y);
        float heat=1.23-.91*h-.78*pow(1-face,1.29)+turbulence
            +.114*eddy+.068*plume+.052*sin(z*1.56+2*eddy);
        c=lerp(float3(1,.068,.012),float3(1,.39,.015),smoothstep(.03,.42,heat));
        c=lerp(c,float3(1,.78,.045),smoothstep(.42,.67,heat));
        c=lerp(c,float3(1,1,.63),smoothstep(.66,.9,heat));
        c=lerp(c,float3(1,1,.986),smoothstep(.91,1.25,heat));
        if(mode==10)
        {
            c=float3(1,.45+.29*heat,.042);
            alpha=pow(face,2.8)*(.43+.31*turbulence)*(.59+.34*rank)*(1-.61*h);
        }
    }
    else if(mode==11)
    {
        float rise=frac(time*.89+phase);
        c=lerp(float3(1,.92,.28),float3(1,.21,.012),rise);
        clip(sin(rise*3.14159)-.11);
    }
    else if(mode==2)
    {
        float3 f=SafeNormalize(cross(ddy(p),ddx(p)));
        float facet=dot(f,float3(.53,.69,-.5));
        float band=saturate(.5+.5*dot(reflect(-v,f),key));
        float cut=step(h+.17,.911*abs(x));
        c=lerp(paint*.71,float3(.49,.92,1),.26+.34*facet+.24*band);
        c=lerp(c,float3(.25,.56,.91),cut*.32);
        c+=float3(.29,.57,.81)*rim+pow(band,21)*.118+.39*pow(spec,27);
        c+=float3(.62,.78,.89)*pow(saturate(dot(f,normalize(key+v))),21);
    }
    else if(mode==3)
    {
        // Paired herringbone veins and leaf margins follow the midrib.
        float d=abs(x);
        float vein=abs(frac(7*h-1.41*d+.42*d*d)-.5);
        float rib=1-smoothstep(.014,.06,d);
        float lattice=(1-smoothstep(.007,.047,vein))*(1-d*d)*smoothstep(.04,.22,h);
        c*=.66+.39*light+.084*cos(h*23+2*d);
        c+=float3(.21,.22,.029)*(.82*rib+.65*lattice)*(.59+.41*rank);
        c+=float3(.15,.21,.08)*rim+.23*pow(spec,29);
    }
    else if(mode==4)
    {
        float charge=pow(saturate(.5+.5*sin(time*3.6+q.x*2+phase)),12);
        float silver=pow(saturate(.52+.48*n.y),2);
        c=lerp(float3(.13,.105,.29),float3(.465,.354,.77),light);
        c=lerp(c,float3(.77,.79,.99),silver*.69+rim*.34);
        c+=float3(.27,.51,.91)*charge*(.13+.56*rim);
    }
    else if(mode==5 || mode==9)
    {
        float shimmer=mode==9?time:0;
        float shift=sin(5.8*face+3*h+q.x*3.72+sin(q.y*5));
        float3 nacre=lerp(float3(.69,.42,1),float3(.17,.87,.995),.5+.5*shift);
        float stars=(.21+.84*rank)*Sparkle(q*4.6,shimmer)
            +.63*rank*rank*Sparkle(q*10.4,-shimmer*.72);
        float gleam=pow(saturate(.5+.5*cos(4.5*q.y-4*q.x+face*7)),11);
        c=lerp(paint,nacre,.39+.19*shift)*(.81+.18*light);
        c+=float3(.41,.65,.87)*(rim+.38*gleam)+stars+.21*pow(spec,18);
        if(mode==9)
        {
            alpha=saturate(.873-.549*rank+.44*rim+stars+.25*gleam+.15*pulse);
            c+=.078;
        }
    }
    else if(mode==6)
    {
        float sun=pow(saturate(.5+.5*cos(8*h+4*x+face*.8)),6);
        c=lerp(paint*float3(.73,.57,.43),paint*float3(1.31,1.13,.99),light);
        c+=float3(.82,.57,.18)*(.62*sun+.46*rim)+pow(spec,23)*.68;
    }
    else if(mode==7)
    {
        float flash=pow(saturate(.5+.5*sin(time*4.17+phase)),7);
        c=lerp(float3(.265,.37,1),float3(.86,1,1),saturate(.24+face+flash));
        c+=.26*flash;
    }
    else
    {
        c*=.67+.37*light;
        c+=float3(.19,.17,.185)*rim+.18*pow(spec,23);
        if(mode==12)c+=paint*(.14+.15*sin(7*h+phase));
    }
    if(mode!=13)
    {
        // As the rank rises, light spreads from the lip to the base. Fresh
        // growth inherits some of the coat before the final saturated glaze.
        float progress=rank;
        float reveal=1;
        if(abs(info.z-_AspectChange.x)<.43)
        {
            progress=lerp(_AspectChange.z,rank,_AspectChange.w);
            if(_AspectChange.y==0)reveal=_AspectChange.w;
        }
        float tip=smoothstep(.89-.86*progress,1,h);
        float saturation=saturate(.053+.894*progress+.62*tip);
        if(mode==11 || mode==10 || mode==7)saturation=saturate(1.65*progress+.18);
        float3 undercoat=lerp(_BasePigment.rgb*.77,paint,.44)*(.77+.237*light);
        c=lerp(undercoat,c,saturation*reveal);
        c+=pulse*(.12+.23*rim);
        if(mode==10)alpha*=progress;
    }
    return float4(c,alpha);
}

// Use the unposed loft coordinates for the markings. A streak on the flank
// splits along the jaw or turns outward across the paired blades. The bone
// animation and the swim wave then carry the whole pattern with its owner.
float3 WhaleMarking(float3 coat,float4 pos,float4 uv,float4 data,inout float glow)
{
    float3 owner=data.xyz/data.w;
    float3 region=abs(_WhalePanels.xyz-owner.z);
    // Other painted parts on the same animal keep zero coverage.
    float u=0,across=0,mask=0;
    if(region.x<.4)
    {
        u=pos.z/_WhalePanels.w;
        across=uv.y-.16-.125*sin(8*u+.45);
        mask=smoothstep(0,.13,u)*(1-smoothstep(.77,1,u));
    }
    else if(region.y<.4)
    {
        u=-pos.z/_Magic.w;
        across=(abs(uv.y-.036)-.53)*1.39;
        mask=smoothstep(.14,.34,u)*(1-smoothstep(.72,1,u));
        mask*=smoothstep(.16,.4,abs(uv.y-.08));
    }
    else if(region.z<.4)
    {
        u=.48*uv.w+.24*abs(pos.x);
        across=uv.y-.44+.22*sin(8*u);
        mask=smoothstep(.01,.29,uv.w);
    }
    float power=owner.y;
    if(abs(owner.z-_AspectChange.x)<.43)power=lerp(_AspectChange.z,power,_AspectChange.w);
    float pulse=abs(owner.z-_AspectCue.x)<.43?_AspectCue.y:0;
    float time=_AspectCue.z;
    float x=6*u,y=across;
    float2 p=float2(x,y);
    float h=Grain(float3(p*3.1,1));
    float fade=mask*data.w*power;
    float band=1-smoothstep(.1,.49+.23*power,abs(y));
    float3 base=coat,ink=coat;
    float mark=0;
    int element=(int)round(owner.x);
    if(element==1)
    {
        // Folded filaments of lava. A pulse of heat travels towards the tips.
        float r=abs(y+.147*sin(2.7*x+2*h)+.09*sin(7*x-1.9*h));
        float heat=.5+.5*sin(5*x-2*time+4*h);
        mark=1-smoothstep(.018,.055+.13*heat,r);
        mark+=.53*(1-smoothstep(.006,.046,abs(r-.13-.09*h)));
        base=lerp(float3(.2,.042,.104),float3(.93,.146,.014),.67*h+.26*mark);
        ink=lerp(float3(1,.182,.012),float3(1,.91,.28),heat);
    }
    else if(element==2)
    {
        // Crystalline rime in connected, irregular plates.
        float2 facet=p*float2(2.61,2.32)+.43*h;
        facet+=.41*float2(sin(5*y+1.6*x),cos(2*y+3.7*x));
        float ice=HexEdge(facet);
        mark=.7*smoothstep(.427,.49,ice)+.41*smoothstep(.59,.81,h);
        base=lerp(float3(.093,.278,.572),float3(.24,.875,.978),h);
        ink=float3(.76,1,1);
    }
    else if(element==3)
    {
        // Alternating leaf pairs open on either side of a slender vine.
        float stem=y+.095*sin(4*x);
        float leaf=frac(2.2*x+.37*step(0,stem)-1.4*abs(stem));
        float blade=length(float2((leaf-.5)*.84,(abs(stem)-.19)*1.24));
        mark=.79*(1-smoothstep(.117,.178,blade))+(1-smoothstep(.007,.024,abs(stem)));
        base=lerp(float3(.013,.216,.222),float3(.057,.574,.32),h);
        ink=lerp(float3(.44,.925,.305),float3(.966,.943,.496),leaf);
    }
    else if(element==4)
    {
        // Split a stepped discharge as it passes under the cloud bank.
        float bolt=y+.32*abs(frac(1.32*x)-.5)+.184*abs(frac(3.57*x)-.5)-.142;
        float branch=abs(bolt-.34*abs(2*frac(.83*x)-1));
        float edge=min(abs(bolt),branch*1.84);
        mark=(1-smoothstep(.008,.06,edge))*(.47+.6*pow(saturate(.5+.5*cos(3*x-4*time)),4));
        base=lerp(float3(.11,.064,.302),float3(.61,.36,.914),h);
        ink=float3(.584,.932,1);
    }
    else if(element==5)
    {
        float tide=y+.17*sin(2.56*x);
        float light=abs(tide)+.036*sin(x*7);
        mark=1-smoothstep(.013,.056,abs(light-.135));
        mark=.61*mark+1.31*Sparkle(p*4.2,time);
        base=lerp(float3(.121,.115,.442),float3(.412,.342,.806),h);
        ink=lerp(float3(.34,.795,1),float3(.966,.831,1),h);
    }
    else
    {
        // Sweep gilded rays back from the collar. The center of each
        // sunburst is inlaid in the skin under the long rays.
        float2 disk=float2(frac(1.13*x)-.5,y*1.02+.088*sin(5*x));
        float radius=length(disk);
        float angle=atan2(disk.y,disk.x+.00001);
        float ray=pow(saturate(.5+.5*cos(12*angle-5*radius)),4);
        mark=1-smoothstep(.081,.113,radius);
        mark+=1-smoothstep(.008,.029,abs(radius-.152));
        mark+=ray*smoothstep(.152,.2,radius)*(1-smoothstep(.206,.44,radius));
        base=lerp(float3(.628,.201,.026),float3(.992,.633,.076),h);
        ink=float3(1,.91,.407);
    }

    float strength=fade*(.331+.468*band+.18*pulse);
    float bright=saturate(mark*fade*band*(.89+.46*pulse));
    glow+=bright*.85+.18*strength*band;
    return lerp(lerp(coat,base,strength),ink,bright);
}

// Six aperture families retain their proportions. The caustic, pupil and
// outer limbal ring are evaluated independently, even on satellite lenses.
float3 AspectEye(float3 baseColor,float2 uv,float3 n,float3 v,float4 data)
{
    float3 info=data.xyz/max(data.w,.001);
    int element=(int)round(info.x);
    float rank=info.y;
    float pulse=abs(info.z-_AspectCue.x)<.43?_AspectCue.y:0;
    float apply=abs(info.z-_AspectChange.x)<.43 && _AspectChange.y==0?_AspectChange.w:1;
    float d=length(uv);
    float2 p=uv-float2(0,.063);
    float angle=atan2(p.y,p.x+.00001);
    float e=length(p);
    int style=(int)_Vision.x;
    float3 tint=AspectTint(element);
    float3 dark=tint*float3(.12,.085,.16)+float3(.014,.009,.032);
    float pupil=e;
    if(style==1)pupil=length(p*float2(2.37+.71*_Vision.y,.72));
    if(style==2)pupil=length(p*float2(.93,1.28));
    if(style==3)pupil=e*.794;
    if(style==4)pupil=max(abs(p.x),dot(abs(p),float2(.5,.866)));
    if(style==5)pupil=e*(1+.31*cos(4*angle+3.14159));
    if(style==6)pupil=e*(.94-.19*cos(3*angle));
    float fiber=.5+.5*cos(34*angle+6*d+.63*sin(11*angle));
    float field=0;
    float3 hot=1;
    if(element==1)
    {
        float tongue=sin(7*angle+sin(5*angle)+d*6);
        pupil*=1-.34*p.y+.079*tongue;
        field=smoothstep(.15,.84,1-d+.22*tongue);
        hot=float3(1,.88,.17);
    }
    else if(element==2)
    {
        float ice=abs(sin(3*angle));
        pupil*=.914+.17*ice;
        field=max(1-smoothstep(.03,.18,ice),.58*step(.55,cos(12*angle+3*e)));
        hot=float3(.91,1,1);
    }
    else if(element==3)
    {
        float petals=sin((style==5?8:5)*angle);
        pupil*=1+.19*petals;
        field=1-smoothstep(.06,.23,abs(e-.634-.135*petals));
        hot=float3(1,.78,.57);
    }
    else if(element==4)
    {
        float zig=p.y<-.09?-.109:p.y<.11?.114:-.081;
        pupil=lerp(pupil,length(float2(2.1*(p.x-.39*p.y-zig),p.y*.67)),.39);
        field=(1-smoothstep(.03,.13,abs(p.x-.43*p.y-zig)))*.81;
        hot=float3(.52,.96,1);
    }
    else if(element==5)
    {
        float cut=length(p-float2(.245,.126));
        field=smoothstep(.39,.54,cut)*(1-smoothstep(.53,.65,e))+Sparkle(uv*3,0);
        pupil*=.963+.21*cos(angle);
        hot=float3(.94,.93,1);
    }
    else
    {
        float rays=cos(12*angle);
        pupil*=1+.088*rays;
        field=.68*smoothstep(.21,.93,rays)+.48*smoothstep(.18,.81,cos(23*angle));
        hot=float3(1,.986,.73);
    }
    float ring=saturate(1-abs(d-.78)*13);
    float3 iris=lerp(dark,tint,saturate(.63-.46*p.y+.21*fiber+.18*pulse));
    iris=lerp(iris,hot,saturate(field+.35*ring));
    if(style==4)iris*=.54+.59*smoothstep(.251,.478,HexEdge(uv*(4+3*_Vision.y)));
    float open=.521-.163*rank-.09*pulse;
    float3 c=lerp(dark*.43,iris,smoothstep(open-.042,open+.016,pupil));
    c=lerp(c,dark, smoothstep(.845,.99,d));
    c+=hot*.44*(1-smoothstep(.012,.069,abs(pupil-open)));
    c+=float3(.074,.089,.162)*smoothstep(.05,.83,uv.y);
    float mainSpot=1-smoothstep(.11,.165,length(uv-float2(-.264,.376)));
    float pin=1-smoothstep(.043,.066,length(uv-float2(.224,.14)));
    c+=.12*pow(saturate(dot(n,normalize(v+float3(-.52,.78,0)))),21);
    return lerp(baseColor,lerp(c,1,max(mainSpot,pin)),data.w*apply*(.17+.83*rank));
}
