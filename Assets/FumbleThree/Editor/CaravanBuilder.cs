using UnityEngine;
using static UnityEngine.Vector3;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        const string ForestGreen="305749",Canvas="d0b17e",Copper="a45530",Steel="393e3f",Glass="233c45";
        static void Camper(Transform root)
        {
            var t=Node("Trail bus",root,new(-5.6f,.04f,5.1f));
            var body=current.truck=t.gameObject.AddComponent<CharacterController>();
            body.radius=1.16f;body.height=2.65f;body.center=up*1.337f;
            body.skinWidth=.052f;body.minMoveDistance=0;body.stepOffset=.28f;
            var m=new PaintMesh(t,paint);
            m.Box(new(0,.53f,0),new(2.34f,.218f,5.94f),Steel);
            for(int side=-1;side<=1;side+=2)
            {
                m.Box(new(0,1.083f,side*2.961f),new(2.433f,.96f,.12f),ForestGreen);
                m.Box(new(side*1.173f,1.082f,0),new(.086f,.96f,5.98f),ForestGreen);
                m.Box(new(side*1.166f,1.627f,0),new(.09f,.134f,6.01f),"e2cfaa");
                m.Box(new(side*1.166f,2.551f,0),new(.09f,.129f,6.01f),"e2cfaa");
                m.Box(new(0,2.551f,side*2.964f),new(2.41f,.129f,.1f),"e2cfaa");
                for(int end=-1;end<=1;end+=2)
                    m.Box(new(side*1.136f,2.073f,end*2.937f),new(.141f,.938f,.159f),"d7c399");
            }
            m.Box(new(0,2.06f,3.04f),new(.057f,.91f,.04f),"c2b496");
            m.Box(new(0,1.027f,3.04f),new(1.26f,.45f,.05f),Steel);
            for(int i=0;i<5;i++)m.Box(new(0,.87f+i*.079f,3.076f),new(1.22f,.033f,.02f),"969183");
            m.Box(new(0,1.457f,-3.03f),new(.034f,2.05f,.039f),Steel);
            m.Box(new(0,.81f,-3.09f),new(.66f,.181f,.077f),Canvas);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(new(0,.64f,s*3.044f),new(2.57f,.21f,.183f),Steel);
                m.Box(new(s*.57f,1.609f,-2.982f),new(1.11f,.112f,.072f),"ddcaac");
                m.Box(new(s*1.226f,1.47f,0),new(.05f,.079f,6.02f),"c69862");


                m.Box(new(s*1.23f,1.364f,0),new(.024f,.036f,6.02f),Canvas);
                m.Box(new(s*1.228f,.762f,0),new(.027f,.052f,6.02f),Copper);
                // A sun rising behind three folded peaks, painted on both sides.
                m.Rod(new(s*1.219f,1.124f,-.44f),new(s*1.24f,1.124f,-.44f),.205f,"e8a446",24);
                for(int i=0;i<3;i++)
                {
                    float z=-.82f+i*.68f,x=s*(1.255f+i*.008f);
                    m.Triangle(new(x,.795f,z-.57f),new(x,.795f,z+.55f),new(x,i==1?1.31f:1.15f,z+.07f),i==1?"d1bd8e":"88a58f");
                    m.Triangle(new(x+s*.002f,.795f,z+.07f),new(x+s*.002f,.795f,z+.55f),new(x+s*.002f,i==1?1.31f:1.15f,z+.07f),"54766a");
                }
                for(int i=0;i<5;i++) m.Box(new(s*1.232f,1.075f+i*.056f,-2.569f),new(.025f,.025f,.533f),Steel);
                m.Box(new(s*1.238f,1.19f,2.44f),new(.059f,.04f,.218f),Canvas);

                m.Box(new(s*1.047f,1.12f,-3.04f),new(.177f,.383f,.051f),"962e1e");
                m.Box(new(s*1.047f,1.28f,-3.07f),new(.17f,.093f,.012f),"ec953c");
                m.Rod(new(s*.876f,1.083f,3.01f),new(s*.876f,1.083f,3.091f),.205f,Steel,16);
                m.Rod(new(s*.876f,1.083f,3.084f),new(s*.876f,1.083f,3.107f),.161f,"ffe1a4",20);
                m.Rod(new(s*1.17f,1.92f,2.52f),new(s*1.48f,2.13f,2.56f),.035f,Steel);
                m.Box(new(s*1.48f,2.19f,2.56f),new(.2f,.34f,.114f),Steel);
                m.Box(new(s*1.22f,1.066f,1.44f),new(.05f,.87f,.036f),Steel);
                for(int j=0;j<5;j++)
                {
                    float z=-2.33f+1.165f*j;
                    for(int edge=-1;edge<=1;edge+=2)
                    {
                        m.Box(new(s*1.197f,2.096f,z+.532f*edge),new(.071f,.849f,.113f),"d8c8a5");
                        m.Box(new(s*1.222f,2.096f,z+.493f*edge),new(.056f,.826f,.046f),Steel);
                        m.Box(new(s*1.207f,2.096f+.389f*edge,z),new(.073f,.055f,.986f),Steel);
                    }
                    m.Box(new(s*1.254f,2.249f,z),new(.019f,.034f,.99f),Steel);

                }
                for(int j=0;j<2;j++)
                    m.Box(new(s*1.232f,1.405f,j==0?.9f:2.21f),new(.05f,.064f,.193f),Steel);
            }
            CoachExterior(m);
            for(int s=-1;s<=1;s+=2)
                m.Box(new(-.71f+.189f*s,1.91f,-3.132f),new(.05f,2.15f,.062f),Steel);
            for(int j=0;j<7;j++)m.Box(new(-.71f,1+j*.29f,-3.133f),new(.4f,.043f,.04f),Steel);
            m.Rod(new(.42f,1.47f,-3.009f),new(.42f,1.47f,-3.27f),.482f,"28282a",22);
            m.Rod(new(.42f,1.47f,-3.27f),new(.42f,1.47f,-3.29f),.278f,"a09885",20);
            current.chassis=m.Bake("Spruce and ivory coach");
            Furnish(root);
            current.tires=new Transform[4];
            for(int i=0;i<4;i++)
            {
                float s=i%2==0?-1:1;
                var tire=new PaintMesh(t,paint);
                tire.Rod(left*.199f,right*.199f,.505f,"252629",24);
                for(int r=0;r<28;r++)
                {
                    var axis=Quaternion.Euler(360f*r/28,0,0);
                    tire.Box(axis*up*.501f,new(.379f,.025f,.045f),"363435",new(360f*r/28,0,0));
                }
                tire.Rod(left*.21f,right*.21f,.311f,"777264",20);
                tire.Rod(left*.23f,right*.23f,.208f,Steel,20);
                tire.Rod(left*.244f,right*.244f,.115f,"c1ac84",16);
                for(int j=0;j<6;j++)
                {
                    var p=Quaternion.Euler(60*j,0,0)*up*.163f;
                    tire.Rod(p+left*.24f,p+right*.24f,.024f,"b3aa94",6);
                }
                current.tires[i]=tire.Bake("Wheel "+i,new(1.126f*s,.499f,i<2?1.9f:-1.9f));
            }
        }

        static void Outfit(Transform root)
        {
            var kit=current.camp=root.gameObject.AddComponent<TravellingCamp>();
            kit.atlas=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(PaintMesh.Folder+"/Road atlas.asset");
            var t=current.cabin.roof;
            var rack=new PaintMesh(t,fabric);
            rack.Rod(new(-.81f,3.168f,-2.03f),new(.81f,3.168f,-2.03f),.247f,Canvas,16);
            for(int s=-1;s<=1;s+=2)
            {
                rack.Rod(new(s*.613f,3.168f,-2.03f),new(s*.701f,3.168f,-2.03f),.256f,Leather,16);
                rack.Box(new(s*.522f,3.16f,-.644f),new(.84f,.51f,1.37f),s>0?Copper:"766449");
                rack.Box(new(s*.522f,3.396f,-.644f),new(.872f,.094f,1.416f),"725031");
                rack.Box(new(s*.522f,3.19f,-.644f),new(.087f,.531f,1.426f),Steel);
            }
            kit.packed=rack.Bake("Rolled tent and panniers").gameObject;
            var solar=new PaintMesh(t,paint);
            solar.Box(new(0,2.985f,1.135f),new(2.095f,.078f,1.475f),"1b3546");
            for(int i=-4;i<=4;i++)
                solar.Box(new(i*.252f,3.03f,1.135f),new(.02f,.023f,1.46f),"879b9d");
            for(int i=-3;i<=3;i++)
                solar.Box(new(0,3.034f,1.135f+i*.232f),new(2.08f,.023f,.016f),"879b9d");
            kit.panel=solar.Bake("Salvaged solar cells").gameObject;
            kit.panel.SetActive(false);
            var site=Node("Portable campsite",root);
            kit.site=site;

            var tent=new PaintMesh(site,fabric);
            for(int s=-1;s<=1;s+=2)
            {
                tent.Box(new(.68f*s,.978f,0),new(.066f,2.376f,3.31f),s>0?"c0a074":"b6915d",new(0,0,35*s));
                tent.Triangle(new(0,1.96f,1.56f),new(-1.35f,.04f,1.56f),new(1.35f,.04f,1.56f),"957449");
                tent.Triangle(new(0,1.96f,-1.56f),new(s*1.35f,.04f,-1.56f),new(s*.78f,.04f,-1.56f),"8d6d42");
                tent.Rod(new(0,1.976f,s*1.71f),new(0,.033f,s*2.24f),.019f,"e4ce93",6);
                tent.Rod(new(0,0,s*1.648f),new(0,2.104f,s*1.648f),.039f,Leather,8);
            }
            tent.Box(new(0,.061f,0),new(2.764f,.131f,3.13f),"514738");
            tent.Box(new(0,.159f,0),new(1.25f,.132f,2.22f),"525f49");
            tent.Rod(new(-.626f,.291f,.85f),new(.626f,.291f,.85f),.235f,"746549");
            tent.Bake("Oiled canvas ridge tent");
            var veranda=new PaintMesh(site,fabric);
            var bulbs=new PaintMesh(site,glow);
            // Short striped rain fly, two folding chairs and a catenary of warm bulbs.
            for(int i=0;i<9;i++)
                veranda.Box(new(2.53f,2.38f,-1.723f+i*.408f),new(2.89f,.04f,.409f),i%2==0?"b26337":"d8c396",new(0,0,-6));
            for(int side=-1;side<=1;side+=2)
            {
                veranda.Rod(new(3.93f,0,1.76f*side-.09f),new(3.93f,2.27f,1.76f*side-.09f),.044f,Steel);
                veranda.Rod(new(1.12f,0,1.76f*side-.09f),new(1.12f,2.55f,1.76f*side-.09f),.044f,Steel);
                veranda.Origin(new(side*1.52f,0,-3.76f),-90*side);
                veranda.Box(new(0,.47f,0),new(.74f,.062f,.72f),side<0?ForestGreen:Copper);
                veranda.Box(new(0,.786f,-.369f),new(.748f,.71f,.071f),side<0?ForestGreen:Copper,new(-9,0,0));
                for(int v=-1;v<=1;v+=2)
                {
                    veranda.Rod(new(.322f*v,0,.32f),new(.322f*v,.54f,-.353f),.033f,Steel,7);
                    veranda.Rod(new(.322f*v,0,-.31f),new(.322f*v,.54f,.33f),.033f,Steel,7);
                }
                veranda.Origin(zero);
            }
            Vector3 last=new(-1.91f,2.56f,-1.88f);
            veranda.Rod(new(-1.91f,0,-1.88f),last,.039f,Leather);
            for(int i=1;i<=13;i++)
            {
                float u=i/13f;
                var p=new Vector3(-1.91f+u*5.85f,2.56f-.34f*u-.56f*Mathf.Sin(Mathf.PI*u),-1.88f);
                veranda.Rod(last,p,.014f,Steel,5);
                bulbs.Ball(p+down*.06f,new(.055f,.091f,.055f),"ffd492",10);
                last=p;
            }
            veranda.Bake("Field kitchen and chairs");
            bulbs.Bake("Camp lantern string");
            var hearth=new PaintMesh(site,paint);
            for(int j=0;j<10;j++)
                hearth.Ball(Quaternion.Euler(0,j*36,0)*forward*.63f+up*.112f,new(.223f,.171f,.222f),j%2==0?"767066":"58584f",10);
            for(int j=0;j<5;j++)hearth.Rod(Quaternion.Euler(0,j*72,0)*forward*.481f+up*.154f,up*.558f,.105f,"73452a",8);
            kit.hearth=hearth.Bake("River stone fire",new(0,0,-3.74f));
            var coals=new PaintMesh(kit.hearth,glow);
            for(int j=0;j<7;j++)
                coals.Ball(Quaternion.Euler(0,j*51,0)*forward*.3f+up*.21f,new(.154f,.106f,.148f),"fc7324",10);
            coals.Bake("Hot coals");
            var bench=new PaintMesh(site,oak);
            for(int s=-1;s<=1;s+=2)
            {
                for(int v=-1;v<=1;v+=2)
                    bench.Box(new(s*.861f,.445f,v*.381f),new(.122f,.942f,.12f),Steel);
                bench.Box(new(0,.923f,.249f*s),new(2.24f,.132f,.48f),"896043");
            }
            bench.Box(new(-.419f,1.13f,0),new(.69f,.3f,.44f),"814632");
            bench.Box(new(-.419f,1.28f,0),new(.702f,.08f,.451f),Steel);
            bench.Rod(new(.5f,1,0),new(.5f,1.36f,0),.114f,Gold);
            kit.table=bench.Bake("Foldout workbench",new(2.56f,0,-.335f));
            site.gameObject.SetActive(false);
            var supplies=Node("Salvage",root);
            kit.stashes=new Transform[TrailAtlas.Stops.Length+2];
            for(int i=0;i<kit.stashes.Length;i++)
            {
                var p=i==0?new Vector2(5,1):i==1?new Vector2(5,43):TrailAtlas.Stops[i-2]+new Vector2(0,-4.6f);
                var box=new PaintMesh(supplies,paint);
                for(int j=0;j<4;j++)
                {
                    var a=new Vector3(j*.274f-.45f,.17f,0);
                    box.Rod(a+forward*.81f,a-forward*.81f,.165f,Leather,10);
                    box.Rod(a-forward*.802f,a-forward*.83f,.126f,Canvas,10);
                }
                box.Box(new(0,.625f,0),new(1.04f,.644f,1.13f),"9c5d32");
                box.Box(new(0,.953f,0),new(1.117f,.08f,1.175f),Steel);
                for(int s=-1;s<=1;s+=2)box.Box(new(.306f*s,.658f,0),new(.074f,.721f,1.193f),Canvas);
                box.Box(new(0,.672f,-.582f),new(.29f,.28f,.054f),"dfad5d",new(0,0,45));
                kit.stashes[i]=box.Bake("Supply cache "+i,new(p.x,GroundY(p.x,p.y),p.y));
            }
            kit.seams=new Driftstone[kit.stashes.Length];
            for(int i=0;i<kit.seams.Length;i++)
            {
                var p=kit.stashes[i].position+new Vector3(4.4f,0,1.23f);
                if(i==0)p=new Vector3(8,0,.34f);
                p.y=GroundY(p.x,p.z);
                var vein=Node("Weather glass "+i,supplies,p).gameObject.AddComponent<Driftstone>();
                vein.vein=i;
                vein.GetComponent<MeshRenderer>().sharedMaterial=paint;
                kit.seams[i]=vein;
            }
            kit.motes=SurfaceParticles(g:current,flame:false);
            kit.sparks=SurfaceParticles(g:current,flame:true);
        }
    }
}
