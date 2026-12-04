using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    internal static class RoyalDialogFrame
    {
        internal static readonly Color Gold = new(.79f,.68f,.44f);
        internal static readonly Color Cream = new(.96f,.88f,.73f);

        internal static void Decorate(BattleHudShape card,string prefix,string title,Font headingFont,
            int titleSize=44,bool danger=false,float ribbonHeight=90)
        {
            var root=card.rectTransform;
            float width=root.rect.width,height=root.rect.height;
            card.Radius=2;card.Stroke=1.5f;card.Border=Gold;card.Gradient=true;
            card.color=new Color(.176f,.29f,.318f);card.BottomColor=new Color(.105f,.204f,.243f);
            var inset=BattleCommandHud.Plate(root,prefix+" inner frame",new Rect(9,9,width-18,height-18));
            inset.Radius=1;inset.Stroke=1;inset.Border=new Color(.78f,.68f,.44f,.42f);
            inset.Gradient=true;inset.color=card.color;inset.BottomColor=card.BottomColor;
            for(int corner=0;corner<4;corner++)
            {
                bool right=corner%2==1,bottom=corner>=2;
                var horizontal=BattleCommandHud.Plate(root,"Frame corner horizontal "+corner,
                    new Rect(right?width-19:-5,bottom?height+4:-5,24,2));
                horizontal.Radius=0;horizontal.Stroke=0;horizontal.color=Gold;
                var vertical=BattleCommandHud.Plate(root,"Frame corner vertical "+corner,
                    new Rect(right?width+4:-5,bottom?height-18:-5,2,24));
                vertical.Radius=0;vertical.Stroke=0;vertical.color=Gold;
            }
            var outer=BattleCommandHud.Plate(root,"Castle medallion outer",new Rect(width*.5f-57,-47,114,114));
            outer.Radius=57;outer.Stroke=1.5f;outer.Border=Gold;outer.color=new Color(.11f,.22f,.26f);
            var medallion=BattleCommandHud.Plate(outer.transform,"Castle medallion",new Rect(8,8,98,98));
            medallion.Radius=49;medallion.Stroke=2;medallion.Border=Gold;medallion.Gradient=true;
            medallion.color=new Color(.23f,.36f,.39f);medallion.BottomColor=new Color(.09f,.19f,.23f);
            var castle=BattleCommandHud.Icon(medallion.transform,prefix+" castle emblem",
                new Rect(33,31,32,34),BattleHudShape.Shape.Castle);
            castle.color=Cream;castle.Stroke=1.8f;
            var ribbon=BattleCommandHud.Plate(root,prefix+" ribbon",new Rect(-20,86,width+40,ribbonHeight));
            ribbon.Radius=0;ribbon.Stroke=1;ribbon.Gradient=true;
            ribbon.Border=danger?new Color(.75f,.57f,.40f):new Color(.94f,.85f,.64f);
            ribbon.color=danger?new Color(.57f,.345f,.294f):new Color(.87f,.78f,.56f);
            ribbon.BottomColor=danger?new Color(.46f,.25f,.24f):new Color(.72f,.61f,.40f);
            BattleDockUi.Text(ribbon.transform,prefix+" title",new Rect(15,5,width+10,ribbonHeight-10),
                title,headingFont,titleSize,danger?Cream:new Color(.12f,.23f,.25f),TextAnchor.MiddleCenter);
        }
    }
}
