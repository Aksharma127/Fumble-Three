using UnityEngine;
using static UnityEngine.Vector3;

namespace FumbleThree
{
    public sealed class TravellingCamp : MonoBehaviour
    {
        const string Key="FumbleThree.Bellwater.Outfit.2";
        [System.Serializable]
        public class Manifest
        {
            public int wood=2,metal,crystals,looted,gear;
            public int[] cuts;
        }
        public GameObject packed, panel;
        public Texture2D atlas;
        public Transform site, hearth, table;
        public Transform[] stashes;
        public Driftstone[] seams;
        public ParticleSystem motes,sparks;
        public Manifest bag {get;private set;}
        public bool pitched=>site.gameObject.activeSelf;
        public bool HasFire=>(bag.gear&1)!=0;
        public bool HasTable=>(bag.gear&2)!=0;
        public bool HasSolar=>(bag.gear&4)!=0;
        public bool nearby=>Vector3.Distance(world.Position,world.truck.transform.position)<8.5f;
        public bool NearCamp=>pitched&&(nearby||Distance(world.Position,site.position)<6.5f);
        public string GatherLabel=>closestCache>=0?"Take supplies":closestVein>=0?"Mine glass":"";
        public bool mapOpen;
        Bellwater world;
        int closestCache=-1,closestVein=-1;

        public void Initialize(Bellwater owner)
        {
            world=owner;
            bag=JsonUtility.FromJson<Manifest>(PlayerPrefs.GetString(Key,""))??new Manifest();
            if(bag.cuts==null||bag.cuts.Length!=seams.Length)bag.cuts=new int[seams.Length];
            for(int i=0;i<seams.Length;i++)seams[i].Load(Mathf.Clamp(bag.cuts[i],0,4));
            for(int i=0;i<stashes.Length;i++)stashes[i].gameObject.SetActive((bag.looted&(1<<i))==0);
            Pack();
        }
#if UNITY_EDITOR
        public void ResetForChecks()
        {
            if(!world.automated)return;
            bag=new Manifest{cuts=new int[seams.Length]};
            foreach(var s in stashes)s.gameObject.SetActive(true);
            foreach(var seam in seams)seam.Load(0);
            Pack();
        }
#endif
        void Save()
        {
            if(world.automated)return;
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(bag));
            PlayerPrefs.Save();
        }
        public void Pack()
        {
            mapOpen=false;
            site.gameObject.SetActive(false);
            packed.SetActive(true);
            panel.SetActive(HasSolar);
            Shader.SetGlobalVector("_FireWorld",Vector4.zero);
        }
        void OnDisable()=>Shader.SetGlobalVector("_FireWorld",Vector4.zero);

        bool ClearSpot(Vector3 p,Quaternion orientation)
        {
            // Require solid, level land under the tent, bench and fire ring.
            for(int z=-5;z<=2;z++) for(int x=-2;x<=4;x++)
            {
                var test=p+orientation*new Vector3(x,0,z);
                if(!Physics.Raycast(test+up*2.2f,down,out var hit,2.6f,1) ||
                    Mathf.Abs(hit.point.y-p.y)>.29f || hit.normal.y<.95f || TrailAtlas.Wet(hit.point)) return false;
            }
            return !Physics.CheckBox(p+orientation*new Vector3(.78f,1.33f,-1.5f),new Vector3(3.32f,1,3.55f),orientation,1);
        }
        public bool Pitch()
        {
            if(world.driving||!nearby||pitched) return false;
            var bus=world.truck.transform;
            for(int i=0;i<8;i++)
            {
                Quaternion rot=Quaternion.AngleAxis((i*45)+bus.eulerAngles.y,up);
                Vector3 p=bus.position+rot*new Vector3(5.45f,0,1.15f);
                if(Distance(p,world.Position)<3.68f || Distance(p,Bellwater.Camp)<4 || Distance(p,Bellwater.Station)<4)continue;
                if(!Physics.Raycast(p+up*2,down,out var hit,3.4f,1)||!ClearSpot(hit.point,rot))continue;
                site.SetPositionAndRotation(hit.point,rot);
                packed.SetActive(false);
                site.gameObject.SetActive(true);
                ShowGear();
                return true;
            }
            return false;
        }
        void ShowGear()
        {
            hearth.gameObject.SetActive(HasFire);
            table.gameObject.SetActive(HasTable);
            panel.SetActive(HasSolar);
        }
        void Make(int type)
        {
            if(!NearCamp){world.Say("Pitch camp beside the bus first.");return;}
            int flag=1<<(type-1);
            if((bag.gear&flag)!=0){world.Say("Already part of your camp.");return;}
            int timber=type==3?0:2,metal=type-1;
            if(type==3&&!HasTable){world.Say("Build the workbench first.");return;}
            if(bag.wood<timber||bag.metal<metal){world.Say("Find more supplies by the marked cabins.");return;}
            bag.wood-=timber;bag.metal-=metal;bag.gear|=flag;
            ShowGear();Save();
            world.Say(type==1?"Fire lit. Rest until sunset or dawn.":type==2?"Workbench ready. Refine weather glass.":"Solar roof fitted. Bus speed increased.",world.pickup);
        }
        void Gather()
        {
            if(closestCache>=0)
            {
                bag.looted|=1<<closestCache;
                stashes[closestCache].gameObject.SetActive(false);
                bag.wood+=3;bag.metal+=2;
                world.Say("Collected 3 timber and 2 scrap.",world.land);
            }
            else if(closestVein>=0&&seams[closestVein].Extract())
            {
                bag.crystals++;
                bag.cuts[closestVein]=seams[closestVein].mined;
                world.Say("Weather glass  +1",world.pickup);
            }
            else { world.Say("Look for banded rock or a supply crate."); return; }
            Save();
        }

        public void Tick(Intent cmd)
        {
            closestCache=closestVein=-1;
            motes.transform.position=world.Position+up*2;
            if(pitched&&HasFire)
            {
                Vector3 p=hearth.position+up*.69f;
                Shader.SetGlobalVector("_FireWorld",new Vector4(p.x,p.y,p.z,4.85f+.41f*Mathf.Sin(Time.time*15)));
            }
            if(world.driving)
            {
                if(cmd.camp)world.Say("Stop the bus and step out to make camp.");
                return;
            }
            for(int i=0;i<stashes.Length;i++)
                if(stashes[i].gameObject.activeSelf&&Distance(world.Position,stashes[i].position)<3.1f)closestCache=i;
            for(int i=0;i<seams.Length;i++)
                if(seams[i].mined<4&&Distance(world.Position,seams[i].transform.position)<4.1f)closestVein=i;
            if(cmd.camp)
            {
                if(pitched&&NearCamp){Pack();world.Say("Camp packed. Gear secured on the roof.",world.land);}
                else if(pitched||!nearby)world.Say("Move closer to your bus.");
                else if(Pitch()){world.LookAt(site.position);world.Say("Tent pitched. Build gear with your supplies.",world.land);}
                else world.Say("Park on wider, flatter ground.");
            }
            else if(cmd.gather)Gather();
            else if(cmd.craft>=1&&cmd.craft<=3) Make(cmd.craft);
            else if(cmd.craft==4&&NearCamp)
            {
                if(!HasFire)world.Say("Build a fire to sleep here.");
                else if(world.game.HasGlobe)world.Say("Deliver the globe before sleeping.");
                else world.Rest();
            }
            else if(cmd.craft==5&&NearCamp)
            {
                if(!HasTable||bag.crystals<2)world.Say("Requires a workbench and 2 weather glass.");
                else if(world.game.Recharge())
                {
                    bag.crystals-=2;Save();
                    world.Say("Wind restored. The bridge has dropped again.",world.pickup);
                }
                else world.Say("You need a spent globe. One refill per outing.");
            }
        }
    }
}
