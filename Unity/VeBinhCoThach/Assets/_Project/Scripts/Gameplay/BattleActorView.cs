using UnityEngine;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    [DisallowMultipleComponent, RequireComponent(typeof(ActorVisual))]
    public sealed class BattleActorView : MonoBehaviour
    {
        [SerializeField] private SelectedAnimationLibrary _selectedLibrary;
        [SerializeField] private string _selectedOwner;
        [SerializeField] private SpriteAnimationPlayer _selectedPlayer;
        private ActorVisual _actor;
        private int _state;
        private bool _frozen;
        private float _frozenTime;
        public Animator Animator=>_actor.Animator;
        public SpriteRenderer Renderer=>_actor.Renderer;
        public bool UsesSelectedAnimation=>_selectedLibrary!=null&&_selectedPlayer!=null;
        public SpriteAnimationPlayer SelectedPlayer=>_selectedPlayer;
        public Vector3 Emitter=>UsesSelectedAnimation?_selectedPlayer.Emitter:transform.position+new Vector3(.72f*Mathf.Sign(transform.localScale.x),1);
        private void Awake()
        {
            _actor=GetComponent<ActorVisual>();
            if(UsesSelectedAnimation){Animator.enabled=false;
                // Migrated prefabs may still carry a legacy player on the same renderer.
                // Exactly one approved player owns that renderer, including during freeze.
                foreach(var player in Renderer.GetComponents<SpriteAnimationPlayer>())if(player!=_selectedPlayer)player.enabled=false;
                Renderer.transform.localScale=Vector3.one;Renderer.transform.localPosition=Vector3.zero;}
        }
        public void ConfigureSelected(SelectedAnimationLibrary library,string owner,SpriteAnimationPlayer player)
        {_selectedLibrary=library;_selectedOwner=owner;_selectedPlayer=player;_actor=GetComponent<ActorVisual>();}
        public void Play(string state,float speed=1,bool restart=false)
        {
            int id=UnityEngine.Animator.StringToHash(state);
            if(UsesSelectedAnimation)
            {
                _selectedPlayer.Speed=speed;
                if(restart||_state!=id){_selectedPlayer.Play(_selectedLibrary.Clip(_selectedOwner+"_"+state));_state=id;}
                return;
            }
            Animator.speed=speed;if(restart||_state!=id){Animator.Play(id,0,0);_state=id;}
        }
        public void SeekSelected(float seconds){if(UsesSelectedAnimation)_selectedPlayer.Seek(seconds);}
        public void SetSelectedSpeed(float speed){if(UsesSelectedAnimation)_selectedPlayer.Speed=speed;}
        public void SetFrozen(bool frozen)
        {
            if(!UsesSelectedAnimation||_frozen==frozen)return;_frozen=frozen;
            if(frozen){_frozenTime=_selectedPlayer.Elapsed;_selectedPlayer.Play(_selectedLibrary.Clip(_selectedOwner+"_frozen"));_selectedPlayer.Seek(Mathf.Min(.3f,_selectedPlayer.Clip.Duration-.001f));_selectedPlayer.Speed=0;}
            else{_selectedPlayer.Play(_selectedLibrary.Clip(_selectedOwner+"_move"));_selectedPlayer.Seek(_frozenTime);_selectedPlayer.Speed=1;_state=UnityEngine.Animator.StringToHash("move");}
        }
        public void ResetSelected(){_frozen=false;if(UsesSelectedAnimation)_selectedPlayer.Speed=1;}
        public void Face(float horizontal){if(Mathf.Abs(horizontal)>.025f)transform.localScale=new Vector3((horizontal<0?-1:1)*Mathf.Abs(transform.localScale.x),transform.localScale.y,transform.localScale.z);}
        public void Tint(Color color){Renderer.color=color;}
        public void Depth(float y){Renderer.sortingOrder=1000-Mathf.RoundToInt(y*80);}
    }
}
