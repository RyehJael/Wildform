// The same 3-D fields are evaluated in the whole animal's bind space. They
// don't depend on UV islands, bone transforms, time, cameras, or textures.
float Hash3(float3 p)
{
    p = frac(p*.1031);
    p += dot(p,p.yzx+33.33);
    return frac((p.x+p.y)*p.z);
}

float Grain(float3 p)
{
    float3 f = frac(p);
    f = f*f*(3-2*f);
    float3 c = floor(p);
    float4 n;
    n.x = lerp(Hash3(c),Hash3(c+float3(1,0,0)),f.x);
    n.y = lerp(Hash3(c+float3(0,1,0)),Hash3(c+float3(1,1,0)),f.x);
    n.z = lerp(Hash3(c+float3(0,0,1)),Hash3(c+float3(1,0,1)),f.x);
    n.w = lerp(Hash3(c+float3(0,1,1)),Hash3(c+1),f.x);
    return lerp(lerp(n.x,n.y,f.y),lerp(n.z,n.w,f.y),f.z);
}

float Cells(float3 p)
{
    return min(length(frac(p)-.5),length(frac(p+.5)-.5));
}

float HexEdge(float2 p)
{
    float2 stepSize = float2(1,1.73205);
    float2 a = (frac(p/stepSize)-.5)*stepSize;
    float2 b = (frac(p/stepSize+.5)-.5)*stepSize;
    float2 q = abs(dot(a,a)<dot(b,b) ? a : b);
    return max(q.x,dot(q,float2(.5,.8660254)));
}

float3 Relief(float3 n, float3 world, float h)
{
    float3 dx = ddx(world), dy = ddy(world);
    float3 r1 = cross(dy,n), r2 = cross(n,dx);
    float det = dot(dx,r1);
    float3 gradient = sign(det)*(ddx(h)*r1+ddy(h)*r2);
    return normalize(max(abs(det),.00000001)*n - gradient);
}

// Rotate around the neutral axis so highlights and dark pupils stay neutral.
float3 RotatePigment(float3 c,float angle)
{
    float s,co;
    sincos(angle,s,co);
    const float3 neutral=float3(.57735027,.57735027,.57735027);
    return saturate(c*co+cross(neutral,c)*s+neutral*dot(neutral,c)*(1-co));
}

float3 MotifPoint(float3 coord,float4 edit)
{
    return coord*edit.x+float3(0,.29*edit.y,edit.y);
}

float3 TintLayer(float3 before,float3 paint,float hue)
{
    if(hue==0)return paint;
    float mask=saturate(5*length(paint-before));
    return lerp(paint,RotatePigment(paint,hue),mask);
}

float3 MarkFinish(float3 before,float3 paint)
{
    paint=TintLayer(before,paint,_TintEdit.z);
    if(_PatternEdit.z!=1)paint=saturate(lerp(before,paint,_PatternEdit.z));
    return paint;
}

float3 Pattern(float3 color, float4 pos, float3 fitted, float4 uv, int kind, inout float3 normalWS, float3 world, float skinCoverage, float relief, out float glow)
{
    glow = 0;
    float3 tissue=color;
    float3 p = float3(abs(pos.x),pos.y-_Form.z,pos.z);
    float3 q = p / float3(_Form.x,_Form.y,_Magic.w);
    p.z=pos.w;
    float side = q.x;
    float face = (1-smoothstep(-.83,-.49,q.z))*(1-smoothstep(.49,.86,side))*(1-smoothstep(.32,.72,abs(q.y)));
    float belly = 1-smoothstep(-.58,-.26,q.y+side*.116);
    float noise = Grain(p*3.7)-.5;
    float3 field = p+float3(.093*sin(7*p.y+1.7*p.z),.071*cos(p.z*6+3*p.x),.074*cos(6*p.y-3*p.x))+.071*noise;
    float along = field.z+.233*field.y;
    float upper = smoothstep(-.72,.13,q.y+noise*.18);

    if (kind == 1 || kind == 12)
    {
        float transition = kind==12 ? 1-smoothstep(.14,.48,uv.w) : 1;
        // A hanging tail can sit well below the belly. Preserve its
        // dorsal pigment and the dark brush right to the end.
        if (kind==1) transition *= 1-_Feline*smoothstep(.012,.21,uv.w);
        if (_Structure.y>0 && kind==1)
            color=lerp(color,_Belly.rgb,1-smoothstep(-.07,.57,q.z-.21*q.y+.08*noise));
        color = lerp(color,_Belly.rgb,belly*.73*transition*(1-.81*_Coat.w)*(1-.94*_Structure.y));
        color = lerp(color,_Belly.rgb,face*.19);
        if (kind==1 && _Whale.x>0)
        {
            // Broken silver islands in bind space stay fixed as the back flexes.
            float3 water=float3(pos.x,p.y,p.z);
            float cloud=Grain(water*2.4);
            float spots=Grain(water*9.7+.44*cloud)+.37*Grain(water*24.3)+.4*cloud;
            float mask=smoothstep(-.82,-.18,q.y)*smoothstep(-2.9,-.6,p.z)*_Whale.x;
            color=lerp(color,_Belly.rgb,mask*(.162*smoothstep(.97,1.33,spots)+.044*cloud));
            color*=1-mask*(.137*(1-smoothstep(.49,.81,spots))+.05*(1-cloud));
        }
        if (kind==1 && _Whale.y>0)
        {
            // The grooves fan out around the jaw and disappear at the navel.
            float pleats=_Whale.y*(1-smoothstep(-.43,-.13,uv.y))*
                smoothstep(-1,-.83,q.z)*(1-smoothstep(.5,2.85,p.z));
            float arc=atan2(uv.x,max(.001,-uv.y))*82;
            pleats*=1-smoothstep(1.35,3.15,fwidth(arc));
            float groove=pow(.5+.5*cos(arc),3)*pleats;
            color=lerp(color,_Belly.rgb,.52*pleats)*(1-.28*groove);
            normalWS=Relief(normalWS,world,-.006*groove);
        }
        if (kind==1 && _Reef.z>0)
        {
            float crown=smoothstep(.05,.86,q.y)*(1-smoothstep(-.52,.17,q.z));
            color=lerp(color,_Glow.rgb,crown*_Reef.z*.94);
            float bib=1-smoothstep(-.42,-.24,q.y+.051*noise);
            color=lerp(color,_Belly.rgb,_Reef.y*bib*.97);
        }
        color *= 1+noise*.033;
    }
    if (kind == 6)
    {
        // Radius follows each polygon's actual perimeter, including the
        // vertical marginal scutes and the paired plates under the animal.
        float r=uv.x, age=abs(uv.w);
        float speckle=Grain(p*37)-.5;
        float band=r+.049*noise+.014*speckle;
        float rings=cos(34*band+1.6*sin(4*band));
        float wear=(1-smoothstep(.027,.126,fwidth(r)))*age;
        float seam=smoothstep(.915,.994,r)*uv.y;
        float lip=smoothstep(.76,.913,band)*(1-seam)*uv.y;
        float3 ochre=float3(.93,.696,.359);
        float flecks=Grain(17*p+.75*noise);
        float grain=uv.w<0 ? .41*smoothstep(.49,.85,flecks+.23*noise) :
            .098*(1+rings)*wear+.071*speckle;
        color*=.91+.26*noise+.113*speckle+.13*(1-r);
        color=lerp(color,ochre,saturate(grain+.18*lip+.138*age*(1-smoothstep(.08,.42,band))));
        color=lerp(color,color*.32,seam);
        normalWS=Relief(normalWS,world,.0016*wear*rings-.006*seam+.001*speckle);
    }

    float3 original = color;
    float covering = kind == 3 ? .42 : (kind == 4 || kind == 14 ? .28 : 1);
    if(kind==1 && uv.w<0) covering *= 1-.7*smoothstep(.62,.75,-uv.w);
    if(kind==5) covering *= 1-.92*smoothstep(.317,.814,uv.w);
    if(kind==11) covering = 1-.91*smoothstep(.67,.83,uv.y)*smoothstep(.09,.26,uv.w)*(1-smoothstep(.61,.89,uv.w));
    float allowed = lerp(1,upper*.75+.25,kind == 1 ? 1 : (kind==12 ? 1-smoothstep(.36,.96,uv.w) : 0))*(1-.88*face);
    float affinity = _Magic.x, intensity = _Magic.y*skinCoverage;
    // The fitted skin and its path share one coordinate field. Restore the
    // original coordinates before applying skin, markings and adaptations.
    float3 unscaledP=p, unscaledField=field;
    float startAlong=along;
    if (intensity > 0)
    {
        p=MotifPoint(p,_AffinityEdit);
        field=MotifPoint(field,_AffinityEdit);
        along=field.z+.233*field.y;
        float flame = sin(7.5*along+2.2*field.y+sin(9*field.x))+.42*cos(15*along-2*p.y);
        float wave = q.y+.37*flame+.29*noise;
        if (affinity == 2) wave = abs(wave-.22)*1.6+.24*cos(12*along);
        if (affinity == 3) wave = q.y+.4*sin(7*field.z+6*q.y)+.32*cos(8*field.x+field.z);
        if (affinity == 4) wave = .14+abs(frac(2.14*field.z+field.x)-.5)*1.6-abs(q.y-.05);
        if (affinity == 5) wave = q.y+.4*cos(3*along-3*q.y)+.45*noise;
        if (affinity == 6) wave = q.y+.46*sin(10*along-6*side);
        float border = .84-.65*intensity-.29*_AffinityEdit.y;
        float fill = smoothstep(border-.028,border+.036,wave);
        float bright = 1-smoothstep(.013,.049,abs(wave-border+.082));
        float3 tint = lerp(_Accent.rgb,_Ink.rgb,.16+.25*saturate(q.y));
        color = lerp(color,tint,fill*allowed*(.62+.25*intensity));
        color = lerp(color,_Glow.rgb,bright*allowed*.648);
        glow += bright*allowed*.22;
        // Elemental pigment lives under the sculpted folds. The second edge
        // becomes a distinctive motif, then an animated highlight and an
        // inner border. Keep its coordinates stable on a moving animal.
        if(intensity>.29)
        {
            float seam=wave-border;
            float tracer=1-smoothstep(.016,.044,abs(seam-.136));
            color=lerp(color,_Ink.rgb,.39*tracer*allowed);
            if(intensity>.49)
            {
                float engraving;
                if(affinity==1) engraving=abs(.68*sin(14*along+4.1*field.y)+noise-.584*wave);
                else if(affinity==2) engraving=abs(HexEdge(field.zy*4.13)-.424)*2;
                else if(affinity==3) engraving=abs(sin(27*along+6*abs(wave)))*.811;
                else if(affinity==4) engraving=abs(frac(along*4.32)-.5+.296*sin(field.y*17))+.016;
                else if(affinity==5) engraving=Cells(field*float3(4.1,5.3,5.6));
                else engraving=abs(cos(17*along+1.74*wave));
                float lace=(1-smoothstep(.044,.127,engraving))*fill*allowed;
                float pulse=intensity>.69?.52+.48*sin(4*along-2.6*_Time.y+wave):.51;
                color=lerp(color,_Glow.rgb,lace*(.27+.55*pulse));
                glow+=lace*.417*pulse;
                if(intensity>.89)
                {
                    float foil=(1-smoothstep(.014,.057,abs(seam+.231+.044*cos(21*along))))*allowed;
                    color=lerp(color,_Glow.rgb,foil*.819);
                    glow+=foil*(.246+.4*pulse);
                }
            }
        }
    }

    // Derived markings use the fitted bind-space field, including across
    // attachments. Motion affects the glow but never drags the pattern.
    if(_Evolution.z>0 && skinCoverage>0)
    {
        float heat=_Evolution.z;
        float gap=abs(Grain(field*3.9+noise*.37)-.5);
        float lava=1-smoothstep(.018+.031*heat,.046+.056*heat,gap);
        float3 rock=lerp(float3(.128,.046,.115),float3(1,.262,.027),lava);
        rock=lerp(rock,float3(1,.919,.36),1-smoothstep(.002,.025,gap));
        color=lerp(color,rock,allowed*(.5+.5*heat));
        glow+=lava*allowed*(.13+.46*heat);
    }
    if(_Evolution.w>0 && skinCoverage>0)
    {
        float spark=Cells(field*(4+2*_Evolution.w));
        float light=(1-smoothstep(.044,.105+.078*_Evolution.w,spark))*allowed;
        color=lerp(color,float3(1,.941,.42),light);
        glow+=light*(.4+.6*_Evolution.w)*(.8+.2*sin(4*_Time.y+along*8));
    }
    if(_Climates.x>0 && skinCoverage>0)
    {
        float aurora=field.y*10+along*4+2.1*sin(4*along+field.x*3);
        float3 curtain=lerp(float3(.636,.256,.925),float3(.121,1,.727),.5+.5*sin(aurora));
        color=lerp(color,curtain,allowed*(.38+.56*_Climates.x));
        glow+=allowed*.19*smoothstep(.35,1,cos(aurora*1.85)) * _Climates.x;
    }
    if(_Climates.y>0 && skinCoverage>0)
    {
        float crystal=HexEdge(float2(p.z*4.4,p.y*4.9+p.x*3)+noise*.32);
        float lace=smoothstep(.38-.126*_Climates.y,.455,crystal);
        float ice=saturate(.34+.77*_Climates.y)*allowed;
        color=lerp(color,lerp(float3(.37,.699,.95),float3(.945,1,1),lace),ice);
        normalWS=Relief(normalWS,world,.029*lace*ice);
    }

    p=unscaledP; field=unscaledField; along=startAlong;
    // Preserve the fitted pigment field before applying the player's
    // hues and markings. Use the older undercoat at the advancing edge.
    color=lerp(color,tissue,.954*relief);
    glow*=1-.91*relief;
    color=TintLayer(original,color,_AffinityEdit.z*skinCoverage);
    float cells = Cells(field*1.8+float3(.45,.1,.15));

    if(kind==0 || kind==1 || kind==5 || kind==10 || kind==11 || kind==12 || kind==13)
    {
        if(_TintEdit.x!=0)color=RotatePigment(color,_TintEdit.x);
        if(_SurfaceEdit.z!=0)
        {
            float grey=dot(color,float3(.299,.587,.114));
            color=saturate(lerp(grey.xxx,color,1+_SurfaceEdit.z));
        }
        if(_SurfaceEdit.w!=0)
            color=lerp(color,_SurfaceEdit.w>0?1:0,.86*abs(_SurfaceEdit.w));
    }
    // Keep surface texture and affinity fixed when moving the markings.
    float3 beforeMark = color;
    float3 savedP=p, savedQ=q, savedField=field;
    float savedAlong=along, savedCells=cells;
    float3 shift=float3(0,0,_PatternEdit.y);
    p=p*_PatternEdit.x+shift;
    field=field*_PatternEdit.x+shift;
    q.y=q.y*_PatternEdit.x+.35*_PatternEdit.y;
    along=field.z+.233*field.y;
    if (_PatternEdit.x!=1 || _PatternEdit.y!=0)
        cells=Cells(field*1.8+float3(.45,.1,.15));
    // A second band of pigment follows the same boundary as the
    // marking. Keep the bright broken edge in the creature's bind space.
    float3 trim=lerp(_Glow.rgb,_Belly.rgb,.209);
    float fray=0;
    if(_Trim.x>0)
    {
        float3 grain=p*float3(43,35,11);
        if(kind==12 || kind==10)grain=p*float3(43,11,35);
        fray=Grain(grain+noise*3)-.5;
    }
    // Stalking stripes and forest camouflage can span feathers, toes and a tail tip.
    if (_Hide.z>0)
    {
        float maturity=smoothstep(.21,.98,_Hide.z);
        float stripes=sin(12.7*along+1.51*p.x+1.56*noise+.74*maturity*sin(5*q.y+11*along));
        float m = smoothstep(.95-.52*_Hide.z,.99-.52*_Hide.z,stripes+.21*q.y);
        color = lerp(color,_Ink.rgb,m*allowed*(.58+.4*_Hide.z));
        float split=(1-smoothstep(.027,.146,abs(stripes-.679-.148*sin(6*q.y))))*smoothstep(-.32,.4,q.y);
        float fleck=smoothstep(.921,.997,cos(along*25-2*p.x))*smoothstep(.04,.35,noise);
        color=lerp(color,beforeMark,.79*split*maturity*m);
        color=lerp(color,_Ink.rgb,allowed*maturity*fleck);
        if(_Trim.x>0)
        {
            float border=abs(stripes+.21*q.y+.22*fray-(.97-.52*_Hide.z));
            color=lerp(color,trim,allowed*_Trim.x*(1-smoothstep(.03,.21,border)));
        }
    }
    if (_Wild.x>0)
    {
        // A 3D Voronoi network wraps the entire rest surface. Distance to
        // the runner-up site traces the narrow cream seams between patches.
        float3 at=(fitted*_PatternEdit.x+shift)*float3(2.18,1.95,1.91)+.099*noise;
        float3 cell=floor(at);
        float first=8,second=8,hue=0;
        [loop] for(uint k=0u;k<27u;k++)
        {
            float3 site=cell+float3(k%3u,(k/3u)%3u,k/9u)-1;
            float3 offset=float3(Hash3(site),Hash3(site+17),Hash3(site-11));
            float3 delta=site+.21+.58*offset-at;
            float d=dot(delta,delta);
            if(d<first){second=first;first=d;hue=offset.x;}
            else second=min(second,d);
        }
        float gap=sqrt(second)-sqrt(first);
        float border=.16-.109*_Wild.x;
        float fill=smoothstep(border,border+.053,gap+.012*noise);
        float3 patch=lerp(_Ink.rgb,_Accent.rgb,.12+.78*hue);
        float fade=smoothstep(-.68,-.25,q.z)*(1-smoothstep(_Form.w+.5,_Form.w+1.1,q.z));
        if(kind==12 || kind==10)fade*=smoothstep(.86,2.1,fitted.y);
        color=lerp(color,lerp(_Belly.rgb,patch,fill),fade*(.52+.47*_Wild.x));
    }
    else if (_Hide.w>0)
    {
        float cut = .145+_Hide.w*.129;
        float fill = 1-smoothstep(cut-.016,cut+.012,cells);
        float inner=(1-smoothstep(cut*.41,cut*.57,cells))*smoothstep(.2,.72,_Hide.w);
        float satellites=(1-smoothstep(.063,.114,Cells(field*3.49)))*smoothstep(.51,.96,_Hide.w);
        color=lerp(color,_Ink.rgb,.781*allowed*satellites);
        if (kind==1 && _Reef.y>0)
        {
            // Round dorsal flecks fade into a clean, pale underside.
            float spots=Cells(lerp(p,field,.51)*float3(3.4,3.6,3.3));
            float fleck=(1-smoothstep(cut-.02,cut+.012,spots))*smoothstep(-.36,.14,q.y);
            fill=lerp(fill,fleck,_Reef.y);
            inner*=1-_Reef.y;
        }
        color = lerp(color,lerp(_Ink.rgb,_Glow.rgb,inner*.76),allowed*fill*(.63+.29*_Hide.w));
        if(_Trim.x>0)
        {
            float border=abs(cells-cut+.069*fray);
            color=lerp(color,trim,allowed*_Trim.x*(1-smoothstep(.012,.044,border)));
        }
    }

    if(_Marks.x>0)
    {
        float cut=.145+.147*_Marks.x;
        // Darken the centre, split the ring into lobes, then add small
        // companion spots. Keep a continuous rim between the dark islands
        // so the silhouette still reads at normal viewing distance.
        float warm=smoothstep(.21,.58,_Marks.x);
        float broken=smoothstep(.38,.84,_Marks.x);
        float scatter=smoothstep(.61,.99,_Marks.x);
        float dapple=sin(p.y*21+p.z*17+4*noise);
        float rim=cells-cut+.102*broken*noise+.021*broken*dapple;
        float edge=.031+.027*warm+.028*broken*dapple;
        float ring=(1-smoothstep(edge-.014,edge+.013,abs(rim)))*
            lerp(smoothstep(-.41,-.031,noise),.456+.544*smoothstep(-.91,-.14,dapple),broken);
        float core=(1-smoothstep(-.09,.017,rim))*warm;
        float fleck=1-smoothstep(.112,.167,Cells(field*3.21+noise*.25));
        float patternInk=max(ring,scatter*max(fleck*smoothstep(-.047,.119,rim),
            (1-smoothstep(.056,.113,cells))*smoothstep(-.023,.226,noise)));
        color=lerp(color,beforeMark*.623+.061*_Glow.rgb,.83*allowed*core);
        color=lerp(color,_Ink.rgb,patternInk*allowed);
        if(_Trim.x>0)
        {
            // Broad, broken rosettes. Dark cores and a frayed dapple around
            // each cell share a single edge, even across a moving shoulder.
            float3 spot=field;
            spot.z+=(kind==12 ? -.46 : .26)*spot.y;
            spot.y+=.115*sin(spot.z*4.26+spot.x*2.5);
            float cell=Cells(spot*float3(1.56,1.63,1.29)+float3(.51,.19,.08));
            float d=cell-cut+.115*fray+.137*noise;
            float accent=saturate(.78+noise*1.27+fray*.67);
            float ink=1-smoothstep(-.05,.146,d);
            float border=(1-smoothstep(.029,.096,abs(d-.038)))*accent;
            if(kind==1 && _Feline>0 && savedQ.z<-.26)
            {
                float2 faceUV=float2(savedQ.x,savedQ.y);
                float forehead=smoothstep(.09,.61,faceUV.y+.34*faceUV.x);
                float arc=faceUV.x+.108*sin(8.7*faceUV.y-5.3*faceUV.x)+.086*noise+.026*fray;
                float streak=sin(33*arc+12*faceUV.y+.36*cos(51*arc+37*faceUV.y));
                float skull=(1-smoothstep(-.46,-.26,savedQ.z))*_Feline;
                float tracer=smoothstep(.627,.971,streak+fray*.64)*saturate(.84+noise+fray*.43);
                ink=lerp(ink,.64-.45*streak,skull*forehead);
                border=lerp(border,tracer,skull*forehead);
            }
            float3 pigment=lerp(beforeMark,lerp(_Ink.rgb*.47,beforeMark*.53,.71),ink);
            float3 blend=lerp(pigment,trim,border*.82);
            float coverage=kind==1 && uv.w>0 ? lerp(allowed,1,_Trim.w):allowed;
            color=lerp(color,lerp(beforeMark,blend,coverage),_Trim.x);
        }
    }
    if(_Marks.y>0)
    {
        float phase=9*p.z+.6*noise+.68*q.y;
        float m=smoothstep(.65-.58*_Marks.y,.73-.58*_Marks.y,cos(phase));
        float key=smoothstep(.2,1,_Marks.y)*(1-.95*_Reef.x);
        m=max(m,key*(1-smoothstep(.041,.163,abs(cos(phase)+.465))));
        color=lerp(color,_Glow.rgb,key*allowed*smoothstep(.689,.958,cos(phase))*.669);
        m*=1-.876*key*smoothstep(.689,.958,cos(phase));
        if (kind==1 && _Reef.x>0)
        {
            // Narrow vertical bars cross both flanks, with a matching
            // band through the eye. Their width follows Crossbands rank.
            float wave=cos(8.42*p.z+.84+.36*q.y+.56*q.y*q.y+.13*noise);
            float bar=smoothstep(.985-.52*_Marks.y,1.07-.52*_Marks.y,wave);
            m=lerp(m,bar,_Reef.x);
        }
        color=lerp(color,_Ink.rgb,m*allowed*.85);
    }
    if(_Marks.z>0)
    {
        float orbit = lerp(.453,.755,_Structure.z);
        float mask=length(float2((side-orbit)*1.31*_PatternEdit.x,(q.y-.143-(side-orbit)*.54)));
        color=lerp(color,lerp(_Ink.rgb,float3(.69,.072,.115),.59),
            (1-smoothstep(.073+.148*_Marks.z,.104+.163*_Marks.z,mask))*(1-smoothstep(-.68,-.41,q.z))*.84);
        color=lerp(color,_Belly.rgb,smoothstep(.084,.21,-q.y)*face);
        if(kind==1 && q.z<-.5)
        {
            float diamond=abs(q.x)*1.48+abs(q.y-.768)*.86;
            float arc=abs(q.y+.08-.81*pow(max(0,q.x-.44),1.24));
            float fleck=(1-smoothstep(.021,.047,arc))*smoothstep(.42,.57,q.x)*(1-smoothstep(.66,.83,q.x));
            float detail=max(fleck,1-smoothstep(.105,.12,diamond));
            float second=1-smoothstep(.014,.039,abs(arc-.134));
            detail=max(detail,smoothstep(.31,.91,_Marks.z)*second*smoothstep(.57,.71,q.x));
            if(_Marks.z>.79)detail=max(detail,1-smoothstep(.024,.043,abs(diamond-.226)));
            color=lerp(color,float3(.855,.104,.128),detail*_Marks.z);
        }
    }
    if(_Marks.w>0)
    {
        float border=q.y+.21*noise+.043*sin(6*p.z);
        float edge=smoothstep(-.391,-.16,border);
        float3 dorsal=lerp(_Ink.rgb,float3(.365,.523,.621),.64*smoothstep(-.1,1,q.y));
        color=lerp(color,lerp(_Belly.rgb,dorsal,edge),.42+.48*_Marks.w);
        float flank=smoothstep(.26,1,_Marks.w)*(1-_Whale.x*.841);
        float trimEdge=1-smoothstep(.024,.088,abs(border+.103-.067*sin(p.z*4.38)));
        color=lerp(color,_Belly.rgb,.59*flank*allowed*trimEdge);
        color=lerp(color,_Ink.rgb,.514*flank*allowed*smoothstep(.56,.81,border));
    }
    color=MarkFinish(beforeMark,color);
    p=savedP; field=savedField; q=savedQ;
    cells=savedCells; along=savedAlong;
    if(_Trim.w>0 && kind==1 && uv.w>0 && pos.z>_Form.w)
    {
        // Use the arc coordinate on a brush. Two folds can sit side by
        // side in space without sharing a band of color.
        float u=uv.w;
        float gate=_Trim.w*smoothstep(.035,.25,u);
        float wave=u*(59*_PatternEdit.x)+noise*2.59+_PatternEdit.y*3+uv.y*.71;
        float bar=smoothstep(.12,.81,cos(wave))*(.53+.47*smoothstep(-.42,.13,noise));
        float shadow=smoothstep(-.5,.3,cos(wave+2.27));
        float3 pattern=lerp(beforeMark,beforeMark*.47,.68*shadow);
        pattern=lerp(pattern,trim,bar*_Trim.x*.49);
        float band=gate*max(_Marks.x,max(_Hide.z,_Hide.w));
        color=lerp(color,MarkFinish(beforeMark,pattern),band);
        float white=smoothstep(.793,1,u+.083*noise)+(1-smoothstep(-.857,-.251,uv.y+.46*noise))*.736;
        color=lerp(color,float3(.947,.932,.949),gate*saturate(white)*_Trim.z);
    }
    if(_Trim.z>0)
    {
        float3 pale=lerp(float3(.831,.854,.901),_Belly.rgb,.12);
        float fringe=0;
        if(kind==1 && uv.w==0)fringe=(1-smoothstep(-.78,-.37,q.y+noise*.4))*smoothstep(-.69,.07,q.z);
        if(kind==12)
        {
            float calf=smoothstep(.14,.82,uv.y+.64*noise)*smoothstep(.13,.44,uv.w);
            float cuff=smoothstep(.713,.962,uv.w+.132*noise);
            fringe=max(calf,.914*cuff);
        }
        if(kind==11)fringe=smoothstep(.31,.88,uv.y)*.72;
        if(kind==10)fringe=.749+.48*noise;
        color=lerp(color,pale,_Trim.z*.82*fringe);
    }
    float3 markedTissue=color;
    float3 coatCoord=p*_SurfaceEdit.x;
    if(kind==1 || kind==12 || kind==0 || kind==10)
    {
        if(_Coat.x>0)
        {
            float f=sin(48*coatCoord.z+10*cos(coatCoord.y*9)+7*coatCoord.x);
            color*=1+.023*_Coat.x*f*(1-face)*(1-.96*_Structure.y);
        }
        if (_Coat.y>0)
        {
            float bumps=Cells(field*_SurfaceEdit.x*(12-5*_Coat.y));
            float rim=1-smoothstep(.016,.072,abs(bumps-.319));
            color=lerp(color,_Ink.rgb,rim*smoothstep(.31,1,_Coat.y)*.389);
            color=lerp(color,_Glow.rgb,(1-smoothstep(.098,.16,bumps))*smoothstep(.56,1,_Coat.y)*.337);
            color*=1-.25*smoothstep(.29,.43,bumps)*_Coat.y;
            normalWS=Relief(normalWS,world,.016*_Coat.y*(1-smoothstep(.1,.44,bumps)));
        }
    }
    if(_Coat.w>0 && (kind==1 || kind==12 || kind==0 || kind==10 || kind==11))
    {
        float folds=sin(coatCoord.y*59+noise*4.2+cos(coatCoord.z*10)+Grain(coatCoord*8)*3.14);
        float wrinkles=Grain(coatCoord*float3(12,32,17))*.54+.33*Grain(coatCoord*float3(48,74,57))+.13*folds;
        float crease=smoothstep(.718,.987,folds);
        float folds2=abs(Grain(coatCoord*float3(4,7,3))-.51);
        crease+=1.892*(1-smoothstep(.015,.079,folds2))*smoothstep(.31,.914,_Coat.w);
        color*=1+.234*_Coat.w*noise-.075*smoothstep(.74,.99,_Coat.w)*crease;
        float value=(.54+.46*_Coat.w)*(wrinkles-.5);
        float strength=kind==11?.73:1;
        color*=(1+(.22*value-.054*crease*_Coat.w)*strength);
        normalWS=Relief(normalWS,world,(.006*value-.00088*crease*_Coat.w)*strength);
    }
    // Adaptations have independent masks, so gaining a second one cannot
    // erase all evidence of the first, even with a strong elemental affinity.
    if (_Traits.x>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_FrostingEdit);
        float stride=motif.z+.233*motif.y;
        float frost = q.y+.31*side+.41*noise+.12*sin(14*stride);
        float fringe = smoothstep(1.13-.73*_Traits.x,1.35-.73*_Traits.x,frost);
        float speck = 1-smoothstep(.084,.124,Cells(motif*4.6));
        float fibre=sin(42*motif.y+7*noise+23*stride);
        float down=fringe*smoothstep(.23,.94,_Traits.x);
        float shade=(1-smoothstep(.047,.14,abs(frost-.997+.47*_Traits.x+.057*fibre)));
        color=lerp(color,float3(.261,.581,.74),allowed*(.38*down+.449*shade*_Traits.x));
        color=lerp(color,float3(.842,.966,1),allowed*saturate(fringe*.41+speck*.451+down*.376*fibre));
        color=TintLayer(underlying,color,_FrostingEdit.z);
    }
    if (_Traits.w>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_SeamEdit);
        float seam = abs(Grain(motif*4.53)-.52);
        float copper = (1-smoothstep(.013,.043+.024*_Traits.w,seam))*allowed;
        float oxidation=smoothstep(.2,.968,_Traits.w);
        float vein=(1-smoothstep(.012,.036,abs(seam-.085)))*oxidation;
        color=lerp(color,float3(.451,.161,.085),allowed*vein*.741);
        color=lerp(color,float3(1,.551,.215),copper*(.53+.45*_Traits.w));
        glow+=copper*smoothstep(.51,.998,_Traits.w)*(.31+.167*sin(19*motif.z+2.4*_Time.y));
        color=TintLayer(underlying,color,_SeamEdit.z);
    }
    if (_Ecology.y>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_RippleEdit);
        float ripples = sin(17*motif.y+6*motif.z+2.53*noise);
        float eddy=smoothstep(.27,1,_Ecology.y)*allowed;
        float ripplet=smoothstep(.79,.986,cos(21*motif.y-6*motif.z+1.67*noise));
        color=lerp(color,float3(.026,.389,.464),ripplet*eddy*.49);
        color=lerp(color,float3(.24,.951,.912),smoothstep(.94-.24*_Ecology.y,1,ripples)*allowed*.81);
        color=lerp(color,_Belly.rgb,smoothstep(.69,1,_Ecology.y)*eddy*ripplet*smoothstep(.28,.787,ripples));
        color=TintLayer(underlying,color,_RippleEdit.z);
    }
    if (_Ecology.x>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_VeinEdit);
        float3 at=MotifPoint(p,_VeinEdit);
        float branch = abs(sin(motif.z*12+abs(sin(motif.y*9+at.x*5))*1.24+motif.y*4.6));
        float leaf=smoothstep(.3,1,_Ecology.x);
        float fork=abs(sin(21*motif.y-6*motif.z+branch*3));
        float fine=(1-smoothstep(.013,.178,fork))*leaf*(1-smoothstep(.29,.761,branch));
        color=lerp(color,float3(.134,.526,.237),allowed*(fine+.341*leaf));
        color=lerp(color,float3(.64,.96,.38),allowed*(1-smoothstep(.041,.13+.144*_Ecology.x,branch))*.78);
        glow+=fine*allowed*smoothstep(.47,.97,_Ecology.x)*(.24+.21*sin(5*at.y-2.7*_Time.y));
        color=TintLayer(underlying,color,_VeinEdit.z);
    }
    if (_Traits.z>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_StarEdit);
        float3 at=MotifPoint(p,_StarEdit);
        float stars = 1-smoothstep(.062,.126,Cells(at*5.41+noise*.32));
        stars *= (.19+_Dusk.x*1.42+.522*smoothstep(.29,1,_Traits.z))*smoothstep(.49-.33*_Traits.z,.59-.33*_Traits.z,Grain(at*6.3))*allowed;
        float dust=smoothstep(.42,.97,_Traits.z)*allowed;
        float trace=smoothstep(.889,.992,cos(at.z*7.13+2*noise-at.y*3.9))*smoothstep(.21,.79,Grain(motif*4.19));
        color+=float3(.113,.196,.415)*(trace*.24+.48*smoothstep(.64,.771,Grain(motif*2.4)))*dust;
        color=lerp(color,float3(.82,.83,1),saturate(stars));
        glow += stars;
        if(_Dusk.x>0)
        {
            float nebula=Grain(motif*3+noise*.32);
            color+=float3(.28,.157,.562)*smoothstep(.34,.69,nebula)*_Dusk.x*allowed;
        }
        if(_Dusk.y>0)
        {
            float2 led=float2(frac(at.z*5.7)-.5,frac(at.y*3+at.x+.27*sin(at.z*3.1))-.5);
            float bulbs=(1-smoothstep(.083,.151+.064*_Dusk.y,length(led)))*allowed;
            color=lerp(color,float3(.084,.934,.962),bulbs);
            glow+=bulbs*(.41+.51*_Dusk.y);
        }
        color=TintLayer(underlying,color,_StarEdit.z);
    }
    if (_Traits.y>0)
    {
        float3 underlying=color;
        float3 motif=MotifPoint(field,_WarningEdit);
        float3 at=MotifPoint(p,_WarningEdit);
        float stride=motif.z+.233*motif.y;
        float edge = abs(Cells(motif*1.38+.077)-.201-.041*_Traits.y);
        float ring = (1-smoothstep(.026,.049+.022*_Traits.y,edge))*allowed;
        color = lerp(color,float3(.172,.088,.252),(1-smoothstep(.072,.097,edge))*allowed*.87);
        color = lerp(color,float3(.742,1,.128),ring*(.176+.824*_Climates.z));
        float danger=smoothstep(.25,1,_Traits.y)*(1-.542*_Climates.z);
        float spots=(1-smoothstep(.012,.057,abs(edge-.128)))*smoothstep(.36,.77,Grain(motif*4.39));
        color=lerp(color,float3(.787,1,.218),danger*(.627*ring+.752*allowed*spots));
        glow+=ring*(.38*_Climates.z+.167*danger);
        if(_Climates.w>0)
        {
            float stripe=smoothstep(.04,.23,sin(14*stride+noise*1.8+2.79*at.y));
            color=lerp(color,lerp(float3(.058,.031,.106),float3(1,.79,.044),stripe),allowed*(.42+.57*_Climates.w));
        }
        color=TintLayer(underlying,color,_WarningEdit.z);
    }
    // The three pigment traits retain their user-selected palette.
    // Build interest through mottling, glints and changing edge values.
    if(_Pigments.x>.2 || _Pigments.y>.2 || _Pigments.z>.2)
    {
        float3 mature=smoothstep(.2,1,_Pigments.xyz)*allowed;
        float edge=1-saturate(dot(normalWS,GetWorldSpaceNormalizeViewDir(world)));
        float patches=Grain(field*3.69+noise*.38);
        float hide=smoothstep(.491,.612,patches);
        float speckle=smoothstep(.81,.967,cos(37*field.z+7*patches))*smoothstep(.14,.93,patches);
        color*=1+mature.x*(.225*hide-.162+.149*speckle);
        color*=1-.342*mature.y*(1-hide);
        color+=mature.y*edge*edge*lerp(color,_Ink.rgb,.37)*.597;
        color*=1+mature.z*(.33*(patches-.45)+.258*edge*edge);
        color=lerp(color,_Glow.rgb,mature.z*speckle*.269);
    }
    color = lerp(original,color,covering);
    if(_Structure.x>0 && (kind==1 || kind==0))
    {
        float3 skin=lerp(p,fitted+float3(.37,.16,0)*noise,_Reef.w)*_SurfaceEdit.x;
        float cell = Cells((skin+.043*noise)*float3(21,23,17));
        float tone = Grain(skin*float3(8,8,5));
        float pigment = 1-smoothstep(.128,.219,cell+.148*noise);
        float active = _Structure.x*smoothstep(-.66,.27,q.y+.381*noise);
        // The arm's underside turns up when it coils. Fade the mantle
        // pattern toward the suckers in the arm's own moving frame.
        if(kind==0 && uv.w<=-1.99)
            active=_Structure.x*(1-smoothstep(.43,1.79,-uv.w-2))*
                (1-smoothstep(.06,.87,uv.x))*(.57-.298*uv.y);
        color=lerp(color,_Ink.rgb,active*(.236*tone+.591*pigment));
        color=lerp(color,_Glow.rgb,.47*active*smoothstep(.612,.788,tone));
        color=lerp(color,_Belly.rgb,.37*_Structure.x*(1-active));
        float ripple=.5+.5*cos(4.37*p.z-2.38*_Time.y+9.31*tone);
        float rim=1-smoothstep(.018,.054,abs(cell-.281));
        color=lerp(color,_Glow.rgb,rim*active*ripple*smoothstep(.32,1,_Structure.x)*.573);
        glow+=_Pulse*active*3;
    }
    if (kind==14)
    {
        float fold = sin(uv.x*22+uv.y*4+noise*1.51);
        float vein = abs(Grain(field*7.74)-.49);
        color *= .952+.043*fold+.114*noise;
        color = lerp(color,_Ink.rgb,(1-smoothstep(.011,.058,vein))*.17);
        normalWS=Relief(normalWS,world,.0021*fold+.00061*noise);
    }
    if (_Structure.w>0 && (kind==1 || kind==12))
    {
        // Pale short hair still carries warm and cool tones over the planes
        // of the flank, shoulder and cheek. Keep the coronet and muzzle dark.
        float coat=Grain(p*float3(71,86,29)+.92*noise);
        float muscle=Grain(p*float3(3,4,2));
        float bloom=smoothstep(-.53,.49,q.y);
        float3 under=lerp(float3(.886,.866,.883),float3(1,.978,.944),bloom);
        color*=lerp(1,under*(.947+.068*muscle+.066*coat),.73*_Structure.w);
        normalWS=Relief(normalWS,world,.00039*coat*_Structure.w);
    }
    if (kind==13)
    {
        float fibre = sin(38*uv.x+4*uv.w+7*uv.y);
        float streak = sin(76*uv.x-2*uv.w-11*uv.y);
        color *= 1 + .028*fibre + .026*streak;
        normalWS=Relief(normalWS,world,.000063*(fibre+streak));
    }
    if (kind==5)
    {
        float shaft = 1-smoothstep(.016,.08,abs(uv.x));
        float rib = sin(uv.w*123-abs(uv.x)*9);
        color *= 1+.04*rib-.134*smoothstep(.65,1,abs(uv.x));
        color = lerp(color,_Belly.rgb,shaft*.216);
        normalWS=Relief(normalWS,world,.00046*rib+.0012*shaft);
        if(_Magic.x==1 && skinCoverage>0)
        {
            float hot=smoothstep(.721,.987,uv.w)*_Magic.y;
            color=lerp(color,_Glow.rgb,.519*hot);
            glow+=.437*hot;
        }
    }
    if (_Hide.y>0 && (kind == 1 || kind == 0 || kind == 10 || kind == 12))
    {
        float longitude = atan2(q.y,abs(q.x)+.001);
        float2 grid = float2(longitude*8.2,p.z*10.5)+.059*noise;
        if (kind != 1 && kind != 12) grid = float2(p.y*5+p.z*3,p.z*5+p.x*4);
        grid*=(1-.623*_Evolution.x)*_SurfaceEdit.x;
        grid.y*=1-.231*smoothstep(.21,1,_Hide.y);
        float d = HexEdge(grid);
        if(_Evolution.y>0)
        {
            float edge=1-abs(dot(normalWS,GetWorldSpaceNormalizeViewDir(world)));
            float3 film=.59+.40*cos(float3(.8,2.6,4.2)+10*edge+d*2.2+noise);
            color=lerp(color,film,allowed*(.463+.47*_Evolution.y));
        }
        if(_Evolution.x>0)
        {
            color=lerp(color,float3(.096,.124,.23),smoothstep(.289,.452,d)*allowed*_Evolution.x);
        }
        float m = smoothstep(.56-.75*_Hide.y,.76-.75*_Hide.y,q.y+.47*side+.1*noise);
        if (kind==1 && uv.w<0) m=max(m,.64*_Hide.y);
        if(kind==12 || kind==10)
        {
            float phi=atan2(uv.y,uv.x);
            grid=kind==12?float2(phi*3.03,uv.w*25):p.xz*13;
            // Continue the body field across the proximal muscle. The scales
            // turn with the limb beyond the shoulder and follow its own axis.
            float local=kind==12?smoothstep(.184,.422,uv.w):1;
            d=lerp(d,HexEdge(grid),local);
            m=lerp(m,_Hide.y,local);
        }
        m *= (1-face);
        color *= 1-.32*smoothstep(.395,.5,d)*m;
        color = lerp(color,_Glow.rgb,.14*m*(1-smoothstep(.32,.41,d)));
        float band=1-smoothstep(.019,.046,abs(d-.324));
        color=lerp(color,_Ink.rgb,.426*m*band*smoothstep(.378,.799,_Hide.y));
        color=lerp(color,_Glow.rgb,.357*m*(1-smoothstep(.049,.146,d))*smoothstep(.714,.99,_Hide.y));
        normalWS = Relief(normalWS,world,.006*m*(1-smoothstep(.13,.51,d)));
        if(kind==1 && _Structure.z>0)
        {
            // Rounded ventral scales wrap from the throat right down the
            // belly. Slope the transverse overlap back towards either flank.
            float throat=smoothstep(.25,.67,-q.y-.39*side)*smoothstep(-.93,-.44,q.z);
            float ridge=p.z*6.8-1.42*side*side+.138*noise;
            float groove=abs(frac(ridge)-.5);
            float aa=min(.27,.5*fwidth(ridge));
            float seamLine=1-smoothstep(.017,.078+aa,groove);
        float strength=throat*_Hide.y;
            color=lerp(color,lerp(_Belly.rgb,_Ink.rgb,.49*seamLine+.133*side),.816*strength);
            normalWS=Relief(normalWS,world,.018*strength*smoothstep(.0,.37,groove));
        }
    }
    if (_Hide.x>0 && (kind == 1 || kind == 0 || kind == 10 || kind==12))
    {
        if(_Trim.z>0 && (kind==12 || kind==10))coatCoord=coatCoord.xzy;
        float fuzz=Grain(coatCoord*float3(94,127,36)+noise*4);
        float guard=Grain(coatCoord*float3(46,51,13)+noise*3);
        color *= 1+(fuzz-.5)*(.076+.093*_Hide.x)+(guard-.5)*.111*_Hide.x;
        color*=1+_Trim.z*((fuzz-.5)*.149+(guard-.5)*.23);
        normalWS=Relief(normalWS,world,(.0013+.00078*_Trim.z)*_Hide.x*(fuzz+.61*guard));
    }
    if(_Coat.x>0 && kind==1)
    {
        // Small, staggered contour feathers beneath the longer breast plumes.
        float plume=1-_Structure.y*smoothstep(.04,.602,q.z);
        float2 feather=float2(atan2(q.y,q.x+.0001)*8,p.z*6.37)*_SurfaceEdit.x;
        feather.x+=.5*floor(feather.y);
        float2 st=frac(feather)-.5;
        float arc=st.y+.943*st.x*st.x;
        float barbs=sin(st.y*29-7*abs(st.x));
        float density=_Coat.x*plume*(1-face)*.453;
        color*=1+density*(.04*barbs-.129*smoothstep(.207,.32,arc));
        normalWS=Relief(normalWS,world,.006*density*(1-smoothstep(.117,.374,arc)));
    }
    if(_Wild.y>0 && (kind==1 || kind==5 || kind==0 || kind==11 || kind==12))
    {
        float glint=saturate(dot(normalWS,GetWorldSpaceNormalizeViewDir(world)));
        float3 mantle=lerp(float3(.07,.27,.46),float3(.08,.71,.47),glint);
        mantle=lerp(mantle,float3(.68,.88,.20),smoothstep(.77,.99,glint)*.45);
        float3 bib=lerp(float3(.39,.025,.24),float3(1,.083,.14),glint);
        float2 flecks=float2(atan2(q.y,q.x+.001)*7.5,p.z*14);
        flecks.x+=.5*floor(flecks.y);
        float accent=1-smoothstep(.23,.49,length(frac(flecks)-.5));
        bib*=.79+.33*accent;
        mantle*=.91+.14*accent;
        float throat=smoothstep(-.86,-.53,q.z)*(1-smoothstep(-.19,.018,q.z))
            *smoothstep(.16,.54,-q.y+.15*noise);
        float3 plumage=lerp(_Belly.rgb,mantle,smoothstep(-.37,-.11,q.y+.19*noise));
        plumage=lerp(plumage,bib,throat);
        if(kind==5 && q.x>1)plumage=lerp(color,mantle,.21);
        color=lerp(color,plumage,(.13+.73*_Wild.y)*(kind==12?.16:1));
        glow+=.11*glint*throat*_Wild.y;
    }
    if (_Structure.z == 0 && kind == 1 && q.z<-.52 && _Vision.w<.5 && _Marks.z==0)
    {
        float2 delta = float2((side-.583)*1.04,(p.y+.126)*1.76);
        float blush = 1-smoothstep(.045,.219,length(delta));
        color = lerp(color,float3(1,.469,.458),blush*.49);
        float freckles = min(length(delta+float2(.061,-.036)),length(delta-float2(.004,.064)));
        freckles = min(freckles,length(delta-float2(.083,.012)));
        color = lerp(color,float3(1,.963,.796),1-smoothstep(.018,.027,freckles));
    }
    color=lerp(color,markedTissue,.79*relief);
    beforeMark=color;
    p=p*_PatternEdit.x+shift;
    field=field*_PatternEdit.x+shift;
    if(_Enchantment.z>0 && (kind==1 || kind==12 || kind==0 || kind==10 || kind==5 || kind==11 || kind==14))
    {
        // Mirror the dust across the midline and sample it in bind space.
        // Fine rims keep the pale centers legible on a light coat.
        float amount=_Enchantment.z;
        float3 dustPos=field*float3(4.31,4.71,4.54);
        float radius=.108+.116*amount;
        float d=Cells(dustPos);
        float scatter=smoothstep(.642-.421*amount,.783-.421*amount,Grain(field*3.2));
        float stipple=allowed*(.47+.53*amount)*scatter;
        float scatter2=1-smoothstep(.051,.113,Cells(1.714*dustPos));
        color=lerp(color,_Accent.rgb,scatter2*stipple*smoothstep(.319,.96,amount)*.79);
        if(kind==14)stipple*=.56*smoothstep(.79,.951,uv.y);
        float3 pearl=lerp(float3(1,.984,.935),_Glow.rgb,.126*intensity);
        color=lerp(color,_Ink.rgb,.65*stipple*(1-smoothstep(radius+.016,radius+.084,d)));
        color=lerp(color,pearl,stipple*(1-smoothstep(radius-.053,radius+.018,d)));
    }
    if(_Enchantment.x>0 && (kind==1 || kind==12 || kind==0 || kind==10 || kind==5))
    {
        // A repeated angular motif in the unposed body field stays put when the spine bends.
        float level=_Enchantment.x;
        float2 st=float2(p.z*1.62,atan2(q.y,q.x+.002)*2.36);
        if(kind==12 || kind==10)st=float2((p.x+p.z)*1.86,p.y*2.01);
        float2 rune=abs(frac(st)-.5);
        float diamond=abs(rune.x+.75*rune.y-.24);
        float notch=max(abs(rune.x-.057),rune.y-.197);
        float bar=min(abs(rune.x-.413),abs(rune.y-.416)+.45*step(.31,rune.x));
        float strokes=diamond;
        if(level>.29)strokes=min(strokes,notch);
        if(level>.49)strokes=min(strokes,bar);
        if(level>.69)strokes=min(strokes,abs(rune.x+.75*rune.y-.407));
        if(level>.89)strokes=min(strokes,abs(rune.y-.364)+step(.201,rune.x));
        float ink=1-smoothstep(.011,.041,strokes);
        color=lerp(color,_Ink.rgb,allowed*level*.556*(1-smoothstep(.018,.079,strokes)));
        float lit=ink*(.21+.79*level)*allowed;
        color=lerp(color,_Ink.rgb,lit*.27);
        color=lerp(color,lerp(float3(.24,.91,1),_Glow.rgb,.46),lit);
        glow+=lit*(.64+.35*sin(2*_Time.y+3*p.z));
    }
    color=MarkFinish(beforeMark,color);
    p=savedP; field=savedField;
    if(_Enchantment.y>0 && (kind==1 || kind==12 || kind==0 || kind==10))
    {
        float k=_Enchantment.y;
        float2 uvFacet=float2((p.z+.19*q.y)*4.15,atan2(q.y,q.x+.001)*3.83);
        if(kind!=1)uvFacet=float2((p.x+p.z)*4,p.y*5);
        uvFacet*=_SurfaceEdit.x;
        float2 f=frac(uvFacet);
        float id=Hash3(float3(floor(uvFacet),step(f.x,f.y)));
        float seam=min(abs(f.x-f.y),min(min(f.x,1-f.x),min(f.y,1-f.y)));
        float rim=1-smoothstep(.009,.041,seam);
        float3 gem=lerp(_Ink.rgb,_Glow.rgb,.066+.62*id);
        float inclusion=1-smoothstep(.011,.046,abs(abs(f.x+f.y-1)-.217));
        gem=lerp(gem,_Glow.rgb,inclusion*smoothstep(.43,.94,k)*.474);
        float sparkle=pow(1-abs(dot(normalWS,GetWorldSpaceNormalizeViewDir(world))),2);
        color=lerp(color,gem+sparkle*.22+rim*_Glow.rgb*.48,k*(.96-.41*face)*(1-.89*relief));
        glow+=k*rim*(.29+.21*cos(_Time.y*2+id*16))*(1-.87*relief);
        normalWS=Relief(normalWS,world,.009*k*saturate(seam*6));
    }
    if(_Coat.z>0 && (kind==1 || kind==12 || kind==0))
    {
        float striae=Grain(coatCoord*float3(69,83,22));
        color*=1+(.09+.096*abs(_SurfaceEdit.x-1))*_Coat.z*(striae-.5);
        float gloss=smoothstep(.23,.938,_Coat.z)*(1-.881*_Whale.x);
        float edge=1-saturate(dot(normalWS,GetWorldSpaceNormalizeViewDir(world)));
        float caustic=abs(q.y+.139*sin(3*p.z)+.183*noise-.073);
        color=lerp(color,_Belly.rgb,gloss*(.238*(1-smoothstep(.018,.17,caustic))+.657*edge*edge));
        color=lerp(color,_Ink.rgb,.283*gloss*smoothstep(.346,.911,q.y));
        normalWS=Relief(normalWS,world,.00073*_Coat.z*striae);
    }
    return color;
}
