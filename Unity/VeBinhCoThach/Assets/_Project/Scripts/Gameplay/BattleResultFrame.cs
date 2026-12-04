using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    internal sealed class BattleResultFrame
    {
        internal static readonly Color Gold=new(.79f,.68f,.44f),Cream=new(.96f,.88f,.73f);
        private readonly BattleSession _battle;
        private readonly Font _bodyFont;
        private readonly GameObject _overlay;
        private readonly RectTransform _safe,_shadow;
        private readonly RawImage _background;
        private readonly float _height;
        private Texture2D _blurredMap;
        public RectTransform Card {get;}
        public bool IsOpen=>_overlay!=null&&_overlay.activeSelf;

        public BattleResultFrame(BattleSession battle,Transform parent,Font bodyFont,Font headingFont,bool victory,float height)
        {
            _battle=battle;_bodyFont=bodyFont;_height=height;
            string prefix=victory?"Victory":"Defeat";
            var overlay=BattleDockUi.Rect(parent,prefix+" overlay",new Rect());
            overlay.anchorMin=Vector2.zero;overlay.anchorMax=Vector2.one;overlay.offsetMin=overlay.offsetMax=Vector2.zero;
            _overlay=overlay.gameObject;
            _overlay.AddComponent<Image>().color=new Color(.025f,.06f,.07f,.78f);
            var background=BattleDockUi.Rect(overlay,"Blurred map",new Rect());
            background.anchorMin=Vector2.zero;background.anchorMax=Vector2.one;background.offsetMin=background.offsetMax=Vector2.zero;
            _background=background.gameObject.AddComponent<RawImage>();_background.color=new Color(.24f,.31f,.30f);_background.raycastTarget=false;
            _safe=BattleDockUi.Rect(overlay,prefix+" safe area",new Rect());
            _safe.anchorMin=Vector2.zero;_safe.anchorMax=Vector2.one;_safe.offsetMin=_safe.offsetMax=Vector2.zero;
            _safe.gameObject.AddComponent<BattleSafeArea>();
            var shadow=BattleCommandHud.Plate(_safe,prefix+" card shadow",new Rect(0,8,580,height));
            _shadow=shadow.rectTransform;Center(_shadow);_shadow.anchoredPosition=new Vector2(0,-8);
            shadow.Radius=2;shadow.Stroke=0;shadow.color=new Color(.01f,.025f,.035f,.55f);
            var card=BattleCommandHud.Plate(_safe,prefix+" card",new Rect(0,0,580,height));
            Card=card.rectTransform;Center(Card);
            RoyalDialogFrame.Decorate(card,prefix,victory?"CHIẾN THẮNG":"THẤT BẠI",headingFont,
                victory?44:52,!victory,victory?90:108);
            Fit();_overlay.SetActive(false);
        }

        private static void Center(RectTransform rect)
        {rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=Vector2.zero;}

        public Button ActionButton(string name,string label,Rect bounds,bool primary,UnityEngine.Events.UnityAction action,int fontSize=28)
        {
            var group=BattleDockUi.Rect(Card,name,bounds);
            var shadow=BattleCommandHud.Plate(group,"Button shadow",new Rect(0,4,bounds.width,bounds.height));
            shadow.Radius=8;shadow.Stroke=0;shadow.color=primary?new Color(.44f,.36f,.23f):new Color(.06f,.14f,.17f);
            var plate=BattleCommandHud.Plate(group,"Button artwork",new Rect(0,0,bounds.width,bounds.height));plate.Radius=8;plate.Gradient=true;plate.Stroke=1.2f;plate.raycastTarget=true;
            plate.Border=primary?new Color(.93f,.83f,.59f):new Color(.57f,.51f,.36f);
            plate.color=primary?new Color(.91f,.83f,.60f):new Color(.16f,.275f,.306f);
            plate.BottomColor=primary?new Color(.75f,.63f,.41f):new Color(.11f,.21f,.25f);
            var button=group.gameObject.AddComponent<Button>();button.targetGraphic=plate;button.onClick.AddListener(action);
            button.gameObject.AddComponent<UiAudioFeedback>();
            BattleDockUi.Text(group,"Label",new Rect(0,0,bounds.width,bounds.height),label,_bodyFont,fontSize,primary?new Color(.12f,.22f,.24f):Cream,TextAnchor.MiddleCenter);
            return button;
        }

        public void SetVisible(bool visible)
        {
            if(visible==IsOpen)return;
            if(visible){CreateBlurredBackground();_overlay.transform.SetAsLastSibling();_overlay.SetActive(true);Fit();}
            else _overlay.SetActive(false);
        }

        private void CreateBlurredBackground()
        {
            var sprite=_battle.Settings.Level.Background;
            if(sprite==null||SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            if(_blurredMap!=null)Object.Destroy(_blurredMap);
            var target=RenderTexture.GetTemporary(320,180,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
            try
            {
                var region=sprite.textureRect;var texture=sprite.texture;
                Graphics.Blit(texture,target,new Vector2(region.width/texture.width,region.height/texture.height),new Vector2(region.x/texture.width,region.y/texture.height));
                RenderTexture.active=target;_blurredMap=new Texture2D(320,180,TextureFormat.RGB24,false);
                _blurredMap.ReadPixels(new Rect(0,0,320,180),0,0);
                var pixels=BlurPass(_blurredMap.GetPixels32(),320,180,true);pixels=BlurPass(pixels,320,180,false);
                _blurredMap.SetPixels32(pixels);_blurredMap.Apply(false,true);_blurredMap.filterMode=FilterMode.Bilinear;_background.texture=_blurredMap;
            }
            finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);}
        }

        private static Color32[] BlurPass(Color32[] pixels,int width,int height,bool horizontal)
        {
            var result=new Color32[pixels.Length];
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                int red=0,green=0,blue=0;
                for(int offset=-2;offset<=2;offset++)
                {
                    int sourceX=horizontal?Mathf.Clamp(x+offset,0,width-1):x;
                    int sourceY=horizontal?y:Mathf.Clamp(y+offset,0,height-1);
                    var pixel=pixels[sourceY*width+sourceX];red+=pixel.r;green+=pixel.g;blue+=pixel.b;
                }
                result[y*width+x]=new Color32((byte)(red/5),(byte)(green/5),(byte)(blue/5),255);
            }
            return result;
        }

        public void Fit()
        {
            float scale=Mathf.Min(1,Mathf.Min(Mathf.Max(1,_safe.rect.width-64)/620,Mathf.Max(1,_safe.rect.height-90)/(_height+64)));
            Card.localScale=Vector3.one*scale;_shadow.localScale=Card.localScale;
        }
        public void Dispose(){if(_blurredMap!=null)Object.Destroy(_blurredMap);}
    }
}
