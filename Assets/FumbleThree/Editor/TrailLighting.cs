using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace FumbleThree.Editor
{
    static partial class BellwaterBuilder
    {
        static Material soil, fir, fabric, oak;
        static T Save<T>(T data,string name) where T:UnityEngine.Object
        {
            string path=PaintMesh.Folder+"/"+name+".asset";
            data.name=name;
            var existing=AssetDatabase.LoadAssetAtPath<T>(path);
            if(!existing) {AssetDatabase.CreateAsset(data,path);return data;}
            EditorUtility.CopySerialized(data,existing);
            EditorUtility.SetDirty(existing);
            UnityEngine.Object.DestroyImmediate(data);
            return existing;
        }

        // Periodic FBM, finite-difference normals, surface roughness and cavity
        // visibility share a linear RGBA texture. No seam at a tile boundary.
        static Texture2D Grain(string name,float fine,int seed)
        {
            const int n=256;
            var map=new Texture2D(n,n,TextureFormat.RGBA32,true,true){anisoLevel=4,wrapMode=TextureWrapMode.Repeat};
            var heights=new float[n*n];
            var texels=new Color32[n*n];
            float Noise(float x,float y,float f)
            {
                float a=x*f+seed,b=y*f+37;
                float u=x*x*(3-2*x),v=y*y*(3-2*y);
                return Lerp(Lerp(PerlinNoise(a,b),PerlinNoise(a-f,b),u),
                    Lerp(PerlinNoise(a,b-f),PerlinNoise(a-f,b-f),u),v);
            }
            for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            {
                float u=x/(float)n,v=y/(float)n;
                heights[x+y*n]=.31f*Noise(u,v,5)+.29f*Noise(u,v,13)+.25f*Noise(u,v,34)+.15f*Noise(u,v,99);
            }
            float H(int x,int y)=> heights[(x&(n-1))+n*(y&(n-1))];
            for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            {
                var v=new Vector3((H(x-1,y)-H(x+1,y))*fine,(H(x,y-1)-H(x,y+1))*fine,1).normalized;
                float center=H(x,y),cavity=0;
                for(int r=1;r<=16;r*=2)
                    cavity+=Max(0,(H(x+r,y)+H(x-r,y)+H(x,y+r)+H(x,y-r))*.25f-center);
                texels[x+n*y]=new Color(v.x*.5f+.5f,v.y*.5f+.5f,Clamp(.69f+1.55f*(center-.5f),.28f,.96f),Max(.46f,1-cavity*.94f));
            }
            map.SetPixels32(texels);map.Apply();
            return Save(map,name);
        }
        static void Finish(Material m,Texture2D data,float strength,float scale,float scattering)
        {
            m.SetTexture("_Grain",data);
            m.SetFloat("_Relief",strength);
            m.SetFloat("_Meters",scale);
            m.SetFloat("_Scatter",scattering);
            EditorUtility.SetDirty(m);
        }
        static void LandscapeMaterials()
        {
            soil=Surface("Riverbed",3);
            fir=Surface("Pine needles",4);
            fabric=Surface("Fleece",5);
            var coarse=Grain("Granite - NR AO",11,73);
            var fine=Grain("Canvas - NR AO",6,11);
            Finish(paint,fine,.18f,1.45f,.025f);
            Finish(glow,fine,0,1,0);
            Finish(fabric,fine,.27f,.52f,.41f);
            Finish(fir,coarse,.39f,2.1f,.74f);
            Finish(soil,coarse,.39f,2.9f,.035f);
            Finish(water,coarse,.85f,10,0);
            void SetMaps(Material material,string name,string id,string property)
            {
                string file="Assets/FumbleThree/Art/"+name+"_"+id+"_1k.jpg";
                var mapImporter=(TextureImporter)AssetImporter.GetAtPath(file);
                if(mapImporter.sRGBTexture!=(id=="diff")||mapImporter.anisoLevel!=4)
                {
                    mapImporter.sRGBTexture=id=="diff";
                    mapImporter.anisoLevel=4;
                    mapImporter.SaveAndReimport();
                }
                material.SetTexture(property,AssetDatabase.LoadAssetAtPath<Texture2D>(file));
            }
            oak=Surface("Oiled ash",6);
            Finish(oak,fine,.113f,.6f,.017f);
            foreach(var m in new[]{soil,oak})
            {
                var title=m==soil?"rock_face":"wood_table_001";
                SetMaps(m,title,"diff","_Cliff");
                SetMaps(m,title,"nor_gl","_CliffNormal");
                SetMaps(m,title,"arm","_CliffARM");
                EditorUtility.SetDirty(m);
            }
            string path="Assets/FumbleThree/Art/Kloofendal.hdr";
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            if(importer.textureShape!=TextureImporterShape.Texture2D || importer.textureCompression!=TextureImporterCompression.Uncompressed || importer.sRGBTexture)
            {
                importer.textureShape=TextureImporterShape.Texture2D;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.sRGBTexture=false;
                importer.wrapMode=TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
            var sky=RenderSettings.skybox;
            sky.SetTexture("_Panorama",AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            sky.SetFloat("_Exposure",1.4f);
            sky.SetColor("_Zenith",Color.white);
            sky.SetColor("_Horizon",new Color(.65f,.73f,.78f));
            EditorUtility.SetDirty(sky);
        }
        static void Grade(Bellwater g)
        {
            var camera=g.view.GetUniversalAdditionalCameraData();
            camera.renderPostProcessing=true;
            camera.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            string path=PaintMesh.Folder+"/Highland film.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!profile)
            {
                profile=ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile,path);
            }
            T Setting<T>() where T:VolumeComponent
            {
                if(!profile.TryGet<T>(out var item))
                {
                    item=profile.Add<T>();
                    AssetDatabase.AddObjectToAsset(item,profile);
                }
                EditorUtility.SetDirty(item);
                return item;
            }
            Setting<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var color=Setting<ColorAdjustments>();
            color.postExposure.Override(.48f);
            color.contrast.Override(-6);
            color.saturation.Override(-10);
            var tone=Setting<SplitToning>();
            tone.shadows.Override(new Color(.45f,.493f,.53f));
            tone.highlights.Override(new Color(.55f,.513f,.46f));
            tone.balance.Override(-10);
            Setting<Vignette>().intensity.Override(.164f);
            var bloom=Setting<Bloom>();
            bloom.threshold.Override(1.03f);
            bloom.intensity.Override(.19f);
            EditorUtility.SetDirty(profile);
            var volume=Node("Highland film grade",g.transform).gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            volume.priority=30;
            volume.sharedProfile=profile;
        }
    }
}
