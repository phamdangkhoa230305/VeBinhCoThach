using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>Clean vector examples of the three gesture classes, not simulated recognition.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class GuideGestureGraphic : MaskableGraphic
    {
        public int Symbol;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();var bounds=rectTransform.rect;
            if(Symbol==2)
            {
                for(int i=0;i<64;i++)
                {
                    float a=i*Mathf.PI*2/64,b=(i+1)*Mathf.PI*2/64;
                    Line(mesh,bounds.center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*bounds.width*.37f,
                        bounds.center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*bounds.width*.37f);
                }
                return;
            }
            Vector2[] points=Symbol==0?new[]{new Vector2(.5f,.89f),new Vector2(.10f,.15f),new Vector2(.90f,.15f),new Vector2(.5f,.89f)}:
                new[]{new Vector2(.14f,.20f),new Vector2(.35f,.80f),new Vector2(.58f,.20f),new Vector2(.83f,.80f)};
            for(int i=1;i<points.Length;i++)Line(mesh,new Vector2(bounds.x+points[i-1].x*bounds.width,bounds.y+points[i-1].y*bounds.height),
                new Vector2(bounds.x+points[i].x*bounds.width,bounds.y+points[i].y*bounds.height));
        }
        private void Line(VertexHelper mesh,Vector2 a,Vector2 b)
        {
            Vector2 normal=new Vector2(-(b-a).y,(b-a).x).normalized*2.5f;
            int start=mesh.currentVertCount;mesh.AddVert(a+normal,color,Vector2.zero);mesh.AddVert(b+normal,color,Vector2.zero);
            mesh.AddVert(b-normal,color,Vector2.zero);mesh.AddVert(a-normal,color,Vector2.zero);
            mesh.AddTriangle(start,start+1,start+2);mesh.AddTriangle(start,start+2,start+3);
        }
    }
}
