using UnityEngine;
using UnityEngine.Rendering;

namespace FumbleThree
{
    // Instance one species at a time. The same draw lists feed the main and water cameras.
    [DefaultExecutionOrder(50)]
    public sealed class IslandGroves : MonoBehaviour
    {
        [System.Serializable] public struct Plant
        {
            public Vector3 position;
            public float size, yaw;
        }
        [System.Serializable] public sealed class Species
        {
            public Mesh near,far;
            public Material material;
            public Plant[] plants;
            public float detailRange,range;
            [System.NonSerialized] public Matrix4x4[] transforms;
        }
        public Species[] species;
        public Camera viewer;
        readonly Matrix4x4[] fine=new Matrix4x4[480],simple=new Matrix4x4[480];
        void Awake()
        {
            foreach(var set in species)
            {
                set.transforms=new Matrix4x4[set.plants.Length];
                for(int i=0;i<set.plants.Length;i++)
                {
                    var p=set.plants[i];
                    set.transforms[i]=Matrix4x4.TRS(p.position,Quaternion.Euler(0,p.yaw,0),Vector3.one*p.size);
                }
            }
        }
        void LateUpdate()
        {
            var eye=viewer.transform.position;
            var gaze=viewer.transform.forward;
            gaze.y=0;
            foreach(var set in species)
            {
                int n=0,f=0;
                float range=set.range*set.range,cut=set.detailRange*set.detailRange;
                var parameters=new RenderParams(set.material){
                    shadowCastingMode=ShadowCastingMode.On,receiveShadows=true,
                    lightProbeUsage=LightProbeUsage.Off,motionVectorMode=MotionVectorGenerationMode.ForceNoMotion};
                var farParams=parameters;
                farParams.shadowCastingMode=ShadowCastingMode.Off;
                for(int i=0;i<set.plants.Length;i++)
                {
                    Vector3 v=set.plants[i].position-eye;
                    float d=v.sqrMagnitude;
                    if(d>range || (gaze.sqrMagnitude>.65f && Vector3.Dot(v,gaze)<-35))continue;
                    if(d<cut)
                    {
                        fine[n++]=set.transforms[i];
                        if(n==fine.Length){Graphics.RenderMeshInstanced(parameters,set.near,0,fine,n);n=0;}
                    }
                    else if(set.far)
                    {
                        simple[f++]=set.transforms[i];
                        if(f==simple.Length){Graphics.RenderMeshInstanced(farParams,set.far,0,simple,f);f=0;}
                    }
                }
                if(n>0)Graphics.RenderMeshInstanced(parameters,set.near,0,fine,n);
                if(f>0)Graphics.RenderMeshInstanced(farParams,set.far,0,simple,f);
            }
        }
    }
}
