Shader "GrowingStreet/Trim"
{
    Properties
    {
        _Wood ("Oak",2D)="white"{}
        _Wall ("Plaster",2D)="white"{}
        _Stone ("Stone",2D)="white"{}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SliceLighting.hlsl"
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex PaintVertex
            #pragma target 3.5
            #pragma fragment Surface
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            TEXTURE2D(_Wood); SAMPLER(sampler_Wood);
            TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
            TEXTURE2D(_Wall); SAMPLER(sampler_Wall);
            float _StreetNight, _StreetDusk;
            struct Block { float4 p:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 ink:COLOR; float2 uv:TEXCOORD2; half fog:TEXCOORD3; };
            Block PaintVertex(float3 p:POSITION,half3 n:NORMAL,half4 c:COLOR,float2 uv:TEXCOORD0)
            {
                Block o;
                o.w=TransformObjectToWorld(p);
                o.p=TransformWorldToHClip(o.w);
                o.fog=ComputeFogFactor(o.p.z);
                o.n=TransformObjectToWorldNormal(n);
                o.ink=c;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.ink.rgb=SRGBToLinear(c.rgb);
                #endif
                o.uv=uv;
                return o;
            }
            half4 Surface(Block i):SV_Target
            {
                half3 ink=i.ink.rgb;
                half3 n=normalize(i.n);
                float2 planar=abs(n.y)>.6?i.w.xz:float2(abs(n.x)>.6?i.w.z:i.w.x,i.w.y);
                if(i.ink.a>.85)
                    ink*=.68+.52*SAMPLE_TEXTURE2D(_Stone,sampler_Stone,i.uv).r;
                else if(i.ink.a>.5)
                {
                    half lime=SAMPLE_TEXTURE2D(_Wall,sampler_Wall,planar*.64).r;
                    if(i.ink.a>.73)
                    {
                        // Keep the approved relief UVs. The second, world-space
                        // wash crosses mesh seams and breaks up the long fascia.
                        // Avoid stretching a whole sheet into the shallow parapet.
                        float2 reliefUV=abs(n.z)>.9 ? planar*.42 : i.uv;
                        half relief=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,reliefUV).r;
                        float y=i.w.y;
                        half foot=1-smoothstep(.015,.32,abs(y-2.915));
                        half eave=1-smoothstep(.01,.21,abs(y-5.676));
                        // Preserve highlight variation in the wash rather than clipping
                        // the pale half of the atlas to one flat value.
                        half field=max(.44,.52+.69*relief+.68*(lime-.86));
                        half wash=field*(1-(.16*foot+.13*eave)*(.62+.5*lime));
                        // Keep the original lower half of the two-storey shell.
                        wash=lerp(.91+.18*lime,wash,smoothstep(2.55,2.70,y));
                        // Local lintel and ceiling return, no exposure change.
                        half soffit=smoothstep(5.06,5.17,y)*(1-smoothstep(5.68,5.74,y));
                        half inner=step(i.w.z,-4.66)*step(-7.0,i.w.z);
                        wash*=1-soffit*(.10+.26*inner*saturate(-n.z)+.12*saturate(-n.y));
                        // Warm pinstripe and cast edge under the terracotta cap.
                        half stripe=1-smoothstep(.012,.027,abs(y-5.924));
                        half rim=1-smoothstep(.014,.034,abs(y-5.972));
                        ink*=wash*(1-.22*stripe+.09*rim);
                    }
                    else ink*=.91+.18*lime;
                }
                else if(i.ink.a>.27)
                {
                    half grain=SAMPLE_TEXTURE2D(_Wood,sampler_Wood,planar*float2(.65,1.1)).r;
                    ink*=.85+.41*grain;
                    if(abs(n.y)>.9)
                    {
                        float u=frac(i.w.x*3.9);
                        ink*=.81+.19*smoothstep(0,.024,min(u,1-u));
                    }
                }
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
                half3 indirect=half3(.63,.63,.68)+n.y*half3(.15,.13,.1);
                half3 direct=sun.color*(.08+.71*saturate(dot(n,sun.direction)))*sun.shadowAttenuation;
                half3 light=indirect*lerp(half3(1,1,1),half3(.35,.46,.65),_StreetNight)+direct;
                light=StaticSlice(i.w,light,sun.color);
                half glow=(i.ink.a>.08 && i.ink.a<.26)?(i.ink.a<.17?1:.65):0;
                half3 amber=half3(1,.51,.16)*glow*(_StreetDusk+.92*_StreetNight);
                return half4(MixFog(ink*light+amber,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Shadow
            #pragma fragment Depth
            float3 _LightDirection;
            float4 Shadow(float3 p:POSITION,half3 n:NORMAL):SV_POSITION
            {
                return TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p),TransformObjectToWorldNormal(n),_LightDirection));
            }
            half4 Depth():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
