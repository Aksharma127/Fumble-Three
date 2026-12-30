using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.TextAnchor;

namespace FumbleThree
{
    public sealed class BellwaterHUD : MonoBehaviour
    {
        public Bellwater world;
        public Font font;
        static readonly Color Navy=Hex("192722"), Snow=Hex("f2ecdb"), Honey=Hex("e9ae62"),
            Mint=Hex("acc9ac"), Shade=new(.037f,.064f,.055f,.68f);
        static Color Hex(string value) { ColorUtility.TryParseHtmlString("#"+value,out var c); return c; }
        static readonly string[] Names = {"AKSHIT","UDIT","SAHIL"};

        GUIStyle label;
        float scale, w, h;
        Vector2 pointer, stick, thumb;
        int moveId=-1, lookId=-1, brakeId=-1;
        bool touch;
        Rect Safe => Screen.safeArea;
        void Awake() => touch=Application.isMobilePlatform;
        void Size()
        {
            scale=Mathf.Min(Safe.height/720f,Safe.width/960f);
            scale=Mathf.Max(.15f,scale);
            w=Safe.width/scale; h=Safe.height/scale;
        }
        Vector2 UI(Vector2 p) => new((p.x-Safe.xMin)/scale,(Safe.yMax-p.y)/scale);
        Rect Center(float y,float width,float height) => new((w-width)*.5f,y,width,height);
        Rect Action => new(w-186,h-155,162,64);
        Rect Jump => new(w-169,h-82,145,60);
        Rect Charge => new(w-202,h-227,178,61);
        Rect MapKey=>new(w-165,88,70,48);
        Rect CampKey=>new(23,144,181,48);
        Rect GatherKey=>new(23,199,181,48);
        Rect BuildKey(int i)=>new(23,210+48*i,253,42);
        Rect Pause => new(w-82,22,58,54);
        Rect Aim => new(w-85,88,61,48);
        Rect Pick => new(55,h-118,312,55);
        Rect Board=>new(w-197,h-87,173,47);
        Rect Furniture(int i)=>new(44,h*.5f-185+i*44,222,38);
        Rect First => Center(h*.5f+64,330,57);
        Rect Second => Center(h*.5f+130,330,51);
        Rect Card(int i)=>new(55+i*106,h-178,99,40);

        static void RectFill(Rect rect,Color c,float r=5)
        {
            GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,r);
        }
        static Rect Shift(Rect rect,float dx,float dy) { rect.x+=dx; rect.y+=dy; return rect; }
        void Text(Rect r,string str,int size,Color col,TextAnchor anchor=MiddleCenter,bool bold=true)
        {
            label.fontSize=size;
            label.alignment=anchor;
            label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.normal.textColor=col;
            float desiredWidth=label.CalcSize(new GUIContent(str)).x;
            if(desiredWidth>r.width-15) label.fontSize=Mathf.Max(10,Mathf.FloorToInt(size*(r.width-15)/desiredWidth));
            GUI.Label(r,str,label);
        }
        static void Rotate(float degrees,Vector2 p)
        {
            GUI.matrix=GUI.matrix*Matrix4x4.Translate(p)*Matrix4x4.Rotate(Quaternion.Euler(0,0,degrees))*Matrix4x4.Translate(-p);
        }
        void Button(Rect rect,string text,Color color,int size=21)
        {
            bool hover=!touch&&rect.Contains(pointer);
            RectFill(Shift(rect,0,2),Navy,5);
            RectFill(rect,hover?Color.Lerp(color,Color.white,.29f):color,5);
            Text(rect,text,size,Navy);
        }
        public Intent Read()
        {
            Size();
            var cmd=new Intent();
            var k=Keyboard.current;
            if(k!=null)
            {
                cmd.move=new((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                cmd.look.x=((k.rightArrowKey.isPressed?1:0)-(k.leftArrowKey.isPressed?1:0))*Time.deltaTime*125;
                cmd.use=k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame;
                cmd.jump=k.spaceKey.wasPressedThisFrame || (world.driving&&k.spaceKey.isPressed&&world.game.InPlay&&!world.paused);
                cmd.spend=k.qKey.wasPressedThisFrame;
                cmd.menu=k.escapeKey.wasPressedThisFrame;
                cmd.recenter=k.tabKey.wasPressedThisFrame;
                cmd.rescue=k.rKey.wasPressedThisFrame;
                cmd.camp=k.bKey.wasPressedThisFrame;
                cmd.gather=k.fKey.wasPressedThisFrame;
                cmd.map=k.mKey.wasPressedThisFrame;
                if(k.digit1Key.wasPressedThisFrame)cmd.craft=1;
                if(k.digit2Key.wasPressedThisFrame)cmd.craft=2;
                if(k.digit3Key.wasPressedThisFrame)cmd.craft=3;
                if(k.tKey.wasPressedThisFrame)cmd.craft=4;
                if(k.gKey.wasPressedThisFrame)cmd.craft=5;
                cmd.back=k.cKey.wasPressedThisFrame;
                cmd.camera=cmd.back;
                cmd.board=k.vKey.wasPressedThisFrame;
                cmd.horn=k.hKey.wasPressedThisFrame;
                cmd.lights=k.lKey.wasPressedThisFrame;
                cmd.sprint=k.shiftKey.isPressed;
                cmd.evade=k.leftCtrlKey.wasPressedThisFrame;
                cmd.stow=k.xKey.wasPressedThisFrame;
                cmd.turn=(k.rKey.wasPressedThisFrame?1:0)-(k.qKey.wasPressedThisFrame?1:0);
                if(world.cabin.editing)
                    for(int index=0;index<9;index++)
                        if(k[(Key)((int)Key.Digit1+index)].wasPressedThisFrame)cmd.slot=index+1;
                if(world.cabin.inside||world.cabin.cockpit)
                    cmd.look.y=((k.upArrowKey.isPressed?1:0)-(k.downArrowKey.isPressed?1:0))*Time.deltaTime*77;
                cmd.cycle=(k.rightArrowKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame?1:0)-(k.leftArrowKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame?1:0);
                if(k.digit1Key.wasPressedThisFrame) cmd.cycle= -world.selected;
                if(k.digit2Key.wasPressedThisFrame) cmd.cycle=1-world.selected;
                if(k.digit3Key.wasPressedThisFrame) cmd.cycle=2-world.selected;
                if(k.anyKey.wasPressedThisFrame) touch=false;
            }
            var mouse=Mouse.current;
            if(mouse!=null)
            {
                cmd.pointer=mouse.position.ReadValue();
                pointer=UI(cmd.pointer);
                cmd.cancel=mouse.rightButton.wasPressedThisFrame;
                if(mouse.leftButton.wasPressedThisFrame) { touch=false; Tap(pointer,ref cmd); }
                if(mouse.rightButton.isPressed) cmd.look+=mouse.delta.ReadValue()*.174f;
            }
            var panel=Touchscreen.current;
            if(panel!=null)
            {
                foreach(TouchControl finger in panel.touches)
                {
                    if(!finger.press.isPressed&&!finger.press.wasReleasedThisFrame) continue;
                    touch=true;
                    int id=finger.touchId.ReadValue();
                    if(finger.press.wasReleasedThisFrame)
                    {
                        if(moveId==id) moveId=-1;
                        if(lookId==id) lookId=-1;
                        if(brakeId==id) brakeId=-1;
                        continue;
                    }
                    var pos=UI(finger.position.ReadValue());
                    if(finger.press.wasPressedThisFrame)
                    {
                        if(Tap(pos,ref cmd))
                        {
                            if(Jump.Contains(pos)&&world.driving) brakeId=id;
                        }
                        else if(pos.x<w*.45f) {moveId=id; stick=pos;}
                        else lookId=id;
                    }
                    if(moveId==id)
                    {
                        thumb=Vector2.ClampMagnitude(pos-stick,64);
                        cmd.move=new Vector2(thumb.x,-thumb.y)/64;
                    }
                    if(lookId==id) cmd.look+=finger.delta.ReadValue()*(.21f/scale);
                    if(brakeId==id) cmd.jump=true;
                }
            }
            return cmd;
        }
        bool Tap(Vector2 pos,ref Intent cmd)
        {
            if(world.game.Phase==Stage.Crew)
            {
                if(Pick.Contains(pos)) cmd.use=true;
                else for(int i=0;i<3;i++) if(Card(i).Contains(pos)) cmd.cycle=i-world.selected;
            }
            else if(world.paused||world.game.Phase==Stage.Result)
            {
                if(First.Contains(pos)) cmd.use=true;
                if(Second.Contains(pos)) cmd.back=true;
            }
            else if(world.cabin.editing)
            {
                for(int i=0;i<9;i++)if(Furniture(i).Contains(pos)){cmd.slot=i+1;return true;}
                if(new Rect(w-243,h*.5f+114,193,44).Contains(pos))cmd.camp=true;
                else cmd.click=true;
            }
            else if(world.camp.mapOpen||MapKey.Contains(pos))cmd.map=true;
            else if(Pause.Contains(pos)) cmd.menu=true;
            else if((world.cabin.inside||world.driving||world.cabin.canBoard)&&Board.Contains(pos)&&!touch)cmd.board=true;
            else if(CampKey.Contains(pos))cmd.camp=true;
            else if(GatherKey.Contains(pos))cmd.gather=true;
            else if(world.camp.NearCamp&&pos.x<277&&pos.y>=257&&pos.y<=494)
            {
                for(int i=1;i<=5;i++)if(BuildKey(i).Contains(pos))cmd.craft=i;
            }
            else if(Aim.Contains(pos)) cmd.recenter=true;
            else if(Action.Contains(pos)) cmd.use=true;
            else if(Jump.Contains(pos)) cmd.jump=true;
            else if(Charge.Contains(pos)&&world.Position.z>10&&world.game.Phase==Stage.Charged) cmd.spend=true;
            else return false;
            return true;
        }

        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint) return;
            Size();
            label ??= new GUIStyle(GUI.skin.label){font=font,padding=new RectOffset(0,0,0,0),clipping=TextClipping.Overflow,wordWrap=false};
            GUI.matrix=Matrix4x4.TRS(new Vector3(Safe.xMin,Screen.height-Safe.yMax,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(world.game.Phase==Stage.Crew) Title();
            else if(world.paused||world.game.Phase==Stage.Result) Panel();
            else if(world.camp.mapOpen)Atlas();
            else if(world.cabin.inside) Cabin();
            else if(touch)Hud();
            else Field();
            GUI.matrix=Matrix4x4.identity;
        }
        void Title()
        {
            var shade=new Color(.028f,.054f,.045f,.85f);
            for(int j=0;j<80;j++)
            {
                shade.a=.91f*(1-Mathf.SmoothStep(0,1,j/79f));
                float a=Mathf.Round(j*w*.0079f*scale)/scale;
                float b=Mathf.Round((j+1)*w*.0079f*scale)/scale;
                RectFill(new(a,0,b-a,h),shade,0);
            }
            var peak=new Vector2(57,79);
            Line(peak,peak+new Vector2(20,-27),2.9f,Honey);
            Line(peak+new Vector2(20,-27),peak+new Vector2(41,0),2.9f,Honey);
            Line(peak+new Vector2(30,-13),peak+new Vector2(41,-24),2.9f,Honey);
            Line(peak+new Vector2(41,-24),peak+new Vector2(58,0),2.9f,Honey);
            Text(new(133,46,310,39),"B E L L W A T E R   /   0 4",15,Snow,MiddleLeft);
            Text(new(49,h*.28f,395,91),"FUMBLE",78,Snow,MiddleLeft);
            Text(new(49,h*.28f+75,395,91),"THREE",78,Honey,MiddleLeft);
            Text(new(55,h*.28f+181,405,41),"A road through the cloud forest.",20,Snow,MiddleLeft,false);
            Text(new(55,h-227,313,31),"T R A V E L L E R",14,Mint,MiddleLeft);
            for(int i=0;i<3;i++)
            {
                var r=Card(i);
                bool active=i==world.selected;
                RectFill(r,active?Snow:Navy,4);
                Text(r,Names[i],14,active?Navy:Snow);
            }
            Button(Pick,"START ROAD TRIP",Honey,18);
            Text(new(55,h-51,322,27),"A / D   Choose            Enter   Set out",14,Snow,MiddleLeft,false);
        }
        void Cabin()
        {
            var c=world.cabin;
            if(c.editing)
            {
                float y=h*.5f;
                RectFill(new(25,y-271,260,516),Navy,12);
                Text(new(44,y-251,202,24),"C O A C H    /    0 3",13,Honey,MiddleLeft);
                Text(new(44,y-227,230,32),"Furnish your bus",23,Snow,MiddleLeft);
                for(int i=0;i<9;i++)
                {
                    var r=Furniture(i);
                    bool active=c.selected==i;
                    RectFill(r,active?Honey:Hex("283b34"));
                    Text(new(r.x+12,r.y,27,38),(i+1).ToString(),14,active?Navy:Honey,MiddleLeft);
                    Text(new(r.x+39,r.y,155,38),CoachCabin.Names[i],15,active?Navy:Snow,MiddleLeft);
                    if(!c.items[i].placed)Text(new(r.x+149,r.y,66,38),"STOWED",10,active?Navy:Mint,MiddleRight);
                }
                Text(new(44,y+206,227,26),"Changes save on placement",13,Mint,MiddleLeft,false);
                RectFill(new(w-263,y-181,234,360),Navy,12);
                void Row(int at,string msg,Color col,int size=15)=>Text(new(w-242,y+at,202,33),msg,size,col,MiddleLeft,false);
                Row(-163,"F L O O R    P L A N",Honey,13);
                Row(-124,"Click    Pick up or place",Snow);
                Row(-90,"Q / R    Rotate 15°",Snow);
                Row(-56,"Shift    Snap to 5 cm",Snow);
                Row(-22,"X    Stow selected item",Snow);
                Row(12,"Right click    Cancel",Snow);
                Row(46,"B    Return to cabin",Snow);
                Button(new(w-243,y+114,193,44),"Done",Honey,16);
                if(c.selected>=0)
                {
                    var ink=c.valid?Hex("9DEDB6"):Hex("FF795A");
                    for(int i=0;i<4;i++)
                    {
                        Vector2 At(int n)=>UI(world.view.WorldToScreenPoint(c.Corner(n)));
                        Line(At(i),At((i+1)%4),3,ink);
                    }
                    RectFill(Center(h-56,317,38),Navy);
                    Text(Center(h-56,317,38),c.reason,16,ink);
                }
                else TextBox(Center(h-56,291,38),world.noticeTime>0&&world.notice!=""?world.notice:"Select an item to move it",15);
                var spot=UI(world.view.WorldToScreenPoint(c.deck.TransformPoint(new Vector3(c.feet.x,.025f,c.feet.y))));
                RectFill(new(spot.x-8,spot.y-8,16,16),Navy,9);
                RectFill(new(spot.x-5,spot.y-5,10,10),Snow,6);
            }
            else
            {
                TextBox(new(24,23,210,38),"C A B I N     /     PARKED",13);
                if(c.Near(1))TextBox(Center(h-165,242,36),"F    Brew cedar tea",15);
                if(c.Near(0))TextBox(Center(h-120,217,37),world.hour<18&&world.hour>=6?"T    Rest until dusk":"T    Rest until dawn");
                if(world.noticeTime>0&&world.notice!="")TextBox(Center(23,422,38),world.notice,15);
                TextBox(Center(h-68,Mathf.Min(861,w-44),45),"WASD   Walk      Right drag   Look      B   Furnish      E   Take the wheel      V   Outside",16);
            }
        }
        void TextBox(Rect r,string str,int size=17)
        {
            RectFill(r,Navy,5);
            Text(r,str,size,Snow);
        }
        void Panel()
        {
            bool result=world.game.Phase==Stage.Result;
            RectFill(new(-w,-h,3*w,3*h),Shade,0);
            float y=h*.5f;
            RectFill(Center(y-223,528,453),Navy,33);
            Text(Center(y-201,490,43),result?(world.game.Refilled?"GLASS REFINER":world.game.KeptCharge?"CHARGE SAVED":"CASING DELIVERED"):"BELLWATER",20,Mint);
            Text(Center(y-155,496,71),result?Outing.TimeLabel(world.game.Seconds):"Paused",56,Snow);
            if(result)
            {
                Text(Center(y-85,500,35),world.game.KeptCharge?"East road powered  /  Speed boost active":"Camp signal lit  /  Bridge restored",19,Honey);
                Text(Center(y-46,500,32),(world.isRecord?"New best!    ":"")+"Falls   "+world.game.Falls,18,Snow);
            }
            else
            {
                Text(Center(y-88,500,33),"Keep the charge via the east road.",19,Snow);
                Text(Center(y-49,500,33),"Or spend it to raise the wind bridge.",19,Honey);
            }
            Text(Center(y,500,41),"Saved   "+Outing.TimeLabel(world.records.Intact)+"       Spent   "+Outing.TimeLabel(world.records.Spent),17,Mint);
            Button(First,result?"Run again":"Resume",Honey);
            Button(Second,"Change Fumple",Snow);
        }
        void Field()
        {
            var kit=world.camp;var c=world.cabin;var stock=kit.bag;
            bool drive=world.driving, wind=world.game.HasGlobe;
            var banner=new Color(.036f,.071f,.057f,.83f);
            string title=wind?(world.game.Phase==Stage.Charged?"WIND   /   CHARGED":"WIND   /   SPENT"):drive?"ON THE ROAD":"BELLWATER";
            RectFill(new(24,21,259,68),banner,6);
            Text(new(41,27,226,27),title,14,Honey,MiddleLeft);
            Text(new(41,53,224,26),wind?"Return to the bell":$"Wood  {stock.wood}     Scrap  {stock.metal}     Glass  {stock.crystals}",14,Snow,MiddleLeft,false);
            int hh=(int)world.hour,mm=(int)(world.hour*60)%60;
            TextBox(new(w-236,21,212,41),$"{hh:00}:{mm:00}       M    Road map",15);
            if(wind)TextBox(Center(23,147,38),Outing.TimeLabel(world.game.Seconds),17);
            int row=0;
            void Hint(string msg,Color accent)
            {
                float y=100+row++*37;RectFill(new(24,y,252,32),banner);
                Text(new(38,y,230,32),msg,14,accent,MiddleLeft,false);
            }
            if(c.TeaTime>0&&!drive)Hint("Tea   /   Faster dodge    "+Mathf.CeilToInt(c.TeaTime)+" s",Mint);
            if(!drive)
            {
                if(kit.nearby||kit.NearCamp)Hint(kit.pitched?"B     Pack the campsite":"B     Pitch the campsite",Snow);
                if(kit.GatherLabel.Length>0)Hint("F     "+kit.GatherLabel,Honey);
                if(kit.NearCamp)
                {
                    if(!kit.HasFire)Hint("1     Fire   /   2 wood",Snow);
                    else Hint("T     Rest by the fire",Honey);
                    if(!kit.HasTable)Hint("2     Bench   /   2 wood, 1 scrap",Snow);
                    else if(wind)Hint("G     Refill   /   2 glass",Honey);
                    if(!kit.HasSolar&&kit.HasTable)Hint("3     Solar roof   /   2 scrap",Snow);
                }
            }
            if(world.game.Phase==Stage.Charged&&world.Position.z>10)Hint("Q     Raise the bridge",Honey);
            if(wind||(!drive&&!c.canBoard&&world.AtGoal))Waypoint();
            if(world.noticeTime>0&&!string.IsNullOrEmpty(world.notice))TextBox(Center(h-137,458,40),world.notice,16);
            if(world.warning!=null)TextBox(Center(h-186,341,36),world.warning,16);
            if(drive)
            {
                RectFill(new(24,h-118,141,93),banner,6);
                Text(new(39,h-114,105,60),Mathf.RoundToInt(world.speed*3.6f).ToString("00"),44,Snow,MiddleLeft);
                Text(new(43,h-61,111,28),world.OnFastLane?"KM/H  +":"KM / H",13,Honey,MiddleLeft);
                TextBox(Center(h-68,Mathf.Min(w-423,535),41),"C   View      H   Horn      L   Lights      Space   Brake",15);
            }
            else
            {
                TextBox(new(24,h-67,371,42),"Shift   Sprint      Ctrl   Dodge      Right drag   Look",14);
                if(world.DodgeReady<1)RectFill(new(25,h-29,369*world.DodgeReady,3),Honey);
            }
            if(c.canBoard||drive)Button(Board,drive?"V   Stand up":"V   Enter cabin",Mint,16);
            if(world.UseLabel.Length>0)
                Button(new(w-197,h-143,173,45),"E   "+world.UseLabel,Honey,16);
            if(!drive&&!wind&&!c.canBoard)
                TextBox(new(w-236,69,212,37),"Bus   "+Mathf.RoundToInt(Vector3.Distance(world.Position,world.truck.transform.position))+" m      /      Tab   Wind",14);
        }
        void Hud()
        {
            bool charged=world.game.Phase==Stage.Charged;
            bool home=world.game.HasGlobe;
            RectFill(new(23,22,346,104),Navy,5);
            Text(new(44,29,299,31),home?(charged?"WIND GLOBE    /    CHARGED":"WIND GLOBE    /    SPENT"):"BELLWATER    /    FREE ROAM",16,Mint,MiddleLeft);
            Text(new(43,54,313,36),home?"Return to the bell":world.driving?"Explore the valley":world.camp.NearCamp?"Travelling camp":world.CanDrive?"Your camper bus":world.camp.nearby?"Camp or explore":"Find your camper bus",22,Snow,MiddleLeft);
            var kit=world.camp;
            var stores=kit.bag;
            Text(new(43,88,315,30),$"Timber  {stores.wood}     Scrap  {stores.metal}     Glass  {stores.crystals}",15,Mint,MiddleLeft,false);
            if(!world.driving&&!home&&(world.CanDrive||kit.NearCamp)&&world.noticeTime<=0)
                TextBox(Center(90,338,38),kit.pitched?"Pack up before driving":"Drive the bus or pitch a tent",16);
            Button(MapKey,touch?"Map":"M  Map",Snow,15);
            if(!world.driving&&(kit.nearby||kit.NearCamp))
                Button(CampKey,(touch?"":"B    ")+(kit.pitched?"Pack camp":"Pitch tent"),Honey,16);
            if(kit.GatherLabel.Length>0&&!world.driving)
                Button(GatherKey,(touch?"":"F    ")+kit.GatherLabel,Mint,16);
            if(kit.NearCamp)
            {
                Button(BuildKey(1),kit.HasFire?"Campfire built":"1   Fire  /  2 timber",kit.HasFire?Mint:Snow,16);
                Button(BuildKey(2),kit.HasTable?"Workbench built":"2   Bench  /  2 timber, 1 scrap",kit.HasTable?Mint:Snow,16);
                Button(BuildKey(3),kit.HasSolar?"Solar roof fitted":"3   Solar roof  /  2 scrap",kit.HasSolar?Mint:Snow,16);
                if(kit.HasFire)Button(BuildKey(4),world.hour>=6&&world.hour<18?"T   Rest until sunset":"T   Rest until dawn",Honey,16);
                if(kit.HasTable)Button(BuildKey(5),"G   Refill globe  /  2 glass",Honey,16);
            }
            RectFill(Center(22,175,56),Navy,5);
            Text(Center(22,175,56),home?Outing.TimeLabel(world.game.Seconds):world.driving?$"{Mathf.RoundToInt(world.speed*3.6f)} km/h":$"Bus   {Mathf.RoundToInt(Vector3.Distance(world.Position,world.truck.transform.position))} m",20,Honey);
            Button(Pause,"II",Snow);
            Button(Aim,touch?"Aim":"Tab",Snow,17);
            int hour=(int)world.hour, minute=(int)(world.hour*60)%60;
            TextBox(new(w-267,22,173,54),$"{hour:00}:{minute:00}   /   {(world.driving ? "BUS" : Names[world.selected])}",16);
            if(!kit.NearCamp&&world.noticeTime<=0&&!touch)
            {
                string tip=world.driving?"Explore the highlands  /  M for the map":
                    !home&&world.camp.nearby?"Crates and blue stone by the workshop  /  F to gather":"";
                if(tip.Length>0)TextBox(Center(h-107,511,35),tip,15);
            }
            Waypoint();
            if(world.noticeTime>0) TextBox(Center(h-181,Mathf.Min(480,w-530),43),world.notice,17);
            else if(charged&&world.Position.z>10) TextBox(Center(h-182,461,47),"Take the east road to save your charge",17);
            if(touch)
            {
                Vector2 joy=moveId<0 ? new Vector2(138,h-133):stick;
                Vector2 knob=moveId<0?joy:joy+thumb;
                RectFill(new(joy.x-82,joy.y-82,164,164),Shade,82);
                RectFill(new(knob.x-36,knob.y-36,72,72),Snow,36);
                Button(Jump,world.driving?"Brake":"Jump",Snow);
            }
            else
            {
                TextBox(new(24,h-74,532,50),world.driving?"W / S   Drive      A / D   Steer      Space   Brake      R   Rescue":
                    "WASD  Run     Space  Jump     Right drag  Look     R  Rescue",16);
            }
            if(charged && world.Position.z>10) Button(Charge,touch?"Raise bridge":"Q   Raise bridge",Mint,18);
            string action=world.UseLabel;
            if(action.Length>0) Button(Action,(touch?"":"E   ")+action,Honey,19);
            if(world.OnFastLane) TextBox(Center(93,219,39),"ROAD BOOST",18);
        }
        static void Line(Vector2 a,Vector2 b,float thickness,Color col)
        {
            var before=GUI.matrix;
            Vector2 delta=b-a;
            Rotate(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
            RectFill(new Rect(a.x,a.y-thickness*.5f,delta.magnitude,thickness),col,0);
            GUI.matrix=before;
        }
        void Atlas()
        {
            RectFill(new(-w,-h,w*3,h*3),Shade,0);
            RectFill(Center(h*.5f-324,914,648),Navy,10);
            float left=w*.5f-437,y=h*.5f-302;
            var bounds=new Rect(left,y,604,604);
            GUI.DrawTexture(bounds,world.camp.atlas);
            Vector2 Project(Vector2 p)=>bounds.center+new Vector2(p.x,-p.y)*(bounds.width/(2*TrailAtlas.Extent));
            void Dot(Vector3 where,Color col,float radius)
            {
                var p=Project(new(where.x,where.z));
                RectFill(new Rect(p.x-radius-2,p.y-radius-2,2*radius+4,2*radius+4),Navy,radius+2);
                RectFill(new Rect(p.x-radius,p.y-radius,2*radius,2*radius),col,radius);
            }
            void Route(Vector2[] points)
            {
                for(int i=1;i<points.Length;i++)Line(Project(points[i-1]),Project(points[i]),3,Snow);
            }
            Route(TrailAtlas.Road);Route(TrailAtlas.NorthFork);Route(TrailAtlas.EastFork);
            Route(new Vector2[]{new(0,3),new(19,3),new(24,10),new(24,32),new(18,40),new(0,40)});
            if(world.game.BridgeUp)Line(Project(new(0,0)),Project(new(0,42)),3,Honey);
            for(int i=0;i<TrailAtlas.Stops.Length;i++)
            {
                var p=Project(TrailAtlas.Stops[i]);
                TextBox(new(p.x-52,p.y-31,104,25),TrailAtlas.Labels[i],12);
            }
            for(int i=0;i<world.camp.stashes.Length;i++)
                if(world.camp.stashes[i].gameObject.activeSelf)Dot(world.camp.stashes[i].position,Honey,4);
            Dot(world.truck.transform.position,Mint,8);
            Dot(world.Position,Snow,4);
            float x=left+626;
            void Row(int dy,string str,int size,Color col)=>Text(new(x,y+dy,229,36),str,size,col,MiddleLeft);
            Row(3,"BELLWATER",25,Snow); Row(43,"NORTH    /    1.92 KM",14,Honey);
            Row(77,"La Gomera   /   adapted",14,Mint);
            Row(120,"White    You",16,Snow);
            Row(154,"Green    Camper bus",16,Mint);
            Row(188,"Gold      Supplies",16,Honey);
            Row(267,"Park on level ground.",15,Snow);
            Row(299,"B    Pitch or pack",16,Snow);
            Row(331,"F    Gather or mine",16,Snow);
            Row(363,"E    Drive or interact",16,Snow);
            Row(416,"Optional wind run",16,Mint);
            Row(449,"Lighthouse to bell",15,Snow);
            Row(483,world.game.BridgeUp?"Bridge open":"Bridge down",16,Honey);
            Row(510,"Terrain  •  Mapzen / USGS",12,Mint);
            Button(new(x,y+544,218,52),touch?"Close map":"M   Close map",Honey,17);
        }
        void Waypoint()
        {
            Vector3 delta=world.Goal-world.Position;
            float meters=new Vector2(delta.x,delta.z).magnitude;
            if(meters<3.25f) return;
            var point=world.view.WorldToScreenPoint(world.Goal+Vector3.up*2.95f);
            var screen=UI(point);
            bool behind=point.z<=0;
            bool left=behind?screen.x>w*.5f:screen.x<w*.5f;
            bool edge=behind||screen.x<83||screen.x>w-83||screen.y>h-185;
            float x=edge?(left?83:w-83):screen.x;
            float y=edge?h*.44f:Mathf.Max(149,screen.y);
            var r=new Rect(x-56,y-20,112,40);
            RectFill(r,Navy,20);
            Text(r,(edge&&left?"< ":"")+(world.game.HasGlobe?"Bell ":"Wind ")+Mathf.CeilToInt(meters)+" m"+(edge&&!left?" >":""),15,Honey);
        }
    }
}
