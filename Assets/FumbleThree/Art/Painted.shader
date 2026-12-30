Shader "FumbleThree/Painted"
{
    Properties
    {
        _BaseColor("Tint", Color) = (1,1,1,1)
        _Surface("0 enamel, 1 light, 2 water, 3 earth, 4 canopy, 5 fleece, 6 oak", Float) = 0
        _Cliff("Weathered rock",2D)="white"{}
        _CliffNormal("Rock face GL",2D)="gray"{}
        _CliffARM("Rock AO roughness metal",2D)="white"{}
        _Grain("Normal XY / Roughness / Occlusion",2D) = "gray" {}
        _Relief("Surface relief", Range(0,1)) = .19
        _Meters("Tile width (metres)",Float) = 1.8
        _Scatter("Thin surface transmission",Range(0,1)) = .08
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Trail"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Surface, _Relief, _Meters, _Scatter;
            CBUFFER_END
            TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
            TEXTURE2D(_LakeReflection); SAMPLER(sampler_LakeReflection);
            float4x4 _LakeVP;
            float _LakeReady, _LakeLevel;
            float4 _FireWorld, _CabinLight, _HeadOrigin, _HeadAxis;
            TEXTURE2D(_Cliff); SAMPLER(sampler_Cliff);
            TEXTURE2D(_CliffNormal);
            TEXTURE2D(_CliffARM);
            half3 Rock(TEXTURE2D_PARAM(tex,samplerTex),float3 p,half3 w)
            {
                return SAMPLE_TEXTURE2D(tex,samplerTex,p.zy).rgb*w.x+
                    SAMPLE_TEXTURE2D(tex,samplerTex,p.xz).rgb*w.y+
                    SAMPLE_TEXTURE2D(tex,samplerTex,p.xy).rgb*w.z;
            }
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half3 col:TEXCOORD2;  float3 local:TEXCOORD4; UNITY_VERTEX_INPUT_INSTANCE_ID };
            Varyings vert(Input v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v,o);
                o.local=v.vertex.xyz;
                o.world=TransformObjectToWorld(v.vertex.xyz);
                float gust=0;
                if(_Surface==4)
                {
                    float3 foot=TransformObjectToWorld(float3(0,0,0));
                    gust=sin(_Time.y*1.72+foot.x*.17+foot.z*.103)+.48*sin(_Time.y*3.9+foot.z*.37);
                    o.world.x+=gust*clamp(v.vertex.y*.032,0,.14);
                    o.world.z+=gust*clamp(v.vertex.y*.014,0,.064);
                }
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.col=SRGBToLinear(v.color.rgb)*_BaseColor.rgb;
                if(_Surface==4)
                {
                    float3 foot=TransformObjectToWorld(float3(0,0,0));
                    half tone=frac(sin(dot(foot.xz,float2(.0217,.0311)))*714.3);
                    o.col*=lerp(half3(.72,.84,.88),half3(1.27,1.06,.83),tone);
                }

                return o;
            }
            half3 Lake(float3 p,half3 eye,Light sun,half day)
            {
                float2 uv=p.xz*.048;
                float t=_Time.y;
                float2 ripple=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,uv+float2(.021,.008)*t).rg-.5;
                ripple+=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,uv.yx*1.8+float2(-.017,.022)*t).gr-.5;
                float3 n=normalize(float3(ripple.x*.24,1,ripple.y*.24));
                float4 pos=mul(_LakeVP,float4(p,1));
                float2 q=pos.xy/max(.01,pos.w)*.5+.5;
                float edge=saturate(14*min(min(q.x,q.y),min(1-q.x,1-q.y)));
                half3 mirrored=SAMPLE_TEXTURE2D(_LakeReflection,sampler_LakeReflection,saturate(q+ripple*float2(.009,.014))).rgb;
                half3 ambient=half3(.24,.39,.46)*day+.025;
                half3 reflection=lerp(ambient,mirrored,edge*_LakeReady*step(.01,pos.w)*step(abs(p.y-_LakeLevel),.4));
                float fresnel=pow(1-saturate(dot(eye,n)),3);
                half3 deep=lerp(half3(.005,.058,.069),half3(.017,.163,.17),saturate(.51+ripple.y))*(day+.18);
                float glint=pow(saturate(dot(n,normalize(eye+sun.direction))),280);
                return lerp(deep,reflection,.34+.54*fresnel)+sun.color*glint*sun.shadowAttenuation*1.2;
            }
            half4 frag(Varyings i):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                half3 eye=SafeNormalize(GetCameraPositionWS()-i.world);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half day=saturate(sun.color.r*.78h);
                // Fragment distance also works for the large lake quad and oblique mirror frustum.
                float range=length(GetCameraPositionWS()-i.world);
                half mist=1-exp2(-max(0,range-22)*.0027);
                if(_Surface==2) return half4(lerp(Lake(i.world,eye,sun,day),unity_FogColor.rgb,mist*.71),1);
                if(_Surface==1) return half4(lerp(i.col*2.1,unity_FogColor.rgb,mist),1);
                // Local triplanar projection keeps grain attached to the moving camper.
                float3 geom=normalize(TransformWorldToObjectNormal(i.normal));
                half3 w=pow(abs(geom),4);
                w/=max(.001,w.x+w.y+w.z);
                float3 p=i.local/max(_Meters,.01);
                half4 a=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p.zy);
                half4 b=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p.xz);
                half4 c=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p.xy);
                half4 sampleData=a*w.x+b*w.y+c*w.z;
                float3 bump=float3(0,a.g-.5,a.r-.5)*w.x+float3(b.r-.5,0,b.g-.5)*w.y+float3(c.r-.5,c.g-.5,0)*w.z;
                half3 n=normalize(TransformObjectToWorldNormal(geom+2*bump*_Relief));
                half rough=clamp(sampleData.b+(_Surface==0?-.24:.04),.16,.97);
                half3 albedo=i.col*lerp(1,lerp(.46,1.29,sampleData.b),_Relief);
                if(_Surface==3)
                {
                    half grain=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p.xz*.127).b;
                    albedo*=.58+.67*grain;
                    half face=saturate((.94-geom.y)*4.4+smoothstep(16,44,i.world.y)*.46+(grain-.58)*.76);
                    float3 q=i.world*.101;
                    q.y+=.13*sin(q.x*1.65+q.z*.91);
                    half3 rock=Rock(TEXTURE2D_ARGS(_Cliff,sampler_Cliff),q,w);
                    half3 arm=Rock(TEXTURE2D_ARGS(_CliffARM,sampler_Cliff),q,w);
                    half3 rockBump=Rock(TEXTURE2D_ARGS(_CliffNormal,sampler_Cliff),q,w)*2-1;
                    half3 relief=half3(0,rockBump.y,rockBump.x)*w.x+half3(rockBump.x,0,rockBump.y)*w.y+half3(rockBump.x,rockBump.y,0)*w.z;
                    n=normalize(n+face*relief*.74);
                    half grey=dot(rock,half3(.35,.55,.1));
                    half strata=lerp(.77,1.24,saturate(grain+.19*sin(q.y*14+3*grain)));
                    half3 stone=lerp(rock,grey.xxx,.72)*half3(1.04,1.08,1.16)*strata*1.49;
                    albedo=lerp(albedo,stone,face);
                    sampleData.a*=lerp(1,arm.r,face);
                    rough=lerp(rough,arm.g,face);
                }
                if(_Surface==6)
                {
                    float3 q=i.local*float3(.79,1.28,.46);
                    half3 grain=Rock(TEXTURE2D_ARGS(_Cliff,sampler_Cliff),q,w);
                    half3 arm=Rock(TEXTURE2D_ARGS(_CliffARM,sampler_Cliff),q,w);
                    half2 fiber=Rock(TEXTURE2D_ARGS(_CliffNormal,sampler_Cliff),q,w).xy*2-1;
                    half wood=saturate(10*(i.col.r-i.col.b));
                    half3 perturb=half3(0,fiber.y,fiber.x)*w.x+half3(fiber.x,0,fiber.y)*w.y+half3(fiber.x,fiber.y,0)*w.z;
                    n=normalize(n+wood*perturb*.36);
                    albedo*=lerp(1,clamp(.67+grain*1.7,.58,1.58),wood);
                    sampleData.a*=lerp(1,arm.r,wood);
                    rough=lerp(rough,arm.g,wood*.71);
                }
                AmbientOcclusionFactor ao=GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.pos),false);
                half3 hemi=lerp(half3(.16,.127,.106),half3(.38,.446,.50),n.y*.5+.5);
                half3 env=hemi*lerp(half3(.16,.237,.36),half3(1,1,1),day)*ao.indirectAmbientOcclusion*sampleData.a;
                half nl=dot(n,sun.direction);
                half3 direct=sun.color*sun.shadowAttenuation*ao.directAmbientOcclusion;
                half3 color=albedo*(env+direct*saturate(nl)*.83);
                half3 h=SafeNormalize(eye+sun.direction);
                half spec=pow(saturate(dot(n,h)),exp2(10-7*rough));
                color+=direct*saturate(nl)*spec*(1-rough)*.18;
                // Thin material approximation: a broad forward lobe on fleece and foliage.
                half forwardScatter=pow(saturate(dot(-eye,sun.direction)),3);
                half trans=saturate(.37-nl)*(.28+forwardScatter*1.27);
                color+=albedo*half3(1,.81,.49)*_Scatter*trans*sun.color*lerp(.28,1,sun.shadowAttenuation);
                float3 fire=_FireWorld.xyz-i.world;
                color+=_FireWorld.w*albedo*half3(1,.36,.088)*(.35+saturate(dot(n,SafeNormalize(fire))))/(1+dot(fire,fire));
                float3 lamp=_CabinLight.xyz-i.world;
                half indoor=saturate(1-dot(lamp,lamp)*.094);
                color+=_CabinLight.w*indoor*albedo*half3(1,.73,.46)*(.38+.61*saturate(dot(n,SafeNormalize(lamp))))/(1+.36*dot(lamp,lamp));
                float3 ray=i.world-_HeadOrigin.xyz;
                float along=dot(ray,_HeadAxis.xyz);
                float lateral=dot(ray,cross(half3(0,1,0),_HeadAxis.xyz));
                float2 cone=float2(max(0,abs(lateral)-.8)*.65,ray.y+.111*along);
                half spot=smoothstep(0,1,along)*saturate(1-dot(cone,cone)/(.45+.038*along*along));
                color+=albedo*half3(1,.84,.56)*_HeadOrigin.w*spot*spot*8*saturate(1-along/31);
                return half4(lerp(color,unity_FogColor.rgb,mist),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
