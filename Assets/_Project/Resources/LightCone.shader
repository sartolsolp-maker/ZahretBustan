Shader "Zahret/LightCone"
{
    Properties { _Color("Color", Color) = (1,0.85,0.55,0.25) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            CBUFFER_END
            float _ZahretNight;
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 world : TEXCOORD1; float2 uv : TEXCOORD2; };
            V vert(A i)
            {
                V o;
                o.world = TransformObjectToWorld(i.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.n = TransformObjectToWorldNormal(i.n);
                o.uv = i.uv;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float edge = abs(dot(normalize(i.n), normalize(GetWorldSpaceViewDir(i.world))));
                float a = _Color.a * (1.0 - i.uv.y) * edge * edge * _ZahretNight;
                return half4(_Color.rgb, a);
            }
            ENDHLSL
        }
    }
}
