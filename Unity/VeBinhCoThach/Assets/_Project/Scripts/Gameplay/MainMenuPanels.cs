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
        private Text _kicker, _lead, _body, _quote, _note, _ally, _counter, _nextLabel;
        private Image _title, _region, _land;
        private readonly Image[] _tabs = new Image[4];
        private readonly Sprite[] _mapCrops = new Sprite[4];
        private Button _readerClose, _quitCancel;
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
        }

        private void BuildGuide()
        {
            var overlay = new GameObject("Guide overlay", typeof(RectTransform), typeof(Image));
            overlay.SetActive(false);
            var rect = (RectTransform)overlay.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var background = overlay.GetComponent<Image>();
            background.sprite = _content.Backdrop;
            background.color = new Color(.42f, .49f, .54f);
            background.raycastTarget = true;

            _guideCard.SetParent(rect, false);
            _guideCard.gameObject.SetActive(true);
            _guideCard.GetComponent<Image>().color = new Color(.035f, .09f, .12f, .98f);
            _guideClose.navigation = new Navigation { mode = Navigation.Mode.None };
            _guideOverlay = overlay;
        }

        private void OpenGuide()
        {
            if (_guideOverlay == null || StoryVisible || ExitVisible || QuitRequested) return;
            _guideOverlay.transform.SetAsLastSibling();
            _guideOverlay.SetActive(true);
            Focus(_guideClose);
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

        private Button Plate(Transform parent, string name, Sprite sprite, Rect bounds, Action action, string label)
        {
            var button = _ui.Button(parent, name, bounds, action);
            var image = _ui.Picture(button.transform, "Button artwork", sprite, new Rect(0, 0, bounds.width, bounds.height), false);
            button.targetGraphic = image;
            _ui.Label(button.transform, "Label", label, new Rect(0, 0, bounds.width, bounds.height), 12, CastleUi.Cream, TextAnchor.MiddleCenter);
            return button;
        }

        private void BuildStory()
        {
            var layout = _content.Layout;
            _reader = Overlay("Story reader", _content.ReaderFrame, layout.reader);
            var parent = _reader.transform;
            _ui.Label(parent, "Chronicle brand", "VỆ BINH CỔ THẠCH", new Rect(253, 123, 700, 17), 11, CastleUi.Gold);
            _ui.Label(parent, "Chronicle heading", "Lời thề của bốn vệ binh", new Rect(253, 143, 800, 36), 25, CastleUi.Cream);
            _readerClose = Plate(parent, "Close story reader", _content.ReaderClose, layout.close, CloseStory, "Về menu");
            _land = _ui.Picture(parent, "Story map", null, layout.land, false);
            _ui.Picture(parent, "Story map shade", _content.LandShade, layout.land, false);
            _title = _ui.Picture(parent, "Story chapter title", null, layout.chapters[0].titleBounds, false);
            _region = _ui.Picture(parent, "Story region title", null, layout.chapters[0].regionBounds, false);
            _kicker = Copy(parent, "Story chapter kicker", 10, CastleUi.Gold);
            _lead = Copy(parent, "Story lead", 15, new Color(.81f, .86f, .84f)); _lead.lineSpacing = 1.48f;
            _body = Copy(parent, "Story body", 12, CastleUi.Muted); _body.lineSpacing = 1.5f;
            _quote = Copy(parent, "Story quote", 15, CastleUi.Gold); _quote.fontStyle = FontStyle.Italic; _quote.lineSpacing = 1.3f;
            _note = Copy(parent, "Story map note", 10, CastleUi.Gold);
            _ally = Copy(parent, "Story map ally", 11, CastleUi.Muted);
            _counter = _ui.Label(parent, "Story chapter counter", "", layout.counter, 10, CastleUi.Muted);
            _counter.verticalOverflow = VerticalWrapMode.Overflow;
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                var bounds = layout.tabs[i];
                var button = _ui.Button(parent, "Read story chapter " + i, bounds, () => SelectChapter(index));
                _tabs[i] = _ui.Picture(button.transform, "Chapter artwork", _content.NormalChapter, new Rect(0, 0, bounds.width, bounds.height), false);
                button.targetGraphic = _tabs[i];
                _ui.Label(button.transform, "Chapter number", (i + 1).ToString("00"), new Rect(14, 0, 35, bounds.height), 18, CastleUi.Gold, TextAnchor.MiddleLeft);
                _ui.Label(button.transform, "Chapter label", layout.tabLabels[i], new Rect(45, 0, bounds.width - 55, bounds.height), 11, CastleUi.Cream, TextAnchor.MiddleLeft);
                _mapCrops[i] = CropMap(_content.CastleAssets.Maps[i].Level.Background, layout.land.size);
            }
            var next = Plate(parent, "Next story chapter", _content.QuitConfirm, layout.next, NextChapter, "Chương tiếp");
            _nextLabel = next.GetComponentInChildren<Text>();
            _nextLabel.color = new Color(.12f, .20f, .24f);
        }

        private Text Copy(Transform parent, string name, int size, Color color)
        {
            var text = _ui.Label(parent, name, "", new Rect(), size, color);
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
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
            var shadow = BattleCommandHud.Plate(_quit.transform, "Exit card shadow", new Rect(460,295,680,326));
            shadow.Radius=20;shadow.Stroke=0;shadow.Border=Color.clear;shadow.color=new Color(.01f,.04f,.06f,.6f);
            var card = BattleCommandHud.Plate(_quit.transform, "Exit card", new Rect(460,287,680,326));
            card.Radius=18;card.Stroke=1.5f;card.Border=new Color(.84f,.75f,.53f);card.Gradient=true;card.color=new Color(.19f,.31f,.35f);card.BottomColor=new Color(.10f,.21f,.25f);
            var parent=card.transform;
            var inset=BattleCommandHud.Plate(parent,"Exit inner bevel",new Rect(6,6,668,314));
            inset.Radius=13;inset.Stroke=1;inset.Border=new Color(.70f,.65f,.47f,.35f);inset.Gradient=true;inset.color=new Color(.19f,.31f,.35f);inset.BottomColor=new Color(.10f,.21f,.25f);
            var badge=BattleCommandHud.Plate(parent,"Exit emblem badge",new Rect(304,24,72,72));
            badge.Radius=36;badge.Stroke=1.5f;badge.Border=new Color(.77f,.69f,.49f,.70f);badge.Gradient=true;badge.color=new Color(.23f,.35f,.36f);badge.BottomColor=new Color(.11f,.23f,.27f);
            var power=BattleCommandHud.Icon(badge.transform,"Exit emblem",new Rect(14,14,44,44),BattleHudShape.Shape.Power);power.Stroke=2.5f;power.color=new Color(.96f,.85f,.59f);
            _ui.Label(parent,"Exit description","Bạn có muốn thoát khỏi trò chơi?",new Rect(36,120,608,40),25,new Color(.99f,.97f,.91f),TextAnchor.MiddleCenter);
            var rule=BattleCommandHud.Plate(parent,"Exit divider",new Rect(36,184,608,1));rule.Radius=0;rule.Stroke=0;rule.Border=Color.clear;rule.color=new Color(.77f,.71f,.51f,.25f);
            _quitCancel=ExitButton(parent,"Cancel game exit","Hủy",new Rect(36,210,294,68),CancelExit,false);
            var confirm=ExitButton(parent,"Confirm game exit","Thoát",new Rect(350,210,294,68),ConfirmExit,true);
            _quitCancel.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=confirm};
            confirm.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnLeft=_quitCancel};
        }

        private Button ExitButton(Transform parent,string name,string label,Rect bounds,Action action,bool primary)
        {
            if(primary)
            {
                var shadow=BattleCommandHud.Plate(parent,name+" shadow",new Rect(bounds.x,bounds.y+4,bounds.width,bounds.height));
                shadow.Radius=10;shadow.Stroke=0;shadow.color=new Color(.07f,.15f,.18f);
            }
            var button=_ui.Button(parent,name,bounds,action);
            var plate=BattleCommandHud.Plate(button.transform,"Button artwork",new Rect(0,0,bounds.width,bounds.height));
            plate.Radius=10;plate.Stroke=1.5f;plate.Gradient=true;
            plate.Border=primary?new Color(.98f,.9f,.71f):new Color(.57f,.65f,.59f);
            plate.color=primary?new Color(.95f,.87f,.68f):new Color(.21f,.34f,.37f);
            plate.BottomColor=primary?new Color(.76f,.65f,.41f):new Color(.12f,.24f,.28f);
            button.targetGraphic=plate;
            var text=_ui.Label(button.transform,"Label",label,new Rect(0,0,bounds.width,bounds.height),24,primary?new Color(.10f,.21f,.25f):new Color(.98f,.95f,.86f),TextAnchor.MiddleCenter);
            text.horizontalOverflow=HorizontalWrapMode.Overflow;
            if(primary)
            {
                float width=text.preferredWidth+12,left=(bounds.width-width-38)*.5f;
                var icon=BattleCommandHud.Icon(button.transform,"Exit action icon",new Rect(left,21,26,26),BattleHudShape.Shape.Exit);icon.color=text.color;icon.Stroke=1.8f;
                Place(text.rectTransform,new Rect(left+38,0,width+1,bounds.height));text.alignment=TextAnchor.MiddleLeft;
            }
            return button;
        }

        public void OpenStory()
        {
            if (_reader == null || ExitVisible || GuideVisible || QuitRequested) return;
            SelectChapter(0); _reader.SetActive(true); Focus(_readerClose);
        }

        public bool SelectChapter(int index)
        {
            if (_ui == null || index < 0 || index >= _content.Layout.chapters.Length) return false;
            CurrentChapter = index;
            var chapter = _content.Layout.chapters[index];
            _title.sprite = chapter.TitleArt; Place(_title.rectTransform, chapter.titleBounds);
            _region.sprite = chapter.RegionArt; Place(_region.rectTransform, chapter.regionBounds);
            _land.sprite = _mapCrops[index];
            _land.material = _content.CastleAssets.Maps[index].Level.MapUiMaterial;
            Set(_kicker, chapter.kicker, chapter.kickerBounds); Set(_lead, chapter.lead, chapter.leadBounds);
            Set(_body, chapter.body, chapter.bodyBounds); Set(_quote, chapter.quote, chapter.quoteBounds);
            Set(_note, chapter.note, chapter.noteBounds); Set(_ally, chapter.ally, chapter.allyBounds);
            for (int i = 0; i < 4; i++) _tabs[i].sprite = i == index ? _content.SelectedChapter : _content.NormalChapter;
            _counter.text = "Sử ký Cổ Thạch · " + (index + 1) + " / 4";
            _nextLabel.text = index == 3 ? "Khép sử ký" : "Chương tiếp";
            return true;
        }

        private static void Place(RectTransform rect, Rect bounds)
        {
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(bounds.x, -bounds.y);
            rect.sizeDelta = bounds.size;
        }
        private static void Set(Text text, string value, Rect bounds) { text.text = value; Place(text.rectTransform, bounds); }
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
            if (GuideVisible) CloseGuide();
            else if (StoryVisible) CloseStory();
            else if (ExitVisible) CancelExit();
        }
        private void LateUpdate()
        {
            _ui?.Fit();
            if (!GuideVisible) return;
            Vector2 available = ((RectTransform)_guideOverlay.transform).rect.size;
            Vector2 card = _guideCard.rect.size;
            _guideCard.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(available.x / (card.x + 80f), available.y / (card.y + 80f)));
        }
        private void OnDestroy() { _ui?.Dispose(); foreach (var sprite in _mapCrops) if (sprite != null) Destroy(sprite); }
    }
}
