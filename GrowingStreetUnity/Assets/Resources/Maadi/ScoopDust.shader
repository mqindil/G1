Shader "GrowingStreet/ScoopDust"
{
    Properties { _Opacity ("Opacity", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(float4 pos : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(pos.xyz);
                o.uv=uv*2-1;
                return o;
            }
            half puff(float2 p) { return 1-smoothstep(.015,.31,dot(p,p)); }
            half4 frag(Varyings i) : SV_Target
            {
                float2 p=i.uv;
                half a=puff(p-float2(-.42,-.18))+.87*puff(p-float2(.02,.31))
                    +.86*puff(p-float2(.42,-.06))+.74*puff(p-float2(.06,-.29));
                return half4(.99,.745,.445,saturate(a)*_Opacity);
            }
            ENDHLSL
        }
    }
}
