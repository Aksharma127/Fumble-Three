Shader "FumbleThree/Touring glass"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Vertex {float4 vertex:POSITION; float3 normal:NORMAL;};
            struct Varying {float4 position:SV_POSITION; float3 world:TEXCOORD0;float3 normal:TEXCOORD1;};
            Varying vert(Vertex v)
            {
                Varying o;
                o.world=TransformObjectToWorld(v.vertex.xyz);
                o.position=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varying v):SV_Target
            {
                float3 eye=normalize(_WorldSpaceCameraPos-v.world);
                float3 N=normalize(v.normal);
                half3 dir=reflect(-eye,N);
                half side=smoothstep(1.39,3.19,length(TransformWorldToObject(_WorldSpaceCameraPos).xz));
                half edge=pow(1-saturate(dot(eye,N)),3);
                Light sun=GetMainLight();
                half sharp=pow(saturate(dot(dir,sun.direction)),94);
                half3 sky=lerp(half3(.029,.067,.068),unity_FogColor.rgb*.84,smoothstep(-.05,.4,dir.y));
                return half4(sky+sun.color*sharp,lerp(.024,.25,side)+edge*.36);
            }
            ENDHLSL
        }
    }
}
