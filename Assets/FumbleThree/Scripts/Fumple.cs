using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace FumbleThree
{
    public sealed class Fumple : MonoBehaviour
    {
        public Transform belly, accessory;
        public Transform[] arms, feet;
        public int style;
        readonly Vector3[] planted=new Vector3[2];
        readonly bool[] contact=new bool[2];
        float phase,idle,pace,lag,impact,flight,bank,previousVy,launch;
        bool airborne;
        public int Plants {get;private set;}
        public float LastImpact {get;private set;}
        public void ResetPose()
        {
            phase=pace=lag=impact=flight=bank=previousVy=launch=0;
            airborne=false;Plants=0;LastImpact=0;
            for(int i=0;i<2;i++)
            {
                contact[i]=false;
                feet[i].SetLocalPositionAndRotation(new(i==0?-.246f:.246f,.14f,.045f),Quaternion.identity);
            }
        }
        // Standing motion for the traveller selection screen has no terrain queries.
        public void Animate(float dt,float unused,bool offGround)
        {
            idle+=dt;
            float breath=Sin(idle*2.42f+style);
            belly.localPosition=up*(.76f+.012f*breath);
            belly.localScale=new(1,1+.012f*breath,1);
            belly.localRotation=Quaternion.Euler(.82f*breath,4*Sin(idle*.76f),1.6f*Sin(idle*1.22f));
            accessory.localRotation=Quaternion.Euler(-breath,0,-.53f*breath);
            for(int i=0;i<2;i++)
            {
                arms[i].localRotation=Quaternion.Euler(breath*3,0,(i==0?-1:1)*(14+1.83f*breath));
                feet[i].SetLocalPositionAndRotation(new((i==0?-1:1)*.246f,.14f,.045f),Quaternion.identity);
            }
        }
        public bool Stride(float dt,float travel,bool grounded,float vy,float turn,bool duck)
        {
            idle+=dt;
            float speed=travel/Max(.001f,dt);
            float effort=Clamp01(speed/9.5f);
            pace=Lerp(pace,effort,1-Exp(-15*dt));
            bank=Lerp(bank,turn,1-Exp(-12*dt));
            if(!grounded&&vy>0&&!airborne)launch=1;
            if(grounded&&airborne)
            {
                LastImpact=Clamp01(-previousVy/10f);
                impact=LastImpact;
            }
            previousVy=vy;
            airborne=!grounded;
            float contactFraction=Lerp(.49f,.21f,pace);
            if(grounded&&travel>0&&!duck)phase=Repeat(phase+travel/Lerp(1.38f,3.93f,pace),1);
            launch=MoveTowards(launch,0,dt*4.7f);
            flight=Lerp(flight,grounded?0:1,1-Exp(-19*dt));
            float running=SmoothStep(0,1,InverseLerp(.035f,.46f,pace));
            float bound=Sin((phase-.07f)*PI*2);
            float bob=running*(bound*bound-.33f)*(.055f+pace*.052f);
            float breathe=Sin(idle*2.61f+style)*.013f*(1-running);
            float tuck=impact*.168f+(duck?.154f:0);
            float lean=pace*15+impact*12+launch*9-8*flight+(duck?21:0);
            float sway=Sin(phase*PI*2);
            float rise=0;
            bool stepSound=false;
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                float cycle=Repeat(phase+.5f*i,1);
                float swing=Clamp01((cycle-contactFraction)/(1-contactFraction));
                bool plantedNow=grounded&&cycle<contactFraction&&running>.19f&&!duck;
                float length=running*Lerp(.198f,.33f,pace);
                float reach=cycle<contactFraction?Lerp(length,-length,cycle/contactFraction):
                    Lerp(-length,length,SmoothStep(0,1,swing));
                float lift=Sin(swing*PI)*running*(.104f+pace*.156f);
                float footPitch=running*Sin(swing*PI*2)*33;
                var ankle=new Vector3(side*(.245f-.053f*running),.142f,reach+.044f);
                if(plantedNow)
                {
                    if(!contact[i])
                    {
                        planted[i]=transform.TransformPoint(ankle);
                        stepSound=pace>.15f;
                        Plants++;
                    }
                    var local=transform.InverseTransformPoint(planted[i]);
                    ankle.z=Clamp(local.z,-length,.05f+length);
                    ankle.x=Clamp(local.x*side,.148f,.362f)*side;
                }
                contact[i]=plantedNow;
                Vector3 normal=up;
                if(grounded&&Physics.Raycast(transform.TransformPoint(ankle)+up*.48f,down,out var hit,1.19f,1,QueryTriggerInteraction.Ignore)
                    &&hit.normal.y>.62f)
                {
                    float offset=Clamp(hit.point.y-transform.position.y,-.29f,.29f);
                    ankle.y+=offset;
                    rise+=offset*.34f;
                    normal=transform.InverseTransformDirection(hit.normal);
                }
                ankle.y+=lift*(1-flight)+flight*(.144f+side*.084f);
                ankle.z=Lerp(ankle.z,side*.177f,flight);
                float blend=grounded?1-Exp(-41*dt):1-Exp(-19*dt);
                feet[i].localPosition=Vector3.Lerp(feet[i].localPosition,ankle,blend);
                var aim=Quaternion.FromToRotation(up,normal)*Quaternion.Euler(footPitch+flight*(16+side*23),side*8,0);
                feet[i].localRotation=Quaternion.Slerp(feet[i].localRotation,aim,blend);
                float pumping=side*Cos(phase*2*PI)*running*(26+pace*29);
                arms[i].localRotation=Quaternion.Euler(pumping+launch*33+impact*22-11*flight,0,side*(13+running*9+flight*49+Abs(turn)*19));
            }
            belly.localPosition=new Vector3(sway*.031f*running,.763f+rise+bob+breathe-tuck*.6f,0);
            belly.localScale=new Vector3(1+tuck*.35f,1-tuck+breathe*.44f,1+tuck*.42f);
            float twist=sway*running*6;
            float tilt=bank*-14+sway*running*3;
            belly.localRotation=Quaternion.Euler(lean,twist,tilt);
            lag=Lerp(lag,tilt,1-Exp(-6*dt));
            accessory.localRotation=Quaternion.Euler(-.39f*lean+bound*running*2,-.4f*twist,lag-tilt);
            impact=MoveTowards(impact,0,dt*5.6f);
            return stepSound;
        }
    }
}
