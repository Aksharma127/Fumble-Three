using UnityEngine;
using UnityEditor;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        public static readonly string[] Names = { "Akshit", "Udit", "Sahil" };
        const string Cream="efe1c3", Ink="252933", Gold="c69140", Red="ac4638", Teal="398a86", Leather="714530";

        static Fumple Friend(int index,Transform parent)
        {
            string name = Names[index];
            string suit = new[] { "d49a32","397c78","af5346" }[index];
            string trim = new[] { "92482c","214c4c","6b3034" }[index];
            var root = Node(name,parent);
            var actor = root.gameObject.AddComponent<Fumple>();
            actor.style = index;
            var body = new PaintMesh(root,fabric);
            body.Ball(new(0,-.105f,0),new(.559f,.505f,.46f),suit,32);
            body.Ball(new(0,.162f,.005f),new(.574f,.565f,.502f),index==0?suit:Cream,32);
            // A raised face panel under the hood.
            if(index==0) body.Ball(new(0,.128f,.207f),new(.501f,.423f,.346f),"f48a13",32);
            body.Ball(new(0,.132f,.221f),new(.482f,.403f,.349f),Cream,32);
            body.Ball(new(0,-.28f,.31f),new(.397f,.269f,.149f),index==0?"ffcf40":trim,24);
            body.Box(new(0,-.343f,.46f),new(.031f,.32f,.022f),trim);
            body.Ball(new(0,-.30f,.486f),new(.043f,.056f,.023f),Cream);
            for(int s=-1;s<=1;s+=2)
            {
                body.Ball(new(.177f*s,.155f,.55f),new(.043f,.062f,.035f),Ink,20);
                body.Ball(new(.177f*s-.011f,.181f,.579f),new(.012f,.015f,.008f),"ffffff",12);
                body.Ball(new(.306f*s,.058f,.491f),new(.079f,.04f,.026f),"d4947c",16,new(0,26*s,0));
                body.Ball(new(.112f*s,-.219f,.436f),new(.018f,.063f,.02f),Cream);
            }
            body.Rod(new(-.045f,.046f,.563f),new(0,.022f,.564f),.012f,Ink);
            body.Rod(new(0,.022f,.564f),new(.045f,.046f,.563f),.012f,Ink);
            actor.belly=body.Bake(name+" - body",Vector3.up*.76f);
            var hat = new PaintMesh(actor.belly,fabric);
            switch(index)
            {
                case 0:
                    hat.Ball(new(0,-.073f,-.46f),new(.518f,.54f,.36f),Leather,24);
                    hat.Ball(new(0,-.21f,-.656f),new(.39f,.238f,.23f),"d0662a",20);
                    hat.Box(new(0,-.137f,-.899f),new(.132f,.136f,.028f),Gold);
                    hat.Ball(new(0,.157f,-.597f),new(.53f,.242f,.254f),"e47e31",24);
                    for(int i=-1;i<=1;i+=2)
                        hat.Ball(new(i*.436f,-.091f,.056f),new(.098f,.29f,.334f),Leather,20);
                    hat.Ball(new(0,.569f,.28f),new(.48f,.099f,.259f),"c68b2f",28);
                    hat.Ball(new(0,.703f,0),new(.076f,.077f,.085f),"ef7016");
                    break;
                case 1:
                    hat.Ball(new(0,.39f,-.014f),new(.567f,.147f,.53f),trim,28);
                    hat.Box(new(0,.473f,.45f),new(.27f,.082f,.105f),Ink);
                    for(int s=-1;s<=1;s+=2)
                    {
                        hat.Ball(new(s*.238f,.476f,.375f),new(.242f,.218f,.164f),Teal,24);
                        hat.Ball(new(s*.238f,.482f,.414f),new(.206f,.187f,.157f),Ink,24);
                        hat.Ball(new(s*.238f,.493f,.452f),new(.167f,.14f,.13f),"208599",20);
                        hat.Ball(new(s*.238f-.031f,.548f,.563f),new(.074f,.029f,.016f),"b2fff1",16,new(0,0,25));
                        hat.Ball(new(s*.538f,.108f,0),new(.109f,.189f,.16f),trim,20);
                    }
                    hat.Ball(new(0,.689f,-.089f),new(.083f,.151f,.081f),Teal,16,new(0,0,-38));
                    break;
                case 2:
                    hat.Ball(new(0,.465f,-.039f),new(.602f,.367f,.546f),Red,32);
                    hat.Ball(new(0,.413f,.34f),new(.56f,.074f,.415f),"9b342a",32);
                    hat.Ball(new(0,.823f,-.039f),new(.076f,.066f,.076f),trim);
                    hat.Ball(new(0,.623f,.451f),new(.131f,.118f,.049f),Cream);
                    hat.Box(new(0,.63f,.499f),new(.083f,.083f,.012f),Red,new(0,0,45));
                    for(int i=-1;i<=1;i+=2)
                        hat.Ball(new(i*.552f,.136f,-.053f),new(.087f,.275f,.183f),Red,20,new(15,0,12*i));
                    break;
            }
            actor.accessory=hat.Bake(name+" - gear");
            actor.arms = new Transform[2]; actor.feet = new Transform[2];
            for(int i=0;i<2;i++)
            {
                int s = 2*i-1;
                var hand = new PaintMesh(actor.belly,fabric);
                hand.Ball(new(0,-.10f,0),new(.133f,.192f,.159f),suit,20);
                hand.Ball(new(0,-.224f,0),new(.137f,.076f,.145f),trim,20);
                hand.Ball(new(0,-.298f,0),new(.123f,.135f,.129f),Cream,20);
                hand.Ball(new(0,-.269f,.103f),new(.068f,.074f,.072f),Cream);
                actor.arms[i]=hand.Bake(name+" - mitten "+i,new(s*.527f,-.04f,0));
                var boot = new PaintMesh(root,fabric);
                boot.Ball(new(0,.025f,0),new(.18f,.146f,.236f),Ink,20);
                boot.Ball(new(0,-.068f,0),new(.186f,.068f,.243f),trim,20);
                actor.feet[i]=boot.Bake(name+" - boot "+i,new(.246f*s,.135f,.045f));
            }
            actor.Animate(0,0,false);
            PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,"Assets/FumbleThree/Prefabs/"+name+".prefab",InteractionMode.AutomatedAction);
            return actor;
        }
    }
}
