Shader "GrowingStreet/Family"
{
    Properties
    {
        _Cloth ("Tailoring", 2D) = "white" {}
        _Faces ("Portraits", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Cloth); SAMPLER(sampler_Cloth);
            TEXTURE2D(_Faces); SAMPLER(sampler_Faces);
            struct Vertex
            {
                float3 p : POSITION;
                float3 n : NORMAL;
                half4 color : COLOR;
                float3 uv : TEXCOORD0;
            };
            struct Varying
            {
                float4 p : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float3 uv : TEXCOORD2;
                half4 color : COLOR;
                half fog : TEXCOORD3;
            };
            Varying Vert(Vertex v)
            {
                Varying o;
                o.world=TransformObjectToWorld(v.p);
                o.p=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.n);
                o.uv=v.uv;
                o.color=v.color;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    o.color.rgb=SRGBToLinear(o.color.rgb);
                #endif
                o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            half4 Frag(Varying i) : SV_Target
            {
                half3 color=i.color.rgb;
                if(i.uv.z>1.5)
                    color=lerp(color,SAMPLE_TEXTURE2D(_Faces,sampler_Faces,i.uv.xy).rgb,i.color.a);
                else if(i.uv.z>.5)
                    color*=SAMPLE_TEXTURE2D(_Cloth,sampler_Cloth,i.uv.xy).rgb;
                half3 normal=normalize(i.normal);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half wrap=saturate((dot(normal,sun.direction)+.26h)/1.26h);
                half3 fill=lerp(half3(.38,.32,.30),half3(.64,.69,.75),normal.y*.5h+.5h);
                half3 lighting=fill+sun.color*wrap*lerp(.19h,.69h,sun.shadowAttenuation);
                half rim=1-saturate(dot(normal,GetWorldSpaceNormalizeViewDir(i.world)));
                color*=lighting+.18h*rim*rim*saturate(normal.y+.25h);
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Shadow
            #pragma fragment Depth
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 Shadow(float3 p : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                return TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p),
                    TransformObjectToWorldNormal(n),_LightDirection));
            }
            half4 Depth() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
