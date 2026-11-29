using System.Collections.Generic;
using UnityEngine;
using VeBinhCoThach.Audio;
using UnityEngine.Pool;
namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleSpawner : MonoBehaviour
    {
        private readonly List<EnemyAgent> _active=new List<EnemyAgent>();
        private readonly Dictionary<EnemyStats,ObjectPool<EnemyAgent>> _pools=new Dictionary<EnemyStats,ObjectPool<EnemyAgent>>();
        private ObjectPool<ArrowProjectile> _arrows;
        private ObjectPool<CannonballProjectile> _shells;
        private BattleSession _battle;
        private Transform _enemyRoot,_arrowRoot;
        public int ActiveCount=>_active.Count;
        public IReadOnlyList<EnemyAgent> ActiveEnemies=>_active;
        public void Initialize(BattleSession battle)
        {
            _battle=battle;
            _enemyRoot=new GameObject("Enemies").transform; _enemyRoot.SetParent(transform,false);
            _arrowRoot=new GameObject("Projectiles").transform; _arrowRoot.SetParent(transform,false);
            foreach(var entry in battle.Settings.Enemies)
            {
                var stats=entry;
                _pools.Add(stats,new ObjectPool<EnemyAgent>(
                    ()=>{var enemy=Instantiate(stats.Prefab,_enemyRoot);enemy.gameObject.SetActive(false);return enemy;},
                    enemy=>enemy.gameObject.SetActive(true),enemy=>enemy.gameObject.SetActive(false),enemy=>Destroy(enemy.gameObject),true,12,64));
            }
            _arrows=new ObjectPool<ArrowProjectile>(
                ()=>{var arrow=Instantiate(battle.Settings.ArrowPrefab,_arrowRoot);arrow.gameObject.SetActive(false);return arrow;},
                arrow=>arrow.gameObject.SetActive(true),arrow=>arrow.gameObject.SetActive(false),arrow=>Destroy(arrow.gameObject),true,24,128);
        }
        public EnemyAgent Spawn(EnemyStats stats,float healthMultiplier,int routeIndex=0)
        {
            if(routeIndex<0 || routeIndex>=_battle.Routes.Length) throw new System.ArgumentOutOfRangeException(nameof(routeIndex));
            var enemy=_pools[stats].Get();
            enemy.Spawn(_battle,stats,_battle.Routes[routeIndex],healthMultiplier,routeIndex);
            _active.Add(enemy);if(stats.IsBoss)GameAudio.Play(SoundCue.BossArrival); _battle.NotifyChanged();
            return enemy;
        }
        public void Resolve(EnemyAgent enemy) { _active.Remove(enemy); }
        public void Return(EnemyAgent enemy) { _active.Remove(enemy); _pools[enemy.Stats].Release(enemy); }
        public void Fire(DefenderTower source,EnemyAgent target,int damage,float facing)
        { _arrows.Get().Launch(_battle,source.Muzzle,target,damage,facing);GameAudio.Play(SoundCue.ArrowShot); }
        public void FireSkill(ArcherTower source,EnemyAgent target,int damage,float facing,Vector3 muzzle)
        { _arrows.Get().Launch(_battle,muzzle,target,damage,facing,_battle.Settings.ArcherSkill.ArrowVfx);GameAudio.Play(SoundCue.ArrowShot); }
        public void Return(ArrowProjectile arrow) { _arrows.Release(arrow); }
        public void FireShell(Vector3 muzzle,EnemyAgent target,int damage,float radius,float penetration,float facing,bool skill)
        {
            if(_shells==null)
                _shells=new ObjectPool<CannonballProjectile>(
                    ()=>{var shell=Instantiate(_battle.Settings.CannonballPrefab,_arrowRoot);shell.gameObject.SetActive(false);return shell;},
                    shell=>shell.gameObject.SetActive(true),shell=>shell.gameObject.SetActive(false),shell=>Destroy(shell.gameObject),true,12,64);
            _shells.Get().Launch(_battle,muzzle,target,damage,radius,penetration,facing,skill);
        }
        public void Return(CannonballProjectile shell) { _shells.Release(shell); }
        public int Explode(Vector3 centre,float radius,int damage,float penetration)
        {
            int hits=0;
            for(int i=_active.Count-1;i>=0;i--)
            {
                var enemy=_active[i];
                if(enemy.Alive && !enemy.Stats.IsFlying && (enemy.AimPoint-centre).sqrMagnitude<=radius*radius)
                    if(enemy.TakeDamage(damage,penetration))hits++;
            }
            return hits;
        }
        public EnemyAgent FindTarget(Vector3 origin,float range,bool groundOnly=false)
        {
            EnemyAgent best=null; float nearest=float.MaxValue; float squared=range*range;
            for(int i=0;i<_active.Count;i++)
            {
                var enemy=_active[i];
                if(enemy.Alive && (!groundOnly || !enemy.Stats.IsFlying) && (enemy.transform.position-origin).sqrMagnitude<=squared && enemy.RemainingDistance<nearest)
                {best=enemy;nearest=enemy.RemainingDistance;}
            }
            return best;
        }
        public void StopRemaining()
        {
            for(int i=_active.Count-1;i>=0;i--) _active[i].DespawnSilently();
        }
        private void OnDestroy()
        {
            foreach(var pool in _pools.Values) pool.Clear();
            _arrows?.Clear();_shells?.Clear();
        }
    }
}
