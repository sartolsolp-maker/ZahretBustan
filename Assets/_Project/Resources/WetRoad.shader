Shader "Zahret/WetRoad"
{
    Properties { _BaseMap("Asphalt", 2D) = "gray" {} _Color("Tint", Color) = (0.35,0.35,0.38,1) _Tiling("Tiling", Vector) = (4,40,0,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_ZahretReflection); SAMPLER(sampler_ZahretReflection);
            float _ZahretReflectionOn;
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float4 _Tiling;
            CBUFFER_END
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float4 screen : TEXCOORD2; };
            V vert(A i)
            {
                V o;
                o.world = TransformObjectToWorld(i.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.screen = ComputeScreenPos(o.pos);
                o.uv = i.uv * _Tiling.xy;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _Color.rgb;
                half3 light = GetMainLight().color * saturate(GetMainLight().direction.y) + SampleSH(half3(0,1,0));
                // بقع الماء: ضجيج بطيء يحدد أين تتجمع البرك
                float n = sin(i.world.x * 0.31) * sin(i.world.z * 0.23) + 0.5 * sin(i.world.x * 0.83 + i.world.z * 0.57);
                float puddle = smoothstep(0.0, 0.6, n);
                float3 view = normalize(GetWorldSpaceViewDir(i.world));
                float fresnel = 0.15 + 0.85 * pow(1.0 - saturate(view.y), 3.0);
                float2 uv = i.screen.xy / i.screen.w + (albedo.rg - 0.1) * 0.02 * (1.0 - puddle);
                half3 mirror = SAMPLE_TEXTURE2D(_ZahretReflection, sampler_ZahretReflection, uv).rgb;
                half3 wet = albedo * light * lerp(1.0, 0.45, puddle);
                return half4(lerp(wet, mirror, saturate(fresnel * (0.25 + puddle)) * _ZahretReflectionOn), 1);
            }
            ENDHLSL
        }
    }
}
