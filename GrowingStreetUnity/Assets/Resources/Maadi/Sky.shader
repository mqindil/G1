Shader "GrowingStreet/CairoSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox" }
        ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct SkyVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };
            SkyVaryings Vert(float4 pos : POSITION)
            {
                SkyVaryings o;
                o.positionCS=TransformObjectToHClip(pos.xyz);
                o.direction=pos.xyz;
                return o;
            }
            half4 Frag(SkyVaryings i) : SV_Target
            {
                float3 ray=normalize(i.direction);
                float t=saturate(ray.y*1.55);
                float sun=saturate(dot(ray,normalize(float3(.413,.695,-.588))));
                half3 c=lerp(half3(.91,.933,.91),half3(.30,.65,.89),sqrt(t));
                c+=half3(.28,.21,.14)*pow(sun,9.0)+half3(.6,.42,.28)*pow(sun,310.0);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    c=SRGBToLinear(c);
                #endif
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
