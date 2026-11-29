using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Core
{
    [RequireComponent(typeof(Image))]
    public sealed class AnimatedGalleryItem : MonoBehaviour
    {
        [SerializeField] private SpriteClipDefinition _clip;
        private Image _image;private float _time;
        public void Configure(SpriteClipDefinition clip){_clip=clip;_image=GetComponent<Image>();_image.preserveAspect=true;if(clip!=null)_image.sprite=clip.Frames[0];}
        private void Awake()=>_image=GetComponent<Image>();
        private void OnEnable()=>_time=0;
        private void Update()
        {
            if(_clip==null)return;_time=(_time+Time.unscaledDeltaTime)%_clip.Duration;float t=0;
            for(int i=0;i<_clip.Frames.Length;i++){t+=_clip.Durations[i];if(_time<t){_image.sprite=_clip.Frames[i];break;}}
        }
    }
}
