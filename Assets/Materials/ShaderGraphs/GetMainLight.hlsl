
 //UNITY_SHADER_NO_UPGRADE
#ifndef MYHLSLINCLUDE_INCLUDED
#define MYHLSLINCLUDE_INCLUDED

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Lighting/LightDefinition.cs.hlsl"

void GetMainLight_float(
    float3 WorldPos,
    int light,
    out float3 Direction,
    out float3 Color,
    out float Attenuation,
    out float ShadowAtten
)
{
#if defined(SHADERGRAPH_PREVIEW)

    Direction = normalize(float3(0.5, 0.5, 0.0));
    
    Color = float3(1.0, 1.0, 1.0);
    Attenuation = 1.0;
    ShadowAtten = 1.0;

#else

    if (_DirectionalLightCount > 0)
    {
        DirectionalLightData mainLight = _DirectionalLightDatas[light];

        Direction = -mainLight.forward;
        Color = mainLight.color * mainLight.lightDimmer;
        Attenuation = 1.0;
        ShadowAtten = 1.0;
    }
    else
    {
        Direction = float3(0.0, 1.0, 0.0);
        Color = float3(0.0, 0.0, 0.0);
        Attenuation = 0.0;
        ShadowAtten = 1.0;
    }

#endif
}

#endif
