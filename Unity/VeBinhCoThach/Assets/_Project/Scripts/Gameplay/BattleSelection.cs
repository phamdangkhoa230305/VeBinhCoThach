using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleSelection : MonoBehaviour
    {
        [SerializeField] private Material _material;
        private LineRenderer _ring,_range;
        private void Awake()
        {
            _ring=BattleGeometry.Line(transform,"Selected pad",_material,new Color(1,.84f,.35f,.95f),.055f,4500);
            _range=BattleGeometry.Line(transform,"Attack range",_material,new Color(.64f,.94f,.72f,.6f),.035f,10);
            BattleGeometry.Circle(_ring,.65f);Show(null,0);
        }
        public void Configure(Material material) { _material=material; }
        public void Show(Vector3? position,float range)
        {
            if(_ring==null) return;
            _ring.enabled=_range.enabled=position.HasValue;
            if(!position.HasValue) return;
            transform.position=position.Value;
            BattleGeometry.Circle(_range,range);
        }
    }
}
