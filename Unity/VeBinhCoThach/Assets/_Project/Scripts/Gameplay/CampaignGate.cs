using UnityEngine;
using UnityEngine.UI;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(Button))]
    public sealed class CampaignGate : MonoBehaviour
    {
        [SerializeField] private int _level;
        [SerializeField] private Text _label;
        [SerializeField] private string _title;
        public void Configure(int level,Text label,string title) { _level=level;_label=label;_title=title; }
        private void OnEnable()
        {
            var progress=new LocalCampaignStore().Load();
            bool unlocked=_level<=progress.highestUnlockedLevel;
            GetComponent<Button>().interactable=unlocked;
            _label.text=_title+(unlocked?(progress.Completed(_level)?"\nĐÃ CHINH PHỤC":"\nSẴN SÀNG PHÒNG THỦ"):"\nVượt ải "+(_level-1)+" để mở");
            _label.resizeTextForBestFit=true;_label.resizeTextMinSize=16;_label.resizeTextMaxSize=30;
        }
    }
}
