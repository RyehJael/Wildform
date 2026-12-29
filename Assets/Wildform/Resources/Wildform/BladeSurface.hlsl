// The same growth field drives the keratin, the Aspect veins and the light
// moving through them. It lives on the crest, so it bends with the profile
// and meets across the rounded edge of each blade.
struct BladeGrain
{
    float growth, channel, flow, spine, lip;
    float rib, fine;
};

BladeGrain BladeRelief(int role,float t,float s)
{
    BladeGrain g;
    if(role==10)
    {
        // Sabre. Nested arcs sweep from the brow along the cutting edge.
        float bow=sin(3.141593*t), keel=s+.34*bow;
        g.growth=t;
        g.channel=keel*(7.3+2.2*bow);
        g.flow=t-.12*keel*keel;
        g.spine=1-smoothstep(.02,.17,abs(keel));
        g.lip=smoothstep(.69,.98,-s)+.38*smoothstep(.82,1,s);
    }
    else if(role==11)
    {
        // Hatchet. The layers wrap over a recessed chamber. A wave opens
        // from its throat, crosses the dome and spills over the back.
        float2 vault=float2(.71*s,1.58*(t-.58)+.18*s*s);
        float arch=length(vault);
        g.growth=saturate(.83*t+.24*arch);
        g.channel=14*(arch-.29*s+.25*t);
        g.flow=.62*arch+.5*t+.22*s;
        g.spine=1-smoothstep(.014,.102,abs(arch-.43-.12*s));
        g.lip=smoothstep(.76,.988,t+.14*s*s);
    }
    else if(role==12)
    {
        // The rear spur carries a single tapering duct out of the vault.
        g.growth=.45+.55*t;
        g.channel=5.2*s-1.82*t;
        g.flow=.64+.74*t+.07*s;
        g.spine=1-smoothstep(.035,.31,abs(s-.35*t));
        g.lip=smoothstep(.67,.97,s);
    }
    else
    {
        // Paired sails. The pleats spread from a short shared root up to
        // the scalloped rims. Light rolls from one sail into the other.
        float rise=.5+.5*s, fan=(t-.43)/(.71+.55*rise);
        g.growth=rise;
        g.channel=35*fan+1.6*rise*rise;
        g.flow=.76*rise+.48*t+.13*fan*fan+(role==14?.19:0);
        g.spine=1-smoothstep(.018,.115,abs(rise-.78+.06*cos(g.channel)));
        g.lip=smoothstep(.75,.99,rise);
    }
    g.fine=1-smoothstep(.82,2.82,fwidth(g.channel)+6*fwidth(g.flow));
    g.rib=lerp(.39,pow(AntlerWave(g.channel),2),g.fine);
    return g;
}

float3 BladeInlay(BladeGrain g,float3 c,int element,int path,float4 stage,float4 layer)
{
    float f=g.channel, h=g.flow, time=_AspectCue.z;
    float vein=g.spine, lip=g.lip;
    [branch] if(element==1)
    {
        float flame=f+1.34*sin(7*h-2.3*time+.57*sin(f));
        float heat=AntlerWave(11*h-3.3*time+sin(flame));
        float ember=pow(AntlerWave(flame),4)*g.fine;
        float tongues=pow(AntlerWave(flame*2+3*h),5)*g.fine;
        c*=1-stage.z*.42*(1-ember)*(1-lip);
        c+=float3(1,.32,.047)*(.19*vein+stage.x*.31*ember+stage.y*.32*heat*(lip+ember));
        c+=float3(1,.76,.32)*stage.w*heat*(.36*vein+.51*tongues);
        [branch] if(path==1) // Phoenix. Barbs light in sequence off the gilded keels.
        {
            float vane=abs(sin(.5*f));
            float barb=pow(AntlerWave(39*h-8*vane-1.2*time),5)*g.fine;
            c=lerp(c,float3(.83,.073,.224),(.13+.35*layer.x)*vane);
            c+=float3(1,.55,.16)*(.16*g.rib+.37*layer.y*barb+.29*layer.z*lip*heat);
            c+=float3(1,.87,.64)*layer.w*pow(g.rib,3)*(.37+.58*heat);
        }
        else if(path==2) // Caldera. Cooling plates separate over a slower melt.
        {
            float fracture=abs(sin(.5*f+1.07*abs(sin(7*h))+.28*abs(sin(22*h+f))));
            float joint=abs(sin(11*h+.82*abs(sin(f))))*1.82;
            float seam=min(fracture,lerp(1,joint,layer.y));
            float basalt=smoothstep(.033,.27,seam);
            float melt=AntlerWave(8*h+1.36*time+sin(f));
            c=lerp(c,float3(.125,.065,.115)+.14*g.rib,(.34+.57*layer.x)*basalt);
            c+=float3(1,.185,.025)*(1-basalt)*(.31+.6*layer.z*melt);
            c+=float3(1,.72,.16)*layer.w*(1-smoothstep(.01,.14,seam))*(.45+.55*melt)*g.fine;
        }
    }
    else if(element==2)
    {
        float split=sin(f+.53*h);
        float flash=pow(AntlerWave(9*h-.97*time+split),5);
        float shard=smoothstep(-.09,.09,split);
        c*=.88+.23*shard-.24*stage.y*(1-shard);
        c+=float3(.53,.84,1)*(.14*lip+.22*stage.x*g.rib+.41*stage.z*flash*vein);
        c=lerp(c,float3(.83,.956,1),stage.w*.45*(.36*flash+.64*lip));
        [branch] if(path==3) // Glacier. Broad blue faces catch a refracted double edge.
        {
            float cut=sin(.68*f+1.94*abs(sin(6*h+.48*f)));
            float glint=1-smoothstep(.016,.19,abs(cut));
            float3 prism=.5+.5*cos(float3(0,2,4)+6*cut+.53*time);
            c=lerp(c,float3(.049,.222,.54),(.19+.46*layer.x)*smoothstep(-.1,.1,cut));
            c+=float3(.24,.91,1)*(.51*layer.y*glint+.29*layer.z*shard*flash);
            c+=layer.w*prism*(.32*lip+.57*glint*g.fine);
        }
        else if(path==4) // Snowfall. A fine branching frost settles down into the grooves.
        {
            float drift=smoothstep(.63-.42*layer.x,1,g.growth+.18*g.rib+.093*sin(f));
            float comb=pow(AntlerWave(42*h-9*abs(sin(.5*f))),5)*g.fine;
            float fall=pow(AntlerWave(18*h+1.68*time+3*sin(f)),4)*g.rib;
            c=lerp(c,float3(.91,.927,.992),drift*(.28+.4*layer.y));
            c+=float3(.7,.94,1)*(.34*layer.z*comb+.47*layer.w*fall);
        }
    }
    else if(element==3)
    {
        float curl=abs(sin(.5*f));
        float sap=AntlerWave(8*h-.99*time-1.6*curl);
        float veins=pow(AntlerWave(32*h-6*curl+1.25*curl*curl),6)*g.fine;
        c*=1-.23*stage.y*curl;
        c+=float3(.64,.93,.26)*(.21*vein+.24*stage.x*g.rib*sap+.27*stage.y*veins);
        c+=float3(1,.81,.37)*(.19*stage.z*lip+.43*stage.w*pow(sap,5)*veins);
        [branch] if(path==5) // Orchard. Rosy folds slowly open from the midrib.
        {
            float fold=AntlerWave(f+.94*sin(6*h-.41*time));
            float flush=smoothstep(.6-.28*layer.x,.99,g.growth+.22*fold-.16*curl);
            c=lerp(c,float3(.96,.32,.49)+fold*float3(.04,.35,.19),flush*(.32+.49*layer.y));
            c+=float3(1,.71,.29)*(.41*layer.z*veins*flush+.57*layer.w*pow(fold,7)*sap*lip);
        }
        else if(path==6) // Briar. Cross-grained bark wraps the green wood.
        {
            float knot=sin(f+2.4*sin(8*h+.41*f));
            float bark=smoothstep(-.54,.19,knot);
            float thorn=pow(AntlerWave(21*h-6*abs(knot)),4)*g.fine;
            c=lerp(c,float3(.14,.053,.081)+float3(.26,.16,.07)*bark,.21+.51*layer.x);
            c+=float3(.78,.41,.13)*(.27*layer.y*thorn+.31*layer.z*vein*sap);
            c+=float3(.81,.91,.38)*layer.w*.39*pow(g.rib,3)*thorn;
        }
    }
    else if(element==4)
    {
        float eddy=sin(.47*f+1.51*sin(6*h-1.13*time));
        float squall=AntlerWave(13*h-2.1*time+2*eddy);
        float arc=abs(sin(.54*f+.34*abs(sin(17*h))));
        float charge=pow(AntlerWave(7*h-4*time),5);
        c*=1-.37*stage.x*squall;
        c+=float3(.35,.8,1)*(.17*vein+.47*stage.y*charge*lip+.3*stage.z*(1-smoothstep(.02,.19,arc))*g.fine);
        c+=float3(.57,.76,1)*stage.w*.29*g.rib*squall;
        [branch] if(path==7) // Tempest. Wind shear rolls the dark bands back on themselves.
        {
            float pull=AntlerWave(f*.75+3*eddy+1.8*time);
            float foam=pow(AntlerWave(13*h-2.45*time+4*pull+eddy),5)*g.fine;
            c=lerp(c,float3(.041,.13,.23),(.23+.48*layer.x)*pull);
            c+=float3(.23,.88,.83)*(.34*layer.y*foam+.23*layer.z*lip*pull);
            c+=float3(.63,.86,1)*.38*layer.w*foam*charge;
        }
        else if(path==8) // Lightning. Build a charge then discharge into lateral cracks.
        {
            float fault=abs(sin(.57*f+1.34*abs(sin(12*h))+.31*abs(sin(33*h+f))));
            float fork=abs(sin(12*h+abs(sin(f))))*2.2;
            float strike=pow(AntlerWave(1.91*time+.4*sin(7*time)-1.8*h),12);
            float wire=1-smoothstep(.025,.18,min(fault,lerp(1,fork,layer.y)));
            c*=1-.28*layer.x*(1-wire);
            c+=float3(.45,.68,1)*(.21*wire+.36*layer.z*strike*vein);
            c+=float3(.79,.9,1)*layer.w*wire*strike*g.fine;
        }
    }
    else if(element==5)
    {
        float tide=AntlerWave(8*h+.72*sin(.54*f)-.69*time);
        float pearl=AntlerWave(.75*f+2.5*tide);
        c*=1-.32*stage.y*(1-pearl);
        c+=float3(.67,.62,1)*(.19*lip+.22*stage.x*pearl+.18*stage.z*vein*tide);
        c+=float3(.62,.91,1)*.33*stage.w*pow(tide,3)*g.rib;
        [branch] if(path==9) // Aurora. Translucent folds, lit from the inside.
        {
            float fold=AntlerWave(.7*f+2.9*sin(5*h-.91*time)+.71*time);
            float3 silk=lerp(float3(.73,.58,.944),float3(.46,.923,.89),fold);
            c=lerp(c,silk,.23+.36*layer.x+.14*layer.y*tide);
            c+=silk*(.18*layer.z*fold+.24*layer.w*pow(fold,5)*tide);
        }
        else if(path==10) // Eclipse. Ink streams wind around a violet seam.
        {
            float coil=.5*f+1.81*sin(5*h+.68*time+1.74*tide);
            float dusk=AntlerWave(coil);
            float seam=1-smoothstep(.021,.28,abs(sin(coil)));
            c=lerp(c,float3(.067,.026,.112),(.28+.64*layer.x)*(.53+.47*dusk));
            c+=float3(.57,.154,1)*(.42*layer.y*seam+.29*layer.z*lip*tide);
            c+=float3(.76,.48,1)*.37*layer.w*pow(tide,4)*seam;
        }
    }
    else if(element==6)
    {
        float burnish=AntlerWave(6*h-.74*time+.52*sin(f));
        float ray=pow(AntlerWave(f*.96+1.02*h),4)*g.fine;
        c*=1-.25*stage.y*(1-g.rib);
        c+=float3(1,.61,.11)*(.21*vein+.33*stage.x*ray+.19*stage.z*burnish*lip);
        c+=float3(1,.87,.39)*.54*stage.w*pow(burnish,3)*g.rib;
        [branch] if(path==11) // Daybreak. A rose flush unfurls into a pale gold horizon.
        {
            float dawn=AntlerWave(5*h-.67*time+.29*sin(f));
            float gleam=pow(AntlerWave(12*h-1.34*time+.73*g.rib),4);
            c=lerp(c,float3(1,.34,.28),(.23+.45*layer.x)*(1-dawn));
            c+=float3(1,.64,.27)*(.29*layer.y*gleam+.31*layer.z*ray*dawn);
            c=lerp(c,float3(1,.946,.722),.62*layer.w*gleam*lip);
        }
        else if(path==12) // Starfall. Fine descending glints leave long amber wakes.
        {
            float run=AntlerWave(8*h+2.52*time+3.42*sin(f*.49));
            float track=pow(g.rib,3)*g.fine;
            c=lerp(c,float3(.138,.094,.251),(.23+.41*layer.x)*(1-track)*(1-lip));
            c+=float3(1,.59,.19)*(.34*layer.y*track+.52*layer.z*run*track);
            c+=float3(1,.93,.81)*layer.w*pow(run,9)*(.71*track+.28*vein);
        }
    }
    return c;
}

half4 BladeSurface(float3 paint,float3 n,float3 view,float2 uv,float4 detail,float4 data,float2 path)
{
    int role=(int)round(detail.z), id=(int)round(path.x);
    float3 info=data.xyz/max(.001,data.w);
    int element=(int)round(info.x);
    float rank=info.y, t=saturate(detail.y);
    if(abs(info.z-_AspectChange.x)<.43)rank=lerp(_AspectChange.z,rank,_AspectChange.w);
    BladeGrain g=BladeRelief(role,t,uv.y);
    float3 key=normalize(float3(-.32,.83,-.47));
    float light=saturate(.45+.55*dot(n,key));
    float gloss=pow(saturate(dot(n,SafeNormalize(key+view))),21);
    float rim=1-saturate(abs(dot(n,view)));
    float grain=cos(3*g.channel+1.32*sin(12*g.flow+g.channel))*g.fine;
    float3 c=paint*(.62+.42*light+.11*g.rib+.044*grain);
    c+=float3(.981,.846,.735)*(.076*g.lip+.067*g.spine+.134*rim*rim+.21*gloss);
    // Gilding follows the existing flutes. As a new Aspect takes the
    // surface it displaces the enamel from the lip down to the socket.
    bool grown=detail.w>1.5;
    float myth=grown?0:detail.w*(1-rank);
    [branch] if(myth>0)
    {
        float3 nacre=lerp(float3(1,.59,.12),float3(1,.963,.77),saturate(.25*g.growth+.56*g.spine+.62*gloss+.26*grain));
        float vane=pow(AntlerWave(1.86*g.channel+.71*sin(18*g.flow)),5)*g.fine;
        float flare=smoothstep(.03,.39,g.growth);
        float fillet=smoothstep(.36,.88,g.lip)+g.spine*.64+vane*flare*.56;
        float recess=(1-g.rib)*(1-g.spine);
        c=lerp(c,float3(.076,.049,.147),myth*recess*.53);
        c=lerp(c,nacre,myth*saturate(fillet)*(.42+.58*flare));
        c+=myth*float3(.067,.167,.19)*pow(g.rib,3)*flare;
    }
    [branch] if(element>0)
    {
        float wash=smoothstep(.87-.78*rank,1,g.growth+.15*g.rib);
        float coverage=saturate(.49*rank+.58*wash);
        if(grown && element==3)
        {
            // A vein runs up the centre of each folded leaflet and divides
            // toward both margins. Flowers keep a bright throat and thin lip.
            float side=abs(uv.y);
            float midrib=1-smoothstep(.025,.09,side);
            float edge=smoothstep(.81,.97,side);
            float comb=pow(AntlerWave(39*t-6*side+2*side*side),9);
            float vein=(1-edge)*comb*(1-midrib);
            float bud=saturate(1-1.35*t);
            float leaf=1-step(.45,abs(detail.w-2));
            float flower=1-step(.45,abs(detail.w-7));
            c=paint*(.49+.63*light+.11*rim);
            c+=leaf*float3(.45,.62,.18)*(.31*midrib+.19*edge+.21*vein);
            c+=flower*float3(1,.63,.18)*(.29*bud+.22*edge+.09*comb);
            c+=.064*gloss;
        }
        else
        {
            // Retain the values of individual layers. A hot seam, for
            // example, stays bright beside an almost black flake of basalt.
            float mixIn=grown?(id==2?.22:.57):1;
            c=lerp(c,BladeInlay(g,c,element,id,AntlerLayers(rank),AntlerLayers(path.y)),coverage*mixIn);
        }
    }
    if(abs(info.z-_AspectCue.x)<.43)c+=_AspectCue.y*(.12+.15*rim);
    float3 hot=max(c-.78,0);
    c=min(c,.78)+hot/(1+4.5*hot);
    float3 rgb=SRGBToLinear(saturate(c));
    if(_WriteDepth<.5 && id==9)
    {
        // Fade out from the depth-writing root, retaining a bright fine rim.
        float film=smoothstep(.19,.84,t)*path.y*smoothstep(.02,.69,g.growth);
        float alpha=1-film*(.76-.21*rim-.16*g.rib-.14*g.spine);
        return half4(rgb*(alpha+.094*film*rim),alpha);
    }
    return half4(rgb,1);
}
