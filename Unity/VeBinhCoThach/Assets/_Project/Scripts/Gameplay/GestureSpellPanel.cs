using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Gameplay
{
    public sealed class GestureSpellPanel : MonoBehaviour
    {
        private BattleSession _battle;
        private GameObject _overlay;
        private Text _status;
        private Button _submit;
        private bool _ownsPause,_pending;
        private IGestureRecognizer _recognizer;
        private Coroutine _operation;
        private int _generation;
        private string _modelVersion;
        private float _threshold;
        public GestureStrokeCanvas Drawing {get;private set;}
        public bool IsOpen=>_overlay!=null&&_overlay.activeSelf;
        public bool Pending=>_pending;
        public string StatusMessage=>_status==null?"":_status.text;
        public string LastRequestId {get;private set;}
        public int LastCastSpell {get;private set;}=-1;
        public event Action<byte[]> DrawingCompleted;
        public void Initialize(BattleSession battle,RectTransform stage,BattleDockAssets art)
        {
            _battle=battle;
            var catalog=battle.Settings.Catalog;
            _modelVersion=catalog==null?"":catalog.GestureModelVersion;
            _threshold=catalog==null?0:catalog.GestureConfidenceThreshold;
            if(catalog!=null)
                try{_recognizer=new HttpGestureRecognizer(catalog.ApiBaseUrl,catalog.DevelopmentEndpoint);}
                catch(ArgumentException){Debug.LogWarning("Gesture recognition endpoint is not configured for this build.");}
            var root=BattleDockUi.Rect(stage,"Gesture spell overlay",new Rect(0,0,1600,900));_overlay=root.gameObject;
            var canvas=root.gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingLayerName="Effects";canvas.sortingOrder=10000;
            root.gameObject.AddComponent<GraphicRaycaster>();
            var shade=root.gameObject.AddComponent<Image>();shade.color=new Color(.01f,.04f,.055f,.82f);shade.raycastTarget=true;
            var panel=BattleDockUi.Image(root,"Drawing panel",new Rect(440,101,720,698),art.DrawingPlate);panel.raycastTarget=true;
            var font=art.InterfaceFont;
            BattleDockUi.Text(panel.transform,"Title",new Rect(40,26,540,54),"Vẽ kỹ năng",font,29,BattleDockUi.Cream);
            var close=BattleDockUi.Button(panel.transform,"Close drawing",new Rect(634,27,48,48),null,Close);
            BattleDockUi.Text(close.transform,"Label",new Rect(0,0,48,48),"×",font,31,BattleDockUi.Gold,TextAnchor.MiddleCenter);
            BattleDockUi.Text(panel.transform,"Drawing guidance",new Rect(32,83,656,42),"Tam giác: Thiên Thạch • Zíc zắc: Bão Gió • Tròn: Kết Giới",font,17,BattleDockUi.Muted);
            // Match the 512x336 export aspect so a circle on screen stays circular in the PNG.
            BattleDockUi.Image(panel.transform,"Drawing grid",new Rect(32,132,656,430.5f),art.DrawingGrid);
            var ink=BattleDockUi.Rect(panel.transform,"Gesture ink",new Rect(32,132,656,430.5f));ink.gameObject.AddComponent<RawImage>();Drawing=ink.gameObject.AddComponent<GestureStrokeCanvas>();Drawing.StrokeCompleted+=OnStrokeCompleted;
            _status=BattleDockUi.Text(panel.transform,"Recognition status",new Rect(32,572,656,50),"",font,17,BattleDockUi.Muted);
            var clear=BattleDockUi.Button(panel.transform,"Clear drawing",new Rect(32,638,190,40),art.GoldPlate,Clear);
            BattleDockUi.Text(clear.transform,"Label",new Rect(0,0,190,40),"Xóa nét",font,18,BattleDockUi.Cream,TextAnchor.MiddleCenter);
            _submit=BattleDockUi.Button(panel.transform,"Recognize drawing",new Rect(380,638,308,40),art.GoldPlate,Submit);
            BattleDockUi.Text(_submit.transform,"Label",new Rect(0,0,308,40),"NHẬN DIỆN",font,18,BattleDockUi.Cream,TextAnchor.MiddleCenter);
            _overlay.SetActive(false);_battle.Changed+=OnBattleChanged;
        }
        // Explicit seam for transport tests; production always uses the real HTTP recognizer.
        public void UseRecognizer(IGestureRecognizer recognizer)
        {CancelRequest();_recognizer?.Dispose();_recognizer=recognizer;}
        public void Open()
        {
            if(IsOpen||!_battle.CanManage)return;
            _battle.CancelPlacement();_ownsPause=true;_battle.TogglePause();
            Drawing.Clear();LastCastSpell=-1;_overlay.SetActive(true);
            _status.text="Vẽ xong, bấm Nhận diện để dùng phép.";_submit.interactable=true;
        }
        public void Clear(){CancelRequest();Drawing.Clear();_status.text="Vẽ lại ký hiệu rồi bấm Nhận diện.";}
        private void OnStrokeCompleted()
        {
            _status.text="Đã ghi nét vẽ. Bấm Nhận diện khi vẽ xong.";
            DrawingCompleted?.Invoke(Drawing.ExportBlackOnWhitePng());
        }
        public void Submit()
        {
            if(!IsOpen||_pending)return;
            byte[] png=Drawing.ExportBlackOnWhitePng();
            if(png.Length==0){_status.text="Bạn chưa vẽ ký hiệu. Vui lòng vẽ lại.";return;}
            if(_recognizer==null){_status.text=GesturePredictionPolicy.ServiceMessage;return;}
            _pending=true;_submit.interactable=false;Drawing.InputEnabled=false;
            LastRequestId=Guid.NewGuid().ToString();_status.text="Đang nhận diện nét vẽ…";
            _operation=StartCoroutine(Recognize(png,++_generation,LastRequestId));
        }
        private IEnumerator Recognize(byte[] png,int generation,string requestId)
        {
            PredictionResponse response=null;string error=null;
            yield return _recognizer.Recognize(png,requestId,r=>response=r,e=>error=e);
            if(generation!=_generation||!IsOpen)yield break;
            _operation=null;_pending=false;_submit.interactable=true;Drawing.InputEnabled=true;
            if(!string.IsNullOrEmpty(error)){_status.text=error;yield break;}
            int spell;var decision=GesturePredictionPolicy.Evaluate(response,requestId,_modelVersion,_threshold,out spell);
            Debug.Log("gesture request_id="+requestId+" decision="+decision+" model="+_modelVersion);
            if(decision!=GestureDecision.Recognized)
            {_status.text=decision==GestureDecision.Rejected?GesturePredictionPolicy.InvalidMessage:GesturePredictionPolicy.ServiceMessage;yield break;}
            if(_battle.Phase!=BattlePhase.Fighting){_status.text="Chỉ dùng phép khi đợt quái đang diễn ra.";yield break;}
            var spells=_battle.GetComponent<SelectedPlayerSpells>();
            if(spells==null){_status.text=GesturePredictionPolicy.ServiceMessage;yield break;}
            if(spells.Remaining(spell)>0){_status.text=GesturePredictionPolicy.SpellName(spell)+" đang hồi chiêu • còn "+Mathf.CeilToInt(spells.Remaining(spell))+" giây.";yield break;}
            if(spell!=2&&_battle.FindTarget(Vector3.zero,100)==null){_status.text="Chưa có kẻ địch để dùng "+GesturePredictionPolicy.SpellName(spell)+".";yield break;}
            if(!_ownsPause||!_battle.Paused||(GameAudio.Current!=null&&GameAudio.Current.SettingsOpen))
            {_status.text="Trạng thái trận đã thay đổi. Vui lòng thử lại.";yield break;}
            _ownsPause=false;_battle.TogglePause();
            if(spells.Cast(spell))
            {LastCastSpell=spell;_battle.SetMessage("Đã nhận dạng và dùng "+GesturePredictionPolicy.SpellName(spell)+".");Close();}
            else
            {
                if(_battle.CanManage){_ownsPause=true;_battle.TogglePause();}
                _status.text="Chưa thể dùng phép lúc này. Vui lòng thử lại.";
            }
        }
        private void CancelRequest()
        {
            ++_generation;_recognizer?.Cancel();
            if(_operation!=null){StopCoroutine(_operation);_operation=null;}
            _pending=false;if(Drawing!=null)Drawing.InputEnabled=true;if(_submit!=null)_submit.interactable=true;
        }
        public void Close()
        {
            if(!IsOpen)return;
            CancelRequest();_overlay.SetActive(false);
            bool resume=_ownsPause&&_battle.Paused&&(_battle.Phase==BattlePhase.Preparation||_battle.Phase==BattlePhase.Fighting);_ownsPause=false;
            if(resume)_battle.TogglePause();
        }
        private void OnBattleChanged(){if(IsOpen&&(_battle.Phase==BattlePhase.Victory||_battle.Phase==BattlePhase.Defeat))Close();}
        private void OnApplicationPause(bool paused){if(paused&&IsOpen){CancelRequest();_status.text="Nhận diện đã hủy. Bấm Nhận diện để thử lại.";}}
        private void OnApplicationFocus(bool focused){if(!focused&&IsOpen){CancelRequest();_status.text="Nhận diện đã hủy. Bấm Nhận diện để thử lại.";}}
        private void Update(){if(IsOpen&&Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Close();}
        private void OnDisable(){CancelRequest();}
        private void OnDestroy(){if(_battle!=null)_battle.Changed-=OnBattleChanged;if(Drawing!=null)Drawing.StrokeCompleted-=OnStrokeCompleted;_recognizer?.Dispose();}
    }
}
