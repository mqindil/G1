Shader "GrowingStreet/SunsetSoil" {
 Properties { _Soil("Soil",2D)="white"{} _Dusk("Dusk",Float)=1 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Soil); SAMPLER(sampler_Soil);
 CBUFFER_START(UnityPerMaterial)
 float _Dusk;
 CBUFFER_END
 struct V {float4 clip:SV_POSITION;float3 world:TEXCOORD0;};
 V vert(float4 v:POSITION) {V o;o.clip=TransformObjectToHClip(v.xyz);o.world=TransformObjectToWorld(v.xyz);return o;}
 half4 frag(V i):SV_Target {
     float2 p=i.world.xz-float2(-.15,4.11);
     float2 r=float2(.8*p.x-.6*p.y,.6*p.x+.8*p.y);
     float grain=SAMPLE_TEXTURE2D(_Soil,sampler_Soil,r*.51).r;
     float wash=SAMPLE_TEXTURE2D(_Soil,sampler_Soil,p*.17+r*.021).g;
     float d=length(p*float2(.25,.53));
     float grit=SAMPLE_TEXTURE2D(_Soil,sampler_Soil,r*2.4+wash*.16).r;
     float gritBand=smoothstep(.22,.63,grit);
     float dappling=SAMPLE_TEXTURE2D(_Soil,sampler_Soil,r*.10+grain*.018).b;
     float band=smoothstep(.06,.92,sin(p.x*1.43+p.y*3+wash*3)*.45+.54);
     half3 pigment=lerp(half3(.19,.081,.051),half3(.52,.252,.105),saturate(.15+.51*grain+.64*wash));
     half3 light=lerp(half3(.67,.72,.89),half3(1.15,1.02,.83),saturate(dappling+.58*band));
     light*=1-.27*smoothstep(.7,1.07,d+.13*wash);
     Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
     half3 soil=pigment*(.86+.21*gritBand+.11*grain)*light*(.57+.43*sun.shadowAttenuation)*(.68+.32*_Dusk);
     #if defined(UNITY_COLORSPACE_GAMMA)
         soil=sqrt(soil);
     #endif
     return half4(soil,1);
 }
 ENDHLSL
 }
 }
}
