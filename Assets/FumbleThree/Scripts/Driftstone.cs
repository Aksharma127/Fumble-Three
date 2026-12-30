using System.Collections.Generic;
using UnityEngine;

namespace FumbleThree
{
    // A local volume, independent of the road height field. Positive density is rock.
    // Surface nets place one vertex in each crossing cell at the average edge intercept.
    [RequireComponent(typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider))]
    public sealed class Driftstone : MonoBehaviour
    {
        const int N=25;
        const float Step=.22f;
        const int Slice=N*N;
        const int Count=Slice*N;
        public int vein;
        public int mined {get;private set;}
        float[] field;
        int[] ids;
        Mesh mesh;
        readonly List<Vector3> verts=new();
        readonly List<int> faces=new();
        readonly List<Color32> tint=new();
        static readonly int[] Starts={0,N,Slice,N+Slice, 0,1,Slice,Slice+1, 0,1,N,N+1};
        static readonly int[] Axis={1,N,Slice};
        static Vector3 Grid(int i)=>new Vector3(i%N-12,i/N%N-6,i/Slice-12)*Step;
        public void Load(int edits)
        {
            if(!mesh)
            {
                mesh=new Mesh{name="Weather glass "+vein};
                mesh.MarkDynamic();
                GetComponent<MeshFilter>().sharedMesh=mesh;
                field=new float[Count];ids=new int[Count];
            }
            for(int i=0;i<Count;i++)
            {
                Vector3 p=Grid(i);
                float a=1.63f-Vector3.Scale(p-new Vector3(.25f,.85f,0),new Vector3(1.15f,.85f,1.04f)).magnitude;
                float b=1.46f-(p-new Vector3(-.78f,.1f,.27f)).magnitude;
                float ridges=Mathf.Sin(p.x*6.2f+p.z*2.3f+vein)*Mathf.Cos(p.y*4.87f-p.z*4)*.107f;
                field[i]=Mathf.Max(a,b)+ridges;
            }
            mined=0;
            for(int i=0;i<edits&&i<4;i++) Carve();
            Rebuild();
        }
        void Carve()
        {
            Vector3 c=new Vector3(mined%2==0?-.54f:.58f,mined<2?1.35f:.34f,mined<2?-.51f:.17f);
            for(int i=0;i<Count;i++)field[i]=Mathf.Min(field[i],(Grid(i)-c).magnitude-1.05f);
            mined++;
        }
        public bool Extract()
        {
            if(mined>=4) return false;
            Carve();Rebuild();
            return true;
        }
        void Rebuild()
        {
            verts.Clear();faces.Clear();tint.Clear();
            for(int z=0;z<N-1;z++)for(int y=0;y<N-1;y++)for(int x=0;x<N-1;x++)
            {
                int id=x+y*N+z*Slice;
                Vector3 sum=Vector3.zero;
                int count=0;
                for(int k=0;k<12;k++)
                {
                    int a=id+Starts[k],b=a+Axis[k/4];
                    if((field[a]>0)==(field[b]>0))continue;
                    sum+=Vector3.LerpUnclamped(Grid(a),Grid(b),field[a]/(field[a]-field[b]));
                    count++;
                }
                ids[id]=-1;
                if(count==0)continue;
                Vector3 v=sum/count;
                ids[id]=verts.Count;verts.Add(v);
                float band=Mathf.Abs(Mathf.Sin(4.4f*v.y+v.x-v.z*.73f));
                Color32 baseColor=new(59,70,76,255);
                tint.Add(mined==4?baseColor:(Color32)Color.Lerp(baseColor,new Color(.24f,.83f,.78f),Mathf.Pow(band,5)));
                if(x*y*z==0)continue;
                for(int axis=0;axis<3;axis++)
                {
                    if((field[id]>0)==(field[id+Axis[axis]]>0))continue;
                    int u=Axis[(axis+1)%3],w=Axis[(axis+2)%3];
                    if(field[id]<0)(u,w)=(w,u);
                    int a=ids[id],b=ids[id-u],c=ids[id-u-w],d=ids[id-w];
                    if(a<0||b<0||c<0||d<0)continue;
                    faces.Add(a);faces.Add(b);faces.Add(c);
                    faces.Add(c);faces.Add(d);faces.Add(a);
                }
            }
            mesh.Clear();
            mesh.SetVertices(verts);mesh.SetColors(tint);mesh.SetTriangles(faces,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            var collider=GetComponent<MeshCollider>();
            collider.sharedMesh=null;
            collider.sharedMesh=mesh;
        }
        void OnDestroy(){if(mesh)Destroy(mesh);}
    }
}
