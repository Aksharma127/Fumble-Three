using UnityEngine;
using static UnityEngine.Vector3;
using Random = System.Random;
using static UnityEngine.Mathf;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static Random rng;
        static readonly FastNoiseLite Mountains=RidgeGenerator();
        static FastNoiseLite RidgeGenerator()
        {
            var noise=new FastNoiseLite(443);
            noise.SetFrequency(.0104f);
            noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
            noise.SetFractalType(FastNoiseLite.FractalType.Ridged);
            noise.SetFractalOctaves(5);
            return noise;
        }
        static float Range(float min,float max) => Lerp(min,max,(float)rng.NextDouble());
        static float Smooth(float a,float b,float x)=>SmoothStep(0,1,InverseLerp(a,b,x));

        static Color Mix(string a,string b,float v)=>Color.Lerp(PaintMesh.ColorOf(a),PaintMesh.ColorOf(b),v);
        static void Landscape(Transform parent,Bellwater g)
        {
            ReadElevation();
            const int n=Side;
            var mesh=new Mesh{ indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            var points=new Vector3[n*n];
            var colors=new Color32[n*n];
            var tris=new int[(n-1)*(n-1)*6];
            int tri=0;
            for(int j=0;j<n;j++) for(int i=0;i<n;i++)
            {
                float x=(i-384)*Scale,z=(j-384)*Scale;
                int k=i+j*n;
                float y=Relief(x,z,out float road,out float stop);
                points[k]=new(x,y,z);
                float noise=PerlinNoise(x*.087f+52,z*.087f+18);
                float dry=Smooth(60,440,-z)*.58f+Smooth(-5,-67,y)*.54f;
                Color land=Mix("3b5235","94a05a",noise);
                land=Color.Lerp(land,Mix("76583d","c5ad6d",noise),dry);
                land=Color.Lerp(land,Mix("544e44","999485",noise),Smooth(16,46,y));
                land=Color.Lerp(land,Mix("79634f","bea57f",noise),Smooth(-68,-77,y));
                float width=road+noise*.86f;
                if(Abs(x)<26 && z<10&&z> -32)width=Min(width,Abs(x)+.36f*Max(0,Abs(z)-6));
                land=Color.Lerp(land,Mix("a49776","79644c",noise),Smooth(18,8,stop));
                land=Color.Lerp(land,Mix("a89372","76634f",noise),Smooth(8.2f,4.8f,width));
                if(Max(Abs(x),Abs(z-21))>34)land=Color.Lerp(land,Mix("47484a","696762",noise),Smooth(6.2f,4.9f,width));
                colors[k]=land;
                if(i==n-1||j==n-1)continue;
                tris[tri++]=k;tris[tri++]=k+n;tris[tri++]=k+1;
                tris[tri++]=k+1;tris[tri++]=k+n;tris[tri++]=k+n+1;
            }
            field=points;
            mesh.vertices=points;mesh.colors32=colors;mesh.triangles=tris;mesh.RecalculateNormals();
            Save(ReliefMap(points,mesh.normals),"Road atlas");
            var terrain=Node("Bellwater highlands",parent).gameObject;
            terrain.AddComponent<MeshFilter>().sharedMesh=Save(mesh,"Highlands terrain");
            Chunks(terrain.transform,terrain.GetComponent<MeshFilter>().sharedMesh);
            terrain.AddComponent<MeshCollider>().sharedMesh=terrain.GetComponent<MeshFilter>().sharedMesh;
            var lake=new PaintMesh(parent,water);
            lake.Box(new(-70,-1.51f,21.5f),new(176,.12f,95),"ffffff");
            lake.Box(new(0,TrailAtlas.Ocean-.068f,0),new(5200,.12f,5200),"ffffff");
            var surface=lake.Bake("Lagoon");
            surface.gameObject.layer=4;
            var mirror=g.view.gameObject.AddComponent<LakeMirror>();
            mirror.source=g.view;
            mirror.lake=surface.GetComponent<MeshRenderer>();
            mirror.lake.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var camp=Node("Bell pier",parent,new(0,0,-1));
            var station=Node("North head",parent,new(0,0,44));
            Camp(camp);Station(station);
            Forest(parent,points,n);
            Roadside(parent);
        }

        static void Fir(PaintMesh m,Vector3 p,float h)
        {
            m.Rod(p-up*.98f,p+up*h*.992f,h*.019f,"544032",7,.024f);
            float start=Range(.1f,.28f),turn=Range(0,6),spread=Range(.168f,.246f);
            bool slate=Range(0,1)<.36f;
            for(int i=0;i<9;i++)
            {
                float f=i/9f;
                float extent=h*spread*(1-.8f*f);
                int count=i<5?8:7;
                var q=p+up*(start+(.99f-start)*f)*h;
                string tone=i<2?(slate?"223b35":"243929"):i<6?(slate?"385447":"40583a"):(slate?"607763":"637554");
                for(int j=0;j<count;j++)
                {
                    var dir=turn+PI*2*j/count+Range(-.145f,.145f);
                    m.Sprig(q+up*Range(-.018f,.019f)*h,extent*Range(.71f,1.19f),dir,Range(-.29f,.017f)+.45f*f*f,
                        j%5==1?(slate?"455e58":"516a42"):tone,i<6);
                }
                turn+=2.4f;
            }
            for(int i=0;i<9;i++)
            {
                float r=h*(.062f-i*.0042f);
                m.Sprig(p+up*(h*(.86f+i*.015f)),r,turn+2.4f*i,.348f,"546749",false);
            }
        }
        static void Roadside(Transform parent)
        {
            var m=new PaintMesh(parent,paint);
            void Lane(Vector3[] route)
            {
                for(int i=1;i<route.Length;i++)
                {
                    var a=route[i-1];var v=route[i]-a;
                    Vector3 p=a+v*.5f;
                    if(p.magnitude<40)continue;
                    var rightward=Vector3.Cross(up,v.normalized).normalized;
                    if(i%2==0)
                    {
                        var from=p-v.normalized*1.59f;var to=p+v.normalized*1.59f;
                        from.y=GroundY(from.x,from.z)+.059f;to.y=GroundY(to.x,to.z)+.059f;
                        m.Origin(zero);
                        Vector3 n=rightward*.087f;
                        m.Triangle(from-n,to-n,to+n,"dbc88d");m.Triangle(from-n,to+n,from+n,"dbc88d");
                    }
                    if(i%3==0)for(int s=-1;s<=1;s+=2)
                    {
                        Vector3 side=p+rightward*(s*6.45f);
                        side.y=GroundY(side.x,side.z);
                        m.Origin(side,Quaternion.LookRotation(v).eulerAngles.y);
                        m.Box(new(0,.405f,0),new(.115f,.895f,.114f),"795943");
                        m.Box(new(0,.754f,0),new(.125f,.146f,.124f),"f4d8ab");
                    }
                }
            }
            Lane(TrailAtlas.Main);Lane(TrailAtlas.North);Lane(TrailAtlas.East);
            for(int i=0;i<TrailAtlas.Stops.Length;i++)
            {
                var q=TrailAtlas.Stops[i];
                Vector3 p=new(q.x,GroundY(q.x,q.y),q.y);
                m.Origin(p);
                string roof=i%2==0?"873f2d":"3b544c";
                var wall=i==2?"756957":"78563c";
                m.Box(new(0,1.51f,0),new(6,3.02f,4.2f),wall);
                Ground(parent,TrailAtlas.Labels[i],p+up*1.6f,new(6,3.2f,4.2f));
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(new(0,3.8f,s*1.27f),new(7,.22f,3.07f),roof,new(s*31,0,0));
                    m.Box(new(1.76f*s,1.6f,-2.14f),new(1.45f,1.33f,.089f),"b49963");
                    m.Box(new(1.76f*s,1.6f,-2.2f),new(.08f,1.39f,.057f),"352c24");
                    m.Triangle(new(s*3,3,-2.1f),new(s*3,3,2.1f),new(s*3,4.55f,0),wall);
                }
                m.Box(new(0,1.08f,-2.14f),new(1.21f,2.16f,.123f),"342d25");
                m.Box(new(1.7f,4.21f,.79f),new(.6f,2.02f,.66f),"6a554c");
                m.Rod(new(-4,0,0),new(-4,8,0),.097f,"6b5744",8);
                m.Triangle(new(-4,7.8f,0),new(-4,6.45f,0),new(-1.59f,7.19f,0),"cd773e");
                if(i==2)for(int side=-1;side<=1;side+=2)
                {
                    m.Rod(new(side*3,0,3),new(side*1.8f,11,3),.22f,wall);
                    m.Box(new(0,11,3),new(6,.34f,4.3f),wall);
                    m.Box(new(0,12.4f,3),new(4,2.56f,3.9f),"3b4947");
                    m.Box(new(0,13.88f,3),new(5,.29f,4.8f),roof);
                }
            }
            m.Bake("Trail posts and mountain huts");
        }

        static void Crossings(Transform parent, Bellwater game)
        {
            var bridge = Node("Wind bridge",parent,new(0,0,22));
            game.bridge=bridge;
            Ground(parent,"North landing",new(0,-.32f,35.4f),new(5.5f,.635f,3));
            var m = new PaintMesh(bridge,paint);
            for(int i=0;i<24;i++)
            {
                float z = i-11.5f;
                m.Box(new(0,-.14f,z),new(5.4f,.28f,.98f),i%2==0?"806248":"957250");
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(new(2.45f*s,.005f,z),new(.22f,.02f,.98f),i%3==0?"baa283":"584b3d");
                    if(i%3==0) m.Rod(new(2.63f*s,-.7f,z),new(2.63f*s,.39f,z),.132f,Leather);
                }
            }
            m.Bake("Wind bridge - planks");
            Ground(bridge,"Bridge deck",new(0,-.25f,0),new(5.4f,.5f,24));
            var road=Node("East road",parent);
            m=new PaintMesh(road,paint);
            Vector3[] points={new(11,0,3),new(18,0,3),new(24,0,9),new(24,0,32),new(18,0,40),new(11,0,40)};
            var power = new PaintMesh(road,glow);
            for(int i=1;i<points.Length;i++)
            {
                Vector3 a=points[i-1], b=points[i], c=(a+b)/2;
                float length=(b-a).magnitude;
                float angle=Quaternion.LookRotation(b-a).eulerAngles.y;
                m.Origin(c,angle);
                power.Origin(c,angle);
                m.Box(new(0,-.27f,0),new(6.8f,.57f,length+2),"4e5354");
                for(float z=-length/2+1;z<length/2;z+=2.5f)
                {
                    m.Box(new(0,.021f,z),new(.135f,.02f,1.32f),Cream);
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Box(new(3.1f*s,.024f,z),new(.34f,.028f,2.36f),z%5>0?"bba174":"c7b791");
                        power.Box(new(2.66f*s,.045f,z),new(.15f,.04f,2.18f),"70fff3");
                        m.Rod(new(2.7f*s,-2.3f,z),new(2.7f*s,-.51f,z),.32f,"734145",8);
                    }
                }
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(new(s*3.39f,.235f,0),new(.2f,.46f,length-.98f),"725c45");
                    Ground(road,"Safety rail",c+Quaternion.Euler(0,angle,0)*new Vector3(3.39f*s,.31f,0),new(.2f,.67f,length-.98f),angle);
                }
                Ground(road,"Asphalt",c-up*.26f,new(6.8f,.55f,length+2),angle);
            }
            m.Bake("East road - trestles");
            game.lanePower=power.Bake("East road - live stripes").gameObject;
            game.lanePower.SetActive(false);
        }
    }
}
