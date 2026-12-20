Shader "Wildform/Glint"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR; };
            V Vert(float4 vertex:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                V o;
                o.clip = TransformObjectToHClip(vertex.xyz);
                o.uv = uv;
                o.tint = color;
                return o;
            }
            half4 Frag(V i):SV_TARGET
            {
                float2 u = abs(i.uv);
                float falloff = saturate(1-length(u));
                float star = 1-smoothstep(.61,.84,sqrt(u.x)+sqrt(u.y));
                return half4(i.tint.rgb,saturate(star+.47*pow(falloff,2))*i.tint.a);
            }
            ENDHLSL
        }
    }
}
