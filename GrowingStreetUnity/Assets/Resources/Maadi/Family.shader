Shader "GrowingStreet/Family"
{
    Properties
    {
        _Cloth ("Tailoring", 2D) = "white" {}
        _Smile ("Smile portraits", 2D) = "white" {}
        _ReviewStill ("Hold eyes", Float) = 0
        _EyeCentre ("Lid height", Float) = .665
        _Expression ("Smile surprise worry speech", Vector) = (0,0,0,0)
        _Faces ("Portraits", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Cloth_ST;
            float4 _Faces_ST;
            float4 _Expression;
            float _ReviewStill;
            float _EyeCentre;
        CBUFFER_END
        ENDHLSL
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
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SliceLighting.hlsl"

            TEXTURE2D(_Cloth); SAMPLER(sampler_Cloth);
            TEXTURE2D(_Smile);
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
                // Review values 1..2 freeze the same eyelid sweep used in play.
                half blink=_ReviewStill>0?saturate(_ReviewStill-1):
                    1-smoothstep(.006,.029,abs(cycle-.5));
                float2 q=float2(abs(local.x-.5)-.234,local.y-_EyeCentre);
                half eye=1-smoothstep(.86,1.12,length(q*float2(4.75,7.1)));
                float2 mouth=local-float2(.5,.272);
                float brow=smoothstep(_EyeCentre+.075,_EyeCentre+.15,local.y)*(1-smoothstep(.947,.997,local.y));
                float lift=(_Expression.y*.03+_Expression.z*(.078-.285*abs(mouth.x)))*brow;
                float frown=_Expression.z*.064*smoothstep(.05,.22,abs(mouth.x))*
                    (1-smoothstep(.064,.18,abs(mouth.y)));
                // Lift the lid in surprise. Contract the mouth into a rounded O.
                uv.y+=.5*(frown-lift-q.y*eye*_Expression.y*.091);
                uv.x+=.17*mouth.x*_Expression.y*(1-smoothstep(.035,.12,abs(mouth.y)));
                uv=clamp(uv,.5*tile+.003,.5*tile+.497);
                // Brief gaze changes with stable fixations between them.
                half glance=smoothstep(.38,.46,cycle)-smoothstep(.67,.74,cycle);
                uv.x+=eye*(.0036*glance-.0018);
                half3 skin=SAMPLE_TEXTURE2D(_Faces,sampler_Faces,uv).rgb;
                half3 grin=SAMPLE_TEXTURE2D(_Smile,sampler_Faces,uv).rgb;
                skin=lerp(skin,grin,smoothstep(.16,.85,_Expression.x));
                float gap=max(_Expression.w,1.12*_Expression.y);
                float2 aperture=float2(mouth.x/(.125+.022*_Expression.w-.036*_Expression.y),
                    (mouth.y-.002)/(.010+.052*gap));
                half inner=(1-smoothstep(.76,1,dot(aperture,aperture)))*smoothstep(.06,.32,gap)*(1-.55*_Expression.x);
                skin=lerp(skin,lerp(half3(.16,.029,.03),half3(.67,.21,.15),smoothstep(.02,.8,-aperture.y)),inner);
                // Soft bounce off the ground, with a dark lash line as the lids meet.
                half3 baseTone=i.color.rgb;
                half lid=1-smoothstep(.006,.014,abs(q.y+.026-1.03*q.x*q.x));
                float crease=q.y+.012-1.03*q.x*q.x;
                float upper=lerp(.156,-.014,blink);
                float lower=lerp(-.15,-.014,blink*blink);
                half cover=max(smoothstep(upper-.01,upper+.004,crease),
                    1-smoothstep(lower-.004,lower+.01,crease));
                half lidEdge=1-smoothstep(.004,.012,abs(crease-upper));
                half3 closed=baseTone*half3(1.14,.99,.89)*(.98h-.54h*max(lid*smoothstep(.86,1,blink),lidEdge));
                skin=lerp(skin,closed,eye*smoothstep(0,.22,blink)*saturate(cover+lidEdge));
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
                half ndl=dot(normal,sun.direction);
                half wrap=saturate((ndl+.35h)/1.35h);
                half3 fill=lerp(half3(.58h,.56h,.62h),half3(1,.96h,.92h),wrap*sun.shadowAttenuation);
                half edge=1-saturate(dot(normal,GetWorldSpaceNormalizeViewDir(i.world)));
                half rim=edge*edge*edge*.22h*saturate(ndl+.4h);
                // Retain the cool ambient floor during the overnight sequence.
                half3 lighting=(fill+rim)*sun.color+_StreetNight*half3(.38h,.45h,.54h);
                #if defined(UNITY_COLORSPACE_GAMMA)
                    lighting=sqrt(max(lighting,.001h));
                #endif
                if(_SliceMode>.5 && InSlice(i.world)>.5)
                    lighting*=.72h+.37h*BakedSlice(i.world);
                if(i.uv.z>1.5)
                {
                    // Small nose bridge and cheek relief in painted face space.
                    float2 f=frac(i.uv.xy*2)-float2(.5,.484);
                    half2 cheek=half2((abs(f.x)-.27)*6,(f.y-.023)*7);
                    half2 tip=f*float2(13,10);
                    half2 slope=cheek*half2(sign(f.x),1)*saturate(1-dot(cheek,cheek))*.28h
                                +tip*saturate(1-dot(tip,tip))*.62h;
                    half3 V=GetWorldSpaceNormalizeViewDir(i.world);
                    half3 up=half3(0,1,0);
                    half3 refined=normalize(normal+cross(normal,up)*slope.x+up*slope.y);
                    half key=saturate(dot(refined,sun.direction)*.55h+.5h);
                    half3 bounce=(half3(1,.82,.71)*.28h+sun.color*(.42h+.33h*key))*(1-.77h*_StreetNight);
                    lighting=lerp(lighting,lighting*.55h+bounce*.53h,i.color.a);
                    color+=half3(1,.77,.54)*.044h*pow(saturate(dot(refined,normalize(sun.direction+V))),18)*i.color.a;
                }
                color*=lighting;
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
