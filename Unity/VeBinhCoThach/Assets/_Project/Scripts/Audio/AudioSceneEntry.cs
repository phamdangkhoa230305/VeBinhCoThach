using UnityEngine;
namespace VeBinhCoThach.Audio
{
    public sealed class AudioSceneEntry:MonoBehaviour
    {
        [SerializeField]private GameAudioCatalog _catalog;
        public void Configure(GameAudioCatalog catalog)=>_catalog=catalog;
        private void Awake(){if(_catalog!=null)GameAudio.Ensure(_catalog);}
    }
}
