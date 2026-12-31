Shader "GrowingStreet/Water_Maadi"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Water
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct V { float4 clip:SV_POSITION; float3 w:TEXCOORD0; half bank:TEXCOORD1; };
            V Vert(float3 p:POSITION,half4 c:COLOR)
            {
                V o;
                o.w=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(o.w);
                o.bank=c.r;
                return o;
            }
            float _StreetNight, _StreetDusk;
            half4 Water(V i):SV_Target
            {
                float2 uv=i.w.xz;
                float2 phase=uv*float2(25,38)+_Time.y*float2(1.8,-2.3);
                float2 crossWave=uv.yx*float2(29,15)+_Time.y*float2(-2.1,1.4);
                half2 waves=sin(phase+sin(crossWave))+.54*cos(crossWave);
                half3 n=normalize(half3(.11*waves.x,1,.08*waves.y));
                half3 v=GetWorldSpaceNormalizeViewDir(i.w);
                half fresnel=pow(1-saturate(dot(n,v)),3);
                half3 sky=lerp(half3(.48,.8,.95),half3(1,.54,.21),_StreetDusk);
                half3 base=lerp(half3(.022,.148,.205),half3(.116,.39,.45),i.bank);
                half foam=smoothstep(.865,.98,i.bank+.045*waves.x);
                half glint=smoothstep(1.22,1.51,waves.y)*smoothstep(.3,.7,waves.x);
                half3 c=lerp(base,sky,.12+.64*fresnel)+sky*(foam*.51+glint*.53+.04*waves.x);
                return half4(c*(1-.69*_StreetNight),1);
            }
            ENDHLSL
        }
    }
}
