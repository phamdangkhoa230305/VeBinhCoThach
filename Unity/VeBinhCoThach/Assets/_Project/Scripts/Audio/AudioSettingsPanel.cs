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
        private Slider _master,_music,_effects;private Toggle _musicToggle,_effectsToggle,_muteToggle,_backgroundToggle;
        private Text _masterValue,_musicValue,_effectsValue,_status;private Button _preview,_close;
        private BattleSession _battle;private bool _pausedByPanel,_open;private GameObject _previousFocus;
        private static readonly Color Gold=new Color(.84f,.73f,.5f),Cream=new Color(.94f,.9f,.8f),Muted=new Color(.6f,.71f,.68f);
        public bool IsOpen=>_open;
        public void Configure(GameAudio audio){_audio=audio;Build();_content.SetActive(false);}
        private RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
        {var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(parent,false);t.anchorMin=t.anchorMax=t.pivot=new Vector2(0,1);t.anchoredPosition=new Vector2(x,-y);t.sizeDelta=new Vector2(w,h);return t;}
        private Image Box(Transform parent,string name,float x,float y,float w,float h,Color color,bool border=false)
        {var t=Rect(parent,name,x,y,w,h);var im=t.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;if(border){var o=t.gameObject.AddComponent<Outline>();o.effectColor=new Color(.6f,.55f,.37f,.7f);o.effectDistance=new Vector2(1,-1);}return im;}
        private Text Label(Transform parent,string name,string text,float x,float y,float w,float h,int size,Color color,TextAnchor align=TextAnchor.UpperLeft)
        {var t=Rect(parent,name,x,y,w,h);var view=t.gameObject.AddComponent<Text>();view.font=_audio.Catalog.InterfaceFont;view.text=text;view.fontSize=size;view.color=color;view.alignment=align;view.raycastTarget=false;return view;}
        private Button Button(Transform parent,string name,string text,float x,float y,float w,float h,Action action,bool primary=false)
        {var image=Box(parent,name,x,y,w,h,primary?Gold:new Color(.12f,.24f,.26f),true);image.raycastTarget=true;var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(()=>action());Label(image.transform,"Label",text,6,2,w-12,h-4,16,primary?new Color(.06f,.13f,.16f):Cream,TextAnchor.MiddleCenter);image.gameObject.AddComponent<UiAudioFeedback>();return button;}
        private Slider VolumeRow(string name,string title,float y,Action<float> changed,out Text value)
        {
            Label(_card,name+" label",title,38,y,510,25,18,Cream);value=Label(_card,name+" value","",617,y,100,25,17,Gold,TextAnchor.MiddleRight);
            var r=Rect(_card,name,40,y+40,674,22);var slider=r.gameObject.AddComponent<Slider>();slider.minValue=0;slider.maxValue=1;
            var track=Box(r,"Track",0,8,674,6,new Color(.035f,.095f,.115f));track.raycastTarget=true;
            var fill=Box(track.transform,"Fill",0,0,674,6,Gold);fill.rectTransform.anchorMin=Vector2.zero;fill.rectTransform.anchorMax=Vector2.one;fill.rectTransform.offsetMin=fill.rectTransform.offsetMax=Vector2.zero;
            var area=Rect(r,"Handle area",0,0,674,22);var handle=Box(area,"Handle",0,0,22,22,new Color(.95f,.85f,.62f),true);handle.raycastTarget=true;handle.rectTransform.sizeDelta=new Vector2(22,0);handle.rectTransform.pivot=new Vector2(.5f,.5f);
            slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.direction=Slider.Direction.LeftToRight;slider.onValueChanged.AddListener(v=>changed(v));return slider;
        }
        private Toggle Option(string name,string label,float x,float y,Action<bool> changed)
        {
            var rect=Rect(_card,name,x,y,330,35);var hit=rect.gameObject.AddComponent<Image>();hit.color=Color.clear;var toggle=rect.gameObject.AddComponent<Toggle>();var bg=Box(rect,"Box",0,5,24,24,new Color(.07f,.16f,.19f),true);bg.raycastTarget=true;
            var check=Box(bg.transform,"Check",5,5,14,14,Gold);toggle.targetGraphic=bg;toggle.graphic=check;Label(rect,"Label",label,36,3,293,35,15,Cream);toggle.onValueChanged.AddListener(v=>{changed(v);GameAudio.Play(SoundCue.UiClick);});return toggle;
        }
        private void Build()
        {
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=30000;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;gameObject.AddComponent<GraphicRaycaster>();
            var root=(RectTransform)transform;root.anchorMin=Vector2.zero;root.anchorMax=Vector2.one;root.offsetMin=root.offsetMax=Vector2.zero;
            var content=Box(transform,"Settings modal",0,0,1600,900,new Color(.01f,.04f,.055f,.95f));content.raycastTarget=true;content.rectTransform.anchorMin=Vector2.zero;content.rectTransform.anchorMax=Vector2.one;content.rectTransform.offsetMin=content.rectTransform.offsetMax=Vector2.zero;_content=content.gameObject;
            _safe=Rect(content.transform,"Safe area",0,0,1600,900);_safe.anchorMin=Vector2.zero;_safe.anchorMax=Vector2.one;_safe.offsetMin=_safe.offsetMax=Vector2.zero;_safe.gameObject.AddComponent<BattleSafeArea>();
            var card=Box(_safe,"Settings card",0,0,760,700,new Color(.065f,.15f,.18f),true);_card=card.rectTransform;_card.anchorMin=_card.anchorMax=_card.pivot=new Vector2(.5f,.5f);_card.anchoredPosition=Vector2.zero;
            Label(_card,"Eyebrow","VỆ BINH CỔ THẠCH",38,26,600,21,12,Gold);Label(_card,"Title","Cài đặt âm thanh",38,57,620,47,32,Cream);
            _close=Button(_card,"Close audio settings","×",668,26,50,44,()=>Close());
            _status=Label(_card,"Settings status","Cài đặt được lưu tự động trên thiết bị.",38,111,680,25,13,Muted);
            _master=VolumeRow("Master volume","Âm lượng tổng",158,v=>Change(s=>s.master=v),out _masterValue);
            _music=VolumeRow("Music volume","Nhạc nền",244,v=>Change(s=>s.music=v),out _musicValue);
            _effects=VolumeRow("Effects volume","Hiệu ứng",330,v=>Change(s=>s.effects=v),out _effectsValue);
            _musicToggle=Option("Enable music","Bật nhạc nền",38,432,v=>Change(s=>s.musicEnabled=v));
            _effectsToggle=Option("Enable effects","Bật hiệu ứng âm thanh",392,432,v=>Change(s=>s.effectsEnabled=v));
            _muteToggle=Option("Mute all","Tắt toàn bộ âm thanh",38,485,v=>Change(s=>s.muted=v));
            _backgroundToggle=Option("Quiet in background","Tắt âm khi rời ứng dụng",392,485,v=>Change(s=>s.quietInBackground=v));
            _preview=Button(_card,"Preview effect","NGHE HIỆU ỨNG",38,565,212,48,()=>GameAudio.Play(SoundCue.FrostHit,true));
            Button(_card,"Reset audio defaults","MẶC ĐỊNH",274,565,184,48,()=>_audio.RestoreDefaults());
            Button(_card,"Confirm audio settings","XONG",482,565,236,48,()=>Close(),true);
            Label(_card,"Settings help","Âm lượng được áp dụng ngay và giữ khi chuyển màn.\nMở cài đặt trong trận sẽ tạm dừng giao chiến.",38,643,680,44,13,Muted);
            var controls=_card.GetComponentsInChildren<Selectable>(true);for(int i=0;i<controls.Length;i++){var nav=new Navigation{mode=Navigation.Mode.Explicit,selectOnUp=controls[(i-1+controls.Length)%controls.Length],selectOnDown=controls[(i+1)%controls.Length]};controls[i].navigation=nav;}
        }
        private void Change(Action<AudioSettingsData> change){var s=_audio.Settings;change(s);_audio.ApplySettings(s);}
        public void Open()
        {
            if(_open)return;_open=true;_battle=UnityEngine.Object.FindFirstObjectByType<BattleSession>();_pausedByPanel=_battle!=null&&!_battle.Paused&&(_battle.Phase==BattlePhase.Preparation||_battle.Phase==BattlePhase.Fighting);
            if(_pausedByPanel)_battle.TogglePause();_previousFocus=EventSystem.current==null?null:EventSystem.current.currentSelectedGameObject;_content.SetActive(true);_audio.Changed+=Refresh;Refresh();_close.Select();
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
            _musicToggle.SetIsOnWithoutNotify(s.musicEnabled);_effectsToggle.SetIsOnWithoutNotify(s.effectsEnabled);_muteToggle.SetIsOnWithoutNotify(s.muted);_backgroundToggle.SetIsOnWithoutNotify(s.quietInBackground);
            _preview.interactable=!s.muted&&s.effectsEnabled&&s.effects>0&&s.master>0;_status.text=_audio.PersistenceError??"Cài đặt được lưu tự động trên thiết bị.";
        }
        private void Update()
        {
            if(!_open)return;var size=_safe.rect.size;if(size!=_fit){_fit=size;_card.localScale=Vector3.one*Mathf.Min(1,Mathf.Min(size.x/800,size.y/740));}
            if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Close();
        }
        private void OnDestroy(){if(_audio!=null)_audio.Changed-=Refresh;}
    }
}
