using UnityEngine;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.AR
{
    public sealed class RelicArVisual : MonoBehaviour
    {
        private GameObject _content;
        private Transform _anchor, _portrait;
        private Camera _camera;
        private SpriteAnimationPlayer _animation;
        private LineRenderer _ring, _innerRing;
        private float _phase;
        public bool Visible => _content!=null && _content.activeSelf;
        public SpriteClipDefinition CurrentClip => _animation!=null ? _animation.Clip : null;

        public void Initialize(Camera camera, Material material)
        {
            _camera=camera;
            _content=new GameObject("Tracked relic display"); _content.transform.SetParent(transform,false);
            var portrait=new GameObject("Animated relic",typeof(SpriteRenderer),typeof(SpriteAnimationPlayer));
            portrait.transform.SetParent(_content.transform,false); _portrait=portrait.transform;
            var renderer=portrait.GetComponent<SpriteRenderer>(); renderer.sharedMaterial=material; renderer.sortingOrder=2;
            _animation=portrait.GetComponent<SpriteAnimationPlayer>(); _animation.Speed=.8f;
            _ring=Ring("Relic light ring",.064f,.0012f,material);
            _innerRing=Ring("Inner light ring",.049f,.00055f,material);
            _content.SetActive(false);
        }
        private LineRenderer Ring(string name,float radius,float width,Material material)
        {
            var go=new GameObject(name,typeof(LineRenderer));go.transform.SetParent(_content.transform,false);
            var line=go.GetComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.widthMultiplier=width;
            line.sharedMaterial=material;line.positionCount=80;
            for(int i=0;i<80;i++){float angle=i*Mathf.PI*2/80;line.SetPosition(i,new Vector3(Mathf.Cos(angle)*radius,.001f,Mathf.Sin(angle)*radius));}
            return line;
        }
        public void Select(SpriteClipDefinition clip,Color tint)
        {
            if(clip==null || clip.Frames.Length==0) { SetMarker(null,false); return; }
            if(_animation.Clip!=clip) _animation.Play(clip);
            // Uniform scale preserves sprite proportions; no mesh warping or cropped limb animation.
            _portrait.localScale=Vector3.one*(.12f/Mathf.Max(.01f,clip.Frames[0].bounds.size.y));
            _ring.startColor=_ring.endColor=new Color(tint.r,tint.g,tint.b,.85f);
            _innerRing.startColor=_innerRing.endColor=new Color(tint.r,tint.g,tint.b,.36f);
        }
        public void SetMarker(Transform anchor,bool visible)
        {
            _anchor=anchor;
            if(_content!=null) _content.SetActive(visible && anchor!=null && _animation.Clip!=null);
            if(Visible) Place();
        }
        private void Place()
        {
            _content.transform.SetPositionAndRotation(_anchor.position,_anchor.rotation);
            _portrait.localPosition=new Vector3(0,.085f+Mathf.Sin(_phase)*.003f,0);
            if(_camera!=null) _portrait.rotation=Quaternion.LookRotation(_camera.transform.forward,_camera.transform.up);
        }
        private void LateUpdate()
        {
            if(!Visible)return;
            if(_anchor==null){SetMarker(null,false);return;}
            _phase+=Time.unscaledDeltaTime*1.4f;Place();
        }
    }
}
