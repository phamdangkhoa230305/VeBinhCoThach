using UnityEngine;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    public sealed class CannonballProjectile : MonoBehaviour
    {
        [SerializeField] private Material _material;
        private BattleSession _battle;
        private EnemyAgent _target;
        private int _version,_damage;
        private Vector3 _start,_control,_end;
        private float _time,_duration,_radius,_penetration,_impactTime,_flightScale,_blastScale;
        private bool _returned,_impacted;
        private SpriteRenderer _view;
        private SpriteClipDefinition _clip;
        public bool IsSkillShot { get; private set; }
        public bool Impacted => _impacted;
        public int Damage => _damage;
        public float ArmorPenetration => _penetration;
        public float Radius => _radius;
        public Vector3 LaunchOrigin => _start;
        public Vector3 ImpactPoint => _end;
        public int HitCount { get; private set; }
        public void Configure(Material material) { _material=material; }
        private void Awake()
        {
            var visual=new GameObject("Approved cannon effect",typeof(SpriteRenderer));
            visual.transform.SetParent(transform,false);_view=visual.GetComponent<SpriteRenderer>();
            _view.sharedMaterial=_material;_view.sortingLayerName="Effects";_view.sortingOrder=5002;
        }
        public void Launch(BattleSession battle,Vector3 muzzle,EnemyAgent target,int damage,float radius,float penetration,float facing,bool skill)
        {
            _battle=battle;_clip=battle.Settings.CannonSkill.Vfx;
            _target=target;_version=target.SpawnVersion;_start=muzzle;_end=target.AimPoint;
            _damage=damage;_radius=radius;_penetration=penetration;IsSkillShot=skill;
            _time=0;_impactTime=0;_returned=false;_impacted=false;HitCount=0;
            _duration=Mathf.Clamp(Vector3.Distance(muzzle,_end)/12f,.2f,.6f);
            _control=muzzle+Vector3.right*facing*Mathf.Clamp(Vector3.Distance(muzzle,_end)*.45f,.5f,2.5f)+Vector3.up*.22f;
            _flightScale=(skill?1.15f:.7f)/_clip.Frames[0].bounds.size.x;
            float maximum=0;
            for(int i=4;i<_clip.Frames.Length;i++)maximum=Mathf.Max(maximum,_clip.Frames[i].bounds.size.x);
            _blastScale=2*radius/maximum;
            transform.SetPositionAndRotation(muzzle,Quaternion.Euler(0,0,facing<0?180:0));
            transform.localScale=Vector3.one;_view.color=Color.white;Show(0,false);
        }
        private void Update()
        {
            if(_returned || _battle==null)return;
            if(_battle.Phase!=BattlePhase.Fighting){Return();return;}
            if(!_battle.CanSimulate)return;
            if(_impacted)
            {
                _impactTime+=Time.deltaTime;
                float duration=0;for(int i=4;i<_clip.Frames.Length;i++)duration+=_clip.Durations[i];
                if(_impactTime>=duration){Return();return;}
                Show(Frame(_impactTime,4,_clip.Frames.Length,false),true);return;
            }
            // Follow only this spawn. A recycled object cannot move an old shell to a new target.
            if(_target!=null && _target.Alive && _target.SpawnVersion==_version)_end=_target.AimPoint;
            _time+=Time.deltaTime;float t=Mathf.Clamp01(_time/_duration);
            Vector3 point=(1-t)*(1-t)*_start+2*(1-t)*t*_control+t*t*_end;
            Vector3 tangent=2*(1-t)*(_control-_start)+2*t*(_end-_control);
            transform.SetPositionAndRotation(point,Quaternion.Euler(0,0,Mathf.Atan2(tangent.y,tangent.x)*Mathf.Rad2Deg));
            Show(Frame(_time,0,4,true),false);
            if(t>=1)
            {
                _impacted=true; // Set before any kill callback.
                HitCount=_battle.Spawner.Explode(_end,_radius,_damage,_penetration);
                transform.rotation=Quaternion.identity;Show(4,true);
            }
        }
        private int Frame(float elapsed,int first,int last,bool loop)
        {
            float length=0;for(int i=first;i<last;i++)length+=_clip.Durations[i];
            if(loop)elapsed%=length;
            for(int i=first;i<last;i++){if(elapsed<_clip.Durations[i])return i;elapsed-=_clip.Durations[i];}
            return last-1;
        }
        private void Show(int frame,bool impact)
        {
            var sprite=_clip.Frames[frame];_view.sprite=sprite;
            float scale=impact?_blastScale:_flightScale;_view.transform.localScale=Vector3.one*scale;
            var bounds=sprite.bounds;
            _view.transform.localPosition=impact?-bounds.center*scale:
                new Vector3(-(bounds.min.x+bounds.size.x*.82f),-bounds.center.y,0)*scale;
        }
        private void Return()
        {
            if(_returned)return;_returned=true;_battle.Spawner.Return(this);
        }
    }
}
