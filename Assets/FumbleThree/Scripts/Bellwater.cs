using UnityEngine;
using static UnityEngine.Vector3;

namespace FumbleThree
{
    public struct Intent
    {
        public Vector2 move, look;
        public bool use, jump, spend, recenter, menu, back, rescue;
        public int cycle, craft;
        public bool camp,gather,map,board,camera,lights,horn,sprint,evade,click,cancel,stow;
        public int slot,turn;
        public Vector2 pointer;
    }

    public sealed class Bellwater : MonoBehaviour
    {
        [Header("Scene bindings")]
        public CharacterController walker, truck;
        public Fumple[] crew;
        public Transform chassis, bridge, orb, ferry;
        public Transform[] tires;
        public GameObject lanePower, signal;
        public MeshRenderer cell;
        public Camera view;
        public Light sun;
        public BellwaterHUD hud;
        public TravellingCamp camp;
        public CoachCabin cabin;
        public RidgeBoar[] boars;
        public AudioSource speaker;
        public AudioClip pickup, splash, land;
        [Header("Handling")]
        public float runSpeed = 7.2f, driveSpeed = 15, jumpSpeed = 8.3f;
        public float dayInMinutes = 24f;
        public readonly Outing game = new();
        public readonly BellwaterRecords records = new();
        public static readonly Vector3 Station = new(0,0,40), Camp = zero;
        public bool driving {get;private set;}
        public bool paused {get;private set;}
        public bool isRecord {get;private set;}
        public int selected {get;private set;}
        public string notice {get;private set;}
        public float noticeTime {get;private set;}
        public float hour {get;private set;} = 9;
        public float speed => driving ? Mathf.Abs(throttle) : drift.magnitude;
        public CharacterController Motor => driving ? truck : walker;
        public Vector3 Position => cabin && cabin.inside ? truck.transform.position : Motor.transform.position;
        public Vector3 Goal => game.HasGlobe ? Camp : Station;
        public bool AtGoal => Flat(Position-Goal).sqrMagnitude < 3.25f*3.25f;
        public bool CanDrive => Flat(walker.transform.position-truck.transform.position).sqrMagnitude < 3.55f*3.55f;
        public bool OnFastLane => records.Powered && Position.x > 14 && Position.x < 28 && Position.z > 0 && Position.z < 44;
        public string UseLabel => AtGoal ? (game.HasGlobe ? "Ring bell" : "Take globe") : driving ? "Exit bus" : CanDrive ? "Drive bus" : "";
        public Fumple Player => crew[selected];

        Vector3 drift, follow, dodgeVelocity;
        float dodgeTime,dodgeCooldown,hitTime,turnLean;
        public readonly CoachDynamics dynamics=new();
        public float DodgeReady=>Mathf.Clamp01(1-dodgeCooldown/1.3f);
        public string warning {get; private set;}
        float yaw, pitch, vy, jumpWindow, grace, throttle, orbitDelay, clock;
        Material sky, originalSky;
        int bank;
        [System.NonSerialized] public bool automated;
        static Vector3 Flat(Vector3 v) { v.y=0; return v; }
        static float Ease(float rate,float dt) => 1-Mathf.Exp(-rate*dt);

        void Awake()
        {
            records.Read();
            camp.Initialize(this);
            cabin.Initialize(this);
            originalSky=RenderSettings.skybox;
            sky=new Material(originalSky);
            RenderSettings.skybox=sky;
            Application.targetFrameRate=60;
            Choose();
        }
        void OnDisable()
        {
            if(!Application.isPlaying) return;
            if (RenderSettings.skybox==sky) RenderSettings.skybox=originalSky;
        }
        void OnDestroy()
        {
            if (RenderSettings.skybox==sky) RenderSettings.skybox=originalSky;
            if(sky!=null) Destroy(sky);
        }
        public void Choose()
        {
            paused=driving=false;
            camp.Pack();
            game.Choose();
            walker.enabled=false;
            walker.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            ResetTruck();
            bridge.localPosition=new(0,0,22);
            for(int i=0;i<crew.Length;i++)
            {
                crew[i].gameObject.SetActive(i==selected);
                crew[i].transform.localPosition=truck.transform.TransformPoint(new Vector3(2.16f,.015f,-1.05f));
                crew[i].transform.localRotation=Quaternion.Euler(0,114,0);
                crew[i].transform.localScale=one;
            }
            noticeTime=0;
            UpdateWorld(0);
            TitleView();
        }
        public void Play()
        {
            paused=driving=false;
            camp.Pack();
            game.Start();
            for(int i=0;i<crew.Length;i++) crew[i].gameObject.SetActive(i==selected);
            ResetTruck();
            Player.transform.SetLocalPositionAndRotation(zero,Quaternion.identity);
            Player.transform.localScale=one;
            Player.ResetPose();
            Place(walker,new(0,.06f,0),0);
            vy=throttle=grace=jumpWindow=orbitDelay=noticeTime=0;
            drift=zero;
            bank=0;
            yaw=-41; pitch=14;
            follow=Position;
            bridge.localPosition=new(0,0,22);
            UpdateWorld(0);
            Follow(0);
        }
        void ResetTruck()
        {
            cabin.ResetView();
            foreach(var animal in boars) animal.ResetAnimal();
            hitTime=dodgeTime=dodgeCooldown=0;
            warning=null;
            turnLean=0;
            Place(truck,new(-5.6f,.04f,5.1f),57);
            dynamics.Reset(this);
        }
        public static void Place(CharacterController motor,Vector3 pos,float heading)
        {
            motor.enabled=false;
            motor.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,heading,0));
            motor.enabled=true;
        }
        public void LookAt(Vector3 p)
        {
            var dir=Flat(p-Position);
            if(dir.sqrMagnitude>.01f)yaw=Quaternion.LookRotation(dir).eulerAngles.y;
            pitch=21;orbitDelay=2;
        }
        public void Rest()
        {
            bool dusk=hour>=6&&hour<18;
            hour=dusk?18.15f:6.7f;
            Say(dusk?"Sunset at camp. The lanterns are on.":"Morning at camp. Your gear is ready.",land);
        }
        public void Say(string text,AudioClip sound=null)
        {
            notice=text; noticeTime=2.45f;
            if(sound!=null) speaker.PlayOneShot(sound,.52f);
        }
        void Update()
        {
            if(!automated) Step(hud.Read(),Mathf.Min(Time.deltaTime,.08f));
        }
        public void Step(Intent input,float dt)
        {
            if(game.Phase==Stage.Crew)
            {
                selected=(selected+input.cycle+3)%3;
                for(int i=0;i<3;i++)
                {
                    crew[i].gameObject.SetActive(i==selected);
                    crew[i].transform.localScale=one*.89f;
                    crew[i].Animate(dt,0,false);
                }
                cabin.Lighting(default,dt);
                TitleView();
                UpdateWorld(dt);
                if(input.use||input.jump) Play();
                return;
            }
            if(game.Phase==Stage.Result)
            {
                if(input.back||input.menu) Choose();
                else if(input.use||input.jump) Play();
                return;
            }
            if(cabin.editing)
            {
                noticeTime-=dt;cabin.Tick(input,dt);cabin.Lighting(input,dt);return;
            }
            if(input.map&&!paused) {camp.mapOpen=!camp.mapOpen;return;}
            if(camp.mapOpen) {if(input.menu)camp.mapOpen=false;return;}
            if(input.menu) { paused=!paused; return; }
            if(paused)
            {
                if(input.back) Choose();
                else if(input.use) paused=false;
                return;
            }
            noticeTime-=dt;
            cabin.Lighting(input,dt);
            game.Advance(dt,input.move.sqrMagnitude>.01f||input.jump||input.rescue);
            hour = Mathf.Repeat(hour+dt*.4f/Mathf.Max(1,dayInMinutes),24);
            if(input.board&&!cabin.inside)
            {
                if(driving&&(!truck.isGrounded||speed>.85f))Say("Brake to a stop before standing up.");
                else if(driving||cabin.canBoard)
                {
                    driving=false;
                    vy=throttle=0;drift=zero;
                    dynamics.Park(this);
                    cabin.Board();
                    return;
                }
                else Say("Move beside the bus to board.");
            }
            if(cabin.inside)
            {
                if(input.board)
                {
                    ExitTruck();
                }
                else if(input.use)
                {
                    EnterTruck();
                    if(driving)cabin.Leave();
                }
                else cabin.Tick(input,dt);
                if(cabin.inside){UpdateWorld(dt);return;}
                input=default;
            }
            camp.Tick(input);
            if(input.use)
            {
                if(AtGoal)
                {
                    if(game.Deliver())
                    {
                        isRecord=records.Bank(game);
                        Say("Signal restored",pickup);
                        UpdateWorld(0);
                        return;
                    }
                    if(game.Borrow())
                    {
                        bank=1;
                        Say(driving?"Turn around or take the east road.":"Bridge down!  Save the charge or spend it.",pickup);
                        if(!driving) { yaw=180; drift=zero; }
                        orbitDelay=0;
                    }
                }
                else if(driving) ExitTruck();
                else if(CanDrive) EnterTruck();
                else Say("Move to the bus or the beacon.");
            }
            if(input.spend&&Position.z>10&&game.Spend()) Say("Wind released!  Bridge restored.",pickup);
            if(input.rescue) Rescue();

            yaw+=input.look.x;
            pitch=Mathf.Clamp(pitch-input.look.y,-8,61);
            if(input.look.sqrMagnitude>.001f) orbitDelay=1.6f;
            orbitDelay-=dt;
            if(input.recenter)
            {
                var dir=Flat(Goal-Position);
                if(dir.sqrMagnitude>.01f) yaw=Quaternion.LookRotation(dir).eulerAngles.y;
                pitch=17; orbitDelay=2;
            }
            if(driving){cabin.Vehicle(input,dt);Drive(input,dt);}else Walk(input,dt);
            warning=null;hitTime-=dt;
            foreach(var animal in boars)
            {
                var hint=animal.Tick(this,dt);
                if(hint!=null)warning=hint;
            }
            if(Motor.isGrounded && Mathf.Abs(Position.x)<32 && Position.y>-.2f)
            {
                if(Position.z<9.5f) bank=0;
                if(Position.z>34.5f) bank=1;
            }
            if(TrailAtlas.Wet(Position)||Mathf.Max(Mathf.Abs(Position.x),Mathf.Abs(Position.z))>TrailAtlas.Extent-3) Rescue();
            UpdateWorld(dt);
            Follow(dt);
        }
        void EnterTruck()
        {
            if(!truck.enabled) return;
            if(camp.pitched){Say("Pack the tent before driving.");return;}
            driving=true;
            walker.enabled=false;
            Player.gameObject.SetActive(false);
            vy=throttle=orbitDelay=0; drift=zero;
            yaw=truck.transform.eulerAngles.y;
            pitch=20;
            follow=Position;
            Say("Space   Brake      /      V   Stand up when stopped",land);
        }
        bool ExitTruck()
        {
            if((!cabin.inside&&!truck.isGrounded) || Mathf.Abs(throttle)>3)
            { Say("Brake on solid ground to get out."); return false; }
            var t=truck.transform;
            foreach(Vector3 dir in new[]{t.right,-t.right,-t.forward,t.forward})
            {
                var side=Position+dir*(Mathf.Abs(Vector3.Dot(dir,t.forward))>.5f?4.05f:2.31f);
                if(!Physics.Raycast(side+up*1.62f,down,out var hit,3.01f,1) || TrailAtlas.Wet(hit.point)||hit.normal.y<.715f||
                   Physics.CheckCapsule(hit.point+up*.51f,hit.point+up*1.2f,.4f)) continue;
                Place(walker,hit.point+up*.05f,0);
                driving=false;
                cabin.Leave();
                Player.gameObject.SetActive(true);
                throttle=vy=0;
                dynamics.Park(this);
                yaw=t.eulerAngles.y;pitch=17;follow=Position;drift=zero;
                return true;
            }
            Say("Find a wider spot to get out.");
            return false;
        }
        public bool BoarHit(Vector3 origin)
        {
            if(driving||cabin.inside||dodgeTime>0||hitTime>0)return false;
            hitTime=2.5f;
            game.Fall();
            drift=Flat(Position-origin).normalized*10;vy=4.2f;
            Say("Knocked back     +3 s     /     Ctrl to dodge",splash);
            return true;
        }
        void Rescue()
        {
            // Only reaching solid land changes banks. Falling halfway along either crossing cannot skip it.
            game.Fall();
            var p = new Vector3(0,.09f,bank==0?5:37);
            if(!driving && !game.HasGlobe && Distance(Position,truck.transform.position)>18)
            {
                var target=truck.transform.position+truck.transform.right*2.4f;
                if(Physics.Raycast(target+up*1.8f,down,out var safe,2.4f,1)&&!TrailAtlas.Wet(safe.point)) p=safe.point+up*.15f;
            }
            if(!driving && Flat(p-truck.transform.position).sqrMagnitude<4) p.x=2.5f;
            Place(Motor,p,bank==0?0:180);
            if(driving)dynamics.Reset(this);
            vy=throttle=0; drift=zero;
            yaw=bank==0?0:180;
            follow=p;
            Say("Back on shore    +3s",splash);
        }
        void Move(Vector3 velocity,float dt)
        {
            vy = Motor.isGrounded && vy<=0 ? -(driving?4+Mathf.Abs(throttle)*.57f:3+drift.magnitude*.32f) : Mathf.Max(-34,vy-23f*dt);
            CollisionFlags flags=Motor.Move((velocity+up*vy)*dt);
            if((flags&CollisionFlags.Above)!=0) vy=0;
            if((flags&CollisionFlags.Sides)!=0 && driving) throttle*=.94f;
        }
        void Walk(Intent cmd,float dt)
        {
            if(walker.isGrounded) grace=.105f; else grace-=dt;
            jumpWindow=cmd.jump?.135f:jumpWindow-dt;
            if(grace>0 && jumpWindow>0)
            {
                grace=jumpWindow=0; vy=jumpSpeed;
            }
            var dir=Quaternion.Euler(0,yaw,0)*new Vector3(cmd.move.x,0,cmd.move.y);
            dodgeCooldown-=dt*(cabin.TeaTime>0?1.85f:1);dodgeTime-=dt;
            if(cmd.evade&&walker.isGrounded&&dodgeCooldown<=0)
            {
                dodgeCooldown=1.3f;dodgeTime=.205f;
                dodgeVelocity=(dir.sqrMagnitude>.01f?dir.normalized:Player.transform.forward)*12.7f;
            }
            float limit=runSpeed*(OnFastLane?1.36f:1)*(cmd.sprint?1.37f:1);
            drift=MoveTowards(drift,ClampMagnitude(dir,1)*limit,dt*(walker.isGrounded?(dir.sqrMagnitude>.01f?37:48):19));
            float facing=dir.sqrMagnitude>.01f ? SignedAngle(Player.transform.forward,dir,up) : 0;
            turnLean=Mathf.Lerp(turnLean,Mathf.Clamp(facing/74f,-1,1)*Mathf.Clamp01(drift.magnitude/4),Ease(10,dt));
            if(dir.sqrMagnitude>.01f)
                Player.transform.rotation=Quaternion.RotateTowards(Player.transform.rotation,Quaternion.LookRotation(dir),dt*(walker.isGrounded?637:342));
            if(dodgeTime>0)drift=dodgeVelocity;
            Vector3 before=Position;
            Move(drift,dt);
            // The drive capsule is round. Protect both overhangs against the walking capsule as well.
            var local=truck.transform.InverseTransformPoint(Position);
            if(local.y>-.7f&&local.y<2.75f&&Mathf.Abs(local.x)<1.63f&&Mathf.Abs(local.z)<3.52f)
            {
                Vector3 offset=1.63f-Mathf.Abs(local.x)<3.52f-Mathf.Abs(local.z)?
                    right*(Mathf.Sign(local.x)*1.63f-local.x):forward*(Mathf.Sign(local.z)*3.52f-local.z);
                walker.Move(truck.transform.TransformDirection(offset)+down*.002f);
            }
            float stepDistance=Flat(Position-before).magnitude;
            if(Player.Stride(dt,stepDistance,walker.isGrounded,vy,turnLean,dodgeTime>0))cabin.Footfall(2,false);
        }
        void Drive(Intent cmd,float dt)
        {
            float top=driveSpeed*(OnFastLane?1.34f:1)*(camp.HasSolar?1.21f:1);
            int slices=Mathf.Clamp(Mathf.CeilToInt(dt*60),1,6);
            float interval=dt/slices;
            for(int i=0;i<slices;i++)
            {
                var velocity=dynamics.Step(this,cmd,interval,ref throttle,top);
                var start=Position;
                Move(velocity,interval);
                float travel=Distance(Position,start)*Mathf.Sign(throttle);
                dynamics.Pose(this,interval,throttle,Mathf.Clamp(travel,-Mathf.Abs(throttle)*interval*1.1f,Mathf.Abs(throttle)*interval*1.1f));
            }
            if(orbitDelay<=0)
            {
                yaw=Mathf.LerpAngle(yaw,truck.transform.eulerAngles.y,Ease(5.45f,dt));
                pitch=Mathf.Lerp(pitch,Mathf.Clamp(15+dynamics.Pitch*.46f,8,30),Ease(3.6f,dt));
            }
        }
        void UpdateWorld(float dt)
        {
            clock+=dt;
            var pos=bridge.localPosition;
            pos.y=Mathf.MoveTowards(pos.y,game.BridgeUp?0:-4,dt*7);
            bridge.localPosition=pos;
            bool carried=game.HasGlobe;
            orb.gameObject.SetActive(game.Phase!=Stage.Result);
            cell.enabled=game.Phase!=Stage.Spent;
            orb.position=(carried?Position+up*(driving?4.02f:2.07f):Station+up*1.51f)+up*(.104f*Mathf.Sin(clock*3));
            orb.localScale=one*(carried?.46f:1.2f);
            orb.rotation=Quaternion.Euler(0,clock*67,0);
            lanePower.SetActive(records.Powered);
            signal.SetActive(records.Repaired);
            ferry.position=new(39+Mathf.Sin(clock*.026f)*76,25+Mathf.Sin(clock*.23f)*2,92+Mathf.Sin(clock*.034f)*23);
            float sceneHour=game.Phase==Stage.Crew?17.34f:hour;
            float sunAngle=(sceneHour-6)*15;
            float light=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.16f,.45f,Mathf.Sin(sunAngle*Mathf.Deg2Rad)));
            sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(14,39,light),-56+sunAngle*.24f,0);
            sun.intensity=Mathf.Lerp(.13f,1.6f,light);
            sky.SetColor("_Horizon", Color.Lerp(new Color(.28f,.34f,.56f),new Color(.68f,.747f,.774f),light));
            float sunset=1-Mathf.Clamp01(Mathf.Abs(sceneHour-18)/1.5f);
            sky.SetColor("_Zenith", Color.Lerp(Color.Lerp(new Color(.09f,.154f,.3f),new Color(.978f,.983f,1),light),new Color(.88f,.512f,.37f),sunset*.84f));
            sky.SetColor("_Horizon",Color.Lerp(sky.GetColor("_Horizon"),new Color(.93f,.51f,.31f),sunset));
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(new Color(.13f,.203f,.39f),new Color(.62f,.697f,.738f),light),new Color(.74f,.44f,.35f),sunset*.74f);
        }
        public void TitleView()
        {
            if(truck){
                view.fieldOfView=Mathf.Max(36,2*Mathf.Atan(.49f/view.aspect)*Mathf.Rad2Deg);
                view.transform.position=truck.transform.TransformPoint(new Vector3(9.54f,1.83f,6.53f));
                view.transform.LookAt(truck.transform.TransformPoint(new Vector3(.05f,1.56f,-2.43f)));
                return;
            }
            view.fieldOfView=38;
            view.transform.SetPositionAndRotation(new(0,1.91f,-6.64f),Quaternion.Euler(7.25f,0,0));
        }
        void Follow(float dt)
        {
            if(cabin.cockpit&&driving){cabin.View(dt);follow=Position;return;}
            float t=Ease(14,dt);
            follow=Lerp(follow,Position,t);
            follow.y=Mathf.Lerp(follow.y,Position.y,t*.4f);
            var rot=Quaternion.Euler(camp.NearCamp?Mathf.Max(18,pitch):pitch,yaw,0);
            float distance=driving?11.7f:camp.NearCamp?8.35f:5.9f;
            Vector3 pivot=follow+up*(driving?2.51f:1.27f);
            Vector3 back=rot*Vector3.back;
            if(Physics.SphereCast(pivot,.18f,back,out var hit,distance,1,QueryTriggerInteraction.Ignore))
                distance=Mathf.Max(.8f,hit.distance-.12f);
            view.fieldOfView=driving?60+Mathf.Min(9,speed*.44f):55+Mathf.Clamp((speed-runSpeed)*1.2f,0,4);
            view.transform.SetPositionAndRotation(pivot+back*distance,rot);
        }
    }
}
