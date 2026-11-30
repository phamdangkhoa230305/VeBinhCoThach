using System.Collections.Generic;
using UnityEngine;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>World-space effects and pooled projectiles. They never resize a tower.</summary>
    public sealed class SelectedCombatEffects : MonoBehaviour
    {
        private readonly Stack<SelectedCombatEffect> _pool=new Stack<SelectedCombatEffect>();
        private readonly List<PendingHit> _pending=new List<PendingHit>();
        private readonly Dictionary<DefenderTower,LockedEnemy[]> _stormTargets=new Dictionary<DefenderTower,LockedEnemy[]>();
        private struct LockedEnemy {public EnemyAgent enemy;public int version;}
        private BattleSession _battle;
        private struct PendingHit {public EnemyAgent enemy;public int version,damage;public float at,range;public Vector3 centre;public bool freeze;}
        public static SelectedCombatEffects For(BattleSession battle)
        {var fx=battle.GetComponent<SelectedCombatEffects>();if(fx==null){fx=battle.gameObject.AddComponent<SelectedCombatEffects>();fx._battle=battle;}return fx;}
        private SelectedCombatEffect Rent()
        {
            if(_pool.Count>0){var recycled=_pool.Pop();recycled.gameObject.SetActive(true);return recycled;}
            var root=new GameObject("Selected combat effect",typeof(SpriteRenderer),typeof(SpriteAnimationPlayer),typeof(SelectedCombatEffect));root.transform.SetParent(transform,false);
            var renderer=root.GetComponent<SpriteRenderer>();renderer.sharedMaterial=_battle.Settings.SpriteMaterial;renderer.sortingLayerName="Effects";renderer.sortingOrder=5000;
            var effect=root.GetComponent<SelectedCombatEffect>();effect.Configure(this,_battle,root.GetComponent<SpriteAnimationPlayer>());return effect;
        }
        public SelectedCombatEffect At(string id,Vector3 position,float scale=1)
        {var clip=_battle.Settings.SelectedAnimations.Clip(id);if(clip==null)return null;var effect=Rent();effect.At(clip,position,scale);return effect;}
        public SelectedCombatEffect AtTarget(string id,EnemyAgent target,float scale,bool stopOnLost=false)
        {var effect=At(id,target.transform.position,scale);if(effect!=null)effect.Follow(target,stopOnLost);return effect;}
        public void Shot(string flight,string impact,Vector3 muzzle,EnemyAgent target,int damage,float scale,float radius=0,float penetration=.55f,bool skillShot=false)
        {var clip=_battle.Settings.SelectedAnimations.Clip(flight);if(clip==null)return;Rent().Shot(clip,_battle.Settings.SelectedAnimations.Clip(impact),muzzle,target,damage,scale,radius,penetration,skillShot);}
        internal void Recycle(SelectedCombatEffect effect){effect.gameObject.SetActive(false);effect.transform.rotation=Quaternion.identity;_pool.Push(effect);}
        public void BeginSkill(DefenderTower tower,EnemyAgent target)
        {
            GameAudio.Play((int)tower.Kind==1?SoundCue.FireCharge:(int)tower.Kind==2?SoundCue.FrostSkill:SoundCue.LightningCharge);
            if((int)tower.Kind==2)FrostBlizzardEffect.For(tower,_battle).Begin(tower.SkillDuration);
            if((int)tower.Kind==3)
            {
                var picks=new List<LockedEnemy>();Vector3 centre=Vector3.zero;
                foreach(var enemy in _battle.Spawner.ActiveEnemies){if(!enemy.Alive||(enemy.transform.position-tower.transform.position).sqrMagnitude>tower.Stats.Range*tower.Stats.Range)continue;picks.Add(new LockedEnemy{enemy=enemy,version=enemy.SpawnVersion});centre+=enemy.AimPoint;if(picks.Count==4)break;}
                if(picks.Count==0){picks.Add(new LockedEnemy{enemy=target,version=target.SpawnVersion});centre=target.AimPoint;}
                _stormTargets[tower]=picks.ToArray();At("lightning_cloud",centre/picks.Count+Vector3.up*1.83f,1);
            }
        }
        public void Release(DefenderTower tower,EnemyAgent target,bool skill,int index)
        {
            string id=DefenderRoster.Id(tower.Kind);
            if(!skill){GameAudio.Play((int)tower.Kind==1?SoundCue.FireShot:(int)tower.Kind==2?SoundCue.FrostShot:SoundCue.LightningShot);Shot(id=="hoatinh"?"vfx_fireball":"vfx_"+id+"_flight",id=="hoatinh"?"vfx_fire-impact_impact":"vfx_"+id+"_impact",tower.Muzzle,target,tower.Stats.Damage,id=="hoatinh"?.42f:.55f,id=="hoatinh"?tower.Stats.BlastRadius:0,tower.Stats.ArmorPenetration,false);return;}
            if((int)tower.Kind==1){GameAudio.Play(SoundCue.FireShot);Shot("vfx_fireball","vfx_fire-impact_impact",tower.Muzzle,target,Mathf.RoundToInt(tower.Stats.Damage*2.2f),1.2f,tower.Stats.BlastRadius*1.4f,1,true);return;}
            if((int)tower.Kind==2)
            {
                Vector3 from=tower.transform.position;float radius=tower.Stats.Range;FrostBlizzardEffect.For(tower,_battle).Release(radius);
                foreach(var enemy in _battle.Spawner.ActiveEnemies)
                {
                    if(!enemy.Alive)continue;Vector3 d=enemy.transform.position-from;
                    if(d.sqrMagnitude>radius*radius)continue;
                    _pending.Add(new PendingHit{enemy=enemy,version=enemy.SpawnVersion,damage=tower.Stats.Damage*2,at=Time.time+.65f*Mathf.Clamp01(d.magnitude/radius),freeze=true,centre=from,range=radius});
                }
            }
            else
            {
                // A strike is positioned at the actual target, independent of the
                // cloud asset's original illustration layout.
                if(_stormTargets.TryGetValue(tower,out var picks)&&picks.Length>0){var pick=picks[index%picks.Length];if(pick.enemy!=null&&pick.enemy.Alive&&pick.enemy.SpawnVersion==pick.version)target=pick.enemy;}
                At("lightning_bolt",target.AimPoint);GameAudio.Play(SoundCue.LightningBolt);
                _pending.Add(new PendingHit{enemy=target,version=target.SpawnVersion,damage=tower.Stats.Damage*2,at=Time.time+.07f});
            }
        }
        public int AreaDamage(Vector3 centre,float radius,int damage,float penetration)
        {int hits=0;var active=_battle.Spawner.ActiveEnemies;for(int i=active.Count-1;i>=0;i--){var enemy=active[i];if(enemy.Alive&&(enemy.AimPoint-centre).sqrMagnitude<=radius*radius&&enemy.TakeDamage(damage,penetration))hits++;}return hits;}
        private void Update()
        {
            if(_battle==null||!_battle.CanSimulate)return;
            for(int i=_pending.Count-1;i>=0;i--){var hit=_pending[i];if(Time.time<hit.at)continue;if(hit.enemy!=null&&hit.enemy.Alive&&hit.enemy.SpawnVersion==hit.version&&(!hit.freeze||(hit.enemy.transform.position-hit.centre).sqrMagnitude<=hit.range*hit.range)){hit.enemy.TakeDamage(hit.damage);if(hit.freeze&&hit.enemy.Alive){GameAudio.Play(SoundCue.FrostHit);hit.enemy.Freeze(1.5f);}}_pending.RemoveAt(i);}
        }
    }
    public sealed class SelectedCombatEffect : MonoBehaviour
    {
        private SelectedCombatEffects _owner;private BattleSession _battle;private SpriteAnimationPlayer _player;
        private SpriteClipDefinition _impact;private EnemyAgent _target;private Vector3 _from,_to;
        private int _version,_damage;private float _age,_duration,_scale,_radius,_penetration;private bool _shot,_follow,_stopOnLost;
        public bool IsSkillShot { get; private set; }
        public bool Impacted { get; private set; }
        public int HitCount { get; private set; }
        public Vector3 LaunchOrigin=>_from;
        public Vector3 ImpactPoint=>_to;
        public int Damage=>_damage;
        public float ArmorPenetration=>_penetration;
        public void Configure(SelectedCombatEffects owner,BattleSession battle,SpriteAnimationPlayer player){_owner=owner;_battle=battle;_player=player;}
        public void At(SpriteClipDefinition clip,Vector3 point,float scale)
        {_shot=false;_follow=false;_stopOnLost=false;_target=null;_age=0;IsSkillShot=false;Impacted=false;HitCount=0;_duration=clip.Duration;_scale=scale;transform.SetPositionAndRotation(point,Quaternion.identity);transform.localScale=Vector3.one*scale;_player.Speed=1;_player.Play(clip);}
        public void Follow(EnemyAgent target,bool stopOnLost)
        {_follow=true;_target=target;_version=target.SpawnVersion;_stopOnLost=stopOnLost;}
        public void Shot(SpriteClipDefinition clip,SpriteClipDefinition impact,Vector3 from,EnemyAgent target,int damage,float scale,float radius,float penetration,bool skillShot)
        {At(clip,from,scale);_shot=true;_impact=impact;_from=from;_to=target.AimPoint;_target=target;_version=target.SpawnVersion;_damage=damage;_radius=radius;_penetration=penetration;IsSkillShot=skillShot;_duration=Mathf.Clamp(Vector3.Distance(from,_to)/13,.2f,.6f);}
        private void Update()
        {
            if(_battle.Phase!=BattlePhase.Fighting){_owner.Recycle(this);return;}if(!_battle.CanSimulate)return;
            _age+=Time.deltaTime;
            if(_follow)
            {
                if(_target!=null&&_target.Alive&&_target.SpawnVersion==_version)transform.position=_target.transform.position;
                else if(_stopOnLost){_owner.Recycle(this);return;}
                else _follow=false;
            }
            if(_shot){if(_target!=null&&_target.Alive&&_target.SpawnVersion==_version)_to=_target.AimPoint;float q=Mathf.Clamp01(_age/_duration);Vector3 point=Vector3.Lerp(_from,_to,q);point.y+=(_radius>0?.65f:.08f)*Mathf.Sin(q*Mathf.PI);transform.position=point;Vector3 direction=_to-_from;transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);}
            if(_age<_duration)return;
            if(_shot){GameAudio.Play(_player.Clip.Id=="vfx_fireball"?SoundCue.FireHit:_player.Clip.Id.Contains("frost")?SoundCue.FrostHit:SoundCue.LightningHit);Impacted=true;if(_radius>0)HitCount=_owner.AreaDamage(_to,_radius,_damage,_penetration);else if(_target!=null&&_target.Alive&&_target.SpawnVersion==_version&&_target.TakeDamage(_damage,_penetration))HitCount=1;if(_impact!=null)_owner.At(_impact.Id,_to,_scale);}
            _owner.Recycle(this);
        }
    }
}
