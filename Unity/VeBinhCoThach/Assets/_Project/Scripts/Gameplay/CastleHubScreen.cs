using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.AR;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Gameplay
{
    public enum CastleRoom { Hall, Heroes, Relics }

    public sealed class CastleHubScreen : MonoBehaviour
    {
        [SerializeField] private CastleUiAssets _assets;
        private CastleUi _ui;
        private ICampaignStore _store;
        private CampaignProgress _progress;
        private GameObject _home;
        private GameObject _collection;
        private Text _role;
        private Text _name;
        private Text _skill;
        private Text _description;
        private Text _unlock;
        private Image _background;
        private Image _title;
        private Text _titleText;
        private Image _infoFrame;
        private RectTransform _profile;
        private RosterIdleImage _heroDisplay;
        private AnimatedGalleryItem _relicDisplay;
        private readonly Image[] _entryFrames = new Image[4];
        private readonly RosterIdleImage[] _entryHeroes = new RosterIdleImage[4];
        private readonly AnimatedGalleryItem[] _entryRelics = new AnimatedGalleryItem[4];
        private readonly Text[] _entryNames = new Text[4];
        private readonly Text[] _entryStatus = new Text[4];
        private int _heroIndex;
        private int _relicIndex;
        private Button _arButton;
        private Text _arLabel;
        private HeroHallScreen _heroHall;

        private static readonly string[] RelicIds =
        {
            "forest-wind-seal", "siege-ember-core", "frost-blossom", "thunder-citadel-heart"
        };
        private static readonly string[] RelicNames =
        {
            "Ấn Phong Lâm", "Lõi Hỏa Thành", "Tinh Hoa Băng", "Tâm Lôi Cổ"
        };
        private static readonly string[] Roles =
        {
            "Sát thương tầm xa", "Sát thương vùng, xuyên giáp", "Khống chế, đóng băng", "Sét đánh nhiều mục tiêu"
        };
        private static readonly string[] Descriptions =
        {
            "Bay lên, mở đôi cánh gió và bắn liên tiếp 5 mũi tên trước khi đáp xuống.",
            "Tụ một quả cầu lửa trên đầu rồi ném về phía địch. Vụ nổ gây sát thương vùng và xuyên giáp.",
            "Triệu hồi gió băng xoáy 360° quanh người và đóng băng mọi kẻ địch trong tầm.",
            "Triệu hồi đám mây sét, giáng nhiều lượt sét xuống kẻ địch trong vùng mục tiêu."
        };
        private static readonly Color[] Elements =
        {
            new(.63f, .81f, .53f), new(.96f, .66f, .37f),
            new(.51f, .80f, .94f), new(.77f, .61f, .91f)
        };
        private static readonly Rect[] HeroCrops =
        {
            new(42, 23, 235, 232), new(34, 25, 200, 235),
            new(53, 23, 180, 232), new(45, 23, 210, 232)
        };

        public CastleRoom Room { get; private set; } = CastleRoom.Hall;
        public int SelectedIndex => Room == CastleRoom.Relics ? _relicIndex : _heroIndex;
        public CampaignProgress Progress => _progress;
        public CastleUiAssets Assets => _assets;
        private SelectedAnimationLibrary Library => _assets.Maps[0].SelectedAnimations;

        public void Configure(CastleUiAssets assets) => _assets = assets;

        private void OnEnable()
        {
            CloudCampaignSync.ProgressRestored += RefreshCloudProgress;
            RefreshCloudProgress();
        }
        private void OnDisable() => CloudCampaignSync.ProgressRestored -= RefreshCloudProgress;
        private void RefreshCloudProgress()
        {
            if (_store == null) return;
            _progress = _store.Load();
            if (_ui != null && Room != CastleRoom.Hall) PopulateCollection();
        }

        private void Start()
        {
            _store ??= new LocalCampaignStore();
            _progress = _store.Load();
            _ui = new CastleUi(transform, _assets.InterfaceFont);
            Build();
            ShowHall();
            if(RelicArNavigation.ConsumeReturn(out int relic))
            {OpenCollection(CastleRoom.Relics);if(relic>=0)SelectItem(relic);}
        }

        public void UseProgressStore(ICampaignStore store)
        {
            _store = store ?? throw new System.ArgumentNullException(nameof(store));
            _progress = _store.Load();
            if (_ui != null && Room != CastleRoom.Hall)
                PopulateCollection();
        }

        private void Build()
        {
            var stage = _ui.Stage;
            _background = _ui.Picture(stage, "Hall background", _assets.HallBackground, new Rect(0, 0, 1600, 900), false);
            _title = _ui.Picture(stage, "Castle title", _assets.HallTitle, new Rect(0, 136, 1600, 74));
            _title.enabled=false;
            _titleText=_ui.Label(stage,"Castle heading","Thành Cổ Thạch",new Rect(0,136,1600,80),60,CastleUi.Cream,TextAnchor.MiddleCenter);
            _titleText.font=_assets.CampaignHeadingFont!=null?_assets.CampaignHeadingFont:_assets.InterfaceFont;
            var back = _ui.Button(stage, "Back from castle", new Rect(30, 26, 54, 54), Back);
            back.targetGraphic = BattleCommandHud.Plate(back.transform, "Castle back plate", new Rect(0, 0, 54, 54));
            _ui.Label(back.transform, "Castle back arrow", "←", new Rect(0, 0, 54, 54), 32, BattleDockUi.Gold, TextAnchor.MiddleCenter).alignByGeometry = true;
            var settings = _ui.Button(stage, "Open audio settings", new Rect(1516, 26, 54, 54), GameAudio.ShowSettings);
            settings.targetGraphic = BattleCommandHud.Plate(settings.transform, "Castle settings plate", new Rect(0, 0, 54, 54));
            BattleCommandHud.Icon(settings.transform, "Settings gear", new Rect(12, 12, 30, 30), BattleHudShape.Shape.Gear);
            _home = CastleUi.Rect(stage, "Castle hall choices", new Rect(0, 0, 1600, 900)).gameObject;
            BuildHomeChoice(false, new Rect(390, 308, 350, 414), _assets.HomeHeroes);
            BuildHomeChoice(true, new Rect(860, 308, 350, 414), _assets.HomeRelics);

            _collection = CastleUi.Rect(stage, "Castle collection", new Rect(0, 0, 1600, 900)).gameObject;
            _ui.Frame(_collection.transform, "Collection list frame", _assets.CollectionList, new Rect(140, 195, 257, 455));
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                var bounds = new Rect(149, 233 + i * 99, 239, 92);
                _entryFrames[i] = _ui.Card(_collection.transform, "Collection row frame " + i, bounds, Color.white, false);
                var button = _ui.Button(_collection.transform, "Inspect castle item " + i, bounds, () => SelectItem(index));
                _entryHeroes[i] = HeroImage(button.transform, "Hero art", new Rect(9, 7, 62, 70), i);
                _entryRelics[i] = RelicImage(button.transform, "Relic art", new Rect(9, 7, 62, 70), i);
                _entryNames[i] = _ui.Label(button.transform, "Item name", "", new Rect(82, 16, 150, 30), 20, CastleUi.Cream);
                _entryStatus[i] = _ui.Label(button.transform, "Item status", "", new Rect(82, 52, 150, 28), 16, new Color(.82f,.88f,.87f));
            }
            _ui.Frame(_collection.transform, "Display frame", _assets.HeroDisplay, new Rect(445, 195, 670, 455));
            _heroDisplay = HeroImage(_collection.transform, "Selected hero", new Rect(585, 268, 390, 330), 0);
            _relicDisplay = RelicImage(_collection.transform, "Selected relic", new Rect(620, 280, 320, 300), 0);
            _infoFrame = _ui.Frame(_collection.transform, "Profile frame", _assets.HeroInfo, new Rect(1145, 265, 315, 315));
            var profile = CastleUi.Rect(_collection.transform, "Castle profile", new Rect(1150, 282, 304, 280));
            _profile = profile;
            _role = _ui.Label(profile, "Profile role", "", new Rect(0, 0, 304, 32), 18, CastleUi.Gold);
            _name = _ui.Label(profile, "Profile name", "", new Rect(0, 40, 304, 58), 34, CastleUi.Cream);
            _skill = _ui.Label(profile, "Profile skill", "", new Rect(0, 101, 266, 39), 14, CastleUi.Gold);
            _description = _ui.Label(profile, "Profile description", "", new Rect(0, 114, 304, 95), 20, new Color(.82f,.88f,.87f));
            _unlock = _ui.Label(profile, "Profile unlock", "", new Rect(0, 238, 304, 34), 18, CastleUi.Gold);
            _arButton=_ui.Button(_collection.transform,"Open relic AR",new Rect(630,690,300,68),
                ()=>{if(Room==CastleRoom.Relics && _progress.OwnsRelic(_relicIndex))RelicArNavigation.Open(_relicIndex);});
            var arArt=_ui.Picture(_arButton.transform,"AR action artwork",_assets.PrimaryButton,new Rect(0,0,300,68),false);
            _arButton.targetGraphic=arArt;
            _arLabel=_ui.Label(_arButton.transform,"AR action label","Xem cổ vật AR",new Rect(0,0,300,68),24,new Color(.09f,.19f,.22f),TextAnchor.MiddleCenter);
            var heroRoom=CastleUi.Rect(stage,"Approved hero hall",new Rect(0,0,1600,900));
            _heroHall=heroRoom.gameObject.AddComponent<HeroHallScreen>();
            _heroHall.Build(_ui,_assets,index=>_heroIndex=index);
            _heroHall.gameObject.SetActive(false);
            // The existing navigation remains above the hall's background shade.
            back.transform.SetAsLastSibling();settings.transform.SetAsLastSibling();
        }

        private RosterIdleImage HeroImage(Transform parent, string name, Rect bounds, int index)
        {
            var image = _ui.Picture(parent, name, null, bounds);
            var player = image.gameObject.AddComponent<RosterIdleImage>();
            player.Configure(Library.Clip(DefenderRoster.Id((DefenderKind)index) + "_idle"), HeroCrops[index]);
            return player;
        }

        private AnimatedGalleryItem RelicImage(Transform parent, string name, Rect bounds, int index)
        {
            var image = _ui.Picture(parent, name, null, bounds);
            var player = image.gameObject.AddComponent<AnimatedGalleryItem>();
            player.Configure(Library.Clip("relic_" + RelicIds[index]));
            return player;
        }

        private void BuildHomeChoice(bool relics, Rect bounds, Sprite frame)
        {
            var button = _ui.Button(_home.transform, relics ? "Open castle relics" : "Open castle heroes", bounds,
                () => OpenCollection(relics ? CastleRoom.Relics : CastleRoom.Heroes));
            var art = _ui.Frame(button.transform, "Choice artwork", frame, new Rect(0, 0, bounds.width, bounds.height));
            button.targetGraphic = art;
            if (relics)
            {
                RelicImage(button.transform, "Ember relic", new Rect(20, 91, 95, 170), 1);
                RelicImage(button.transform, "Wind relic", new Rect(112, 67, 128, 205), 0);
                RelicImage(button.transform, "Frost relic", new Rect(241, 91, 92, 170), 2);
            }
            else
            {
                HeroImage(button.transform, "Archer home art", new Rect(10, 67, 180, 225), 0);
                HeroImage(button.transform, "Frost home art", new Rect(164, 82, 175, 212), 2);
            }
            _ui.Label(button.transform, "Choice title", relics ? "Cổ vật" : "Nhân vật",
                new Rect(20, 323, 310, 48), 32, CastleUi.Cream, TextAnchor.MiddleCenter);
            _ui.Label(button.transform, "Choice caption", relics ? "Phần thưởng từ bốn vùng đất" : "Vai trò và kỹ năng của vệ binh",
                new Rect(12, 371, 326, 32), 17, new Color(.82f,.88f,.87f), TextAnchor.MiddleCenter);
        }

        public void OpenCollection(CastleRoom room)
        {
            if (_ui == null || room == CastleRoom.Hall)
                return;
            Room = room;
            _home.SetActive(false);
            bool heroes=room==CastleRoom.Heroes;
            _collection.SetActive(!heroes);
            _heroHall.gameObject.SetActive(heroes);
            _title.gameObject.SetActive(!heroes);
            _titleText.gameObject.SetActive(!heroes);
            _background.sprite = _assets.CollectionBackground;
            _title.sprite = room == CastleRoom.Heroes ? _assets.HeroesTitle : _assets.RelicsTitle;
            _title.rectTransform.anchoredPosition = new Vector2(800, -135);
            _titleText.text=room==CastleRoom.Relics?"Kho Cổ Vật":"Sảnh Vệ Binh";
            _titleText.rectTransform.anchoredPosition=new Vector2(0,-98);
            PopulateCollection();
        }

        private void PopulateCollection()
        {
            bool heroes = Room == CastleRoom.Heroes;
            if(heroes){_heroHall.SelectHero(_heroIndex);return;}
            for (int i = 0; i < 4; i++)
            {
                bool available = heroes ? i < _progress.highestUnlockedLevel : _progress.OwnsRelic(i);
                _entryHeroes[i].gameObject.SetActive(heroes);
                _entryRelics[i].gameObject.SetActive(!heroes);
                _entryNames[i].text = heroes ? DefenderRoster.Name((DefenderKind)i) : RelicNames[i];
                _entryStatus[i].text = heroes
                    ? (available ? "Đã mở" : "Mở sau ải " + i.ToString("00"))
                    : (available ? "Đã thu thập" : "Phần thưởng ải " + (i + 1).ToString("00"));
                _entryStatus[i].color = available ? new Color(.80f,.90f,.72f) : new Color(.82f,.88f,.87f);
            }
            _heroDisplay.gameObject.SetActive(heroes);
            _relicDisplay.gameObject.SetActive(!heroes);
            SelectItem(SelectedIndex);
        }

        public bool SelectItem(int index)
        {
            if (_ui == null || Room == CastleRoom.Hall || index < 0 || index >= 4)
                return false;
            if(Room==CastleRoom.Heroes)return _heroHall.SelectHero(index);
            bool heroes = Room == CastleRoom.Heroes;
            _arButton.gameObject.SetActive(!heroes);
            _arButton.interactable=!heroes && _progress.OwnsRelic(index);
            _arLabel.text=_arButton.interactable?"Xem cổ vật AR":"Vượt ải để mở AR";
            _infoFrame.sprite = heroes ? _assets.HeroInfo : _assets.RelicInfo;
            _infoFrame.rectTransform.sizeDelta = new Vector2(heroes ? 359 : 395, heroes ? 359 : 390);
            _profile.anchoredPosition = new Vector2(1154, heroes ? -290 : -300);
            _unlock.rectTransform.anchoredPosition = new Vector2(0, -228);
            if (heroes)
                _heroIndex = index;
            else
                _relicIndex = index;
            for (int i = 0; i < 4; i++)
                _ui.PaintCard(_entryFrames[i], Elements[i], i == index);
            _role.text = heroes ? Roles[index] : "Phần thưởng ải " + (index + 1).ToString("00");
            _role.color = Elements[index];
            _name.text = heroes ? DefenderRoster.Name((DefenderKind)index) : RelicNames[index];
            _skill.gameObject.SetActive(heroes);
            _skill.text = heroes ? DefenderRoster.Skill((DefenderKind)index) : "";
            _description.text = heroes ? Descriptions[index] : "Nhận sau khi chiến thắng " + _assets.Maps[index].Level.DisplayName + ".";
            _description.rectTransform.anchoredPosition = new Vector2(0, heroes ? -143 : -114);
            _unlock.text = heroes
                ? (index < _progress.highestUnlockedLevel ? (index == 0 ? "Nhân vật khởi đầu" : "Đã mở khóa") : "Mở khóa khi vượt " + _assets.Maps[index - 1].Level.DisplayName)
                : (_progress.OwnsRelic(index) ? "Đã thu thập" : "Chưa thu thập");
            if (heroes)
                _heroDisplay.Configure(Library.Clip(DefenderRoster.Id((DefenderKind)index) + "_idle"), HeroCrops[index]);
            else
                _relicDisplay.Configure(Library.Clip("relic_" + RelicIds[index]));
            return true;
        }

        public void Back()
        {
            if (Room == CastleRoom.Hall)
                SceneManager.LoadScene("LevelSelect");
            else
                ShowHall();
        }

        private void ShowHall()
        {
            Room = CastleRoom.Hall;
            _home.SetActive(true);
            _collection.SetActive(false);
            _heroHall.gameObject.SetActive(false);
            _title.gameObject.SetActive(true);
            _titleText.gameObject.SetActive(true);
            _titleText.text="Thành Cổ Thạch";
            _titleText.rectTransform.anchoredPosition=new Vector2(0,-136);
            _background.sprite = _assets.HallBackground;
            _title.sprite = _assets.HallTitle;
            _title.rectTransform.anchoredPosition = new Vector2(800, -173);
        }

        private void LateUpdate() => _ui?.Fit();
        private void OnDestroy() => _ui?.Dispose();
    }
}
