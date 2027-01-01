Shader "GrowingStreet/BasinWater" {
 SubShader {
 Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 clip:SV_POSITION; float3 world:TEXCOORD0; float2 local:TEXCOORD1;};
 V vert(float4 v:POSITION) {
    V o; o.clip=TransformObjectToHClip(v.xyz); o.world=TransformObjectToWorld(v.xyz);o.local=v.xz;
    return o;
 }
 half4 frag(V i):SV_Target {
    float t=_Time.y;
    float d=length(i.local*float2(4.2,5));
    float w=sin(28*d-3*t+.6*sin(35*i.local.x+t));
    float crest=smoothstep(.87,1,w)*smoothstep(.01,.38,d)*(.5+.5*sin(i.local.y*51+t));
    float rim=smoothstep(.87,.96,d);
    float glint=crest+.38*rim;
    return half4(lerp(half3(.21,.49,.51),half3(.93,1,.95),glint),.42+.43*glint);
 }
 ENDHLSL
 }
 }
}
