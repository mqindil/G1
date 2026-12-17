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
            float _StreetNight;
            // Portraits have a two-by-two layout. Keep lids and glances inside each eye.
            half3 Portrait(Varying i)
            {
                float2 uv=i.uv.xy;
                float2 local=frac(uv*2);
                float2 tile=floor(uv*2);
                float blinkOffset=dot(tile,float2(1.37,2.13))+dot(TransformObjectToWorld(float3(0,0,0)).xz,float2(.013,.017));
                float t=_Time.y+blinkOffset;
                float cycle=frac(t/(3.63+tile.x*.56+tile.y*.29));
                half blink=1-smoothstep(.006,.029,abs(cycle-.5));
                float2 q=float2(abs(local.x-.5)-.236,local.y-lerp(.721,.698,tile.y));
                // Follow the illustrated eye aperture. Keep the corners of the
                // sclera hidden at full closure, with the brow outside the mask.
                half eye=1-smoothstep(.85,1.14,length(q*float2(6.25,9.7)));
                // Brief gaze changes with stable fixations between them.
                half glance=smoothstep(.38,.46,cycle)-smoothstep(.67,.74,cycle);
                uv.x+=eye*(.0036*glance-.0018);
                half3 skin=SAMPLE_TEXTURE2D(_Faces,sampler_Faces,uv).rgb;
                // Soft bounce off the ground, with a dark lash line as the lids meet.
                half3 baseTone=i.color.rgb;
                half lid=1-smoothstep(.006,.014,abs(q.y+.012-1.03*q.x*q.x));
                skin=lerp(skin,baseTone*(.97h-.64h*lid),blink*eye);
                return lerp(baseTone,lerp(skin,baseTone,.09h),i.color.a);
            }
            float4 _StreetSight;
            half4 Frag(Varying i) : SV_Target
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
                    float noise = frac(52.982*frac(dot(floor(i.p.xy),float2(.06711,.00584))));
                    clip(noise-.85*fade);
                }
                half3 color=i.color.rgb;
                if(i.uv.z>1.5)
                    color=Portrait(i);
                else if(i.uv.z>.5)
                    color*=SAMPLE_TEXTURE2D(_Cloth,sampler_Cloth,i.uv.xy).rgb;
                half3 normal=normalize(i.normal);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half wrap=saturate((dot(normal,sun.direction)+.26h)/1.26h);
                half3 fill=lerp(half3(.38,.32,.30),half3(.64,.69,.75),normal.y*.5h+.5h);
                half3 lighting=fill+sun.color*wrap*lerp(.19h,.69h,sun.shadowAttenuation);
                half rim=1-saturate(dot(normal,GetWorldSpaceNormalizeViewDir(i.world)));
                half face=step(1.5h,i.uv.z);
                half textile=step(.5h,i.uv.z)-face;
                half facing=1-rim;
                // Softer bounced light on cheeks and a fine grazing sheen on woven cloth.
                half3 bounce=half3(.79,.78,.79)+sun.color*wrap*(.18h+.22h*sun.shadowAttenuation);
                bounce+=half3(.115,.064,.035)*(1-facing)*saturate(.85h+normal.y);
                lighting+=textile*rim*rim*half3(.14,.12,.09)*(.42h+.58h*wrap);
                lighting=lerp(lighting,bounce,.69h*face);
                #if defined(UNITY_COLORSPACE_GAMMA)
                    lighting=sqrt(max(lighting,.001h));
                #endif
                color*=(lighting+.14h*rim*rim*saturate(normal.y+.25h))
                    *lerp(half3(1,1,1),half3(.31,.36,.51)+face*half3(.16,.10,.04),_StreetNight);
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
