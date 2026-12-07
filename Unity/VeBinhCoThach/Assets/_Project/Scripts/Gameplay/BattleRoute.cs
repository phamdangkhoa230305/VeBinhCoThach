using System;
using System.Collections.Generic;
using UnityEngine;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    // Arc-length samples keep speed constant through the approved winding road.
    public sealed class BattleRoute
    {
        private readonly Vector3[] _samples;
        private readonly float[] _distances;
        public float Length => _distances[_distances.Length-1];
        public BattleRoute(Vector2[] points)
        {
            if (points == null || points.Length < 2) throw new ArgumentException("Route needs two points.");
            var samples = new List<Vector3>();
            for (int i=0;i<points.Length-1;i++)
            {
                Vector3 a=LevelDefinition.MapToWorld(points[Math.Max(0,i-1)]);
                Vector3 b=LevelDefinition.MapToWorld(points[i]);
                Vector3 c=LevelDefinition.MapToWorld(points[i+1]);
                Vector3 d=LevelDefinition.MapToWorld(points[Math.Min(points.Length-1,i+2)]);
                for(int j=0;j<24;j++)
                {
                    float t=j/24f;
                    samples.Add(.5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t));
                }
            }
            samples.Add(LevelDefinition.MapToWorld(points[points.Length-1]));
            _samples=samples.ToArray(); _distances=new float[_samples.Length];
            for(int i=1;i<_samples.Length;i++) _distances[i]=_distances[i-1]+Vector3.Distance(_samples[i-1],_samples[i]);
        }
        public static BattleRoute[] FromLevel(LevelDefinition level)
        {
            var routes=new BattleRoute[level.GateCount];
            if(level.Routes.Length<routes.Length) throw new ArgumentException("Missing entrance routes.");
            for(int gate=0;gate<routes.Length;gate++)
            {
                var points=new List<Vector2>(level.Routes[gate].points);
                var used=new HashSet<int>{gate};
                // Remaining source segments describe the shared road from junction to castle.
                for(int hop=0;hop<level.Routes.Length;hop++)
                {
                    int next=-1;
                    for(int i=level.GateCount;i<level.Routes.Length;i++)
                        if(!used.Contains(i) && (points[points.Count-1]-level.Routes[i].points[0]).sqrMagnitude<.000001f)
                        {next=i;break;}
                    if(next<0) break;
                    used.Add(next);
                    var segment=level.Routes[next].points;
                    for(int j=1;j<segment.Length;j++) points.Add(segment[j]);
                }
                routes[gate]=new BattleRoute(points.ToArray());
            }
            return routes;
        }
        public Vector3 PositionAt(float distance)
        {
            if(distance<=0) return _samples[0];
            if(distance>=Length) return _samples[_samples.Length-1];
            int index=Array.BinarySearch(_distances,distance);
            if(index>=0) return _samples[index];
            index=~index;
            float t=Mathf.InverseLerp(_distances[index-1],_distances[index],distance);
            return Vector3.Lerp(_samples[index-1],_samples[index],t);
        }
        public Vector3 DirectionAt(float distance)
        {
            int index=Array.BinarySearch(_distances,Mathf.Clamp(distance,0,Length));
            if(index<0)index=~index;
            index=Mathf.Clamp(index,1,_samples.Length-1);
            return (_samples[index]-_samples[index-1]).normalized;
        }
    }
}
