using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    public sealed class HeroSelectionScreen : MonoBehaviour
    {
        [SerializeField] private BattleSettings[] _maps;
        [SerializeField] private Font _font;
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
        private readonly Text[] _slotNames=new Text[4],_slotRoles=new Text[4];
        private GameObject _profileContent,_profileEmpty,_waitingEmpty;
        private readonly RosterSkin _skin = new();
        private List<EnemyIntel> _enemies;
        private readonly List<Sprite> _temporarySprites=new List<Sprite>();
        private readonly Dictionary<string,Sprite> _enemyIcons=new Dictionary<string,Sprite>();
        private Text _mapTitle,_missionNumber,_gold,_hint,_unlocked,_teamCount,_teamStatus,_footer;
        private Text _detailName,_detailRole,_detailMark,_detailSkill,_detailDescription,_detailNote,_detailUnlock,_detailCooldown;
        private readonly Text[] _missionStats=new Text[3],_detailStats=new Text[3];
        private Image _detailBadge;
        private Image _mapArt;private RectTransform _enemyRow;
        private readonly Image[] _heroFrames=new Image[4],_heroArts=new Image[4],_slots=new Image[4],_slotFrames=new Image[4],_slotLights=new Image[4];
        private readonly Text[] _heroToggleLabels=new Text[4],_heroRecommendations=new Text[4];
        private readonly Button[] _heroToggles=new Button[4];private readonly List<Button> _enemyButtons=new List<Button>();
        private Button _enter;
        private GameObject _modal;private Image _modalArt;private Text _modalName,_modalTrait,_modalFacts,_modalAdvice;
        private readonly Button[] _counterButtons=new Button[3];private readonly Text[] _counterTexts=new Text[3];
        private static readonly Color Panel=new Color(.08f,.18f,.22f,.98f),Gold=new Color(.83f,.73f,.51f),Ink=new Color(.055f,.13f,.16f),Cream=new Color(.93f,.89f,.79f),Muted=new Color(.58f,.69f,.66f);
        private static readonly Color Edge=new Color(.55f,.62f,.58f,.28f),WarmEdge=new Color(.74f,.65f,.44f,.40f),ButtonFill=new Color(.13f,.26f,.28f);
        private static readonly Color[] Elements={new(.62f,.78f,.61f),new(.93f,.64f,.38f),new(.53f,.83f,.96f),new(.74f,.62f,.91f)};
        private static readonly string[] ElementMarks={"❧","♦","❄","ϟ"},ElementNames={"GIÓ","HỎA","BĂNG","LÔI"};
        private static readonly string[] Tactics={"Hiệu quả ở khúc cua và đoạn giao nhau. Có thể đánh quái bay.","Đặt cạnh điểm tụ quái để tận dụng vụ nổ và xuyên giáp.","Đặt gần nơi các tuyến gặp nhau để bao phủ nhiều quái cùng lúc.","Đặt giữa các tuyến để đám mây sét đánh được nhiều mục tiêu."};
        private static readonly string[] Roles={"TẦM XA","SÁT THƯƠNG VÙNG","KHỐNG CHẾ","ĐA MỤC TIÊU"};
        private static readonly string[] Skills={"Liên Xạ trên không","Hỏa Tâm Bộc Phá","Bão Tuyết Xoáy","Lôi Vân"};
        private static readonly string[] Descriptions={"Bay lên, mở đôi cánh gió sau lưng và liên tiếp bắn 5 mũi tên gió trước khi đáp xuống.","Giơ tay tụ cầu lửa lớn trên đầu rồi quăng vào địch. Vụ nổ gây sát thương vùng và xuyên giáp. Nhịp tụ và tung chiêu đã tăng 1,4×.","Triệu hồi bão tuyết nhiều tầng xoáy 360° quanh người, gây sát thương và đóng băng tất cả kẻ địch trong phạm vi.","Tạo đám mây sét trên vùng mục tiêu. Bốn lượt sét giáng đánh các kẻ địch trong tầm."};
        public HeroSelectionModel Model=>_model;
        public IReadOnlyList<EnemyIntel> Enemies=>_enemies;
        public int FocusedHero=>_heroFocus;
        public int FocusedEnemy=>_enemyFocus;
        public bool EnemyDetailsVisible=>_modal!=null&&_modal.activeSelf;
        public void Configure(BattleSettings[] maps,Font font,Sprite world){_maps=maps;_font=font;_world=world;}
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
            _mapTitle.text=c.Level.DisplayName;_missionNumber.text=level.ToString("00")+" / 04";_mapArt.sprite=c.Level.Background;_mapArt.material=c.Level.MapUiMaterial;
            _missionStats[0].text=c.Waves.Length.ToString();
            _missionStats[1].text=c.Level.GateCount.ToString();
            _missionStats[2].text=c.Level.Pads.Length.ToString();
            _gold.text="◈ "+c.StartingGold;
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
        private void StatRow(Transform parent,Text[] values,string[] labels,Rect bounds)
        {
            var row=Box(parent,"Stats",bounds,new Color(.06f,.15f,.18f),true).transform;
            float width=bounds.width/values.Length;
            for(int i=0;i<values.Length;i++)
            {
                float x=i*width;
                if(i>0)Box(row,"Stat divider",R(x,10,1,bounds.height-20),new Color(.60f,.70f,.65f,.17f));
                TextAt(row,labels[i],labels[i],R(x+1,7,width-2,13),9,Muted,TextAnchor.MiddleCenter);
                values[i]=TextAt(row,"Value "+labels[i],"",R(x+1,22,width-2,27),22,Gold,TextAnchor.MiddleCenter);
            }
        }
        private Text TextAt(Transform parent,string name,string text,Rect r,int size,Color color,TextAnchor align=TextAnchor.UpperLeft)
        {var t=Rect(parent,name,r);var textView=t.gameObject.AddComponent<Text>();textView.font=_font;textView.fontSize=size;textView.text=text;textView.color=color;textView.alignment=align;textView.raycastTarget=false;textView.horizontalOverflow=HorizontalWrapMode.Wrap;textView.verticalOverflow=VerticalWrapMode.Truncate;return textView;}
        private Button ButtonAt(Transform parent,string name,string label,Rect r,Action action,bool primary=false)
        {var image=Box(parent,name,r,Color.white);_skin.Paint(image,primary?Gold:ButtonFill,primary?new Color(1,.9f,.68f,.95f):Edge);image.raycastTarget=true;var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;var colors=b.colors;colors.highlightedColor=new Color(1.1f,1.1f,1.05f);colors.selectedColor=colors.highlightedColor;colors.disabledColor=new Color(.52f,.60f,.60f,.55f);b.colors=colors;if(action!=null)b.onClick.AddListener(()=>action());TextAt(image.transform,"Label",label,R(5,2,r.width-10,r.height-4),primary?19:14,primary?Ink:Cream,TextAnchor.MiddleCenter);return b;}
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
        private void BuildView()
        {
            var bg=Rect(transform,"World backdrop",R(0,0,1600,900));
            bg.anchorMin=Vector2.zero;bg.anchorMax=Vector2.one;bg.offsetMin=bg.offsetMax=Vector2.zero;
            var background=bg.gameObject.AddComponent<RawImage>();
            background.texture=_skin.Backdrop(_world.texture);
            background.raycastTarget=false;
            _safe=Rect(transform,"Safe area",R(0,0,1600,900));_safe.anchorMin=Vector2.zero;_safe.anchorMax=Vector2.one;_safe.offsetMin=_safe.offsetMax=Vector2.zero;_safe.gameObject.AddComponent<BattleSafeArea>();
            _frame=Rect(_safe,"Selection stage",R(0,0,1600,900));_frame.anchorMin=_frame.anchorMax=_frame.pivot=new Vector2(.5f,.5f);_frame.anchoredPosition=Vector2.zero;
            var back=ButtonAt(_frame,"Back to campaign","←   BẢN ĐỒ CHIẾN DỊCH",R(50,22,190,36),Back);
            back.GetComponent<Image>().color=Color.clear;
            var backLabel=back.GetComponentInChildren<Text>();backLabel.fontSize=12;backLabel.alignment=TextAnchor.MiddleLeft;
            TextAt(_frame,"Choose stage","①  Chọn ải",R(614,23,95,32),13,Muted,TextAnchor.MiddleCenter);
            TextAt(_frame,"Choose squad","②  Đội hình",R(748,23,104,32),13,Gold,TextAnchor.MiddleCenter);
            TextAt(_frame,"Defend castle","③  Phòng thủ",R(893,23,105,32),13,Muted,TextAnchor.MiddleCenter);
            Rule(_frame,706,39,38);Rule(_frame,853,39,38);Rule(_frame,50,69,1500);
            TextAt(_frame,"Brand","VỆ BINH CỔ THẠCH",R(1250,23,300,32),15,Gold,TextAnchor.MiddleRight);
            TextAt(_frame,"Eyebrow","CHUẨN BỊ XUẤT TRẬN",R(50,82,600,20),12,Gold);TextAt(_frame,"Title","Chọn đội hình",R(50,105,1100,45),36,Cream);
            TextAt(_frame,"Subtitle","Đội hình phía trên đang chờ bạn. Chọn vệ binh từ danh sách bên dưới.",R(50,151,1100,22),14,Muted);
            var missionSurface=Box(_frame,"Mission panel",R(50,180,265,600),Panel);
            _skin.Paint(missionSurface,Panel,WarmEdge);
            var mission=missionSurface.transform;
            TextAt(mission,"Mission heading","NHIỆM VỤ",R(17,14,120,22),12,Gold);
            _missionNumber=TextAt(mission,"Mission number","",R(161,12,86,22),11,Muted,TextAnchor.MiddleRight);
            Box(mission,"Map inset",R(13,39,239,122),new Color(.04f,.10f,.13f),true);
            _mapArt=Picture(mission,"Map",null,R(15,41,235,118));
            _mapArt.color=new Color(.81f,.84f,.86f);
            _mapTitle=TextAt(mission,"Map title","",R(18,179,230,52),23,Cream);
            StatRow(mission,_missionStats,new[]{"ĐỢT QUÁI","CỔNG","BỆ ĐẶT"},R(17,239,231,55));
            Rule(mission,17,313,231);
            TextAt(mission,"Scouting help","◇   TRINH SÁT TRƯỚC TRẬN",R(18,330,230,22),11,Gold);
            _hint=TextAt(mission,"Mission tip","",R(18,360,230,137),14,Muted);
            Rule(mission,17,556,231);
            TextAt(mission,"Gold caption","Vàng khởi đầu",R(18,565,139,26),12,Muted,TextAnchor.MiddleLeft);
            _gold=TextAt(mission,"Starting gold","",R(156,563,91,28),18,Gold,TextAnchor.MiddleRight);
            var centre=Rect(_frame,"Heroes and enemies",R(337,180,891,600));
            var teamSurface=Box(centre,"Chosen squad",R(0,0,891,246),Panel);
            _skin.Paint(teamSurface,new Color(.10f,.22f,.255f),WarmEdge);
            var team=teamSurface.transform;
            TextAt(team,"Team mark","◇",R(14,11,24,29),21,Gold);
            TextAt(team,"Team title","ĐỘI HÌNH XUẤT TRẬN",R(40,9,330,20),12,Gold);
            _teamCount=TextAt(team,"Team count","",R(41,27,220,18),10,Muted);
            _teamStatus=TextAt(team,"Team status","",R(580,14,294,20),10,Muted,TextAnchor.MiddleRight);
            for(int i=0;i<4;i++)
            {
                int index=i;
                _slotFrames[i]=Box(team,"Team slot "+i,R(14+i*216,47,206,184),Panel);
                var box=_slotFrames[i].transform;
                TextAt(box,"Slot number",(i+1).ToString("00"),R(11,8,28,18),10,Muted);
                var empty=Rect(box,"Empty slot",R(0,24,206,150));_slotEmpty[i]=empty.gameObject;
                TextAt(empty,"Empty symbol","+",R(0,23,206,38),32,new Color(.32f,.47f,.49f),TextAnchor.MiddleCenter);TextAt(empty,"Empty instruction","Chọn vệ binh",R(0,75,206,23),13,Muted,TextAnchor.MiddleCenter);TextAt(empty,"Empty hint","từ danh sách bên dưới",R(0,103,206,22),10,new Color(.35f,.49f,.52f),TextAnchor.MiddleCenter);
                var occupied=Rect(box,"Selected hero",R(0,0,206,184));_slotOccupied[i]=occupied.gameObject;
                _slotLights[i]=Box(occupied,"Elemental light",R(11,16,184,134),Color.clear);
                var inspect=ButtonAt(occupied,"Inspect selected hero "+i,"",R(16,14,174,122),()=>InspectSlot(index));inspect.GetComponent<Image>().color=Color.clear;
                _slots[i]=Picture(inspect.transform,"Selected idle art",null,R(0,0,174,122));_slotPlayers[i]=_slots[i].gameObject.AddComponent<RosterIdleImage>();
                _slotNames[i]=TextAt(occupied,"Selected hero name","",R(4,140,198,23),16,Cream,TextAnchor.MiddleCenter);_slotRoles[i]=TextAt(occupied,"Selected hero role","",R(4,165,198,15),9,Gold,TextAnchor.MiddleCenter);
                ButtonAt(occupied,"Remove hero "+i,"×",R(174,6,25,25),()=>RemoveSlot(index));
            }
            var scouting=Box(centre,"Enemy scouting",R(0,260,891,100),Panel,true).transform;
            TextAt(scouting,"Enemy heading","QUÁI TRONG ẢI",R(12,8,200,18),11,Gold);
            var intel=ButtonAt(scouting,"Enemy details","Đặc điểm & khắc chế ↗",R(664,3,214,24),OpenEnemyInfo);
            intel.GetComponent<Image>().color=Color.clear;
            var intelLabel=intel.GetComponentInChildren<Text>();intelLabel.fontSize=11;intelLabel.alignment=TextAnchor.MiddleRight;intelLabel.color=Gold;
            _enemyRow=Rect(scouting,"Enemy row",R(12,30,867,47));_enemySuggestion=TextAt(scouting,"Counter suggestion","",R(12,81,867,17),10,Muted);
            TextAt(centre,"Hero heading","VỆ BINH CHỜ CHỌN",R(0,374,470,20),12,Gold);_unlocked=TextAt(centre,"Unlocked count","",R(470,374,420,20),10,Muted,TextAnchor.UpperRight);
            for(int i=0;i<4;i++)
            {
                int index=i;var card=Box(centre,"Hero "+DefenderRoster.Id((DefenderKind)i),R(i*226,401,213,199),Panel);_heroFrames[i]=card;
                Color element=Elements[i];
                TextAt(card.transform,"Element",ElementMarks[i]+"  "+ElementNames[i],R(11,7,105,20),11,element);
                _skin.Light(Box(card.transform,"Elemental light",R(23,19,167,123),Color.clear),new Color(element.r,element.g,element.b,.25f));
                _skin.Light(Box(card.transform,"Pedestal light",R(42,105,129,58),Color.clear),new Color(element.r,element.g,element.b,.30f),true);
                var art=ButtonAt(card.transform,"Inspect "+i,"",R(8,20,197,96),()=>FocusHero(index));art.GetComponent<Image>().color=Color.clear;
                _heroArts[i]=Picture(art.transform,"Idle art",null,R(0,0,197,96));_heroArts[i].gameObject.AddComponent<RosterIdleImage>().Configure(Library.Clip(DefenderRoster.Id((DefenderKind)i)+"_idle"));
                TextAt(card.transform,"Name",DefenderRoster.Name((DefenderKind)i),R(5,119,203,24),16,Cream,TextAnchor.MiddleCenter);
                TextAt(card.transform,"Role",Roles[i],R(5,139,203,14),9,element,TextAnchor.MiddleCenter);
                _heroRecommendations[i]=TextAt(card.transform,"Recommendation","",R(4,151,205,13),8,Gold,TextAnchor.MiddleCenter);
                _heroToggles[i]=ButtonAt(card.transform,"Toggle hero "+i,"CHỌN TƯỚNG",R(10,164,193,27),()=>ToggleHero(index));_heroToggleLabels[i]=_heroToggles[i].GetComponentInChildren<Text>();_heroToggleLabels[i].fontSize=11;
            }
            var waiting=Box(centre,"Waiting list empty",R(0,401,891,199),Panel);
            _skin.Paint(waiting,new Color(.07f,.17f,.21f,.75f),Edge,true);
            TextAt(waiting.transform,"Squad full","Đội hình đã đủ bốn vệ binh\n\nBấm × trên đội hình để đổi tướng.",R(0,0,891,199),16,Muted,TextAnchor.MiddleCenter);
            _waitingEmpty=waiting.gameObject;
            var detail=Box(_frame,"Hero profile",R(1250,180,300,600),Panel,true).transform;
            TextAt(detail,"Detail heading","HỒ SƠ TƯỚNG",R(18,16,264,22),12,Gold);
            var placeholder=Rect(detail,"Empty hero profile",R(24,175,252,252));
            TextAt(placeholder,"Profile emblem","◇",R(0,12,252,52),37,Gold,TextAnchor.MiddleCenter);
            TextAt(placeholder,"Inspect instruction","Tìm vệ binh phù hợp",R(0,77,252,30),18,Cream,TextAnchor.MiddleCenter);
            TextAt(placeholder,"Profile instructions","Chạm thẻ tướng bên dưới để xem vai trò và kỹ năng.\n\nBấm Chọn tướng để đưa nhân vật lên đội hình.",R(10,119,232,130),14,Muted,TextAnchor.UpperCenter);
            _profileEmpty=placeholder.gameObject;
            var content=Rect(detail,"Hero profile content",R(0,0,300,600));_profileContent=content.gameObject;detail=content;
            _detailBadge=Box(detail,"Element badge",R(18,54,45,45),Panel);
            _detailMark=TextAt(_detailBadge.transform,"Element symbol","",R(0,0,45,45),25,Gold,TextAnchor.MiddleCenter);
            _detailRole=TextAt(detail,"Detail role","",R(75,53,208,17),10,Gold);_detailName=TextAt(detail,"Detail name","",R(75,69,208,61),24,Cream);
            StatRow(detail,_detailStats,new[]{"SÁT THƯƠNG","TẦM ĐÁNH","GIÁ ĐẶT"},R(18,154,264,58));
            Rule(detail,18,239,264);
            TextAt(detail,"Skill heading","◇   KỸ NĂNG ĐẶC BIỆT",R(18,265,264,20),11,Gold);
            _detailSkill=TextAt(detail,"Skill name","",R(18,286,264,54),23,Cream);_detailDescription=TextAt(detail,"Skill description","",R(18,348,264,108),15,Muted);
            Rule(detail,18,458,264);
            _detailNote=TextAt(detail,"Tactical note","",R(18,475,264,70),13,Muted);
            Rule(detail,18,553,264);
            _detailUnlock=TextAt(detail,"Unlock note","",R(18,567,160,22),11,Gold);_detailCooldown=TextAt(detail,"Cooldown","",R(174,565,108,23),11,Muted,TextAnchor.MiddleRight);
            _footer=TextAt(_frame,"Selection instruction","Chọn ít nhất một tướng để tiếp tục",R(50,802,1050,36),24,Cream);
            TextAt(_frame,"Selection controls","Chọn ở dưới → xuất hiện ở trên · Bấm × để đổi tướng",R(50,843,1050,22),12,Muted);
            _enter=ButtonAt(_frame,"Enter battle","VÀO TRẬN",R(1250,784,300,70),()=>EnterBattle(),true);
            TextAt(_enter.transform,"Action arrow","→",R(245,0,42,70),23,Ink,TextAnchor.MiddleCenter);
            TextAt(_enter.transform,"Action emblem","◇",R(13,0,42,70),19,Ink,TextAnchor.MiddleCenter);
            BuildModal();_built=true;
        }
        private Text _enemySuggestion;
        private void BuildEnemies()
        {
            foreach(Transform child in _enemyRow){child.gameObject.SetActive(false);Destroy(child.gameObject);}_enemyButtons.Clear();float width=(867-6*(_enemies.Count-1))/_enemies.Count;
            for(int i=0;i<_enemies.Count;i++){int index=i;var e=_enemies[i];var b=ButtonAt(_enemyRow,"Enemy "+(e.Stats.IsBoss?"boss":e.Stats.Id),"",R(i*(width+6),0,width,47),()=>FocusEnemy(index));Picture(b.transform,"Enemy portrait",EnemyPicture(e.Stats),R((width-45)/2,0,45,26));TextAt(b.transform,"Enemy name",e.Name,R(1,28,width-2,15),9,Cream,TextAnchor.MiddleCenter);_enemyButtons.Add(b);}
        }
        private DefenderTier Stats(int i){var c=_maps[_model.Level-1];return (i==0?c.ArcherTiers:i==1?c.CannonTiers:i==2?c.FrostTiers:c.LightningTiers)[0];}
        private void RefreshHeroes()
        {
            var enemy=_enemies[_enemyFocus];int waiting=0;string counters="";for(int i=0;i<4;i++)
            {
                bool chosen=_model.Selected(i),unlocked=_model.Unlocked(i),recommended=unlocked&&(enemy.CounterMask&(1<<i))!=0;
                _heroFrames[i].gameObject.SetActive(!chosen);if(!chosen)_heroFrames[i].rectTransform.anchoredPosition=new Vector2(waiting++*226,-401);
                Color element=Elements[i];
                _skin.Paint(_heroFrames[i],unlocked?new Color(.10f,.22f,.26f):Panel,
                    i==_heroFocus?new Color(element.r,element.g,element.b,.85f):recommended?WarmEdge:Edge);
                _heroArts[i].color=unlocked?Color.white:new Color(.3f,.36f,.38f,.65f);_heroToggles[i].interactable=unlocked;
                _heroToggleLabels[i].text=!unlocked?"VƯỢT ẢI "+i+" ĐỂ MỞ":"＋ CHỌN TƯỚNG";
                _skin.Paint(_heroToggles[i].GetComponent<Image>(),recommended?new Color(.24f,.29f,.25f):ButtonFill,recommended?WarmEdge:Edge);
                _heroRecommendations[i].text=recommended?"✧ PHÙ HỢP VỚI QUÁI ĐANG XEM":"";
                if(recommended)counters+=(counters.Length>0?" + ":"")+DefenderRoster.Name((DefenderKind)i);

            }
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
                _skin.Paint(_slotFrames[i],new Color(.10f,.22f,.25f),new Color(element.r,element.g,element.b,.55f));
                _skin.Light(_slotLights[i],new Color(element.r,element.g,element.b,.28f));
                _slotPlayers[i].Configure(Library.Clip(DefenderRoster.Id((DefenderKind)hero)+"_idle"));
                _slotNames[i].text=DefenderRoster.Name((DefenderKind)hero);
                _slotRoles[i].text=Roles[hero];
                _slotRoles[i].color=element;
            }
            _waitingEmpty.SetActive(slot==4);
            for(int i=0;i<_enemyButtons.Count;i++)
                _skin.Paint(_enemyButtons[i].GetComponent<Image>(),i==_enemyFocus?new Color(.13f,.21f,.24f):Ink,
                    i==_enemyFocus?new Color(.86f,.74f,.48f,.91f):Edge);
            _hint.text=enemy.Advice;
            _enemySuggestion.text=enemy.Name+" → "+counters;_unlocked.text=(4-slot)+" TƯỚNG ĐANG CHỜ · ĐÃ MỞ "+Mathf.Clamp(_progress.highestUnlockedLevel,1,4)+"/4";_teamCount.text=slot+" / 4 tướng đã chọn";_teamStatus.text=slot==0?"CHƯA CÓ TƯỚNG":"● SẴN SÀNG";_enter.interactable=_model.CanEnter;_footer.text=slot==0?"Chọn ít nhất một tướng để tiếp tục":"Đội hình đã sẵn sàng giữ thành";
            _profileEmpty.SetActive(_heroFocus<0);_profileContent.SetActive(_heroFocus>=0);if(_heroFocus<0)return;
            var stats=Stats(_heroFocus);var config=_maps[_model.Level-1];int cost=_heroFocus==0?config.ArcherPrice:_heroFocus==1?config.CannonPrice:_heroFocus==2?140:160;
            Color detailElement=Elements[_heroFocus];
            _skin.Paint(_detailBadge,new Color(detailElement.r*.22f,detailElement.g*.30f,detailElement.b*.29f),
                new Color(detailElement.r,detailElement.g,detailElement.b,.61f));
            _detailMark.text=ElementMarks[_heroFocus];_detailMark.color=detailElement;
            _detailName.text=DefenderRoster.Name((DefenderKind)_heroFocus);_detailRole.text=Roles[_heroFocus];_detailRole.color=detailElement;
            _detailStats[0].text=stats.Damage.ToString();
            _detailStats[1].text=stats.Range.ToString("0.0").Replace('.',',');
            _detailStats[2].text=cost.ToString();
            _detailSkill.text=Skills[_heroFocus];_detailDescription.text=Descriptions[_heroFocus];_detailNote.text=Tactics[_heroFocus];
            _detailUnlock.text=_model.Unlocked(_heroFocus)?"Đã mở khóa":"Vượt ải "+_heroFocus+" để mở";_detailCooldown.text="Hồi "+(_heroFocus==1?14:12)+" giây";
        }
        private void InspectSlot(int slot){if(slot<_model.SelectionOrder.Count)FocusHero(_model.SelectionOrder[slot]);}
        private void RemoveSlot(int slot){if(slot<_model.SelectionOrder.Count)ToggleHero(_model.SelectionOrder[slot]);}
        private void BuildModal()
        {
            var overlay=Box(_frame,"Enemy details overlay",R(0,0,1600,900),new Color(.015f,.045f,.065f,.97f));overlay.raycastTarget=true;_modal=overlay.gameObject;
            var panel=Box(overlay.transform,"Enemy dossier",R(450,140,700,620),Panel,true).transform;TextAt(panel,"Dossier heading","TRINH SÁT TRƯỚC TRẬN",R(28,22,550,26),13,Gold);ButtonAt(panel,"Close enemy info","×",R(628,18,44,38),CloseEnemyInfo);
            _modalArt=Picture(panel,"Dossier portrait",null,R(28,85,170,145));_modalTrait=TextAt(panel,"Dossier trait","",R(222,92,430,24),12,Gold);_modalName=TextAt(panel,"Dossier name","",R(222,124,430,75),28,Cream);
            _modalFacts=TextAt(panel,"Dossier facts","",R(28,250,644,80),17,Gold);_modalAdvice=TextAt(panel,"Dossier advice","",R(28,343,644,95),14,Muted);TextAt(panel,"Counter heading","TƯỚNG PHÙ HỢP",R(28,454,644,25),13,Gold);
            for(int i=0;i<3;i++){int index=i;_counterButtons[i]=ButtonAt(panel,"Counter hero "+i,"",R(28+i*216,491,205,58),()=>InspectCounter(index));_counterTexts[i]=_counterButtons[i].GetComponentInChildren<Text>();}
            TextAt(panel,"Dossier hint","Xem hồ sơ không tự chọn tướng. Máu thực tế tăng theo hệ số từng đợt.",R(28,570,644,33),11,Muted);_modal.SetActive(false);
        }
        private readonly int[] _counterIds=new int[3];
        public void OpenEnemyInfo()
        {
            var e=_enemies[_enemyFocus];_modalArt.sprite=EnemyPicture(e.Stats);_modalName.text=e.Name;_modalTrait.text=e.Trait;
            _modalFacts.text="MÁU CƠ BẢN  "+e.Stats.Health+"        GIÁP  "+Mathf.RoundToInt(e.Stats.ArmorReduction*100)+"%        TỐC ĐỘ  "+e.Stats.Speed.ToString("0.##")+"\n\nXuất hiện từ đợt "+e.FirstWave+" / "+_maps[_model.Level-1].Waves.Length;
            _modalAdvice.text=e.Advice;int count=0;for(int i=0;i<4;i++)if((e.CounterMask&(1<<i))!=0){_counterIds[count]=i;_counterButtons[count].gameObject.SetActive(true);_counterButtons[count].interactable=_model.Unlocked(i);_counterTexts[count].text=DefenderRoster.Name((DefenderKind)i)+"\n"+(_model.Unlocked(i)?"Xem hồ sơ →":"Mở sau ải "+i);count++;}for(int i=count;i<3;i++)_counterButtons[i].gameObject.SetActive(false);_modal.SetActive(true);
        }
        public void CloseEnemyInfo()=>_modal.SetActive(false);
        private void InspectCounter(int i){int hero=_counterIds[i];if(!_model.Unlocked(hero))return;CloseEnemyInfo();FocusHero(hero);}
        private void OnDestroy(){foreach(var sprite in _temporarySprites)if(sprite!=null)Destroy(sprite);_skin.Dispose();}
    }
}
