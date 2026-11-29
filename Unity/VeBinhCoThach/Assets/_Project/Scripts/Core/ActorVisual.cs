using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Core
{
    public sealed class ActorVisual : MonoBehaviour
    {
        [SerializeField] private UnitDefinition _definition;
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _renderer;
        public UnitDefinition Definition=>_definition;
        public Animator Animator=>_animator;
        public SpriteRenderer Renderer=>_renderer;
        public void Configure(UnitDefinition definition,Animator animator,SpriteRenderer renderer)
        { _definition=definition;_animator=animator;_renderer=renderer; }
    }
}
