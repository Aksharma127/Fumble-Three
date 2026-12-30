using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.IO;

namespace FumbleThree.Editor
{
    static class BellwaterChecks
    {
        const string Key="FumbleThree.RunChecks";
        [InitializeOnLoadMethod]
        static void Init()
        {
            EditorApplication.playModeStateChanged-=OnState;
            EditorApplication.playModeStateChanged+=OnState;
        }

        [MenuItem("Fumble Three/Test both routes in Play Mode %#&t")]
        static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().name!="Bellwater")
            {
                Debug.LogWarning("Open Bellwater in Edit Mode before running the route checks.");
                return;
            }
            SessionState.SetBool(Key,true);
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("Fumble Three/Capture field guide %#&g")]
        static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().name!="Bellwater")return;
            SessionState.SetBool(Key+".photos",true);
            EditorApplication.EnterPlaymode();
        }
        static System.Collections.IEnumerator Photos(Bellwater w)
        {
            w.automated=true;
            w.speaker.mute=true;
            w.camp.ResetForChecks();
            w.cabin.TestSlot(Guid.NewGuid().ToString("N"));
            string folder=Path.GetFullPath("Docs/FieldGuide");
            Directory.CreateDirectory(folder);
            var wait=new WaitForEndOfFrame();
            for(int j=0;j<12;j++){w.Step(default,1f/60);yield return wait;}
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Crew.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.Play();
            w.Step(new Intent{map=true},.016f);
            for(int i=0;i<5;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Roads.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.Step(new Intent{map=true},.016f);
            w.Step(new Intent{camp=true},.016f);
            w.Step(new Intent{craft=1},.016f);
            for(int i=0;i<30;i++){w.Step(default,.016f);yield return wait;}
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Camp.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.hud.enabled=false;
            w.camp.bag.gear=7;
            w.camp.table.gameObject.SetActive(true);
            w.Rest();
            w.Step(default,.016f);
            var center=w.camp.site;
            w.view.fieldOfView=56;
            w.view.transform.position=center.TransformPoint(new Vector3(5.4f,3.1f,-10.6f));
            w.view.transform.LookAt(center.TransformPoint(new Vector3(-.5f,1.14f,-1.5f)));
            for(int i=0;i<10;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Lanterns.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.Rest();
            w.Step(default,.016f);
            w.camp.Pack();
            Bellwater.Place(w.truck,new Vector3(-6,.04f,4.8f),37);
            Bellwater.Place(w.walker,new Vector3(-3.6f,.06f,3.7f),0);
            w.Player.transform.rotation=Quaternion.Euler(0,110,0);
            w.view.fieldOfView=51;
            w.view.transform.position=new Vector3(3.85f,2.49f,2.88f);
            w.view.transform.LookAt(new Vector3(-5.4f,1.91f,6.3f));
            for(int i=0;i<9;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Camper.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.view.transform.position=new Vector3(-4,2.45f,9.6f);
            w.view.transform.LookAt(new Vector3(-52,4.6f,27));
            for(int i=0;i<9;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Shore.png"));
            var mirror=Shader.GetGlobalTexture("_LakeReflection") as RenderTexture;
            if(mirror)
            {
                var prior=RenderTexture.active;
                RenderTexture.active=mirror;
                var image=new Texture2D(mirror.width,mirror.height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,mirror.width,mirror.height),0,0);
                image.Apply();
                File.WriteAllBytes("Logs/LakePass.png",image.EncodeToPNG());
                UnityEngine.Object.Destroy(image);
                RenderTexture.active=prior;
            }
            for(int i=0;i<10;i++)yield return wait;
            w.Play();
            Bellwater.Place(w.walker,new Vector3(-3.6f,.04f,4.5f),0);
            w.Step(new Intent{board=true},.016f);
            for(int j=0;j<8;j++){w.Step(default,.016f);yield return wait;}
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Cabin.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.Step(new Intent{camp=true},.016f);
            w.hud.enabled=true;
            for(int j=0;j<8;j++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Layout.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.Step(new Intent{camp=true},.016f);
            w.Step(new Intent{use=true},.016f);
            var line=TrailAtlas.Main;
            int Index(Vector3 location)=>System.Array.FindIndex(line,t=>Vector3.Distance(t,location)<2);
            void PlaceCoach(int at)
            {
                var p=line[at];
                var dir=(line[at+1]-line[at]).normalized;
                if(Physics.Raycast(p+Vector3.up*10,Vector3.down,out var ray,25,1))p.y=ray.point.y;
                Bellwater.Place(w.truck,p+Vector3.up*.05f,Quaternion.LookRotation(dir).eulerAngles.y);
                Physics.SyncTransforms();
                w.dynamics.Park(w);
            }
            PlaceCoach(Index(new Vector3(-148,17,-132))+2);
            w.Step(new Intent{camera=true,lights=true},.016f);
            for(int j=0;j<165;j++){w.Step(default,.016f);if(j%12==0)yield return wait;}
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Cockpit.png"));
            for(int i=0;i<6;i++)yield return wait;
            w.hud.enabled=false;
            w.view.fieldOfView=49;
            w.view.transform.position=w.boars[0].transform.position+new Vector3(2.8f,1.28f,3.4f);
            w.view.transform.LookAt(w.boars[0].transform.position+Vector3.up*.69f);
            for(int i=0;i<8;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Wildlife.png"));
            for(int i=0;i<6;i++)yield return wait;
            PlaceCoach(Index(new Vector3(455,-47,3))+4);
            var coach=w.truck.transform;
            w.view.transform.position=coach.TransformPoint(new Vector3(7.71f,2.16f,6.22f));
            w.view.transform.LookAt(coach.position+Vector3.up*1.5f);
            w.view.fieldOfView=42;
            for(int i=0;i<9;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Grade.png"));
            for(int i=0;i<5;i++)yield return wait;
            w.view.fieldOfView=52;
            w.view.transform.position=new Vector3(475,144,-390);
            w.view.transform.LookAt(new Vector3(186,-37,-480));
            for(int i=0;i<9;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Coast.png"));
            for(int i=0;i<6;i++)yield return wait;
            PlaceCoach(Index(new Vector3(-277,-25,329)));
            w.view.transform.position=coach.TransformPoint(new Vector3(-1.6f,4.24f,-10));
            w.view.transform.LookAt(coach.position+Vector3.up*1.41f+coach.forward*3);
            w.view.fieldOfView=54;
            for(int i=0;i<9;i++)yield return wait;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Woodland.png"));
            for(int i=0;i<6;i++)yield return wait;
            yield return IslandReel.Record(w,folder);
            w.cabin.ClearTest();
            Debug.Log("BELLWATER FIELD GUIDE READY");
            EditorApplication.ExitPlaymode();
        }

        static void OnState(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Key+".photos",false))
            {
                SessionState.SetBool(Key+".photos",false);
                EditorApplication.delayCall+=()=>{
                    var w=UnityEngine.Object.FindAnyObjectByType<Bellwater>();
                    if(w)w.StartCoroutine(Photos(w));
                    else EditorApplication.ExitPlaymode();
                };
                return;
            }
            if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Key,false)) return;
            SessionState.SetBool(Key,false);
            EditorApplication.delayCall+=Test;
        }

        static void Test()
        {
            var world=UnityEngine.Object.FindAnyObjectByType<Bellwater>();
            if(!world) { Debug.LogError("Bellwater missing"); EditorApplication.ExitPlaymode(); return; }
            var slot=Guid.NewGuid().ToString("N");
            var records=world.records;
            world.automated=true;
            world.cabin.horn.mute=true;
            world.speaker.mute=true;
            world.camp.ResetForChecks();
            records.UseTestSlot(slot);
            world.cabin.TestSlot(slot);
            void Verify(bool flag,string name)
            {
                if(!flag) throw new Exception($"BELLWATER FAIL {name} at {world.Position} in {world.game.Phase}");
                Debug.Log("BELLWATER OK "+name);
            }
            void Tick(Intent cmd=default,int count=1)
            {
                for(int i=0;i<count;i++)
                {
                    Physics.SyncTransforms();
                    world.Step(cmd,1f/60);
                }
            }
            void WalkTo(float x,float z)
            {
                Vector3 target=new(x,0,z);
                for(int i=0;i<640;i++)
                {
                    var delta=target-world.Position;
                    delta.y=0;
                    if(delta.magnitude<.52f) break;
                    var dir=Quaternion.Euler(0,-world.view.transform.eulerAngles.y,0)*delta.normalized;
                    Tick(new Intent{move=new Vector2(dir.x,dir.z)});
                }
                Tick(default,12);
                Verify(Vector2.Distance(new Vector2(x,z),new Vector2(world.Position.x,world.Position.z))<1,"walk "+x+", "+z);
            }
            var use=new Intent{use=true};
            try
            {
                world.Choose();
                Tick(new Intent{cycle=1});
                Tick(use); Tick(default,20);
                Verify(world.Player.style==1&&world.walker.isGrounded,"crew and ground");
                Tick(new Intent{jump=true}); Tick(default,12);
                Verify(world.Position.y>.7f,"jump");
                Tick(default,50);
                Tick(new Intent{menu=true});
                float pausedTime=world.game.Seconds;
                Tick(default,10);
                Verify(world.paused&&pausedTime==world.game.Seconds,"pause freezes timer");
                Tick(use);
                WalkTo(0,40); Tick(use); Tick(default,46);
                Verify(world.game.Phase==Stage.Charged&&world.bridge.position.y<-3,"bridge sinks");
                Tick(new Intent{move=Vector2.up},85); Tick(default,23);
                Verify(world.game.Falls==1&&world.Position.z>34&&world.game.HasGlobe,"fall stays on north bank");
                Tick(new Intent{spend=true}); Tick(default,52);
                Verify(world.bridge.position.y==0&&world.game.Phase==Stage.Spent,"wind raises bridge");
                WalkTo(0,0); Tick(use);
                Verify(world.game.Phase==Stage.Result&&records.Repaired&&!records.Powered,"spent delivery");
                Tick(use);
                WalkTo(0,40); Tick(use);
                WalkTo(17,40); WalkTo(24,32); WalkTo(24,9); WalkTo(18,3); WalkTo(5,3); WalkTo(0,0);
                Tick(use);
                Verify(world.game.Phase==Stage.Result&&world.game.KeptCharge&&world.game.Falls==0&&world.lanePower.activeSelf,"intact detour");
                var readback=new BellwaterRecords();
                readback.UseTestSlot(slot);
                Verify(readback.Spent>0&&readback.Intact>0&&readback.Powered,"save readback");
                Tick(new Intent{back=true}); Tick(new Intent{cycle=1}); Tick(use);
                Verify(world.Player.style==2,"third Fumple");
                WalkTo(-3.6f,4.5f);
                Tick(use);
                Verify(world.driving,"enter bus");
                var start=world.Position;
                Tick(new Intent{move=new Vector2(.15f,1)},53);
                Verify(Vector3.Distance(start,world.Position)>2.5f&&world.speed>5,"accelerate and steer");
                Tick(new Intent{jump=true},35); Tick(use);
                Verify(!world.driving&&world.walker.enabled,"brake and exit");
                world.Choose();Tick(use);Tick(default,8);
                Tick(new Intent{camp=true});
                Verify(world.camp.pitched&&!world.camp.packed.activeSelf,"pitch camp");
                Tick(new Intent{craft=1});
                Verify(world.camp.HasFire&&world.camp.hearth.gameObject.activeInHierarchy,"campfire");
                Tick(new Intent{camp=true});
                Verify(!world.camp.pitched&&world.camp.packed.activeSelf,"pack tent");
                Tick(new Intent{map=true});
                Verify(world.camp.mapOpen&&world.camp.atlas!=null,"atlas");
                Tick(new Intent{map=true});
                var stone=world.camp.seams[0];
                stone.Load(0);
                var before=stone.GetComponent<MeshFilter>().sharedMesh.vertexCount;
                Verify(stone.Extract()&&stone.GetComponent<MeshCollider>().sharedMesh.vertexCount!=before,"smooth voxel excavation");
                var trip=new Outing();trip.Start();trip.Borrow();trip.Spend();
                Verify(trip.Recharge()&&!trip.BridgeUp&&trip.Spend()&&!trip.Recharge(),"one refill per trip");
                WalkTo(4,1);
                Tick(new Intent{gather=true});
                Verify(world.camp.bag.wood==3&&world.camp.bag.metal==2,"gather supplies");
                WalkTo(0,0);Tick(new Intent{camp=true});
                Tick(new Intent{craft=2});
                Verify(world.camp.HasTable&&world.camp.table.gameObject.activeInHierarchy,"craft bench");
                Tick(new Intent{camp=true});
                // Use a verified roadside pitch on the north fork.
                Bellwater.Place(world.truck,new Vector3(0,.04f,65),0);
                Bellwater.Place(world.walker,new Vector3(3,.05f,65),0);
                Tick(default,10);Tick(new Intent{camp=true});
                Verify(world.camp.pitched&&world.camp.table.gameObject.activeInHierarchy&&world.camp.site.position.z>55,"relocate and redeploy gear");
                var cab=world.cabin;
                Tick(new Intent{camp=true});Tick(new Intent{board=true});
                Verify(cab.inside&&!world.driving,"board cabin on foot");
                Tick(new Intent{board=true});
                Verify(!cab.inside&&world.walker.enabled,"exit parked bus before driving");
                Tick(new Intent{board=true});
                Verify(cab.inside&&cab.footsteps.Length>0&&cab.footsteps[0]!=null,"board again with footstep sounds");
                for(int i=0;i<cab.items.Length;i++)
                    Verify(cab.CanFit(i,cab.items[i]),"starter "+CoachCabin.Names[i]+"  "+cab.reason);
                var oldFeet=cab.feet;
                Tick(new Intent{move=Vector2.up},108);
                Verify(Vector2.Distance(cab.feet,oldFeet)>1.17f,"walk through cabin");
                Tick(new Intent{gather=true});
                Verify(cab.TeaTime>89,"brew tea at kitchen");
                float previousHour=world.hour;
                Tick(new Intent{craft=4});
                Verify(Mathf.Abs(world.hour-previousHour)>2,"sleep in bed");
                Tick(new Intent{camp=true});
                Verify(cab.editing&&!cab.roof.gameObject.activeInHierarchy,"overhead layout");
                var bed=cab.items[0];
                Verify(!cab.CanFit(0,new CoachCabin.Cargo(1.2f,0))&&!cab.CanFit(0,new CoachCabin.Cargo(.715f,-1.54f)),"reject wall and overlapping furniture");
                Tick(new Intent{slot=1});
                Tick(new Intent{click=true,pointer=world.view.WorldToScreenPoint(cab.deck.TransformPoint(new Vector3(1.22f,0,0)))});
                Verify(!cab.valid&&cab.selected==0&&cab.items[0].point==bed.point,"invalid placement preserved bed");
                var testPoint=new Vector3(-.68f,0,-1.58f);
                var pixel=world.view.WorldToScreenPoint(cab.deck.TransformPoint(testPoint));
                Tick(new Intent{click=true,pointer=pixel});
                Verify(cab.selected<0&&Mathf.Abs(cab.items[0].point.x-testPoint.x)<.003f,"drag and place bed "+cab.feet+" "+cab.reason+" at "+cab.preview.point);
                Tick(new Intent{slot=4});
                Tick(new Intent{stow=true});
                Verify(!cab.items[3].placed&&!cab.fittings[3].gameObject.activeSelf,"stow chair");
                Tick(new Intent{slot=4});
                var chairPoint=new Vector3(-.71f,0,-.19f);
                Tick(new Intent{turn=6,click=true,pointer=world.view.WorldToScreenPoint(cab.deck.TransformPoint(chairPoint))});
                Verify(cab.items[3].placed&&cab.items[3].angle==90,"rotate and retrieve chair");
                Tick(new Intent{camp=true});Tick(new Intent{use=true});
                Verify(!cab.inside&&world.driving,"take wheel");
                Tick(new Intent{camera=true,lights=true,horn=true});
                Verify(cab.cockpit&&cab.highBeams.activeSelf&&cab.hornTime>0,"cockpit lamps horn");
                var departure=world.Position;
                Tick(new Intent{move=new Vector2(.077f,1)},90);
                Tick(new Intent{jump=true},45);
                Verify(Vector3.Distance(departure,world.Position)>6&&Vector3.Distance(cab.deck.InverseTransformPoint(cab.fittings[0].position),testPoint)<.005f,"bed stayed put during drive");
                Tick(new Intent{board=true});
                Verify(cab.inside&&!world.driving,"stop and stand");
                cab.items[0]=bed;
                cab.Load();
                Verify(Mathf.Abs(cab.items[0].point.x-testPoint.x)<.003f&&cab.items[3].angle==90,"reload saved cabin");
                Tick(new Intent{board=true});
                Verify(!cab.inside&&!world.driving&&world.walker.enabled,"exit cabin");
                world.Play();Tick(default,10);
                Tick(new Intent{evade=true,move=Vector2.right});
                Verify(world.DodgeReady<.1f,"dodge and cooldown");
                var boar=world.boars[0];
                Bellwater.Place(world.walker,boar.den+Vector3.forward*6,0);
                Tick(default,4);
                Verify(boar.mode==RidgeBoar.Mode.Warn,"wild boar warning");
                Tick(default,78);
                Verify(boar.mode==RidgeBoar.Mode.Charge,"committed charge");
                Tick(default,40);
                Verify(world.game.Falls==1&&boar.mode==RidgeBoar.Mode.Recover,"charge knockback "+boar.mode+" "+boar.transform.position+" falls "+world.game.Falls);
                world.Choose();Tick(use);Tick(default,10);
                Bellwater.Place(world.truck,boar.den+Vector3.left*8,0);
                Bellwater.Place(world.walker,boar.den+Vector3.left*6,0);
                Tick(use);Tick(new Intent{horn=true});
                Verify(boar.mode==RidgeBoar.Mode.Flee,"horn clears wildlife");
                IslandChecks.Run(world);
                Debug.Log("BELLWATER PLAY TEST PASS");
            }
            catch(Exception ex) { Debug.LogException(ex); }
            finally
            {
                world.cabin.ClearTest();
                records.ClearTestSlot();
                EditorApplication.ExitPlaymode();
            }
        }
    }
}
