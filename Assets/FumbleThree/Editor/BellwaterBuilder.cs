using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Linq;

namespace FumbleThree.Editor
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static partial class BellwaterBuilder
    {
        const string ScenePath="Assets/Scenes/Bellwater.unity";
        static Material paint, glow, water;
        static Transform Node(string name,Transform parent=null,Vector3 p=default)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition=p;
            return t;
        }
        static void Ground(Transform parent,string name,Vector3 p,Vector3 size,float yaw=0)
        {
            var obj=Node(name,parent,p);
            obj.localRotation=Quaternion.Euler(0,yaw,0);
            obj.gameObject.AddComponent<BoxCollider>().size=size;
        }
        static Material Surface(string name,float mode=0,bool isSky=false)
        {
            string path=PaintMesh.Folder+"/"+name+".mat";
            Shader shader=Shader.Find(isSky?"FumbleThree/Valley Sky":"FumbleThree/Painted");
            if(!shader || ShaderUtil.ShaderHasError(shader)) throw new System.Exception("Check shader "+name);
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat)
            {
                mat=new Material(shader);
                AssetDatabase.CreateAsset(mat,path);
            }
            if(!isSky) mat.SetFloat("_Surface",mode);
            EditorUtility.SetDirty(mat);
            return mat;
        }
        [MenuItem("Fumble Three/Build or regenerate Bellwater %#&b")]
        public static void Generate()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(!AssetDatabase.IsValidFolder(PaintMesh.Folder)) AssetDatabase.CreateFolder("Assets/FumbleThree/Art","Bellwater");
            if(!AssetDatabase.IsValidFolder("Assets/FumbleThree/Prefabs")) AssetDatabase.CreateFolder("Assets/FumbleThree","Prefabs");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            rng=new System.Random(317);
            paint=Surface("Paint");
            glow=Surface("Glow",1);
            water=Surface("Lagoon",2);
            RenderSettings.skybox=Surface("Island sky",0,true);
            LandscapeMaterials();
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=26;
            RenderSettings.fogEndDistance=331;
            RenderSettings.fogColor=new Color(.69f,.866f,.952f);
            var root=Node("Bellwater");
            current=root.gameObject.AddComponent<Bellwater>();
            var game=current;
            game.speaker=root.gameObject.AddComponent<AudioSource>();
            game.pickup=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_PositiveSound01.ogg");
            game.splash=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_Respawn.ogg");
            game.land=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/TimmyRobot/Sfx/Player_Land.wav");
            game.hud=root.gameObject.AddComponent<BellwaterHUD>();
            game.hud.world=game;
            game.hud.font=AssetDatabase.LoadAssetAtPath<Font>("Assets/SourceFiles/Fonts/Inter-Variable.ttf");
            game.sun=Node("Sun",root).gameObject.AddComponent<Light>();
            game.sun.type=LightType.Directional;
            game.sun.shadows=LightShadows.Soft;
            game.sun.shadowBias=.035f;
            game.sun.shadowNormalBias=.14f;
            game.sun.transform.rotation=Quaternion.Euler(34,-47,0);
            game.sun.color=new Color(1,.91f,.799f);
            game.sun.intensity=1.63f;
            RenderSettings.sun=game.sun;
            game.view=Node("Main Camera",root).gameObject.AddComponent<Camera>();
            game.view.tag="MainCamera";
            game.view.nearClipPlane=.065f;
            game.view.farClipPlane=1690;
            game.view.gameObject.AddComponent<AudioListener>();
            game.TitleView();
            var world=Node("Valley",root);
            Grade(game);
            Landscape(world,game);
            Crossings(world,game);
            SkyFerry(world);
            Camper(root);
            Outfit(root);
            Wildlife(root);
            game.truck.gameObject.layer=2;
            game.truck.transform.rotation=Quaternion.Euler(0,57,0);
            game.walker=Node("Fumple motor",root).gameObject.AddComponent<CharacterController>();
            game.walker.gameObject.layer=2;
            game.walker.radius=.43f;
            game.walker.height=1.49f;
            game.walker.center=Vector3.up*.751f;
            game.walker.skinWidth=.03f;
            game.walker.minMoveDistance=0;
            game.walker.stepOffset=.22f;
            game.crew=new Fumple[3];
            for(int i=0;i<3;i++)
            {
                game.crew[i]=Friend(i,game.walker.transform);
                game.crew[i].transform.localPosition=new Vector3((i-1)*1.87f,0,i==1?-.16f:.07f);
                game.crew[i].transform.localRotation=Quaternion.Euler(0,180+12*(i-1),0);
                PrefabUtility.RecordPrefabInstancePropertyModifications(game.crew[i].transform);
            }
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("Scene save failed");
            RegisterScene();
            if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.LookAt(new Vector3(0,1,0),Quaternion.Euler(9,0,0),3.7f);
            Selection.activeGameObject=root.gameObject;
            AssetDatabase.SaveAssets();
            CheckRules();
            Debug.Log("BELLWATER SCENE READY");
        }
        static void RegisterScene()
        {
            var scenes=EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath).ToList();
            scenes.Insert(0,new EditorBuildSettingsScene(ScenePath,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Fumble Three/Check outing rules")]
        public static void CheckRules()
        {
            void Check(bool valid) { if(!valid) throw new System.Exception("Bellwater rule check failed"); }
            var trip=new Outing();
            Check(!trip.Spend()&&!trip.Deliver()&&!trip.Borrow());
            trip.Start(); trip.Advance(3,false);
            Check(trip.Seconds==0&&!trip.Spend()&&!trip.Deliver());
            trip.Advance(1,true);
            Check(trip.Borrow()&&!trip.Borrow()&&!trip.BridgeUp);
            trip.Fall();
            Check(trip.Seconds==4&&trip.HasGlobe&&trip.Falls==1&&trip.Spend()&&!trip.Spend()&&trip.BridgeUp);
            Check(trip.Deliver()&&!trip.Deliver()&&!trip.KeptCharge);
            trip.Start();
            Check(trip.Falls==0&&trip.Seconds==0&&trip.Borrow()&&trip.Deliver()&&trip.KeptCharge);
            Debug.Log("BELLWATER RULES PASS");
        }
        [MenuItem("Fumble Three/Build Windows player %#&w")]
        public static void Windows()
        {
            CheckRules();
            RegisterScene();
            Directory.CreateDirectory("Builds/Bellwater04");
            var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/Bellwater04/Fumble Three.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Windows build failed.");
            Debug.Log("BELLWATER WINDOWS READY");
        }
    }
}
