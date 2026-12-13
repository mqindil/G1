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
            float _StreetNight, _StreetDusk;
            SkyBlock Vert(float3 p : POSITION, half4 color : COLOR)
            {
                SkyBlock o;
                float3 world = TransformObjectToWorld(p);
                o.clip = TransformWorldToHClip(world);
                float distanceToEye = length(GetWorldSpaceViewDir(world));
                half haze = smoothstep(14,96,distanceToEye);
                // Only the Nile ribbons carry zero alpha. Vary their
                // luminance in the vertex pass, without a second water camera.
                half water=1-step(.5h,color.a);
                half glint=sin(world.x*2.81+world.z*.84+_Time.y*1.28);
                color.rgb*=1+water*glint*.083h;
                haze*=1-water*.68h;
                half3 paint = lerp(color.rgb,half3(.85,.902,.91),.066h+.90h*haze);
                paint=lerp(paint,paint*half3(1,.82,.76),_StreetDusk);
                paint=lerp(paint,paint*half3(.18,.26,.46),_StreetNight);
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
