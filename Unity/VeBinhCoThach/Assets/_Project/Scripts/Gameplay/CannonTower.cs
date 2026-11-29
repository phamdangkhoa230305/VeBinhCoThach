using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(BattleActorView))]
    public sealed class CannonTower : DefenderTower
    {
        private BattleActorView _view;
        private EnemyAgent _target;
        private int _version,_damage;
        private float _clock,_duration,_cooldown,_skillDuration,_facing=1,_radius,_penetration,_range,_animationSpeed=1;
        private bool _acting,_skill,_released;
        public override DefenderKind Kind => DefenderKind.Cannon;
        public override int SkillCasts { get; protected set; }
        public override int SkillShotsFired { get; protected set; }
        public override int NormalShotsFired { get; protected set; }
        public override bool IsUsingSkill => _acting && _skill;
        public override float SkillCooldownRemaining => _cooldown;
        public override float SkillCooldownLength => Skill.Cooldown;
        public override float SkillDuration => _skillDuration;
        public override float SkillElapsed => IsUsingSkill?_clock:0;
        private CannonSkillSettings Skill => Battle.Settings.CannonSkill;
        public override Vector3 Muzzle
        {
            get
            {
                Vector2 offset=IsUsingSkill?Skill.SkillMuzzle:Skill.NormalMuzzle;
                return transform.position+new Vector3(offset.x*_facing,offset.y);
            }
        }
        private void Awake() { _view=GetComponent<BattleActorView>(); }
        public override void Initialize(BattleSession battle,int pad)
        {
            InitializeBase(battle,pad);_cooldown=Skill.InitialCooldown;_skillDuration=0;
            foreach(float value in Skill.Animation.Durations)_skillDuration+=value;
            _acting=false;_clock=0;SkillCasts=SkillShotsFired=NormalShotsFired=0;
            _view.Play("idle",1,true);_view.Depth(transform.position.y);
        }
        private void Update()
        {
            if(Battle==null) return;
            if(!Battle.CanSimulate)
            {
                if(!Battle.Paused && Battle.Phase!=BattlePhase.Fighting && _acting) Finish();
                return;
            }
            if(!IsUsingSkill)_cooldown=Mathf.Max(0,_cooldown-Time.deltaTime);
            if(!_acting)
            {
                _target=Battle.Spawner.FindTarget(transform.position,Stats.Range,true);
                if(_target==null)return;
                _version=_target.SpawnVersion;_facing=_target.transform.position.x<transform.position.x?-1:1;
                _view.Face(_facing);_acting=true;_released=false;_clock=0;_skill=_cooldown<=0;
                _range=Stats.Range;_damage=Mathf.Max(1,Mathf.RoundToInt(Stats.Damage*(_skill?Skill.DamageMultiplier:1)));
                _radius=Stats.BlastRadius*(_skill?Skill.RadiusMultiplier:1);
                _penetration=_skill?1:Stats.ArmorPenetration;
                _duration=_skill?_skillDuration:Stats.AttackPeriod;
                _animationSpeed=_skill?1:1.3f/_duration;
                if(_skill)SkillCasts++;
                _view.Play(_skill?"skill":"attack",_animationSpeed,true);
                if(_skill)Battle.NotifyChanged();
            }
            _clock+=Time.deltaTime;
            float release=_skill?Skill.ReleaseTime:_duration*(.58f/1.3f);
            if(!_released && _clock>=release)
            {
                _released=true;
                if(!TargetValid())
                {
                    _target=Battle.Spawner.FindTarget(transform.position,_range,true);
                    _version=_target==null?0:_target.SpawnVersion;
                }
                if(TargetValid())
                {
                    Battle.Spawner.FireShell(Muzzle,_target,_damage,_radius,_penetration,_facing,_skill);
                    if(_skill)SkillShotsFired++;else NormalShotsFired++;
                }
            }
            if(_clock>=_duration)Finish();
        }
        private bool TargetValid() => _target!=null && _target.Alive && !_target.Stats.IsFlying &&
            _target.SpawnVersion==_version && Vector2.Distance(transform.position,_target.transform.position)<=_range+.25f;
        private void Finish()
        {
            if(_skill)_cooldown=Skill.Cooldown;
            _acting=false;_target=null;_animationSpeed=1;_view.Play("idle",1,true);
            if(_skill)Battle.NotifyChanged();
        }
        private void LateUpdate() { if(Battle!=null)_view.Animator.speed=Battle.Paused?0:_animationSpeed; }
    }
}
