using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    public sealed class WaveDirector : MonoBehaviour
    {
        private BattleSession _battle;
        private int _group,_spawnedInGroup,_spawnOrdinal;
        private float _delay;
        private bool _spawning;
        private float _preparationDelay;
        public int WaveNumber { get; private set; }
        public bool HasNext=>_battle!=null && WaveNumber<_battle.Settings.Waves.Length;
        public void Initialize(BattleSession battle) { _battle=battle;_preparationDelay=Mathf.Max(0,battle.Settings.FirstWaveDelay); }
        public void Begin()
        {
            WaveNumber++; _group=0; _spawnedInGroup=0; _delay=.4f; _spawnOrdinal=0; _spawning=true;
        }
        private void Update()
        {
            if(_battle==null || _battle.Paused) return;
            if(_battle.Phase==BattlePhase.Preparation && HasNext)
            {
                _preparationDelay-=Time.deltaTime;
                if(_preparationDelay<=0)_battle.StartNextWave();
                return;
            }
            if(!_battle.CanSimulate)return;
            var wave=_battle.Settings.Waves[WaveNumber-1];
            if(_spawning)
            {
                _delay-=Time.deltaTime;
                if(_delay<=0)
                {
                    var group=wave.Groups[_group];
                    int route=group.RouteIndex<0 ? _spawnOrdinal%_battle.Routes.Length : group.RouteIndex;
                    _spawnOrdinal++;
                    _battle.Spawner.Spawn(_battle.Settings.Enemies[group.EnemyIndex],wave.HealthMultiplier,route);
                    _spawnedInGroup++; _delay+=group.Interval;
                    if(_spawnedInGroup>=group.Count)
                    {
                        _group++; _spawnedInGroup=0;
                        if(_group>=wave.Groups.Length) _spawning=false;
                    }
                }
            }
            if(!_spawning && _battle.Spawner.ActiveCount==0){_preparationDelay=Mathf.Max(0,_battle.Settings.WaveInterval);_battle.CompleteWave(wave.ClearBonus);}
        }
    }
}
