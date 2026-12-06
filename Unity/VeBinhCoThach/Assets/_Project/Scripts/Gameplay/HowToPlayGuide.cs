using System;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    // Practice state belongs to this view, never to BattleSession or campaign storage.
    public sealed class HowToPlayGuide : MonoBehaviour
    {
        private static readonly Color Ink=new(.063f,.157f,.188f),Cream=new(.97f,.93f,.83f),Muted=new(.77f,.85f,.84f);
        private static readonly string[] Topics={"Chọn quân","Đặt vào bệ","Nâng cấp","Vẽ phép","Thông tin trận"};
        private static readonly string[] Headings={"Chọn vệ binh","Đặt vào bệ trống","Nâng cấp & cấp sao","Vẽ phép chủ động","Thông tin trận đấu"};
        private static readonly string[] Copy={
            "Chạm chân dung ở thanh dưới để chọn quân. Trong trận thật, thanh này chỉ có những vệ binh bạn đã mang theo.",
            "Chọn tướng trước, chạm bệ trống sau. Mỗi bệ có một vệ binh; giá đặt được trừ từ tổng vàng.",
            "Chạm quân trên map để xem thông tin. Nâng cấp tăng số sao; Bán bỏ quân khỏi bệ và hoàn một phần vàng.",
            "Tam giác: Thiên Thạch. Zíc zắc: Bão Gió. Hình tròn: Kết Giới. Trong game, vẽ hợp lệ sẽ tự tung phép và đóng bảng.",
            "Tên phía trên là ải đang chơi. Lá cờ là đợt hiện tại / tổng số đợt. Vòng tròn lâu đài là máu hiện tại / máu tối đa."};
        private static readonly string[] Hints={
            "Bấm Cung thủ rồi chọn một bệ trống trên map.",
            "Các bệ sáng là vị trí có thể đặt trong lượt thử.",
            "Một, hai, ba sao là cấp 1, 2, 3. Vệ binh tự dùng kỹ năng sau ba đòn thường.",
            "",
            "Thành hết máu thì thất bại; dọn sạch đợt cuối để chiến thắng. Các đợt tự xuất hiện."};
        private sealed class PracticeUnit { public int Hero,Tier=1,Invested; }
        private CastleUi _ui;
        private BattleDockAssets _dock;
        private BattleSettings _settings;
        private Font _bodyFont,_headingFont;
        private readonly BattleHudShape[] _tabs=new BattleHudShape[5],_heroFrames=new BattleHudShape[4];
        private readonly Text[] _tabLabels=new Text[5];
        private PracticeUnit[] _units;
        private Image[] _unitImages;
        private RosterIdleImage[] _idleImages;
        private BattleHudShape[] _ranks,_padHighlights;
        private Button _upgradeButton,_spellButton;
        private BattleHudShape _selectionStars,_dockHighlight,_spellHighlight,_hudHighlight;
        private RectTransform _map;
        private GameObject _selection,_spellLayer;
        private Text _noteTitle,_noteNumber,_noteCopy,_hint,_progress,_status,_goldLabel,_selectionTitle,_upgradePrice,_sellPrice,_speedLabel;
        private Image _selectionPortrait;
        private int _chosen=-1,_selected=-1,_speed=1;
        private bool _initialized;
        public Button CloseButton {get;private set;}
        public int CurrentSection {get;private set;}
        public int SectionCount=>Topics.Length;
        public int Gold {get;private set;}
        public int SelectedPad=>_selected;
        public bool SpellVisible=>_spellLayer!=null&&_spellLayer.activeSelf;
        public GestureStrokeCanvas Drawing {get;private set;}
        public int TierAt(int pad)=>pad>=0&&pad<_units.Length&&_units[pad]!=null?_units[pad].Tier:0;
        public int UnitCount {get{int n=0;foreach(var unit in _units)if(unit!=null)n++;return n;}}

        internal void Initialize(CastleUi ui,MenuStoryContent art,Action close)
        {
            _ui=ui;_dock=art.GuideArt;_settings=art.CastleAssets.Maps[0];
            _bodyFont=_dock!=null&&_dock.InterfaceFont!=null?_dock.InterfaceFont:art.CastleAssets.InterfaceFont;
            _headingFont=art.CastleAssets.CampaignHeadingFont!=null?art.CastleAssets.CampaignHeadingFont:_bodyFont;
            var card=Plate(transform,"Guide card",new Rect(210,10,1180,880),Ink);card.Border=CastleUi.Gold;card.Stroke=1.5f;
            var title=Label(card.transform,"Guide title","Cách chơi",new Rect(),36,CastleUi.Gold,TextAnchor.MiddleLeft,true);
            float titleWidth=Mathf.Ceil(title.preferredWidth),titleStart=(1180-titleWidth-46)*.5f;
            BattleDockUi.Place(title.rectTransform,card.transform,new Rect(titleStart+46,12,titleWidth+2,46));
            Icon(card.transform,"Guide gamepad",new Rect(titleStart,20,34,30),BattleHudShape.Shape.Gamepad);
            CloseButton=Button(card.transform,"Close detailed guide","",new Rect(1104,16,52,48),close);
            var cross=Icon(CloseButton.transform,"Guide close cross",new Rect(10,8,32,32),BattleHudShape.Shape.Close);cross.Stroke=2.6f;
            var steps=Plate(card.transform,"Guide steps",new Rect(20,70,1140,52));
            for(int i=0;i<5;i++)
            {
                int index=i;var tab=Button(steps.transform,"Guide topic "+i,"",new Rect(6+i*226,5,222,42),()=>ShowSection(index));
                _tabs[i]=(BattleHudShape)tab.targetGraphic;
                var ring=Icon(tab.transform,"Guide step ring",new Rect(10,7,28,28),BattleHudShape.Shape.Ring);ring.Stroke=1;
                Label(tab.transform,"Guide step number",(i+1).ToString(),new Rect(10,7,28,28),17,Cream,TextAnchor.MiddleCenter);
                _tabLabels[i]=Label(tab.transform,"Guide topic label",Topics[i],new Rect(47,0,171,42),18,Cream,TextAnchor.MiddleLeft);
            }
            BuildMap(card.transform);
            var note=Plate(card.transform,"Guide annotation",new Rect(20,710,1140,111));
            _noteNumber=Label(note.transform,"Guide note number","01",new Rect(16,8,36,35),19,CastleUi.Gold,TextAnchor.MiddleCenter);
            _noteTitle=Label(note.transform,"Guide note title","",new Rect(64,7,1056,36),26,Cream,TextAnchor.MiddleLeft,true);
            _noteCopy=Label(note.transform,"Guide note copy","",new Rect(20,42,1100,42),17,Cream);
            _hint=Label(note.transform,"Guide note hint","",new Rect(20,86,1100,21),16,Muted);
            _progress=Label(card.transform,"Guide topic counter","",new Rect(24,837,920,28),16,Muted,TextAnchor.MiddleLeft);
            Button(card.transform,"Restart guide practice","Thử lại",new Rect(1026,831,130,36),Begin);
            BuildDrawing(card.transform);_initialized=true;Begin();
        }
        private void BuildMap(Transform parent)
        {
            var frame=Plate(parent,"Guide map frame",new Rect(20,134,1140,564));frame.Border=CastleUi.Gold;
            _map=CastleUi.Rect(frame.transform,"Guide map",new Rect(8,8,1124,548));
            var map=_ui.Picture(_map,"Guide forest map",_settings.Level.Background,new Rect(0,0,1124,548),false);map.material=_settings.Level.MapUiMaterial;
            Button(_map,"Guide speed","×1",new Rect(12,10,48,44),()=>{_speed=_speed==1?2:1;_speedLabel.text="×"+_speed;SetStatus("Tốc độ thử ×"+_speed);});
            _speedLabel=_map.Find("Guide speed/Guide button label").GetComponent<Text>();
            var settings=Button(_map,"Guide settings","",new Rect(1064,10,48,44),GameAudio.ShowSettings);
            Icon(settings.transform,"Guide settings gear",new Rect(8,6,32,32),BattleHudShape.Shape.Gear);
            var hud=Button(_map,"Guide battle information","",new Rect(372,6,380,92),()=>ShowSection(4));_hudHighlight=(BattleHudShape)hud.targetGraphic;
            Label(hud.transform,"Guide stage title","Ải 1: Rừng Cổ Thạch",new Rect(8,2,364,38),24,Cream,TextAnchor.MiddleCenter,true);
            Icon(hud.transform,"Guide wave flag",new Rect(107,52,22,22),BattleHudShape.Shape.Flag);
            Label(hud.transform,"Guide wave value","1 / "+_settings.Waves.Length,new Rect(138,47,66,34),20,Cream,TextAnchor.MiddleLeft);
            Icon(hud.transform,"Guide vitals divider",new Rect(218,43,1,42),BattleHudShape.Shape.Divider);
            var disc=Plate(hud.transform,"Guide health disc",new Rect(240,39,49,49),Ink);disc.Radius=25;
            var ring=Icon(disc.transform,"Guide health ring",new Rect(0,0,49,49),BattleHudShape.Shape.Ring);ring.Stroke=2;ring.color=new Color(.5f,.73f,.68f);
            Icon(disc.transform,"Guide castle icon",new Rect(16,7,17,16),BattleHudShape.Shape.Castle);
            Label(disc.transform,"Guide health value",_settings.CastleHealth+"/"+_settings.CastleHealth,new Rect(4,26,41,18),13,Cream,TextAnchor.MiddleCenter);
            int count=_settings.Level.Pads.Length;
            _units=new PracticeUnit[count];_unitImages=new Image[count];_idleImages=new RosterIdleImage[count];_ranks=new BattleHudShape[count];_padHighlights=new BattleHudShape[count];
            for(int i=0;i<count;i++)
            {
                int index=i;var p=_settings.Level.Pads[i];
                var button=_ui.Button(_map,"Guide pad "+i,new Rect(p.x*1124-27,p.y*548-27,54,54),()=>Place(index));
                var padRing=Icon(button.transform,"Guide pad highlight",new Rect(1,6,52,40),BattleHudShape.Shape.EllipseRing);padRing.color=Color.clear;padRing.Stroke=2;_padHighlights[i]=padRing;
                var image=_ui.Picture(button.transform,"Guide placed hero",null,new Rect(-16,-58,86,92));image.raycastTarget=true;image.gameObject.SetActive(false);_unitImages[i]=image;
                _idleImages[i]=image.gameObject.AddComponent<RosterIdleImage>();
                _ranks[i]=Icon(button.transform,"Guide rank stars",new Rect(5,37,44,15),BattleHudShape.Shape.Stars);_ranks[i].gameObject.SetActive(false);
            }
            var slime=_settings.SelectedAnimations.Clip("slime_move");
            if(slime!=null&&slime.Frames.Length>0)
                foreach(var p in new[]{new Vector2(.43f,.61f),new Vector2(.59f,.61f),new Vector2(.68f,.44f)})
                    _ui.Picture(_map,"Guide sample slime",slime.Frames[0],new Rect(p.x*1124-22,p.y*548-30,44,44));
            var dock=Plate(_map,"Guide hero dock",new Rect(190,455,740,84));_dockHighlight=dock;
            if(_dock!=null)_ui.Picture(dock.transform,"Guide dock artwork",_dock.HeroPlate,new Rect(0,0,740,84),false);
            for(int i=0;i<4;i++)
            {
                int hero=i;var b=Button(dock.transform,"Guide choose hero "+i,"",new Rect(9+i*181,16,177,60),()=>Choose(hero));
                _heroFrames[i]=(BattleHudShape)b.targetGraphic;_heroFrames[i].Stroke=0;_heroFrames[i].Border=Color.clear;_heroFrames[i].color=Color.clear;
                _ui.Picture(b.transform,"Guide hero portrait",Portrait(hero),new Rect(2,0,58,58));
                Label(b.transform,"Guide hero name",hero==0?"Cung thủ":DefenderRoster.Name((DefenderKind)hero),new Rect(68,4,105,26),17,Cream);
                Currency(b.transform,"Guide hero price",new Rect(68,32,100,24),Price(hero).ToString(),16);
            }
            var gold=Button(dock.transform,"Guide gold","",new Rect(289,-19,162,37),()=>{ShowSection(0);SetStatus("Vàng dùng để đặt quân và nâng cấp. Hạ quái giúp kiếm thêm vàng.");});
            if(_dock!=null)_ui.Picture(gold.transform,"Guide gold artwork",_dock.GoldPlate,new Rect(0,0,162,37),false);
            _goldLabel=Currency(gold.transform,"Guide gold amount",new Rect(33,2,100,32),"",23);
            _spellButton=Button(_map,"Guide activate spell","",new Rect(949,451,90,90),OpenDrawing);_spellHighlight=(BattleHudShape)_spellButton.targetGraphic;_spellHighlight.Radius=45;
            if(_dock!=null){_ui.Picture(_spellButton.transform,"Guide spell wheel",_dock.SpellWheel,new Rect(0,0,90,90));_ui.Picture(_spellButton.transform,"Guide activation disc",_dock.ActivateDisc,new Rect(29,29,32,32));}
            Label(_spellButton.transform,"Guide activate label","KÍCH\nHOẠT",new Rect(29,31,32,28),10,Ink,TextAnchor.MiddleCenter);
            BuildSelection();
            var status=Plate(_map,"Guide status backdrop",new Rect(247,411,630,30),Ink);status.color=new Color(.06f,.16f,.18f,.94f);
            _status=Label(status.transform,"Guide practice status","",new Rect(8,0,614,30),16,Cream,TextAnchor.MiddleCenter);
        }
        private void BuildSelection()
        {
            var panel=Plate(_map,"Guide unit selection",new Rect(8,451,170,90));_selection=panel.gameObject;
            _selectionPortrait=_ui.Picture(panel.transform,"Guide selected portrait",null,new Rect(7,4,30,30));
            _selectionTitle=Label(panel.transform,"Guide selected name","",new Rect(42,3,123,23),16,Cream);
            _selectionStars=Icon(panel.transform,"Guide selected stars",new Rect(43,27,48,12),BattleHudShape.Shape.Stars);
            _upgradeButton=Button(panel.transform,"Guide upgrade unit","Nâng cấp",new Rect(5,45,77,40),Upgrade);
            ((BattleHudShape)_upgradeButton.targetGraphic).color=new Color(.15f,.32f,.37f);
            SetButtonCaption(_upgradeButton,new Rect(0,1,77,19),14);
            _upgradePrice=Currency(_upgradeButton.transform,"Guide upgrade price",new Rect(17,20,57,18),"",14);
            var sell=Button(panel.transform,"Guide sell unit","Bán",new Rect(88,45,77,40),Sell);SetButtonCaption(sell,new Rect(0,1,77,19),14);
            _sellPrice=Currency(sell.transform,"Guide sell price",new Rect(17,20,57,18),"",14);
        }
        private void BuildDrawing(Transform parent)
        {
            _spellLayer=CastleUi.Rect(parent,"Guide spell layer",new Rect(0,0,1180,880)).gameObject;
            _spellLayer.AddComponent<Image>().color=new Color(.01f,.04f,.055f,.88f);
            var panel=_ui.Card(_spellLayer.transform,"Guide drawing panel",new Rect(240,70,700,700),new Color(.13f,.25f,.29f),true);panel.raycastTarget=true;
            Label(panel.transform,"Guide drawing title","Vẽ kỹ năng",new Rect(30,20,570,48),32,Cream,TextAnchor.MiddleLeft,true);
            var close=DrawingButton(panel.transform,"Close guide drawing","",new Rect(622,20,48,48),CloseDrawing);
            Icon(close.transform,"Guide drawing close cross",new Rect(10,10,28,28),BattleHudShape.Shape.Close);
            Label(panel.transform,"Guide drawing explanation","Vẽ trong vùng lưới. Ba mẫu bên dưới giúp ghi nhớ ký hiệu.",new Rect(30,83,640,50),20,Muted);
            if(_dock!=null)_ui.Picture(panel.transform,"Guide drawing grid",_dock.DrawingGrid,new Rect(40,150,620,320),false);
            Drawing=CastleUi.Rect(panel.transform,"Guide drawing canvas",new Rect(40,150,620,320)).gameObject.AddComponent<GestureStrokeCanvas>();Drawing.StrokeCompleted+=OnStrokeCompleted;
            for(int i=0;i<3;i++)
            {
                var sample=_ui.Card(panel.transform,"Guide spell sample "+i,new Rect(30+i*216,486,208,94),new Color(.10f,.21f,.25f),true);
                var glyph=CastleUi.Rect(sample.transform,"Guide spell symbol "+i,new Rect(10,25,48,48)).gameObject.AddComponent<GuideGestureGraphic>();glyph.Symbol=i;glyph.raycastTarget=false;glyph.color=CastleUi.Gold;
                Label(sample.transform,"Guide sample gesture",new[]{"Tam giác","Zíc zắc","Hình tròn"}[i],new Rect(65,19,138,30),18,Cream);
                Label(sample.transform,"Guide sample spell",new[]{"Thiên Thạch","Bão Gió","Kết Giới"}[i],new Rect(65,51,138,30),18,CastleUi.Gold);
            }
            Label(panel.transform,"Guide drawing feedback","",new Rect(30,587,640,28),18,Muted,TextAnchor.MiddleCenter);
            DrawingButton(panel.transform,"Clear guide drawing","Xóa nét",new Rect(220,624,260,54),()=>{Drawing.Clear();SetDrawingFeedback("Đã xóa nét. Bạn có thể vẽ lại.");},true);_spellLayer.SetActive(false);
        }
        public void Begin()
        {
            if(!_initialized)return;Gold=_settings.StartingGold;_chosen=_selected=-1;_speed=1;_speedLabel.text="×1";
            for(int i=0;i<_units.Length;i++){_units[i]=null;_idleImages[i].Clear();_unitImages[i].gameObject.SetActive(false);}
            CloseDrawing();Drawing.Clear();ShowSection(0);Refresh();SetStatus("Lượt thử mới · Chọn một vệ binh ở thanh dưới.");
        }
        public bool ShowSection(int index)
        {
            if(index<0||index>=Topics.Length)return false;CurrentSection=index;
            for(int i=0;i<5;i++){_tabs[i].color=i==index?new Color(.23f,.36f,.38f):Ink;_tabLabels[i].color=i==index?CastleUi.Gold:Muted;_tabs[i].SetVerticesDirty();}
            _noteTitle.text=Headings[index];_noteNumber.text=(index+1).ToString("00");_noteCopy.text=Copy[index];_hint.text=Hints[index];_hint.gameObject.SetActive(Hints[index].Length>0);
            _progress.text="Mục "+(index+1)+" / 5 · Thao tác trực tiếp trên bản đồ";
            Highlight(_dockHighlight,index==0);Highlight(_spellHighlight,index==3);Highlight(_hudHighlight,index==4);RefreshPads();return true;
        }
        private static void Highlight(BattleHudShape plate,bool active)
        {plate.Border=active?new Color(1,.88f,.55f):CastleUi.Gold;plate.Stroke=active?2.5f:1;plate.SetVerticesDirty();}
        private void Choose(int hero)
        {
            if(Gold<Price(hero)){SetStatus("Chưa đủ vàng để đặt "+DefenderRoster.Name((DefenderKind)hero)+".");return;}
            _chosen=_chosen==hero?-1:hero;ShowSection(_chosen<0?0:1);Refresh();SetStatus(_chosen<0?"Đã hủy chọn quân.":"Đã chọn "+DefenderRoster.Name((DefenderKind)hero)+" · Chạm một bệ trống.");
        }
        private void Place(int pad)
        {
            if(_units[pad]!=null){_selected=pad;_chosen=-1;ShowSection(2);Refresh();return;}
            if(_chosen<0){ShowSection(0);SetStatus("Chọn một vệ binh ở thanh dưới trước.");return;}
            int cost=Price(_chosen);if(Gold<cost){SetStatus("Chưa đủ vàng để đặt quân.");return;}
            Gold-=cost;_units[pad]=new PracticeUnit{Hero=_chosen,Invested=cost};_selected=pad;_unitImages[pad].gameObject.SetActive(true);
            _idleImages[pad].Configure(_settings.SelectedAnimations.Clip(DefenderRoster.Id((DefenderKind)_chosen)+"_idle"));
            _chosen=-1;ShowSection(2);Refresh();SetStatus("Đã đặt vệ binh · Chạm Nâng cấp để thử tăng sao.");
        }
        private void Upgrade()
        {
            if(_selected<0||_units[_selected]==null)return;var unit=_units[_selected];if(unit.Tier>=3)return;
            int cost=Tiers(unit.Hero)[unit.Tier-1].UpgradeCost;if(Gold<cost){SetStatus("Chưa đủ vàng để nâng cấp.");return;}
            Gold-=cost;unit.Invested+=cost;unit.Tier++;Refresh();ShowSection(3);SetStatus("Đã nâng cấp · "+unit.Tier+" sao.");
        }
        private void Sell()
        {
            if(_selected<0||_units[_selected]==null)return;int refund=Mathf.FloorToInt(_units[_selected].Invested*_settings.SellFraction);
            Gold+=refund;_units[_selected]=null;_idleImages[_selected].Clear();_unitImages[_selected].gameObject.SetActive(false);_selected=-1;
            ShowSection(1);Refresh();SetStatus("Đã bán quân · +"+refund+" vàng.");
        }
        private void Refresh()
        {
            _goldLabel.text=Gold.ToString();
            for(int i=0;i<4;i++){_heroFrames[i].color=i==_chosen?new Color(.32f,.43f,.36f,.8f):Color.clear;_heroFrames[i].SetVerticesDirty();}
            for(int i=0;i<_units.Length;i++){_ranks[i].gameObject.SetActive(_units[i]!=null);if(_units[i]!=null)_ranks[i].SetStars(_units[i].Tier);}
            _selection.SetActive(_selected>=0&&_units[_selected]!=null);
            if(_selection.activeSelf)
            {
                var unit=_units[_selected];_selectionTitle.text=unit.Hero==0?"Cung thủ":DefenderRoster.Name((DefenderKind)unit.Hero);_selectionPortrait.sprite=Portrait(unit.Hero);_selectionStars.SetStars(unit.Tier);
                int cost=unit.Tier<3?Tiers(unit.Hero)[unit.Tier-1].UpgradeCost:0;_upgradeButton.interactable=unit.Tier<3&&Gold>=cost;
                _upgradePrice.text=unit.Tier<3?cost.ToString():"Tối đa";_upgradePrice.transform.parent.Find("Guide upgrade price diamond").gameObject.SetActive(unit.Tier<3);
                _sellPrice.text=Mathf.FloorToInt(unit.Invested*_settings.SellFraction).ToString();
            }
            RefreshPads();
        }
        private void RefreshPads()
        {
            if(_padHighlights==null)return;
            for(int i=0;i<_padHighlights.Length;i++){_padHighlights[i].color=(_chosen>=0&&_units[i]==null)||i==_selected?new Color(1,.91f,.57f):Color.clear;_padHighlights[i].SetVerticesDirty();}
        }
        private int Price(int hero)=>hero==0?_settings.ArcherPrice:hero==1?_settings.CannonPrice:hero==2?140:160;
        private DefenderTier[] Tiers(int hero)=>hero==0?_settings.ArcherTiers:hero==1?_settings.CannonTiers:hero==2?_settings.FrostTiers:_settings.LightningTiers;
        private Sprite Portrait(int hero)=>_dock!=null&&_dock.Portraits.Length>hero?_dock.Portraits[hero]:null;
        private void SetStatus(string value)=>_status.text=value.Normalize(NormalizationForm.FormC);
        private void OpenDrawing()
        {
            ShowSection(3);Drawing.Clear();SetDrawingFeedback("");_spellLayer.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(_spellLayer.transform.Find("Guide drawing panel/Close guide drawing").gameObject);
        }
        private void CloseDrawing(){if(!SpellVisible)return;_spellLayer.SetActive(false);EventSystem.current?.SetSelectedGameObject(_spellButton.gameObject);}
        public bool HandleBack(){if(!SpellVisible)return false;CloseDrawing();return true;}
        private void OnStrokeCompleted()=>SetDrawingFeedback("Đã ghi nét vẽ.");
        private void SetDrawingFeedback(string value)=>_spellLayer.transform.Find("Guide drawing panel/Guide drawing feedback").GetComponent<Text>().text=value;
        private void OnDisable(){if(_spellLayer!=null)_spellLayer.SetActive(false);}
        private void OnDestroy(){if(Drawing!=null)Drawing.StrokeCompleted-=OnStrokeCompleted;}
        private BattleHudShape Plate(Transform parent,string name,Rect rect,Color? color=null)
        {var p=BattleCommandHud.Plate(parent,name,rect);p.color=color??new Color(.11f,.23f,.27f);p.Border=new Color(.45f,.56f,.53f);p.Radius=7;p.Stroke=1;return p;}
        private BattleHudShape Icon(Transform parent,string name,Rect rect,BattleHudShape.Shape kind)
        {var icon=BattleCommandHud.Icon(parent,name,rect,kind);icon.color=CastleUi.Gold;return icon;}
        private Text Label(Transform parent,string name,string value,Rect rect,int size,Color color,TextAnchor align=TextAnchor.UpperLeft,bool heading=false)
        {var t=_ui.Label(parent,name,value.Normalize(NormalizationForm.FormC),rect,size,color,align);t.font=heading?_headingFont:_bodyFont;t.fontStyle=FontStyle.Normal;t.resizeTextForBestFit=false;return t;}
        private Button Button(Transform parent,string name,string caption,Rect rect,Action action)
        {
            var b=_ui.Button(parent,name,rect,action);var plate=Plate(b.transform,"Guide button artwork",new Rect(0,0,rect.width,rect.height));plate.raycastTarget=true;b.targetGraphic=plate;b.navigation=new Navigation{mode=Navigation.Mode.None};
            if(caption.Length>0)Label(b.transform,"Guide button label",caption,new Rect(4,0,rect.width-8,rect.height),20,Cream,TextAnchor.MiddleCenter);return b;
        }
        private Button DrawingButton(Transform parent,string name,string caption,Rect rect,Action action,bool primary=false)
        {
            var button=_ui.Button(parent,name,rect,action);
            var artwork=_ui.Card(button.transform,"Guide drawing button artwork",new Rect(0,0,rect.width,rect.height),
                primary?CastleUi.Gold:new Color(.10f,.22f,.26f),true);
            artwork.raycastTarget=true;button.targetGraphic=artwork;button.navigation=new Navigation{mode=Navigation.Mode.None};
            if(caption.Length>0)Label(button.transform,"Guide button label",caption,new Rect(10,0,rect.width-20,rect.height),22,primary?Ink:Cream,TextAnchor.MiddleCenter);
            return button;
        }
        private static void SetButtonCaption(Button button,Rect rect,int size)
        {var text=button.GetComponentInChildren<Text>();BattleDockUi.Place(text.rectTransform,button.transform,rect);text.fontSize=size;}
        private Text Currency(Transform parent,string name,Rect rect,string value,int size)
        {
            Icon(parent,name+" diamond",new Rect(rect.x,rect.y+(rect.height-12)/2,15,12),BattleHudShape.Shape.Diamond);
            return Label(parent,name,value,new Rect(rect.x+22,rect.y,rect.width-22,rect.height),size,Cream,TextAnchor.MiddleLeft);
        }
    }
}
