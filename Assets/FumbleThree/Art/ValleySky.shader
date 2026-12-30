Shader "FumbleThree/Valley Sky"
{
    Properties
    {
        [NoScaleOffset] _Panorama("Linear HDR panorama", 2D) = "white" {}
        _Exposure("Exposure",Range(.01,4)) = .82
        _Horizon("Mist",Color) = (.65,.71,.73,1)
        _Zenith("Daylight",Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 position:SV_POSITION; float3 dir:TEXCOORD0; };
            TEXTURE2D(_Panorama); SAMPLER(sampler_Panorama);
            half4 _Horizon, _Zenith;
            float _Exposure;
            Varyings vert(float4 v:POSITION)
            {
                Varyings o;
                o.position = TransformObjectToHClip(v.xyz);
                o.dir = v.xyz;
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 d=normalize(i.dir);
                float2 uv=float2(.52-atan2(d.z,d.x)*.15915494,.5+asin(clamp(d.y,-1,1))*.31830989);
                float3 sky=SAMPLE_TEXTURE2D_LOD(_Panorama,sampler_Panorama,uv,0).rgb;
                sky=min(sky*_Exposure,5.0)*_Zenith.rgb;
                return half4(lerp(_Horizon.rgb,sky,smoothstep(-.04,.13,d.y)),1);
            }
            ENDHLSL
        }
    }
}
