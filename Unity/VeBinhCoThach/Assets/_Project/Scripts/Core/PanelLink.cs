using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Core
{
    [RequireComponent(typeof(Button))]
    public sealed class PanelLink : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private bool _visible=true;
        [SerializeField] private bool _openAudioSettings;
        public bool OpensAudioSettings=>_openAudioSettings;
        public void ConfigureAudioSettings()=>_openAudioSettings=true;
        private Button _button;
        private void Awake()=>_button=GetComponent<Button>();
        private void OnEnable(){ if(_button==null)_button=GetComponent<Button>();_button.onClick.AddListener(SetVisibility); }
        private void OnDisable(){ if(_button!=null)_button.onClick.RemoveListener(SetVisibility); }
        private void SetVisibility(){if(_openAudioSettings){VeBinhCoThach.Audio.GameAudio.ShowSettings();return;}if(_panel!=null)_panel.SetActive(_visible);}
        public void Configure(GameObject panel,bool visible){_panel=panel;_visible=visible;}
    }
}
