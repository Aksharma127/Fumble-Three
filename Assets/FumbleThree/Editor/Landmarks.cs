using UnityEngine;
using static UnityEngine.Vector3;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static Bellwater current;
        static void Station(Transform parent)
        {
            var m = new PaintMesh(parent,paint);
            m.Origin(new(-7,0,1));
            m.Rod(zero,up*1.6f,3.1f,"704353",16,2.65f);
            for(int i=0;i<5;i++)
                m.Rod(up*(1.6f+i*1.75f),up*(3.35f+i*1.75f),2.55f-.19f*i,i%2==0?Cream:Red,20,2.36f-.19f*i);
            m.Rod(up*10.3f,up*10.74f,2.22f,Ink,24);
            m.Rod(up*10.74f,up*13,1.33f,"ffbd3b",12);
            for(int i=0;i<8;i++)
            {
                var p=Quaternion.Euler(0,45*i,0)*forward*1.34f;
                m.Rod(p+up*10.7f,p+up*13,.103f,Ink,8);
            }
            m.Rod(up*13,up*14.67f,2.18f,Red,18,.25f);
            m.Rod(up*14.67f,up*16.5f,.084f,Ink);
            m.Box(new(.66f,16.16f,0),new(1.29f,.62f,.075f),Gold);
            m.Box(new(0,1,-2.7f),new(1.6f,2,.23f),Teal);
            for(int i=0;i<3;i++) m.Ball(new(0,2.6f+3.4f*i,-2.39f+.36f*i),new(.42f,.5f,.21f),Ink);
            Ground(parent,"Lightkeeper tower",new(-7,6,1),new(4.6f,12,4.6f));
            m.Origin(new(0,0,-4));
            m.Rod(zero,up*.063f,2.24f,"794949",32);
            m.Rod(up*.062f,up*.075f,2.049f,"31b5ae",32);
            m.Hoop(up*.084f,1.79f,.042f,Cream);
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(new(s*2.6f,0,.1f),new(s*2.6f,4.75f,.1f),.144f,Leather);
                m.Box(new(s*2.6f,3.7f,.1f),new(.76f,1.84f,.15f),Teal);
                m.Box(new(s*2.6f,3.7f,0),new(.366f,.366f,.067f),Cream,new(0,0,45));
                m.Ball(new(s*2.6f,4.85f,.1f),one*.2f,Gold);
            }
            m.Bake("Stripe lighthouse and station");
            var orb = new PaintMesh(parent,glow);
            orb.Ball(zero,one*.56f,"5cfff5",32);
            orb.Ball(new(-.18f,.213f,-.455f),one*.116f,"faffff");
            current.orb=orb.Bake("Wind globe",new(0,1.4f,-4));
            var cage = new PaintMesh(current.orb,paint);
            cage.Hoop(zero,.61f,.056f,Gold,new(16,0,19));
            cage.Hoop(zero,.66f,.033f,"aa5522",new(90,0,0));
            cage.Ball(up*.64f,new(.15f,.09f,.15f),Gold);
            cage.Rod(down*.55f,down*.74f,.285f,Leather,16,.2f);
            cage.Bake("Brass casing");
            current.cell=current.orb.GetComponent<MeshRenderer>();
        }

        static void Camp(Transform parent)
        {
            var m=new PaintMesh(parent,paint);
            m.Origin(new(-5.4f,0,-1.6f));
            Ground(parent,"Bell frame",new(-5.4f,1.46f,-1.6f),new(2.13f,2.92f,.79f));
            for(int s=-1;s<=1;s+=2) m.Rod(new(.86f*s,0,0),new(.86f*s,3,0),.123f,Leather);
            m.Box(new(0,2.9f,0),new(2.28f,.23f,.33f),"783131");
            m.Rod(up*1.3f,up*2.6f,.652f,Gold,18,.29f);
            m.Rod(up*1.25f,up*1.43f,.75f,"ec8421",20);
            m.Ball(up*1.2f,one*.183f,Leather);
            m.Box(up*3.17f,new(2.6f,.28f,.87f),Red);
            m.Origin(new(0,0,1));
            m.Hoop(up*.02f,2.49f,.029f,"bd9f71");
            m.Origin(new(9.9f,0,-6),-29);
            m.Box(up*1.65f,new(6.8f,3.3f,5),"755a43");
            m.Box(new(0,1.3f,2.51f),new(4.4f,2.61f,.14f),"353832");
            for(int i=0;i<10;i++) m.Box(new(0,.17f+i*.25f,2.61f),new(4.45f,.054f,.08f),"6b726a");
            for(int i=-1;i<=1;i+=2)
            {
                m.Box(new(0,4.18f,i*1.53f),new(7.44f,.24f,3.65f),"554439",new(i*29,0,0));
                m.Triangle(new(i*3.4f,3.29f,-2.5f),new(i*3.4f,3.29f,2.5f),new(i*3.4f,5,0),"795b41");
            }
            Ground(parent,"Timber workshop",new(9.9f,1.72f,-6),new(6.8f,3.44f,5),-29);
            m.Bake("Bellhouse and garage");
            var light=new PaintMesh(parent,glow);
            light.Ball(new(-5.4f,3.69f,-1.6f),one*.36f,"ffe0a2");
            current.signal=light.Bake("Restored signal").gameObject;
            current.signal.SetActive(false);
        }
        static void SkyFerry(Transform parent)
        {
            var m=new PaintMesh(parent,paint);
            m.Ball(zero,new(8.5f,3.07f,3.1f),"d8c9aa",32);
            m.Ball(new(0,.506f,0),new(8.3f,2.84f,3.022f),"a84932",32);
            for(int i=-2;i<=2;i++)
            {
                float r=Mathf.Sqrt(1-i*i*.047f);
                m.Ball(new(i*1.86f,.208f,0),new(.39f,3.21f*r,3.14f*r),i%2==0?Cream:Gold,24);
            }
            m.Box(new(0,-4.14f,0),new(8.1f,1.37f,2.26f),"1b5261");
            m.Box(new(0,-3.54f,0),new(8.43f,.24f,2.55f),Gold);
            m.Box(new(0,-4.88f,0),new(6.88f,.23f,2.13f),Red);
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(new(s*3,-3.5f,0),new(s*3.9f,-2,0),.092f,Ink);
                for(int i=-3;i<=3;i++) m.Box(new(i,-4.05f,s*1.14f),new(.64f,.516f,.024f),Cream);
            }
            m.Ball(new(-7,1,0),new(1.88f,2.69f,.25f),Teal,16,new(0,0,22));
            m.Ball(new(-7,0,0),new(1.83f,.21f,3.38f),Teal,16);
            current.ferry=m.Bake("The Last Ferry",new(41,28,92));
        }
    }
}
