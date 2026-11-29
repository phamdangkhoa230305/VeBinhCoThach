using UnityEngine;
using UnityEngine.UI;
namespace VeBinhCoThach.Audio
{
    [DisallowMultipleComponent,RequireComponent(typeof(Button))]
    public sealed class UiAudioFeedback:MonoBehaviour
    {
        private Button _button;
        private void Awake()=>_button=GetComponent<Button>();
        private void OnEnable(){if(_button==null)_button=GetComponent<Button>();_button.onClick.AddListener(Click);}
        private void OnDisable(){if(_button!=null)_button.onClick.RemoveListener(Click);}
        private void Click(){if(_button.IsInteractable())GameAudio.Play(name.Contains("Close")||name.Contains("Back")?SoundCue.UiBack:SoundCue.UiClick);}
    }
}
