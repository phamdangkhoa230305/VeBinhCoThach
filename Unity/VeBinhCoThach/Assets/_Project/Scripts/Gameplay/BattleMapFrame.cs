using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>The approved teal surround occupies the camera margins, leaving the map clear.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BattleMapFrame : MaskableGraphic
    {
        private Camera _worldCamera;
        private Canvas _canvas;
        private Bounds _mapBounds;
        private Rect _mapRect;
        private static readonly Color TealTop=new Color(.16f,.27f,.30f);
        private static readonly Color TealBottom=new Color(.10f,.21f,.24f);
        private static readonly Color Gold=new Color(.68f,.63f,.46f);
        public Rect MapRect=>_mapRect;
        public void Initialize(Camera worldCamera,Bounds mapBounds)
        {
            _worldCamera=worldCamera;_mapBounds=mapBounds;_canvas=GetComponentInParent<Canvas>();
            raycastTarget=false;RefreshGeometry();
        }
        public void RefreshGeometry()
        {
            if(_worldCamera==null||_canvas==null)return;
            Camera uiCamera=_canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:_canvas.worldCamera;
            Vector2 a,b;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,_worldCamera.WorldToScreenPoint(_mapBounds.min),uiCamera,out a);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,_worldCamera.WorldToScreenPoint(_mapBounds.max),uiCamera,out b);
            var r=rectTransform.rect;
            var projected=Rect.MinMaxRect(Mathf.Clamp(a.x,r.xMin,r.xMax),Mathf.Clamp(a.y,r.yMin,r.yMax),Mathf.Clamp(b.x,r.xMin,r.xMax),Mathf.Clamp(b.y,r.yMin,r.yMax));
            if(projected==_mapRect)return;_mapRect=projected;SetVerticesDirty();
        }
        private void LateUpdate()=>RefreshGeometry();
        protected override void OnRectTransformDimensionsChange(){base.OnRectTransformDimensionsChange();if(_worldCamera!=null)RefreshGeometry();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect,m=_mapRect;
            if(m.width<=0||m.height<=0)return;
            Surface(vh,Rect.MinMaxRect(r.xMin,m.yMax,r.xMax,r.yMax),r);
            Surface(vh,Rect.MinMaxRect(r.xMin,r.yMin,r.xMax,m.yMin),r);
            Surface(vh,Rect.MinMaxRect(r.xMin,m.yMin,m.xMin,m.yMax),r);
            Surface(vh,Rect.MinMaxRect(m.xMax,m.yMin,r.xMax,m.yMax),r);
            // Continuous bevels only: the rejected corner ornaments are intentionally absent.
            Outline(vh,Inset(r,1),3,new Color(.36f,.43f,.41f));
            Outline(vh,Inset(r,4),1,Gold);
            Outline(vh,Inset(r,7),2,new Color(.09f,.19f,.22f));
            Outside(vh,m,7,new Color(.10f,.22f,.25f));
            Outside(vh,m,4,new Color(.37f,.43f,.40f));
            Outside(vh,m,1.4f,new Color(.73f,.68f,.51f));
        }
        private static Rect Inset(Rect r,float inset)=>new Rect(r.x+inset,r.y+inset,Mathf.Max(0,r.width-2*inset),Mathf.Max(0,r.height-2*inset));
        private static void Surface(VertexHelper vh,Rect rect,Rect canvas)
        {
            if(rect.width<=0||rect.height<=0)return;
            Color low=Color.Lerp(TealBottom,TealTop,Mathf.InverseLerp(canvas.yMin,canvas.yMax,rect.yMin));
            Color high=Color.Lerp(TealBottom,TealTop,Mathf.InverseLerp(canvas.yMin,canvas.yMax,rect.yMax));
            Quad(vh,rect,low,high);
            for(float y=rect.yMin+11;y<rect.yMax;y+=13)
                Quad(vh,new Rect(rect.xMin,y,rect.width,.55f),new Color(.61f,.68f,.57f,.045f),new Color(.61f,.68f,.57f,.045f));
        }
        private static void Outside(VertexHelper vh,Rect hole,float width,Color tint)
        {Outline(vh,new Rect(hole.x-width,hole.y-width,hole.width+2*width,hole.height+2*width),width,tint);}
        private static void Outline(VertexHelper vh,Rect r,float width,Color tint)
        {
            Quad(vh,new Rect(r.x,r.y,r.width,width),tint,tint);Quad(vh,new Rect(r.x,r.yMax-width,r.width,width),tint,tint);
            Quad(vh,new Rect(r.x,r.y+width,width,Mathf.Max(0,r.height-2*width)),tint,tint);Quad(vh,new Rect(r.xMax-width,r.y+width,width,Mathf.Max(0,r.height-2*width)),tint,tint);
        }
        private static void Quad(VertexHelper vh,Rect r,Color low,Color high)
        {
            if(r.width<=0||r.height<=0)return;int i=vh.currentVertCount;
            vh.AddVert(new Vector3(r.xMin,r.yMin),low,Vector2.zero);vh.AddVert(new Vector3(r.xMin,r.yMax),high,Vector2.zero);
            vh.AddVert(new Vector3(r.xMax,r.yMax),high,Vector2.zero);vh.AddVert(new Vector3(r.xMax,r.yMin),low,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
    }
}
