using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace FumbleThree
{
    // Kinematic bicycle steering plus four ground probes. The seat, floor and props all inherit
    // the same sprung pose. The collision motor remains upright so a parked coach can be boarded.
    public sealed class CoachDynamics
    {
        const float Track=2.252f,Wheelbase=3.8f,Radius=.511f;
        readonly float[] roll=new float[4],height=new float[4];
        readonly Vector3[] sockets=new Vector3[4];
        readonly bool[] touches=new bool[4];
        float steer,yawRate,slide,heave,heaveV,pitch,pitchV,lean,leanV,slope,sideSlope;
        float heaveGoal,pitchGoal,rollGoal;
        public int Contacts {get;private set;}
        public float Grade=>slope*100;
        public float Pitch=>pitch;
        public float Lean=>lean;
        public bool Dirt {get;private set;}
        public float Longitudinal {get;private set;}
        public float Angle=>steer;
        public Vector3 Velocity {get;private set;}
        static float Damp(float rate,float dt)=>1-Exp(-rate*dt);
        public void Reset(Bellwater w)
        {
            steer=yawRate=slide=heave=heaveV=pitch=pitchV=lean=leanV=slope=sideSlope=0;
            Velocity=zero;Contacts=0;
            Longitudinal=0;
            w.chassis.localPosition=zero;w.chassis.localRotation=Quaternion.identity;
            for(int i=0;i<4;i++)
            {
                roll[i]=0;height[i]=0;
                sockets[i]=new Vector3(i%2==0?-Track*.5f:Track*.5f,0,i<2?Wheelbase*.5f:-Wheelbase*.5f);
                w.tires[i].SetLocalPositionAndRotation(sockets[i]+up*Radius,Quaternion.identity);
            }
            ReadGround(w);
        }
        void ReadGround(Bellwater w)
        {
            Transform t=w.truck.transform;
            Contacts=0;
            for(int i=0;i<4;i++)
            {
                var axle=t.TransformPoint(sockets[i]);
                touches[i]=Physics.Raycast(axle+up*2.6f,down,out var hit,5.1f,1,QueryTriggerInteraction.Ignore)
                    &&hit.normal.y>.5f&&!TrailAtlas.Wet(hit.point);
                height[i]=touches[i]?Clamp(hit.point.y-axle.y,-1.6f,1.6f):0;
                if(touches[i])Contacts++;
            }
            // Fit gradients only along supported edges. An unsupported wheel hangs at full droop.
            float Along(int a,int b,int c,int d)
            {
                float result=0;int count=0;
                if(touches[a]&&touches[b]){result+=height[a]-height[b];count++;}
                if(touches[c]&&touches[d]){result+=height[c]-height[d];count++;}
                return count>0?result/count:0;
            }
            slope=Clamp(Along(0,2,1,3)/Wheelbase,-.76f,.76f);
            sideSlope=Clamp(Along(1,0,3,2)/Track,-.71f,.71f);
            float mean=0;
            for(int i=0;i<4;i++)if(touches[i])mean+=height[i]-sockets[i].x*sideSlope-sockets[i].z*slope;
            heaveGoal=Clamp(mean/Max(1,Contacts),-.19f,.37f);
            pitchGoal=-Atan(slope)*Rad2Deg;
            rollGoal=Atan(sideSlope)*Rad2Deg;
            Vector3 pos=t.position;
            Dirt=TrailAtlas.RoadDistance(new Vector2(pos.x,pos.z))>5.35f && (Abs(pos.x)>28 || pos.z>44 || pos.z< -14);
        }
        public void Park(Bellwater w)
        {
            steer=slide=yawRate=Longitudinal=0;Velocity=zero;
            ReadGround(w);
            heave=heaveGoal;pitch=pitchGoal;lean=rollGoal;heaveV=pitchV=leanV=0;
            Pose(w,.016f,0,0);
        }
        public Vector3 Step(Bellwater w,Intent cmd,float dt,ref float speed,float top)
        {
            var t=w.truck.transform;
            ReadGround(w);
            var abs=Abs(speed);
            var grip=Dirt?.68f:1f;
            float steeringLock=Lerp(36,12,SmoothStep(0,1,InverseLerp(3,18,abs)));
            float goal=cmd.move.x*steeringLock;
            steer=MoveTowards(steer,goal,(Abs(goal)<1?124:93)*dt);
            float prior=speed;
            float target=cmd.move.y*(cmd.move.y<0?6:top)*(Dirt?.76f:1);
            bool braking=cmd.jump||target*speed<-.025f;
            if(Contacts>0)
            {
                if(braking)speed=MoveTowards(speed,0,dt*(cmd.jump?15.7f:10.6f)*grip);
                else
                {
                    float load=Clamp01(abs/top);
                    float engine=Abs(target)<.02f?(Dirt?2.96f:1.73f):Lerp(7.7f,2.5f,load)*grip;
                    speed=MoveTowards(speed,target,engine*dt);
                    if(Abs(speed)>.08f||Abs(target)>.08f)
                        speed-=9.81f*slope/Sqrt(1+slope*slope)*dt;
                    if(Abs(target)<.02f&&abs<.17f)speed=0;
                    speed=Clamp(speed,-7.25f,top*1.15f);
                }
            }
            Longitudinal=(speed-prior)/Max(.0001f,dt);
            float yaw=Tan(steer*Deg2Rad)*speed/Wheelbase;
            float limit=grip*8.1f/Max(.5f,abs);
            yawRate=Lerp(yawRate,Clamp(yaw,-limit,limit),Damp(10f*grip,dt));
            if(Abs(speed)<.11f)yawRate=0;
            t.Rotate(up,yawRate*Rad2Deg*dt);
            float accel=yawRate*speed;
            float slip=-(accel*(Dirt?.16f:.038f)+sideSlope*(Dirt?2.6f:.57f));
            slide=Lerp(slide,slip*Clamp01(abs*.5f),Damp(8*grip,dt));
            float planar=speed/Sqrt(1+slope*slope);
            Vector3 travel=t.forward*planar+t.right*slide;
            if(abs>.1f)
            {
                var heading=t.forward*Sign(speed);
                Vector3 origin=t.position+up*1.31f+heading*1.37f;
                var facing=t.rotation*Quaternion.Euler(pitchGoal,0,rollGoal);
                // Protect the overhangs beyond the central capsule against trunks, huts and boulders.
                if(Physics.BoxCast(origin,new Vector3(1.12f,.634f,.16f),heading,out var impact,facing,1.57f+abs*dt,1,QueryTriggerInteraction.Ignore)
                    &&impact.normal.y<.56f&&Dot(impact.normal,heading)<-.12f)
                {
                    speed=0;travel=zero;slide=0;yawRate=0;Longitudinal=-Sign(prior)*11;
                }
            }
            Velocity=travel;
            return travel;
        }
        public void Pose(Bellwater w,float dt,float speed,float displacement)
        {
            ReadGround(w);
            float lateral=yawRate*speed;
            pitch=SmoothDamp(pitch,pitchGoal-Clamp(Longitudinal*.19f,-2.5f,2.9f),ref pitchV,.158f,90,dt);
            lean=SmoothDamp(lean,rollGoal+Clamp(lateral*.52f,-4.6f,4.6f),ref leanV,.18f,82,dt);
            heave=SmoothDamp(heave,heaveGoal,ref heaveV,.073f,3,dt);
            w.chassis.SetLocalPositionAndRotation(up*heave,Quaternion.Euler(pitch,0,lean));
            for(int i=0;i<4;i++)
            {
                float x=sockets[i].x;
                float angle=0;
                if(i<2&&Abs(steer)>.01f)
                    angle=Sign(steer)*Atan(Wheelbase/(Wheelbase/Tan(Abs(steer)*Deg2Rad)-x*Sign(steer)))*Rad2Deg;
                roll[i]=Repeat(roll[i]+(displacement-x*yawRate*dt)/Radius*Rad2Deg,360);
                var center=w.chassis.localRotation*(sockets[i]+up*Radius)+up*heave;
                float target=touches[i]?height[i]+Radius: center.y-.19f;
                center.y+=Clamp(target-center.y,-.248f,.277f);
                w.tires[i].SetLocalPositionAndRotation(center,Quaternion.Euler(0,angle,lean*.78f)*Quaternion.AngleAxis(roll[i],right));
            }
        }
    }
}
