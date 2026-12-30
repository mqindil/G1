#ifndef ZAR3A_SLICE_LIGHTING
#define ZAR3A_SLICE_LIGHTING
TEXTURE3D(_SliceField); SAMPLER(sampler_SliceField);
float4 _SliceHour;
float _SliceMode;
half BakedSlice(float3 world)
{
    float3 uvw=float3((world.xz+float2(13,14))/26,(.5+max(0,world.y-.04)/1.446)/5);
    return dot(SAMPLE_TEXTURE3D_LOD(_SliceField,sampler_SliceField,uvw,0),_SliceHour);
}
half InSlice(float3 w)
{
    return step(abs(w.x),12.9)*step(abs(w.z+1),12.9)*step(w.y,5.85);
}
half3 StaticSlice(float3 w,half3 realtimeLight,half3 sunColor)
{
    if(_SliceMode<.5 || InSlice(w)<.5) return realtimeLight;
    half map=BakedSlice(w);
    half3 bounced=map*(half3(.86,.94,1.05)+.32*sunColor);
    if(_SliceMode<1.5) return bounced;
    half inside=step(abs(w.x+6.2),4.1)*step(abs(w.z+8.34),3.61);
    return lerp(realtimeLight,bounced,.76*inside);
}
#endif
