using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Integration;
namespace VeBinhCoThach.Gameplay
{
    public sealed class HeroSelectionScreen : MonoBehaviour
    {
        [SerializeField] private BattleSettings[] _maps;
        [SerializeField] private Font _font;
        [SerializeField] private Font _headingFont;
        [SerializeField] private Sprite _world;
        private ICampaignStore _store;
        private CampaignProgress _progress;
        private HeroSelectionModel _model;
        private RectTransform _safe,_frame;
        private Vector2 _fit;
        private bool _built;
        private int _heroFocus=-1,_enemyFocus;
        private readonly RosterIdleImage[] _slotPlayers=new RosterIdleImage[4];
        private readonly GameObject[] _slotEmpty=new GameObject[4],_slotOccupied=new GameObject[4];
        private readonly Text[] _slotNames = new Text[4];
        private RawImage _backdrop;
        private const float CentreWidth = 1200, CardWidth = 282, CardPitch = 294, Inset = 18;
        private readonly RosterSkin _skin = new();
        private List<EnemyIntel> _enemies;
        private BattleHudShape _goldIcon;
        private readonly List<Sprite> _temporarySprites=new List<Sprite>();
        private readonly Dictionary<string,Sprite> _enemyIcons=new Dictionary<string,Sprite>();
        private Text _mapTitle,_gold,_hint;
        private readonly Text[] _missionStats = new Text[3];
        private Image _mapArt;private RectTransform _enemyRow;
        private readonly Image[] _heroFrames=new Image[4],_heroArts=new Image[4],_slots=new Image[4],_slotFrames=new Image[4],_slotLights=new Image[4];
        private readonly Text[] _heroToggleLabels = new Text[4];
        private readonly GameObject[] _rosterSpaces = new GameObject[4];
        private readonly Button[] _heroToggles=new Button[4];private readonly List<Button> _enemyButtons=new List<Button>();
        private Button _enter;
        private GameObject _modal;private Image _modalArt;private Text _modalName,_modalArrival;
        private readonly Text[] _modalStats = new Text[3];
        private readonly RosterIdleImage[] _counterPortraits = new RosterIdleImage[3];
        private readonly Button[] _counterButtons=new Button[3];private readonly Text[] _counterTexts=new Text[3];
        private static readonly Color Panel=new Color(.08f,.18f,.22f,.98f),Gold=new Color(.93f,.82f,.58f),Ink=new Color(.055f,.13f,.16f),Cream=new Color(.98f,.96f,.88f),Muted=new Color(.76f,.83f,.80f);
        private static readonly Color Edge=new Color(.55f,.62f,.58f,.28f),WarmEdge=new Color(.74f,.65f,.44f,.40f),ButtonFill=new Color(.13f,.26f,.28f);
        private static readonly Color[] Elements={new(.62f,.78f,.61f),new(.93f,.64f,.38f),new(.53f,.83f,.96f),new(.74f,.62f,.91f)};
        public HeroSelectionModel Model=>_model;
        public IReadOnlyList<EnemyIntel> Enemies=>_enemies;
        public int FocusedHero=>_heroFocus;
        public int FocusedEnemy=>_enemyFocus;
        public bool EnemyDetailsVisible=>_modal!=null&&_modal.activeSelf;
        public void Configure(BattleSettings[] maps,Font font,Sprite world){_maps=maps;_font=font;_world=world;}
        private void OnEnable(){CloudCampaignSync.ProgressRestored+=RefreshCloudProgress;RefreshCloudProgress();}
        private void OnDisable()=>CloudCampaignSync.ProgressRestored-=RefreshCloudProgress;
        private void RefreshCloudProgress()
        {
            if(_store==null)return;
            _progress=_store.Load();
            if(!_built||_model==null)return;
            // Cloud merge must reveal new guardians without resetting the current squad/order.
            _model.RefreshProgress(_progress);
            if(_heroFocus>=0&&!_model.Unlocked(_heroFocus))_heroFocus=-1;
            RefreshHeroes();
            if(EnemyDetailsVisible)OpenEnemyInfo();
        }
        private void Start()
        {
            _store=_store??new LocalCampaignStore();_progress=_store.Load();BuildView();
            int level=Mathf.Clamp(CampaignLoadout.RequestedLevel,1,Mathf.Clamp(_progress.highestUnlockedLevel,1,4));SelectLevel(level);
        }
        public void UseProgressStore(ICampaignStore store)
        { _store=store??throw new ArgumentNullException(nameof(store));_progress=store.Load();if(_built)SelectLevel(Mathf.Clamp(CampaignLoadout.RequestedLevel,1,_progress.highestUnlockedLevel)); }
        public bool SelectLevel(int level)
        {
            if(!_built||level<1||level>4||level>_progress.highestUnlockedLevel)return false;
            _model=new HeroSelectionModel(level,_progress);_heroFocus=-1;var c=_maps[level-1];
            _enemies=EnemyIntel.For(c);_enemyFocus=0;for(int i=0;i<_enemies.Count;i++)if(_enemies[i].Stats.IsBoss||_enemies[i].Stats.IsFlying||_enemies[i].Stats.ArmorReduction>=.5f)_enemyFocus=i;
            _mapTitle.text=$"Ải {level:00} · {c.Level.DisplayName}";
            _mapArt.sprite=c.Level.Background;
            _mapArt.material=c.Level.MapUiMaterial;
            var backdropArt=c.Level.Background!=null?c.Level.Background:_world;
            _backdrop.texture=backdropArt!=null?_skin.Backdrop(backdropArt.texture):null;
            _missionStats[0].text=c.Waves.Length.ToString();
            _missionStats[1].text=c.Level.GateCount.ToString();
            _missionStats[2].text=c.Level.Pads.Length.ToString();
            _gold.text=c.StartingGold.ToString();
            // Center the icon and amount together for every map.
            float goldLeft=(320f-18f-8f-_gold.preferredWidth)*.5f;
            _goldIcon.rectTransform.anchoredPosition=new Vector2(goldLeft,-640);
            _gold.rectTransform.anchoredPosition=new Vector2(goldLeft+26,-627);
            BuildEnemies();RefreshHeroes();return true;
        }
        public bool ToggleHero(int index){if((_modal!=null&&_modal.activeSelf)||_model==null||!_model.Toggle(index))return false;_heroFocus=_model.Selected(index)?index:_heroFocus==index?-1:_heroFocus;RefreshHeroes();return true;}
        public void FocusHero(int index){if(index<0||index>3)return;_heroFocus=index;RefreshHeroes();}
        public void FocusEnemy(int index){if(index<0||index>=_enemies.Count)return;_enemyFocus=index;RefreshHeroes();}
        public bool EnterBattle()
        {if((_modal!=null&&_modal.activeSelf)||!CampaignLoadout.Confirm(_model))return false;Time.timeScale=1;SceneManager.LoadScene(CampaignRules.SceneName(_model.Level));return true;}
        private void Back(){CampaignLoadout.Reset();SceneManager.LoadScene("LevelSelect");}
        private void LateUpdate()
        {if(_safe==null)return;var size=_safe.rect.size;if(size==_fit)return;_fit=size;_frame.localScale=Vector3.one*Mathf.Min(size.x/1600,size.y/900);}
        private static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        private RectTransform Rect(Transform parent,string name,Rect r)
        {var go=new GameObject(name,typeof(RectTransform));var t=go.GetComponent<RectTransform>();t.SetParent(parent,false);t.anchorMin=t.anchorMax=t.pivot=new Vector2(0,1);t.anchoredPosition=new Vector2(r.x,-r.y);t.sizeDelta=r.size;return t;}
        private Image Box(Transform parent,string name,Rect r,Color color,bool border=false)
        {
            var image=Rect(parent,name,r).gameObject.AddComponent<Image>();
            image.color=color;
            image.raycastTarget=false;
            if(border)_skin.Paint(image,color,Edge);
            return image;
        }
        private void Rule(Transform parent,float x,float y,float width)
        {Box(parent,"Divider",R(x,y,width,1),new Color(.72f,.72f,.59f,.18f));}
        private Text TextAt(Transform parent,string name,string text,Rect r,int size,Color color,TextAnchor align=TextAnchor.UpperLeft)
        {size=size<14?14:size<=18?size+2:size;r.height=Mathf.Max(r.height,Mathf.Ceil(size*1.45f));var t=Rect(parent,name,r);var textView=t.gameObject.AddComponent<Text>();textView.font=_font;textView.fontSize=size;textView.text=text.Normalize(System.Text.NormalizationForm.FormC);textView.color=color;textView.alignment=align;textView.raycastTarget=false;textView.horizontalOverflow=HorizontalWrapMode.Wrap;textView.verticalOverflow=VerticalWrapMode.Truncate;return textView;}
        private Button ButtonAt(Transform parent,string name,string label,Rect r,Action action,bool primary=false)
        {var image=Box(parent,name,r,Color.white);_skin.Paint(image,primary?Gold:ButtonFill,primary?new Color(1,.9f,.68f,.95f):Edge);image.raycastTarget=true;var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;var colors=b.colors;colors.highlightedColor=new Color(1.1f,1.1f,1.05f);colors.selectedColor=colors.highlightedColor;colors.disabledColor=new Color(.52f,.60f,.60f,.55f);b.colors=colors;if(action!=null)b.onClick.AddListener(()=>action());TextAt(image.transform,"Label",label,R(5,2,r.width-10,r.height-4),primary?19:14,primary?Ink:Cream,TextAnchor.MiddleCenter);return b;}
        private Button SmallControl(string name, Rect bounds, Action action)
        {
            var root = Rect(_frame, name, bounds);
            var plate = BattleCommandHud.Plate(root, name + " plate", R(0, 0, 54, 54));
            plate.raycastTarget = true;
            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = plate;
            button.onClick.AddListener(() => action());
            root.gameObject.AddComponent<UiAudioFeedback>();
            return button;
        }
        private Image Picture(Transform parent,string name,Sprite sprite,Rect r)
        {var image=Box(parent,name,r,Color.white);image.sprite=sprite;image.preserveAspect=true;var t=image.rectTransform;t.pivot=Vector2.one*.5f;t.anchoredPosition+=new Vector2(r.width,-r.height)*.5f;return image;}
        private SelectedAnimationLibrary Library=>_maps[0].SelectedAnimations;
        private Sprite EnemyPicture(EnemyStats e)
        {
            if(_enemyIcons.TryGetValue(e.Id,out var result))return result;
            var f=Library.Clip(e.Id+"_move").Frames[0];int[] bounds=e.Id=="slime"?new[]{74,151,246,281}:e.Id=="wolf"?new[]{77,140,249,283}:e.Id=="tortoise"?new[]{72,141,248,281}:e.Id=="beetle"?new[]{69,145,251,281}:e.Id=="bat"?new[]{76,109,244,281}:new[]{73,128,247,281};
            var r=f.rect;r=new Rect(r.x+bounds[0],r.y+r.height-bounds[3],bounds[2]-bounds[0],bounds[3]-bounds[1]);
            result=Sprite.Create(f.texture,r,new Vector2(.5f,.5f),140,0,SpriteMeshType.FullRect);result.name="Scout "+e.Id;_temporarySprites.Add(result);_enemyIcons[e.Id]=result;return result;
        }
        private void BuildMissionPanel()
        {
            var surface=Box(_frame,"Mission panel",R(30,116,320,682),Panel,true);
            var mission=surface.transform;
            _mapTitle=TextAt(mission,"Map title","",R(14,12,292,50),25,Cream,TextAnchor.MiddleCenter);
            if (_headingFont != null) _mapTitle.font = _headingFont;
            _mapTitle.resizeTextForBestFit=true;
            _mapTitle.resizeTextMinSize=18;
            _mapTitle.resizeTextMaxSize=25;

            Box(mission,"Map inset",R(18,75,284,144),Gold,true);
            _mapArt=Picture(mission,"Map",null,R(20,77,280,140));

            Rule(mission,18,241,284);
            string[] statLabels={"Đợt quái","Cổng","Bệ đặt"};
            float columnWidth=284f/statLabels.Length;
            for(int i=0;i<statLabels.Length;i++)
            {
                float x=18+i*columnWidth;
                if(i>0)
                    Box(mission,"Stat divider",R(Mathf.Round(x)-1,252,2,52),new Color(.78f,.70f,.49f,.8f));
                TextAt(mission,statLabels[i],statLabels[i],R(x,245,columnWidth,30),16,Muted,TextAnchor.MiddleCenter);
                _missionStats[i]=TextAt(mission,"Value "+statLabels[i],"",R(x,275,columnWidth,37),23,Cream,TextAnchor.MiddleCenter);
            }
            Rule(mission,18,316,284);
            TextAt(mission,"Scouting help","Trinh sát trước trận",R(18,333,284,36),19,Gold,TextAnchor.MiddleCenter);
            _hint=TextAt(mission,"Mission tip","",R(20,384,280,185),17,Muted);

            Rule(mission,18,579,284);
            TextAt(mission,"Gold caption","Vàng khởi đầu",R(18,592,284,31),19,Gold,TextAnchor.MiddleCenter);
            _goldIcon=BattleCommandHud.Icon(mission,"Currency",R(0,640,18,14),BattleHudShape.Shape.Diamond);
            _gold=TextAt(mission,"Starting gold","",R(0,627,140,40),26,Gold,TextAnchor.MiddleLeft);
        }

        private void BuildView()
        {
            var bg=Rect(transform,"World backdrop",R(0,0,1600,900));
            bg.anchorMin=Vector2.zero;bg.anchorMax=Vector2.one;bg.offsetMin=bg.offsetMax=Vector2.zero;
            _backdrop=bg.gameObject.AddComponent<RawImage>();
            _backdrop.raycastTarget=false;
            _safe=Rect(transform,"Safe area",R(0,0,1600,900));_safe.anchorMin=Vector2.zero;_safe.anchorMax=Vector2.one;_safe.offsetMin=_safe.offsetMax=Vector2.zero;_safe.gameObject.AddComponent<BattleSafeArea>();
            _frame=Rect(_safe,"Selection stage",R(0,0,1600,900));_frame.anchorMin=_frame.anchorMax=_frame.pivot=new Vector2(.5f,.5f);_frame.anchoredPosition=Vector2.zero;
            var back = SmallControl("Back to campaign", R(30,26,54,54), Back);
            TextAt(back.transform,"Roster back arrow","←",R(0,0,54,54),32,BattleDockUi.Gold,TextAnchor.MiddleCenter).alignByGeometry=true;
            var settings = SmallControl("Open audio settings", R(1516,26,54,54), GameAudio.ShowSettings);
            BattleCommandHud.Icon(settings.transform,"Settings gear",R(12,12,30,30),BattleHudShape.Shape.Gear);
            var steps = Box(_frame, "Selection steps", R(440,24,720,60), Panel, true).transform;
            BuildStep(steps, "Choose stage", 1, "Chọn ải", 76);
            BuildStep(steps, "Choose squad", 2, "Đội hình", 282);
            BuildStep(steps, "Defend castle", 3, "Phòng thủ", 492);
            BuildMissionPanel();
            var centre = Rect(_frame,"Heroes and enemies",R(370,116,CentreWidth,682));
            BuildFormation(centre);
            var scouting = Box(centre,"Enemy scouting",R(0,250,CentreWidth,90),Panel,true).transform;
            TextAt(scouting,"Enemy heading","Quái",R(10,0,75,90),20,Gold,TextAnchor.MiddleCenter);
            _enemyRow = Rect(scouting,"Enemy row",R(86,8,CentreWidth-102,74));
            BuildRoster(centre);
            _enter=ButtonAt(_frame,"Enter battle","Vào trận",R(650,821,300,58),()=>EnterBattle(),true);
            BuildModal();_built=true;
        }
        private void BuildStep(Transform parent, string name, int number, string label, float x)
        {
            bool active = number == 2;
            var badge = BattleCommandHud.Plate(parent, name+" badge", R(x,13,34,34));
            badge.Radius = 17;
            badge.Border = active ? Gold : Muted;
            badge.color = active ? Gold : Ink;
            TextAt(badge.transform,"Number",number.ToString(),R(0,0,34,34),18,active ? Ink : Cream,TextAnchor.MiddleCenter);
            TextAt(parent,name,label,R(x+46,3,140,54),22,active ? Gold : Muted,TextAnchor.MiddleLeft);
        }

        private void BuildFormation(Transform centre)
        {
            var team = Box(centre,"Chosen squad",R(0,0,CentreWidth,234),Panel,true).transform;
            TextAt(team,"Team title","Đội hình",R(0,4,CentreWidth,44),22,Gold,TextAnchor.MiddleCenter);
            for (int i=0; i<4; i++)
            {
                int slot = i;
                _slotFrames[i] = Box(team,"Team slot "+i,R(Inset+i*CardPitch,54,CardWidth,164),Panel);
                var box = _slotFrames[i].transform;
                var empty = Rect(box,"Empty slot",R(0,0,CardWidth,164));
                _slotEmpty[i] = empty.gameObject;
                TextAt(empty,"Empty symbol","+",R(0,0,CardWidth,164),38,Muted,TextAnchor.MiddleCenter);

                var occupied = Rect(box,"Selected hero",R(0,0,CardWidth,164));
                _slotOccupied[i] = occupied.gameObject;
                _slotLights[i] = Box(occupied,"Elemental light",R(22,6,CardWidth-44,130),Color.clear);
                _slots[i] = Picture(occupied,"Selected idle art",null,R(20,2,CardWidth-40,126));
                _slotPlayers[i] = _slots[i].gameObject.AddComponent<RosterIdleImage>();
                _slotNames[i] = TextAt(occupied,"Selected hero name","",R(8,122,CardWidth-16,40),20,Cream,TextAnchor.MiddleCenter);
                var remove = ButtonAt(occupied,"Remove hero "+i,"",R(CardWidth-39,7,32,32),()=>RemoveSlot(slot));
                _skin.Paint(remove.GetComponent<Image>(),Ink,Gold);
                var cross = BattleCommandHud.Icon(remove.transform,"Remove cross",R(4,4,24,24),BattleHudShape.Shape.Close);
                cross.color = Cream;
                cross.Stroke = 2;
            }
        }

        private void BuildRoster(Transform centre)
        {
            var roster = Box(centre,"Guardian roster",R(0,356,CentreWidth,326),Panel,true).transform;
            TextAt(roster,"Hero heading","Vệ binh",R(0,4,CentreWidth,44),22,Gold,TextAnchor.MiddleCenter);
            for (int i=0; i<4; i++)
                _rosterSpaces[i]=Box(roster,"Roster space "+i,R(Inset+i*CardPitch,54,CardWidth,256),Ink,true).gameObject;
            for (int i=0; i<4; i++)
            {
                int hero = i;
                var kind = (DefenderKind)i;
                var card = Box(roster,"Hero "+DefenderRoster.Id(kind),R(Inset+i*CardPitch,54,CardWidth,256),Panel);
                _heroFrames[i] = card;
                Color element = Elements[i];
                _skin.Light(Box(card.transform,"Elemental light",R(18,4,CardWidth-36,180),Color.clear),
                    new Color(element.r,element.g,element.b,.28f));
                var art = ButtonAt(card.transform,"Inspect "+i,"",R(8,4,CardWidth-16,157),()=>FocusHero(hero));
                art.GetComponent<Image>().color=Color.clear;
                _heroArts[i]=Picture(art.transform,"Idle art",null,R(0,0,CardWidth-16,157));
                _heroArts[i].gameObject.AddComponent<RosterIdleImage>().Configure(Library.Clip(DefenderRoster.Id(kind)+"_idle"));
                TextAt(card.transform,"Name",DefenderRoster.Name(kind),R(5,160,CardWidth-10,36),22,Cream,TextAnchor.MiddleCenter);
                _heroToggles[i]=ButtonAt(card.transform,"Toggle hero "+i,"Chọn",R(9,201,CardWidth-18,46),()=>ToggleHero(hero));
                _heroToggleLabels[i]=_heroToggles[i].GetComponentInChildren<Text>();
                _heroToggleLabels[i].fontSize=20;
            }
        }

        private void BuildEnemies()
        {
            foreach (Transform child in _enemyRow)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            _enemyButtons.Clear();
            const float gap = 8;
            float width = (_enemyRow.rect.width-gap*(_enemies.Count-1))/_enemies.Count;
            bool compact = _enemies.Count > 4;
            for (int i=0; i<_enemies.Count; i++)
            {
                int index=i;
                var enemy=_enemies[i];
                var button=ButtonAt(_enemyRow,"Enemy "+(enemy.Stats.IsBoss?"boss":enemy.Stats.Id),"",
                    R(i*(width+gap),0,width,74),()=>{FocusEnemy(index);OpenEnemyInfo();});
                string name=enemy.Stats.Id=="slime"&&!enemy.Stats.IsBoss?"Slime":enemy.Name;
                var portrait = compact ? R((width-48)/2,2,48,32) : R(width/2-110,9,76,56);
                var label = compact ? R(2,32,width-4,40) : R(width/2-22,0,width/2+16,74);
                Picture(button.transform,"Enemy portrait",EnemyPicture(enemy.Stats),portrait);
                TextAt(button.transform,"Enemy name",name,label,compact?14:20,Cream,compact?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft);
                _enemyButtons.Add(button);
            }
        }
        private void RefreshHeroes()
        {
            var enemy = _enemies[_enemyFocus];
            int waiting = 0,unlockedCount=0;
            for (int i=0; i<4; i++)
            {
                bool chosen = _model.Selected(i), unlocked = _model.Unlocked(i);
                bool visible=unlocked&&!chosen;
                if(unlocked)unlockedCount++;
                _heroFrames[i].gameObject.SetActive(visible);
                if (visible)
                    _heroFrames[i].rectTransform.anchoredPosition = new Vector2(Inset+waiting++*CardPitch,-54);
                _skin.Paint(_heroFrames[i],unlocked ? new Color(.10f,.22f,.26f) : Panel,i==_heroFocus ? Gold : Edge);
                _heroArts[i].color=Color.white;
                _heroToggles[i].interactable=unlocked;
                _heroToggleLabels[i].text="Chọn";
            }
            for(int i=0;i<_rosterSpaces.Length;i++)_rosterSpaces[i].SetActive(i<unlockedCount);
            int slot=_model.SelectionOrder.Count;
            for(int i=0;i<4;i++)
            {
                bool occupied=i<slot;
                _slotEmpty[i].SetActive(!occupied);
                _slotOccupied[i].SetActive(occupied);
                if(!occupied)
                {
                    _skin.Paint(_slotFrames[i],new Color(.064f,.16f,.20f),new Color(.43f,.62f,.65f,.59f),true);
                    _slotPlayers[i].Clear();
                    continue;
                }
                int hero=_model.SelectionOrder[i];
                Color element=Elements[hero];
                _skin.Paint(_slotFrames[i],new Color(.10f,.22f,.25f),hero==_heroFocus ? Gold : new Color(element.r,element.g,element.b,.55f));
                _skin.Light(_slotLights[i],new Color(element.r,element.g,element.b,.28f));
                _slotPlayers[i].Configure(Library.Clip(DefenderRoster.Id((DefenderKind)hero)+"_idle"));
                _slotNames[i].text=DefenderRoster.Name((DefenderKind)hero);
            }
            for(int i=0;i<_enemyButtons.Count;i++)
                _skin.Paint(_enemyButtons[i].GetComponent<Image>(),i==_enemyFocus?new Color(.13f,.21f,.24f):Ink,
                    i==_enemyFocus?new Color(.86f,.74f,.48f,.91f):Edge);
            int sentenceEnd=enemy.Advice.IndexOf(". ",StringComparison.Ordinal);
            _hint.text=sentenceEnd<0?enemy.Advice:enemy.Advice.Substring(0,sentenceEnd+1)+"\n\n"+enemy.Advice.Substring(sentenceEnd+2);
            _enter.interactable=_model.CanEnter;
        }
        private void RemoveSlot(int slot){if(slot<_model.SelectionOrder.Count)ToggleHero(_model.SelectionOrder[slot]);}
        private void BuildModal()
        {
            var overlay=Box(_frame,"Enemy details overlay",R(0,0,1600,900),new Color(.015f,.045f,.065f,.76f));
            overlay.raycastTarget=true;
            _modal=overlay.gameObject;
            var surface=BattleCommandHud.Plate(overlay.transform,"Enemy dossier",R(500,60,600,780));
            RoyalDialogFrame.Decorate(surface,"Dossier","TRINH SÁT TRƯỚC TRẬN",_headingFont!=null?_headingFont:_font,26);
            var panel=surface.transform;
            var close=ButtonAt(panel,"Close enemy info","",R(541,20,36,36),CloseEnemyInfo);
            var cross=BattleCommandHud.Icon(close.transform,"Close cross",R(4,4,28,28),BattleHudShape.Shape.Close);
            cross.color=Cream;
            cross.Stroke=2;

            var medallion=BattleCommandHud.Plate(panel,"Enemy medallion",R(235,191,130,130));
            medallion.Radius=65;
            medallion.Stroke=1;
            medallion.Border=new Color(.64f,.57f,.38f,.8f);
            medallion.color=Ink;
            _modalArt=Picture(panel,"Dossier portrait",null,R(241,197,118,118));
            _modalName=TextAt(panel,"Dossier name","",R(30,332,540,54),30,Cream,TextAnchor.MiddleCenter);
            if(_headingFont!=null)_modalName.font=_headingFont;
            Rule(panel,34,403,532);
            string[] labels={"Máu","Giáp","Tốc độ"};
            float width=532f/3;
            for(int i=0;i<3;i++)
            {
                float x=34+i*width;
                if(i>0)Box(panel,"Dossier stat divider",R(Mathf.Round(x)-1,418,2,62),WarmEdge);
                TextAt(panel,"Dossier "+labels[i],labels[i],R(x,414,width,31),18,Muted,TextAnchor.MiddleCenter);
                _modalStats[i]=TextAt(panel,"Dossier value "+i,"",R(x,443,width,47),32,Gold,TextAnchor.MiddleCenter);
            }
            Rule(panel,34,506,532);
            var arrival=Rect(panel,"Dossier arrival",R(80,531,440,40));
            BattleCommandHud.Icon(arrival,"First wave flag",R(0,10,20,20),BattleHudShape.Shape.Flag);
            _modalArrival=TextAt(arrival,"First wave","",R(33,0,407,40),20,Muted,TextAnchor.MiddleLeft);
            TextAt(panel,"Counter heading","TƯỚNG PHÙ HỢP",R(34,606,532,36),20,Gold,TextAnchor.MiddleCenter);
            for(int i=0;i<3;i++)
            {
                int index=i;
                var button=ButtonAt(panel,"Counter hero "+i,"",R(34,664,260,86),()=>InspectCounter(index));
                _counterButtons[i]=button;
                var portrait=Picture(button.transform,"Counter portrait",null,R(7,7,72,72));
                _counterPortraits[i]=portrait.gameObject.AddComponent<RosterIdleImage>();
                _counterTexts[i]=TextAt(button.transform,"Counter name","",R(85,7,166,72),20,Cream,TextAnchor.MiddleLeft);
            }
            _modal.SetActive(false);
        }
        private readonly int[] _counterIds=new int[3];
        public void OpenEnemyInfo()
        {
            var enemy=_enemies[_enemyFocus];
            _modalArt.sprite=EnemyPicture(enemy.Stats);
            _modalName.text=enemy.Name;
            _modalStats[0].text=enemy.Stats.Health.ToString();
            _modalStats[1].text=Mathf.RoundToInt(enemy.Stats.ArmorReduction*100)+"%";
            _modalStats[2].text=enemy.Stats.Speed.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture).Replace('.',',');
            _modalArrival.text="Xuất hiện từ đợt "+enemy.FirstWave+" / "+_maps[_model.Level-1].Waves.Length;
            float arrivalWidth=33+_modalArrival.preferredWidth;
            _modalArrival.transform.parent.GetComponent<RectTransform>().anchoredPosition=new Vector2((600-arrivalWidth)*.5f,-531);
            int count=0;
            for(int i=0;i<4;i++)
                if((enemy.CounterMask&(1<<i))!=0)_counterIds[count++]=i;
            float width=(532-12*(count-1))/count;
            for(int i=0;i<3;i++)
            {
                _counterButtons[i].gameObject.SetActive(i<count);
                if(i>=count)continue;
                int hero=_counterIds[i];
                var button=_counterButtons[i];
                var bounds=(RectTransform)button.transform;
                bounds.anchoredPosition=new Vector2(34+i*(width+12),-664);
                bounds.sizeDelta=new Vector2(width,86);
                _skin.Paint(button.GetComponent<Image>(),ButtonFill,Edge);
                button.interactable=_model.Unlocked(hero);
                _counterPortraits[i].Configure(Library.Clip(DefenderRoster.Id((DefenderKind)hero)+"_idle"));
                _counterTexts[i].text=DefenderRoster.Name((DefenderKind)hero);
                _counterTexts[i].rectTransform.sizeDelta=new Vector2(width-88,72);
                _counterTexts[i].fontSize=count==3?18:20;
            }
            _modal.SetActive(true);
        }
        public void CloseEnemyInfo()=>_modal.SetActive(false);
        private void InspectCounter(int i){int hero=_counterIds[i];if(!_model.Unlocked(hero))return;CloseEnemyInfo();FocusHero(hero);}
        private void OnDestroy(){foreach(var sprite in _temporarySprites)if(sprite!=null)Destroy(sprite);_skin.Dispose();}
    }
}
