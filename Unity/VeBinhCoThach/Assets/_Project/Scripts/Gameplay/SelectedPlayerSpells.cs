using System.Collections.Generic;
using UnityEngine;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    public sealed class SelectedPlayerSpells : MonoBehaviour
    {
        private BattleSession _battle;private readonly float[] _ready=new float[3];
        private readonly List<Hit> _hits=new List<Hit>();private struct Hit {public EnemyAgent target;public int version;public float time;}
        private float _barrierUntil;private int _charges;
        public int BarrierCharges=>Time.time<_barrierUntil?_charges:0;
        public int LastCastTargetCount {get;private set;}
        public bool HasTargets
        {get{foreach(var enemy in _battle.Spawner.ActiveEnemies)if(enemy!=null&&enemy.Alive)return true;return false;}}
        public static SelectedPlayerSpells Attach(BattleSession battle)
        {var spells=battle.GetComponent<SelectedPlayerSpells>();if(spells==null){spells=battle.gameObject.AddComponent<SelectedPlayerSpells>();spells._battle=battle;}return spells;}
        public float Remaining(int id)=>Mathf.Max(0,_ready[id]-Time.time);
        public bool Cast(int id)
        {
            if(id<0||id>2||!_battle.CanSimulate||Remaining(id)>0)return false;
            if(id!=2&&!HasTargets)return false;
            var fx=SelectedCombatEffects.For(_battle);LastCastTargetCount=0;
            _ready[id]=Time.time+(id==0?35:id==1?25:40);
            if(id==2)
            {
                GameAudio.Play(SoundCue.Barrier);_charges=2;_barrierUntil=Time.time+8.99f;var point=_battle.Route.PositionAt(_battle.Route.Length);
                fx.At("spell_barrier",point+new Vector3(0,-.8f),3.5f);_battle.SetMessage("Kết Giới đang bao thành • chặn tối đa 2 quái.");
            }
            else if(id==0)
            {
                GameAudio.Play(SoundCue.Meteor);
                foreach(var enemy in _battle.Spawner.ActiveEnemies)if(enemy.Alive)
                {
                    fx.AtTarget("spell_meteor",enemy,enemy.Stats.IsBoss?1.4f:1f);
                    _hits.Add(new Hit{target=enemy,version=enemy.SpawnVersion,time=Time.time+1.1f});
                    LastCastTargetCount++;
                }
                _battle.SetMessage("Thiên Thạch giáng xuống "+LastCastTargetCount+" kẻ địch trên toàn bản đồ!");
            }
            else
            {
                GameAudio.Play(SoundCue.Wind);
                foreach(var enemy in _battle.Spawner.ActiveEnemies)if(enemy.Alive)
                {
                    fx.AtTarget("spell_wind",enemy,enemy.Stats.IsBoss?1.4f:1.1f,true);
                    enemy.Slow(.5f,4);enemy.KnockUp(enemy.Stats.IsBoss?.8f:1.3f,enemy.Stats.IsBoss?.6f:1.3f);
                    LastCastTargetCount++;
                }
                _battle.SetMessage("Bão Gió hất tung "+LastCastTargetCount+" kẻ địch trên toàn bản đồ!");
            }
            return true;
        }
        public bool TryBlock()
        {if(BarrierCharges==0)return false;_charges--;GameAudio.Play(SoundCue.BarrierBlock);_battle.SetMessage("Kết Giới đã chặn quái • còn "+_charges+" lượt.");return true;}
        private void Update()
        {
            if(_battle==null)return;
            if(_battle.Phase!=BattlePhase.Fighting){_hits.Clear();return;}
            if(!_battle.CanSimulate)return;
            bool sounded=false;for(int i=_hits.Count-1;i>=0;i--){var hit=_hits[i];if(Time.time<hit.time)continue;if(!sounded){GameAudio.Play(SoundCue.MeteorHit);sounded=true;}if(hit.target!=null&&hit.target.Alive&&hit.target.SpawnVersion==hit.version)hit.target.TakeDamage(160,.3f);_hits.RemoveAt(i);}
        }
    }
}
