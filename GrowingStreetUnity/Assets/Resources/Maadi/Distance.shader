Shader "GrowingStreet/Distance"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct SkyBlock
            {
                float4 clip : SV_POSITION;
                half3 tint : COLOR;
            };
            SkyBlock Vert(float3 p : POSITION, half4 color : COLOR)
            {
                SkyBlock o;
                float3 world = TransformObjectToWorld(p);
                o.clip = TransformWorldToHClip(world);
                float distanceToEye = length(GetWorldSpaceViewDir(world));
                half haze = smoothstep(9,87,distanceToEye);
                half3 paint = lerp(color.rgb,half3(.85,.902,.91),.12h+.88h*haze);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    paint = SRGBToLinear(paint);
                #endif
                o.tint = paint;
                return o;
            }
            half4 Frag(SkyBlock i) : SV_Target { return half4(i.tint,1); }
            ENDHLSL
        }
    }
}
