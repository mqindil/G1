Shader "GrowingStreet/Wayfinding"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos : SV_POSITION; half4 tint : COLOR; };
            Varyings vert(float4 pos : POSITION, half4 tint : COLOR)
            {
                Varyings output;
                output.pos=TransformObjectToHClip(pos.xyz);
                output.tint=tint;
                return output;
            }
            half4 frag(Varyings input) : SV_Target { return input.tint; }
            ENDHLSL
        }
    }
}
