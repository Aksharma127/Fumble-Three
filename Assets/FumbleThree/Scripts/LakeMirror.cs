using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FumbleThree
{
    // Mirror the view in the horizontal plane. Flipping camera up as well preserves
    // handedness, so rendering never needs to modify the global face culling state.
    public sealed class LakeMirror : MonoBehaviour
    {
        public Camera source;
        public Renderer lake;
        public float level=-1.45f;
        public int maxWidth=896;
        Camera mirror;
        RenderTexture buffer;
        readonly UniversalRenderPipeline.SingleCameraRequest request=new();
        Vector3 lastPosition;
        Quaternion lastRotation;
        int lastFrame=-100;

        void Start()
        {
            mirror=new GameObject("Lake reflection camera",typeof(Camera)).GetComponent<Camera>();
            mirror.enabled=false;
            mirror.transform.SetParent(transform,false);
            var options=mirror.GetUniversalAdditionalCameraData();
            options.renderShadows=false;
            options.renderPostProcessing=false;
            options.requiresColorTexture=false;
            options.requiresDepthTexture=false;
        }
        void LateUpdate()
        {
            if(!source||!mirror||!lake) return;
            var eye=source.transform.position;
            level=eye.y> -1.45f && Mathf.Abs(eye.x+70)<260 && Mathf.Abs(eye.z-21)<216?-1.45f:TrailAtlas.Ocean;
            if(eye.y<level)return;
            Vector3 p=source.transform.position;
            Quaternion q=source.transform.rotation;
            if(Time.frameCount-lastFrame<(Application.isMobilePlatform?4:2) &&
               Vector3.Distance(p,lastPosition)<.25f && Quaternion.Angle(q,lastRotation)<1.5f) return;
            if(level==TrailAtlas.Ocean&&p.y>0){Shader.SetGlobalFloat("_LakeReady",0);return;}
            Shader.SetGlobalFloat("_LakeLevel",level);
            int width=Mathf.Clamp(source.pixelWidth/2,256,Application.isMobilePlatform?480:maxWidth);
            int height=Mathf.Max(128,Mathf.RoundToInt(width/source.aspect));
            if(!buffer||buffer.width!=width||buffer.height!=height)
            {
                if(buffer) {buffer.Release();Destroy(buffer);}
                buffer=new RenderTexture(width,height,24,RenderTextureFormat.DefaultHDR)
                    {name="Bellwater planar reflection",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                buffer.Create();
                request.destination=buffer;
            }
            lastFrame=Time.frameCount;
            lastPosition=p;lastRotation=q;
            mirror.CopyFrom(source);
            mirror.enabled=false;
            mirror.cullingMask=source.cullingMask & ~(1<<lake.gameObject.layer);

            p.y=2*level-p.y;
            mirror.transform.SetPositionAndRotation(p,Quaternion.LookRotation(
                Vector3.Reflect(q*Vector3.forward,Vector3.up),-Vector3.Reflect(q*Vector3.up,Vector3.up)));
            mirror.ResetWorldToCameraMatrix();
            mirror.aspect=source.aspect;
            mirror.ResetProjectionMatrix();
            var m=mirror.worldToCameraMatrix;
            var normal=m.MultiplyVector(Vector3.up).normalized;
            var origin=m.MultiplyPoint(Vector3.up*(level+.015f));
            mirror.projectionMatrix=mirror.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,origin)));
            RenderPipeline.SubmitRenderRequest(mirror,request);
            Shader.SetGlobalMatrix("_LakeVP",GL.GetGPUProjectionMatrix(mirror.projectionMatrix,false)*m);
            Shader.SetGlobalTexture("_LakeReflection",buffer);
            Shader.SetGlobalFloat("_LakeReady",1);
        }
        void OnDisable()
        {
            Shader.SetGlobalFloat("_LakeReady",0);
            if(buffer) {buffer.Release();Destroy(buffer);buffer=null;}
        }
    }
}
