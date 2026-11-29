using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VeBinhCoThach.Core
{
    [RequireComponent(typeof(Button))]
    public sealed class SceneLink : MonoBehaviour
    {
        [SerializeField] private string _targetScene;
        private Button _button;
        private void Awake()=>_button=GetComponent<Button>();
        private void OnEnable(){ if(_button==null)_button=GetComponent<Button>(); _button.onClick.AddListener(Navigate); }
        private void OnDisable(){ if(_button!=null)_button.onClick.RemoveListener(Navigate); }
        private void Navigate(){if(VeBinhCoThach.Gameplay.CampaignLoadout.IsBattleScene(_targetScene,out int level))VeBinhCoThach.Gameplay.CampaignLoadout.Open(level);else SceneManager.LoadScene(_targetScene); }
        public void Configure(string scene)=>_targetScene=scene;
    }
}
