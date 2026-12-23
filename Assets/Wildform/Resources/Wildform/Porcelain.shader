Shader "Wildform/Porcelain"
{
    Properties
    {
        [HideInInspector] _SkinScale ("Skinned model scale", Vector) = (1,1,1,0)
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
        float4 _PatternEdit, _SurfaceEdit, _TintEdit;
        float4 _AffinityEdit, _FrostingEdit, _WarningEdit, _StarEdit, _SeamEdit, _VeinEdit, _RippleEdit;
        float4 _Vision, _Coat, _Marks, _Structure, _Evolution, _Climates, _Dusk, _Wild, _Enchantment;
        float4 _AspectCue, _AspectChange, _BasePigment;
        float _Pulse, _WriteDepth, _Source, _Destination;
        float4 _BendRange, _SkinScale;
        float _FeatherFold, _Feline;
        float4 _Reef;
        float4 _Whale, _WhalePanels;
        float4 _BendData[BEND_SAMPLES];
        float4 _BendLift[BEND_SAMPLES];
    CBUFFER_END

    void AspectFlutter(inout float3 p,float4 detail)
    {
        if(_AspectCue.w<1.5 || detail.w<=0 || detail.x<.5)return;
        float phase=detail.z;
        float age=_AspectCue.z;
        float u=detail.y;
        float wave=phase+u*6.1;
        float speed=age*2.5;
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
        if(detail.x==1 || detail.x==10)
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

    void DeformSkin(inout float3 p, inout float3 n, float station, float4 mount, float4 detail)
    {
        if (_BendRange.z < .5 && _AspectCue.w < 1.5) return;
        // Unity skins with the actor's scale already applied. Pivot points,
        // spine samples and attached effects are all in the unscaled rig.
        float3 scale = max(_SkinScale.xyz, 1e-6);
        p /= scale;
        n *= scale;
        AspectFlutter(p,detail);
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
                float4 color:COLOR;
            };
            Interp Vert(Input v)
            {
                Interp o;
                o.element=_AspectCue.w>.5?v.element:0;
                o.detail=_AspectCue.w>1.5?v.detail:0;
                DeformSkin(v.vertex.xyz,v.normal,v.bind.w,v.mount,v.detail);
                o.world = TransformObjectToWorld(v.vertex.xyz);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.patternPos=v.patternPos;
                o.param = v.param;
                o.bind = v.bind;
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
                if(_Vision.x==2) iris=lerp(iris,float3(1,.61,.065),.53+.4*rank);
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
                if(_Vision.x==6) iris=lerp(iris,float3(1,.336,.194),.65);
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
                float shine = pow(saturate(dot(normal,normalize(view+float3(-.52,.78,0)))),18);
                c += .136*shine;
                float2 highlight = uv-float2(-.264,.376);
                c = lerp(c,1,1-smoothstep(.106,.151,length(highlight)));
                c = lerp(c,float3(.905,1,1),1-smoothstep(.042,.067,length(uv-float2(.224,.14))));
                return c;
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
                    if(i.element.x>.001)c=AspectEye(c,i.param.xy,n,v,i.element);
                    return half4(SRGBToLinear(saturate(c)),1);
                }
                if(i.detail.x>.5)
                {
                    float4 surface=DesignSurface(c,i.bind.xyz,n,v,i.element,i.param,i.detail);
                    half3 color=SRGBToLinear(saturate(surface.rgb))*surface.a;
                    // A flame adds light with no extinction. Glass retains
                    // its true coverage and occludes the background by it.
                    return half4(color,round(i.detail.x)==10?0:surface.a);
                }
                if (kind!=7 && kind<16) c = Pattern(c,i.bind,i.patternPos,i.param,kind==15?5:kind,n,i.world,glow);
                if(kind==1 && _WhalePanels.w>0 && i.element.w>.001)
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
                if(kind==15)
                {
                    float facingLight=abs(dot(n,v));
                    float3 tint=lerp(float3(.15,.4,.99),float3(.08,.98,.78),facingLight);
                    c=lerp(c,tint,.59*smoothstep(.32,.91,abs(i.param.x))*smoothstep(.1,.6,i.param.w));
                }
                float3 l = normalize(float3(-.263,.817,-.503));
                float key = saturate(.43+.54*dot(n,l));
                float shadow = 1;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    shadow = lerp(.784,1,MainLightRealtimeShadow(TransformWorldToShadowCoord(i.world)));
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
                if (kind==13) gloss=.132;
                float fill=saturate(dot(n,normalize(float3(.87,.341,-.423))));
                float3 finalColor = (c*shade+bounce*sqrt(max(0,c)))*ao*shadow;
                finalColor+=float3(.069,.083,.081)*c*fill*ao;
                if(kind==14) finalColor+=c*float3(.147,.074,.057)*saturate(dot(-n,l));
                finalColor += gloss*pow(spec,kind==4 ? 14 : 29)*shadow;
                float edge = saturate(dot(n,normalize(float3(.58,.63,.49))));
                finalColor += float3(1,.826,.569)*pow(edge,7)*.272*shadow;
                finalColor += lerp(float3(.092,.123,.159),float3(.27,.235,.17),facing)*fresnel;
                finalColor += c*glow*.465+_Glow.rgb*_Pulse*(fresnel+.39);
                return half4(SRGBToLinear(saturate(finalColor)),1);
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
            Varyings CastShadow(Attributes v, float4 bind : TEXCOORD1, float4 mount : TEXCOORD2, float4 detail : TEXCOORD5)
            {
                DeformSkin(v.positionOS.xyz,v.normalOS,bind.w,mount,detail);
                return ShadowPassVertex(v);
            }
            ENDHLSL
        }
    }
}
