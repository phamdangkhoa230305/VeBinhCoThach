using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Audio
{
    public sealed class AudioSettingsPanel:MonoBehaviour
    {
        private GameAudio _audio;private GameObject _content;private RectTransform _safe,_card;private Vector2 _fit;
        private Slider _master,_music,_effects;private Toggle _musicToggle,_effectsToggle,_muteToggle;
        private Text _masterValue,_musicValue,_effectsValue,_status;private Button _close;
        private BattleSession _battle;private bool _pausedByPanel,_open;private GameObject _previousFocus;
        private RectTransform _controls;private BattleHudShape _bevel;private GameObject _exitConfirmation;
        private Button _resume,_retry,_leave;
        private RectTransform _confirmationCard;
        private Button _cancelExit,_confirmAction;
        private Text _confirmationTitle;
        private bool _retryRequested;
        private readonly System.Collections.Generic.List<OptionView> _options=new();
        private sealed class OptionView
        {
            public Toggle Toggle;public BattleHudShape Track,Thumb;
            public void Refresh()
            {
                bool on=Toggle.isOn;
                Track.color=on?new Color(.40f,.58f,.53f):new Color(.055f,.12f,.15f);
                Track.Border=on?new Color(.74f,.85f,.71f):new Color(.40f,.52f,.53f);Track.SetVerticesDirty();
                Thumb.color=on?new Color(1,.91f,.69f):new Color(.65f,.73f,.74f);
                Thumb.rectTransform.anchoredPosition=new Vector2(on?32:4,-4);
            }
        }
        private static readonly Color Gold=new Color(.91f,.81f,.58f),Cream=new Color(.98f,.96f,.90f),Muted=new Color(.76f,.83f,.81f);
        public bool IsOpen=>_open;
        public void Configure(GameAudio audio){_audio=audio;Build();_content.SetActive(false);}
        private RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
        {var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(parent,false);t.anchorMin=t.anchorMax=t.pivot=new Vector2(0,1);t.anchoredPosition=new Vector2(x,-y);t.sizeDelta=new Vector2(w,h);return t;}
        private Image Box(Transform parent,string name,float x,float y,float w,float h,Color color,bool border=false)
        {var t=Rect(parent,name,x,y,w,h);var im=t.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;if(border){var o=t.gameObject.AddComponent<Outline>();o.effectColor=new Color(.6f,.55f,.37f,.7f);o.effectDistance=new Vector2(1,-1);}return im;}
        private Text Label(Transform parent,string name,string text,float x,float y,float w,float h,int size,Color color,TextAnchor align=TextAnchor.UpperLeft)
        {var t=Rect(parent,name,x,y,w,h);var view=t.gameObject.AddComponent<Text>();view.font=_audio.Catalog.InterfaceFont;view.text=text;view.fontSize=size;view.color=color;view.alignment=align;view.raycastTarget=false;return view;}
        private Toggle Option(string name,string label,float x,float y,Action<bool> changed)
        {
            var row=BattleCommandHud.Plate(_controls,name,new Rect(x,y,336,56));row.Radius=10;row.Stroke=0;row.color=new Color(.10f,.21f,.25f);row.raycastTarget=true;
            var toggle=row.gameObject.AddComponent<Toggle>();toggle.targetGraphic=row;toggle.toggleTransition=Toggle.ToggleTransition.None;
            Label(row.transform,"Label",label,14,4,232,48,19,Cream,TextAnchor.MiddleLeft);
            var track=BattleCommandHud.Plate(row.transform,"Switch track",new Rect(264,14,56,28));track.Radius=14;track.Stroke=1;
            var thumb=BattleCommandHud.Plate(track.transform,"Switch thumb",new Rect(4,4,20,20));thumb.Radius=10;thumb.Stroke=0;
            var view=new OptionView{Toggle=toggle,Track=track,Thumb=thumb};_options.Add(view);
            toggle.onValueChanged.AddListener(v=>{changed(v);view.Refresh();GameAudio.Play(SoundCue.UiClick);});return toggle;
        }
        private void Build()
        {
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingLayerName="Effects";canvas.sortingOrder=30000;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;gameObject.AddComponent<GraphicRaycaster>();
            var root=(RectTransform)transform;root.anchorMin=Vector2.zero;root.anchorMax=Vector2.one;root.offsetMin=root.offsetMax=Vector2.zero;
            var content=Box(transform,"Settings modal",0,0,1600,900,new Color(.01f,.04f,.055f,.95f));content.raycastTarget=true;content.rectTransform.anchorMin=Vector2.zero;content.rectTransform.anchorMax=Vector2.one;content.rectTransform.offsetMin=content.rectTransform.offsetMax=Vector2.zero;_content=content.gameObject;
            _safe=Rect(content.transform,"Safe area",0,0,1600,900);_safe.anchorMin=Vector2.zero;_safe.anchorMax=Vector2.one;_safe.offsetMin=_safe.offsetMax=Vector2.zero;_safe.gameObject.AddComponent<BattleSafeArea>();
            var plate=BattleCommandHud.Plate(_safe,"Settings card",new Rect(0,0,760,640));_card=(RectTransform)plate.transform;
            plate.Radius=18;plate.Border=new Color(.81f,.71f,.48f);plate.Gradient=true;plate.color=new Color(.19f,.31f,.35f);plate.BottomColor=new Color(.13f,.23f,.27f);plate.raycastTarget=true;
            _card.anchorMin=_card.anchorMax=_card.pivot=new Vector2(.5f,.5f);_card.anchoredPosition=Vector2.zero;
            _bevel=BattleCommandHud.Plate(_card,"Inner gold bevel",new Rect(6,6,748,702));_bevel.Radius=13;_bevel.Stroke=1;_bevel.Border=new Color(.67f,.62f,.43f,.36f);_bevel.Gradient=true;_bevel.color=new Color(.19f,.31f,.35f);_bevel.BottomColor=new Color(.13f,.23f,.27f);
            // The icon and title share one centred group; the close button occupies its own column.
            var heading=Label(_card,"Settings title","Cài đặt",0,23,200,43,30,Cream,TextAnchor.MiddleLeft);
            float titleWidth=heading.preferredWidth;float titleX=(760-31-11-titleWidth)*.5f;
            BattleCommandHud.Icon(_card,"Title gear",new Rect(titleX,29,31,31),BattleHudShape.Shape.Gear);
            ((RectTransform)heading.transform).anchoredPosition=new Vector2(titleX+42,-23);((RectTransform)heading.transform).sizeDelta=new Vector2(titleWidth+1,43);
            _close=BattleButton(_card,"Close audio settings","",696,20,44,44,()=>Close());
            BattleCommandHud.Icon(_close.transform,"Close icon",new Rect(7,7,30,30),BattleHudShape.Shape.Close);
            _resume=BattleButton(_card,"Resume battle","Chơi tiếp",34,82,692,60,()=>Close(),true);
            // One set of audio controls serves every screen; only battle actions change with context.
            _controls=Rect(_card,"Shared audio controls",0,88,760,532);
            Label(_controls,"Volume heading","ÂM LƯỢNG",34,0,692,30,22,Gold,TextAnchor.MiddleCenter).fontStyle=FontStyle.Normal;
            _master=VolumeRow("Master volume","Âm lượng tổng",44,v=>Change(s=>s.master=v),out _masterValue);
            _music=VolumeRow("Music volume","Nhạc nền",136,v=>Change(s=>s.music=v),out _musicValue);
            _effects=VolumeRow("Effects volume","Hiệu ứng",228,v=>Change(s=>s.effects=v),out _effectsValue);
            Label(_controls,"Options heading","TÙY CHỌN",34,324,692,30,22,Gold,TextAnchor.MiddleCenter).fontStyle=FontStyle.Normal;
            _musicToggle=Option("Enable music","Nhạc nền",34,368,v=>Change(s=>s.musicEnabled=v));
            _effectsToggle=Option("Enable effects","Hiệu ứng âm thanh",390,368,v=>Change(s=>s.effectsEnabled=v));
            _muteToggle=Option("Mute all","Tắt toàn bộ âm thanh",34,438,v=>Change(s=>s.muted=v));
            BattleButton(_controls,"Reset audio defaults","Mặc định",390,438,336,56,()=>_audio.RestoreDefaults());
            _status=Label(_controls,"Settings status","",34,506,692,26,16,Muted,TextAnchor.MiddleCenter);
            _retry=BattleButton(_card,"Retry battle","Chơi lại",34,724,336,60,()=>ShowExitConfirmation(true,true));
            _leave=BattleButton(_card,"Leave battle","Thoát trận",390,724,336,60,()=>ShowExitConfirmation(true));
            BuildExitConfirmation();
        }
        private void BuildExitConfirmation()
        {
            var overlay=Box(_safe,"Confirm leaving battle",0,0,1600,900,Color.clear);
            overlay.raycastTarget=true;
            overlay.rectTransform.anchorMin=Vector2.zero;
            overlay.rectTransform.anchorMax=Vector2.one;
            overlay.rectTransform.offsetMin=overlay.rectTransform.offsetMax=Vector2.zero;
            _exitConfirmation=overlay.gameObject;

            var frame=BattleCommandHud.Plate(overlay.transform,"Exit confirmation card",new Rect(0,0,600,292));
            _confirmationCard=frame.rectTransform;
            _confirmationCard.anchorMin=_confirmationCard.anchorMax=_confirmationCard.pivot=new Vector2(.5f,.5f);
            _confirmationCard.anchoredPosition=Vector2.zero;
            RoyalDialogFrame.Decorate(frame,"Battle exit","Thoát trận?",
                _audio.Catalog.HeadingFont!=null?_audio.Catalog.HeadingFont:_audio.Catalog.InterfaceFont,40);
            _confirmationTitle=frame.transform.Find("Battle exit ribbon/Battle exit title").GetComponent<Text>();

            _cancelExit=BattleButton(frame.transform,"Stay in battle","Hủy",34,204,257,60,()=>ShowExitConfirmation(false),true);
            _confirmAction=BattleButton(frame.transform,"Confirm leave battle","Xác nhận",309,204,257,60,ConfirmBattleAction);
            _exitConfirmation.SetActive(false);
        }
        private void ShowExitConfirmation(bool visible,bool retry=false)
        {
            if(visible)
            {
                _retryRequested=retry;
                _confirmationTitle.text=retry?"Chơi lại?":"Thoát trận?";
                _cancelExit.name=retry?"Cancel retry battle":"Stay in battle";
                _confirmAction.name=retry?"Confirm retry battle":"Confirm leave battle";
            }
            _card.gameObject.SetActive(!visible);
            _exitConfirmation.SetActive(visible);
            if(visible)_cancelExit.Select();else if(_retryRequested)_retry.Select();else _leave.Select();
        }
        private Slider VolumeRow(string name,string title,float y,Action<float> changed,out Text value)
        {
            var row=BattleCommandHud.Plate(_controls,name+" row",new Rect(34,y,692,78));row.Radius=10;row.Stroke=0;row.Gradient=true;row.color=new Color(.12f,.24f,.28f);row.BottomColor=new Color(.09f,.19f,.23f);
            BattleCommandHud.Icon(row.transform,name+" icon",new Rect(16,11,26,26),name=="Music volume"?BattleHudShape.Shape.Music:BattleHudShape.Shape.Volume).color=new Color(.91f,.82f,.61f);
            Label(row.transform,name+" label",title,58,8,328,32,22,Cream,TextAnchor.MiddleLeft);
            var percentage=BattleCommandHud.Plate(row.transform,name+" percentage",new Rect(602,8,74,32));percentage.Radius=8;percentage.Stroke=0;percentage.color=new Color(.055f,.14f,.17f);
            value=Label(percentage.transform,name+" value","",0,0,74,32,20,new Color(1,.9f,.68f),TextAnchor.MiddleCenter);
            var r=Rect(row.transform,name,16,38,660,38);var slider=r.gameObject.AddComponent<Slider>();slider.minValue=0;slider.maxValue=1;
            var hit=r.gameObject.AddComponent<Image>();hit.color=Color.clear;
            var track=BattleCommandHud.Plate(r,"Track",new Rect(16,14,628,10));track.Radius=5;track.Stroke=1;track.Border=new Color(.40f,.54f,.54f,.40f);track.color=new Color(.035f,.095f,.12f);
            var fill=BattleCommandHud.Plate(track.transform,"Fill",new Rect(0,0,628,10));fill.Radius=5;fill.Stroke=0;fill.Gradient=true;fill.color=new Color(.88f,.80f,.58f);fill.BottomColor=new Color(.62f,.57f,.37f);fill.rectTransform.anchorMin=Vector2.zero;fill.rectTransform.anchorMax=Vector2.one;fill.rectTransform.offsetMin=fill.rectTransform.offsetMax=Vector2.zero;
            var area=Rect(r,"Handle area",16,3,628,32);var handle=BattleCommandHud.Plate(area,"Handle",new Rect(0,0,32,32));handle.Radius=16;handle.color=new Color(.10f,.22f,.25f);handle.Border=new Color(.88f,.79f,.56f);handle.Stroke=1.5f;
            var cap=BattleCommandHud.Plate(handle.transform,"Gold cap",new Rect(5,5,22,22));cap.Radius=11;cap.Stroke=1;cap.Border=new Color(.99f,.92f,.73f);cap.Gradient=true;cap.color=new Color(.96f,.88f,.68f);cap.BottomColor=new Color(.72f,.60f,.36f);
            handle.rectTransform.pivot=new Vector2(.5f,.5f);handle.rectTransform.sizeDelta=new Vector2(32,0);
            slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.direction=Slider.Direction.LeftToRight;slider.onValueChanged.AddListener(v=>changed(v));return slider;
        }
        private Button BattleButton(Transform parent,string name,string text,float x,float y,float w,float h,Action action,bool primary=false)
        {
            if(primary){var shadow=BattleCommandHud.Plate(parent,name+" shadow",new Rect(x,y+5,w,h));shadow.Radius=10;shadow.Border=new Color(.07f,.15f,.18f);shadow.color=new Color(.18f,.23f,.23f);}
            var plate=BattleCommandHud.Plate(parent,name,new Rect(x,y,w,h));plate.raycastTarget=true;plate.Radius=primary?10:8;plate.Gradient=true;
            plate.color=primary?new Color(.94f,.87f,.69f):new Color(.19f,.31f,.35f);plate.BottomColor=primary?new Color(.77f,.66f,.42f):new Color(.13f,.23f,.27f);plate.Border=primary?new Color(.98f,.89f,.69f):new Color(.55f,.59f,.49f,.85f);
            var button=plate.gameObject.AddComponent<Button>();button.targetGraphic=plate;button.onClick.AddListener(()=>action());
            var label=Label(plate.transform,"Label",text,6,2,w-12,h-4,primary?24:22,primary?new Color(.12f,.23f,.27f):Cream,TextAnchor.MiddleCenter);label.fontStyle=FontStyle.Normal;
            if(primary){var brackets=BattleCommandHud.Icon(plate.transform,"Inset brackets",new Rect(4,3,w-8,h-6),BattleHudShape.Shape.ButtonBrackets);brackets.color=new Color(.5f,.42f,.26f,.48f);brackets.Stroke=1;}
            plate.gameObject.AddComponent<UiAudioFeedback>();return button;
        }
        private void LeaveBattle(){var battle=_battle;Close(false);if(battle!=null)battle.BackToMap();}
        private void RetryBattle(){var battle=_battle;Close(false);if(battle!=null)battle.Retry();}
        private void ConfirmBattleAction()
        {
            if(!_open||!_exitConfirmation.activeSelf||_battle==null)return;
            if(_retryRequested)RetryBattle();else LeaveBattle();
        }
        private void Change(Action<AudioSettingsData> change){var s=_audio.Settings;change(s);_audio.ApplySettings(s);}
        public void Open()
        {
            if(_open)return;_open=true;_battle=UnityEngine.Object.FindFirstObjectByType<BattleSession>();
            if(_battle!=null&&_battle.IsSkillPresentation)_battle=null;
            _pausedByPanel=_battle!=null&&!_battle.Paused&&(_battle.Phase==BattlePhase.Preparation||_battle.Phase==BattlePhase.Fighting);
            bool inBattle=_battle!=null;float height=inBattle?808:640;
            _card.name=inBattle?"Battle settings card":"Settings card";_card.sizeDelta=new Vector2(760,height);_card.GetComponent<BattleHudShape>().SetVerticesDirty();
            _bevel.rectTransform.sizeDelta=new Vector2(748,height-12);_bevel.SetVerticesDirty();_controls.anchoredPosition=new Vector2(0,inBattle?-164:-88);
            _resume.gameObject.SetActive(inBattle);_card.Find("Resume battle shadow").gameObject.SetActive(inBattle);
            _retry.gameObject.SetActive(inBattle);_leave.gameObject.SetActive(inBattle);_resume.name=inBattle?"Confirm audio settings":"Resume battle";
            _fit=Vector2.zero;_retryRequested=false;ShowExitConfirmation(false);
            _content.GetComponent<Image>().color=new Color(.01f,.04f,.055f,_battle==null?.95f:.69f);
            if(_pausedByPanel)_battle.TogglePause();_previousFocus=EventSystem.current==null?null:EventSystem.current.currentSelectedGameObject;_content.SetActive(true);_audio.Changed+=Refresh;Refresh();if(_battle!=null)_resume.Select();else _close.Select();
        }
        public void Close(bool resumeBattle=true)
        {
            if(!_open)return;_audio.SaveNow();_audio.Changed-=Refresh;_open=false;_content.SetActive(false);
            if(resumeBattle&&_pausedByPanel&&_battle!=null&&_battle.Paused&&(_battle.Phase==BattlePhase.Preparation||_battle.Phase==BattlePhase.Fighting))_battle.TogglePause();_pausedByPanel=false;_battle=null;
            if(EventSystem.current!=null&&_previousFocus!=null)EventSystem.current.SetSelectedGameObject(_previousFocus);_previousFocus=null;
        }
        private void Refresh()
        {
            var s=_audio.Settings;_master.SetValueWithoutNotify(s.master);_music.SetValueWithoutNotify(s.music);_effects.SetValueWithoutNotify(s.effects);
            _masterValue.text=Mathf.RoundToInt(s.master*100)+"%";_musicValue.text=Mathf.RoundToInt(s.music*100)+"%";_effectsValue.text=Mathf.RoundToInt(s.effects*100)+"%";
            _musicToggle.SetIsOnWithoutNotify(s.musicEnabled);_effectsToggle.SetIsOnWithoutNotify(s.effectsEnabled);_muteToggle.SetIsOnWithoutNotify(s.muted);
            foreach(var option in _options)option.Refresh();
            _status.text=_audio.PersistenceError??string.Empty;
            _status.gameObject.SetActive(!string.IsNullOrEmpty(_status.text));
        }
        private void Update()
        {
            if(!_open)return;var size=_safe.rect.size;if(size!=_fit)
            {
                _fit=size;
                _card.localScale=Vector3.one*Mathf.Min(1,Mathf.Min(size.x/820,size.y/(_card.sizeDelta.y+50)));
                _confirmationCard.localScale=Vector3.one*Mathf.Min(1,Mathf.Min(size.x/660,size.y/410));
            }
            if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame){if(_exitConfirmation.activeSelf)ShowExitConfirmation(false);else Close();}
        }
        private void OnDestroy(){if(_audio!=null)_audio.Changed-=Refresh;}
    }
}
