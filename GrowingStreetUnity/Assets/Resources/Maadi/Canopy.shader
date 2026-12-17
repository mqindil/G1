Shader "GrowingStreet/Canopy"
{
    Properties
    {
        [MainTexture] _BaseMap ("Branches", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        struct InputDataLeaf
        {
            float4 vertex : POSITION;
            half3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            half4 color : COLOR;
        };
        struct Leaf
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            half4 color : COLOR;
            float3 world : TEXCOORD1;
            half fog : TEXCOORD2;
        };
        Leaf CanopyVertex(InputDataLeaf v)
        {
            Leaf o;
            float3 w = TransformObjectToWorld(v.vertex.xyz);
            float ripple = sin(dot(w.xz,float2(1.1,0.5)) + _Time.y*1.4);
            w.xz += float2(.044,.018) * (ripple + .32*sin(3.7*w.z + _Time.y*2.1)) * v.color.a;
            o.positionCS = TransformWorldToHClip(w);
            o.world = w;
            o.fog = ComputeFogFactor(o.positionCS.z);
            o.uv = v.uv;
            o.color = v.color;
            if(v.uv.x < 0)
            {
                half3 n = TransformObjectToWorldNormal(v.normalOS);
                half sunlit = abs(dot(n,GetMainLight().direction));
                o.color.rgb *= .72h + .39h*sunlit;
                #ifndef UNITY_COLORSPACE_GAMMA
                o.color.rgb = SRGBToLinear(o.color.rgb);
                #endif
            }
            return o;
        }
        half3 ReadLeaf(float2 uv)
        {
            if (uv.x < 0) return half3(1,1,1);
            half4 c = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv);
            clip(c.a - .43h);
            return c.rgb;
        }
        ENDHLSL
        Pass
        {
            Name "LeafLight"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex CanopyVertex
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            float _StreetNight;
            float4 _StreetSight;
            half4 Frag(Leaf i) : SV_Target
            {
                // Screen-door fade along the third-person boom. Leave the
                // player, shadow casters, overhead maps and cutscenes intact.
                if (_StreetSight.w > 0 && unity_OrthoParams.w == 0)
                {
                    float3 arm = _WorldSpaceCameraPos - _StreetSight.xyz;
                    float3 delta = i.world - _StreetSight.xyz;
                    float t = saturate(dot(delta,arm)/max(dot(arm,arm),.001));
                    float3 radial = delta - t*arm;
                    float fade = (1-smoothstep(.06,.22,dot(radial,radial)))
                               * smoothstep(.81,1.32,dot(delta,delta))*step(.15,t);
                    float noise = frac(52.982*frac(dot(floor(i.positionCS.xy),float2(.06711,.00584))));
                    clip(noise-.85*fade);
                }
                half3 albedo = ReadLeaf(i.uv);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                half sky=saturate(i.color.a+.12h*i.world.y);
                half3 tint=lerp(half3(.41,.49,.56),half3(.57,.63,.69),sky)
                    +sun.color*sun.shadowAttenuation*(.41h+.24h*sky);
                // Thin leaves scatter warm sunlight towards the viewer.
                half through=saturate(dot(sun.direction,-GetWorldSpaceNormalizeViewDir(i.world)));
                tint+=half3(.31,.23,.035)*through*through*sky*sun.shadowAttenuation*(1-_StreetNight);
                return half4(MixFog(albedo*i.color.rgb*tint*lerp(half3(1,1,1),half3(.23,.31,.42),_StreetNight),i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "CanopyShadow"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex CanopyVertex
            #pragma fragment Depth
            half4 Depth(Leaf i) : SV_Target
            {
                ReadLeaf(i.uv);
                return 0;
            }
            ENDHLSL
        }
    }
}
