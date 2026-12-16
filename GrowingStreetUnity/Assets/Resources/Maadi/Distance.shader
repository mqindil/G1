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
            float4 _SailingCentres;
            SkyBlock Vert(float3 p : POSITION, half4 color : COLOR)
            {
                SkyBlock o;
                float bob=0;
                // Hull and sail share a tag and phase, so the lateen rig stays rigid.
                half boat=step(.19h,color.a)*(1-step(.32h,color.a));
                if(boat>0)
                {
                    // Rotate each complete hull around its local pivot. The
                    // derivative of the orbit points along the bow throughout.
                    bool nearBoat=color.a<.25h;
                    float2 pivot=nearBoat?_SailingCentres.xy:_SailingCentres.zw;
                    float phase=_Time.y*(nearBoat?.092:.076);
                    float s,c;
                    sincos(phase,s,c);
                    float2 offset=p.xz-pivot;
                    const float radius=4.1;
                    offset.y+=nearBoat?-radius:radius;
                    p.xz=pivot+float2(c*offset.x-s*offset.y,s*offset.x+c*offset.y);
                    bob=.024*sin(phase*13);
                }
                float3 world = TransformObjectToWorld(p);
                world.y+=bob;
                half water=1-step(.10h,color.a);
                half glint=0;
                if(water>0)
                {
                    // Constant shoreline and small waves under the floating props.
                    glint=sin(world.z*1.24+world.x*2.05-_Time.y*1.31);
                    world.y+=.004*glint;
                }
                o.clip = TransformWorldToHClip(world);
                float distanceToEye = length(GetWorldSpaceViewDir(world));
                half haze = smoothstep(14,96,distanceToEye);
                // Only the Nile ribbons carry zero alpha. Vary their
                // luminance in the vertex pass, without a second water camera.
                half shimmer=glint*glint;
                if(water>0)
                {
                    half horizon=1-saturate(abs(normalize(GetWorldSpaceViewDir(world)).y));
                    half ripple=sin(world.z*1.94-world.x*.64-_Time.y*.87);
                    half reflection=horizon*horizon*(.13h+.05h*ripple);
                    color.rgb=lerp(color.rgb,half3(.71,.86,.94),reflection);
                }
                color.rgb*=1+water*(.069h*glint+.095h*shimmer*shimmer);
                color.rgb+=half3(.095,.052,.016)*water*shimmer*_StreetDusk;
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
