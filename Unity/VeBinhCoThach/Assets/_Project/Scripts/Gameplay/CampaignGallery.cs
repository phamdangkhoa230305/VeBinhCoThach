using UnityEngine;
using UnityEngine.UI;
namespace VeBinhCoThach.Gameplay
{
    public sealed class CampaignGallery : MonoBehaviour
    {
        [SerializeField] private Image[] _portraits;
        [SerializeField] private Text[] _captions;
        [SerializeField] private bool _relics;
        public void Configure(Image[] portraits,Text[] captions,bool relics) { _portraits=portraits;_captions=captions;_relics=relics; }
        private void OnEnable()
        {
            var progress=new LocalCampaignStore().Load();
            string[] names=_relics?new[]{"Ấn Phong Lâm","Lõi Hỏa Thành","Tinh Hoa Băng","Tâm Lôi Cổ"}:new[]{"Cung thủ Gió","Hỏa Tinh","Băng Lam","Lôi Vũ"};
            for(int i=0;i<_portraits.Length;i++)
            {
                bool unlocked=_relics?progress.OwnsRelic(i):i<progress.highestUnlockedLevel;
                _portraits[i].color=unlocked?Color.white:new Color(.2f,.25f,.28f,.65f);
                _captions[i].text=names[i]+"\n"+(unlocked?"ĐÃ MỞ KHÓA":"Vượt ải "+(_relics?i+1:i)+" để mở");
                _captions[i].fontSize=22;
            }
        }
    }
}
