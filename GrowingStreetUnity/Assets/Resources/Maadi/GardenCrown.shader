Shader "GrowingStreet/GardenCrown"
{
    Properties { _Wash ("Dappled leaves",2D)="gray"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 c:COLOR; half fog:TEXCOORD2; };
        V Sway(float3 p:POSITION,half3 n:NORMAL,half4 c:COLOR)
        {
            V o;
            o.w=TransformObjectToWorld(p);
            o.w.xz+=float2(.042,.018)*c.a*sin(_Time.y*1.3+dot(o.w.xz,float2(.75,.41)));
            o.p=TransformWorldToHClip(o.w);
            o.n=TransformObjectToWorldNormal(n);
            o.fog=ComputeFogFactor(o.p.z);
            o.c=c;
            #ifndef UNITY_COLORSPACE_GAMMA
                o.c.rgb=SRGBToLinear(c.rgb);
            #endif
            return o;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Sway
            #pragma fragment Paint
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            TEXTURE2D(_Wash); SAMPLER(sampler_Wash);
            float _StreetNight;
            half4 Paint(V i):SV_Target
            {
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
                half wrap=saturate(dot(normalize(i.n),sun.direction)*.5h+.5h);
                half back=saturate(dot(-sun.direction,GetWorldSpaceNormalizeViewDir(i.w)));
                half3 fill=half3(.39,.48,.55)*lerp(1,.35,_StreetNight);
                half3 scatter=back*.25h*half3(.784,.902,.42)*i.c.a;
                half3 c=i.c.rgb*(fill+(wrap+scatter)*sun.color*sun.shadowAttenuation);
                float2 uv=float2(i.w.x+.61*i.w.z,i.w.y-.57*i.w.z);
                half3 dab=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,uv*.86).rgb;
                half stipple=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,i.w.zy*1.23).g;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    dab*=dab;
                    stipple*=stipple;
                #endif
                half3 leaf=.48h+1.33h*dab+stipple*.39h;
                c*=lerp(half3(1,1,1),leaf,i.c.a);
                return half4(MixFog(c,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Sway
            #pragma fragment Depth
            half4 Depth(V i):SV_Target { return 0; }
            ENDHLSL
        }
    }
}
