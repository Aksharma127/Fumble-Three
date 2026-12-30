using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace FumbleThree
{
    public sealed class RidgeBoar : MonoBehaviour
    {
        public Transform back, head;
        public Transform[] legs;
        public Vector3 den;
        public enum Mode { Forage,Warn,Charge,Flee,Recover }
        public Mode mode {get;private set;}
        Vector3 aim;
        float timer,stride,age;
        public void ResetAnimal()
        {
            transform.position=den;
            mode=Mode.Forage;
            timer=age=stride=0;
            aim=forward;
        }
        void Change(Mode next,float duration){mode=next;timer=duration;}
        static Vector3 Horizontal(Vector3 d){d.y=0;return d;}
        public string Tick(Bellwater w,float dt)
        {
            Vector3 p=transform.position,offset=w.Position-p;
            if(offset.sqrMagnitude>95*95)return null;
            age+=dt;timer-=dt;
            float distance=offset.magnitude;
            var bus=w.truck.transform.position-p;
            var home=Horizontal(den-p);
            bool safe=w.driving||w.cabin.inside||w.camp.NearCamp;
            if(mode!=Mode.Flee&&((w.cabin.hornTime>0&&bus.sqrMagnitude<625)||(w.driving&&distance<6)))
            {
                aim=-Horizontal(bus).normalized;
                Change(Mode.Flee,2.45f);
            }
            float speed=0;
            switch(mode)
            {
                case Mode.Forage:
                    aim=(home+new Vector3(Sin(age*.51f),0,Cos(age*.51f))*3.4f).normalized;
                    speed=home.magnitude>6?3:1.16f;
                    if(!safe&&distance<11&&home.sqrMagnitude<144&&Abs(offset.y)<2.4f&&
                        !Physics.Linecast(p+up*.72f,w.Position+up*.72f,1))
                    {aim=Horizontal(offset).normalized;Change(Mode.Warn,1.25f);}
                    break;
                case Mode.Warn:
                    if(safe||distance>14){Change(Mode.Forage,0);break;}
                    if(timer>.47f)aim=Horizontal(offset).normalized;
                    if(timer<=0)Change(Mode.Charge,1.12f);
                    break;
                case Mode.Charge:
                    speed=10.8f;
                    if(safe||timer<=0||home.magnitude>18){Change(Mode.Recover,3);break;}
                    if(distance<1.43f && w.Position.y-p.y<1.04f)
                    {
                        w.BoarHit(p);
                        Change(Mode.Recover,3.4f);
                    }
                    break;
                case Mode.Recover: if(timer<=0) Change(Mode.Forage,0);break;
                case Mode.Flee: speed=5.9f;if(timer<=0) Change(Mode.Recover,3.6f);break;
            }
            if(aim.sqrMagnitude>.01f)
                transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(aim),Min(1,dt*8));
            if(speed>0)
            {
                var forwardStep=transform.forward;
                var next=p+forwardStep*(dt*speed);
                bool clear=Physics.Raycast(next+up*1.44f,down,out var hit,2.6f,1)&&hit.normal.y>.693f&&!TrailAtlas.Wet(hit.point)&&
                    !Physics.SphereCast(p+up*.54f,.322f,forwardStep,out _,dt*speed+.526f,1);
                if(clear) transform.position=hit.point;
                else if(mode==Mode.Charge)Change(Mode.Recover,2.5f);
                else if(mode==Mode.Flee)aim=transform.right;
            }
            stride+=dt*(4+speed*1.69f);
            float bounce=.027f*Sin(stride*2)*Min(speed,1);
            back.localPosition=up*(.707f+bounce);
            head.localRotation=Quaternion.Euler(mode==Mode.Warn?23+9*Sin(age*24):mode==Mode.Charge?16:6+7*Sin(age*3),0,0);
            for(int i=0;i<4;i++)
                legs[i].localRotation=Quaternion.Euler((i==0||i==3?1:-1)*Sin(stride)*Min(speed*19,41),0,0);
            if(safe||distance>14)return null;
            if(mode==Mode.Warn)return "BOAR    /    Sidestep as it charges";
            if(mode==Mode.Charge)return "DODGE    /    Ctrl + direction";
            return mode==Mode.Forage?"Wild boar nearby":null;
        }
    }
}
