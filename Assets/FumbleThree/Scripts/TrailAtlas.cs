using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace FumbleThree
{
    // Graded paths are shared by the terrain baker, HUD, wildlife and tyre contact model.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class TrailAtlas
    {
        public const int Extent=960;
        public const float Ocean=-78f;
        public static readonly Vector3[] Main=RoundBends(new Vector3[]{
            new(0,0,-5),new(0,0,-66),new(-40,6,-115),new(-148,17,-132),new(-226,8,-201),
            new(-251,-3,-298),new(-220,-13,-371),new(-150,-17,-392),new(-115,-19,-455),new(-18,-26,-494),
            new(62,-36,-450),new(96,-36,-374),new(189,-24,-327),new(275,-26,-335),new(361,-23,-285),
            new(393,-28,-224),new(465,-34,-188),new(532,-45,-113),new(531,-52,-54),new(455,-47,3),
            new(363,-36,36),new(324,-27,111),new(337,-20,174),new(268,-30,275),new(207,-37,289),
            new(164,-39,320),new(153,-37,394),new(68,-27,471),new(-15,-17,421),new(-52,-9,309),
            new(-119,-9,291),new(-181,-15,341),new(-277,-25,329),new(-342,-19,241),new(-401,-12,224),
            new(-446,-4,161),new(-498,1,123),new(-513,-2,37),new(-439,4,-30),new(-391,7,-106),
            new(-315,4,-133),new(-226,8,-201)});
        public static readonly Vector3[] North=RoundBends(new Vector3[]{
            new(0,0,42),new(0,0,82),new(43,5,134),new(61,1,205),new(0,-4,262),new(-52,-9,309)});
        public static readonly Vector3[] East=RoundBends(new Vector3[]{
            new(24,0,4),new(63,0,4),new(129,-8,-13),new(213,-18,-46),new(275,-25,4),new(363,-36,36)});
        public static readonly Vector2[] Road=Plan(Main),NorthFork=Plan(North),EastFork=Plan(East);
        public static readonly Vector2[] Stops={new(-237,-367),new(515,-61),new(63,450),new(-494,41),new(25,136)};
        public static readonly string[] Labels={"Juniper mill","Red bluff","North watch","Cedar cove","Ferry ridge"};
        public static bool Wet(Vector3 p)=>p.y<Ocean+.16f || (p.y< -1.29f&&p.x> -158&&p.x<18&&p.z> -26&&p.z<69);
        public static bool InLake(Vector3 p)=>p.x> -158&&p.x<18&&p.z> -26&&p.z<69;
        static Vector2[] Plan(Vector3[] pts)=>System.Array.ConvertAll(pts,v=>new Vector2(v.x,v.z));
        static Vector3[] RoundBends(Vector3[] p)
        {
            var path=new List<Vector3>();
            for(int i=1;i<p.Length;i++)
            {
                Vector3 a=p[Max(0,i-2)],b=p[i-1],c=p[i],d=p[Min(i+1,p.Length-1)];
                int n=CeilToInt(Vector3.Distance(b,c)/8);
                for(int j=0;j<n;j++)
                {
                    float t=(float)j/n;
                    Vector3 q=.5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*(b-c)+d-a)*t*t*t);
                    if(Abs(q.x)<26&&q.z> -70&&q.z<85)q.y=0;
                    path.Add(q);
                }
            }
            path.Add(p[p.Length-1]);return path.ToArray();
        }
        struct Segment
        {
            public Vector2 a,v;
            public float y,dy,inv;
        }
        const int Grid=64;
        const float Cell=32;
        static int Index(float x)=>Clamp(FloorToInt(x/Cell)+Grid/2,0,Grid-1);
        static readonly List<Segment>[] cells=MakeIndex();
        static List<Segment>[] MakeIndex()
        {
            var data=new List<Segment>[Grid*Grid];
            void Add(Vector3[] path)
            {
                for(int i=1;i<path.Length;i++)
                {
                    var a=path[i-1];var b=path[i];
                    var delta=new Vector2(b.x-a.x,b.z-a.z);
                    var seg=new Segment{a=new(a.x,a.z),v=delta,y=a.y,dy=b.y-a.y,inv=1/Max(.001f,delta.sqrMagnitude)};
                    for(int j=Index(Min(a.z,b.z)-65);j<=Index(Max(a.z,b.z)+65);j++)
                    for(int k=Index(Min(a.x,b.x)-65);k<=Index(Max(a.x,b.x)+65);k++)
                        (data[j*Grid+k]??=new List<Segment>()).Add(seg);
                }
            }
            Add(Main);Add(North);Add(East);return data;
        }
        public static float RoadDistance(Vector2 p)=>RoadDistance(p,out _);
        public static float RoadDistance(Vector2 p,out float y)
        {
            float best=65*65;y=0;
            var cell=cells[Index(p.y)*Grid+Index(p.x)];
            if(cell!=null)foreach(var s in cell)
            {
                var v=p-s.a;
                float t=Clamp01(Vector2.Dot(v,s.v)*s.inv);
                float d=(v-t*s.v).sqrMagnitude;
                if(d>=best)continue;
                best=d;y=s.y+t*s.dy;
            }
            return Sqrt(best);
        }
        public static float DistanceToStop(Vector2 p)=>DistanceToStop(p,out _);
        public static float DistanceToStop(Vector2 p,out int id)
        {
            float best=float.MaxValue;id=0;
            for(int i=0;i<Stops.Length;i++)
            {
                float d=(p-Stops[i]).sqrMagnitude;
                if(d<best){best=d;id=i;}
            }
            return Sqrt(best);
        }
    }
}
