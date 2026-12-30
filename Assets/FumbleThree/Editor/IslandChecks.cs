using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace FumbleThree.Editor
{
    static class IslandChecks
    {
        public static void Run(Bellwater w)
        {
            void Check(bool ok,string name)
            {
                if(!ok)throw new System.Exception("ISLAND FAIL "+name+" at "+w.Position);
                Debug.Log("ISLAND OK "+name);
            }
            void Step(Intent cmd,int n=1)
            {
                for(int i=0;i<n;i++){Physics.SyncTransforms();w.Step(cmd,1f/60);}
            }
            w.Play();Step(default,5);
            Step(new Intent{move=Vector2.up},27);
            Check(w.Player.Plants>1,"grounded strides");
            Step(new Intent{jump=true});Step(default,66);
            Check(w.Player.LastImpact>.35f,"landing weight");
            var path=TrailAtlas.Main;
            // Validate that the entire ring, both branches and all stop platforms are above water.
            float total=0;float worst=0;
            foreach(var route in new[]{path,TrailAtlas.North,TrailAtlas.East})
                for(int i=0;i<route.Length;i++)
                {
                    var a=route[i];
                    if(!Physics.Raycast(a+up*20,down,out var hit,45,1)||TrailAtlas.Wet(hit.point)||hit.normal.y<.88f)
                        throw new System.Exception("ISLAND FAIL bad surface at "+a+" hit "+hit.point+" normal "+hit.normal);
                    worst=Max(worst,Abs(a.y-hit.point.y));
                    if(i>0)total+=Distance(a,route[i-1]);
                }
            Check(worst<4,"road samples and branches "+Round(total)+" m, max height correction "+worst.ToString("0.00")+" m");
            for(int j=0;j<TrailAtlas.Stops.Length;j++)
            {
                var depot=w.camp.stashes[j+2].position;
                Check(Physics.Raycast(depot+up*.3f,down,out var hit,.45f,1)&&Abs(hit.point.y-depot.y)<.06f,"grounded "+TrailAtlas.Labels[j]);
            }
            void Launch(Vector3 p,Vector3 direction)
            {
                w.Play();
                if(!Physics.Raycast(p+up*6,down,out var hit,18,1))throw new System.Exception("Missing road at "+p);
                p=hit.point;
                Bellwater.Place(w.truck,p+up*.061f,Quaternion.LookRotation(direction).eulerAngles.y);
                Bellwater.Place(w.walker,p+right*2.1f+up*.17f,0);
                Physics.SyncTransforms();
                Step(new Intent{use=true});
                Step(default,10);
                if(!w.driving)throw new System.Exception("ISLAND FAIL could not take wheel");
            }
            Launch(new Vector3(0,0,-20),back);
            var gas=new Intent{move=Vector2.up};
            Step(gas,65);
            float paved=w.speed;
            Step(new Intent{jump=true},35);
            Check(paved>5&&w.speed<.1f,"brake from "+paved.ToString("0.00")+" m/s to rest");
            Step(new Intent{move=Vector2.down},30);
            Check(w.Position.z> -26.5f&&w.speed>1,"reverse gear");
            Launch(new Vector3(9,0,-28),forward);
            Step(gas,65);
            Check(w.speed<paved-.55f,"dirt acceleration lower than asphalt");
            Launch(path[1],path[2]-path[1]);
            var from=w.Position;
            int target=2,stalled=0,frames=0;
            float maxTilt=0,off=0,travelled=0,maxBank=0;
            int grounded=0;
            while(target<path.Length&&frames<32000)
            {
                var to=path[target]-w.Position;to.y=0;
                if(to.magnitude<10f){target++;continue;}
                float error=SignedAngle(w.truck.transform.forward,to,up);
                float steer=Clamp(error/32f,-1,1);
                var gasCmd=new Intent{move=new Vector2(steer,Abs(error)>18?.42f:.84f)};
                Step(gasCmd);frames++;
                maxTilt=Max(maxTilt,Abs(w.dynamics.Pitch));maxBank=Max(maxBank,Abs(w.dynamics.Lean));
                if(w.dynamics.Contacts==4)grounded++;
                var pos=w.Position;
                off=Max(off,TrailAtlas.RoadDistance(new Vector2(pos.x,pos.z)));
                travelled+=Distance(from,pos);from=pos;
                stalled=w.speed<.2f?stalled+1:0;
                if(stalled>90||w.game.Falls>0||off>10)break;
            }
            Check(target==path.Length&&w.game.Falls==0,"circuit "+target+"/"+path.Length+" samples, "+Round(travelled)+" m, "+off.ToString("0.0")+" m max deviation, pitch "+maxTilt.ToString("0.0")+", roll "+maxBank.ToString("0.0"));
            Check(maxTilt>4&&grounded>frames*.93f,"four wheel support "+(grounded*100/Max(1,frames))+" percent of simulation");
        }
    }
}
