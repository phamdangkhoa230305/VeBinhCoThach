using UnityEngine;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    public sealed class ArrowProjectile : MonoBehaviour
    {
        [SerializeField] private Material _material;
        [SerializeField,Min(.1f)] private float _windArrowWidth=1.2f;
        private BattleSession _battle;
        private EnemyAgent _target;
        private int _targetVersion,_damage;
        private Vector3 _start,_control;
        private float _time,_duration,_impact,_effectScale,_impactDuration;
        private bool _returned,_skillShot;
        private SpriteRenderer _wind;
        private SpriteClipDefinition _effect;
        // Both attacks use the same art; the flag identifies the firing action,
        // independently of the sprite/VFX chosen for rendering.
        public bool IsSkillArrow => _skillShot;
        private void Awake()
        {
            var visual=new GameObject("Approved wind arrow",typeof(SpriteRenderer));
            visual.transform.SetParent(transform,false);_wind=visual.GetComponent<SpriteRenderer>();
            _wind.sharedMaterial=_material;_wind.sortingLayerName="Effects";_wind.sortingOrder=5002;
            _wind.enabled=false;
        }
        public void Configure(Material material) { _material=material; }
        public void Launch(BattleSession battle,Vector3 position,EnemyAgent target,int damage,float facing,SpriteClipDefinition effect=null)
        {
            _battle=battle;_target=target;_targetVersion=target.SpawnVersion;_damage=damage;
            _skillShot=effect!=null;
            _effect=effect??battle.Settings.ArcherSkill.ArrowVfx;
            _effectScale=_windArrowWidth/_effect.Frames[0].bounds.size.x;
            _wind.transform.localScale=Vector3.one*_effectScale;_wind.color=Color.white;_wind.enabled=true;
            _impactDuration=0;
            for(int i=4;i<_effect.Frames.Length;i++)_impactDuration+=_effect.Durations[i];
            ShowEffectFrame(0,false);
            transform.localScale=Vector3.one;
            _start=position;
            _control=position+Vector3.right*facing*Mathf.Clamp(Vector3.Distance(position,target.AimPoint)*.45f,.6f,2.2f);
            _duration=Mathf.Clamp(Vector3.Distance(position,target.AimPoint)/16f,.13f,.42f);
            _time=0;_impact=0;_returned=false;
            transform.SetPositionAndRotation(position,Quaternion.Euler(0,0,facing<0?180:0));
        }
        private void Update()
        {
            if(_returned || _battle==null)return;
            if(_battle.Phase!=BattlePhase.Fighting){Return();return;}
            if(!_battle.CanSimulate)return;
            if(_impact>0)
            {
                _impact-=Time.deltaTime;
                ShowEffectFrame(EffectFrame(_impactDuration-_impact,4,_effect.Frames.Length,false),true);
                if(_impact<=0)Return();
                return;
            }
            if(_target==null || !_target.Alive || _target.SpawnVersion!=_targetVersion){Return();return;}
            _time+=Time.deltaTime;
            ShowEffectFrame(EffectFrame(_time,0,4,true),false);
            float t=Mathf.Clamp01(_time/_duration);
            Vector3 end=_target.AimPoint;
            Vector3 position=(1-t)*(1-t)*_start+2*(1-t)*t*_control+t*t*end;
            Vector3 direction=2*(1-t)*(_control-_start)+2*t*(end-_control);
            transform.SetPositionAndRotation(position,Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg));
            if(t>=1)
            {
                // Normal: one projectile/one hit. Skill: its tower schedules three.
                // Flight and impact frames never apply additional damage.
                GameAudio.Play(SoundCue.ArrowHit);_target.TakeDamage(_damage);_impact=_impactDuration;
                transform.rotation=Quaternion.identity;ShowEffectFrame(4,true);
            }
        }
        private int EffectFrame(float elapsed,int first,int end,bool loop)
        {
            float length=0;for(int i=first;i<end;i++)length+=_effect.Durations[i];
            if(loop)elapsed%=length;
            for(int i=first;i<end;i++){if(elapsed<_effect.Durations[i])return i;elapsed-=_effect.Durations[i];}
            return end-1;
        }
        private void ShowEffectFrame(int index,bool impact)
        {
            var sprite=_effect.Frames[index];_wind.sprite=sprite;var bounds=sprite.bounds;
            _wind.transform.localPosition=impact?-bounds.center*_effectScale:
                new Vector3(-bounds.max.x,-bounds.center.y,0)*_effectScale;
        }
        private void Return()
        {
            if(_returned)return;_returned=true;_wind.enabled=false;
            transform.localScale=Vector3.one;_battle.ReturnArrow(this);
        }
    }
}
