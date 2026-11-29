using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(Button))]
    public sealed class PlacementPadButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        [SerializeField] private BattleSession _battle;
        [SerializeField] private int _index;
        private Button _button;
        private void Awake() { _button=GetComponent<Button>(); }
        private void OnEnable() { if(_button==null)_button=GetComponent<Button>();_button.onClick.AddListener(Select); }
        private void OnDisable() { _button.onClick.RemoveListener(Select); }
        private void Select() { _battle.SelectPad(_index); }
        public void OnPointerEnter(PointerEventData data)=>_battle.PreviewPlacementPad(_index);
        public void OnPointerExit(PointerEventData data)=>_battle.ClearPlacementPreview();
        public void Configure(BattleSession battle,int index) { _battle=battle;_index=index; }
    }
}
