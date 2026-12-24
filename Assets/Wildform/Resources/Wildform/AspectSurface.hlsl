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

float Sparkle(float2 q,float time);

// Preserve the roots of combed and silvered hair. Pigment gathers at the
// tips and a travelling highlight runs along groups of individual strands.
float3 EnchantedHair(float3 base,float4 uv,float2 path,inout float glow)
{
    int id=(int)round(path.x);
    float3 root,tint;
    if(id==1) { root=float3(.79,.056,.19); tint=float3(1,.61,.09); }
    else if(id==2) { root=float3(.108,.034,.159); tint=float3(1,.241,.056); }
    else if(id==3) { root=float3(.067,.24,.56); tint=float3(.31,.98,1); }
    else if(id==4) { root=float3(.34,.61,.98); tint=float3(.98,1,1); }
    else if(id==5) { root=float3(.09,.468,.31); tint=float3(1,.59,.71); }
    else if(id==6) { root=float3(.157,.036,.197); tint=float3(.51,.95,.203); }
    else if(id==7) { root=float3(.315,.348,.73); tint=float3(.774,.93,1); }
    else if(id==8) { root=float3(.307,.106,.54); tint=float3(.374,.91,1); }
    else if(id==9) { root=float3(.513,.424,.82); tint=float3(.537,.98,.91); }
    else if(id==10) { root=float3(.12,.056,.276); tint=float3(.802,.56,1); }
    else if(id==11) { root=float3(.911,.421,.02); tint=float3(1,.928,.56); }
    else { root=float3(.73,.316,.061); tint=float3(1,.893,.71); }
    float h=saturate(uv.w);
    float cord=uv.x*12+uv.y*3+1.4*sin(4*h+uv.x*3.14);
    float thread=.5+.5*sin(cord);
    float glint=pow(.5+.5*sin(11*h-_AspectCue.z*2.29+.6*cord),6);
    float comb=pow(.5+.5*sin(cord*3.4),8);
    float fade=(.77+.23*path.y)*(id==9?.32:1);
    float highlight=(.39*thread*thread+.34*glint+.27*comb)*smoothstep(.18,.87,h);
    float3 hair=lerp(root,tint,highlight+.145*h);
    glow+=fade*(.47*highlight+.15*comb*glint);
    return lerp(base,hair,(.27+.55*smoothstep(.079,.76,h))*fade);
}

// The branch grows through the original anatomy as well as its new tips.
// Bind coordinates keep the veins fixed to the moving skin. Only the light
// and material highlights travel through them. Coverage fades at a seam.
float3 Inlay(float3 paint,float3 p,float3 n,float3 view,float4 owner,float2 path,
    inout float glow,float amount)
{
    if(owner.w<.002 || path.x<.002)return paint;
    int id=(int)round(path.x/owner.w);
    float rank=path.y/owner.w;
    float t=_AspectCue.z;
    float rim=1-saturate(abs(dot(n,view)));
    float2 uv=float2(abs(p.x)+.68*p.z,p.y-.29*p.z+.11*abs(p.x));
    float x=uv.x,y=uv.y;
    float fibre=11*y+3*sin(3.4*x)+1.4*cos(x*6+y);
    float ripple=.5+.5*cos(12*x+3*y-2*t);
    float lit=.5+.5*sin(3.3*t-7*x+fibre);
    float3 dye=paint;
    float3 ink=1;
    float shine=0;
    if(id==1)
    {
        float rachis=abs(frac(fibre*.59)-.5);
        float barb=pow(saturate(.5+.5*sin(46*x-rachis*13+3*y)),5);
        dye=lerp(float3(.93,.106,.29),float3(1,.689,.19),lit);
        shine=(1-smoothstep(.023,.089,rachis))+.41*barb;
        ink=float3(1,.89,.42);
    }
    else if(id==2)
    {
        float fault=abs(sin(uv.y*14+sin(5*x)+sin(21*x+cos(y*8))));
        float fine=abs(cos(uv.x*17+sin(y*17)+.56*cos(x*27)));
        dye=float3(.12,.061,.16)+paint*.12;
        shine=1-smoothstep(.021,.173,min(fault,fine*1.84));
        ink=lerp(float3(1,.19,.024),float3(1,.79,.19),lit);
    }
    else if(id==3)
    {
        float2 cell=frac(uv*4.1)-.5;
        float cut=abs(abs(cell.x)-.72*abs(cell.y));
        dye=lerp(float3(.069,.21,.76),float3(.36,.84,1),step(cell.x,cell.y)*.49+.45*rim);
        shine=1-smoothstep(.012,.048,cut);
        ink=float3(.54,1,1);
    }
    else if(id==4)
    {
        float2 cell=frac(uv*3.8)-.5;
        float snow=abs(sin(3*atan2(cell.y,cell.x+.0001)));
        shine=(1-smoothstep(.02,.19,snow))*(1-smoothstep(.17,.354,length(cell)));
        shine+=Sparkle(uv*8,t);
        dye=float3(.68,.91,1);
    }
    else if(id==5)
    {
        float2 cell=frac(uv*3.1)-.5;
        float r=length(cell);
        float flower=cos(5*atan2(cell.y,cell.x+.0001));
        shine=1-smoothstep(.124,.199,r-.067*flower);
        dye=float3(.11,.54,.37);
        ink=lerp(float3(1,.85,.35),float3(1,.54,.79),smoothstep(.031,.08,r));
    }
    else if(id==6)
    {
        float thorn=abs(frac(x*4.8)-.5);
        float vine=abs(sin(fibre+.7*thorn));
        dye=float3(.16,.031,.24)+paint*.17;
        shine=1-smoothstep(.031,.137,vine);
        ink=lerp(float3(.33,.59,.13),float3(.831,1,.24),smoothstep(.7,1,lit));
    }
    else if(id==7)
    {
        float draft=fibre*1.18+sin(3*x-1.4*t);
        dye=lerp(float3(.27,.287,.59),float3(.71,.91,1),ripple);
        shine=pow(.5+.5*cos(draft*2.63-2*t),7);
        ink=float3(.78,.93,1);
    }
    else if(id==8)
    {
        float zig=abs(frac(uv.x*5.91)-.5)+.29*abs(frac(uv.x*12.55)-.5);
        float jolt=abs(sin(14*y+1.64*zig));
        dye=float3(.203,.081,.48);
        shine=(1-smoothstep(.026,.186,jolt))*(.4+.77*pow(lit,3));
        ink=float3(.51,.91,1);
    }
    else if(id==9)
    {
        float band=.5+.5*sin(2.2*fibre+1.4*cos(x*4.81-t)+t);
        dye=lerp(float3(.64,.31,.99),float3(.17,1,.874),band);
        shine=.6*pow(band,7)+Sparkle(uv*9,t);
        ink=float3(.81,.96,1);
    }
    else if(id==10)
    {
        float tide=length(frac(uv*2.69)-.5);
        dye=float3(.067,.036,.167)+paint*.13;
        shine=1-smoothstep(.004,.038,abs(tide-.214));
        shine+=.89*Sparkle(uv*7,t);
        ink=lerp(float3(.86,.46,1),float3(.93,.76,1),rim);
    }
    else if(id==11)
    {
        float beam=abs(sin(19*y+2.61*x+sin(x*4.3)));
        dye=lerp(float3(.957,.48,.035),float3(1,.78,.19),rim);
        shine=pow(beam,8);
        ink=float3(1,.948,.61);
    }
    else
    {
        float rain=pow(.5+.5*sin(x*59+sin(y*2)),11);
        shine=rain*pow(.5+.5*cos(15*y+4*t+9*x),4)+Sparkle(uv*6,t);
        dye=float3(.84,.38,.066);
        ink=float3(1,.91,.63);
    }
    float weight=owner.w*amount*(.59+.41*rank);
    float highlight=weight*saturate(.11*rim+shine)*(.74+.26*lit);
    float depth=(id==2 || id==6 || id==10)?.84:.39;
    glow+=highlight*.52;
    return lerp(lerp(paint,dye,weight*depth),ink,highlight);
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

// A palm bends almost vertically at its lip. A flat projection
// stretches a point of light into a streak in that part of the cup.
float SunDust(float3 pos,float time)
{
    float3 cell=floor(pos);
    float seed=AspectHash(cell.xy+cell.z*float2(13.17,9.4));
    float3 offset=float3(seed,frac(seed*43.78),frac(seed*18.34))-.5;
    float d=length(frac(pos)-.5+.603*offset);
    float gleam=1-smoothstep(.026,.172,d);
    return (gleam+.23*(1-smoothstep(.057,.294,d)))*(.68+.32*cos(40*seed+time));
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
    // Fitted paths. Phase is constant on a whole crystal or raindrop,
    // while h runs along a plume, arc or filament from its socket to its tip.
    if(mode>=19)
    {
        float crest=.5+.5*sin(phase-time*2.36+h*11);
        float gleam=pow(spec,22);
        float edge=abs(x);
        float vein=1-smoothstep(.018,.094,edge);
        if(mode==19) // Basalt with a glowing fracture just below its crust
        {
            float crack=abs(sin(q.x*17+sin(q.y*11+phase)+phase));
            float splitGlow=1-smoothstep(.016,.128,crack);
            c=paint*(.53+.62*light)+float3(.22,.19,.31)*rim+.28*gleam;
            c+=float3(1,.21,.012)*splitGlow*(.38+.61*crest);
        }
        else if(mode==20 || mode==34) // Melt and the core of a plume
        {
            float heat=.53+.43*cos(5*x+2*sin(h*13-time*5+phase)+3*h);
            float3 lava=lerp(float3(.89,.062,.021),float3(1,.66,.069),heat);
            c=lerp(lava,paint,.42)+float3(.5,.46,.17)*pow(face,3)*(.27+crest);
            if(mode==34)c+=float3(.68,.53,.42)*(1-h)*face;
        }
        else if(mode==21) // Quill, split barbs and gold piping
        {
            float barbs=.5+.5*sin(91*h-19*edge+phase+2*crest);
            c=paint*(.74+.24*light+.14*barbs);
            c+=float3(.91,.57,.23)*(vein+.32*rim+.31*pow(edge,6)+.2*pow(barbs,4));
            c+=float3(.7,.41,.31)*pow(crest,5)*(.2+.35*face);
        }
        else if(mode==22) // Reflections change plane at each cut
        {
            float echo=pow(.5+.5*sin(h*27+face*17+phase-time*1.6+param.y*3),9);
            c=paint*(.76+.29*light)+float3(.21,.51,.77)*(.53*rim+.39*echo);
            c+=float3(.57,.87,1)*(.42*pow(edge,18)+gleam+.29*pow(h,6));
        }
        else if(mode==23)
        {
            c=paint*(.7+.19*light)+float3(.57,.88,1)*(.17+.22*crest+.46*rim);
        }
        else if(mode==24 || mode==25 || mode==33) // Petal filaments, waxy thorn, loose petal
        {
            float veins=pow(.5+.5*cos(29*x+sin(7*h+phase)*2),4);
            c=paint*(.68+.36*light+.11*veins+.14*edge);
            c+=(mode==25?float3(.68,1,.19):float3(1,.57,.49))*(.31*rim+.24*gleam+.17*vein);
        }
        else if(mode==26) // A current carries bright fibres through the vortex
        {
            float stream=pow(.5+.5*cos(x*27+h*14-time*3+phase),5);
            c=paint+.39*stream+.24*pow(crest,4);
            alpha=face*(.22+.34*stream+.27*crest)*smoothstep(0,.12,h)*(1-smoothstep(.78,1,h));
        }
        else if(mode==27 || mode==39)
        {
            float snap=pow(.5+.5*sin(time*7.38+phase+sin(time*12.7)),6);
            float flash=pow(.5+.5*cos(15*h-9*time+phase),5);
            c=lerp(paint,float3(.94,1,1),saturate(.34*face+snap+.29*crest+.54*flash));
            if(mode==39)
            {
                c=lerp(float3(.343,.12,1),float3(.56,1,1),flash);
                alpha=(.23+.57*snap+.19*flash)*pow(face,2);
            }
        }
        else if(mode==28)
        {
            float fringe=pow(1-face,4);
            c=paint*(.36+.62*light)+float3(.52,.16,1)*rim*.8;
            c+=float3(1,.68,.37)*fringe+.35*SunDust(13*p,time);
        }
        else if(mode==29)
        {
            c=paint+.1*pulse;
            alpha=pow(face,5.2)*(.25+.065*cos(time*3+phase)+.23*pulse);
        }
        else if(mode==30 || mode==38)
        {
            c=lerp(paint,float3(1,1,1),.35+.3*face);
            alpha=.6+.39*sin(phase+time*3.8)+.46*pulse;
        }
        else if(mode==31)
        {
            float wave=pow(.5+.5*cos(h*18.8496-time*3+phase),7);
            c=paint+.5*wave;
            alpha=.39+.54*wave+.21*face;
        }
        else if(mode==32)
        {
            alpha=.36+.34*face;
            c=paint+.2*crest;
        }
        else if(mode==35)
        {
            c=paint+float3(.32,.41,.24)*crest;
            alpha=pow(face,1.9)*(.36+.42*crest)*smoothstep(.01,.17,h)*(1-smoothstep(.67,.99,h));
        }
        else if(mode==36)
        {
            float flute=pow(.5+.5*cos(x*17+1.7*sin(h*9+phase)),3);
            c=paint*(.56+.46*light+.14*flute);
            c+=float3(.96,.67,.33)*(.47*vein+.44*rim+.37*pow(edge,5)+.28*crest)+.49*gleam;
        }
        else // The silver edge of a moon
        {
            c=paint*(.72+.24*light)+float3(.41,.58,1)*(.29+.24*crest+.64*rim)+.44*gleam;
        }
        if(mode==32 || mode==33 || mode==38)
        {
            float life=frac(time*(mode==32?1.6:mode==38?.85:.38)+phase);
            alpha*=smoothstep(.01,.16,life)*(1-smoothstep(.71,.98,life));
        }
        c+=float3(.31,.25,.19)*pulse;
        alpha=saturate(alpha);
    }
    else if(mode==17)
    {
        // This soft edge follows the bead or the pool inside the cup. It
        // still sheds a little light in players that have no screen bloom.
        float fade=detail.w>0 ? 1-smoothstep(.67,.955,frac(time*1.07+phase)) : 1;
        float glow=pow(face,6.1)*(.215+.051*sin(phase+time*4))*rank;
        alpha=glow*fade;
    }
    else if(mode==16)
    {
        // The broad veil and its individual fibres travel at slightly
        // different speeds. Let only the narrow crests catch full light.
        float2 uv=float2(h,x);
        float ripple=sin(17*h-2.33*time+phase)+.34*sin(25*h-time+3*phase);
        float strand=x+.24*ripple+.076*sin(27*h-2.1*time);
        float core=pow(saturate(1-abs(strand+.16)),6);
        float silk=pow(.5+.5*cos(48*strand+3.2*param.y),5);
        float filament=pow(.5+.5*sin(122*strand+10*h),8);
        float sparks=Sparkle(uv*float2(53,4),time);
        float veil=pow(face,1.04)*smoothstep(.03,.224,h)*(1-smoothstep(.76,1,h));
        float shine=.28+.236*sin(13*h-1.6*time+phase);
        float wisp=(.136+.109*silk+.146*filament+.26*shine+.51*core);
        c=paint+float3(.51,.391,.226)*(core+.38*filament)+.77*sparks;
        alpha=saturate(veil*(wisp+sparks));
    }
    else if(mode==15)
    {
        float drop=frac(time*1.07+phase);
        if(detail.w>0)clip(.935-drop);
        float flicker=.5+.5*cos(24*h+4*time+phase);
        c=paint+float3(.55,.32,.28)*(.25+flicker*.41+.53*rim)+.5*pow(spec,15);
    }
    else if(mode==13)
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
    if(mode<=15 && mode!=13)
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
float3 AspectEye(float3 baseColor,float2 uv,float3 n,float3 v,float4 data,float2 path)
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
    if(path.x>.5)
    {
        // A miniature of the branch grows inside the iris. Keep the animal's
        // own pupil shape, free aperture, dark outer ring and catchlights.
        int branch=(int)round(path.x/max(data.w,.001));
        float level=path.y/max(data.w,.001);
        float time=_AspectCue.z;
        float pattern=0;
        float secondary=0;
        float2 pos=p;
        if(branch==1)
        {
            tint=float3(1,.139,.264);
            float shaft=abs(sin(5*angle+e*2.16+.37*sin(time*2.41)));
            pattern=pow(saturate(1-shaft),5)+.37*pow(.5+.5*sin(41*e-8*shaft-time*3),4);
            hot=float3(1,.83,.22);
        }
        else if(branch==2)
        {
            tint=float3(.261,.056,.112);
            float crack=abs(sin(4*angle+sin(6*e+sin(15*angle))+.44*cos(17*e)));
            pattern=1-smoothstep(.034,.212,crack);
            secondary=.52+.46*sin(23*e-time*3);
            hot=float3(1,.339,.043);
        }
        else if(branch==3)
        {
            tint=float3(.093,.363,.89);
            float cut=length(pos)*(.91+.087*cos(6*angle));
            pattern=(1-smoothstep(.026,.052,abs(frac(cut*3)-.56)))+.47*step(0,sin(6*angle));
            secondary=.5+.5*sin(4*angle-time);
            hot=float3(.54,1,1);
        }
        else if(branch==4)
        {
            tint=float3(.36,.682,.936);
            float ray=abs(sin(3*angle+time*.27));
            pattern=1-smoothstep(.033,.14,min(ray,abs(ray-6.2*(e-.559))));
            secondary=Sparkle(pos*8,time);
        }
        else if(branch==5)
        {
            tint=float3(.789,.178,.419);
            float bud=.52+.134*cos(5*angle+time*.42);
            pattern=1-smoothstep(.041,.146,abs(e-bud));
            secondary=pow(.5+.5*sin(10*angle),7);
            hot=float3(1,.869,.59);
        }
        else if(branch==6)
        {
            tint=float3(.085,.341,.235);
            float barb=abs(frac(6*angle/3.141593)-.5);
            pattern=1-smoothstep(.021,.114,abs(e-.448-.53*barb));
            secondary=pow(.5+.5*cos(6*angle-1.51*time),7);
            hot=float3(.83,1,.167);
        }
        else if(branch==7)
        {
            tint=float3(.293,.42,.764);
            pattern=pow(.5+.5*cos(3*angle+11*e-1.84*time),3);
            secondary=.5+.5*cos(4*angle-7*e+time);
            hot=float3(.783,.932,1);
        }
        else if(branch==8)
        {
            tint=float3(.37,.072,.643);
            float jump=floor(time*3.1);
            float kink=.43*sin(e*28+jump)+.31*sin(14*e);
            pattern=1-smoothstep(.052,.265,abs(sin(3*angle+kink)));
            secondary=pow(.5+.5*cos(7*angle+2*jump),4);
        }
        else if(branch==9)
        {
            float aurora=angle*2+time*.81+1.18*sin(e*7+time);
            tint=lerp(float3(.69,.331,.932),float3(.115,.941,.774),.5+.5*sin(aurora));
            pattern=.51*pow(.5+.5*sin(3*aurora),3);
            secondary=Sparkle(pos*9,time);
        }
        else if(branch==10)
        {
            tint=float3(.192,.076,.372);
            pattern=1-smoothstep(.037,.114,abs(pupil-.449));
            secondary=1-smoothstep(.05,.112,length(pos-.626*float2(cos(time),sin(time))));
            hot=float3(1,.798,.576);
        }
        else if(branch==11)
        {
            tint=float3(.933,.511,.038);
            pattern=pow(.5+.5*cos(14*angle+time*.71),4);
            secondary=1-smoothstep(.011,.07,abs(e-.686));
        }
        else
        {
            tint=float3(.388,.146,.038);
            float across=abs(frac(pos.x*3.5)-.5);
            float along=abs(frac(pos.y+time*.49+sin(floor(pos.x*3.5)*4))-.5);
            pattern=1-smoothstep(.24,.58,sqrt(across)+sqrt(along));
            secondary=.6*(1-smoothstep(.012,.069,across));
            hot=float3(1,.818,.279);
        }
        dark=tint*.106+float3(.021,.009,.035);
        float accent=smoothstep(.22,.77,level)*secondary;
        field=lerp(field,saturate(pattern+accent),.53+.47*level);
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
