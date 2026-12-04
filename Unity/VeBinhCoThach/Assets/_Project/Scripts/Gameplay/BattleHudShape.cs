using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    // Resolution independent artwork for the floating battle controls.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BattleHudShape : MaskableGraphic
    {
        public enum Shape { Plate, Ring, Castle, Flag, Gear, Divider, Diamond, Stars, EllipseRing, Play, Exit, Close, Music, Volume, ButtonBrackets, Power, Gamepad }
        public Shape Kind;
        [Range(1,3)] public int StarCount=1;
        public Color Border = new Color(.7f,.64f,.45f);
        public float Radius = 9, Stroke = 1.5f;
        public bool Gradient;
        public Color BottomColor=Color.white;
        [Range(0,1)] public float Progress = 1;
        public void SetProgress(float value) { Progress=Mathf.Clamp01(value);SetVerticesDirty(); }
        public void SetStars(int value){value=Mathf.Clamp(value,1,3);if(StarCount==value)return;StarCount=value;SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;
            if(Kind==Shape.Gamepad)
            {
                Path(vh,r,new[]{new Vector2(.12f,.68f),new Vector2(.22f,.78f),new Vector2(.78f,.78f),new Vector2(.88f,.68f),new Vector2(.95f,.25f),new Vector2(.88f,.15f),new Vector2(.78f,.18f),new Vector2(.64f,.38f),new Vector2(.36f,.38f),new Vector2(.22f,.18f),new Vector2(.12f,.15f),new Vector2(.05f,.25f)},true);
                Path(vh,r,new[]{new Vector2(.19f,.56f),new Vector2(.43f,.56f)},false);
                Path(vh,r,new[]{new Vector2(.31f,.44f),new Vector2(.31f,.68f)},false);
                Rounded(vh,new Rect(r.x+r.width*.66f,r.y+r.height*.57f,r.width*.09f,r.height*.09f),r.width*.045f,color);
                Rounded(vh,new Rect(r.x+r.width*.78f,r.y+r.height*.44f,r.width*.09f,r.height*.09f),r.width*.045f,color);
                return;
            }
            if(Kind==Shape.Power)
            {
                Vector2 center=new Vector2(r.center.x,r.y+r.height*.45f);float radius=Mathf.Min(r.width,r.height)*.35f;
                for(int i=0;i<64;i++){float a=(130+i*280f/64)*Mathf.Deg2Rad,b=(130+(i+1)*280f/64)*Mathf.Deg2Rad;Line(vh,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius,Stroke,color);}
                Path(vh,r,new[]{new Vector2(.5f,.93f),new Vector2(.5f,.48f)},false);return;
            }
            if(Kind==Shape.Plate){Rounded(vh,r,Radius,Border);Rounded(vh,new Rect(r.x+Stroke,r.y+Stroke,r.width-2*Stroke,r.height-2*Stroke),Mathf.Max(0,Radius-Stroke),color,Gradient?(Color?)BottomColor:null);return;}
            if(Kind==Shape.Play){Path(vh,r,new[]{new Vector2(.27f,.12f),new Vector2(.86f,.5f),new Vector2(.27f,.88f)},true);return;}
            if(Kind==Shape.Close){Path(vh,r,new[]{new Vector2(.25f,.25f),new Vector2(.75f,.75f)},false);Path(vh,r,new[]{new Vector2(.25f,.75f),new Vector2(.75f,.25f)},false);return;}
            if(Kind==Shape.Exit){Path(vh,r,new[]{new Vector2(.47f,.15f),new Vector2(.15f,.15f),new Vector2(.15f,.85f),new Vector2(.47f,.85f)},false);Path(vh,r,new[]{new Vector2(.45f,.5f),new Vector2(.9f,.5f)},false);Path(vh,r,new[]{new Vector2(.68f,.28f),new Vector2(.9f,.5f),new Vector2(.68f,.72f)},false);return;}
            if(Kind==Shape.Music){Path(vh,r,new[]{new Vector2(.4f,.28f),new Vector2(.4f,.9f),new Vector2(.8f,.72f)},false);Rounded(vh,new Rect(r.x+r.width*.08f,r.y+r.height*.08f,r.width*.36f,r.height*.26f),r.height*.12f,color);return;}
            if(Kind==Shape.Volume){Path(vh,r,new[]{new Vector2(.1f,.33f),new Vector2(.3f,.33f),new Vector2(.57f,.12f),new Vector2(.57f,.88f),new Vector2(.3f,.67f),new Vector2(.1f,.67f)},true);Path(vh,r,new[]{new Vector2(.72f,.3f),new Vector2(.8f,.5f),new Vector2(.72f,.7f)},false);Path(vh,r,new[]{new Vector2(.86f,.16f),new Vector2(.97f,.5f),new Vector2(.86f,.84f)},false);return;}
            if(Kind==Shape.ButtonBrackets){Path(vh,r,new[]{new Vector2(.04f,.15f),new Vector2(.022f,.15f),new Vector2(.022f,.85f),new Vector2(.04f,.85f)},false);Path(vh,r,new[]{new Vector2(.96f,.15f),new Vector2(.978f,.15f),new Vector2(.978f,.85f),new Vector2(.96f,.85f)},false);return;}
            if(Kind==Shape.Ring){Arc(vh,r.center,Mathf.Min(r.width,r.height)*.5f-Stroke*.5f,Stroke,1,Border);Arc(vh,r.center,Mathf.Min(r.width,r.height)*.5f-Stroke*.5f,Stroke,Progress,color);return;}
            if(Kind==Shape.Divider){Line(vh,new Vector2(r.center.x,r.yMin),new Vector2(r.center.x,r.yMax),Stroke,color);return;}
            if(Kind==Shape.Diamond)
            {
                vh.AddVert(new Vector2(r.xMin,r.center.y),new Color(.91f,.79f,.52f,color.a),Vector2.zero);
                vh.AddVert(new Vector2(r.center.x,r.yMax),new Color(1,.94f,.76f,color.a),Vector2.zero);
                vh.AddVert(new Vector2(r.xMax,r.center.y),new Color(.91f,.79f,.52f,color.a),Vector2.zero);
                vh.AddVert(new Vector2(r.center.x,r.yMin),new Color(.77f,.63f,.35f,color.a),Vector2.zero);
                vh.AddTriangle(0,1,2);vh.AddTriangle(0,2,3);return;
            }
            if(Kind==Shape.Stars)
            {
                float diameter=Mathf.Min(r.height,(r.width-(StarCount-1)*5)/StarCount);
                float total=StarCount*diameter+(StarCount-1)*5;
                for(int star=0;star<StarCount;star++)
                {
                    Vector2 center=new Vector2(r.center.x-total*.5f+diameter*.5f+star*(diameter+5),r.center.y);
                    int start=vh.currentVertCount;vh.AddVert(center,color,Vector2.zero);
                    for(int point=0;point<10;point++){float angle=(90+point*36)*Mathf.Deg2Rad;float radius=diameter*.5f*(point%2==0?1:.45f);vh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,color,Vector2.zero);}
                    for(int point=0;point<10;point++)vh.AddTriangle(start,start+1+point,start+1+(point+1)%10);
                }
                return;
            }
            if(Kind==Shape.EllipseRing)
            {
                for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64,b=(i+1)*Mathf.PI*2/64;Line(vh,r.center+new Vector2(Mathf.Cos(a)*r.width*.48f,Mathf.Sin(a)*r.height*.48f),r.center+new Vector2(Mathf.Cos(b)*r.width*.48f,Mathf.Sin(b)*r.height*.48f),Stroke,color);}return;
            }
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
        private static void Rounded(VertexHelper vh,Rect r,float radius,Color tint,Color? bottom=null)
        {
            if(r.width<=0||r.height<=0)return;
            radius=Mathf.Clamp(radius,0,Mathf.Min(r.width,r.height)*.5f);
            int start=vh.currentVertCount;vh.AddVert(r.center,bottom.HasValue?Color.Lerp(bottom.Value,tint,.5f):tint,Vector2.zero);
            for(int corner=0;corner<4;corner++)for(int step=0;step<=8;step++){
                float a=(corner*90+step*90f/8)*Mathf.Deg2Rad;
                Vector2 c=new Vector2(corner==0||corner==3?r.xMax-radius:r.xMin+radius,corner<2?r.yMax-radius:r.yMin+radius);
                Vector2 p=c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;
                vh.AddVert(p,bottom.HasValue?Color.Lerp(bottom.Value,tint,Mathf.InverseLerp(r.yMin,r.yMax,p.y)):tint,Vector2.zero);
            }
            for(int i=0;i<36;i++)vh.AddTriangle(start,start+1+i,start+1+(i+1)%36);
        }
    }
}
