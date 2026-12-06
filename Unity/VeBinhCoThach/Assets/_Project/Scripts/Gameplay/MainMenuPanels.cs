using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    public sealed class MainMenuPanels : MonoBehaviour
    {
        [SerializeField] private MenuStoryContent _content;
        [SerializeField] private Button _storyButton, _exitButton;
        [SerializeField] private Button _guideButton, _guideClose;
        [SerializeField] private RectTransform _guideCard;
        private CastleUi _ui;
        private GameObject _reader, _quit, _guideOverlay;
        private Text _kicker, _lead, _body, _quote, _note, _counter, _nextLabel, _storyTitle, _regionName;
        private Image _land;
        private readonly Image[] _tabs = new Image[4];
        private readonly Sprite[] _mapCrops = new Sprite[4];
        private Button _nextChapter, _quitCancel;
        private HowToPlayGuide _guide;
        private Action _quitAction = ExitApplication;

        public bool StoryVisible => _reader != null && _reader.activeSelf;
        public bool ExitVisible => _quit != null && _quit.activeSelf;
        public bool GuideVisible => _guideOverlay != null && _guideOverlay.activeSelf;
        public int CurrentChapter { get; private set; }
        public bool QuitRequested { get; private set; }
        public MenuStoryContent Content => _content;

        public void Configure(MenuStoryContent content, Button story, Button exit)
        {
            _content = content; _storyButton = story; _exitButton = exit;
        }

        public void ConfigureGuide(Button open, Button close, RectTransform card)
        {
            _guideButton = open;
            _guideClose = close;
            _guideCard = card;
        }

        private void OnEnable()
        {
            if (_storyButton != null) _storyButton.onClick.AddListener(OpenStory);
            if (_exitButton != null) _exitButton.onClick.AddListener(OpenExit);
            if (_guideButton != null) _guideButton.onClick.AddListener(OpenGuide);
            if (_guideClose != null) _guideClose.onClick.AddListener(CloseGuide);
        }

        private void OnDisable()
        {
            if (_storyButton != null) _storyButton.onClick.RemoveListener(OpenStory);
            if (_exitButton != null) _exitButton.onClick.RemoveListener(OpenExit);
            if (_guideButton != null) _guideButton.onClick.RemoveListener(OpenGuide);
            if (_guideClose != null) _guideClose.onClick.RemoveListener(CloseGuide);
        }

        private void Start()
        {
            _ui = new CastleUi(transform, _content.CastleAssets.InterfaceFont);
            BuildStory(); BuildExit();
            _reader.SetActive(false); _quit.SetActive(false);
            if (_guideCard != null) BuildGuide();
            ApplyMenuPresentation();
        }

        // Used by both the scene installer and runtime so the saved Game View matches Play.
        public void ApplyMenuPresentation() => BuildMenuIcon(_guideButton, BattleHudShape.Shape.Gamepad);

        private static void BuildMenuIcon(Button button, BattleHudShape.Shape shape)
        {
            if(button==null)return;
            var art=button.transform.Find("Approved button artwork");
            if(art==null)return;
            var savedBadge=art.Find("Menu icon badge");
            var badge=savedBadge==null?null:savedBadge.GetComponent<BattleHudShape>();
            if(badge==null)badge=BattleCommandHud.Plate(art,"Menu icon badge",new Rect());
            var rect=badge.rectTransform;
            // Replace the book emblem inside the approved raster button frame.
            rect.anchorMin=new Vector2(50f/376,1-104f/148);
            rect.anchorMax=new Vector2(107f/376,1-47f/148);
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            badge.Radius=100;badge.Stroke=1.7f;
            badge.Border=new Color(.63f,.60f,.43f);
            badge.color=new Color(.10f,.22f,.26f);
            string iconName="Menu "+shape+" icon";
            var savedIcon=badge.transform.Find(iconName);
            var icon=savedIcon==null?null:savedIcon.GetComponent<BattleHudShape>();
            if(icon==null)icon=BattleCommandHud.Icon(badge.transform,iconName,new Rect(),shape);
            icon.Kind=shape;
            icon.rectTransform.anchorMin=new Vector2(.19f,.19f);
            icon.rectTransform.anchorMax=new Vector2(.81f,.81f);
            icon.rectTransform.offsetMin=icon.rectTransform.offsetMax=Vector2.zero;
            icon.color=new Color(.94f,.84f,.61f);
            icon.Stroke=1.8f;
            badge.SetVerticesDirty();icon.SetVerticesDirty();
        }

        private void BuildGuide()
        {
            // Keep serialized legacy references for scene compatibility, but never show the old text panel.
            _guideCard.gameObject.SetActive(false);
            _guideOverlay=Overlay("Guide overlay",null,new Rect());
            _guideOverlay.SetActive(false);
        }

        private void OpenGuide()
        {
            if (_guideOverlay == null || StoryVisible || ExitVisible || QuitRequested) return;
            _guideOverlay.SetActive(true);
            if(_guide==null)
            {
                _guide=_guideOverlay.AddComponent<HowToPlayGuide>();
                _guide.Initialize(_ui,_content,CloseGuide);
            }
            _guideOverlay.transform.SetAsLastSibling();
            _guideOverlay.SetActive(true);
            _guide.Begin();
            Focus(_guide.CloseButton);
        }

        private void CloseGuide()
        {
            if (!GuideVisible) return;
            _guideOverlay.SetActive(false);
            Focus(_guideButton);
        }

        private GameObject Overlay(string name, Sprite frame, Rect bounds)
        {
            var root = CastleUi.Rect(_ui.Stage, name, new Rect(0, 0, 1600, 900)).gameObject;
            root.AddComponent<Image>().color = Color.clear; // Blocks menu clicks behind the modal.
            var backdrop = _ui.Picture(root.transform, "Modal backdrop", _content.Backdrop, new Rect(0, 0, 1600, 900), false);
            backdrop.color = new Color(.28f, .34f, .40f);
            if (frame != null) _ui.Picture(root.transform, "Modal artwork", frame, bounds, false);
            return root;
        }

        private Font StoryBodyFont=>_content.CastleAssets.CampaignBodyFont!=null
            ?_content.CastleAssets.CampaignBodyFont:_content.CastleAssets.InterfaceFont;
        private Font StoryHeadingFont=>_content.CastleAssets.CampaignHeadingFont!=null
            ?_content.CastleAssets.CampaignHeadingFont:StoryBodyFont;

        private Text StoryText(Transform parent,string name,string value,Rect bounds,int size,Color color,
            TextAnchor alignment=TextAnchor.UpperLeft,bool heading=false)
        {
            var label=_ui.Label(parent,name,value,bounds,size,color,alignment);
            label.font=heading?StoryHeadingFont:StoryBodyFont;
            return label;
        }

        private void BuildStory()
        {
            _reader=Overlay("Story reader",null,new Rect());
            var card=BattleCommandHud.Plate(_reader.transform,"Story card",new Rect(55,64,1490,810));
            RoyalDialogFrame.Decorate(card,"Story","Cốt truyện",StoryHeadingFont,42);
            var parent=card.transform;
            var copy=CastleUi.Rect(parent,"Story copy",new Rect(44,210,742,416));
            var flow=copy.gameObject.AddComponent<VerticalLayoutGroup>();
            flow.spacing=16;
            flow.childControlWidth=flow.childControlHeight=true;
            flow.childForceExpandWidth=true;flow.childForceExpandHeight=false;
            _kicker=StoryText(copy,"Story chapter kicker","",new Rect(),18,CastleUi.Gold);
            _storyTitle=StoryText(copy,"Story chapter title","",new Rect(),40,RoyalDialogFrame.Cream,heading:true);
            _lead=StoryText(copy,"Story lead","",new Rect(),22,new Color(.94f,.92f,.84f));
            _body=StoryText(copy,"Story body","",new Rect(),22,new Color(.81f,.87f,.85f));
            _lead.lineSpacing=_body.lineSpacing=1.08f;
            _quote=StoryText(copy,"Story quote","",new Rect(),24,new Color(.90f,.80f,.58f),heading:true);
            _quote.fontStyle=FontStyle.Italic;_quote.lineSpacing=1.05f;

            var mapBounds=new Rect(814,210,632,416);
            var mapFrame=BattleCommandHud.Plate(parent,"Story map frame",mapBounds);
            mapFrame.Radius=1;mapFrame.Stroke=1;mapFrame.Border=CastleUi.Gold;mapFrame.color=new Color(.04f,.12f,.16f);
            _land=_ui.Picture(mapFrame.transform,"Story map",null,new Rect(2,2,628,412),false);
            _ui.Picture(mapFrame.transform,"Story map shade",_content.LandShade,new Rect(2,2,628,412),false);
            _regionName=StoryText(mapFrame.transform,"Story region title","",new Rect(26,313,580,50),35,RoyalDialogFrame.Cream,heading:true);
            _note=StoryText(mapFrame.transform,"Story map note","",new Rect(26,368,580,32),18,new Color(.80f,.86f,.82f));

            for(int i=0;i<4;i++)
            {
                int index=i;
                var bounds=new Rect(44+i*352,650,342,64);
                var button=_ui.Button(parent,"Read story chapter "+i,bounds,()=>SelectChapter(index));
                _tabs[i]=_ui.Card(button.transform,"Chapter artwork",new Rect(0,0,342,64),Color.white,false);
                button.targetGraphic=_tabs[i];
                StoryText(button.transform,"Chapter number",(i+1).ToString("00"),new Rect(16,0,44,64),28,CastleUi.Gold,TextAnchor.MiddleLeft,heading:true);
                StoryText(button.transform,"Chapter label",_content.Layout.tabLabels[i],new Rect(72,4,254,56),18,RoyalDialogFrame.Cream,TextAnchor.MiddleLeft);
                _mapCrops[i]=CropMap(_content.CastleAssets.Maps[i].Level.Background,new Vector2(628,412));
            }
            var divider=BattleCommandHud.Plate(parent,"Story footer divider",new Rect(44,734,1402,1));
            divider.Stroke=0;divider.Radius=0;divider.color=new Color(.70f,.62f,.44f,.32f);
            _counter=StoryText(parent,"Story chapter counter","",new Rect(44,749,600,39),19,new Color(.80f,.79f,.68f),TextAnchor.MiddleLeft);
            _nextChapter=ExitButton(parent,"Next story chapter","Chương tiếp",new Rect(1196,749,250,42),NextChapter,true);
            _nextLabel=_nextChapter.GetComponentInChildren<Text>();
            _nextLabel.font=StoryBodyFont;
        }

        private static Sprite CropMap(Sprite original, Vector2 size)
        {
            var rect = original.rect;
            float ratio = size.x / size.y;
            float width = Mathf.Min(rect.width, rect.height * ratio);
            float height = Mathf.Min(rect.height, rect.width / ratio);
            return Sprite.Create(original.texture, new Rect(rect.center.x - width * .5f, rect.center.y - height * .5f, width, height), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
        }

        private void BuildExit()
        {
            _quit = Overlay("Exit confirmation", null, new Rect());
            var shadow = BattleCommandHud.Plate(_quit.transform, "Exit card shadow", new Rect(500,312,600,292));
            shadow.Radius=2;shadow.Stroke=0;shadow.Border=Color.clear;shadow.color=new Color(.01f,.04f,.06f,.6f);
            var card = BattleCommandHud.Plate(_quit.transform, "Exit card", new Rect(500,304,600,292));
            RoyalDialogFrame.Decorate(card,"Game exit","Thoát?",
                _content.CastleAssets.CampaignHeadingFont!=null?_content.CastleAssets.CampaignHeadingFont:_content.CastleAssets.InterfaceFont,40);
            var parent=card.transform;
            _quitCancel=ExitButton(parent,"Cancel game exit","Hủy",new Rect(34,204,257,60),CancelExit,true);
            var confirm=ExitButton(parent,"Confirm game exit","Xác nhận",new Rect(309,204,257,60),ConfirmExit,false);
            _quitCancel.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=confirm};
            confirm.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnLeft=_quitCancel};
        }

        private Button ExitButton(Transform parent,string name,string label,Rect bounds,Action action,bool primary)
        {
            if(primary)
            {
                var shadow=BattleCommandHud.Plate(parent,name+" shadow",new Rect(bounds.x,bounds.y+4,bounds.width,bounds.height));
                shadow.Radius=10;shadow.Stroke=0;shadow.color=new Color(.18f,.23f,.23f);
            }
            var button=_ui.Button(parent,name,bounds,action);
            var plate=BattleCommandHud.Plate(button.transform,"Button artwork",new Rect(0,0,bounds.width,bounds.height));
            plate.Radius=primary?10:8;plate.Stroke=1.5f;plate.Gradient=true;
            plate.Border=primary?new Color(.98f,.89f,.69f):new Color(.55f,.59f,.49f,.85f);
            plate.color=primary?new Color(.94f,.87f,.69f):new Color(.19f,.31f,.35f);
            plate.BottomColor=primary?new Color(.77f,.66f,.42f):new Color(.13f,.23f,.27f);
            button.targetGraphic=plate;
            var text=_ui.Label(button.transform,"Label",label,new Rect(0,0,bounds.width,bounds.height),primary?24:22,primary?new Color(.12f,.23f,.27f):new Color(.98f,.96f,.90f),TextAnchor.MiddleCenter);
            text.horizontalOverflow=HorizontalWrapMode.Overflow;
            if(primary)
            {
                var brackets=BattleCommandHud.Icon(button.transform,"Inset brackets",new Rect(4,3,bounds.width-8,bounds.height-6),BattleHudShape.Shape.ButtonBrackets);
                brackets.color=new Color(.5f,.42f,.26f,.48f);brackets.Stroke=1;
            }
            return button;
        }

        public void OpenStory()
        {
            if (_reader == null || ExitVisible || GuideVisible || QuitRequested) return;
            SelectChapter(0); _reader.SetActive(true); Focus(_nextChapter);
        }

        public bool SelectChapter(int index)
        {
            if (_ui == null || index < 0 || index >= _content.Layout.chapters.Length) return false;
            CurrentChapter = index;
            var chapter = _content.Layout.chapters[index];
            _storyTitle.text=chapter.title;
            _regionName.text=chapter.region;
            _land.sprite = _mapCrops[index];
            _land.material = _content.CastleAssets.Maps[index].Level.MapUiMaterial;
            int separator=chapter.kicker.IndexOf('·');
            _kicker.text="CHƯƠNG "+(index+1).ToString("00")+(separator>=0?" "+chapter.kicker.Substring(separator):"");
            _lead.text=chapter.lead;_body.text=chapter.body;_quote.text=chapter.quote;_note.text=chapter.note;
            for(int i=0;i<4;i++)_ui.PaintCard(_tabs[i],CastleUi.Gold,i==index);
            _counter.text = "Chương " + (index + 1).ToString("00") + " / 04";
            _nextLabel.text = index == 3 ? "Thoát" : "Chương tiếp";
            return true;
        }

        private static void Focus(Selectable control) { if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(control.gameObject); }
        public void NextChapter() { if (!StoryVisible) return; if (CurrentChapter == 3) CloseStory(); else SelectChapter(CurrentChapter + 1); }
        public void CloseStory() { if (_reader == null) return; _reader.SetActive(false); Focus(_storyButton); }
        public void OpenExit() { if (_quit == null || StoryVisible || GuideVisible || QuitRequested) return; _quit.SetActive(true); Focus(_quitCancel); }
        public void CancelExit() { if (_quit == null) return; _quit.SetActive(false); Focus(_exitButton); }
        public void SetQuitHandler(Action action) => _quitAction = action ?? throw new ArgumentNullException(nameof(action));
        public void ConfirmExit()
        {
            if (!ExitVisible || QuitRequested) return;
            QuitRequested = true; GameAudio.Current?.SaveNow(); _quitAction();
        }

        private static void ExitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (GuideVisible) { if(_guide==null||!_guide.HandleBack()) CloseGuide(); }
            else if (StoryVisible) CloseStory();
            else if (ExitVisible) CancelExit();
        }
        private void LateUpdate()
        {
            _ui?.Fit();
        }
        private void OnDestroy() { _ui?.Dispose(); foreach (var sprite in _mapCrops) if (sprite != null) Destroy(sprite); }
    }
}
