using UnityEngine;
using static UnityEngine.Vector3;
namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static void Wildlife(Transform root)
        {
            var wild=Node("Highland wildlife",root);
            current.boars=new RidgeBoar[TrailAtlas.Stops.Length+1];
            for(int i=0;i<current.boars.Length;i++)
            {
                var map=i==0?new Vector2(9,-29):TrailAtlas.Stops[i-1]+new Vector2(-5,-8);
                var p=new Vector3(map.x,GroundY(map.x,map.y),map.y);
                if(i>0)
                {
                    var clone=Object.Instantiate(current.boars[0],wild);
                    clone.den=clone.transform.position=p;clone.name="Ridge boar "+i;
                    current.boars[i]=clone;
                    continue;
                }
                var b=current.boars[i]=Node("Ridge boar",wild,p).gameObject.AddComponent<RidgeBoar>();
                b.den=p;
                b.back=Node("Shoulders",b.transform,up*.707f);
                var coat=new PaintMesh(b.back,fabric);
                coat.Ball(zero,new(.388f,.389f,.731f),"584337",22,new(-9,0,0));
                coat.Ball(new(0,.051f,.299f),new(.39f,.408f,.413f),"493832",16);
                for(int j=0;j<23;j++)
                {
                    float z=-.498f+j*.044f;
                    coat.Rod(new(0,.244f,z),new(0,.42f+.097f*Mathf.Sin(j*.149f)-.15f*Mathf.Abs(z),z-.096f),.068f,"322a24",5,.006f);
                }
                coat.Rod(new(0,.092f,-.627f),new(0,-.158f,-.814f),.027f,"3e302c",8,.018f);
                coat.Bake("Bristled flanks");
                b.head=Node("Snout",b.back,new(0,.03f,.529f));
                var face=new PaintMesh(b.head,fabric);
                face.Ball(zero,new(.315f,.31f,.37f),"49372c");
                face.Rod(new(0,-.051f,.135f),new(0,-.187f,.559f),.235f,"856553",14,.117f);
                face.Ball(new(0,-.185f,.562f),new(.149f,.104f,.055f),"302424",12);
                for(int s=-1;s<=1;s+=2)
                {
                    face.Ball(new(.192f*s,.29f,.052f),new(.103f,.165f,.046f),"352d26",12,new(0,16*s,-32*s));
                    face.Ball(new(.213f*s,.066f,.224f),one*.048f,Gunmetal,10);
                    face.Ball(new(.226f*s,.079f,.253f),one*.018f,Amber,8);
                    face.Ball(new(.054f*s,-.19f,.611f),one*.025f,Gunmetal,8);
                    face.Rod(new(.127f*s,-.2f,.398f),new(.223f*s,-.149f,.461f),.038f,Ivory,9,.027f);
                    face.Rod(new(.223f*s,-.149f,.461f),new(.241f*s,-.05f,.433f),.027f,Ivory,9,.002f);
                }
                face.Bake("Tusks and ears");
                b.legs=new Transform[4];
                for(int k=0;k<4;k++)
                {
                    var leg=new PaintMesh(b.transform,fabric);
                    leg.Rod(up*.109f,down*.317f,.135f,"443329",9,.071f);
                    leg.Rod(down*.29f,new(0,-.473f,.028f),.079f,"3d302a",8,.057f);
                    leg.Ball(new(0,-.481f,.052f),new(.087f,.074f,.119f),Gunmetal,10);
                    b.legs[k]=leg.Bake("Trotter "+k,new(k%2==0?-.202f:.202f,.541f,k<2?.387f:-.396f));
                }
            }
        }
    }
}
