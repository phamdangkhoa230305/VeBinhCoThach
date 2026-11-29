using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    public sealed class CampaignMapScreen : MonoBehaviour
    {
        [SerializeField] private CastleUiAssets _assets;
        private CastleUi _ui;
        private ICampaignStore _store;
        private CampaignProgress _progress;
        private readonly Image[] _regions = new Image[4];
        private readonly Text[] _statuses = new Text[4];
        private Image _thumbnail;
        private Text _number;
        private Text _name;
        private Text _description;
        private Text _facts;
        private Text _unlock;
        private Text _progressLabel;
        private Text _enterLabel;
        private Button _enter;
        private GameObject _preview;
        private Image _previewArt;
        private Text _previewTitle;

        private static readonly string[] Descriptions =
        {
            "Giữ vững lối rừng trước đợt tấn công đầu tiên.",
            "Hai hướng tấn công giữa thung lũng băng lạnh giá.",
            "Bảo vệ ba lối tiếp cận giữa đầm lầy cổ xưa.",
            "Đối mặt đạo quân Hắc Thạch và bảo vệ thành trì."
        };
        private static readonly string[] Subtitles =
        {
            "Tuyến phòng thủ đầu tiên", "Miền tuyết trắng", "Vùng nước lặng", "Trận chiến cuối cùng"
        };
        private static readonly Color[] Accents =
        {
            new(.69f, .84f, .51f), new(.64f, .85f, .94f),
            new(.73f, .80f, .53f), new(.77f, .64f, .84f)
        };

        public static int LastSelectedLevel { get; private set; } = 1;
        public int SelectedLevel { get; private set; }
        public bool CanEnter => _progress != null && SelectedLevel <= _progress.highestUnlockedLevel;
        public CastleUiAssets Assets => _assets;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSelection() => LastSelectedLevel = 1;

        public void Configure(CastleUiAssets assets) => _assets = assets;

        private void Start()
        {
            _store ??= new LocalCampaignStore();
            _progress = _store.Load();
            _ui = new CastleUi(transform, _assets.InterfaceFont);
            Build();
            SelectLevel(Mathf.Clamp(LastSelectedLevel, 1, 4));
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
            var back = _ui.Button(stage, "Campaign home", new Rect(50, 25, 290, 55), () => SceneManager.LoadScene("MainMenu"));
            _ui.Label(back.transform, "Brand", "VỆ BINH\nCỔ THẠCH", new Rect(0, 0, 290, 55), 19, CastleUi.Gold);
            _ui.Label(stage, "Campaign subtitle", "CHIẾN DỊCH", new Rect(600, 25, 400, 23), 12, CastleUi.Gold, TextAnchor.MiddleCenter);
            _ui.Label(stage, "Campaign title", "CHỌN ẢI", new Rect(600, 51, 400, 49), 35, CastleUi.Cream, TextAnchor.MiddleCenter);
            _progressLabel = _ui.Label(stage, "Campaign progress", "", new Rect(1200, 28, 285, 46), 15, CastleUi.Cream, TextAnchor.MiddleRight);
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                var bounds = new Rect(i % 2 == 0 ? 188 : 1084, i < 2 ? 208 : 577, 328, 106);
                var button = _ui.Button(stage, "Select campaign region " + i, bounds, () => SelectLevel(index + 1));
                _regions[i] = _ui.Frame(button.transform, "Region artwork", _assets.RegionNormal, new Rect(0, 0, 328, 106), 8);
                button.targetGraphic = _regions[i];
                _ui.Label(button.transform, "Region number", (i + 1).ToString("00"), new Rect(17, 28, 55, 50), 26, Accents[i], TextAnchor.MiddleCenter);
                _ui.Label(button.transform, "Region subtitle", Subtitles[i], new Rect(88, 14, 223, 22), 11, CastleUi.Gold);
                _ui.Label(button.transform, "Region name", _assets.Maps[i].Level.DisplayName, new Rect(88, 39, 228, 31), 19, CastleUi.Cream);
                _statuses[i] = _ui.Label(button.transform, "Region status", "", new Rect(88, 76, 224, 19), 11, Accents[i], TextAnchor.MiddleRight);
            }
            var castle = _ui.Button(stage, "Open central castle", new Rect(660, 213, 280, 427), OpenCastle);
            _ui.Picture(castle.transform, "Castle caption", _assets.CastleLabel, new Rect(33, 359, 214, 71), false);
            BuildMissionPanel();
            BuildMapPreview();
        }

        private void BuildMissionPanel()
        {
            var stage = _ui.Stage;
            _ui.Frame(stage, "Campaign mission panel", _assets.MissionPanel, new Rect(32, 737, 1536, 142), 8);
            var thumbnail = _ui.Button(stage, "Preview selected map", new Rect(54, 753, 196, 109), OpenMapPreview);
            _thumbnail = _ui.Picture(thumbnail.transform, "Selected map image", null, new Rect(1, 1, 194, 107), false);
            _ui.Label(thumbnail.transform, "Preview label", "XEM BẢN ĐỒ", new Rect(0, 82, 196, 25), 10, CastleUi.Gold, TextAnchor.MiddleCenter);
            _number = _ui.Label(stage, "Selected map number", "", new Rect(275, 761, 500, 24), 13, CastleUi.Gold);
            _name = _ui.Label(stage, "Selected map name", "", new Rect(275, 790, 700, 44), 29, CastleUi.Cream);
            _description = _ui.Label(stage, "Selected map description", "", new Rect(275, 835, 700, 29), 13, CastleUi.Muted);
            _facts = _ui.Label(stage, "Selected map facts", "", new Rect(1005, 784, 218, 65), 17, CastleUi.Gold, TextAnchor.MiddleCenter);
            _enter = _ui.Button(stage, "Choose campaign mission", new Rect(1247, 768, 300, 57), EnterLevel);
            var art = _ui.Picture(_enter.transform, "Choose mission artwork", _assets.PrimaryButton, new Rect(-8, -6, 316, 75), false);
            _enter.targetGraphic = art;
            _enterLabel = _ui.Label(_enter.transform, "Choose mission label", "CHỌN ẢI", new Rect(0, 0, 300, 57), 19, new Color(.07f, .15f, .18f), TextAnchor.MiddleCenter);
            _unlock = _ui.Label(stage, "Mission unlock condition", "", new Rect(1232, 836, 330, 30), 11, CastleUi.Cream, TextAnchor.MiddleCenter);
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
            int completed = 0;
            for (int i = 0; i < 4; i++)
            {
                _regions[i].sprite = i == level - 1 ? _assets.RegionSelected : _assets.RegionNormal;
                bool conquered = _progress.Completed(i + 1);
                if (conquered)
                    completed++;
                _statuses[i].text = conquered ? "Đã chinh phục" : i < _progress.highestUnlockedLevel ? "Sẵn sàng" : "Chưa mở";
            }
            _progressLabel.text = completed + " / 4 vùng đã bảo vệ";
            var map = _assets.Maps[level - 1];
            _thumbnail.sprite = map.Level.Background;
            _thumbnail.material = map.Level.MapUiMaterial;
            _number.text = "ẢI " + level.ToString("00") + "  ·  " + map.Waves.Length + " ĐỢT";
            _name.text = map.Level.DisplayName;
            _description.text = Descriptions[level - 1];
            _facts.text = map.Level.GateCount + " LỐI QUÁI\n" + map.Level.Pads.Length + " BỆ PHÒNG THỦ";
            _enter.interactable = CanEnter;
            _enterLabel.text = CanEnter ? "CHỌN ẢI" : "CHƯA MỞ KHÓA";
            _unlock.text = CanEnter ? "Sẵn sàng bảo vệ thành trì" : "Hoàn thành " + _assets.Maps[level - 2].Level.DisplayName;
            return true;
        }

        public void OpenCastle()
        {
            if (!_preview.activeSelf)
                SceneManager.LoadScene("CastleHub");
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
