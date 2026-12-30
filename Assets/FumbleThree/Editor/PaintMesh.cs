using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FumbleThree.Editor
{
    // Each part is one editable mesh with a painted vertex palette and one shared material.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    sealed class PaintMesh
    {
        readonly List<Vector3> verts = new();
        readonly List<Vector3> normals = new();
        readonly List<Color32> colors = new();
        readonly List<int> tris = new();
        readonly Transform root;
        readonly Material material;
        Matrix4x4 space = Matrix4x4.identity;
        Color32 ink;
        static readonly Dictionary<string, Color32> palette = new();
        public const string Folder = "Assets/FumbleThree/Art/Bellwater";

        public PaintMesh(Transform root, Material material)
        {
            this.root = root;
            this.material = material;
        }

        public static Color ColorOf(string hex)
        {
            if (!palette.TryGetValue(hex, out Color32 value))
            {
                if (!ColorUtility.TryParseHtmlString("#" + hex, out Color c))
                    throw new System.ArgumentException(hex);
                value = c;
                palette.Add(hex,value);
            }
            return value;
        }

        public void Origin(Vector3 pos, float yaw = 0)
        {
            space = Matrix4x4.TRS(pos, Quaternion.Euler(0,yaw,0),Vector3.one);
        }

        void Vertex(Vector3 p, Vector3 n)
        {
            verts.Add(space.MultiplyPoint3x4(p));
            normals.Add(space.MultiplyVector(n).normalized);
            colors.Add(ink);
        }
        void Tri(int a,int b,int c)
        {
            tris.Add(a); tris.Add(b); tris.Add(c);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            var n = Vector3.Cross(b-a,c-a).normalized;
            int i = verts.Count;
            Vertex(a,n); Vertex(b,n); Vertex(c,n); Vertex(d,n);
            Tri(i,i+1,i+2); Tri(i,i+2,i+3);
        }
        public void Triangle(Vector3 a,Vector3 b,Vector3 c,string col)
        {
            ink=ColorOf(col);
            int k=verts.Count;
            var n=Vector3.Cross(b-a,c-a).normalized;
            Vertex(a,n);Vertex(b,n);Vertex(c,n);
            Vertex(a,-n);Vertex(b,-n);Vertex(c,-n);
            Tri(k,k+1,k+2);Tri(k+3,k+5,k+4);
        }
        public void Blade(Vector3 p,Vector3 delta,float width,string col)
        {
            Triangle(p-Vector3.right*width,p+Vector3.right*width,p+delta,col);
        }
        // A folded blade with a soft outward normal. The tip is paler than the shaded base.
        public void Leaf(Vector3 basePoint,Vector3 span,float width,string lower,string upper)
        {
            Vector3 side=Vector3.Cross(span,Vector3.up).normalized*width;
            Vector3 n=Vector3.Lerp(Vector3.up,span.normalized,.31f).normalized;
            Vector3 mid=basePoint+span*.46f;
            int k=verts.Count;
            ink=ColorOf(lower);
            Vertex(basePoint,n);
            Vertex(mid-side,n-side.normalized*.28f);
            Vertex(mid+side,n+side.normalized*.28f);
            ink=ColorOf(upper);
            Vertex(mid+Vector3.up*width*.52f,n);
            Vertex(basePoint+span,n+span.normalized*.21f);
            void Two(int a,int b,int c){Tri(k+a,k+b,k+c);Tri(k+c,k+b,k+a);}
            Two(0,1,3);Two(3,1,4);Two(0,3,2);Two(3,4,2);
        }
        public void Sprig(Vector3 center,float length,float angle,float dip,string col,bool detailed)
        {
            var up=Vector3.up;
            var radial=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
            var across=Vector3.Cross(up,radial);
            var start=center+up*(length*.24f);
            var tip=center+(radial+up*dip)*length;
            ink=ColorOf(col);
            int baseIndex=verts.Count;
            Vertex(start,(up+radial*.12f).normalized);
            Vertex(tip,(radial+up*.33f).normalized);
            int count=detailed?7:3;
            for(int s=-1;s<=1;s+=2)
            {
                int previous=baseIndex;
                for(int j=0;j<count;j++)
                {
                    float along=.13f+.8f*j/count;
                    float width=(1.17f-along)*(j%2==0?.47f:.224f);
                    var mid=Vector3.Lerp(start,tip,along);
                    var p=mid+(s*width*across+radial*(j%2==0?.19f:.029f)-up*(.06f+width*.63f))*length;
                    int id=verts.Count;
                    Vertex(p,(radial*along+across*(s*.78f)+up*.32f).normalized);
                    if(j>0)
                    {
                        Tri(baseIndex,previous,id);Tri(baseIndex,id,previous);
                    }
                    previous=id;
                }
                Tri(baseIndex,previous,baseIndex+1);Tri(baseIndex,baseIndex+1,previous);
                int a=verts.Count;
                Vertex(Vector3.Lerp(start,tip,.41f)+across*(s*.058f*length)+up*(.116f*length),radial);
                Vertex(tip-up*(.13f*length),radial);
                Tri(a,a+1,baseIndex);Tri(a,baseIndex,a+1);
            }
        }
        public void Box(Vector3 p,Vector3 size,string col,Vector3 angles = default)
        {
            ink = ColorOf(col);
            var q = Quaternion.Euler(angles);
            Vector3 x = q*Vector3.right*size.x*.5f, y = q*Vector3.up*size.y*.5f, z = q*Vector3.forward*size.z*.5f;
            Face(p-x+y-z,p-x+y+z,p+x+y+z,p+x+y-z);
            Face(p-x-y-z,p+x-y-z,p+x-y+z,p-x-y+z);
            Face(p-x-y-z,p-x+y-z,p+x+y-z,p+x-y-z);
            Face(p-x-y+z,p+x-y+z,p+x+y+z,p-x+y+z);
            Face(p+x-y-z,p+x+y-z,p+x+y+z,p+x-y+z);
            Face(p-x-y-z,p-x-y+z,p-x+y+z,p-x+y-z);
        }

        // Radii rather than diameters. Use fewer rings on background silhouettes.
        public void Ball(Vector3 p,Vector3 radii,string col,int steps=16,Vector3 angles=default)
        {
            ink = ColorOf(col);
            var q = Quaternion.Euler(angles);
            int rings = steps / 2, start = verts.Count;
            for (int j = 0; j<=rings; j++)
            {
                float a = Mathf.PI*(j/(float)rings - .5f);
                for(int i=0;i<steps;i++)
                {
                    float b = i*2*Mathf.PI/steps;
                    var dir = new Vector3(Mathf.Sin(b)*Mathf.Cos(a),Mathf.Sin(a),Mathf.Cos(b)*Mathf.Cos(a));
                    var n = new Vector3(dir.x/radii.x,dir.y/radii.y,dir.z/radii.z);
                    Vertex(p + q*Vector3.Scale(dir,radii),q*n.normalized);
                    if(j==rings) continue;
                    int l = start+j*steps+i, r = start+j*steps+(i+1)%steps;
                    if (j>0) Tri(l,r,l+steps);
                    if (j<rings-1) Tri(l+steps,r,r+steps);
                }
            }
        }
        public void Rod(Vector3 a,Vector3 b,float r,string col,int sides=12,float end=-1)
        {
            ink = ColorOf(col);
            if(end<0) end = r;
            var up = (b-a).normalized;
            var x = Vector3.Cross(up,Mathf.Abs(up.y)>.9f?Vector3.forward:Vector3.up).normalized;
            var z = Vector3.Cross(x,up);
            Vector3 Ring(int index)
            {
                float t = index*2*Mathf.PI/sides;
                return x*Mathf.Sin(t)+z*Mathf.Cos(t);
            }
            for(int i=0; i<sides; i++)
            {
                var u = Ring(i);
                var v = Ring(i+1);
                Face(a+r*u,a+r*v,b+end*v,b+end*u);
                int k = verts.Count;
                Vertex(a,-up); Vertex(a+r*v,-up); Vertex(a+r*u,-up);
                Vertex(b,up); Vertex(b+end*u,up); Vertex(b+end*v,up);
                Tri(k,k+1,k+2); Tri(k+3,k+4,k+5);
            }
        }

        public void Hoop(Vector3 p,float radius,float tube,string col,Vector3 angles=default,int sides=32)
        {
            var q = Quaternion.Euler(angles);
            Vector3 At(int j) => p+q*new Vector3(Mathf.Cos(2*Mathf.PI*j/sides),0,Mathf.Sin(2*Mathf.PI*j/sides))*radius;
            for(int i=0;i<sides;i++) Rod(At(i),At(i+1),tube,col,6);
        }

        public Transform Bake(string name,Vector3 local = default)
        {
            string path = Folder+"/"+name+".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh = mesh == null;
            if (fresh) mesh = new Mesh {name = name};
            else mesh.Clear();
            mesh.indexFormat = verts.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(tris,0);
            mesh.RecalculateBounds();
            if (fresh) AssetDatabase.CreateAsset(mesh,path);
            else EditorUtility.SetDirty(mesh);
            var part = new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetParent(root,false);
            part.transform.localPosition = local;
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }
    }
}
