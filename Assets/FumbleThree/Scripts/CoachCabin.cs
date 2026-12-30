using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace FumbleThree
{
    // The same local coordinates drive the models, the floor plan and collision on foot.
    public sealed class CoachCabin : MonoBehaviour
    {
        public Transform deck, roof, wheel;
        public GameObject highBeams, brakes;
        public Transform[] fittings;
        public static readonly string[] Names={"Pine bed","Field kitchen","Oak table","Canvas chair","Gear chest","Hurricane lamp","Fern","Trail rug","Bedside locker"};
        static readonly Vector2[] Size={new(.83f,1.91f),new(.55f,1.17f),new(.63f,.86f),new(.56f,.55f),new(.61f,.47f),new(.235f,.235f),new(.36f,.36f),new(.69f,1.91f),new(.51f,.48f)};
        static readonly Vector2 Entry=new(.55f,1.57f);
        const int Rug=7;
        const string SaveKey="FumbleThree.Bellwater.Coach.1";
        [System.Serializable] public struct Cargo
        {
            public Vector2 point;
            public float angle;
            public bool placed;
            public Cargo(float x,float z,float yaw=0,bool show=true){point=new(x,z);angle=yaw;placed=show;}
        }
        [System.Serializable] class Plan {public Cargo[] items;}
        static Cargo[] Starter()=>new Cargo[]{
            new(-.657f,-1.74f),new(.81f,-.837f),new(-.767f,.625f),new(-.75f,-.138f),
            new(.754f,-2.46f),new(.246f,-2.656f),new(.87f,-1.835f),new(.115f,-.84f),new(.835f,.353f)};
        Bellwater w;
        string key=SaveKey;
        public Cargo[] items {get;private set;}
        public bool inside {get;private set;}
        public bool editing {get;private set;}
        public bool cockpit {get;private set;}
        public bool lights {get;private set;}
        public int selected {get;private set;}=-1;
        public Vector2 feet {get;private set;}
        public Cargo preview {get;private set;}
        public bool valid {get;private set;}
        public string reason {get;private set;}
        public bool canBoard=>!inside && !w.driving && Distance(w.Position,w.truck.transform.position)<4.85f;
        public float hornTime {get;private set;}
        public AudioSource horn;
        public AudioClip[] footsteps;
        AudioSource engine;
        float cadence,load;
        int foot;
        public float tea {get;private set;}
        public float TeaTime=>tea;
        public void Footfall(float distance,bool timber)
        {
            cadence+=distance;
            if(cadence<(timber?.68f:1.51f))return;
            cadence=0;
            if(footsteps.Length>0)
                w.speaker.PlayOneShot(footsteps[foot++%footsteps.Length],timber?.17f:.123f);
        }
        // Model the exhaust as a repeating pressure pulse with two uneven firings per revolution.
        void MakeEngine()
        {
            engine=horn.gameObject.AddComponent<AudioSource>();
            engine.loop=true;engine.playOnAwake=false;engine.volume=0;
            var clip=AudioClip.Create("Trail diesel",48000,1,24000,false);
            var data=new float[48000];
            var rng=new System.Random(772);
            float noise=0;
            for(int i=0;i<data.Length;i++)
            {
                float t=i/24000f,cycles=2*PI*t;
                float a=cycles*28+.058f*Sin(2*cycles)+.018f*Sin(7*cycles);
                float pulse=Pow(.5f+.5f*Sin(a),6);
                noise=.86f*noise+.14f*((float)rng.NextDouble()*2-1);
                data[i]=(.38f*Sin(2*a)+.21f*Sin(3*a)+.09f*Sin(4*a)+.05f*Sin(7*a))*(.92f+.08f*Sin(.5f*a))
                        +noise*(.11f+pulse*.58f);
            }
            clip.SetData(data,0);
            engine.clip=clip;
        }
        void LateUpdate()
        {
            if(!engine)return;
            if(w.automated||!w.driving||w.paused||w.camp.mapOpen||!w.game.InPlay)
            {
                if(engine.isPlaying)engine.Stop();
                return;
            }
            if(!engine.isPlaying)engine.Play();
            float v=w.speed;
            float gear=v<5?0:v<10?1:v<16?2:3;
            float rev=1+v*.168f-.47f*gear+.19f*load;
            engine.pitch=Lerp(engine.pitch,rev,Time.deltaTime*6);
            engine.volume=Lerp(engine.volume,.079f+.05f*load+(w.dynamics.Dirt?.067f:.033f)*Clamp01(v/16),Time.deltaTime*8);
        }
        public bool Near(int i)=>items[i].placed&&Gap(items[i],Size[i],feet)<.92f;
        float yaw,pitch,bob,step,steer;
        Vector2 velocity;
        public void Initialize(Bellwater owner)
        {
            w=owner;
            // A short two-reed horn sound. Keep it independent of the time scale.
            var tone=AudioClip.Create("Air horn",19200,1,32000,false);
            var wave=new float[19200];
            for(int j=0;j<wave.Length;j++)
            {
                float t=j/32000f,phase=t*2*PI;
                float envelope=Min(1,t*43)*Clamp01((.53f-t)*9);
                wave[j]=(.45f*Sin(phase*327)+.32f*Sin(phase*403)+.11f*Sin(phase*654)+.06f*Sin(phase*1209))*envelope;
            }
            tone.SetData(wave,0);horn.clip=tone;MakeEngine();
            Load();
            ResetView();
        }
        public void Load()
        {
            items=Starter();
            if(PlayerPrefs.HasKey(key))
            {
                try
                {
                    var saved=JsonUtility.FromJson<Plan>(PlayerPrefs.GetString(key));
                    if(saved?.items?.Length==Names.Length)
                    {
                        items=saved.items;
                        for(int i=0;i<items.Length;i++) if(items[i].placed&&!CanFit(i,items[i],false))
                        {items=Starter();break;}
                    }
                }
                catch(System.ArgumentException){items=Starter();}
            }
            Apply();
        }
#if UNITY_EDITOR
        public void SetStarterInEditor(){items=Starter();Apply();}
        public void TestSlot(string id)
        {
            key=SaveKey+".test."+id;
            Load();
        }
        public void ClearTest(){if(key!=SaveKey)PlayerPrefs.DeleteKey(key);key=SaveKey;}
#endif
        void OnDestroy()
        {
            if(Application.isPlaying&&engine&&engine.clip)Destroy(engine.clip);
            if(Application.isPlaying && horn && horn.clip)Destroy(horn.clip);
            Shader.SetGlobalVector("_HeadOrigin",Vector4.zero);
            Shader.SetGlobalVector("_CabinLight",Vector4.zero);
        }
        void Save()
        {
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new Plan{items=items}));
            PlayerPrefs.Save();
        }
        void Display(int i,Cargo piece)
        {
            var prop=fittings[i];
            prop.gameObject.SetActive(piece.placed);
            prop.SetLocalPositionAndRotation(new(piece.point.x,0,piece.point.y),Quaternion.Euler(0,piece.angle,0));
        }
        void Apply(){for(int i=0;i<items.Length;i++) Display(i,items[i]);}
        static Vector2 Axis(float angle)=>new(Cos(angle*Deg2Rad),-Sin(angle*Deg2Rad));
        static Vector2 Perp(Vector2 a)=>new(-a.y,a.x);
        static float Gap(Cargo item,Vector2 size,Vector2 p)
        {
            Vector2 x=Axis(item.angle),d=p-item.point;
            return new Vector2(Max(0,Abs(Vector2.Dot(d,x))-size.x*.5f),
                Max(0,Abs(Vector2.Dot(d,Perp(x)))-size.y*.5f)).magnitude;
        }
        static float Extent(Vector2 axis,Vector2 x,Vector2 size)=>
            .5f*(Abs(Vector2.Dot(axis,x))*size.x+Abs(Vector2.Dot(axis,Perp(x)))*size.y);
        static bool Overlap(Cargo a,Vector2 sa,Cargo b,Vector2 sb)
        {
            var ax=Axis(a.angle);var bx=Axis(b.angle);
            bool Apart(Vector2 dir)=>Abs(Vector2.Dot(a.point-b.point,dir))>=Extent(dir,ax,sa)+Extent(dir,bx,sb)+.009f;
            return !(Apart(ax)||Apart(Perp(ax))||Apart(bx)||Apart(Perp(bx)));
        }
        public bool CanFit(int i,Cargo a,bool respectPlayer=true)
        {
            reason="Keep inside the wood floor";
            if(!float.IsFinite(a.angle)||!float.IsFinite(a.point.x)||!float.IsFinite(a.point.y))return false;
            var x=Axis(a.angle);var size=Size[i];
            float dz=Extent(Vector2.up,x,size);
            if(Abs(a.point.x)+Extent(Vector2.right,x,size)>1.109f||a.point.y-dz< -2.87f||a.point.y+dz>1.95f)return false;
            if(i!=Rug)
            {
                reason="Keep the cab and door clear";
                if(Gap(a,size,Entry)<.33f||Overlap(a,size,new Cargo(-.54f,1.925f),new(.85f,1.075f)))return false;
                reason="Move away from your feet";
                if(respectPlayer&&Gap(a,size,feet)<.205f)return false;
                for(int j=0;j<items.Length;j++)
                    if(i!=j&&j!=Rug&&items[j].placed&&Overlap(a,size,items[j],Size[j]))
                    {reason="Overlaps "+Names[j].ToLowerInvariant();return false;}
            }
            reason="Ready to place";
            return true;
        }
        public Vector3 Corner(int n)
        {
            var half=Size[selected]*.5f;
            Vector2 x=Axis(preview.angle),v=preview.point+x*(n==0||n==3?-half.x:half.x)+Perp(x)*(n<2?-half.y:half.y);
            return deck.TransformPoint(new Vector3(v.x,.012f,v.y));
        }
        public void ResetView()
        {
            inside=cockpit=editing=false;
            selected=-1;roof.gameObject.SetActive(true);
            Apply();
            hornTime=0;steer=0;tea=0;
            wheel.localRotation=Quaternion.Euler(28,0,0);
            brakes.SetActive(false);
            highBeams.SetActive(lights);
            Shader.SetGlobalVector("_HeadOrigin",zero);
        }
        public void Board()
        {
            inside=true;cockpit=false;
            feet=Entry;
            velocity=Vector2.zero;
            yaw=192;pitch=13;bob=step=0;
            w.Player.gameObject.SetActive(false);
            w.walker.enabled=false;
            
            View(0);
            w.Say("B   Arrange furniture      /      V   Step outside");
        }
        public void Leave()
        {
            if(editing) TogglePlan();
            inside=cockpit=false;
            selected=-1;
        }
        void TogglePlan()
        {
            editing=!editing;
            selected=-1;
            Apply();
            roof.gameObject.SetActive(!editing);
            w.Say("");
        }
        public void Select(int i)
        {
            Apply();
            selected=i;
            if(i<0)return;
            var item=items[i];item.placed=true;preview=item;
            valid=CanFit(i,item);
        }
        public void AimAt(Vector2 p,float turn)
        {
            var item=preview;
            item.angle=Repeat(item.angle+turn,360);
            item.point=p;preview=item;
            valid=CanFit(selected,item);
            if(Abs(p.x)>1.28f||Abs(p.y) > 3f)fittings[selected].gameObject.SetActive(false);
            else Display(selected,item);
        }
        public void Drop(bool store=false)
        {
            if(selected<0||(!valid&&!store))return;
            var part=store?items[selected]:preview;
            part.placed=!store;
            items[selected]=part;
            Save();
            Select(-1);
            w.Say(store?"Stowed in the bus":"Secured for the drive",w.land);
        }
        void Arrange(Intent cmd)
        {
            if(cmd.menu||cmd.cancel)
            {
                if(selected!=-1) Select(-1); else TogglePlan();
                return;
            }
            if(cmd.slot>0) {Select(cmd.slot-1);return;}
            var ray=w.view.ScreenPointToRay(cmd.pointer);
            var floor=new Plane(deck.up,deck.position);
            if(!floor.Raycast(ray,out float along))return;
            var local=deck.InverseTransformPoint(ray.GetPoint(along));
            Vector2 p=new(local.x,local.z);
            if(selected<0)
            {
                if(cmd.click)
                {
                    for(int j=0;j<items.Length;j++)
                        if(j!=Rug&&items[j].placed&&Gap(items[j],Size[j],p)<.035f){Select(j);return;}
                    if(items[Rug].placed&&Gap(items[Rug],Size[Rug],p)<.02f)Select(Rug);
                }
                return;
            }
            if(cmd.sprint)p=new(Round(p.x*20)/20,Round(p.y*20)/20);
            AimAt(p,cmd.turn*15);
            if(cmd.stow) Drop(true);
            else if(cmd.click||cmd.use) Drop();
        }
        bool Free(Vector2 p)
        {
            if(Abs(p.x)>.914f||p.y< -2.67f||p.y>2.21f)return false;
            if(p.x<.07f&&p.y>1.22f)return false;
            for(int j=0;j<items.Length;j++)if(j!=Rug&&items[j].placed&&Gap(items[j],Size[j],p)<.184f)return false;
            return true;
        }
        public void Tick(Intent cmd,float dt)
        {
            if(cmd.camp){TogglePlan();View(0);return;}
            if(editing){Arrange(cmd);View(0);return;}
            if(cmd.gather)
            {
                if(!Near(1))w.Say("Stand beside the kitchen to brew cedar tea.");
                else
                {
                    tea=90;
                    w.Say("Cedar tea    /    Faster dodge recovery for 90 s",w.pickup);
                }
            }
            if(cmd.craft==4)
            {
                if(w.game.HasGlobe)w.Say("Deliver the globe before sleeping.");
                else if(Near(0)) w.Rest(); else w.Say("Stand next to the bed to rest.");
            }
            if(cmd.recenter){yaw=192;pitch=13;}
            yaw+=cmd.look.x;
            pitch=Clamp(pitch-cmd.look.y,-69,79);
            var x=Axis(yaw);
            velocity=Vector2.MoveTowards(velocity,(x*cmd.move.x+Perp(x)*cmd.move.y).normalized*(cmd.sprint?2.42f:1.54f),10*dt);
            var before=feet;
            int steps=Max(1,CeilToInt(velocity.magnitude*dt/.065f));
            for(int i=0;i<steps;i++)
            {
                Vector2 a=feet+Vector2.right*velocity.x*(dt/steps);
                if(Free(a))feet=a;
                a=feet+Vector2.up*velocity.y*(dt/steps);
                if(Free(a))feet=a;
            }
            Footfall(Vector2.Distance(before,feet),true);
            step+=Vector2.Distance(before,feet)*7;
            bob=Lerp(bob,feet==before?0:.017f,dt*14);
            View(dt);
        }
        public void View(float dt)
        {
            var cam=w.view;
            if(editing)
            {
                cam.fieldOfView=57;
                cam.transform.SetPositionAndRotation(deck.TransformPoint(new Vector3(0,8.38f,0)),deck.rotation*Quaternion.Euler(90,0,0));return;
            }
            if(!inside&&!cockpit)return;
            cam.fieldOfView=cockpit?77:76;
            var eye=cockpit?new Vector3(-.51f,1.35f,1.813f):new Vector3(feet.x,1.283f+bob*Sin(step),feet.y);
            cam.transform.SetPositionAndRotation(deck.TransformPoint(eye),deck.rotation*Quaternion.Euler(pitch,yaw,0));
        }
        public void Vehicle(Intent cmd,float dt)
        {
            if(cmd.camera)
            {
                cockpit=!cockpit;yaw=0;pitch=12;
            }
            if(cockpit)
            {
                yaw=Clamp(yaw+cmd.look.x,-91,91);pitch=Clamp(pitch-cmd.look.y,-34,49);
                if(cmd.recenter){yaw=0;pitch=9;}
            }
            load=Abs(cmd.move.y);
            steer=Lerp(steer,-w.dynamics.Angle*4.32f,dt*12);
            wheel.localRotation=Quaternion.Euler(28,0,steer);
            brakes.SetActive(cmd.jump);
            if(cmd.horn&&hornTime<.35f)
            {
                hornTime=1.8f;horn.Play();w.Say("Horn sounded   /   Nearby boars scatter");
            }
        }
        public void Lighting(Intent cmd,float dt)
        {
            tea=Max(tea-dt,0);
            hornTime=Max(hornTime-dt,0);
            if(cmd.lights)lights=!lights;
            highBeams.SetActive(lights);
            Vector3 pos=deck.TransformPoint(new Vector3(0,1.53f,-.6f));
            Shader.SetGlobalVector("_CabinLight",new Vector4(pos.x,pos.y,pos.z,editing?2.3f:1.32f));
            var front=deck.TransformPoint(new Vector3(0,.43f,3.09f));
            Shader.SetGlobalVector("_HeadOrigin",new Vector4(front.x,front.y,front.z,lights?1:0));
            Shader.SetGlobalVector("_HeadAxis",deck.forward);
            if(!w.driving)brakes.SetActive(false);
        }
    }
}
