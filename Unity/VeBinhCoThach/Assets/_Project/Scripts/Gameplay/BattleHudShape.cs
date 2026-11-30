using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    // Resolution independent artwork for the floating battle controls.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BattleHudShape : MaskableGraphic
    {
        public enum Shape { Plate, Ring, Castle, Flag, Gear, Divider }
        public Shape Kind;
        public Color Border = new Color(.7f,.64f,.45f);
        public float Radius = 9, Stroke = 1.5f;
        [Range(0,1)] public float Progress = 1;
        public void SetProgress(float value) { Progress=Mathf.Clamp01(value);SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;
            if(Kind==Shape.Plate){Rounded(vh,r,Radius,Border);Rounded(vh,new Rect(r.x+Stroke,r.y+Stroke,r.width-2*Stroke,r.height-2*Stroke),Mathf.Max(0,Radius-Stroke),color);return;}
            if(Kind==Shape.Ring){Arc(vh,r.center,Mathf.Min(r.width,r.height)*.5f-Stroke*.5f,Stroke,1,Border);Arc(vh,r.center,Mathf.Min(r.width,r.height)*.5f-Stroke*.5f,Stroke,Progress,color);return;}
            if(Kind==Shape.Divider){Line(vh,new Vector2(r.center.x,r.yMin),new Vector2(r.center.x,r.yMax),Stroke,color);return;}
            if(Kind==Shape.Gear){
                Vector2 center=r.center;float radius=Mathf.Min(r.width,r.height)*.36f;
                for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48,b=(i+1)*Mathf.PI*2/48;float ra=radius*(i%6<3?1:.79f),rb=radius*((i+1)%6<3?1:.79f);Line(vh,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*ra,center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*rb,Stroke,color);}
                Arc(vh,center,radius*.35f,Stroke,1,color);return;
            }
            if(Kind==Shape.Flag){
                Path(vh,r,new[]{new Vector2(.18f,.08f),new Vector2(.18f,.92f)},false);
                Path(vh,r,new[]{new Vector2(.18f,.84f),new Vector2(.47f,.92f),new Vector2(.76f,.78f),new Vector2(.89f,.85f),new Vector2(.89f,.36f),new Vector2(.7f,.31f),new Vector2(.44f,.44f),new Vector2(.18f,.38f)},true);return;
            }
            Path(vh,r,new[]{new Vector2(.13f,.14f),new Vector2(.13f,.74f),new Vector2(.25f,.74f),new Vector2(.25f,.62f),new Vector2(.4f,.62f),new Vector2(.4f,.86f),new Vector2(.6f,.86f),new Vector2(.6f,.62f),new Vector2(.75f,.62f),new Vector2(.75f,.74f),new Vector2(.87f,.74f),new Vector2(.87f,.14f)},true);
            Path(vh,r,new[]{new Vector2(.39f,.14f),new Vector2(.39f,.38f),new Vector2(.5f,.46f),new Vector2(.61f,.38f),new Vector2(.61f,.14f)},false);
        }
        private void Path(VertexHelper vh,Rect r,Vector2[] points,bool loop)
        {for(int i=0;i<points.Length-(loop?0:1);i++){Vector2 a=points[i],b=points[(i+1)%points.Length];Line(vh,new Vector2(r.x+a.x*r.width,r.y+a.y*r.height),new Vector2(r.x+b.x*r.width,r.y+b.y*r.height),Stroke,color);}}
        private static void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color tint)
        {Vector2 n=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;int i=vh.currentVertCount;vh.AddVert(a+n,tint,Vector2.zero);vh.AddVert(b+n,tint,Vector2.zero);vh.AddVert(b-n,tint,Vector2.zero);vh.AddVert(a-n,tint,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);}
        private static void Arc(VertexHelper vh,Vector2 center,float radius,float width,float progress,Color tint)
        {int count=Mathf.CeilToInt(96*progress);for(int i=0;i<count;i++){float a=(90-i*360f/96)*Mathf.Deg2Rad,b=(90-Mathf.Min(i+1,96*progress)*360f/96)*Mathf.Deg2Rad;Line(vh,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius,width,tint);}}
        private static void Rounded(VertexHelper vh,Rect r,float radius,Color tint)
        {
            int start=vh.currentVertCount;vh.AddVert(r.center,tint,Vector2.zero);
            for(int corner=0;corner<4;corner++)for(int step=0;step<=8;step++){
                float a=(corner*90+step*90f/8)*Mathf.Deg2Rad;
                Vector2 c=new Vector2(corner==0||corner==3?r.xMax-radius:r.xMin+radius,corner<2?r.yMax-radius:r.yMin+radius);
                vh.AddVert(c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,tint,Vector2.zero);
            }
            for(int i=0;i<36;i++)vh.AddTriangle(start,start+1+i,start+1+(i+1)%36);
        }
    }
}
