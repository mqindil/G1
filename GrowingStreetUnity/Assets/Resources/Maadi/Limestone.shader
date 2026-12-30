Shader "GrowingStreet/Limestone"
{
    Properties { _Grass ("Brushwork", 2D) = "white" {}
         _Stone ("Limestone", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma target 3.5
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SliceLighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_Grass); SAMPLER(sampler_Grass);
            TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
            float4 _StreetSteps;
            float _StreetNight;
            struct Paving
            {
                float4 clip : SV_POSITION;
                float3 world : TEXCOORD0;
                float2 uv : TEXCOORD1;
                half4 color : COLOR;
                half fog : TEXCOORD2;
            };
            Paving Vert(float3 vertex:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                Paving o;
                o.world=TransformObjectToWorld(vertex);
                o.clip=TransformWorldToHClip(o.world);
                o.uv=uv;
                o.color=color;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    o.color.rgb=SRGBToLinear(o.color.rgb);
                #endif
                o.fog=ComputeFogFactor(o.clip.z);
                return o;
            }
            half4 Frag(Paving i):SV_Target
            {
                half lawn=1-step(.1h,abs(i.color.a-.5h));
                float2 field=i.world.xz*.68;
                half3 grass=SAMPLE_TEXTURE2D(_Grass,sampler_Grass,field).rgb;
                half3 stone=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,i.uv).rgb;
                half wash=sin(i.world.x*1.7+i.world.z*.7)*cos(i.world.z*1.3);
                stone=lerp(stone*(1+wash*half3(.055,.012,-.044)),grass,lawn)*i.color.rgb;
                // Fade the eased stone edge away at sub-pixel scale.
                float2 rim=min(i.uv,1-i.uv);
                half joint=min(rim.x,rim.y);
                half fade=1-saturate(12*max(fwidth(i.uv.x),fwidth(i.uv.y)));
                // Honey-coloured broken arris, recessed lime pointing and
                // a directional highlight on the sunward edge of each slab.
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 normal=normalize(cross(ddy(i.world),ddx(i.world)));
                half bevel=dot(normal.xz*sign(normal.y),sun.direction.xz)*1.7h;
                half seam=1-smoothstep(.002h,.011h,joint);
                half3 facing=stone*(1+.25h*bevel)+half3(.075,.052,.025)*abs(bevel);
                facing=lerp(facing,stone*half3(.58,.52,.49),seam);
                stone=lerp(stone,facing,(1-lawn)*fade);
                // Brass and blue-green diamonds at the entrance and on the market edge.
                half2 q=abs(i.uv-.5);
                half diamond=q.x+q.y;
                half aa=max(.005h,fwidth(diamond));
                half inset=(1-smoothstep(.204h-aa,.204h+aa,diamond))*step(.9h,i.color.a);
                half3 motif=lerp(half3(.12,.50,.57),half3(1,.76,.31),
                    1-smoothstep(.084h-aa,.084h+aa,diamond));
                stone*=lerp(half3(1,1,1),motif,inset);
                half3 light=half3(.46,.53,.61)+sun.color*(.12h+.64h*sun.shadowAttenuation)*saturate(sun.direction.y);
                light=StaticSlice(i.world,light,sun.color);
                half2 l=(i.world.xz-_StreetSteps.xy)*3.3;
                half2 r=(i.world.xz-_StreetSteps.zw)*3.3;
                half weight=saturate(1-min(dot(l,l),dot(r,r)));

                #if defined(UNITY_COLORSPACE_GAMMA)
                    light=sqrt(max(.001h,light));
                #endif
                light*=lerp(half3(1,1,1),half3(.64,.79,.99),_StreetNight);
                // Symmetric entrance lamps. Shared pool of warm reflected light,
                // without two additional URP lights or another shadow pass.
                half2 lamp=half2(abs(i.world.x)-1.89,i.world.z+5.59);
                half pool=saturate(1-dot(lamp,lamp)*.33h);
                light+=half3(.42,.235,.082)*pool*pool*_StreetNight;
                stone*=light*(1-.43h*weight*weight);
                return half4(MixFog(stone,i.fog),1);
            }
            ENDHLSL
        }
    }
}
