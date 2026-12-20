Shader "Wildform/Woodland"
{
    Properties { _MainTex("Glade",2D)="white"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Opaque" }
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _View;
            struct Interp { float4 position:SV_POSITION; float2 uv:TEXCOORD0; };
            Interp Vert(float4 p:POSITION)
            {
                Interp o;
                o.uv = p.xy*.5+.5;
                o.position = float4(p.x,p.y*_ProjectionParams.x,UNITY_RAW_FAR_CLIP_VALUE,1);
                return o;
            }
            half4 Frag(Interp i):SV_TARGET
            {
                float ratio = (_ScreenParams.x/_ScreenParams.y)/(16./9.);
                float2 uv = i.uv-.5;
                float2 p = uv*float2(min(ratio,1),min(1/ratio,1))*.939+.5+_View.xy;
                float3 c = SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,p,_View.z).rgb;
                float vignette = smoothstep(.17,.77,length(uv*float2(1,1.19)));
                c = lerp(c,c*float3(.44,.57,.69),vignette);
                c *= 1-.77*(1-smoothstep(-.53,-.212,uv.y));
                c *= 1-_View.w*.699*(1-smoothstep(-.38,.12,uv.x));
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
