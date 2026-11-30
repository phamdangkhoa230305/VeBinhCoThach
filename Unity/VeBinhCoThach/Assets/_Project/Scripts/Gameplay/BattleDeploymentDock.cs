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
        private LineRenderer[] _pads;
        private Button _activate;
        public GestureSpellPanel GesturePanel {get;private set;}
        public RectTransform Stage=>_stage;
        public Button HeroButton(DefenderKind kind)=>_heroes[(int)kind];
        public Button ActivateButton=>_activate;
        public void Initialize(BattleSession battle,BattleDockAssets art,RectTransform safe,Text gold,Text title,Text stats,Text skill,Image skillFill,Button upgrade,Button sell,Button nextWave)
        {
            _battle=battle;_art=art;_safe=safe;
            var canvas=safe.GetComponentInParent<Canvas>();canvas.sortingLayerName="Effects";canvas.sortingOrder=100;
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
                _prices[i]=BattleDockUi.Text(button.transform,"Price",new Rect(104,55,112,30),"",art.InterfaceFont,18,BattleDockUi.Gold);
            }
            var badge=BattleDockUi.Image(controls,"Gold badge",new Rect(378,-22,168,42),art.GoldPlate);
            _goldBadge=(RectTransform)badge.transform;
            BattleDockUi.Place((RectTransform)gold.transform,badge.transform,new Rect(5,0,158,42));gold.fontSize=22;gold.alignment=TextAnchor.MiddleCenter;gold.color=new Color(.9f,.79f,.55f);
            var wheel=BattleDockUi.Image(controls,"Three spell sectors",new Rect(945,0,141,141),art.SpellWheel);wheel.raycastTarget=true;
            _spellWheel=(RectTransform)wheel.transform;
            _activate=BattleDockUi.Button(wheel.transform,"Activate drawing",new Rect(37.5f,37.5f,66,66),art.ActivateDisc,()=>GesturePanel.Open());
            BattleDockUi.Text(_activate.transform,"Label",new Rect(9,11,48,44),"KÍCH\nHOẠT",art.InterfaceFont,14,new Color(.12f,.2f,.22f),TextAnchor.MiddleCenter);
            _selection=BattleDockUi.Image(_stage,"Selected defender actions",new Rect(475,574,650,146),art.HeroPlate).gameObject;
            BattleDockUi.Place((RectTransform)title.transform,_selection.transform,new Rect(22,12,312,38));title.fontSize=18;
            BattleDockUi.Place((RectTransform)stats.transform,_selection.transform,new Rect(22,50,312,43));stats.fontSize=16;
            if(skill!=null){BattleDockUi.Place((RectTransform)skill.transform,_selection.transform,new Rect(22,98,606,30));skill.resizeTextForBestFit=false;skill.fontSize=15;skill.alignment=TextAnchor.MiddleLeft;}
            if(skillFill!=null)BattleDockUi.Place((RectTransform)skillFill.transform,_selection.transform,new Rect(22,133,606,4));
            BattleDockUi.Place((RectTransform)upgrade.transform,_selection.transform,new Rect(350,19,140,74));
            BattleDockUi.Place((RectTransform)sell.transform,_selection.transform,new Rect(500,19,130,74));
            foreach(var label in upgrade.GetComponentsInChildren<Text>())label.fontSize=18;
            foreach(var label in sell.GetComponentsInChildren<Text>())label.fontSize=18;
            var top=safe.Find("Top bar");nextWave.transform.SetParent(top,false);nextWave.transform.SetSiblingIndex(2);
            var layout=nextWave.GetComponent<LayoutElement>()??nextWave.gameObject.AddComponent<LayoutElement>();layout.minWidth=225;layout.preferredWidth=225;layout.flexibleWidth=0;
            nextWave.GetComponentInChildren<Text>().fontSize=19;
            GesturePanel=gameObject.AddComponent<GestureSpellPanel>();GesturePanel.Initialize(battle,_stage,art);
            CreatePadRings();RefreshLayout();Refresh();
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
        private void LateUpdate()=>RefreshLayout();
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
            _controlsRect.anchoredPosition=new Vector2((1600-totalWidth)*.5f,-741);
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
                _prices[i].text=available?"◈ "+_battle.Price(kind):"—";_prices[i].color=available?BattleDockUi.Gold:BattleDockUi.Muted;
            }
            _activate.interactable=_battle.CanManage;
            for(int i=0;i<_pads.Length;i++)_pads[i].enabled=_battle.CanManage&&_battle.PlacementArmed&&_battle.TowerAt(i)==null;
        }
    }
}
