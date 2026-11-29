using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Core
{
    public sealed class MapAuthoring : MonoBehaviour
    {
        [SerializeField] private LevelDefinition _level;
        public LevelDefinition Level=>_level;
        public void Configure(LevelDefinition level)=>_level=level;
        private void OnDrawGizmos()
        {
            if(_level==null)return;
            Gizmos.color=new Color(1,.8f,.25f);
            foreach(var pad in _level.Pads)Gizmos.DrawWireSphere(LevelDefinition.MapToWorld(pad),.35f);
            Gizmos.color=Color.cyan;
            foreach(var route in _level.Routes)
                for(int i=1;i<route.points.Length;i++)Gizmos.DrawLine(LevelDefinition.MapToWorld(route.points[i-1]),LevelDefinition.MapToWorld(route.points[i]));
        }
    }
}
