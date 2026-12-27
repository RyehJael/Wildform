// Locks (40), veils (41), bright edges (42), vines (43), ice (44),
// condensation (45) and tendrils (46) share a root-to-tip motion field.
// A detail inherits its parent's motion even on a different mesh grid.
float ManeWave(float angle) { return saturate(.5+.5*cos(angle)); }

// Charge builds quietly, then runs down a single lock in two strokes.
// Separate phases keep a full collar from flashing all at once.
float ManeDischarge(float h,float phase)
{
    float t=frac(_AspectCue.z*.57-.118*h+.47*sin(phase));
    return 1-smoothstep(.003,.084,t)+.49*(1-smoothstep(.002,.026,abs(t-.094)));
}

void ManeBend(inout float3 p,float4 detail,float element,float path)
{
    float h=detail.y, z=detail.z, t=_AspectCue.z;
    float freeEnd=smoothstep(.015,.8,h)*(.54+.46*h);
    float a=t*1.52-h*6.7+z;
    float3 drift=float3(.62*sin(a),.64*cos(a*.83),.38*cos(a));
    [branch] if(element==1)
    {
        // Heat rises in twisting columns. Black glass yields slowly while
        // a fire plume opens with a wide stroke and a loose, flicking tip.
        float heat=5.9*t-10*h+z+.63*sin(a);
        drift=float3(.56*sin(heat)+.28*sin(1.79*heat),.37+.56*cos(heat),.4*sin(heat*1.31));
        if(path==1)drift=lerp(drift,float3(.89*sin(a),.27+.71*cos(a),.52*sin(.79*a)),.78);
        if(path==2)drift=.17*drift+float3(.18*sin(a),.19*cos(a),.098*sin(a*.91));
    }
    else if(element==2)
    {
        float fall=1.14*t+z-4*h;
        drift=path==4?float3(.89*sin(fall),.47*cos(1.39*fall),.5*sin(.86*fall)):drift*(path==3?.052:.21);
        if(detail.x==45)
        {
            // The fold immediately underneath the lock stays attached.
            // Lower down, denser currents part and roll behind one another.
            float eddy=2.17*t-7.67*h+z;
            drift=float3(.43*sin(eddy)+.23*cos(1.91*eddy-z),
                -.51-.27*cos(eddy*.79+z),.31+.39*cos(eddy*1.17)+.11*sin(2*eddy));
        }
    }
    else if(element==3)
    {
        float bud=1.14*t+z-h*(path==6?9.2:3.76);
        float bloom=.43+.4*sin(bud*.52);
        drift=float3(bloom*cos(bud),.68*sin(bud),.49*cos(bud*.88+z));
        if(path!=5)drift*=path==6?.24:.63;
    }
    else if(element==4)
    {
        float gust=2.72*t+z-h*9+.54*sin(a*.93);
        float twist=gust*(path==7?1.16:1);
        drift=float3(.84*sin(twist),.89*cos(twist),.45*sin(gust*.49));
        if(path==8)drift=.32*drift+.69*ManeDischarge(h,z)*float3(sin(z),cos(z),.38);
    }
    else if(element==5)
    {
        float tide=t*1.12-h*7.2+z;
        drift=float3(.83*sin(.87*tide),.66*cos(tide)+.28*sin(tide*1.61),.42*cos(.61*tide));
        if(path==10)
        {
            // The skeletal curl leads. A slower second wave travels from
            // root to tip, leaving a little slack behind the closing hook.
            float pull=.94*t-5.1*h+z+.45*sin(.41*t+z);
            float follow=1.32*pull-2.8*h+.5*z;
            drift=float3(.61*sin(pull)+.23*sin(follow),
                -.34+.19*cos(1.41*pull),.49*cos(.76*pull)+.24*cos(follow));
        }
    }
    else
    {
        float lift=1.49*t-5.7*h+z;
        if(path==11)drift=float3(.49*sin(lift),.17+.38*cos(.74*lift),.31*cos(lift));
        else if(path==12)drift=float3(.71*sin(lift),.53*cos(lift),.37*cos(lift*1.37));
        else drift*=.51;
    }
    // A pulse opens the collar around the temples. A long parting
    // carries that pulse along the shoulder with a delayed return.
    if(_ManeStyle.x>=13 && detail.x<=43 && path!=9)
    {
        float wave=1.22*t-.32*z-4.3*h;
        float yieldToWind=element==2?.17:path==6 || path==2?.25:1;
        float3 roll=_ManeStyle.x==13?
            float3(.34*sin(wave),.26*cos(wave),.19*sin(.76*wave)):
            float3(.41*sin(wave-2*h),.31*cos(1.24*wave),.54*sin(.7*wave));
        drift+=roll*yieldToWind*_ManeStyle.y;
    }
    // CPU skinning settles the hair against the ground. Spend less of
    // the remaining flutter near the floor, especially on hanging drops.
    p+=drift*freeEnd*detail.w*smoothstep(.012,.29,p.y);
}

struct ManeGrain
{
    float h, x, phase, face, rim, fine, aa, comb, silk, edge, spine;
    float4 stage, layer;
};

// Preserve narrow highlights on receding locks while suppressing aliasing
// on the last few pixels at each tapered end.
float ManeLine(float distance,float width,float aa)
{
    float extent=width+aa;
    return (1-smoothstep(width*.19,extent,abs(distance)))*width/(width+.51*aa);
}

// The hard normal of each cut and the painted depth in the crevices
// stay legible through a pair of displaced internal reflections.
float3 GlacierGlass(float3 paint,float3 n,float3 view,float4 uv,float phase,float rank,inout float glow)
{
    float x=uv.x, y=uv.y, h=saturate(uv.w);
    float4 stepIn=saturate(5*rank-float4(1,2,3,4));
    float facing=saturate(abs(dot(n,view)));
    float rim=(1-facing)*(1-facing);
    float3 reflected=reflect(-view,n);
    float sky=.5+.5*reflected.y;
    float light=saturate(.5+dot(n,float3(-.24,.41,-.16)));
    float cleft=smoothstep(.64,.992,abs(x));
    float core=ManeLine(x,.064,.7*fwidth(x));
    float depth=saturate(.19+.42*h+.28*light+.12*y-.35*cleft);
    float3 blue=lerp(float3(.024,.102,.376),float3(.229,.878,1),depth);
    float3 c=lerp(blue,paint,.69)*(.66+.43*sky+.25*light);

    float tilt=.35*sin(phase)+.31*reflected.x;
    float run=1.77*h+tilt*x+.09*y+.17*sin(phase*1.41);
    float plane=abs(frac(run)-.5);
    float slice=smoothstep(.17,.24,plane+.13*sky);
    float split=ManeLine(plane-.179,.015,fwidth(run));
    float frost=smoothstep(.71,1,h+.08*x);
    c*=1-.28*stepIn.x*(1-slice)*(1-frost);
    c+=float3(.52,.85,1)*(.31*rim+.36*core+.23*stepIn.y*split+.25*frost);
    // Moving points of light separate into colour along the bevels,
    // never across the main body of the ice.
    float turn=dot(reflected,float3(.51,.68,.38));
    float sweep=pow(ManeWave(8*turn+3*h+.66*_AspectCue.z+.53*sin(phase)),8);
    float3 rainbow=.51+.49*cos(6*turn+7*x+2.3*h+float3(0,2.09,4.19));
    c+=stepIn.z*sweep*float3(.26,.36,.44)*(.54+.46*slice);
    c+=stepIn.w*rainbow*(core+.81*split+.56*rim)*(.23+.3*sweep);
    glow=.09+.14*core+.13*frost+.19*stepIn.z*sweep;
    return c;
}

// Condensation spills from the underside of the hair. Coordinates roll
// round the tube so there is no texture seam as the camera circles it.
float4 RimeFall(float2 uv,float4 detail,float face,float fade)
{
    float h=detail.y;
    float phase=detail.z;
    float advection=_AspectCue.z*2.17-7.67*h+phase;
    float wave=sin(advection+2.9*uv.x+1.32*uv.y);
    float curl=sin(.87*advection+3.37*uv.y-2.62*uv.x+1.52*wave);
    float filament=sin(1.79*advection-4.1*uv.y+2.78*uv.x+1.82*curl);
    float body=saturate(.54+.26*wave+.19*curl+.18*filament);
    float eddy=pow(ManeWave(3.8*advection+5.1*uv.y+.87*filament),3);
    float density=body*(.68+.32*eddy);
    float dissolve=smoothstep(0,.136,h)*(1-smoothstep(.24,1,h));
    float3 c=lerp(float3(.337,.629,.866),float3(.906,.986,1),body);
    float alpha=(.062+.43*density)*dissolve*pow(face,2.08)*fade;
    return float4(c,alpha);
}

// Each material returns pigment in the same space as Porcelain, plus the
// intensity of light it emits. Reflections on the solid hair still use the
// creature's normal, shadows, lighting and environmental tint.
float4 FireLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,t=_AspectCue.z,z=g.phase;
    float4 s=g.stage, b=g.layer;
    float rise=h*9.1-4.73*t+z;
    float sweep=x+.24*sin(rise)+.12*sin(1.72*rise+4*x);
    float flicker=ManeWave(11*sweep+4*h+.71*cos(rise));
    float tongue=1-smoothstep(.02,.86-.38*h,abs(sweep));
    float blaze=saturate(.77*h+.18*g.silk+.31*s.y*tongue+.2*s.z*(flicker-.48));
    float3 ember=lerp(float3(.37,.031,.13),float3(1,.21,.047),smoothstep(.04,.69,blaze));
    float3 c=lerp(ember,float3(1,.84,.21),smoothstep(.59,1.12,blaze));
    float fire=s.x*.13*g.comb+s.z*.27*tongue+s.w*.38*pow(flicker,4)*tongue;
    c+=float3(1,.49,.159)*fire;

    [branch] if(path==1)
    {
        // Curved barbs leave the quill in pairs. A new rose-coloured
        // pinion opens from beneath the older, hotter one.
        float vane=abs(x-.09*sin(4*h+z));
        float open=ManeWave(7*h-2.72*t+z);
        float feather=ManeWave(64*h-13*vane+5*vane*vane+1.3*open);
        float barbs=pow(feather,4)*g.fine*smoothstep(.034,.24,vane);
        float quill=ManeLine(vane,.115,g.aa);
        float3 rose=lerp(float3(.53,.008,.187),float3(1,.091,.135),saturate(.91*h+.41*open));
        rose=lerp(rose,float3(1,.65,.093),saturate(.38*h*h+.42*quill+.136*g.silk));
        c=lerp(c,rose,.63+.37*b.z);
        float gold=.37*quill+.12*b.x*g.edge+.42*b.y*barbs+.51*b.w*open*(quill+g.edge);
        c+=float3(1,.694,.273)*gold+float3(.21,.142,.116)*b.w*h*open;
        fire=.12*open+gold*.67+.133*b.z*h;
    }
    else if(path==2)
    {
        // Glassy basalt splits lengthwise first. Cross fractures isolate
        // darker plates while molten light wells up underneath each lip.
        float fault=x+.45*abs(sin(7*h+z))+.18*abs(sin(23*h+4*z))-.43;
        float crossCut=abs(sin(h*10+z+1.45*abs(x+.19)+.51*abs(sin(x*4))));
        float crack=min(abs(fault),lerp(1,crossCut*.72+.05*abs(x),b.y));
        float magma=ManeWave(8*h-t*1.51+z);
        float hot=ManeLine(crack,.09+.061*magma,g.aa);
        float spill=1-smoothstep(.05,.46,crack);
        float plate=smoothstep(-.046,.046,fault);
        float3 glass=float3(.093,.041,.094)+float3(.25,.15,.18)*(.28*plate+.33*g.silk+.47*g.rim);
        c=lerp(c,glass,.76+.24*b.x);
        c+=float3(1,.163,.02)*(.39*spill+hot)+float3(1,.61,.16)*hot*magma*(.42+.58*b.w);
        c+=float3(.44,.29,.53)*b.z*g.comb*(1-spill)*g.rim;
        fire=hot*(.4+.45*magma)+.11*spill;
    }
    return float4(c,fire);
}

float4 FrostLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,z=g.phase,t=_AspectCue.z;
    float4 s=g.stage, b=g.layer;
    float slope=x*.75+.84*h+.41*sin(z);
    float flash=pow(ManeWave(6*slope+4*g.face-1.12*t),5);
    float cut=smoothstep(-.07,.07,sin(5*slope));
    float3 c=lerp(float3(.128,.261,.603),float3(.491,.841,.982),saturate(.83*h+.24*g.silk));
    c*=1+s.x*(.23*cut-.16);
    c+=float3(.51,.89,1)*(.22*s.y*g.edge+.23*s.z*flash+.23*s.w*g.comb);
    float ice=.114*g.rim+.097*s.z*flash;

    [branch] if(path==3)
    {
        // Long oblique planes carry a second, offset reflection inside.
        // Only the bevels separate the colours of the spectrum.
        float plane=x+.86*abs(frac(h*1.47+.34*sin(z))-.5)-.18;
        float facet=sin(5*plane);
        float fracture=abs(x-.64*abs(sin(9*h+z))+.42-.26*abs(sin(21*h+z)));
        float edge=ManeLine(facet,.19,g.aa*5);
        float seam=ManeLine(fracture,.061,g.aa)*b.y;
        float pane=smoothstep(-.04,.04,facet);
        c=lerp(c,float3(.035,.206,.58),(.47+.38*b.x)*(1-pane));
        c+=float3(.162,.763,1)*(.35*edge+.52*seam+.21*g.rim);
        float echo=pow(ManeWave(13*plane-5*g.face+.86*t),6)*pane;
        float3 prism=.53+.47*cos(float3(0,2,4)+9*plane+5*g.face+.43*t);
        c+=b.z*echo*float3(.27,.41,.54)+b.w*prism*(.51*edge+.42*g.edge+.33*seam);
        ice+=.24*edge+.16*seam+.13*b.z*echo;
    }
    else if(path==4)
    {
        // Soft frost on the shoulder of each strand, combed into fernlike
        // filaments. The white nap gathers in lobes instead of flat bands.
        float r=abs(x+.09*sin(h*6+z));
        float frost=53*h-14*r+5*r*r+1.7*sin(h*8+z);
        float down=pow(ManeWave(frost),3);
        float lace=pow(ManeWave(2*frost+11*r),4)*ManeWave(frost);
        float drift=smoothstep(.27,1,h+.19*sin(6*x+z)+.14*g.silk);
        float3 velvet=lerp(float3(.271,.443,.716),float3(.966,.979,1),.19+.79*drift);
        c=lerp(c,velvet,.41+.48*b.x);
        c+=float3(.76,.9,1)*(.22*g.spine+.17*b.y*down*g.fine+.21*b.z*lace*g.fine);
        float shimmer=pow(ManeWave(29*x+7*z),6)*pow(ManeWave(31*h-1.49*t+z),7);
        ice=.062+.09*g.rim+.42*shimmer*b.w*g.fine;
    }
    return float4(c,ice);
}

float4 BloomLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,z=g.phase,t=_AspectCue.z;
    float4 s=g.stage, b=g.layer;
    float r=abs(x+.132*sin(5.8*h+z));
    float open=ManeWave(h*6.72-1.56*t+z);
    float branches=pow(ManeWave(37*h-8.6*r-1.7*r*r+z),6)*g.fine;
    float vein=ManeLine(r,.094,g.aa);
    // Dark stems lighten towards new growth. Some keep an ochre
    // underside all the way out to the last unfurling pair of leaves.
    float bud=ManeWave(2.3*z);
    float3 stem=lerp(float3(.107,.215,.138),float3(.361,.218,.109),.74*bud);
    float3 leaf=lerp(float3(.048,.346,.19),float3(.395,.639,.164),.24*bud+.38*h+.32*g.silk);
    float3 c=lerp(stem,leaf,smoothstep(.02,.49,h+.107*g.silk));
    float growth=saturate(.51*h*h+.31*s.x*vein+.29*s.y*branches+.18*s.z*open*vein);
    c=lerp(c,float3(.698,.783,.321),growth);
    float sap=.047*s.z*open*vein+.044*s.w*g.edge;

    [branch] if(path==5)
    {
        // Stagger the blush so a few jade undersides peek between
        // overlapping petals. A gold throat opens into pale silk.
        float blush=ManeWave(z+1.82);
        float petal=smoothstep(.59-.23*b.x,.89,h+.49*blush+.087*open);
        float folds=pow(ManeWave(27*x+3*sin(3*h+z)+1.71*x*h),4)*g.fine;
        float3 peach=lerp(float3(1,.39,.258),float3(.87,.074,.391),blush);
        float3 rose=lerp(peach,float3(1,.831,.746),saturate(.63*h*h+.17*g.silk+.13*b.z*open));
        rose+=float3(.99,.79,.41)*(.24*vein+.16*b.y*folds+.12*g.edge);
        float3 jade=lerp(float3(.039,.302,.283),float3(.29,.791,.496),saturate(h+.23*g.silk));
        c=lerp(lerp(c,jade,.86),rose,petal);
        sap=.095*open+.22*b.w*petal*open*(g.edge+folds)+.17*vein;
    }
    else if(path==6)
    {
        // Grain parts around knots. Paired dark cuts and a lighter lip
        // make the bark read as rough even on the lit side of the vine.
        float knot=sin(8.4*h+z+.82*sin(4*x+z));
        float groove=x+.22*knot+.071*sin(19*h+2*z)+.038*cos(33*h+z);
        float ridge=groove*13+.61*sin(groove*9+7*h+z)+z;
        float furrow=ManeWave(ridge);
        float split=pow(furrow,6)*(.37+.63*ManeWave(15*h+ridge));
        float lip=pow(ManeWave(ridge+.94),5)*g.fine;
        float woodgrain=ManeWave(2.34*ridge+1.47*knot);
        float3 bark=lerp(float3(.173,.062,.079),float3(.472,.251,.127),.41*h+.39*bud+.12*g.silk);
        bark*=1-.25*split-.34*b.x*split-.21*b.y*g.fine*woodgrain;
        bark+=float3(.317,.227,.114)*lip*(.26+.64*b.z);
        float moss=pow(ManeWave(3.63*groove+z+1.22*knot),3)*(.48+.23*g.comb+.13*woodgrain);
        c=lerp(bark,float3(.272,.449,.124),moss*(.52+.43*b.y));
        c+=float3(.463,.288,.119)*(.15*g.edge+.17*b.w*open*lip);
        sap=.042*lip*b.z+.097*moss*open*b.w;
    }
    return float4(c,sap);
}

float4 StormLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,z=g.phase,t=_AspectCue.z;
    float4 s=g.stage,b=g.layer;
    float wind=h*11.9-4.34*t+z;
    float rush=ManeWave(wind+2.46*x);
    float gust=x+.24*sin(wind)+.16*cos(6*h+z);
    float current=ManeLine(gust,.19,g.aa);
    float3 c=lerp(float3(.133,.089,.351),float3(.35,.51,.921),saturate(.71*h+.31*g.silk));
    c+=float3(.356,.82,1)*(.23*s.x*g.comb+.26*s.y*current+.24*s.z*rush*h);
    float air=.14*current+s.w*pow(rush,4)*(.13+.2*g.comb);

    [branch] if(path==7)
    {
        // A returning current winds through the first one. Narrow silver
        // threads appear where the two crests meet, then fan apart.
        float curl=sin(8.7*h-2.62*t+z);
        float outflow=x-.62*curl;
        float inflow=x+.52*curl+.16*sin(17*h+1.47*t);
        float ribbon=ManeLine(outflow,.41,g.aa);
        float counter=ManeLine(inflow,.26,g.aa)*b.y;
        float silk=pow(ManeWave(24*outflow+7*h),4)*g.fine;
        float silver=pow(ManeWave(39*inflow-15*h+z),5)*g.fine;
        float3 teal=lerp(float3(.093,.289,.437),float3(.292,.802,.812),.54*h+.45*ribbon);
        c=lerp(c,teal,.43+.42*b.x);
        c+=float3(.64,.967,.984)*(.21*ribbon+.32*counter+.23*b.z*silk+.25*b.w*silver);
        air=.09*ribbon+.13*counter+.24*b.w*silk*rush;
    }
    else if(path==8)
    {
        // A short fork branches from a fixed, angular scar. The blue
        // afterimage lingers in the fibres after the white core goes out.
        float snap=ManeDischarge(h,z);
        float cut=x+1.58*abs(frac(h*4.36+.14*z)-.5)+.59*abs(frac(h*10.7+z)-.5)-.53;
        float strike=ManeLine(cut,.093,g.aa);
        float fork=ManeLine(cut-1.83*abs(frac(h*3.14+z)-.5),.058,g.aa)*b.x;
        float aura=ManeLine(cut,.49,g.aa);
        float tail=ManeDischarge(h,z-.12)*b.z;
        float flash=max(strike,.76*fork)*(.36+.78*snap);
        c=lerp(c,float3(.196,.078,.46)+float3(.11,.087,.24)*g.silk,.73+.24*b.y);
        c+=float3(.13,.51,1)*aura*(.53+.48*tail)+float3(.72,.958,1)*flash;
        c+=float3(.26,.51,1)*b.w*snap*g.edge;
        air=.21*aura+.62*flash+.14*tail;
    }
    return float4(c,air);
}

float4 MoonLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,z=g.phase,t=_AspectCue.z;
    float4 s=g.stage,b=g.layer;
    float tide=h*5.3+.95*x-t*.96+z;
    float pearl=ManeWave(4.7*x+4*g.face+1.64*sin(tide));
    float sheen=pow(pearl,4);
    float3 shell=lerp(float3(.791,.618,.974),float3(.466,.842,.98),ManeWave(tide));
    float3 c=lerp(float3(.144,.117,.373),shell,saturate(.76*h+.22*g.silk+.13*s.x*sheen));
    c+=float3(.67,.741,1)*(.19*s.y*g.comb+.26*s.z*g.rim+.23*s.w*sheen);
    float gleam=.09*sheen+.14*s.z*g.edge+.09*s.w*g.comb;

    [branch] if(path==9)
    {
        // The curtain's green and violet also travel down the root locks.
        float3 polar=lerp(float3(.567,.377,.984),float3(.304,.991,.863),ManeWave(tide+.37*x));
        c=lerp(c,polar,.53+.19*b.x)+float3(.83,.732,.981)*(.31*g.comb+.19*b.y*sheen);
        gleam=.14*g.comb+.11*b.z*sheen+.19*b.w*g.rim;
    }
    else if(path==10)
    {
        // Deep velvet absorbs most of the light. A narrow violet line
        // follows the rolling edge, resurfacing near the grasping tip.
        float pulse=6.87*h-.97*t+z+.34*sin(z+.41*t);
        float roll=.146*sin(pulse)+.068*cos(1.47*pulse);
        float dusk=abs(x+roll);
        float trace=ManeLine(dusk-.866,.061,g.aa);
        float bloom=ManeLine(dusk-.832,.181,g.aa);
        float twin=ManeLine(abs(x-.44*roll)-.718-.126*cos(pulse),.043,g.aa);
        float tideLight=ManeWave(pulse+.49*x);
        float hook=smoothstep(.63,.958,h);
        float rim=pow(g.rim,1.49)*(.72+.28*tideLight);
        float shade=ManeWave(4.31*x+2.16*sin(pulse*.72)-1.41*g.face);
        c=float3(.027,.013,.057)+float3(.098,.039,.197)*shade*(.27+.73*tideLight);
        c+=float3(.351,.108,.779)*(.29*bloom+.26*trace+.16*rim);
        float light=(.31*trace+.54*rim+.24*b.y*twin)*(.73+.22*b.x*tideLight);
        float ink=pow(tideLight,4)*(.18*b.y+.24*b.z*hook);
        c+=float3(.592,.266,1)*(light+ink*(.59*bloom+.37*rim));
        c+=float3(.779,.486,1)*b.w*hook*(.29*trace+.21*rim)*tideLight;
        gleam=.16*light+.13*b.x*trace+.094*ink+.11*b.w*rim;
    }
    return float4(c,gleam);
}

float4 SunLocks(ManeGrain g,int path)
{
    float h=g.h,x=g.x,z=g.phase,t=_AspectCue.z;
    float4 s=g.stage,b=g.layer;
    float ray=x+.16*sin(3.9*h+z);
    float ridge=pow(ManeWave(9*ray+z),3);
    float light=ManeWave(7*h-1.92*t+.36*z+1.8*ray);
    float3 c=lerp(float3(.602,.238,.063),float3(1,.763,.189),saturate(.81*h+.23*g.silk));
    c+=float3(1,.869,.472)*(.24*s.x*ridge+.26*s.y*g.edge+.21*s.z*g.comb);
    float gold=.14*ridge+.16*s.z*light+.22*s.w*pow(light,4)*g.comb;

    [branch] if(path==11)
    {
        // A warm blush rises from within the hair. Parallel fibres
        // catch the dawn in narrow bands as each lock turns over.
        float blush=ManeWave(1.32*z+.54*g.silk);
        float fibre=x+.102*sin(3.8*h+z)+.036*cos(8.7*h+z);
        float satin=ManeWave(17*fibre+z+.71*light);
        float glint=pow(satin,6)*g.fine;
        float sunrise=pow(ManeWave(5.6*h+1.43*t+.86*x+.32*z),3);
        float3 amber=lerp(float3(.588,.101,.064),float3(.931,.316,.113),.43*g.silk+.41*h);
        float3 dawn=lerp(float3(1,.582,.096),float3(1,.52,.385),blush);
        c=lerp(amber,dawn,saturate(.13+.77*h+.15*b.x*g.silk));
        float strands=.13*glint+.18*b.x*g.comb+.18*b.y*glint;
        c+=float3(.986,.792,.384)*(strands+.19*sunrise+.14*g.edge);
        c+=float3(.49,.593,.626)*b.z*sunrise*(.22+.52*glint+.28*g.comb);
        c+=float3(.48,.58,.65)*b.w*h*h*(.35+.36*g.silk);
        gold=.069+.14*sunrise+.49*strands+.17*b.w*sunrise*h;
    }
    else if(path==12)
    {
        // Individual streams catch drops at different heights. A hot
        // head and an increasingly faint tail follow the same groove.
        float river=x+.132*sin(h*6.8+z);
        float stream=ManeWave(14*river+.71*sin(z));
        float run=frac(h*2.74-t*.72+.41*sin(z+floor((14*river+3.14159)/6.28318)));
        float drop=pow(stream,6)*ManeLine(run-.66,.079,g.aa);
        float streak=pow(stream,4)*smoothstep(.03,.66,run)*(1-smoothstep(.66,.73,run));
        float3 amber=lerp(float3(.237,.085,.216),float3(.892,.395,.127),saturate(.81*h+.29*g.silk));
        amber=lerp(amber,float3(1,.789,.468),h*h*ManeWave(z));
        c=lerp(c,amber,.71+.29*b.x);
        c+=float3(1,.826,.503)*(.32*stream+.67*b.y*streak+.49*b.z*drop);
        c+=float3(.941,.921,.873)*b.w*(.63*drop+.23*g.comb)*light;
        gold=.139*stream+.38*streak+.52*drop+.23*b.w*light*g.comb;
    }
    return float4(c,gold);
}

// Bind tiny caustics to the local grain. On glass the reflecting points
// stay fixed; in a current their lit edge streaks out along the flow.
float ManeGlints(ManeGrain g,int element,int path)
{
    float t=_AspectCue.z;
    float flow=path==12?.23:element==1?.147:path==4?.036:0;
    float drift=path==12?.12:element==1?.21:0;
    float stretch=path==12?.44:element==1?.58:1;
    float2 uv=float2(g.x+drift*sin(g.phase+9*g.h-2*t),g.h-flow*t);
    uv*=float2(2.32,31*stretch);
    float3 cell=frac(float3(floor(uv),g.phase)*float3(.103,.113,.137));
    cell+=dot(cell,cell.yzx+19.19);
    float seed=frac((cell.x+cell.y)*cell.z);
    float2 offset=frac(uv)-.5+.43*(float2(seed,frac(seed*41))-.5);
    float spot=length(offset*float2(1,.81));
    float spark=1-smoothstep(.019,.105,spot);
    float glint=1-smoothstep(.026,.239,spot);
    float blink=ManeWave(seed*53+t*(1.57+2*seed));
    return (.73*spark+.31*glint)*blink*g.fine*g.stage.z;
}

// The translucent edge softens over its last few centimetres. Keep
// independent ridges bright against a dark background without giving
// a stack of overlapping veils an opaque, white centre.
float4 ManeLocks(float3 paint,float3 n,float3 view,float4 data,float4 uv,float4 detail,float2 path,inout float glow)
{
    float3 info=data.xyz/max(data.w,.001);
    int element=(int)round(info.x), id=(int)round(path.x);
    int mode=(int)round(detail.x);
    float rank=info.y;
    bool changing=abs(info.z-_AspectChange.x)<.43;
    if(changing)rank=lerp(_AspectChange.z,rank,_AspectChange.w);
    float pulse=abs(info.z-_AspectCue.x)<.43?_AspectCue.y:0;
    ManeGrain g;
    g.stage=saturate(5*rank-float4(1,2,3,4));
    g.layer=saturate(5*path.y-float4(1,2,3,4));
    g.h=saturate(uv.w);
    g.x=uv.x;
    g.phase=detail.z;
    g.face=saturate(abs(dot(n,view)));
    g.rim=(1-g.face)*(1-g.face);
    float h=g.h, x=g.x, z=g.phase;
    g.aa=min(.35,.54*fwidth(x)+.91*fwidth(h));
    g.fine=1-smoothstep(.021,.15,g.aa);
    g.spine=ManeLine(x,.123,g.aa);
    g.edge=smoothstep(.71,.996,abs(x));

    // Local tube coordinates follow the lock through every pose. Broad
    // satin folds survive at distance, finer filaments part on the bends.
    float grain=10.9*x+1.19*sin(h*5.4+z)+.67*uv.y+z;
    g.silk=ManeWave(grain);
    float thread=pow(ManeWave(3*grain+.64*sin(11*h+5*x)),5);
    float wisps=pow(ManeWave(7*grain+1.34*sin(8*h+z)),7);
    g.comb=(.68*thread+.45*wisps*g.fine)*g.fine;
    float4 pigment;
    [branch] if(element==1)pigment=FireLocks(g,id);
    else if(element==2)pigment=FrostLocks(g,id);
    else if(element==3)pigment=BloomLocks(g,id);
    else if(element==4)pigment=StormLocks(g,id);
    else if(element==5)pigment=MoonLocks(g,id);
    else pigment=SunLocks(g,id);

    float3 c=pigment.rgb;
    float radiance=pigment.a;
    float variation=ManeWave(z*1.73);
    c*=.79+.137*variation+.172*g.silk+.16*g.comb;
    float glint=0;
    [branch] if(element==2 || id==12 || (detail.x>40.5 && (element==1 || id==11)))
    {
        glint=ManeGlints(g,element,id);
        c+=glint*(element==2?float3(.692,.892,1):float3(1,.856,.52));
        radiance+=.48*glint;
    }
    // Roll the broad highlights off before adding the emissive thread.
    float3 hot=max(0,c-.75);
    c=min(c,.75)+hot/(1+3.72*hot);
    float alpha=1;
    if(mode==40 || mode==46)
    {
        float rise=smoothstep(.81-.79*rank,1,h+.089*g.silk+.07*variation);
        // As the mane matures, carry the pigment through the locks right
        // to the neck. Keep the early tips and Aurora's silver glints.
        float root=smoothstep(0,1,rank)*lerp(.71,.94,smoothstep(.01,.36,h));
        float dye=max(root,saturate(.41*rank+rise*(.49+.43*rank))*smoothstep(.012,.24,h));
        if(id==9)dye*=.91;
        else if(id==10)dye=max(dye,mode==46?1:.94*smoothstep(.006,.143,h));
        else if(id==2 || id==6)dye=max(dye,smoothstep(.034,.38,h)*.93);
        else dye*=1-lerp(.29,.08,rank)*saturate(_Silver);
        glow+=dye*(radiance+.12*pulse);
        c=lerp(paint,c,dye)+.081*pulse*dye;
    }
    else
    {
        float life=smoothstep(.006,.18,h)*(1-smoothstep(id==12?.94:.73,1,h));
        float crest=ManeWave(11*h-2.36*_AspectCue.z+z);
        float body=pow(g.face,1.16)*life;
        if(detail.x>41.5)
        {
            // Hairline filaments are additive. Give the hot edges their
            // own tint to keep them distinct from the colour of the lock.
            float3 ink=lerp(c,paint,.36);
            if(id==1)ink=float3(1,.594,.196);
            else if(id==2)ink=float3(1,.34,.045);
            else if(id==12)ink=float3(1,.681,.236);
            float spark=id==8?ManeDischarge(h,z):pow(crest,5);
            c=lerp(ink,paint,.53*spark);
            alpha=body*(.28+.22*crest+.32*spark+.19*radiance+.25*pulse);
        }
        else
        {
            float soft=.15+.16*g.silk+.23*g.comb+.33*radiance+.17*g.spine+.57*glint;
            if(id==2)soft+=.28;
            if(element==1 && id!=2)
                soft*=.75+.67*ManeWave(5.4*x+1.8*sin(13*h-4*_AspectCue.z+z));
            if(id==8)soft*=.67+.77*ManeDischarge(h,z);
            c*=paint;
            c+=.18*paint*(g.comb+radiance)+.064*pulse;
            // Secondary membranes grow along the parent ribbon. The
            // transmitted colour makes the folded side visible in profile.
            if(abs(uv.z-14)<.5)
            {
                float rim=smoothstep(.46,.98,abs(x));
                float tip=smoothstep(.51,.94,h);
                soft+=.19+.32*rim;
                if(id==12)c+=float3(.59,.48,.195)*tip;
            }
            if(id==12)
            {
                float bead=ManeLine(h-(abs(uv.z-14)<.5?.864:.938),.049,g.aa);
                c+=float3(.85,.65,.33)*bead;
                soft+=.64*bead;
            }
            alpha=body*(soft+.15*pulse);
        }
        glow=radiance;
    }
    return float4(c,saturate(alpha));
}

float4 ManeSurface(float3 paint,float3 n,float3 view,float4 data,float4 uv,float4 detail,float2 path,inout float glow)
{
    int mode=(int)round(detail.x);
    float4 color=float4(paint,1);
    // Keep the exact painted colours of leaves, flowers and thorns.
    [branch] if(mode==43)glow=0;
    else if(mode==44)color.rgb=GlacierGlass(paint,n,view,uv,detail.z,path.y,glow);
    else if(mode==45)
    {
        glow=0;
        bool changing=abs(data.z/max(data.w,.001)-_AspectChange.x)<.43;
        color=RimeFall(uv.xy,detail,saturate(abs(dot(n,view))),changing?_AspectChange.w:1);
    }
    else color=ManeLocks(paint,n,view,data,uv,detail,path,glow);
    return color;
}
