using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        const string Oak="a06a45",Walnut="623d2b",Birch="dbb786",Ivory="f6e5c4",Gunmetal="282e30",Pine="376354",Amber="d19241";
        static void CoachExterior(PaintMesh a)
        {
            // Wiper arms, tow eyes, wheel arches, footboards and waist trim.
            for(int s=-1;s<=1;s+=2)
            {
                a.Rod(new(s*.499f,1.581f,3.025f),new(s*.31f,1.676f,3.046f),.016f,Gunmetal,8);
                a.Rod(new(s*.17f,1.652f,3.047f),new(s*.924f,1.729f,3.047f),.014f,Steel,8);
                a.Hoop(new(s*.88f,.514f,3.141f),.082f,.024f,Copper,new(90,0,0),12);
                a.Box(new(s*1.232f,.54f,.144f),new(.303f,.105f,1.876f),Steel);
                for(int j=0;j<11;j++)a.Box(new(s*1.3f,.609f,-.61f+.149f*j),new(.14f,.027f,.041f),"aaa28c");
                a.Box(new(s*1.231f,1.049f,.959f),new(.079f,.34f,.035f),Birch);
                for(int end=-1;end<=1;end+=2)
                {
                    for(int j=-6;j<=6;j++)
                    {
                        var p=Quaternion.Euler(j*14,0,0)*up*.59f;
                        a.Box(new Vector3(s*1.236f,.51f,1.9f*end)+p,new(.296f,.095f,.16f),Gunmetal,new(j*14,0,0));
                    }
                    a.Box(new(s*1.201f,.374f,1.9f*end-.57f),new(.374f,.476f,.052f),Steel);
                    a.Box(new(s*1.234f,1.39f,end*2.852f),new(.043f,.062f,.175f),Amber);
                }
            }
            a.Box(new(0,1.55f,2.99f),new(2.403f,.087f,.096f),Birch);
            a.Box(new(0,1.56f,-2.993f),new(.12f,1.97f,.083f),ForestGreen);
            a.Box(new(0,.659f,3.148f),new(.727f,.144f,.033f),Birch);
            for(int j=0;j<7;j++)a.Box(new(-.215f+j*.071f,.664f,3.168f),new(.034f,.08f,.012f),Gunmetal);
        }
        static void CoachGlass(Transform parent)
        {
            string path=PaintMesh.Folder+"/Enamel coach windows.mat";
            var glass=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!glass)
            {
                glass=new Material(Shader.Find("FumbleThree/Touring glass"));
                UnityEditor.AssetDatabase.CreateAsset(glass,path);
            }
            var panes=new PaintMesh(parent,glass);
            for(int side=-1;side<=1;side+=2)
            {
                panes.Box(new(0,2.031f,side*2.99f),new(2.155f,.924f,.013f),Ivory);
                for(int j=0;j<5;j++)
                    panes.Box(new(side*1.201f,2.095f,-2.33f+1.165f*j),new(.017f,.786f,.97f),Ivory);
            }
            panes.Bake("Tinted panoramic windows");
        }
        static void Furnish(Transform root)
        {
            var cab=current.cabin=root.gameObject.AddComponent<CoachCabin>();
            var coach=current.chassis;
            cab.horn=coach.gameObject.AddComponent<AudioSource>();
            cab.horn.playOnAwake=false;
            cab.horn.volume=.24f;
            cab.footsteps=new AudioClip[6];
            for(int j=0;j<6;j++)
                cab.footsteps[j]=UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/TimmyRobot/Sfx/Player_Footstep_0"+(j+1)+".wav");
            var floor=cab.deck=Node("Coach floor",coach,up*.7f);
            var roof=new PaintMesh(coach,oak);
            roof.Box(new(0,2.664f,0),new(2.49f,.15f,6.09f),"cdc2a8");
            roof.Ball(new(0,2.725f,0),new(1.26f,.172f,3.05f),"d9c9a9",28);
            for(int s=-1;s<=1;s+=2)
            {
                roof.Box(new(s*1.17f,2.96f,-.41f),new(.047f,.065f,4.73f),Steel);
                for(int j=0;j<5;j++)roof.Box(new(s*1.18f,2.839f,-2.47f+j*1.165f),new(.05f,.251f,.047f),Steel);
                for(int j=0;j<3;j++)roof.Box(new(s*(.18f+j*.355f),2.57f,0),new(.349f,.061f,5.99f),"d6b891");
                roof.Box(new(s*.918f,2.431f,-.61f),new(.396f,.239f,4.49f),Walnut);
                for(int j=0;j<5;j++)
                {
                    float z=-2.402f+.899f*j;
                    roof.Box(new(s*.711f,2.444f,z),new(.036f,.201f,.857f),j%2==0?Oak:"ab754a");
                    roof.Box(new(s*.687f,2.391f,z),new(.024f,.025f,.163f),Amber);
                }
            }
            for(int j=0;j<8;j++)roof.Box(new(0,2.912f,-2.624f+.6f*j),new(2.43f,.054f,.051f),Steel);
            for(int j=0;j<6;j++)roof.Box(new(0,2.534f,-2.521f+j),new(2.28f,.053f,.047f),Walnut);
            cab.roof=roof.Bake("Roof rack and hanging cabinets");
            var bulbs=new PaintMesh(cab.roof,glow);
            for(int j=0;j<3;j++)bulbs.Rod(new(0,2.53f,-2+j*2),new(0,2.49f,-2+j*2),.121f,"ffcc8b",24);
            for(int s=-1;s<=1;s+=2)
                for(int j=0;j<12;j++)bulbs.Ball(new(s*.779f,2.292f,-2.66f+j*.364f),one*.031f,"ffc579",8);
            bulbs.Bake("Warm cabin lights");
            var m=new PaintMesh(floor,oak);
            m.Box(new(0,-.048f,0),new(2.32f,.073f,5.99f),Walnut);
            for(int j=0;j<14;j++)
            {
                float x=-1.073f+j*.165f;
                for(int k=0;k<4;k++)
                {
                    float z=-2.196f+k*1.464f;
                    m.Box(new(x,-.016f,z),new(.162f,.032f,1.46f),new[]{"945932","ac7046","b8784b","995f38","bd8959"}[(j*3+k*2)%5]);
                    for(int n=0;n<2;n++)
                        m.Rod(new(x+.047f,.001f,z-.671f+1.342f*n),new(x+.047f,.003f,z-.671f+1.342f*n),.006f,Walnut,6);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<7;j++)
                {
                    m.Box(new(s*1.126f,.079f+j*.128f,0),new(.033f,.124f,5.799f),j%2==0?Oak:"ae764f");
                    m.Box(new(0,.079f+j*.128f,s*2.904f),new(2.286f,.124f,.042f),j%2==0?Oak:"ae764f");
                }
                m.Box(new(s*1.093f,.977f,0),new(.157f,.044f,5.895f),Birch);
                m.Box(new(s*1.093f,.046f,0),new(.057f,.092f,5.829f),Walnut);
                for(int j=0;j<5;j++)
                {
                    float z=-2.33f+j*1.165f;
                    m.Box(new(s*1.14f,1.399f,z-.53f),new(.084f,.821f,.107f),Birch);
                    for(int t=0;t<3;t++)
                        m.Rod(new(s*1.064f,1.007f,z-.428f+.043f*t),new(s*1.078f,1.796f,z-.442f+.058f*t),.043f,t==1?"80583a":"bd854f",8,.056f);
                    m.Box(new(s*1.059f,1.297f,z-.396f),new(.132f,.047f,.197f),Pine);
                }
                m.Box(new(0,.977f,s*2.856f),new(2.2f,.047f,.162f),Birch);
            }
            m.Box(new(0,1.365f,-2.902f),new(.085f,.864f,.082f),Walnut);
            m.Box(new(0,.961f,-2.846f),new(2.24f,.084f,.095f),Birch);
            // Front bench and instrumentation, built to the same coordinates as the driver's eye.
            // Heater vents and a brass radio below the road map.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(new(s*.943f,.943f,2.653f),new(.245f,.071f,.135f),Gunmetal);
                for(int j=0;j<5;j++)
                    m.Box(new(s*.943f+.045f*(j-2),.943f,2.58f),new(.011f,.07f,.011f),Steel);
            }
            m.Box(new(.341f,.685f,2.546f),new(.526f,.149f,.084f),Gunmetal);
            m.Box(new(.34f,.699f,2.492f),new(.345f,.053f,.022f),Amber);
            for(int j=-6;j<=6;j++)m.Box(new(.34f+j*.022f,.69f,2.479f),new(.006f,j%3==0?.044f:.024f,.004f),Gunmetal);
            m.Box(new(0,.671f,2.747f),new(2.246f,.334f,.342f),Pine);
            m.Box(new(0,.868f,2.744f),new(2.259f,.073f,.44f),Walnut);
            m.Box(new(-.55f,.841f,2.595f),new(.789f,.202f,.099f),Gunmetal);
            for(int j=0;j<3;j++)
            {
                var p=new Vector3(-.55f+(j-1)*.21f,.859f,2.531f);
                m.Rod(p,p-back*.019f,.086f,Amber,28);
                m.Rod(p+back*.006f,p,.075f,Steel,28);
                for(int a=0;a<11;a++)
                {
                    var dir=Quaternion.Euler(0,0,-127+25*a)*up;
                    m.Rod(p+dir*.055f+back*.012f,p+dir*.067f+back*.012f,.003f,Ivory,5);
                }
                m.Rod(p+back*.012f,p+back*.012f+new Vector3(.03f*(j-1),.047f,0),.005f,Copper,6);
            }
            for(int j=0;j<6;j++)m.Rod(new(.122f+j*.092f,.77f,2.581f),new(.122f+j*.092f,.77f,2.511f),.026f,j==0?Copper:Gunmetal);
            m.Box(new(.61f,.92f,2.742f),new(.514f,.019f,.28f),Ivory,new(0,11,0));
            m.Box(new(.629f,.932f,2.76f),new(.446f,.014f,.071f),Pine,new(0,15,0));
            m.Rod(new(-.55f,.676f,2.68f),new(-.55f,.871f,2.385f),.055f,Gunmetal);
            m.Box(new(-.551f,.296f,1.96f),new(.49f,.576f,.46f),Steel);
            m.Box(new(-.551f,.577f,1.937f),new(.684f,.157f,.709f),"795038");
            m.Box(new(-.551f,.849f,1.576f),new(.666f,.726f,.147f),Walnut,new(-10,0,0));
            m.Ball(new(-.551f,1.24f,1.512f),new(.239f,.14f,.096f),"885b3e");
            for(int j=-2;j<=2;j++)
                m.Box(new(-.551f+j*.111f,.857f,1.654f),new(.101f,.581f,.032f),"a0714b",new(-10,0,0));
            m.Bake("Ash planks curtains and cockpit");
            var gauge=new PaintMesh(floor,glow);
            for(int j=0;j<3;j++)
            {
                Vector3 center=new(-.55f+.21f*(j-1),.859f,2.515f);
                for(int a=0;a<11;a++)
                {
                    var dir=Quaternion.Euler(0,0,-127+25*a)*up;
                    gauge.Rod(center+dir*.055f,center+dir*.067f,.003f,"e9ba6d",5);
                }
                gauge.Rod(center,center+new Vector3(.03f*(j-1),.047f,0),.004f,"ff7440",6);
            }
            gauge.Bake("Amber dash backlight");
            CoachGlass(coach);
            var steering=new PaintMesh(floor,paint);
            steering.Hoop(zero,.226f,.021f,Gunmetal,new(90,0,0),36);
            for(int j=0;j<3;j++)steering.Rod(zero,Quaternion.Euler(0,0,j*120)*down*.225f,.021f,Steel);
            steering.Rod(back*.033f,forward*.027f,.076f,Gunmetal);
            steering.Rod(back*.037f,back*.033f,.043f,Amber);
            cab.wheel=steering.Bake("Steering wheel",new(-.55f,.878f,2.371f));
            var head=new PaintMesh(coach,glow);
            var stop=new PaintMesh(coach,glow);
            for(int s=-1;s<=1;s+=2)
            {
                head.Rod(new(s*.876f,1.083f,3.108f),new(s*.876f,1.083f,3.119f),.159f,"ffebaf",24);
                stop.Box(new(s*1.047f,1.071f,-3.08f),new(.169f,.231f,.026f),"fb2c16");
            }
            cab.highBeams=head.Bake("Road lamps").gameObject;cab.highBeams.SetActive(false);
            cab.brakes=stop.Bake("Brake lights").gameObject;cab.brakes.SetActive(false);
            Furniture(cab);
        }

        static void Furniture(CoachCabin c)
        {
            c.fittings=new Transform[CoachCabin.Names.Length];
            for(int id=0;id<c.fittings.Length;id++)
            {
                var m=new PaintMesh(c.deck,id==0||id==7||id==3?fabric:oak);
                void Legs(float x,float z,float h,string col)
                {
                    for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
                        m.Box(new(s*x,h*.5f,t*z),new(.058f,h,.058f),col);
                }
                switch(id)
                {
                    case 0:
                        Legs(.369f,.901f,.31f,Walnut);
                        m.Box(new(0,.209f,0),new(.812f,.206f,1.891f),Oak);
                        m.Box(new(0,.336f,0),new(.795f,.142f,1.843f),Ivory);
                        m.Box(new(0,.39f,.241f),new(.821f,.124f,1.394f),Pine);
                        m.Box(new(0,.494f,-.916f),new(.819f,.408f,.055f),Walnut);
                        for(int j=-2;j<=2;j++)m.Ball(new(j*.15f,.452f,.197f),new(.102f,.033f,.713f),"49766b",16);
                        m.Ball(new(0,.482f,-.674f),new(.367f,.119f,.213f),Ivory,24,new(-8,0,0));
                        m.Box(new(0,.476f,.636f),new(.827f,.051f,.429f),"c46b39");
                        for(int j=0;j<4;j++)m.Box(new(0,.505f,.493f+.079f*j),new(.824f,.009f,j==1?.048f:.018f),Birch);
                        for(int i=-4;i<=4;i++)m.Rod(new(i*.087f,.499f,.848f),new(i*.087f,.456f,.925f),.008f,Birch,6);
                        break;
                    case 1:
                        m.Box(new(0,.422f,0),new(.501f,.821f,1.122f),Pine);
                        m.Box(new(0,.863f,0),new(.539f,.069f,1.155f),Birch);
                        for(int s=-1;s<=1;s+=2)
                        {
                            m.Box(new(s*.256f,.419f,0),new(.027f,.689f,1.064f),ForestGreen);
                            for(int j=0;j<3;j++)
                            {
                                m.Box(new(s*.261f,.21f+.222f*j,0),new(.022f,.199f,1.021f),"668576");
                                m.Rod(new(s*.269f,.238f+.222f*j,-.07f),new(s*.269f,.238f+.222f*j,.07f),.014f,Amber);
                            }
                        }
                        m.Box(new(0,.915f,-.204f),new(.427f,.043f,.571f),Gunmetal);
                        for(int s=-1;s<=1;s+=2)m.Hoop(new(0,.949f,-.202f+s*.137f),.107f,.013f,Steel);
                        m.Rod(new(0,.959f,-.34f),new(0,1.126f,-.34f),.107f,Copper,20,.123f);
                        m.Hoop(new(0,1.135f,-.34f),.093f,.012f,Gunmetal,new(0,0,90));
                        m.Box(new(0,.908f,.299f),new(.433f,.032f,.413f),"afbab3");
                        m.Box(new(0,.93f,.299f),new(.348f,.02f,.34f),"4b6162");
                        m.Rod(new(.208f,.903f,.29f),new(.208f,1.176f,.29f),.018f,Steel);
                        m.Rod(new(.208f,1.176f,.29f),new(.035f,1.176f,.29f),.019f,Steel);
                        break;
                    case 2:
                        Legs(.249f,.372f,.652f,Walnut);
                        for(int j=-1;j<=1;j++)m.Box(new(j*.205f,.681f,0),new(.201f,.071f,.832f),j==0?Oak:"b67949");
                        m.Box(new(.094f,.741f,.091f),new(.239f,.04f,.32f),Copper,new(0,-12,0));
                        m.Box(new(.094f,.741f,.096f),new(.241f,.023f,.325f),Ivory,new(0,-12,0));
                        m.Rod(new(-.142f,.721f,-.197f),new(-.142f,.848f,-.197f),.061f,Ivory);
                        m.Rod(new(-.142f,.848f,-.197f),new(-.142f,.851f,-.197f),.05f,Walnut);
                        m.Hoop(new(-.207f,.787f,-.197f),.033f,.008f,Ivory,new(90,0,0));
                        break;
                    case 3:
                        for(int s=-1;s<=1;s+=2)
                        {
                            m.Rod(new(s*.23f,0,.225f),new(s*.23f,.453f,-.21f),.022f,Steel);
                            m.Rod(new(s*.23f,0,-.225f),new(s*.23f,.453f,.21f),.022f,Steel);
                            m.Rod(new(s*.23f,.409f,-.184f),new(s*.23f,.896f,-.232f),.024f,Walnut);
                        }
                        m.Box(new(0,.422f,0),new(.519f,.062f,.47f),Copper);
                        m.Box(new(0,.74f,-.208f),new(.521f,.293f,.049f),"be6836",new(-6,0,0));
                        m.Box(new(0,.789f,-.204f),new(.523f,.028f,.054f),Ivory,new(-6,0,0));
                        break;
                    case 4:
                        m.Box(new(0,.171f,0),new(.581f,.322f,.429f),ForestGreen);
                        m.Box(new(0,.352f,0),new(.606f,.067f,.45f),"607357");
                        for(int s=-1;s<=1;s+=2)
                        {
                            m.Box(new(s*.196f,.199f,0),new(.049f,.396f,.457f),Walnut);
                            m.Box(new(s*.196f,.291f,.227f),new(.057f,.075f,.019f),Amber);
                        }
                        break;
                    case 5:
                        m.Rod(up*.005f,up*.093f,.106f,Steel,16,.081f);
                        m.Rod(up*.295f,up*.372f,.107f,Pine,16,.041f);
                        for(int s=-1;s<=1;s+=2)m.Rod(new(s*.089f,.073f,0),new(s*.089f,.313f,0),.013f,Steel);
                        m.Hoop(up*.369f,.079f,.008f,Gunmetal,new(90,0,0));
                        break;
                    case 6:
                        m.Rod(zero,up*.211f,.109f,Copper,20,.142f);
                        m.Rod(up*.211f,up*.221f,.132f,Walnut,16);
                        for(int j=0;j<17;j++)
                        {
                            float angle=j*137.5f;
                            var d=Quaternion.Euler(0,angle,0)*forward;
                            m.Ball(up*(.277f+j%4*.033f)+d*.067f,new(.03f,.138f,.021f),j%2==0?"6b934c":"356941",10,new(25+j%3*14,angle,0));
                        }
                        break;
                    case 7:
                        m.Box(up*.004f,new(.682f,.008f,1.901f),"9e5031");
                        for(int s=-1;s<=1;s+=2)
                        {
                            for(int j=0;j<6;j++)m.Box(new(0,.009f,s*(.927f-.046f*j)),new(.681f,.002f,j==3?.048f:.019f),j%3==0?Pine:Ivory);
                            m.Box(new(s*.307f,.009f,0),new(.016f,.002f,1.901f),Birch);
                        }
                        for(int j=-2;j<=2;j++)
                        {
                            m.Box(new(0,.009f,j*.269f),new(.171f,.002f,.171f),Birch,new(0,45,0));
                            m.Box(new(0,.012f,j*.269f),new(.089f,.002f,.089f),Pine,new(0,45,0));
                        }
                        break;
                    default:
                        Legs(.195f,.175f,.205f,Gunmetal);
                        m.Box(new(0,.35f,0),new(.469f,.459f,.445f),Walnut);
                        m.Box(new(0,.595f,0),new(.502f,.044f,.471f),Birch);
                        for(int s=-1;s<=1;s+=2) for(int j=0;j<2;j++)
                        {
                            m.Box(new(s*.233f,.251f+j*.211f,0),new(.017f,.181f,.409f),Oak);
                            m.Ball(new(s*.24f,.251f+j*.211f,0),one*.014f,Amber,10);
                        }
                        break;
                }
                c.fittings[id]=m.Bake("Cabin - "+CoachCabin.Names[id]);
                if(id==5)
                {
                    var flame=new PaintMesh(c.fittings[id],glow);
                    flame.Rod(up*.09f,up*.297f,.073f,"ffc376",20);
                    flame.Bake("Lantern chimney");
                }
            }
            c.SetStarterInEditor();
        }
    }
}
