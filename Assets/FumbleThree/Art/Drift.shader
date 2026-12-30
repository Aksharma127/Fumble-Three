Shader "FumbleThree/Drift"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            ZWrite Off Cull Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct App {float4 p:POSITION; half4 c:COLOR; float2 uv:TEXCOORD0;};
            struct Data {float4 p:SV_POSITION; half4 c:COLOR; float2 uv:TEXCOORD0;};
            Data vert(App i)
            {
                Data o;o.p=TransformObjectToHClip(i.p.xyz);o.c=i.c;o.uv=i.uv;return o;
            }
            half4 frag(Data i):SV_Target
            {
                half2 d=i.uv*2-1;
                half falloff=saturate(1-dot(d,d));
                return half4(i.c.rgb*2,i.c.a*falloff*falloff);
            }
            ENDHLSL
        }
    }
}
