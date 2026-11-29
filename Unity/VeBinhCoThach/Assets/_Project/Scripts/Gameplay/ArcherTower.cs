using UnityEngine;
using VeBinhCoThach.Audio;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(BattleActorView),typeof(ArcherSkillPresentation))]
    public sealed class ArcherTower : DefenderTower
    {
        private enum ActionKind { None, Normal, Skill }
        private BattleActorView _view;
        private ArcherSkillPresentation _presentation;
        private BattleSession _battle;
        private EnemyAgent _target;
        private int _targetVersion, _nextSkillShot, _actionDamage;
        private float _clock, _period, _facing=1, _actionRange, _animationSpeed=1;
        private float _skillCooldown, _skillDuration, _skillClipLength;
        private static readonly int SkillState=Animator.StringToHash("skill");
        private bool _released;
        private ActionKind _action;
        public override int SkillCasts { get; protected set; }
        public override int SkillShotsFired { get; protected set; }
        public override int NormalShotsFired { get; protected set; }
        public override bool IsUsingSkill => _action==ActionKind.Skill;
        public override float SkillCooldownRemaining => _skillCooldown;
        public override float SkillDuration => _skillDuration;
        public override float SkillElapsed => IsUsingSkill ? _clock : 0;
        public override Vector3 Muzzle => _view.UsesSelectedAnimation?_view.Emitter:transform.position+new Vector3(.72f*_facing,1);
        public override DefenderKind Kind => DefenderKind.Archer;
        public override float SkillCooldownLength => Skill.Cooldown;
        private ArcherSkillSettings Skill => _battle.Settings.ArcherSkill;
        private void Awake() { _view=GetComponent<BattleActorView>();_presentation=GetComponent<ArcherSkillPresentation>(); }
        public override void Initialize(BattleSession battle,int pad)
        {
            _battle=battle; InitializeBase(battle,pad);
            _clock=0; _action=ActionKind.None; _skillCooldown=Skill.InitialCooldown;_presentation.ResetPose();
            _skillDuration=0;
            foreach(float duration in Skill.Animation.Durations) _skillDuration+=duration;
            _skillClipLength=_skillDuration;
            if(!_view.UsesSelectedAnimation && _view.Animator.runtimeAnimatorController!=null) foreach(var clip in _view.Animator.runtimeAnimatorController.animationClips)
                if(clip.name=="archer_skill")_skillClipLength=clip.length;
            SkillCasts=SkillShotsFired=NormalShotsFired=0;
            _animationSpeed=1; _view.Play("idle",1,true); _view.Depth(transform.position.y);
        }
        private void Update()
        {
            if(_battle==null) return;
            if(!_battle.CanSimulate)
            {
                // Preparation/end interrupts the pose without refunding the spent skill.
                // Pause instead preserves the exact action, cooldown and release cursor.
                if(!_battle.Paused && _battle.Phase!=BattlePhase.Fighting && _action!=ActionKind.None)
                    FinishAction();
                return;
            }
            if(!IsUsingSkill) _skillCooldown=Mathf.Max(0,_skillCooldown-Time.deltaTime);
            if(_action==ActionKind.None)
            {
                var target=_battle.FindTarget(transform.position,Stats.Range);
                if(target==null) return; // Ready is retained until a real target exists.
                _target=target; _targetVersion=target.SpawnVersion;
                _facing=target.transform.position.x<transform.position.x?-1:1;
                _view.Face(_facing); _clock=0; _actionRange=Stats.Range;
                if(_skillCooldown<=0)
                {
                    _action=ActionKind.Skill; GameAudio.Play(SoundCue.ArcherSkill);SkillCasts++; _nextSkillShot=0;
                    _period=_skillDuration; _animationSpeed=1;
                    _actionDamage=Mathf.Max(1,Mathf.RoundToInt(Stats.Damage*Skill.DamageMultiplier));
                    _view.Play("skill",1,true);_battle.NotifyChanged();
                }
                else
                {
                    _action=ActionKind.Normal; _released=false; _period=Stats.AttackPeriod;
                    _actionDamage=Stats.Damage; _animationSpeed=1.3f/_period;
                    _view.Play("attack",_animationSpeed,true);
                }
            }
            _clock+=Time.deltaTime;
            if(IsUsingSkill)
            {
                while(_nextSkillShot<Skill.ReleaseTimes.Length && _clock>=Skill.ReleaseTimes[_nextSkillShot])
                {
                    var offset=Skill.MuzzleOffsets[_nextSkillShot++];
                    // Reacquire only if the locked spawn died or left the cast's range.
                    if(!TargetValid())
                    {
                        _target=_battle.FindTarget(transform.position,_actionRange);
                        _targetVersion=_target==null?0:_target.SpawnVersion;
                    }
                    if(TargetValid())
                    {
                        SyncSkillVisual();
                        var muzzle=_presentation.Muzzle(offset);
                        _battle.Spawner.FireSkill(this,_target,_actionDamage,_facing,muzzle);
                        SkillShotsFired++;
                    }
                }
            }
            else if(!_released && _clock>=_period*(.58f/1.3f))
            {
                _released=true;
                if(TargetValid())
                {
                    _battle.FireArrow(this,_target,_actionDamage,_facing);
                    NormalShotsFired++;
                }
            }
            if(_clock>=_period) FinishAction();
        }
        private bool TargetValid() => _target!=null && _target.Alive &&
            _target.SpawnVersion==_targetVersion &&
            Vector2.Distance(transform.position,_target.transform.position)<=_actionRange+.25f;
        private void FinishAction()
        {
            bool wasSkill=IsUsingSkill;
            if(wasSkill) _skillCooldown=Skill.Cooldown;
            _action=ActionKind.None; _target=null; _animationSpeed=1; _presentation.ResetPose();_view.Play("idle",1,true);
            if(wasSkill)_battle.NotifyChanged();
        }
        private void SyncSkillVisual()
        {
            if(_view.UsesSelectedAnimation){_view.SeekSelected(_clock);return;}
            // One clock drives pose, sprite and release, including slow frames/pause.
            _view.Animator.Play(SkillState,0,Mathf.Clamp01(_clock/_skillClipLength));
            _view.Animator.Update(0);
            _presentation.Apply(_clock,_skillDuration,Skill.ReleaseTimes);
        }
        private void LateUpdate()
        {
            // Keep the approved breathing idle during preparation; pause freezes every pose.
            if(_battle==null)return;
            _view.Animator.speed=_battle.Paused||IsUsingSkill?0:_animationSpeed;
            _view.SetSelectedSpeed(_battle.Paused||IsUsingSkill?0:_animationSpeed);
            if(IsUsingSkill)SyncSkillVisual();
            else _presentation.ResetPose();
        }
    }
}
