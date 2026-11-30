using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(RawImage))]
    public sealed class GestureStrokeCanvas : MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler,IEndDragHandler
    {
        private const int Width=512,Height=336;
        private readonly List<List<Vector2>> _strokes=new();
        private Texture2D _texture;
        private Color32[] _pixels;
        private RectTransform _rect;
        private List<Vector2> _current;
        private int? _pointer;
        private bool _dirty;
        public event Action StrokeStarted;
        public event Action StrokeCompleted;
        public bool InputEnabled {get;set;}=true;
        public bool IsDrawing=>_pointer.HasValue;
        public int StrokeCount=>_strokes.Count;
        public int PointCount {get{int n=0;foreach(var stroke in _strokes)n+=stroke.Count;return n;}}
        public Texture2D StrokeTexture=>_texture;
        private void Awake()
        {
            _rect=(RectTransform)transform;_texture=new Texture2D(Width,Height,TextureFormat.RGBA32,false){name="Gesture drawing (transient)",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            _pixels=new Color32[Width*Height];GetComponent<RawImage>().texture=_texture;Clear();
        }
        private void LateUpdate(){if(!_dirty)return;_texture.SetPixels32(_pixels);_texture.Apply(false,false);_dirty=false;}
        public void Clear(){_strokes.Clear();_current=null;_pointer=null;Array.Clear(_pixels,0,_pixels.Length);_dirty=true;}
        private bool Position(PointerEventData data,out Vector2 point)
        {
            point=default;if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect,data.position,data.pressEventCamera,out var local))return false;
            var r=_rect.rect;point=new Vector2(Mathf.Clamp01((local.x-r.xMin)/r.width),Mathf.Clamp01((local.y-r.yMin)/r.height));return true;
        }
        public void OnPointerDown(PointerEventData data)
        {
            if(!InputEnabled||_pointer.HasValue||data.button!=PointerEventData.InputButton.Left||!Position(data,out var point))return;
            // Notify before creating the stroke so a rejected attempt can be cleared safely.
            StrokeStarted?.Invoke();
            _pointer=data.pointerId;_current=new List<Vector2>{point};_strokes.Add(_current);Draw(point,point);
        }
        public void OnDrag(PointerEventData data)
        {
            if(!InputEnabled||_pointer!=data.pointerId||_current==null||!Position(data,out var point))return;
            var previous=_current[_current.Count-1];if((point-previous).sqrMagnitude<.000002f)return;
            _current.Add(point);Draw(previous,point);
        }
        public void OnPointerUp(PointerEventData data)=>Finish(data.pointerId);
        public void OnEndDrag(PointerEventData data)=>Finish(data.pointerId);
        private void Finish(int pointer){if(_pointer!=pointer)return;_pointer=null;_current=null;StrokeCompleted?.Invoke();}
        private void OnApplicationFocus(bool focused){if(!focused){_pointer=null;_current=null;}}
        private void OnDisable(){_pointer=null;_current=null;}
        private void Draw(Vector2 from,Vector2 to)
        {
            int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(new Vector2(from.x*Width,from.y*Height),new Vector2(to.x*Width,to.y*Height))));
            for(int i=0;i<=steps;i++){var p=Vector2.Lerp(from,to,(float)i/steps);Disk(_pixels,Width,Height,Mathf.RoundToInt(p.x*(Width-1)),Mathf.RoundToInt(p.y*(Height-1)),2,new Color32(239,212,153,255));}_dirty=true;
        }
        private static void Disk(Color32[] pixels,int width,int height,int x,int y,int radius,Color32 color)
        {
            for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++){int px=x+dx,py=y+dy;if(dx*dx+dy*dy<=radius*radius&&px>=0&&px<width&&py>=0&&py<height)pixels[py*width+px]=color;}
        }
        // A real PNG input seam for the later recognizer; this does not perform inference.
        public byte[] ExportBlackOnWhitePng()
        {
            if(_strokes.Count==0)return Array.Empty<byte>();
            var pixels=new Color32[Width*Height];for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(255,255,255,255);
            foreach(var stroke in _strokes)for(int i=0;i<stroke.Count;i++)
            {
                var a=stroke[Mathf.Max(0,i-1)];var b=stroke[i];int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(new Vector2(a.x*Width,a.y*Height),new Vector2(b.x*Width,b.y*Height))));
                for(int j=0;j<=steps;j++){var p=Vector2.Lerp(a,b,(float)j/steps);Disk(pixels,Width,Height,Mathf.RoundToInt(p.x*(Width-1)),Mathf.RoundToInt(p.y*(Height-1)),2,new Color32(0,0,0,255));}
            }
            var texture=new Texture2D(Width,Height,TextureFormat.RGB24,false);try{texture.SetPixels32(pixels);texture.Apply();return texture.EncodeToPNG();}finally{Destroy(texture);}
        }
        private void OnDestroy(){if(_texture!=null)Destroy(_texture);}
    }
}
