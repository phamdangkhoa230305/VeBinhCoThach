using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleCommandHud : MonoBehaviour
    {
        private BattleSession _battle;
        private RectTransform _safe,_root;
        private Text _wave,_health,_speed;
        private BattleHudShape _ring;
        private RectTransform _speedRect,_settingsRect;
        public BattleMapFrame MapFrame {get;private set;}
        public Button SpeedButton {get;private set;}
        public Button SettingsButton {get;private set;}
        public RectTransform Plaque {get;private set;}
        public Text HealthLabel=>_health;
        public Text WaveLabel=>_wave;
        public void Initialize(BattleSession battle,RectTransform safe,Font font)
        {
            _battle=battle;_safe=safe;
            var frameRect=BattleDockUi.Rect(safe,"Battle map surround",new Rect(0,0,1600,900));
            frameRect.anchorMin=Vector2.zero;frameRect.anchorMax=Vector2.one;frameRect.offsetMin=frameRect.offsetMax=Vector2.zero;frameRect.SetAsFirstSibling();
            MapFrame=frameRect.gameObject.AddComponent<BattleMapFrame>();
            MapFrame.Initialize(Camera.main,new Bounds(Vector3.zero,new Vector3(32,16,0)));
            _root=BattleDockUi.Rect(safe,"Floating battle HUD",new Rect(0,0,1600,132));
            _root.anchorMin=_root.anchorMax=_root.pivot=new Vector2(.5f,1);_root.anchoredPosition=Vector2.zero;
            var panel=Plate(_root,"Campaign plaque",new Rect(568,13,464,112));Plaque=(RectTransform)panel.transform;
            var heading=BattleDockUi.Text(panel.transform,"Stage title",new Rect(16,3,432,42),("Ải "+battle.Settings.CampaignLevel+": "+battle.Settings.Level.DisplayName).Normalize(System.Text.NormalizationForm.FormC),font,25,BattleDockUi.Cream,TextAnchor.MiddleCenter);
            heading.fontStyle=FontStyle.Normal;heading.resizeTextForBestFit=false;
            var flag=Icon(panel.transform,"Wave flag",new Rect(138,67,23,23),BattleHudShape.Shape.Flag);
            _wave=BattleDockUi.Text(panel.transform,"Wave count",new Rect(169,62,76,32),"",font,20,BattleDockUi.Cream);
            Icon(panel.transform,"Wave and castle divider",new Rect(257,57,2,43),BattleHudShape.Shape.Divider);
            var disc=Plate(panel.transform,"Castle health badge",new Rect(281,47,62,62));disc.Radius=31;disc.Border=new Color(.35f,.48f,.47f);disc.color=new Color(.09f,.19f,.22f);
            _ring=Icon(disc.transform,"Castle health ring",new Rect(1,1,60,60),BattleHudShape.Shape.Ring);_ring.Stroke=3;_ring.Border=new Color(.22f,.34f,.36f);_ring.color=new Color(.51f,.72f,.67f);
            Icon(disc.transform,"Castle emblem",new Rect(22,9,18,19),BattleHudShape.Shape.Castle);
            _health=BattleDockUi.Text(disc.transform,"Castle health value",new Rect(7,30,48,21),"",font,16,BattleDockUi.Cream,TextAnchor.MiddleCenter);
            SpeedButton=Control(safe,"Battle speed",new Rect(14,14,54,54),battle.ToggleSpeed);_speedRect=(RectTransform)SpeedButton.transform;
            _speed=BattleDockUi.Text(SpeedButton.transform,"Speed label",new Rect(0,0,54,54),"×1",font,21,BattleDockUi.Cream,TextAnchor.MiddleCenter);
            SettingsButton=Control(safe,"Open audio settings",new Rect(14,14,54,54),GameAudio.ShowSettings);_settingsRect=(RectTransform)SettingsButton.transform;
            _settingsRect.anchorMin=_settingsRect.anchorMax=_settingsRect.pivot=new Vector2(1,1);_settingsRect.anchoredPosition=new Vector2(-14,-14);
            Icon(SettingsButton.transform,"Settings gear",new Rect(10,10,34,34),BattleHudShape.Shape.Gear);
            battle.Changed+=Refresh;Refresh();Fit();
        }
        public static BattleHudShape Plate(Transform parent,string name,Rect rect)
        {var shape=BattleDockUi.Rect(parent,name,rect).gameObject.AddComponent<BattleHudShape>();shape.Kind=BattleHudShape.Shape.Plate;shape.color=new Color(.137f,.243f,.278f,.96f);shape.raycastTarget=false;return shape;}
        public static BattleHudShape Icon(Transform parent,string name,Rect rect,BattleHudShape.Shape kind)
        {var shape=BattleDockUi.Rect(parent,name,rect).gameObject.AddComponent<BattleHudShape>();shape.Kind=kind;shape.color=BattleDockUi.Gold;shape.raycastTarget=false;return shape;}
        private static Button Control(Transform parent,string name,Rect rect,UnityEngine.Events.UnityAction action)
        {var plate=Plate(parent,name,rect);plate.raycastTarget=true;var button=plate.gameObject.AddComponent<Button>();button.targetGraphic=plate;button.onClick.AddListener(action);button.gameObject.AddComponent<UiAudioFeedback>();return button;}
        private void Refresh()
        {
            _wave.text=_battle.Waves.WaveNumber+" / "+_battle.Settings.Waves.Length;
            _health.text=_battle.CastleHealth+"/"+_battle.Settings.CastleHealth;
            _ring.color=_battle.CastleHealth<=5?new Color(.87f,.46f,.35f):new Color(.51f,.72f,.67f);
            _ring.SetProgress((float)_battle.CastleHealth/_battle.Settings.CastleHealth);
            _speed.text="×"+_battle.Speed;
            bool over=_battle.Phase==BattlePhase.Victory||_battle.Phase==BattlePhase.Defeat;
            SpeedButton.interactable=!over;SettingsButton.interactable=!over;
        }
        private void Fit()
        {
            if(_safe==null)return;
            float scale=Mathf.Min(_safe.rect.width/1600,_safe.rect.height/900);_root.localScale=Vector3.one*scale;
            // Anchor to the safe-area corners, including on ultrawide phones.
            MapFrame.RefreshGeometry();float band=MapFrame.rectTransform.rect.yMax-MapFrame.MapRect.yMax;
            float buttonScale=Mathf.Min(scale,Mathf.Max(0,band-8)/54);
            float top=Mathf.Clamp((band-54*buttonScale)*.5f,4,14*scale);
            _speedRect.localScale=_settingsRect.localScale=Vector3.one*buttonScale;
            _speedRect.anchoredPosition=new Vector2(14*scale,-top);_settingsRect.anchoredPosition=new Vector2(-14*scale,-top);
        }
        private void LateUpdate()=>Fit();
        private void OnDestroy(){if(_battle!=null)_battle.Changed-=Refresh;}
    }
}
