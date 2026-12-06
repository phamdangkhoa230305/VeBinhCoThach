using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleDeploymentDock : MonoBehaviour
    {
        private BattleSession _battle;
        private BattleDockAssets _art;
        private RectTransform _safe,_stage;
        private GameObject _controls,_selection;
        private RectTransform _controlsRect,_heroStrip,_goldBadge,_spellWheel;
        private int _visibleMask=-1;
        private readonly Button[] _heroes=new Button[4];
        private readonly Image[] _portraits=new Image[4];
        private readonly Text[] _prices=new Text[4];
        private readonly BattleHudShape[] _priceIcons=new BattleHudShape[4];
        private RectTransform _selectionRect;
        private Text _selectionTitle,_upgradeAmount,_sellAmount,_goldText;
        private Image _selectedPortrait;
        private BattleHudShape _selectionStars,_goldIcon,_upgradeIcon,_sellIcon;
        private RectTransform[] _rankBadges;
        private BattleHudShape[] _rankStars,_rankPulses;
        private int[] _rankTiers;
        private float[] _rankTimes;
        private Camera _worldCamera;
        private Canvas _canvas;
        private LineRenderer[] _pads;
        private Button _activate;
        private SelectedPlayerSpells _spells;
        private readonly Text[] _spellTimers=new Text[3];
        private readonly int[] _spellSeconds={-1,-1,-1};
        public Text SpellCooldownLabel(int spell)=>_spellTimers[spell];
        public GestureSpellPanel GesturePanel {get;private set;}
        public RectTransform Stage=>_stage;
        public Button HeroButton(DefenderKind kind)=>_heroes[(int)kind];
        public Button ActivateButton=>_activate;
        public Button UpgradeButton {get;private set;}
        public Button SellButton {get;private set;}
        public GameObject SelectionPanel=>_selection;
        public void Initialize(BattleSession battle,BattleDockAssets art,RectTransform safe,Text gold,Text title,Text stats,Text skill,Image skillFill,Button upgrade,Button sell,Button nextWave)
        {
            _battle=battle;_art=art;_safe=safe;
            UpgradeButton=upgrade;SellButton=sell;
            _canvas=safe.GetComponentInParent<Canvas>();_canvas.sortingLayerName="Effects";_canvas.sortingOrder=100;
            _stage=BattleDockUi.Rect(safe,"Battle deployment stage",new Rect(0,0,1600,900));
            _stage.anchorMin=_stage.anchorMax=_stage.pivot=new Vector2(.5f,.5f);_stage.anchoredPosition=Vector2.zero;
            var controls=BattleDockUi.Rect(_stage,"Deployment controls",new Rect(248,741,1104,141));_controls=controls.gameObject;_controlsRect=controls;
            var plate=BattleDockUi.Image(controls,"Hero strip",new Rect(0,0,924,141),art.HeroPlate);plate.raycastTarget=true;_heroStrip=(RectTransform)plate.transform;
            string[] names={"Cung thủ","Hỏa Tinh","Băng Lam","Lôi Vũ"};
            for(int i=0;i<4;i++)
            {
                var kind=(DefenderKind)i;
                var button=BattleDockUi.Button(plate.transform,"Deploy "+DefenderRoster.Id(kind),new Rect(15+i*225,22,219,104),null,()=>battle.BeginPlacement(kind));_heroes[i]=button;
                _portraits[i]=BattleDockUi.Image(button.transform,"Portrait",new Rect(3,7,90,90),art.Portraits[i]);
                BattleDockUi.Text(button.transform,"Name",new Rect(104,16,112,36),names[i],art.InterfaceFont,18,BattleDockUi.Cream);
                _prices[i]=BattleDockUi.Text(button.transform,"Price",new Rect(124,55,92,30),"",art.InterfaceFont,18,BattleDockUi.Gold);
                _priceIcons[i]=BattleCommandHud.Icon(button.transform,"Currency",new Rect(104,65,15,11),BattleHudShape.Shape.Diamond);
            }
            var badge=BattleDockUi.Image(controls,"Gold badge",new Rect(378,-22,168,42),art.GoldPlate);
            _goldBadge=(RectTransform)badge.transform;
            BattleDockUi.Place((RectTransform)gold.transform,badge.transform,new Rect(5,0,158,42));gold.font=art.InterfaceFont;gold.fontSize=22;gold.resizeTextForBestFit=false;gold.alignment=TextAnchor.MiddleLeft;gold.color=BattleDockUi.Cream;_goldText=gold;
            _goldIcon=BattleCommandHud.Icon(badge.transform,"Currency",new Rect(40,15,17,12),BattleHudShape.Shape.Diamond);
            var wheel=BattleDockUi.Image(controls,"Three spell sectors",new Rect(945,0,141,141),art.SpellWheel);wheel.raycastTarget=true;
            _spellWheel=(RectTransform)wheel.transform;
            _activate=BattleDockUi.Button(wheel.transform,"Activate drawing",new Rect(37.5f,37.5f,66,66),art.ActivateDisc,()=>GesturePanel.Open());
            BattleDockUi.Text(_activate.transform,"Label",new Rect(9,11,48,44),"KÍCH\nHOẠT",art.InterfaceFont,14,new Color(.12f,.2f,.22f),TextAnchor.MiddleCenter);
            // Each sector has an independent cooldown. Non-interactive badges stay inside the rim.
            Rect[] timerBounds={new Rect(50,10,42,24),new Rect(85,99,34,22),new Rect(22,99,34,22)};
            for(int i=0;i<3;i++)
            {
                var badgePlate=BattleCommandHud.Plate(wheel.transform,"Spell cooldown badge "+i,timerBounds[i]);
                badgePlate.Radius=8;badgePlate.Stroke=1;badgePlate.Border=new Color(.68f,.61f,.40f);
                badgePlate.color=new Color(.025f,.075f,.095f,.97f);
                _spellTimers[i]=BattleDockUi.Text(badgePlate.transform,"Spell cooldown seconds "+i,
                    new Rect(0,0,timerBounds[i].width,timerBounds[i].height),"",art.InterfaceFont,16,
                    new Color(1,.95f,.81f),TextAnchor.MiddleCenter);
                badgePlate.gameObject.SetActive(false);
            }
            var selectionPlate=BattleCommandHud.Plate(_stage,"Selected defender actions",new Rect(24,746,260,132));selectionPlate.Radius=8;selectionPlate.Border=new Color(.76f,.67f,.45f);selectionPlate.color=new Color(.16f,.28f,.32f);selectionPlate.raycastTarget=true;
            _selection=selectionPlate.gameObject;_selectionRect=selectionPlate.rectTransform;
            _selectedPortrait=BattleDockUi.Image(_selection.transform,"Selected portrait",new Rect(9,7,43,46),art.Portraits[0]);_selectedPortrait.preserveAspect=true;
            BattleDockUi.Place((RectTransform)title.transform,_selection.transform,new Rect(59,7,121,46));title.font=art.InterfaceFont;title.fontSize=21;title.resizeTextForBestFit=false;title.alignment=TextAnchor.MiddleLeft;title.color=BattleDockUi.Cream;title.fontStyle=FontStyle.Normal;_selectionTitle=title;
            _selectionStars=BattleCommandHud.Icon(_selection.transform,"Selected rank stars",new Rect(184,20,60,19),BattleHudShape.Shape.Stars);
            stats.gameObject.SetActive(false);if(skill!=null)skill.gameObject.SetActive(false);if(skillFill!=null)skillFill.gameObject.SetActive(false);
            StyleAction(upgrade,new Rect(10,63,116,57),new Color(.15f,.32f,.37f));
            StyleAction(sell,new Rect(134,63,116,57),new Color(.16f,.26f,.30f));
            _upgradeAmount=BattleDockUi.Text(upgrade.transform,"Currency amount",new Rect(20,29,75,23),"",art.InterfaceFont,17,BattleDockUi.Cream,TextAnchor.MiddleLeft);
            _sellAmount=BattleDockUi.Text(sell.transform,"Currency amount",new Rect(20,29,75,23),"",art.InterfaceFont,17,BattleDockUi.Cream,TextAnchor.MiddleLeft);
            _upgradeIcon=BattleCommandHud.Icon(upgrade.transform,"Currency",new Rect(20,35,15,11),BattleHudShape.Shape.Diamond);
            _sellIcon=BattleCommandHud.Icon(sell.transform,"Currency",new Rect(20,35,15,11),BattleHudShape.Shape.Diamond);
            var top=safe.Find("Top bar");nextWave.transform.SetParent(top,false);nextWave.transform.SetSiblingIndex(2);
            var layout=nextWave.GetComponent<LayoutElement>()??nextWave.gameObject.AddComponent<LayoutElement>();layout.minWidth=225;layout.preferredWidth=225;layout.flexibleWidth=0;
            nextWave.GetComponentInChildren<Text>().fontSize=19;
            GesturePanel=gameObject.AddComponent<GestureSpellPanel>();GesturePanel.Initialize(battle,_stage,art);
            CreatePadRings();CreateRankBadges();RefreshLayout();Refresh();
        }
        private void StyleAction(Button button,Rect bounds,Color color)
        {
            BattleDockUi.Place((RectTransform)button.transform,_selection.transform,bounds);
            var image=button.GetComponent<Image>();if(image!=null){image.sprite=null;image.color=Color.clear;image.raycastTarget=false;}
            var plate=BattleCommandHud.Plate(button.transform,"Action background",new Rect(0,0,bounds.width,bounds.height));plate.transform.SetAsFirstSibling();plate.Radius=5;plate.color=color;plate.Border=new Color(.67f,.64f,.48f);plate.raycastTarget=true;button.targetGraphic=plate;
            var label=button.GetComponentInChildren<Text>();BattleDockUi.Place(label.rectTransform,button.transform,new Rect(2,4,bounds.width-4,25));label.font=_art.InterfaceFont;label.resizeTextForBestFit=false;label.fontSize=18;label.fontStyle=FontStyle.Normal;label.alignment=TextAnchor.MiddleCenter;label.color=BattleDockUi.Cream;label.raycastTarget=false;
        }
        private static void Money(Text text,BattleHudShape icon,int amount,Rect region)
        {
            // Dynamic fonts round glyph advances differently at each canvas
            // scale. Keep breathing room for the final digit after a resize.
            text.text=amount.ToString();float width=Mathf.Min(Mathf.Ceil(text.preferredWidth)+8,region.width-24),start=region.x+(region.width-width-23)*.5f;
            BattleDockUi.Place(text.rectTransform,text.transform.parent,new Rect(start+23,region.y,width,region.height));
            BattleDockUi.Place(icon.rectTransform,icon.transform.parent,new Rect(start,region.y+(region.height-11)*.5f,15,11));
        }
        private void CreateRankBadges()
        {
            _worldCamera=Camera.main;int count=_battle.Settings.Level.Pads.Length;
            _rankBadges=new RectTransform[count];_rankStars=new BattleHudShape[count];_rankPulses=new BattleHudShape[count];_rankTiers=new int[count];_rankTimes=new float[count];
            for(int i=0;i<count;i++)
            {
                var root=BattleDockUi.Rect(_stage,"Defender rank "+i,new Rect(0,0,80,46));root.pivot=new Vector2(.5f,.5f);_rankBadges[i]=root;
                _rankPulses[i]=BattleCommandHud.Icon(root,"Upgrade pulse",new Rect(-5,-5,90,34),BattleHudShape.Shape.EllipseRing);_rankPulses[i].gameObject.SetActive(false);
                var plate=BattleCommandHud.Plate(root,"Rank badge",new Rect(8,26,64,24));plate.Radius=12;plate.Stroke=1;plate.Border=new Color(.7f,.65f,.46f);plate.color=new Color(.07f,.18f,.22f,.96f);
                _rankStars[i]=BattleCommandHud.Icon(plate.transform,"Stars",new Rect(4,4,56,16),BattleHudShape.Shape.Stars);
                root.gameObject.SetActive(false);
            }
        }
        private void RefreshRanks(bool visible)
        {
            for(int i=0;i<_rankBadges.Length;i++)
            {
                var tower=_battle.TowerAt(i);_rankBadges[i].gameObject.SetActive(tower!=null&&visible);
                if(tower==null){_rankTiers[i]=0;_rankTimes[i]=0;continue;}
                int tier=tower.Tier+1;if(_rankTiers[i]>0&&tier>_rankTiers[i])_rankTimes[i]=.8f;
                _rankTiers[i]=tier;_rankStars[i].SetStars(tier);
                var plate=(RectTransform)_rankStars[i].transform.parent;float width=22+18*(tier-1);
                BattleDockUi.Place(plate,_rankBadges[i],new Rect((80-width)*.5f,26,width,24));BattleDockUi.Place(_rankStars[i].rectTransform,plate,new Rect(4,4,width-8,16));
            }
        }
        public BattleHudShape RankStarsAt(int pad)=>_rankStars[pad];
        private void FitRankBadges()
        {
            if(_rankBadges==null||_worldCamera==null)return;
            Camera ui=_canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:_canvas.worldCamera;
            for(int i=0;i<_rankBadges.Length;i++)
            {
                if(!_rankBadges[i].gameObject.activeSelf)continue;
                Vector2 point;RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage,_worldCamera.WorldToScreenPoint(LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[i])),ui,out point);
                _rankBadges[i].localPosition=new Vector3(point.x,point.y,0);
                _rankTimes[i]=Mathf.Max(0,_rankTimes[i]-(_battle.Paused?0:Time.deltaTime));float pulse=_rankTimes[i]/.8f;
                _rankPulses[i].gameObject.SetActive(pulse>0);if(pulse<=0)continue;
                _rankPulses[i].color=new Color(1,.86f,.5f,pulse);_rankPulses[i].transform.localScale=Vector3.one*(2-pulse);
            }
        }
        private void CreatePadRings()
        {
            _pads=new LineRenderer[_battle.Settings.Level.Pads.Length];
            for(int i=0;i<_pads.Length;i++)
            {
                var go=new GameObject("Available pad "+i);go.transform.SetParent(_battle.transform,false);go.transform.position=LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[i]);
                var line=go.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=48;line.widthMultiplier=.045f;line.sharedMaterial=_battle.Settings.SpriteMaterial;
                line.startColor=line.endColor=new Color(.94f,.82f,.5f,.85f);line.sortingLayerName="Effects";line.sortingOrder=2500;
                for(int j=0;j<48;j++){float a=j*Mathf.PI*2/48;line.SetPosition(j,new Vector3(Mathf.Cos(a)*.55f,Mathf.Sin(a)*.28f,0));}
                line.enabled=false;_pads[i]=line;
            }
        }
        public void RefreshLayout()
        {
            if(_stage==null)return;float scale=Mathf.Min(_safe.rect.width/1600,_safe.rect.height/900);_stage.localScale=Vector3.one*scale;
        }
        private void Start()=>_spells=_battle.GetComponent<SelectedPlayerSpells>();
        private void LateUpdate(){RefreshLayout();FitRankBadges();RefreshSpellCooldowns();}
        private void RefreshSpellCooldowns()
        {
            if(_spells==null)return;
            for(int i=0;i<_spellTimers.Length;i++)
            {
                int seconds=Mathf.CeilToInt(_spells.Remaining(i));
                if(seconds==_spellSeconds[i])continue;
                _spellSeconds[i]=seconds;
                _spellTimers[i].text=seconds>0?seconds.ToString()+"s":"";
                _spellTimers[i].transform.parent.gameObject.SetActive(seconds>0);
            }
        }
        private void RefreshRosterLayout(int mask)
        {
            if(_visibleMask==mask)return;
            _visibleMask=mask;int count=0;
            for(int i=0;i<_heroes.Length;i++)
            {
                bool visible=(mask&(1<<i))!=0;_heroes[i].gameObject.SetActive(visible);
                if(!visible)continue;
                ((RectTransform)_heroes[i].transform).anchoredPosition=new Vector2(15+count*225,-22);count++;
            }
            // Preserve portrait sizes; remove absent slots instead of spreading the survivors.
            float stripWidth=count==0?0:24+count*225;
            float wheelX=count==0?0:stripWidth+21;
            float totalWidth=wheelX+141;
            _heroStrip.gameObject.SetActive(count>0);_goldBadge.gameObject.SetActive(count>0);
            _heroStrip.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,stripWidth);
            _goldBadge.anchoredPosition=new Vector2((stripWidth-_goldBadge.rect.width)*.5f,22);
            _spellWheel.anchoredPosition=new Vector2(wheelX,0);
            _controlsRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,totalWidth);
            float groupWidth=totalWidth+282,start=(1600-groupWidth)*.5f;
            _selectionRect.anchoredPosition=new Vector2(start,-745.5f);
            _controlsRect.anchoredPosition=new Vector2(start+282,-741);
        }
        public void Refresh()
        {
            bool over=_battle.Phase==BattlePhase.Victory||_battle.Phase==BattlePhase.Defeat;_controls.SetActive(!over);_selection.SetActive(!over&&_battle.SelectedTower!=null);
            int visibleMask=0;for(int i=0;i<4;i++)if(_battle.CanDeploy((DefenderKind)i))visibleMask|=1<<i;
            RefreshRosterLayout(visibleMask);
            for(int i=0;i<4;i++)
            {
                var kind=(DefenderKind)i;bool available=_battle.CanDeploy(kind);bool selected=_battle.PlacementArmed&&_battle.SelectedKind==kind;
                _heroes[i].interactable=_battle.CanManage&&available&&_battle.Wallet.Gold>=_battle.Price(kind);
                _portraits[i].sprite=selected?_art.SelectedPortraits[i]:_art.Portraits[i];
                _portraits[i].color=available?Color.white:new Color(.45f,.51f,.52f,.65f);
                _prices[i].text=available?_battle.Price(kind).ToString():"—";_prices[i].color=available?BattleDockUi.Gold:BattleDockUi.Muted;_priceIcons[i].gameObject.SetActive(available);
            }
            Money(_goldText,_goldIcon,_battle.Wallet.Gold,new Rect(5,0,158,42));
            var tower=_battle.SelectedTower;
            if(tower!=null)
            {
                _selectionTitle.text=tower.DisplayName;_selectedPortrait.sprite=_art.Portraits[(int)tower.Kind];_selectionStars.SetStars(tower.Tier+1);
                bool max=tower.Tier>=tower.Tiers.Length-1;
                _upgradeAmount.gameObject.SetActive(!max);_upgradeIcon.gameObject.SetActive(!max);
                if(!max)Money(_upgradeAmount,_upgradeIcon,tower.Stats.UpgradeCost,new Rect(4,29,108,23));
                Money(_sellAmount,_sellIcon,_battle.SelectedSellValue,new Rect(4,29,108,23));
            }
            RefreshRanks(!over);
            _activate.interactable=_battle.CanManage;
            RefreshSpellCooldowns();
            for(int i=0;i<_pads.Length;i++)_pads[i].enabled=_battle.CanManage&&_battle.PlacementArmed&&_battle.TowerAt(i)==null;
        }
    }
}
