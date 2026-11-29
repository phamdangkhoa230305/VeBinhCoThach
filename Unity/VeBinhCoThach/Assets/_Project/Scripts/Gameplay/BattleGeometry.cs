using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    public static class BattleGeometry
    {
        public static LineRenderer Line(Transform parent,string name,Material material,Color color,float width,int order)
        {
            var go=new GameObject(name); go.transform.SetParent(parent,false);
            var line=go.AddComponent<LineRenderer>(); line.sharedMaterial=material;
            line.useWorldSpace=false; line.widthMultiplier=width;
            line.startColor=line.endColor=color; line.numCapVertices=3;
            line.sortingLayerName="Effects"; line.sortingOrder=order;
            return line;
        }
        public static void Circle(LineRenderer line,float radius,int steps=64)
        {
            line.positionCount=steps; line.loop=true;
            for(int i=0;i<steps;i++) { float a=i*Mathf.PI*2/steps; line.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0)); }
        }
    }
}
