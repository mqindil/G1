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
            TEXTURE2D(_StreetWeather); SAMPLER(sampler_StreetWeather);
            float _StreetNight, _StreetDusk;
            float4 _StreetSun;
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
                float h=max(0,ray.y);
                float v=sqrt(saturate(h*1.42));
                float sun=saturate(dot(ray,_StreetSun.xyz));
                float moon=saturate(dot(ray,normalize(float3(.1,.47,-.91))));
                half3 day=lerp(half3(.96,.92,.82),half3(.24,.61,.90),v);
                half3 dusk=lerp(half3(1,.61,.28),half3(.42,.32,.59),v);
                half3 night=lerp(half3(.22,.29,.47),half3(.027,.063,.17),v);
                half3 c=lerp(lerp(day,dusk,_StreetDusk),night,_StreetNight);
                c+=half3(1,.80,.56)*(.25*pow(sun,12)+.59*pow(sun,390)+smoothstep(.9993,.9997,sun))*(1-_StreetNight);

                // Two advected cloud layers from one periodic, mipmapped weather tile.
                float2 plane=ray.xz/(h+.135);
                float2 wind=float2(.0042,.0011)*_Time.y;
                half3 cloud=SAMPLE_TEXTURE2D(_StreetWeather,sampler_StreetWeather,plane*.29+wind).rgb;
                half veil=SAMPLE_TEXTURE2D(_StreetWeather,sampler_StreetWeather,plane*.48+wind*1.7).r;
                half density=smoothstep(.48h,.70h,cloud.r*.82h+veil*.18h)*smoothstep(.02,.19,h);
                half3 edge=lerp(half3(.76,.81,.87),half3(1,.99,.96),cloud.g);
                edge=lerp(edge,half3(1,.68,.51)*(.58+.52*cloud.g),_StreetDusk);
                edge=lerp(edge,half3(.18,.24,.39)*(.58+.52*cloud.g),_StreetNight);
                half stars=SAMPLE_TEXTURE2D(_StreetWeather,sampler_StreetWeather,plane*.14).b;
                c+=half3(.85,.93,1)*_StreetNight*(stars*smoothstep(.12,.4,h)+
                    .25*pow(moon,45)+smoothstep(.99913,.99928,moon));
                c=lerp(c,edge,density*.92);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    c=SRGBToLinear(c);
                #endif
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
