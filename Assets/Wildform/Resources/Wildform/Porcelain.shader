Shader "Wildform/Porcelain"
{
    Properties
    {
        [HideInInspector] _SkinScale ("Skinned model scale", Vector) = (1,1,1,0)
        [HideInInspector] _SceneLighting ("Use environment lighting", Float) = 0
        [HideInInspector] _BendRange ("Bend range", Vector) = (0,0,0,0)
        [HideInInspector] _WriteDepth ("Write depth", Float) = 1
        [HideInInspector] _Source ("Source", Float) = 1
        [HideInInspector] _Destination ("Destination", Float) = 0
    }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #define BEND_SAMPLES 96
    CBUFFER_START(UnityPerMaterial)
        float4 _Form, _Hide, _Magic, _Traits, _Ecology, _Accent, _Ink, _Glow, _Belly;
        float4 _PatternEdit, _SurfaceEdit, _TintEdit, _Trim;
        float4 _AffinityEdit, _FrostingEdit, _WarningEdit, _StarEdit, _SeamEdit, _VeinEdit, _RippleEdit;
        float4 _Vision, _Coat, _Marks, _Pigments, _Structure, _Evolution, _Climates, _Dusk, _Wild, _Enchantment;
        float4 _AspectCue, _AspectChange, _BasePigment, _BackStyle, _ManeStyle, _FinStyle, _EarStyle;
        float _Pulse, _WriteDepth, _Source, _Destination;
        float4 _BendRange, _SkinScale;
        float _FeatherFold, _Feline, _SceneLighting, _Silver;
        float4 _Reef;
        float4 _Whale, _WhalePanels;
        float4 _BendData[BEND_SAMPLES];
        float4 _BendLift[BEND_SAMPLES];
    CBUFFER_END
    // Optional host lighting. Linear key and night amount, mist and
    // subject distance, immersion / sunset / depth / animation time.
    float4 _WildformLight, _WildformMist, _WildformWeather;
    #include "ManeSurface.hlsl"
    #include "WingSurface.hlsl"
    float Sparkle(float2 q,float time);
    #include "TailSurface.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "ShellSurface.hlsl"
    #include "BackSurface.hlsl"
    #include "SideSurface.hlsl"
    #include "EarSurface.hlsl"

    void AspectFlutter(inout float3 p,float4 detail,float element,float path,float across)
    {
        if(_AspectCue.w<1.5 || detail.w<=0 || detail.x<.5)return;
        // Blade plates move on the crest joints. Their fourth channel
        // carries the growth of the enamel inlay, never wind amplitude.
        if(detail.x==63 && detail.z>=10 && detail.z<=14)return;
        if(detail.x==79)
        {
            // Roots stay fixed as the free edge moves. Phase is constant
            // along each fold, so a surface bends coherently with its rig.
            float t=detail.y;
            float phase=detail.z+1.6*p.z;
            float beat=_AspectCue.z;
            float wave=sin(phase-2.4*beat+3*t);
            float3 bend=float3(wave,.35*cos(phase-beat),.14*wave);
            if(element==1)bend=float3(.41*sin(phase-4*beat),.84+.46*sin(phase-6*beat+5*t),wave);
            if(element==2)bend*=.19;
            if(element==3)bend=float3(.22*cos(phase-.8*beat),.24*wave,.46*sin(phase-1.15*beat));
            if(element==4)bend=float3(wave,cos(phase-3*beat),.67+.46*wave);
            if(element==5)bend=float3(sin(phase-.91*beat),.68*cos(phase-.88*beat),.45*wave);
            if(element==6)bend*=.27;
            if(path==1)bend+=float3(0,wave,1.15);
            if(path==2 || path==3)bend*=.09;
            if(path==4)bend.y-=.38+.22*wave;
            if(path==5)bend.y+=.26*sin(phase+2*beat);
            if(path==6)bend*=.27;
            if(path==7)bend.xz+=float2(sin(phase-3*beat),cos(phase-3*beat));
            if(path==8)bend*=pow(saturate(sin(phase+11*beat)),12);
            if(path==9)bend.yz+=float2(sin(phase-1.6*beat+4*t),1);
            if(path==10)bend.y-=.8+.46*sin(4*t+phase-beat);
            if(path==11)bend.y+=.23*sin(phase-.9*beat);
            if(path==12)bend.z+=.36+.23*wave;
            p+=detail.w*t*t*bend;
            return;
        }
        if(detail.x>=78)
        {
            // Tail film uses its joint chain alone (zero sway). The paired
            // fans share the exact bend function of their opaque rays.
            FinBend(p,detail,element,path);
            return;
        }
        if(detail.x>=75)
        {
            EarBend(p,detail,element,path);
            return;
        }
        if(detail.x>=72)
        {
            FinBend(p,detail,element,path);
            return;
        }
        if(detail.x>=69)
        {
            BackBend(p,detail,element,path);
            return;
        }
        if(detail.x==64 || detail.x==65)
        {
            ShellBend(p,detail,element,path);
            return;
        }
        if(detail.x==62)
        {
            float phase=detail.z;
            float drift=frac(.31*_AspectCue.z+phase);
            float angle=phase+drift*2.47;
            p+=detail.w*drift*float3(.68*sin(angle),.52+.46*cos(phase),1.13+.43*cos(angle));
            return;
        }
        if(detail.x>=53 && detail.x<=61)
        {
            TailBend(p,detail,element,path);
            return;
        }
        if(detail.x>=47 && detail.x<=52)
        {
            WingBend(p,detail,element,path,across);
            return;
        }
        if(detail.x>=40 && detail.x<=46)
        {
            ManeBend(p,detail,element,path);
            return;
        }
        float phase=detail.z;
        float age=_AspectCue.z;
        float u=detail.y;
        float wave=phase+u*6.1;
        float speed=age*2.5;
        // Independent sub-parts move as a unit (ice, dew, falling petals).
        // A ribbon or a flame bends along its own length instead.
        if(detail.x==27 || detail.x==39)
        {
            // The nine junctions stay fixed. Each span takes a different
            // route on a new discharge, including the translucent outline.
            float cycle=floor(age*6.8+phase)*4.677;
            float noise=floor(u*8)*11.83+cycle+phase;
            float arm=sin(25.1327412*u);
            p+=detail.w*arm*float3(sin(noise),sin(2.57*noise),cos(1.11*noise));
            return;
        }
        if(detail.x==32 || detail.x==33 || detail.x==38)
        {
            float fall=frac(age*(detail.x==32?1.6:detail.x==38?.85:.38)+phase);
            float drift=sin(fall*6.283+phase);
            if(detail.x==33)
            {
                float tumble=phase+fall*15.7;
                float flutter=(u-.5)*.088;
                p+=detail.w*float3(.17*drift+flutter*cos(tumble),-fall+.032*sin(tumble)+flutter*sin(tumble),
                    .19*cos(phase+fall*8)+.36*fall);
                return;
            }
            p+=detail.w*float3(.072*drift,-fall*(.46+.54*fall),
                detail.x==32?.34*fall:.137*cos(fall*8+phase));
            return;
        }
        if(detail.x==19 || detail.x==22 || detail.x==23 || detail.x==28 || detail.x==30 || detail.x==37)
        {
            float spin=age*1.4+phase;
            p+=detail.w*float3(.69*cos(spin),sin(spin*1.23),.72*sin(spin));
            return;
        }
        if(detail.x==26 || detail.x==31)
        {
            float gust=phase+u*11.3-age*3;
            p+=detail.w*sin(3.14159265*u)*float3(.58*sin(gust),cos(.94*gust),.52*sin(.69*gust));
            return;
        }
        if(detail.x==16 || detail.x==18 || detail.x==35)
        {
            float drift=age*2.09-15.3*u-phase;
            p+=detail.w*smoothstep(.04,.67,u)*float3(.81*sin(drift*.72+phase),
                .8*cos(drift)+.41*sin(1.6*drift-.6*phase),.39*cos(.85*drift));
            return;
        }
        if(detail.x==15 || detail.x==17)
        {
            float fall=frac(age*1.07+phase);
            p.y-=detail.w*fall*fall;
            return;
        }
        if(detail.x==13)
        {
            // Vapor is pinned at the crystal edge. Eddies widen and sink
            // along each separate plume while the rest of the tail swings.
            float w=age*2.23+phase-u*6.42;
            float drift=detail.w*u*(1.16+.61*u);
            float3 flow=float3(.78*sin(w)+.34*cos(1.69*w-phase),
                .26*sin(w*.78+phase)-.42,.63*cos(w*1.17)+.38*sin(2*w));
            p+=flow*drift;
            return;
        }
        if(detail.x==11)
        {
            float h=frac(age*.89+phase);
            p+=detail.w*float3(.28*sin(age*4+phase),2.27*h-.35,.39*cos(age*5+phase));
            return;
        }
        if(detail.x==1 || detail.x==10 || detail.x==34)
        {
            float heat=age*9.8;
            // Two waves travel from the burn front to the tip. Keep the
            // root pinned as the flame leans and its silhouette breaks up.
            float flicker=sin(heat*.31+phase)*.56;
            float swing=wave+flicker;
            p+=detail.w*u*(.29+.91*u)*float3(
                sin(heat-swing)+.42*sin(1.71*heat-2.3*swing),
                .86*sin(.97*heat-1.6*wave)+.43*cos(heat*1.69-swing),
                cos(1.12*heat-swing)+.52*sin(1.99*heat-2*swing));
            return;
        }
        if(detail.x==4)u=1;
        p+=detail.w*u*u*float3(.64*sin(speed+wave),.73*cos(speed+phase),.57*sin(speed*1.4+phase));
    }

    // Sample both fields at the same material station. The mount blend
    // locks the stroke of a wing or a tucked foot to its socket.
    void Span(float4 a, float4 b, float4 c, float4 d, float t, float rate,
              out float4 curve, out float4 grad)
    {
        float4 v=.5*(c-a);
        float4 q=a-2.5*b+2*c-.5*d;
        float4 r=.5*(d-a)+1.5*(b-c);
        curve=b+t*(v+t*(q+t*r));
        grad=(v+t*(2*q+3*t*r))*rate;
    }

    void BendSample(float station, out int i, out float t)
    {
        float coord = clamp((station-_BendRange.x)*_BendRange.y,0,BEND_SAMPLES-3);
        i = min((int)coord,BEND_SAMPLES-4);
        t = coord-i;
    }

    void BendSkin(inout float3 p, inout float3 n, float station, float3 mount)
    {
        float folded = mount.z > 0 ? _FeatherFold : 0;
        station = lerp(lerp(station,mount.x,mount.y),mount.z,folded);
        int i;
        float t;
        BendSample(station,i,t);
        float rate = _BendRange.y*(1-mount.y*(1-folded));
        float4 curve, grad;
        Span(_BendData[i],_BendData[i+1],_BendData[i+2],_BendData[i+3],t,rate,curve,grad);

        // Yaw the section, limiting the moment arm of distant attachments.
        float lateral = p.x-curve.y;
        float arm = lateral/_BendRange.w;
        float falloff = rsqrt(1+arm*arm);
        float u = lateral*falloff;
        float cosine = sqrt(max(.04,1-curve.w*curve.w));
        float du = falloff*falloff*falloff;
        float dxdx = 1+(cosine-1)*du;
        float dxdz = grad.x-curve.w*grad.w*u/cosine-(cosine-1)*du*grad.y;
        float dzdx = -curve.w*du;
        float dzdz = 1+grad.z-grad.w*u-dzdx*grad.y;
        p.x += curve.x+(cosine-1)*u;
        if (_BendRange.z < 1.5)
        {
            p.z += curve.z-curve.w*u;
            float det = dxdx*dzdz-dzdx*dxdz;
            n = normalize(float3(dzdz*n.x-dzdx*n.z,det*n.y,dxdx*n.z-dxdz*n.x));
            return;
        }

        // Pitch about the posed spine, not the world origin. Rotating the
        // yawed section keeps the underside perpendicular to a rising crest.
        float4 lift, slope;
        Span(_BendLift[i],_BendLift[i+1],_BendLift[i+2],_BendLift[i+3],t,rate,lift,slope);
        float h = p.y-lift.y;
        float inv = rsqrt(1+h*h/(_BendRange.w*_BendRange.w));
        float v = h*inv;
        float dv = inv*inv*inv;
        float sn = lift.z;
        float cs = sqrt(max(.04,1-sn*sn));
        float dcs = -sn*slope.z/cs;
        float w = -curve.w*u;
        float dw = -grad.w*u-dzdx*grad.y;
        p.y += lift.x+(cs-1)*v+sn*w;
        p.z += curve.z+cs*w-sn*v;

        // Inverse-transpose via cofactors of the full 3D deformation.
        float3 dx = float3(dxdx,sn*dzdx,cs*dzdx);
        float3 dy = float3(0,1+(cs-1)*dv,-sn*dv);
        float3 dz = float3(dxdz,
            slope.x+dcs*v-(cs-1)*dv*slope.y+slope.z*w+sn*dw,
            1+grad.z+dcs*w+cs*dw-slope.z*v+sn*dv*slope.y);
        n = normalize(cross(dy,dz)*n.x+cross(dz,dx)*n.y+cross(dx,dy)*n.z);
    }

    void TurnSection(inout float2 offset, inout float2 normal, float sine)
    {
        float s = clamp(sine,-1,1);
        float c = sqrt(1-s*s);
        offset = c*offset + s*float2(offset.y,-offset.x);
        normal = c*normal + s*float2(normal.y,-normal.x);
    }

    void BendBody(inout float3 p, inout float3 n, float station, float4 mount)
    {
        if (_BendRange.z < .5) return;
        float3 rigid = p, normal = n;
        if (mount.w > 0)
        {
            // Turn the entire part around one spinal section. Applying the
            // skin's distance falloff here would still shear a wide crown.
            int i;
            float t;
            BendSample(mount.x,i,t);
            float4 curve, unused;
            Span(_BendData[i],_BendData[i+1],_BendData[i+2],_BendData[i+3],t,0,curve,unused);
            rigid.xz -= float2(curve.y,mount.x);
            TurnSection(rigid.xz,normal.xz,curve.w);
            if (_BendRange.z > 1.5)
            {
                float4 lift;
                Span(_BendLift[i],_BendLift[i+1],_BendLift[i+2],_BendLift[i+3],t,0,lift,unused);
                rigid.y -= lift.y;
                TurnSection(rigid.yz,normal.yz,lift.z);
                rigid.y += lift.y+lift.x;
            }
            rigid.xz += float2(curve.y+curve.x,mount.x+curve.z);
        }
        else if (mount.z < 0)
        {
            // Let solved legs keep their skinned position. Return control
            // to the airborne bend as the feet leave the ground.
            float planted = _BendRange.z < 1.5 ? 1 : _BendLift[1].w;
            mount.w = -mount.z * planted;
            mount.y *= 1-planted;
        }
        if (mount.w < 1) BendSkin(p,n,station,mount.xyz);
        p = lerp(p,rigid,mount.w);
        n = normalize(lerp(n,normal,mount.w));
    }

    void DeformSkin(inout float3 p, inout float3 n, float station, float4 mount, float4 detail,
        float3 tangent,float4 path,float4 sweep,float element,float across)
    {
        if (_BendRange.z < .5 && _AspectCue.w < 1.5) return;
        // Unity skins with the actor's scale already applied. Pivot points,
        // spine samples and attached effects are all in the unscaled rig.
        float3 scale = max(_SkinScale.xyz, 1e-6);
        p /= scale;
        n *= scale;
        if(_AspectCue.w>3.5 && sweep.w!=0)
        {
            // Orbit axes follow the skinned frame of their host part.
            float3 normal=normalize(n);
            float3 axis=tangent/scale;
            axis=normalize(axis-normal*dot(normal,axis));
            float sn,cs;
            sincos(_AspectCue.z*sweep.w,sn,cs);
            float2 d=path.zw*(cs-1)+sweep.xy*sn;
            p+=normal*d.x+axis*d.y+cross(normal,axis)*(sn*sweep.z);
        }
        if(detail.x==68)
            p+=normalize(n)*detail.w*detail.y*CloudRoll(across,detail.z,_AspectCue.z);
        else AspectFlutter(p,detail,element,_AspectCue.w>2.5?path.x:0,across);
        BendBody(p,n,station,mount);
        p *= scale;
        n = normalize(n / scale);
    }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend [_Source] [_Destination]
            ZWrite [_WriteDepth]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Pigment.hlsl"
            #include "AspectSurface.hlsl"
            #include "AntlerSurface.hlsl"
            #include "BladeSurface.hlsl"

            struct Input
            {
                float4 vertex:POSITION;
                float3 normal:NORMAL;
                float4 color:COLOR;
                float4 param:TEXCOORD0;
                float4 bind:TEXCOORD1;
                float4 mount:TEXCOORD2;
                float3 patternPos:TEXCOORD3;
                float4 element:TEXCOORD4;
                float4 detail:TEXCOORD5;
                float4 path:TEXCOORD6;
                float4 sweep:TEXCOORD7;
                float4 tangent:TANGENT;
            };
            struct Interp
            {
                float4 clip:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float4 param:TEXCOORD2;
                float4 bind:TEXCOORD3;
                float3 patternPos:TEXCOORD4;
                float4 element:TEXCOORD5;
                float4 detail:TEXCOORD6;
                float2 path:TEXCOORD7;
                float4 color:COLOR;
            };
            Interp Vert(Input v)
            {
                Interp o;
                o.element=_AspectCue.w>.5?v.element:0;
                o.path=_AspectCue.w>2.5?v.path.xy:0;
                // Wind moves ordinary locks without replacing their hair shading.
                o.detail=_AspectCue.w>1.5 && v.detail.x!=18?v.detail:0;
                // The first dock band shares vertices with the trunk. Keep
                // its material from interpolating through unrelated IDs.
                if(o.detail.x==53)o.detail.w=-1;
                DeformSkin(v.vertex.xyz,v.normal,v.bind.w,v.mount,v.detail,v.tangent.xyz,v.path,v.sweep,o.element.x,v.param.x);
                o.world = TransformObjectToWorld(v.vertex.xyz);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.patternPos=v.patternPos;
                o.param = v.param;
                o.bind = v.bind;
                // Evaluate the coat along a bent tail after the wave
                // has consumed the physical bind station.
                if(v.param.z==1)o.bind.w=lerp(v.bind.z,v.bind.w,v.color.a);
                o.color = v.color;
                return o;
            }
            float3 Eye(float3 iris, float2 uv, float3 normal, float3 view)
            {
                float d = length(uv);
                float pupil = length((uv-float2(0,.121))*float2(1+.76*_Traits.z,1));
                float rank=_Vision.y;
                if(_Vision.x==1)
                    pupil = length((uv-float2(0,.06))*float2(2.2+2.6*rank,.96));
                // Let the Snowfall feather palette show through the gold
                // of a keen eye as the winter coat develops.
                if(_Vision.x==2) iris=lerp(iris,float3(1,.61,.065),(.53+.4*rank)*(1-_Pigments.w));
                if(_Structure.x>0 && _Vision.x==2)
                {
                    pupil=length(uv*float2(.953,1.613));
                    iris=lerp(float3(.34,.88,.81),float3(.974,.604,.17),uv.y+.43);
                }
                if(_Vision.x==3)
                {
                    // Reveal a little of the underlying iris when tinting a
                    // dark bead. Keep the center black and the reflections white.
                    float tint=saturate(abs(_TintEdit.y)*.87);
                    iris=lerp(iris,float3(.083,.062,.116),(.72+.23*rank)*(1-.68*tint));
                }
                if(_TintEdit.y!=0)iris=RotatePigment(iris,_TintEdit.y);
                float3 c = lerp(float3(.037,.047,.076),iris,.91*smoothstep(.67,.807,pupil)*(1-smoothstep(.769,.97,d)));
                if (_Vision.x==1 && _Reef.w>0)
                {
                    // A horizontal aperture sits in a striated brass iris.
                    float aperture=length(float2(uv.x*1.23,uv.y*(3.61+rank)-.07));
                    float ray=sin(77*atan2(uv.y,uv.x)+3*d);
                    float3 brass=lerp(iris,1.36*iris,saturate(.48+.19*ray-.41*uv.y));
                    float ring=smoothstep(.9,1.05,aperture)*(1-smoothstep(.76,.984,d));
                    c=lerp(c,lerp(float3(.052,.021,.047),brass,ring),_Reef.w);
                }
                if (_Vision.x==2 && _Feline>0)
                {
                    float r=length(uv*float2(1.41,.93));
                    float3 gold=lerp(iris*.46,iris*1.36,smoothstep(.12,.74,r));
                    float3 cat=lerp(float3(.041,.021,.017),gold,smoothstep(.343,.425,r)*(1-smoothstep(.79,1,r)));
                    c=lerp(c,cat,_Feline);
                }
                c *= .26+.77*saturate(.26-uv.y);
                c += float3(.109,.137,.19)*smoothstep(.07,.78,uv.y);
                if(_Vision.x==2 && _Pigments.w>0)
                {
                    float ring=smoothstep(.34,.48,d)*(1-smoothstep(.76,.94,d));
                    float grain=.91-.33*uv.y+.083*sin(46*atan2(uv.y,uv.x)+4*d);
                    c=lerp(c,iris*grain,ring*_Pigments.w);
                }
                if(_Vision.x==6)
                {
                    // Small satellite lenses need a wider visible iris.
                    // The entire row inherits the same fitted eye pigment.
                    float slit=length(uv*float2(3.8,1.1));
                    float ring=smoothstep(.47,.66,slit)*(1-smoothstep(.73,.96,d));
                    float fibres=.95+.11*sin(32*atan2(uv.y,uv.x)+4*d);
                    c=lerp(c*.56,iris*fibres,ring);
                }
                if (_Vision.x==4)
                {
                    float facet=HexEdge(uv*(3+rank*4));
                    c=lerp(iris*.53,float3(.027,.096,.229),smoothstep(.33,.456,facet))*(1-.55*d)+c*.42;
                }
                if (_Vision.x==5)
                {
                    float star=pow(abs(uv.x),.53)+pow(abs(uv.y),.53);
                    c+=iris*.74*(1-smoothstep(.55,1,d))+(1-smoothstep(.63,.81+.17*rank,star));
                }
                if(_Trim.y>0)
                {
                    // Leave the pupil and the limbal ring dark.
                    float aperture=lerp(pupil,length(uv*float2(1.41,.93))*1.66,_Vision.x==2?_Feline:0);
                    float ring=smoothstep(.4,.72,aperture)*(1-smoothstep(.73,1,d));
                    float fibre=sin(59*atan2(uv.y,uv.x)+2*d);
                    c+=iris*ring*(.75+.41*ring+.21*fibre)*_Trim.y;
                }
                float shine = pow(saturate(dot(normal,normalize(view+float3(-.52,.78,0)))),18);
                c += .136*shine;
                float2 highlight = uv-float2(-.264,.376);
                c = lerp(c,1,1-smoothstep(.106,.151,length(highlight)));
                c = lerp(c,float3(.905,1,1),1-smoothstep(.042,.067,length(uv-float2(.224,.14))));
                return c;
            }
            float3 WorldFinish(float3 color,float3 at)
            {
                float dist=length(_WorldSpaceCameraPos-at);
                float near=max(.34,2.8*_WildformMist.w);
                float haze=1-exp(-max(0,dist-near)*lerp(.031,.081,_WildformWeather.x));
                return lerp(color,_WildformMist.rgb,haze*.61);
            }

            half4 Frag(Interp i) : SV_Target
            {
                float3 n = normalize(i.normal);
                float3 v = GetWorldSpaceNormalizeViewDir(i.world);
                int kind = (int)round(i.param.z);
                float3 c = i.color.rgb;
                float glow = 0;
                if(kind==2)
                {
                    c=Eye(c,i.param.xy,n,v);
                    if(i.element.x>.001)c=AspectEye(c,i.param.xy,n,v,i.element,i.path);
                    if(i.path.x>0)
                    {
                        float aura=0;
                        c=Inlay(c,i.bind.xyz,n,v,i.element,i.path,aura,.44*smoothstep(.71,.93,length(i.param.xy)));
                    }
                    if(_SceneLighting>.5)
                    {
                        float3 eye=SRGBToLinear(saturate(c))*lerp(1,_WildformLight.rgb,.29);
                        return half4(WorldFinish(eye,i.world),1);
                    }
                    return half4(SRGBToLinear(saturate(c)),1);
                }
                if(i.detail.w<0)
                {
                    i.detail.x=53;
                    i.detail.y/=max(.001,-i.detail.w);
                }
                [branch] if((int)round(i.detail.x)==14)
                {
                    float3 horn=AntlerSurface(c,i.bind.xyz,n,v,i.element,i.param.xy,i.detail,i.path);
                    return half4(SRGBToLinear(saturate(horn)),1);
                }
                int mode=(int)round(i.detail.x);
                [branch] if(mode>=79)
                {
                    // Preserve the authored grain, vein and edge colors.
                    // Surface relief catches light independently of markings.
                    float t=i.detail.y,seed=i.detail.z+3*i.bind.z;
                    float beat=_AspectCue.z;
                    float edge=pow(1-saturate(abs(dot(n,v))),2);
                    float heat=saturate(1.84*(c.r-.56*c.b)-.42);
                    float shine=.08*edge;
                    float front=pow(saturate(.48+.52*cos(seed+6*t-1.77*beat)),5);
                    float3 lit=c*(.67+.38*saturate(dot(n,normalize(float3(-.4,.9,-.35)))+.19));
                    if(mode==80)
                    {
                        if(kind==17)lit+=c*(.42+.31*sin(beat*1.45+seed));
                        else lit+=.046*edge;
                        return half4(SRGBToLinear(saturate(lit)),1);
                    }
                    float family=i.element.x,path=round(i.path.x);
                    if(family==1)shine+=heat*(.13+.27*front);
                    if(family==2)shine+=.19*edge+.24*front;
                    if(family==3)shine+=.055*front;
                    if(family==4)shine+=pow(saturate(c.b),4)*front*.39;
                    if(family==5)shine+=.16*edge+.12*front;
                    if(family==6)shine+=.19*heat+.22*front;
                    if(path==2)shine+=heat*.51*front;
                    if(path==8)shine+=.82*pow(saturate(sin(beat*6.3+floor(seed))),18)*t;
                    if(path==9)lit=lerp(lit,lerp(float3(.49,.79,.86),float3(.57,.96,.79),front),.34*t*i.path.y);
                    if(path==10)lit+=float3(.48,.13,.88)*edge*t*i.path.y;
                    if(path==12)shine+=.43*pow(front,4);
                    lit+=shine*(.24+.76*c);
                    return half4(SRGBToLinear(saturate(lit)),1);
                }
                // Fluted Lightning horns and gill plates carry the hot seam
                // in their vertex pigment. Keep the dark enamel between seams.
                if((mode==63 && i.detail.z>14.5) || (mode==72 && _FinStyle.x==7 && round(i.path.x)==8))
                {
                    float heat=smoothstep(.47,.94,c.r);
                    float edge=1-saturate(abs(dot(n,v)));
                    float3 key=normalize(float3(-.35,.84,-.44));
                    float gleam=pow(saturate(dot(n,normalize(key+v))),32);
                    float3 lit=c*(.69+.45*saturate(dot(n,key))+.33*heat);
                    lit+=float3(1,.62,.32)*(.34*gleam+.18*edge*edge);
                    if(mode==63 && i.detail.z>15.5)
                        lit=c*(1.14+.16*sin(_AspectCue.z*11+i.detail.y*7));
                    return half4(SRGBToLinear(saturate(lit)),1);
                }
                [branch] if(mode>=64)
                {
                    // These surfaces have one owner per triangle. Recover both
                    // IDs after perspective interpolation, before any lighting.
                    // Shared skin below still needs its coverage-weighted IDs.
                    i.element.x=round(i.element.x);
                    i.path.x=round(i.path.x);
                    [branch] if(mode==78)return TideSurface(c,n,v,i.param,i.detail,i.element.xy,i.path);
                    [branch] if(mode<69)return ShellSurface(c,n,v,i.bind.xyz,i.param,i.detail,i.element.xy,i.path);
                    if(mode>=75)EarLight(c,n,v,i.param.xy,i.detail,i.element.xy,i.path);
                    else if(mode>=72)FinLight(c,n,v,i.param.xy,i.detail,i.element.xy,i.path);
                    return BackSurface(c,n,v,i.bind.xyz,i.param.xy,i.detail,i.element.xy,i.path);
                }
                [branch] if(mode==63)
                {
                    [branch] if(i.detail.z>9.5 && i.detail.z<14.5)
                        return BladeSurface(c,n,v,i.param.xy,i.detail,i.element,i.path);

                    // The grooves follow the actual winding and growth
                    // coordinates of each tooth, vane, comb or horn.
                    float4 groove=float4(14,i.detail.y,0,0);
                    float3 glaze=AntlerSurface(c,i.bind.xyz,n,v,i.element,i.param.xy,groove,i.path);
                    float edge=1-saturate(abs(dot(n,v)));
                    float keyLight=saturate(dot(n,normalize(float3(-.32,.83,-.47))));
                    float3 color=lerp(glaze,c*(.68+.43*keyLight),.32+.14*edge);
                    if(_WriteDepth<.5 && abs(i.path.x-9)<.5)
                    {
                        float phase=9*i.detail.y+2.1*i.param.x+4*i.detail.z-1.72*_AspectCue.z;
                        float stream=.5+.5*sin(phase+.89*sin(phase*1.2+i.param.y));
                        float film=smoothstep(.19,.89,i.detail.y)*i.path.y;
                        float3 silk=lerp(float3(.73,.59,.94),float3(.52,.91,.92),stream);
                        float alpha=1-film*(.78-.29*edge-.15*stream);
                        color=lerp(color,silk,film*.68);
                        return half4(SRGBToLinear(saturate(color))*(alpha+.086*film*edge),alpha);
                    }
                    return half4(SRGBToLinear(saturate(color)),1);
                }
                if(mode==62)
                {
                    // Tiny, diffuse motes. Extinguish before cycling back to
                    // the surface and keep the premultiplied light additive.
                    float cycle=frac(.31*_AspectCue.z+i.detail.z);
                    float pulse=sin(3.141593*cycle);
                    float face=saturate(dot(n,v));
                    float intensity=pulse*pulse*face*face;
                    return half4(SRGBToLinear(lerp(c,1,.42))*intensity,0);
                }
                bool mane=mode>=40 && mode<=46;
                bool wing=mode>=47 && mode<=52;
                bool tail=mode>=53 && mode<=61;
                if(i.detail.x>.5 && !mane && !wing && !tail)
                {
                    float4 surface=DesignSurface(c,i.bind.xyz,n,v,i.element,i.param,i.detail);
                    if(i.path.x>0 && i.detail.x<14)
                    {
                        float aura=0;
                        surface.rgb=Inlay(surface.rgb,i.bind.xyz,n,v,i.element,i.path,aura,.81);
                    }
                    half3 color=SRGBToLinear(saturate(surface.rgb))*surface.a;
                    // A glow adds light with no extinction. Glass retains
                    // its true coverage and occludes the background by it.
                    bool additive=mode==10 || mode==17 || mode==29 || mode==30 || mode==31 || mode==35 || mode==38 || mode==39;
                    return half4(color,additive?0:surface.a);
                }
                float3 natural=c;
                // Channel zero leaves the topology and the lighting model
                // of a natural coat intact, including a tail's stock.
                float skinField=mode==0 && i.element.w>.001 &&
                    abs(i.element.z-_AffinityEdit.w*i.element.w)<.01 ? saturate(i.detail.w) : 0;
                if ((!tail || (mode==53 && i.detail.y<.27)) && !wing && (!mane || i.detail.x<40.5) && ((kind!=7 && kind<16) || kind==19 || kind==21))
                {
                    float4 parameters=i.param;
                    if(kind==21)parameters.w=0;
                    int region=kind==21?1:kind==19?13:kind==15?5:kind;
                    float coverage=abs(i.element.z-_AffinityEdit.w*i.element.w)<.01?i.element.w:0;
                    c=Pattern(c,i.bind,i.patternPos,parameters,region,n,i.world,coverage,skinField,glow);
                    if(tail)c=lerp(c,natural,smoothstep(.035,.27,i.detail.y));
                }
                if(!tail && kind==1 && _WhalePanels.w>0 && i.element.w>.001)
                    c=WhaleMarking(c,i.bind,i.param,i.element,glow);
                if(kind==16)
                {
                    float fire=sin(_Time.y*8-9*i.param.w+3*i.param.x);
                    c=lerp(c,float3(1,.8,.26),(.065+.062*fire)*saturate(1-i.param.w));
                    glow=1.24+.25*fire+.57*_Pulse;
                }
                if(kind==17)
                {
                    float shimmer=.5+.5*sin(_Time.y*2.4+4*i.param.w+3*i.param.y);
                    glow=.44+.53*shimmer+_Pulse;
                    c+=float3(.052,.136,.205)*shimmer;
                }
                if(kind==18)glow=.089;
                if(kind==20)
                {
                    // Soft underfur catches more skylight than the topcoat.
                    float angle=18*i.param.x+3*i.param.y+2*i.param.w;
                    float wave=sin(angle)+.65*sin(2.6*angle);
                    float down=saturate(1.54*(c.b-_BasePigment.b)+.32*i.param.w);
                    if(_TintEdit.x!=0)c=RotatePigment(c,_TintEdit.x);
                    float grey=dot(c,float3(.299,.587,.114));
                    c=saturate(lerp(grey.xxx,c,1+_SurfaceEdit.z));
                    c=lerp(c,_SurfaceEdit.w>0?1:0,.86*abs(_SurfaceEdit.w));
                    float3 tips=lerp(float3(.391,.426,.514),float3(.952,.925,.931),down);
                    c=lerp(c,tips,_Trim.z*(.21+.766*down));
                    c*=1+.043*wave;
                }
                if(kind==19)
                {
                    float h=i.param.w;
                    float silver=saturate(_Silver*(.796+.584*h));
                    float warmth=dot(natural,float3(.299,.587,.114));
                    float sheen=saturate(.083+.682*warmth+.348*h);
                    float3 silverHair=lerp(float3(.188,.237,.354),float3(.996,.986,1),sheen);
                    c=lerp(c,silverHair,silver);
                    float flute=22*i.param.x+5*i.param.y+1.37*sin(7.1*h+4*i.param.x);
                    c*=1+.072*sin(flute)+.046*cos(flute*2.719+.71*h);
                }
                if(kind==15)
                {
                    float facingLight=abs(dot(n,v));
                    float3 tint=lerp(float3(.15,.4,.99),float3(.08,.98,.78),facingLight);
                    c=lerp(c,tint,.59*smoothstep(.32,.91,abs(i.param.x))*smoothstep(.1,.6,i.param.w));
                }
                [branch] if(tail)
                    c=TailSurface(c,n,v,i.element,i.param,i.detail,i.path,glow);
                else if(wing)
                {
                    float4 surface=WingSurface(c,n,v,i.element,i.param,i.detail,i.path,glow);
                    if(mode==50 || mode==52)
                    {
                        half3 film=SRGBToLinear(saturate(surface.rgb))*surface.a*(1+.51*glow);
                        return half4(film,surface.a);
                    }
                    c=surface.rgb;
                }
                else if(mane)
                {
                    float4 hair=ManeSurface(c,n,v,i.element,i.param,i.detail,i.path,glow);
                    if(mode==41 || mode==42 || mode==45)
                    {
                        half3 film=SRGBToLinear(saturate(hair.rgb))*hair.a*(1+.44*glow);
                        return half4(film,mode==42?0:hair.a);
                    }
                    c=hair.rgb;
                }
                else if(skinField>0)
                {
                    // The moving light and the sculpted crest share a single
                    // coordinate, including on the inside of a bending knee.
                    float t=_AspectCue.z, crest=i.detail.y, phase=i.detail.z;
                    float family=round(i.element.x), path=round(i.path.x);
                    float branch=i.path.y;
                    float rim=pow(1-saturate(abs(dot(n,v))),2.1);
                    float wave=.5+.5*cos(phase-1.86*t);
                    float warm=.18+.24*wave;
                    if(family==1)warm=.33+.43*pow(.5+.5*cos(phase*1.71-4.1*t+wave),2);
                    if(family==2)warm=.08+.28*rim+.38*pow(wave,8);
                    if(family==3)warm=.09+.081*cos(phase*.61-t*.93);
                    if(family==4)warm=.14+.62*pow(wave,4);
                    if(family==5)warm=.09+.21*rim+.14*wave;
                    if(family==6)warm=.29+.31*wave;
                    float3 tone=c;
                    if(path==1)warm+=.45*pow(saturate(.55+.45*sin(phase-4*t)),3);
                    if(path==2)warm+=.42*pow(.5+.5*sin(phase*.7-t),3);
                    if(path==3)tone+=rim*float3(.07,.14,.2);
                    if(path==4)warm+=.35*pow(.5+.5*cos(phase*3+t*2),6);
                    if(path==5)
                    {
                        tone+=float3(.18,.066,.03)*wave;
                        if(_Hide.y>0 && kind==1)
                        {
                            float pulse=10*phase;
                            float pores=pow(.5+.5*cos(pulse),5);
                            float lane=smoothstep(.29,.79,crest);
                            float aa=1-smoothstep(1.8,4.9,fwidth(pulse));
                            float glowLine=lane*lerp(.16,pores,aa)*branch*skinField;
                            c=lerp(c,float3(.31,1,.97),saturate(1.35*glowLine));
                            tone=lerp(tone,float3(.48,1,.98),saturate(1.5*glowLine));
                            glow+=glowLine*(.47+.23*wave);
                        }
                    }
                    if(path==6)tone*=.84+.16*wave;
                    if(path==7)tone+=float3(.09,.16,.19)*pow(.5+.5*cos(phase+2.1*t),2);
                    if(path==8)warm+=1.34*pow(saturate(sin(phase-7.4*t)),14);
                    if(path==9)tone=lerp(tone,lerp(float3(.94,.61,.97),float3(.38,1,.92),wave),.46+.22*rim);
                    if(path==10)tone+=float3(.45,.08,.78)*(.24*wave+.39*rim);
                    if(path==11)tone+=float3(.17,.078,.022)*wave;
                    if(path==12)warm+=1.31*pow(.5+.5*cos(phase-4.1*t),10);
                    c=lerp(c,tone,skinField*branch*saturate(.27+.78*crest));
                    glow+=warm*skinField*crest;
                }
                else if(i.path.x>0 && i.element.w>.001 &&
                    abs(i.element.z-_AffinityEdit.w*i.element.w)>=.01 &&
                    (_Vision.z==0 || abs(i.element.z-_Vision.z*i.element.w)>=.01))
                {
                    bool hair=kind==13 || kind==19;
                    if(hair)c=EnchantedHair(c,i.param,i.path,glow);
                    c=Inlay(c,i.bind.xyz,n,v,i.element,i.path,glow,hair?(kind==19?.24:.46):.89);
                }
                float alpha=1, diffuse=0;
                [branch] if(tail && _WriteDepth<.5 && abs(i.path.x-9)<.5)
                {
                    float4 veil=TailAurora(c,n,v,i.param,i.detail,i.path.y);
                    diffuse=i.path.y*(mode==53?smoothstep(.17,.42,i.detail.y):1);
                    alpha=veil.a;
                    c=veil.rgb;
                    glow*=1-diffuse;
                }
                float3 l = _SceneLighting>.5 ? GetMainLight().direction : normalize(float3(-.263,.817,-.503));
                float key = saturate(.43+.54*dot(n,l));
                float shadow = 1;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    shadow = lerp(_SceneLighting>.5 ? .32 : .784,1,MainLightRealtimeShadow(TransformWorldToShadowCoord(i.world)));
                #endif
                float fresnel = pow(1-saturate(dot(v,n)),2.67);
                float facing = saturate(n.y*.5+.5);
                float ao = lerp(.71,1,smoothstep(.007,.57,i.world.y));
                float3 bounce = float3(.101,.115,.102)*(1-facing);
                float3 shade = lerp(float3(.491,.487,.572),float3(1.065,1.003,.937),smoothstep(.025,1.05,key));
                float spec = saturate(dot(n,normalize(l+v)));
                float gloss = kind==3 || kind==6 ? .26 : kind==4 ? .54 : .065;
                gloss += .066*_Hide.y+.19*_Coat.z;
                if (kind==1 || kind==0 || kind==10 || kind==12)
                    gloss = saturate(gloss*(1+_SurfaceEdit.y)+.38*max(0,_SurfaceEdit.y));
                if (kind==7) gloss = .019;
                if (kind==13 || kind==19) gloss=.132;
                if (kind==20) gloss=.08;
                if(mode==44)gloss=.31;
                if(tail && abs(i.element.x-2)<.5)gloss=lerp(.17,.39,i.element.y);
                if((mane || wing || tail) && abs(i.path.x-10)<.5)gloss=.038;
                if (_SceneLighting>.5)
                {
                    // Shade in linear light. Local bind height keeps a
                    // climbing, diving or very small body off the studio
                    // floor. Soft warm bounce and cool skylight describe
                    // the underside even on a perfectly pale animal.
                    float3 pigment=SRGBToLinear(saturate(c));
                    float ndl=dot(n,l);
                    float lit=smoothstep(-.46,1,ndl);
                    float night=_WildformLight.a;
                    float bath=_WildformWeather.x;
                    float occlusion=lerp(.61,1,smoothstep(-.04,.64,i.bind.y));
                    float3 keyTint=lerp(_WildformLight.rgb,float3(.48,.61,1),night*.33);
                    float3 ground=lerp(float3(.19,.141,.127),float3(.046,.143,.195),bath);
                    float3 sky=lerp(float3(.278,.376,.501),float3(.16,.44,.52),bath);
                    float3 ambient=lerp(ground,sky,facing)*(1-.39*night);
                    ambient+=float3(.042,.047,.051)*(1-abs(dot(n,v)));
                    float3 lamp=keyTint*float3(.72,.605,.443)*lit*shadow;
                    float3 radiance=pigment*(ambient+lamp)*occlusion;
                    // Thin ears and membranes tint the transmitted light.
                    float transmit=kind==14 ? .26 : .041;
                    radiance+=float3(1,.44,.27)*pigment*transmit*saturate(-ndl)*shadow;
                    float side=saturate(dot(n,normalize(float3(-l.x,.42,-l.z))));
                    float3 edgeTint=lerp(float3(1,.81,.47),float3(.34,.73,1),max(bath,night));
                    radiance+=fresnel*(edgeTint*(.085+.46*side)*facing+sky*.15);
                    radiance+=keyTint*(gloss+.038*bath)*pow(spec,kind==4 ? 14 : 33)*shadow;
                    // Compress broad highlights while reserving headroom
                    // for emissive markings and a brief hit pulse.
                    float3 hot=max(0,radiance-.72);
                    radiance=min(radiance,.72)+.37*hot/(.37+hot);
                    radiance+=pigment*glow*.81+SRGBToLinear(_Glow.rgb)*_Pulse*(fresnel+.51);
                    radiance=lerp(radiance,pigment,diffuse);
                    return half4(WorldFinish(radiance,i.world)*alpha,alpha);
                }
                float fill=saturate(dot(n,normalize(float3(.87,.341,-.423))));
                float3 finalColor = (c*shade+bounce*sqrt(max(0,c)))*ao*shadow;
                finalColor+=float3(.069,.083,.081)*c*fill*ao;
                if(kind==14) finalColor+=c*float3(.147,.074,.057)*saturate(dot(-n,l));
                finalColor += gloss*pow(spec,kind==4 ? 14 : 29)*shadow;
                float edge = saturate(dot(n,normalize(float3(.58,.63,.49))));
                finalColor += float3(1,.826,.569)*pow(edge,7)*.272*shadow;
                finalColor += lerp(float3(.092,.123,.159),float3(.27,.235,.17),facing)*fresnel;
                finalColor += c*glow*.465+_Glow.rgb*_Pulse*(fresnel+.39);
                finalColor=lerp(finalColor,c,diffuse);
                return half4(SRGBToLinear(saturate(finalColor))*alpha,alpha);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex CastShadow
            #pragma fragment ShadowPassFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            Varyings CastShadow(Attributes v, float4 bind : TEXCOORD1, float4 mount : TEXCOORD2,
                float4 element : TEXCOORD4, float4 detail : TEXCOORD5,
                float4 tangent : TANGENT, float4 path : TEXCOORD6, float4 sweep : TEXCOORD7)
            {
                DeformSkin(v.positionOS.xyz,v.normalOS,bind.w,mount,detail,tangent.xyz,path,sweep,element.x,v.texcoord.x);
                return ShadowPassVertex(v);
            }
            ENDHLSL
        }
    }
}
