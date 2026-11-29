using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    // UI-only fixed crop removes the approved atlas's transparent margins.
    // Every frame uses the same rectangle; no texture, body proportions or pivot is animated.
    [RequireComponent(typeof(Image))]
    public sealed class RosterIdleImage : MonoBehaviour
    {
        private SpriteClipDefinition _clip;private Sprite[] _frames;private Image _image;private float _time;private Rect _crop;
        public void Configure(SpriteClipDefinition clip)
        {
            Configure(clip, new Rect(25, 16, 270, 254));
        }
        public void Configure(SpriteClipDefinition clip,Rect crop)
        {
            if(_clip==clip&&_crop==crop)return;Clear();_clip=clip;_crop=crop;_image=GetComponent<Image>();_image.enabled=true;_image.preserveAspect=true;_frames=new Sprite[clip.Frames.Length];
            for(int i=0;i<_frames.Length;i++){var f=clip.Frames[i];var r=f.rect;_frames[i]=Sprite.Create(f.texture,new Rect(r.x+crop.x,r.y+crop.y,crop.width,crop.height),new Vector2(.5f,.5f),140,0,SpriteMeshType.FullRect);}_image.sprite=_frames[0];
        }
        private void Update(){if(_clip==null)return;_time=(_time+Time.unscaledDeltaTime)%_clip.Duration;float end=0;for(int i=0;i<_frames.Length;i++){end+=_clip.Durations[i];if(_time<end){_image.sprite=_frames[i];break;}}}
        public void Clear(){if(_frames!=null)foreach(var sprite in _frames)if(sprite!=null)Destroy(sprite);_frames=null;_clip=null;_time=0;if(_image!=null){_image.sprite=null;_image.enabled=false;}}
        private void OnDestroy()=>Clear();
    }
}
