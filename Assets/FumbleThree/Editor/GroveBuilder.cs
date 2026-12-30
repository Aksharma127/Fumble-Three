using UnityEngine;
using UnityEditor;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;
using System.Collections.Generic;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static void Forest(Transform parent,Vector3[] pts,int n)
        {
            var grove=Node("Cloud forest and coastal scrub",parent).gameObject.AddComponent<IslandGroves>();
            grove.viewer=current.view;
            var templates=Node("Plant mesh library",grove.transform);
            templates.gameObject.SetActive(false);
            var cast=new List<IslandGroves.Species>();
            var habitat=new List<List<IslandGroves.Plant>>();
            void AddSpecies(string name,float detail,float range,Material mat,System.Action<PaintMesh,bool> model)
            {
                Mesh Bake(bool low)
                {
                    var builder=new PaintMesh(templates,mat);
                    model(builder,low);
                    return builder.Bake(name+(low?" crown":" detail")).GetComponent<MeshFilter>().sharedMesh;
                }
                mat.enableInstancing=true;
                EditorUtility.SetDirty(mat);
                cast.Add(new IslandGroves.Species{near=Bake(false),far=detail<range?Bake(true):null,material=mat,detailRange=detail,range=range});
                habitat.Add(new List<IslandGroves.Plant>());
            }
            AddSpecies("Island pine",122,575,fir,(m,low)=>{
                if(!low)Fir(m,zero,10);
                else
                {
                    m.Rod(down*.59f,up*9,.15f,"48392e",5,.051f);
                    for(int j=0;j<27;j++)m.Sprig(up*(2.4f+j*.283f),1.86f-j*.061f,j*2.39f,.03f,
                        j<8?"2c4938":j<20?"38543c":"52724c",false);
                }
            });
            AddSpecies("Laurel",98,493,fir,(m,low)=>{
                var random=new System.Random(382);
                float Unit()=>(float)random.NextDouble();
                m.Rod(down*.71f,up*5.81f,.224f,"483c2c",8,.097f);
                for(int j=0;j<10;j++)
                {
                    var arm=Quaternion.Euler(0,137*j,0)*forward;
                    var tip=up*(3.33f+j*.395f)+arm*(1.93f-.115f*j);
                    var basePoint=up*(1.68f+j*.317f);
                    var fork=Lerp(basePoint,tip,.67f)+arm*.281f;
                    m.Rod(basePoint,fork,.109f,"594735",6,.062f);
                    m.Rod(fork,tip,.062f,"524535",5,.017f);
                    string tone=j<3?"253f29":j<7?"375333":"47613a";
                    string top=j<3?"4a6a3b":j<7?"65803c":"879745";
                    if(low)
                    {
                        for(int k=0;k<8;k++)
                            m.Sprig(tip-up*.39f+up*(k%3)*.44f,1.3f+Unit()*.68f,k*2.4f,.08f,tone,false);
                        continue;
                    }
                    for(int k=0;k<13;k++)
                    {
                        var twig=Quaternion.Euler(0,k*137+j*22,0)*forward;
                        var end=tip+twig*(.72f+Unit()*.74f)+up*(Unit()*1.65f-.62f);
                        m.Rod(tip,end,.024f,"564730",4,.009f);
                        for(int i=0;i<10;i++)
                        {
                            var d=Quaternion.Euler(0,i*137+j*11,0)*forward;
                            var root=Lerp(tip,end,.34f+i*.077f);
                            m.Leaf(root,d*(.42f+Unit()*.367f)+up*(Unit()*.65f-.283f),.135f+.117f*Unit(),tone,i<5?tone:top);
                        }
                    }
                }
            });
            AddSpecies("Tree heath",55,201,fir,(m,low)=>{
                var random=new System.Random(911);
                float Unit()=>(float)random.NextDouble();
                for(int i=0;i<(low?7:16);i++)
                {
                    var d=Quaternion.Euler(0,i*137,0)*forward;
                    var tip=d*(.21f+Unit()*.625f)+up*(.479f+Unit()*.751f);
                    var start=down*.161f;
                    string bright=i%3==0?"97a249":"68833c";
                    if(low){m.Sprig(tip*.57f,.9f,2.4f*i,.25f,bright,false);continue;}
                    m.Rod(start,tip,.029f,"655039",5,.006f);
                    for(int j=0;j<18;j++)
                    {
                        var twig=Quaternion.Euler(0,j*137+i*36,0)*forward;
                        var fork=Lerp(start,tip,.26f+j*.043f);
                        var off=twig*(.196f+Unit()*.21f)+up*(.063f+Unit()*.19f);
                        m.Leaf(fork,off,.054f+Unit()*.053f,j%2==0?"3e5d31":"546733",bright);
                        if(j%5==0)m.Leaf(fork,off+up*.153f,.04f,"7a8336","cdb563");
                    }
                }
            });
            AddSpecies("Dry verge",58,94,fir,(m,low)=>{
                for(int i=0;i<(low?14:57);i++)
                {
                    var d=Quaternion.Euler(0,i*137.5f,0)*forward;
                    var p=d*Range(.017f,.68f)+down*.124f;
                    var lean=d*Range(.045f,.3f)+up*Range(.27f,.74f);
                    var across=Cross(d,up)*Range(.019f,.059f);
                    string c=i%3==0?"9a994c":i%3==1?"6c8439":"b59e5c";
                    m.Triangle(p-across,p+across,p+lean,c);
                    if(!low&&i%13==0)m.Rod(p+lean,p+lean+up*.083f,.016f,"dfbe76",5,.009f);
                }
            });
            AddSpecies("Wild daisies",62,62,fir,(m,low)=>{
                for(int j=0;j<8;j++)
                {
                    var p=Quaternion.Euler(0,j*137,0)*forward*Range(.03f,.451f);
                    var top=p+up*Range(.19f,.47f);
                    m.Rod(p+down*.09f,top,.012f,"698042",4);
                    m.Ball(top,new(.067f,.038f,.068f),j%3==0?"db932f":"f0ddbb",6);
                }
            });
            AddSpecies("Basalt outcrop",105,375,soil,(m,low)=>{
                m.Ball(zero,new(1,.78f,.746f),"73716a",low?6:10,new(17,8,23));
                if(!low)for(int j=0;j<4;j++)
                    m.Ball(Quaternion.Euler(0,j*97,0)*forward*.65f,new(.53f,.43f,.71f),"696762",8,new(11,j*93,19));
            });
            AddSpecies("Fern rosette",67,110,fir,(m,low)=>{
                for(int j=0;j<(low?6:15);j++)
                {
                    float a=j*2.4f;
                    var dir=new Vector3(Sin(a),0,Cos(a));
                    var across=Cross(up,dir);
                    float h=Range(.37f,.845f);
                    var start=down*.09f;var middle=dir*.34f+up*h;var end=dir*.88f+up*(h*.76f);
                    string leaf=j%3==0?"829445":"526f37";
                    m.Triangle(start,middle-across*.093f,middle+across*.093f,leaf);
                    m.Triangle(middle-across*.093f,end,middle+across*.093f,leaf);
                    if(!low)for(int k=1;k<6;k++)
                    {
                        var p=Lerp(middle,end,k/6f);
                        m.Triangle(p,p+dir*.14f+across*.137f,p+dir*.083f,"789342");
                        m.Triangle(p,p+dir*.14f-across*.137f,p+dir*.083f,"779041");
                    }
                }
            });
            void Plant(int id,Vector3 p,float size)
            {
                habitat[id].Add(new IslandGroves.Plant{position=p,size=size,yaw=Range(0,360)});
            }
            var used=new HashSet<Vector2Int>();
            var trunks=Node("Trunk colliders",grove.transform);
            // First pass grows neighbouring species around damp ravines. The second scatters smaller ground cover.
            for(int k=0;k<107000;k++)
            {
                bool trees=k<36000;
                var p=new Vector3(Range(-903,903),0,Range(-830,832));
                if(trees&&k%7==0)
                {
                    var anchor=TrailAtlas.Main[rng.Next(TrailAtlas.Main.Length)];
                    p=anchor+new Vector3(Range(-47,47),0,Range(-47,47));
                }
                if(!trees&&k%2==0)
                {
                    var road=TrailAtlas.Main;
                    var a=road[rng.Next(road.Length)];
                    p=a+new Vector3(Range(-24,24),0,Range(-24,24));
                }
                p.y=GroundY(p.x,p.z);
                if(p.y<TrailAtlas.Ocean+1.45f||TrailAtlas.Wet(p))continue;
                var spot=new Vector2(p.x,p.z);
                bool hub=Abs(p.x)<25&&Abs(p.z-20)<39;
                float rd=TrailAtlas.RoadDistance(spot);
                if(Vector2.Distance(spot,new Vector2(9,-28))<10)continue;
                if(rd<(trees?8.8f:5.93f)||TrailAtlas.DistanceToStop(spot)<(trees?15:10))continue;
                if(hub&&(trees||Abs(p.x)<12||p.x>0))continue;
                if(trees&&Abs(p.x)<14&&Abs(p.z-61)<22)continue;
                float rise=Abs(GroundY(p.x+1,p.z)-p.y)+Abs(GroundY(p.x,p.z-1)-p.y);
                if(rise>1.12f)continue;
                float damp=PerlinNoise(13+p.x*.013f,29+p.z*.013f)+.19f*Smooth(-280,146,p.z)+.18f*Smooth(-60,12,p.y);
                if(trees)
                {
                    if(p.x>-223&&p.x<22&&Abs(p.z-22)<124)damp+=.214f;
                    if(damp<.661f||!used.Add(new Vector2Int(RoundToInt(p.x/5),RoundToInt(p.z/5))))continue;
                    int id=damp>.813f&&rng.Next(10)<7?1:0;
                    float scale=Range(.56f,1.43f)*(p.y< -45?.73f:1);
                    Plant(id,p,scale);
                    var trunk=Node("Tree",trunks,p).gameObject.AddComponent<CapsuleCollider>();
                    trunk.radius=.188f*scale;trunk.height=3.94f*scale;trunk.center=up*(trunk.height*.4f);
                    for(int j=0;j<2;j++)
                    {
                        var q=p+new Vector3(Range(-1.6f,1.6f),0,Range(-1.6f,1.6f));
                        q.y=GroundY(q.x,q.z);
                        if(!TrailAtlas.Wet(q))Plant(j==0?6:3,q,Range(.54f,1.5f));
                    }
                }
                else
                {
                    int species=k%17==0?5:damp<.47f?3:k%19==0?4:k%8==0?2:k%9==0?6:3;
                    float scale=Range(.51f,1.38f);
                    if(rd<7.4f&&species!=3&&species!=4)continue;
                    Plant(species,p,scale);
                    if(species==5&&scale>1.03f)Ground(trunks,"Stone",p,new(1.3f*scale,1.06f*scale,1.28f*scale));
                }
            }
            for(int k=0;k<470;k++)
            {
                var point=new Vector3(Range(-202,-29),0,Range(-53,110));
                point.y=GroundY(point.x,point.z);
                var pt=new Vector2(point.x,point.z);
                if(TrailAtlas.Wet(point)||TrailAtlas.RoadDistance(pt)<11||TrailAtlas.DistanceToStop(pt)<14)continue;
                if(!used.Add(new Vector2Int(RoundToInt(point.x/5),RoundToInt(point.z/5))))continue;
                float size=Range(.69f,1.48f);
                Plant(k%3==0?1:0,point,size);
                var trunk=Node("Shore trunk",trunks,point).gameObject.AddComponent<CapsuleCollider>();
                trunk.radius=.193f*size;trunk.height=3.6f*size;trunk.center=up*(trunk.height*.4f);
                Plant(6,point+up*.1f,1.48f);
            }
            for(int k=0;k<2700;k++)
            {
                var p=new Vector3(Range(-68,68),0,Range(-36,71));p.y=GroundY(p.x,p.z);
                if(TrailAtlas.Wet(p)||Abs(p.x)<6||TrailAtlas.RoadDistance(new(p.x,p.z))<6.5f||Distance(p,new(-5.6f,0,5.1f))<4.7f)continue;
                if(p.x>0&&p.x<31&&Abs(p.z-21)<30)continue;
                Plant(k%11==0?4:k%7==0?6:3,p,Range(.52f,1.12f));
            }
            for(int i=0;i<cast.Count;i++)cast[i].plants=habitat[i].ToArray();
            grove.species=cast.ToArray();
            Debug.Log("ISLAND GROVES "+habitat[0].Count+" pine, "+habitat[1].Count+" laurel, "+habitat[3].Count+" grass clumps");
        }
    }
}
