using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(BattleActorView))]
    public sealed class EnemyAgent : MonoBehaviour
    {
        private BattleActorView _view;
        private BattleSession _battle;
        private EnemyStats _stats;
        private BattleRoute _route;
        private LineRenderer _healthBack,_healthFill;
        private float _distance,_deathTimer,_hitTimer,_freezeTimer,_slowTimer,_slowFactor=1;
        public bool Frozen=>_freezeTimer>0;
        private int _maximum,_health;
        private bool _resolved,_returned;
        public int RouteIndex { get; private set; }
        public float RemainingDistance => _route==null ? float.MaxValue : Mathf.Max(0,_route.Length-_distance);
        public int SpawnVersion { get; private set; }
        public bool Alive => !_resolved && !_returned && gameObject.activeInHierarchy;
        public int Health => _health;
        public int MaximumHealth => _maximum;
        public float Progress => _route==null?0:_distance/_route.Length;
        public Vector3 AimPoint => transform.position+Vector3.up*.7f;
        public EnemyStats Stats => _stats;
        private void Awake() { _view=GetComponent<BattleActorView>(); }
        public void Spawn(BattleSession battle,EnemyStats stats,BattleRoute route,float multiplier,int routeIndex=0)
        {
            _battle=battle; _stats=stats; _route=route; RouteIndex=routeIndex; SpawnVersion++;
            _maximum=Mathf.Max(1,Mathf.RoundToInt(stats.Health*multiplier)); _health=_maximum;
            _freezeTimer=_slowTimer=0;_slowFactor=1;_view.ResetSelected();
            _distance=0; _resolved=false; _returned=false; _deathTimer=0; _hitTimer=0;
            transform.position=route.PositionAt(0); transform.localScale=Vector3.one*Mathf.Max(.5f,stats.VisualScale);
            _view.Play("move",1,true); _view.Tint(Color.white); _view.Depth(transform.position.y);
            if(_healthBack==null)
            {
                _healthBack=BattleGeometry.Line(transform,"Health background",battle.Settings.SpriteMaterial,new Color(.03f,.08f,.08f,.95f),.09f,3000);
                _healthFill=BattleGeometry.Line(transform,"Health",battle.Settings.SpriteMaterial,new Color(.5f,.95f,.4f),.055f,3001);
                _healthBack.positionCount=_healthFill.positionCount=2;
                _healthBack.SetPosition(0,new Vector3(-.4f,1.65f)); _healthBack.SetPosition(1,new Vector3(.4f,1.65f));
            }
            _healthBack.enabled=_healthFill.enabled=false;
        }
        private void Update()
        {
            if(_returned || _battle==null) return;
            if(_resolved)
            {
                _deathTimer-=Time.deltaTime;
                if(_deathTimer<=0) Return();
                return;
            }
            if(!_battle.CanSimulate) return;
            if(_freezeTimer>0){_freezeTimer-=Time.deltaTime;_view.SetSelectedSpeed(0);if(_freezeTimer<=0){_view.SetFrozen(false);_view.Play("move",1,true);}return;}
            if(_slowTimer>0){_slowTimer-=Time.deltaTime;if(_slowTimer<=0)_slowFactor=1;}
            if(_hitTimer>0)
            {
                _hitTimer-=Time.deltaTime;
                if(_hitTimer<=0) { _view.Tint(Color.white); _view.Play("move"); }
            }
            Vector3 before=transform.position;
            _distance+=_stats.Speed*_slowFactor*Time.deltaTime;
            transform.position=_route.PositionAt(_distance);
            _view.Face(transform.position.x-before.x); _view.Depth(transform.position.y);
            if(_distance>=_route.Length)
            {
                // The barrier blocks ordinary units. A boss must remain in the
                // battle: consume a charge to repel it, never delete it for free.
                var barrier=_battle.GetComponent<SelectedPlayerSpells>();
                if(_stats.IsBoss && barrier!=null && barrier.TryBlock())
                {
                    _distance=Mathf.Max(0,_route.Length-4);transform.position=_route.PositionAt(_distance);
                    Freeze(1.5f);_battle.SetMessage("Kết Giới đẩy lùi Xà Vương! Tập trung hỏa lực hạ boss.");return;
                }
                _resolved=true;
                _battle.EnemyEscaped(this);
                Return();
            }
        }
        public bool TakeDamage(int amount,float armorPenetration=0)
        {
            if(!Alive || amount<=0 || !_battle.CanSimulate) return false;
            int effective=Mathf.Max(1,Mathf.RoundToInt(amount*(1-_stats.ArmorReduction*(1-Mathf.Clamp01(armorPenetration)))));
            _health=Mathf.Max(0,_health-effective);
            if(_health==0)
            {
                _resolved=true; _deathTimer=.5f;
                _view.ResetSelected();_view.Tint(Color.white); _view.Play("death",1,true);
                _healthBack.enabled=_healthFill.enabled=false;
                _battle.EnemyKilled(this);
            }
            else
            {
                if(!Frozen){_hitTimer=.3334f; _view.Play("hit",1,true); _view.Tint(new Color(1,.85f,.8f));}
                _healthBack.enabled=_healthFill.enabled=true;
                _healthFill.SetPosition(0,new Vector3(-.4f,1.65f));
                _healthFill.SetPosition(1,new Vector3(Mathf.Lerp(-.4f,.4f,(float)_health/_maximum),1.65f));
            }
            return true;
        }
        public void Freeze(float seconds)
        {if(!Alive)return;_freezeTimer=Mathf.Max(_freezeTimer,seconds);_hitTimer=0;_view.Tint(Color.white);_view.SetFrozen(true);}
        public void Slow(float factor,float seconds)
        {if(!Alive)return;_slowFactor=Mathf.Clamp(factor,.1f,1);_slowTimer=Mathf.Max(_slowTimer,seconds);}
        public void DespawnSilently() { _resolved=true; Return(); }
        private void Return()
        {
            if(_returned) return;
            _returned=true; _battle.ReturnEnemy(this);
        }
    }
}
