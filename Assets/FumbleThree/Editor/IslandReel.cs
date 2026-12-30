using UnityEditor.Media;
using UnityEngine;
using System.Collections;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace FumbleThree.Editor
{
    // A reproducible silent recording of the real gameplay simulation with a few tracking shots.
    static class IslandReel
    {
        public static IEnumerator Record(Bellwater w,string folder)
        {
            var road=TrailAtlas.Main;
            int Index(Vector3 at)=>System.Array.FindIndex(road,q=>Distance(q,at)<1);
            Vector3 Point(int index)
            {
                var p=road[index];
                return Physics.Raycast(p+up*6,down,out var hit,14,1)?hit.point:p;
            }
            var wait=new WaitForEndOfFrame();
            int route=Index(new(-277,-25,329));
            w.Play();
            w.hud.enabled=false;
            w.automated=true;
            var follow=w.view;
            float facing=follow.transform.eulerAngles.y;
            var dir=(Point(route+4)-Point(route));dir.y=0;dir.Normalize();
            var side=Cross(up,dir);
            Bellwater.Place(w.walker,Point(route)+up*.04f,0);
            var animator=w.Player;
            animator.transform.rotation=Quaternion.LookRotation(dir);
            var hand=Quaternion.Euler(0,-facing,0)*dir;
            var frame=new Texture2D(1280,720,TextureFormat.RGBA32,false);
            var video=new VideoTrackAttributes{width=1280,height=720,frameRate=new MediaRational(30),includeAlpha=false};
            var screen=new Texture2D(Screen.width,Screen.height,TextureFormat.RGBA32,false);
            var buffer=RenderTexture.GetTemporary(1280,720,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            void UpdateFrame()
            {
                var saved=RenderTexture.active;
                screen.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);
                screen.Apply(false);
                Graphics.Blit(screen,buffer);
                RenderTexture.active=buffer;
                frame.ReadPixels(new Rect(0,0,1280,720),0,0,false);
                frame.Apply(false);
                RenderTexture.active=saved;
            }
            void Tick(Intent input)
            {
                Physics.SyncTransforms();
                w.Step(input,1f/60);
            }
            void NewDrive(int i)
            {
                w.Play();
                var start=Point(i)+up*.068f;
                var heading=Quaternion.LookRotation(road[i+1]-road[i]).eulerAngles.y;
                Bellwater.Place(w.truck,start,heading);
                Bellwater.Place(w.walker,start+right*2.09f,0);
                Tick(new Intent{use=true});
                for(int n=0;n<25;n++)Tick(default);
                route=i+2;
            }
            void Advance(bool firstPerson)
            {
                var motor=w.truck.transform;
                if(Distance(motor.position,road[route])<10)route++;
                var turn=SignedAngle(motor.forward,road[route]-motor.position,up);
                Tick(new Intent{move=new Vector2(Clamp(turn/32,-1,1),.89f),camera=firstPerson});
            }
            for(int i=0;i<5;i++)yield return wait;
            using(var encoder=new MediaEncoder(System.IO.Path.Combine(folder,"IslandDrive.mp4"),video))
            {
                for(int f=0;f<366;f++)
                {
                    if(f<96)
                    {
                        for(int j=0;j<2;j++)
                            Tick(new Intent{move=new Vector2(hand.x,hand.z),sprint=f>=42,jump=f==34&&j==0});
                        var p=w.Position;
                        var anchor=p+up*(.825f-.47f*Max(0,p.y-Point(Index(new Vector3(-277,-25,329))).y));
                        follow.fieldOfView=42;
                        follow.transform.position=anchor+side*(3.84f+f*.007f)+dir*(2.5f-.04f*f)+up*1.02f;
                        follow.transform.LookAt(anchor+dir*.36f);
                    }
                    else
                    {
                        if(f==96)NewDrive(Index(new(-277,-25,329)));
                        if(f==240)NewDrive(Index(new(-226,8,-201))+1);
                        Advance(f==240);Advance(false);
                        if(f<240)
                        {
                            var t=w.truck.transform;
                            float swing=SmoothStep(0,1,(f-96)/143f);
                            follow.transform.position=t.TransformPoint(new Vector3(6.4f*(1-swing),2.5f+1.9f*swing,-6.5f-4*swing));
                            follow.transform.LookAt(t.position+up*1.53f+t.forward*(1.68f*swing));
                            follow.fieldOfView=45+swing*11;
                        }
                    }
                    yield return wait;
                    UpdateFrame();
                    if(f==22||f==45||f==167||f==323)
                        System.IO.File.WriteAllBytes("Logs/IslandFrame"+f+".png",frame.EncodeToPNG());
                    if(!encoder.AddFrame(frame))Debug.LogWarning("Skipped frame "+f);
                }
            }
            RenderTexture.ReleaseTemporary(buffer);
            Object.Destroy(frame);Object.Destroy(screen);
            Debug.Log("ISLAND REEL READY");
        }
    }
}
