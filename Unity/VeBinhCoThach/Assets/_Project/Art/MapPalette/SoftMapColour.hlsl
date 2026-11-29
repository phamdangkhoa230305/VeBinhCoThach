#ifndef VE_BINH_SOFT_MAP_COLOUR
#define VE_BINH_SOFT_MAP_COLOUR
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
half3 SoftMapColour(half3 rgb, half saturation, half contrast, half brightness)
{
#ifndef UNITY_COLORSPACE_GAMMA
    rgb = LinearToSRGB(rgb);
#endif
    half grey = dot(rgb, half3(.213h, .715h, .072h));
    rgb = lerp(grey.xxx, rgb, saturation);
    rgb = saturate(((rgb - .5h) * contrast + .5h) * brightness);
#ifndef UNITY_COLORSPACE_GAMMA
    rgb = SRGBToLinear(rgb);
#endif
    return rgb;
}
#endif
