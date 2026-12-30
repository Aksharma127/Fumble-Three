using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        const int Side=769;
        const float Scale=2.5f;
        static short[] elevation;
        static Vector3[] field;
        static readonly float[] stopHeight=new float[5];
        static void ReadElevation()
        {
            var asset=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/FumbleThree/Editor/Gomera.bytes");
            if(!asset||asset.bytes.Length!=2097152)throw new System.Exception("Run Tools/ExtractIsland.ps1 to rebuild the height field.");
            elevation=new short[1024*1024];
            System.Buffer.BlockCopy(asset.bytes,0,elevation,0,2097152);
            for(int i=0;i<stopHeight.Length;i++)TrailAtlas.RoadDistance(TrailAtlas.Stops[i],out stopHeight[i]);
        }
        static float HeightSample(int x,int y)
        {
            if(x<0||x>=1024||y<0||y>=1024)return 0;
            var h=elevation[x+1024*y];
            return h<1||h>2000?0:h;
        }
        static float Relief(float x,float z,out float road,out float stop)
        {
            Vector2 p=new(x,z);
            road=TrailAtlas.RoadDistance(p,out var grade);
            stop=TrailAtlas.DistanceToStop(p,out var stopId);
            int ix=RoundToInt(510+x/Scale),iy=RoundToInt(360-z/Scale);
            float dem=HeightSample(ix,iy);
            if(dem==0)return TrailAtlas.Ocean-5.5f;
            float raw=TrailAtlas.Ocean+dem*.08f;
            float ridge=Mountains.GetNoise(x,z);
            // Small weathered edges keep the sampled gullies, capes and ridges intact.
            raw+=Smooth(22,190,dem)*ridge*1.93f;
            float hub=Vector2.Distance(p,new Vector2(0,20));
            float h=Lerp(0,raw,Smooth(49,105,hub));
            // The expedition takes place at a fictional highland reservoir.
            float shore=Min(18-x-.05f*(z-22)*(z-22),x+146-.016f*(z-20)*(z-20));
            float inlet=11.9f+Smooth(4,60,-x)*(24+6*Sin(x*.067f));
            shore=Min(shore,inlet-Abs(z-22+Smooth(0,54,-x)*6*Sin(x*.071f)));
            shore+=Smooth(2,19,Abs(x))*1.15f*Sin(x*.28f+z*.5f);
            if(x> -270&&x<122&&Abs(z-22)<164)
            {
                // Fade by distance in metres rather than the implicit inlet equation, which steepens at the tips.
                float bank=new Vector2(Max(0,Abs(x+66)-44),z-22).magnitude-38;
                float slope=Smooth(1,86+17*ridge,bank);
                h*=slope;
                h=Lerp(h,0,Smooth(-12,-2,shore));
                h=Lerp(h,-6,Smooth(0,5.4f,shore));
            }
            float shoulder=Clamp(14+Abs(h-grade)*1.16f,17,62);
            if(shore<=0)h=Lerp(grade,h,Smooth(7.3f,shoulder,road));
            float d=Smooth(12.4f,29f,stop);
            h=Lerp(stopHeight[stopId],h,d);
            return h;
        }
        // Use the same diagonal as the collider when aligning lane paint, plants and props.
        static float GroundY(float x,float z)
        {
            float u=x/Scale+(Side-1)*.5f,v=z/Scale+(Side-1)*.5f;
            int i=Clamp(FloorToInt(u),0,Side-2),j=Clamp(FloorToInt(v),0,Side-2);
            u-=i;v-=j;
            int k=i+j*Side;
            float a=field[k].y,b=field[k+1].y,c=field[k+Side].y,d=field[k+Side+1].y;
            return u+v<1 ? a+(b-a)*u+(c-a)*v : d+(b-d)*(1-v)+(c-d)*(1-u);
        }
        static Texture2D ReliefMap(Vector3[] pts,Vector3[] normals)
        {
            var map=new Texture2D(Side,Side,TextureFormat.RGB24,true);
            var pixels=new Color32[Side*Side];
            for(int k=0;k<pixels.Length;k++)
            {
                var p=pts[k];
                float h=p.y-TrailAtlas.Ocean;
                Color paper=Mix("c8b882","627755",Smooth(1,52,h));
                paper=Color.Lerp(paper,Mix("697b58","efe0c3",Smooth(71,116,h)),Smooth(47,77,h));
                float light=Vector3.Dot(normals[k],new Vector3(-.62f,.55f,.47f));
                paper*=Clamp(.76f+.41f*light,.51f,1.17f);
                if(k>=Side && FloorToInt(h/7)!=FloorToInt((pts[k-Side].y-TrailAtlas.Ocean)/7))paper*=.82f;
                if(TrailAtlas.Wet(p))paper=Mix("193c48","356069",Smooth(0,480,960-p.magnitude));
                else if(h<1.5f)paper=PaintMesh.ColorOf("ebd8ab");
                pixels[k]=paper;
            }
            map.SetPixels32(pixels);map.Apply();map.wrapMode=TextureWrapMode.Clamp;
            return map;
        }
    }
}
