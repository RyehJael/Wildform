Shader "Wildform/Pedestal"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            float4 _Contact;
            // Two footprints per pair. Continuous spines still use the first twelve stations.
            float4 _Tracks[24];
            float _ContinuousShadow;
            float _Supports;
            float4 _Bloom;
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float4 param:TEXCOORD0; };
            struct Interp {
                float4 clip:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float3 pos:TEXCOORD2;
                float kind:TEXCOORD3;
                float4 color:COLOR;
            };
            Interp Vert(Input v)
            {
                Interp o;
                o.world = TransformObjectToWorld(v.vertex.xyz);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.pos = v.vertex.xyz;
                o.kind = v.param.z;
                o.color = v.color;
                return o;
            }

            float Rand(float2 p)
            {
                float3 v = frac(float3(p.xyx)*float3(.1031,.1030,.0973));
                v += dot(v,v.yzx+33.33);
                return frac((v.x+v.y)*v.z);
            }
            float Noise(float2 p)
            {
                float2 f = frac(p);
                f = f*f*(3-2*f);
                float2 q = floor(p);
                return lerp(lerp(Rand(q),Rand(q+float2(1,0)),f.x),
                            lerp(Rand(q+float2(0,1)),Rand(q+1),f.x),f.y);
            }
            float Inlay(float x,float s) { return 1-smoothstep(s,s+max(.0002,fwidth(x)),abs(x)); }
            half4 Frag(Interp i):SV_TARGET
            {
                float3 n = normalize(i.normal);
                float3 c = i.color.rgb;
                float2 p = i.pos.xz;
                float radius = length(p);
                float a = atan2(p.y,p.x);
                float kind = round(i.kind);
                float light = saturate(.48+dot(n,normalize(float3(-.4,.83,-.24)))*.43);
                float shade = GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
                float3 gold = float3(.973,.828,.47);
                if(kind == 8)
                {
                    float m = .56*Noise(11*p)+.31*Noise(33*p)+.13*Noise(104*p);
                    c += (m-.5)*float3(.21,.172,.121);
                    c *= 1-.17*smoothstep(.58,.986,radius);
                    if(i.pos.y > -.012)
                    {
                        float band = smoothstep(.785,.795,radius)-smoothstep(.903,.911,radius);
                        c = lerp(c,float3(.216,.399,.32),band*.51);
                        float filigree = max(Inlay(radius-.795,.0026),Inlay(radius-.909,.004));
                        filigree = max(filigree,Inlay(radius-.773,.0009));
                        filigree = max(filigree,Inlay(radius-.933,.0013));
                        float t = abs(frac(a*12/PI+.5)-.5);
                        float diamonds = Inlay(abs(radius-.851)+.353*t-.036,.0029);
                        float chevron = Inlay(abs(radius-.851)-.022*sin(6.283*t),.00194)*step(.125,t);
                        filigree = max(filigree,max(diamonds,chevron));
                        float cracks = Inlay(frac(a*6/PI+.5+.14*m)-.5,.005)*smoothstep(.691,1,radius);
                        c *= 1-cracks*.46;
                        c = lerp(c,gold,filigree*.92);
                        float ring = Inlay(radius-_Bloom.x,.013)*_Bloom.y;
                        c += float3(.63,.57,.27)*ring;
                    }
                }
                if(kind == 4) c += .23*saturate(n.y);
                float2 ground = i.world.xz-float2(0,_Contact.z);
                float2 q = ground/max(float2(.1,.1),_Contact.xy);
                float occlusion = exp(-dot(q,q)*1.86)*.78;
                float deep = exp(-dot(q,q)*4.56)*.684;
                if (_Supports>0)
                {
                    float closest = 0;
                    if (_ContinuousShadow>0)
                    {
                        // Uniform stations along the moving spine let a long
                        // serpent cast a continuous, tapering contact shadow.
                        float along = saturate((i.world.z-_Tracks[0].y)/max(.001,_Tracks[11].y-_Tracks[0].y))*11;
                        int k = min((int)along,10);
                        float4 contact = lerp(_Tracks[k],_Tracks[k+1],along-k);
                        float2 delta = i.world.xz-contact.xy;
                        float weight = saturate(1-dot(delta,delta)*contact.z*.56);
                        closest=contact.w*weight*weight;
                    }
                    else
                    {
                        [unroll] for(int j=0;j<24;j++)
                        {
                            float4 contact = _Tracks[j];
                            float2 delta = i.world.xz-contact.xy;
                            float weight = saturate(1-dot(delta,delta)*contact.z*.56);
                            closest=max(closest,contact.w*weight*weight);
                        }
                    }
                    deep = lerp(deep,closest,_Supports);
                    occlusion *= 1-.28*_Supports;
                }
                float occl = saturate(occlusion+deep)*(1-saturate(_Contact.w*1.5)*.69);
                float dapple = smoothstep(.21,.77,Noise(p*6.5+.27*Noise(p*13.4)+.018*_Time.y));
                c *= lerp(float3(.45,.56,.63),float3(1.12,1.05,.87),light);
                c *= lerp(float3(.71,.84,.88),float3(1.08,1.11,1),dapple);
                c *= lerp(float3(1,1,1),float3(.29,.368,.427),occl);
                c *= .677+.323*shade;
                return half4(SRGBToLinear(saturate(c)),1);
            }
            ENDHLSL
        }
    }
}
