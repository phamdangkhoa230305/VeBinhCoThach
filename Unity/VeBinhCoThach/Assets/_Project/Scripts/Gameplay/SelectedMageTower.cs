using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(BattleActorView))]
    public sealed class SelectedMageTower : DefenderTower
    {
        [SerializeField] private DefenderKind _kind=DefenderKind.Fire;
        [SerializeField,Min(.1f)] private float _skillPlaybackRate=1;
        public float SkillPlaybackRate=>_skillPlaybackRate;
        public void ConfigurePlayback(float rate)=>_skillPlaybackRate=Mathf.Max(.1f,rate);
        private BattleActorView _view;
        private EnemyAgent _target;
        private int _version,_release;
        private float _elapsed,_duration,_speed=1,_recovery;
        private bool _acting,_skill,_normalCounted;
        private SpriteClipDefinition _clip;
        public override DefenderKind Kind=>_kind;
        public override Vector3 Muzzle=>_view.Emitter;
        public override bool IsUsingSkill=>_acting&&_skill;
        public override float SkillCooldownRemaining=>0;
        public override float SkillCooldownLength=>_kind==DefenderKind.Fire?14:12;
        public override float SkillDuration=>_duration/_speed;
        public override float SkillElapsed=>IsUsingSkill?_elapsed/_speed:0;
        public override int SkillCasts { get; protected set; }
        public override int SkillShotsFired { get; protected set; }
        public override int NormalShotsFired { get; protected set; }
        public void Configure(DefenderKind kind)=>_kind=kind;
        private void Awake()=>_view=GetComponent<BattleActorView>();
        public override void Initialize(BattleSession battle,int pad)
        {
            InitializeBase(battle,pad);
            _acting=false;_skill=false;_normalCounted=false;_elapsed=0;_recovery=0;
            SkillCasts=SkillShotsFired=NormalShotsFired=0;
            _view.Play("idle",1,true);_view.Depth(transform.position.y);
        }
        private void Update()
        {
            if(Battle==null)return;
            if(!Battle.CanSimulate)
            {
                if(!Battle.Paused&&Battle.Phase!=BattlePhase.Fighting&&_acting)Finish();return;
            }
            if(!_acting)
            {_recovery-=Time.deltaTime;if(_recovery>0)return;
                _target=Battle.FindTarget(transform.position,Stats.Range);if(_target==null)return;
                _version=_target.SpawnVersion;_view.Face(_target.transform.position.x-transform.position.x);_skill=SkillReady;
                _clip=Battle.Settings.SelectedAnimations.Clip(DefenderRoster.Id(_kind)+(_skill?"_skill":"_attack"));
                _duration=_clip.Duration;_speed=_skill?_skillPlaybackRate:_duration/Stats.AttackPeriod;_acting=true;_elapsed=0;_release=0;_normalCounted=false;
                _view.Play(_skill?"skill":"attack",_speed,true);if(_skill){ConsumeSkillCharge();SkillCasts++;SelectedCombatEffects.For(Battle).BeginSkill(this,_target);Battle.NotifyChanged();}
            }
            _elapsed+=Time.deltaTime*_speed;
            while(_release<_clip.EventTimes.Length&&_elapsed>=_clip.EventTimes[_release])
            {
                int index=_release++;
                // The approved branching storm is one volley. Later cel events
                // remain in the source animation but must not repeat its damage.
                if(_skill&&_kind==DefenderKind.Lightning&&index>0)continue;
                if(_target==null||!_target.Alive||_target.SpawnVersion!=_version){_target=Battle.FindTarget(transform.position,Stats.Range);_version=_target==null?0:_target.SpawnVersion;}
                if(_target==null || Vector2.Distance(transform.position,_target.transform.position)>Stats.Range+.25f)continue;
                _view.SeekSelected(_elapsed);SelectedCombatEffects.For(Battle).Release(this,_target,_skill,index);
                if(_skill)SkillShotsFired++;
                else
                {
                    NormalShotsFired++;
                    if(!_normalCounted){RecordNormalAttack();_normalCounted=true;}
                }
            }
            if(_elapsed>=_duration)Finish();
        }
        private void Finish()
        {
            _acting=false;_recovery=.12f;_view.Play("idle",1,true);Battle.NotifyChanged();
        }
        private void LateUpdate()
        {
            if(Battle==null)return;_view.SetSelectedSpeed(Battle.Paused?0:_acting?0:1);
            if(_acting)_view.SeekSelected(_elapsed);
        }
    }
}
