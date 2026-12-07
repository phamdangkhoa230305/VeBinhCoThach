using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Gameplay
{
    public sealed class CampaignMapScreen : MonoBehaviour
    {
        [SerializeField] private CastleUiAssets _assets;
        private CastleUi _ui;
        private ICampaignStore _store;
        private CampaignProgress _progress;
        private readonly Image[] _regions = new Image[4];
        private readonly CampaignPanelBorder[] _regionBorders = new CampaignPanelBorder[4];
        private readonly Text[] _statuses = new Text[4];
        private GameObject _preview;
        private Image _previewArt;
        private Text _previewTitle;

        private static readonly string[] Subtitles =
        {
            "Tuyến phòng thủ đầu tiên", "Miền tuyết trắng", "Vùng nước lặng", "Trận chiến cuối cùng"
        };
        private static readonly Color[] Accents =
        {
            new(.84f, 1f, .57f), new(.70f, .96f, 1f),
            new(.88f, .97f, .62f), new(.94f, .80f, 1f)
        };
        private static readonly Color HeadingColor = new(1f, .97f, .85f);
        private static readonly Color SubtitleColor = new(1f, .88f, .60f);
        private static readonly Color StatusColor = new(.94f, 1f, .94f);

        public static int LastSelectedLevel { get; private set; } = 1;
        public int SelectedLevel { get; private set; }
        public bool CanEnter => _progress != null && SelectedLevel <= _progress.highestUnlockedLevel;
        public CastleUiAssets Assets => _assets;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSelection() => LastSelectedLevel = 1;

        public void Configure(CastleUiAssets assets) => _assets = assets;

        private void OnEnable() => CloudCampaignSync.ProgressRestored += RefreshCloudProgress;
        private void OnDisable() => CloudCampaignSync.ProgressRestored -= RefreshCloudProgress;
        private void RefreshCloudProgress()
        {
            if (_ui != null && _store != null) UseProgressStore(_store);
        }

        private void Start()
        {
            _store ??= new LocalCampaignStore();
            _progress = _store.Load();
            _ui = new CastleUi(transform, _assets.CampaignBodyFont != null ? _assets.CampaignBodyFont : _assets.InterfaceFont);
            Build();
            SelectLevel(Mathf.Clamp(LastSelectedLevel, 1, 4));
            _ui.Fit();
        }

        public void UseProgressStore(ICampaignStore store)
        {
            _store = store ?? throw new System.ArgumentNullException(nameof(store));
            _progress = _store.Load();
            if (_ui != null)
                SelectLevel(SelectedLevel);
        }

        private void Build()
        {
            var stage = _ui.Stage;
            _ui.Picture(stage, "Campaign world", _assets.World, new Rect(0, 0, 1600, 900), false).material = _assets.Maps[0].Level.MapUiMaterial;
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                var bounds = new Rect(i % 2 == 0 ? 193 : 1076, i < 2 ? 211 : 570, 331, 110);
                var button = _ui.Button(stage, "Select campaign region " + i, bounds, () => ChooseRegion(index + 1));
                _regions[i] = Panel(button.transform, "Region artwork", new Rect(0, 0, 331, 110));
                _regionBorders[i] = button.transform.Find("Region artwork border").GetComponent<CampaignPanelBorder>();
                button.targetGraphic = _regions[i];
                Readable(_ui.Label(button.transform, "Region subtitle", Subtitles[i], new Rect(12, 8, 307, 27), 18, SubtitleColor, TextAnchor.MiddleCenter));
                // Center the complete number/name group, including different name lengths.
                var row = CastleUi.Rect(button.transform, "Centered region heading", new Rect(12, 30, 307, 48));
                var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.spacing = 12;
                layout.childControlWidth = layout.childControlHeight = true;
                layout.childForceExpandWidth = false;
                layout.childForceExpandHeight = true;
                Heading(row, "Region number", (i + 1).ToString("00"), new Rect(0, 0, 48, 48), 34, Accents[i]);
                Heading(row, "Region name", _assets.Maps[i].Level.DisplayName, new Rect(0, 0, 240, 48), 23, HeadingColor);
                _statuses[i] = Readable(_ui.Label(button.transform, "Region status", "", new Rect(18, 78, 295, 24), 17, StatusColor, TextAnchor.MiddleRight));
            }
            var castle = _ui.Button(stage, "Open central castle", new Rect(660, 213, 280, 310), OpenCastle);
            Panel(castle.transform, "Castle caption frame", new Rect(22, 246, 236, 52));
            Heading(castle.transform, "Castle caption", "Thành Cổ Thạch", new Rect(30, 248, 220, 48), 24, HeadingColor);
            var back = SmallControl(stage, "Back to campaign home", new Rect(30, 26, 54, 54), BackToHome);
            var arrow = _ui.Label(back.transform, "Campaign back arrow", "←", new Rect(0, 0, 54, 54), 32, BattleDockUi.Gold, TextAnchor.MiddleCenter);
            arrow.font = _assets.InterfaceFont;
            arrow.alignByGeometry = true;
            var settings = SmallControl(stage, "Open audio settings", new Rect(1516, 26, 54, 54), GameAudio.ShowSettings);
            BattleCommandHud.Icon(settings.transform, "Settings gear", new Rect(12, 12, 30, 30), BattleHudShape.Shape.Gear);
            BuildMapPreview();
        }

        private Button SmallControl(Transform parent, string name, Rect bounds, System.Action action)
        {
            var button = _ui.Button(parent, name, bounds, action);
            button.targetGraphic = BattleCommandHud.Plate(button.transform, name + " plate", new Rect(0, 0, bounds.width, bounds.height));
            return button;
        }

        private Image Panel(Transform parent, string name, Rect bounds)
        {
            var image = _ui.Frame(parent, name, _assets.RegionNormal, bounds, 8);
            image.color = new Color(1, 1, 1, .76f);
            var border = CastleUi.Rect(parent, name + " border", bounds).gameObject.AddComponent<CampaignPanelBorder>();
            border.raycastTarget = false;
            border.color = new Color(.78f, .70f, .48f, 1f);
            return image;
        }

        private Text Heading(Transform parent, string name, string value, Rect bounds, int size, Color color)
        {
            var label = _ui.Label(parent, name, value.Normalize(System.Text.NormalizationForm.FormC), bounds, size, color, TextAnchor.MiddleCenter);
            label.font = _assets.CampaignHeadingFont != null ? _assets.CampaignHeadingFont : _assets.InterfaceFont;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return Readable(label);
        }

        private static Text Readable(Text label)
        {
            // Keep the translucent panels while separating glyphs from bright map details.
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(.015f, .035f, .04f, 1f);
            outline.effectDistance = new Vector2(1.35f, -1.35f);
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(.01f, .025f, .03f, .98f);
            shadow.effectDistance = new Vector2(0, -2f);
            return label;
        }

        private void ChooseRegion(int level)
        {
            if (SelectLevel(level)) EnterLevel();
        }

        private void BuildMapPreview()
        {
            var stage = _ui.Stage;
            _preview = CastleUi.Rect(stage, "Campaign map preview", new Rect(0, 0, 1600, 900)).gameObject;
            var backdrop = _preview.AddComponent<Image>();
            backdrop.color = new Color(.015f, .04f, .07f, .97f);
            _previewTitle = _ui.Label(_preview.transform, "Map preview title", "", new Rect(180, 26, 1000, 45), 28, CastleUi.Cream);
            var close = _ui.Button(_preview.transform, "Close campaign preview", new Rect(1200, 26, 220, 45), CloseMapPreview);
            _ui.Label(close.transform, "Close preview label", "Trở về", new Rect(0, 0, 220, 45), 16, CastleUi.Gold, TextAnchor.MiddleRight);
            _previewArt = _ui.Picture(_preview.transform, "Full map preview", null, new Rect(180, 90, 1240, 770));
            _preview.SetActive(false);
        }

        public bool SelectLevel(int level)
        {
            if (_ui == null || level < 1 || level > 4 || _preview.activeSelf)
                return false;
            SelectedLevel = LastSelectedLevel = level;
            for (int i = 0; i < 4; i++)
            {
                _regions[i].sprite = i == level - 1 ? _assets.RegionSelected : _assets.RegionNormal;
                _regionBorders[i].color = i == level - 1 ? new Color(.97f, .85f, .58f, 1f) : new Color(.78f, .70f, .48f, 1f);
                bool conquered = _progress.Completed(i + 1);
                _statuses[i].text = conquered ? "Đã chinh phục" : i < _progress.highestUnlockedLevel ? "Sẵn sàng" : "Chưa mở";
            }
            return true;
        }

        public void OpenCastle()
        {
            if (!_preview.activeSelf)
                SceneManager.LoadScene("CastleHub");
        }

        public void BackToHome()
        {
            if (!_preview.activeSelf) SceneManager.LoadScene("MainMenu");
        }

        public void EnterLevel()
        {
            if (!_preview.activeSelf && CanEnter)
                CampaignLoadout.Open(SelectedLevel);
        }

        public void OpenMapPreview()
        {
            var map = _assets.Maps[SelectedLevel - 1];
            _previewTitle.text = map.Level.DisplayName;
            _previewArt.sprite = map.Level.Background;
            _previewArt.material = map.Level.MapUiMaterial;
            _preview.SetActive(true);
        }

        public void CloseMapPreview() => _preview.SetActive(false);
        private void LateUpdate() => _ui?.Fit();
        private void OnDestroy() => _ui?.Dispose();
    }
}
