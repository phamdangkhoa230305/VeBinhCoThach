using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    internal static class BattleDockUi
    {
        internal static readonly Color Cream=new(.94f,.91f,.83f),Gold=new(.87f,.76f,.53f),Muted=new(.71f,.79f,.77f);
        internal static RectTransform Rect(Transform parent,string name,Rect bounds)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(bounds.x,-bounds.y);rect.sizeDelta=bounds.size;return rect;
        }
        internal static Image Image(Transform parent,string name,Rect bounds,Sprite sprite,Color? color=null)
        {
            var image=Rect(parent,name,bounds).gameObject.AddComponent<Image>();image.sprite=sprite;image.color=color??Color.white;image.raycastTarget=false;return image;
        }
        internal static Text Text(Transform parent,string name,Rect bounds,string value,Font font,int size,Color color,TextAnchor alignment=TextAnchor.MiddleLeft)
        {
            var text=Rect(parent,name,bounds).gameObject.AddComponent<Text>();text.font=font;text.fontSize=size;text.color=color;text.alignment=alignment;text.text=value;
            text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Truncate;text.raycastTarget=false;return text;
        }
        internal static Button Button(Transform parent,string name,Rect bounds,Sprite sprite,UnityAction click)
        {
            var image=Image(parent,name,bounds,sprite,sprite==null?Color.clear:Color.white);image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
            var colors=button.colors;colors.highlightedColor=new Color(1,.96f,.85f);colors.pressedColor=new Color(.84f,.8f,.68f);colors.disabledColor=new Color(.6f,.67f,.66f,.65f);button.colors=colors;
            button.onClick.AddListener(click);button.gameObject.AddComponent<UiAudioFeedback>();return button;
        }
        internal static void Place(RectTransform rect,Transform parent,Rect bounds)
        {
            rect.SetParent(parent,false);rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(bounds.x,-bounds.y);rect.sizeDelta=bounds.size;
        }
    }
}
