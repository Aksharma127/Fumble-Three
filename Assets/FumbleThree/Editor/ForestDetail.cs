using UnityEngine;
using UnityEditor;
using static UnityEngine.Vector3;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static ParticleSystem SurfaceParticles(Bellwater g,bool flame)
        {
            string path=PaintMesh.Folder+"/Soft particles.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material)
            {
                material=new Material(Shader.Find("FumbleThree/Drift"));
                AssetDatabase.CreateAsset(material,path);
            }
            var root=flame?g.camp.hearth:g.transform;
            var system=Node(flame?"Floating embers":"Sunlit pollen",root,up*(flame?.28f:1.66f)).gameObject.AddComponent<ParticleSystem>();
            system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=system.main;
            main.loop=true;main.playOnAwake=true;
            main.startLifetime=flame?new ParticleSystem.MinMaxCurve(.44f,1.31f):new ParticleSystem.MinMaxCurve(3,7);
            main.startSpeed=flame?new ParticleSystem.MinMaxCurve(.67f,1.76f):new ParticleSystem.MinMaxCurve(.05f,.21f);
            main.startSize=flame?new ParticleSystem.MinMaxCurve(.041f,.295f):new ParticleSystem.MinMaxCurve(.024f,.076f);
            main.startColor=flame?new Color(1,.42f,.09f,.95f):new Color(1,.9f,.64f,.45f);
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.maxParticles=flame?104:176;
            var shape=system.shape;
            shape.shapeType=flame?ParticleSystemShapeType.Cone:ParticleSystemShapeType.Sphere;
            shape.rotation=new Vector3(-90,0,0);
            shape.angle=16;shape.radius=flame?.34f:8;
            var emission=system.emission;emission.rateOverTime=flame?83:27;
            var noise=system.noise;noise.enabled=true;noise.strength=flame?.41f:.16f;noise.frequency=.64f;noise.scrollSpeed=.34f;
            var size=system.sizeOverLifetime;size.enabled=true;
            size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,0),new Keyframe(.18f,1),new Keyframe(1,0)));
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;
            return system;
        }

        static void Detail(Transform root,Renderer close,Renderer distant,float transition,float end)
        {
            var lod=root.gameObject.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(transition,new[]{close}),new LOD(end,new[]{distant})});
            lod.RecalculateBounds();
        }

        // Boundary vertices are kept at full density in both LODs. Adjacent tiles
        // can change detail independently without opening a crack at their seam.
        static void Chunks(Transform parent,Mesh mesh)
        {
            var vertices=mesh.vertices;
            var normals=mesh.normals;
            var palette=mesh.colors32;
            const int side=48, stride=Side;
            for(int j=0;j<16;j++)for(int i=0;i<16;i++)
            {
                bool land=false;
                for(int y=0;y<=side&&!land;y++) for(int x=0;x<=side;x++)
                    if(vertices[(i*side+x)+(j*side+y)*stride].y>TrailAtlas.Ocean){land=true;break;}
                if(!land)continue;
                var root=Node($"Ground {i},{j}",parent);
                Renderer Make(int skip)
                {
                    var m=new Mesh();
                    var v=new System.Collections.Generic.List<Vector3>();
                    var n=new System.Collections.Generic.List<Vector3>();
                    var c=new System.Collections.Generic.List<Color32>();
                    var tri=new System.Collections.Generic.List<int>();
                    int[] ids=new int[(side+1)*(side+1)];
                    int Index(int x,int z)
                    {
                        int local=x+z*(side+1);
                        if(ids[local]!=0) return ids[local]-1;
                        int a=(x+i*side)+(z+j*side)*stride;
                        v.Add(vertices[a]);n.Add(normals[a]);c.Add(palette[a]);
                        ids[local]=v.Count;
                        return v.Count-1;
                    }
                    void Add(int a,int b,int d){tri.Add(a);tri.Add(b);tri.Add(d);}
                    for(int z=0;z<side;z+=skip) for(int x=0;x<side;x+=skip)
                    {
                        int a=Index(x,z),b=Index(x,z+skip),d=Index(x+skip,z+skip),e=Index(x+skip,z);
                        if(skip==1 || (x>0&&z>0&&x<side-skip&&z<side-skip))
                        { Add(a,b,e);Add(e,b,d); continue; }
                        int mid=Index(x+1,z+1);
                        void Edge(int p,int q,int r)
                        {
                            if(r==-1) Add(p,q,mid);else {Add(p,r,mid);Add(r,q,mid);}
                        }
                        Edge(a,b,x==0?Index(x,z+1):-1);
                        Edge(b,d,z==side-skip?Index(x+1,z+2):-1);
                        Edge(d,e,x==side-skip?Index(x+2,z+1):-1);
                        Edge(e,a,z==0?Index(x+1,z):-1);
                    }
                    m.SetVertices(v);m.SetNormals(n);m.SetColors(c);m.SetTriangles(tri,0);
                    var t=Node(skip==1?"Near":"Far",root).gameObject;
                    t.AddComponent<MeshFilter>().sharedMesh=Save(m,$"Highlands {i}-{j} LOD{skip-1}");
                    var r=t.AddComponent<MeshRenderer>();r.sharedMaterial=soil;return r;
                }
                Detail(root,Make(1),Make(2),.42f,.008f);
            }
        }
    }
}
