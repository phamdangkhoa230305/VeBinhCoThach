using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
    public static class ForestBattleBuilder
    {
        private const string Root="Assets/_Project";
        private static readonly Color Ink=new Color(.035f,.095f,.12f,.97f);
        private static readonly Color Gold=new Color(.86f,.73f,.46f);
        private static Font _font;
        private static Text[] _labels;
        private static Button[] _buttons;
        public static void Install()
        {
            if(AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"/ScriptableObjects/Gameplay/ForestBattle.asset")!=null)
                throw new InvalidOperationException("Forest gameplay already installed. Edit settings/prefabs directly; do not reset tuned data.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)
                if(EditorSceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save current scene edits before installing gameplay.");
            Directory.CreateDirectory(Root+"/Prefabs/Gameplay");Directory.CreateDirectory(Root+"/ScriptableObjects/Gameplay");
            AssetDatabase.Refresh();
            _font=AssetDatabase.LoadAssetAtPath<Font>(Root+"/Art/Fonts/Campaign/Lora-SemiBold.ttf");
            var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Art/SpriteUnlit.mat");
            var slime=EnemyPrefab("slime");var wolf=EnemyPrefab("wolf");
            var archer=ArcherPrefab();var arrow=ArrowPrefab(material);
            const string path=Root+"/ScriptableObjects/Gameplay/ForestBattle.asset";
            var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>(path);
            if(settings==null){settings=ScriptableObject.CreateInstance<BattleSettings>();AssetDatabase.CreateAsset(settings,path);}
            settings.Catalog=AssetDatabase.LoadAssetAtPath<ProjectCatalog>(Root+"/ScriptableObjects/ProjectCatalog.asset");
            settings.Level=settings.Catalog.Levels.Single(l=>l.Id=="forest");
            settings.ArcherPrefab=archer;settings.ArrowPrefab=arrow;settings.SpriteMaterial=material;
            settings.StartingGold=240;settings.CastleHealth=20;settings.ArcherPrice=90;
            settings.Enemies=new[]{new EnemyStats{Id="slime",Prefab=slime,Health=40,Speed=1.65f,Bounty=12},new EnemyStats{Id="wolf",Prefab=wolf,Health=55,Speed=2.5f,Bounty=16}};
            settings.ArcherTiers=new[]{new DefenderTier{Damage=18,Range=4.6f,AttackPeriod=1.3f,UpgradeCost=110},new DefenderTier{Damage=29,Range=5.3f,AttackPeriod=1.14f,UpgradeCost=160},new DefenderTier{Damage=46,Range=6.1f,AttackPeriod=.98f,UpgradeCost=0}};
            settings.Waves=new[]{
                Wave("Đợt 1 • Slime đang tiến vào rừng",1,25,new SpawnGroup{EnemyIndex=0,Count=6,Interval=1.35f}),
                Wave("Đợt 2 • Sói xuất hiện!",1.1f,30,new SpawnGroup{EnemyIndex=0,Count=5,Interval=1.1f},new SpawnGroup{EnemyIndex=1,Count=3,Interval=1.4f}),
                Wave("Đợt 3 • Củng cố phòng tuyến",1.25f,35,new SpawnGroup{EnemyIndex=0,Count=6,Interval=1},new SpawnGroup{EnemyIndex=1,Count=4,Interval=1.2f}),
                Wave("Đợt 4 • Bầy sói tăng tốc",1.5f,40,new SpawnGroup{EnemyIndex=1,Count=7,Interval=1.05f},new SpawnGroup{EnemyIndex=0,Count=5,Interval=.85f}),
                Wave("Đợt 5 • Làn sóng dồn dập",1.8f,45,new SpawnGroup{EnemyIndex=0,Count=8,Interval=.8f},new SpawnGroup{EnemyIndex=1,Count=6,Interval=1}),
                Wave("Đợt cuối • Giữ vững Rừng Cổ Thạch!",2.1f,60,new SpawnGroup{EnemyIndex=1,Count=8,Interval=.9f},new SpawnGroup{EnemyIndex=0,Count=10,Interval=.7f})};
            EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Root+"/Scenes/ForestBattle.unity");
            if(UnityEngine.Object.FindFirstObjectByType<BattleSession>()!=null) throw new InvalidOperationException("Forest gameplay already exists. Update it explicitly; do not rebuild over scene edits.");
            var oldUI=GameObject.Find("UI");if(oldUI!=null) UnityEngine.Object.DestroyImmediate(oldUI);
            Camera.main.gameObject.AddComponent<BattleCameraFit>();
            var root=new GameObject("Forest Battle");
            var battle=root.AddComponent<BattleSession>();var spawner=root.AddComponent<BattleSpawner>();var waves=root.AddComponent<WaveDirector>();
            var selection=new GameObject("Selection").AddComponent<BattleSelection>();selection.transform.SetParent(root.transform,false);selection.Configure(material);
            var hud=CreateHud(settings);
            battle.Configure(settings,spawner,waves,hud,selection);
            CreatePadTargets(battle,settings);
            EditorSceneManager.SaveOpenScenes();
            ConfigureCampaignGates();ConfigureGalleries();
            EditorSceneManager.OpenScene(Root+"/Scenes/ForestBattle.unity");
            Debug.Log("VE_BINH_FOREST_INSTALLED: 6 waves, 8 pads, archer economy/combat, win/lose and local campaign unlocks.");
        }
        private static BattleWave Wave(string title,float hp,int bonus,params SpawnGroup[] groups)
        {return new BattleWave{Title=title,HealthMultiplier=hp,ClearBonus=bonus,Groups=groups};}
        private static EnemyAgent EnemyPrefab(string id)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+id+".prefab");
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(source);instance.name="Enemy_"+id;
            if(instance.GetComponent<BattleActorView>()==null)instance.AddComponent<BattleActorView>();
            instance.AddComponent<EnemyAgent>();
            var asset=PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/Gameplay/Enemy_"+id+".prefab");
            UnityEngine.Object.DestroyImmediate(instance);return asset.GetComponent<EnemyAgent>();
        }
        private static ArcherTower ArcherPrefab()
        {
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/archer.prefab"));
            instance.name="ArcherTower";
            if(instance.GetComponent<BattleActorView>()==null)instance.AddComponent<BattleActorView>();
            instance.AddComponent<ArcherTower>();
            var asset=PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/Gameplay/ArcherTower.prefab");
            UnityEngine.Object.DestroyImmediate(instance);return asset.GetComponent<ArcherTower>();
        }
        private static ArrowProjectile ArrowPrefab(Material material)
        {
            var instance=new GameObject("ArrowProjectile");instance.AddComponent<ArrowProjectile>().Configure(material);
            var asset=PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/Gameplay/ArrowProjectile.prefab");
            UnityEngine.Object.DestroyImmediate(instance);return asset.GetComponent<ArrowProjectile>();
        }
        private static RectTransform Rect(string name,Transform parent,Vector2 position,Vector2 size)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;return rect;
        }
        private static void Fill(RectTransform rect,Vector2 minimum,Vector2 maximum,Vector2 minOffset,Vector2 maxOffset)
        {rect.anchorMin=minimum;rect.anchorMax=maximum;rect.offsetMin=minOffset;rect.offsetMax=maxOffset;}
        private static Image Panel(RectTransform rect,Color color)
        {var image=rect.gameObject.AddComponent<Image>();image.color=color;return image;}
        private static Text Text(Transform parent,string text,int size=24,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var rect=Rect(text,parent,Vector2.zero,new Vector2(200,60));var label=rect.gameObject.AddComponent<Text>();
            label.font=_font;label.text=text;label.fontSize=size;label.fontStyle=FontStyle.Normal;label.alignment=align;label.color=new Color(.97f,.94f,.83f);label.raycastTarget=false;
            label.resizeTextForBestFit=true;label.resizeTextMinSize=14;label.resizeTextMaxSize=size;
            var shadow=rect.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.45f);shadow.effectDistance=new Vector2(1,-1);
            return label;
        }
        private static Text Label(Transform parent,BattleLabel id,string text,int size=24)
        {var label=Text(parent,text,size);_labels[(int)id]=label;return label;}
        private static void Width(GameObject go,float width,float flexible=0)
        {var layout=go.AddComponent<LayoutElement>();layout.minWidth=width;layout.preferredWidth=width;layout.flexibleWidth=flexible;}
        private static HorizontalLayoutGroup Row(RectTransform rect,int padding=0,int spacing=12)
        {
            var row=rect.gameObject.AddComponent<HorizontalLayoutGroup>();row.padding=new RectOffset(padding,padding,padding,padding);row.spacing=spacing;
            row.childAlignment=TextAnchor.MiddleCenter;row.childControlWidth=true;row.childControlHeight=true;row.childForceExpandWidth=false;row.childForceExpandHeight=true;return row;
        }
        private static Button Button(Transform parent,BattleControl id,BattleLabel? labelId,string text,bool primary=false)
        {
            var rect=Rect(id.ToString(),parent,Vector2.zero,new Vector2(200,72));Panel(rect,primary?Gold:new Color(.13f,.25f,.27f));
            var outline=rect.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.74f,.64f,.4f,.8f);outline.effectDistance=new Vector2(1,-1);
            var button=rect.gameObject.AddComponent<Button>();var colors=button.colors;colors.highlightedColor=new Color(1,.94f,.74f);colors.disabledColor=new Color(.45f,.5f,.48f,.7f);button.colors=colors;
            var label=Text(rect,text,24);if(primary)label.color=new Color(.05f,.13f,.15f);
            Fill(label.rectTransform,Vector2.zero,Vector2.one,new Vector2(8,4),new Vector2(-8,-4));
            _buttons[(int)id]=button;if(labelId.HasValue)_labels[(int)labelId.Value]=label;
            return button;
        }

        internal static BattleHud CreateHud(BattleSettings settings)
        {
            _font=AssetDatabase.LoadAssetAtPath<Font>(Root+"/Art/Fonts/Campaign/Lora-SemiBold.ttf");
            _labels=new Text[Enum.GetValues(typeof(BattleLabel)).Length];_buttons=new Button[Enum.GetValues(typeof(BattleControl)).Length];
            var root=new GameObject("Battle HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var safe=Rect("Safe area",root.transform,Vector2.zero,Vector2.zero);Fill(safe,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);safe.gameObject.AddComponent<BattleSafeArea>();
            var header=Rect("Top bar",safe,Vector2.zero,Vector2.zero);Fill(header,new Vector2(0,1),Vector2.one,new Vector2(12,-94),new Vector2(-12,-10));Panel(header,Ink);Row(header,10,12);
            Width(Button(header,BattleControl.Menu,null,"CHỌN ẢI").gameObject,130);
            var title=Text(header,settings.Level.DisplayName.ToUpperInvariant(),27);title.color=Gold;Width(title.gameObject,240,1);
            Width(Label(header,BattleLabel.Gold,"VÀNG 240").gameObject,170,1);
            Width(Label(header,BattleLabel.Castle,"THÀNH 20/20").gameObject,200,1);
            Width(Label(header,BattleLabel.Wave,"ĐỢT 0/6").gameObject,150,1);
            Width(Label(header,BattleLabel.Enemies,"QUÁI 0").gameObject,120,1);
            Width(Button(header,BattleControl.Speed,BattleLabel.Speed,"TỐC ĐỘ ×1").gameObject,150);
            Width(Button(header,BattleControl.Pause,BattleLabel.Pause,"TẠM DỪNG").gameObject,150);
            var bottom=Rect("Bottom command bar",safe,Vector2.zero,Vector2.zero);Fill(bottom,Vector2.zero,new Vector2(1,0),new Vector2(12,10),new Vector2(-12,184));Panel(bottom,Ink);
            var hint=Label(bottom,BattleLabel.Hint,"Chọn một bệ trống để đặt Cung thủ.",20);
            Fill(hint.rectTransform,new Vector2(0,1),Vector2.one,new Vector2(20,-42),new Vector2(-20,-4));hint.color=new Color(.74f,.84f,.75f);
            var row=Rect("Commands",bottom,Vector2.zero,Vector2.zero);Fill(row,Vector2.zero,Vector2.one,new Vector2(18,12),new Vector2(-18,-46));Row(row,0,16);
            var portrait=Rect("Archer portrait",row,Vector2.zero,new Vector2(95,120));var image=Panel(portrait,Color.white);image.sprite=settings.Catalog.Clips.Single(c=>c.Id=="archer_idle").Frames[0];image.preserveAspect=true;image.raycastTarget=false;Width(portrait.gameObject,100);
            var details=Rect("Selected defender",row,Vector2.zero,new Vector2(460,120));Width(details.gameObject,330,1);
            var vertical=details.gameObject.AddComponent<VerticalLayoutGroup>();vertical.childControlHeight=true;vertical.childControlWidth=true;vertical.childForceExpandWidth=true;vertical.childForceExpandHeight=true;vertical.spacing=3;
            Label(details,BattleLabel.SelectionTitle,"CUNG THỦ GIÓ",28).color=Gold;
            Label(details,BattleLabel.SelectionStats,"Sát thương 18 • Tầm 4.6",22);
            var actions=Rect("Build upgrade sell",row,Vector2.zero,new Vector2(430,110));Width(actions.gameObject,430);Row(actions,0,12);
            Width(Button(actions,BattleControl.Build,BattleLabel.Build,"ĐẶT CUNG THỦ\n90 VÀNG",true).gameObject,208);
            Width(Button(actions,BattleControl.Upgrade,BattleLabel.Upgrade,"NÂNG CẤP\n110 VÀNG",true).gameObject,208);
            Width(Button(actions,BattleControl.Sell,BattleLabel.Sell,"BÁN QUÂN\n+63 VÀNG").gameObject,208);
            Width(Button(row,BattleControl.NextWave,BattleLabel.NextWave,"BẮT ĐẦU ĐỢT 1",true).gameObject,275);
            var overlay=Rect("Battle outcome",safe,Vector2.zero,Vector2.zero);Fill(overlay,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);Panel(overlay,new Color(.015f,.04f,.055f,.88f));
            var card=Rect("Outcome card",overlay,Vector2.zero,new Vector2(940,650));Panel(card,Ink);var border=card.gameObject.AddComponent<Outline>();border.effectColor=Gold;border.effectDistance=new Vector2(2,-2);
            var resultTitle=Label(card,BattleLabel.ResultTitle,"CHIẾN THẮNG",48);resultTitle.rectTransform.anchoredPosition=new Vector2(0,240);resultTitle.rectTransform.sizeDelta=new Vector2(860,90);resultTitle.color=Gold;
            var body=Label(card,BattleLabel.ResultBody,"Rừng Cổ Thạch đã được bảo vệ.",28);body.rectTransform.anchoredPosition=new Vector2(0,25);body.rectTransform.sizeDelta=new Vector2(850,320);
            var retry=Button(card,BattleControl.Retry,null,"CHƠI LẠI",true);retry.GetComponent<RectTransform>().anchoredPosition=new Vector2(-170,-215);retry.GetComponent<RectTransform>().sizeDelta=new Vector2(300,80);
            var menu=Button(card,BattleControl.ResultMenu,null,"CHỌN ẢI");menu.GetComponent<RectTransform>().anchoredPosition=new Vector2(170,-215);menu.GetComponent<RectTransform>().sizeDelta=new Vector2(300,80);
            var save=Button(card,BattleControl.SaveRetry,null,"LƯU LẠI TIẾN TRÌNH");save.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-285);save.GetComponent<RectTransform>().sizeDelta=new Vector2(450,48);
            overlay.gameObject.SetActive(false);
            var hud=root.AddComponent<BattleHud>();hud.Configure(_labels,_buttons,overlay.gameObject);return hud;
        }
        internal static void CreatePadTargets(BattleSession battle,BattleSettings settings)
        {
            var canvas=new GameObject("Placement targets",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));
            var component=canvas.GetComponent<Canvas>();component.renderMode=RenderMode.WorldSpace;component.worldCamera=Camera.main;component.sortingLayerName="Effects";component.sortingOrder=20;
            var rect=(RectTransform)canvas.transform;rect.sizeDelta=new Vector2(3200,1600);rect.localScale=Vector3.one*.01f;
            for(int i=0;i<settings.Level.Pads.Length;i++)
            {
                Vector3 position=LevelDefinition.MapToWorld(settings.Level.Pads[i]);
                var target=Rect("Bệ "+(i+1).ToString("00"),rect,new Vector2(position.x*100,position.y*100+55),new Vector2(130,170));
                Panel(target,new Color(1,1,1,0));var button=target.gameObject.AddComponent<Button>();button.transition=Selectable.Transition.None;
                target.gameObject.AddComponent<PlacementPadButton>().Configure(battle,i);
            }
        }
        public static void RefreshCampaignPresentation() { ConfigureCampaignGates();ConfigureGalleries(); }
        private static void ConfigureCampaignGates()
        {
            EditorSceneManager.OpenScene(Root+"/Scenes/LevelSelect.unity");
            string[] scenes={"ForestBattle","IceBattle","SwampBattle","FortressBattle"};
            foreach(var link in UnityEngine.Object.FindObjectsByType<SceneLink>(FindObjectsSortMode.None))
            {
                var data=new SerializedObject(link);string target=data.FindProperty("_targetScene").stringValue;int index=Array.IndexOf(scenes,target);if(index<0)continue;
                var label=link.GetComponentInChildren<Text>(true);
                var gate=link.GetComponent<CampaignGate>()??link.gameObject.AddComponent<CampaignGate>();gate.Configure(index+1,label,label.text);
                EditorUtility.SetDirty(gate);
            }
            EditorSceneManager.SaveOpenScenes();
        }
        private static void ConfigureGalleries()
        {
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            var ui=UnityEngine.Object.FindFirstObjectByType<Canvas>().transform;
            foreach(string name in new[]{"NHÂN VẬT","CỔ VẬT"})
            {
                var panel=ui.Find(name);if(panel==null)throw new InvalidOperationException("Gallery missing: "+name);
                var portraits=panel.GetComponentsInChildren<Image>(true).Where(i=>i.transform.parent==panel && i.sprite!=null).ToArray();
                var labels=panel.GetComponentsInChildren<Text>(true).Where(t=>t.transform.parent==panel && t.rectTransform.anchoredPosition.y<0).ToArray();
                if(portraits.Length!=4 || labels.Length!=4)throw new InvalidOperationException("Unexpected gallery structure.");
                var gallery=panel.GetComponent<CampaignGallery>()??panel.gameObject.AddComponent<CampaignGallery>();gallery.Configure(portraits,labels,name=="CỔ VẬT");EditorUtility.SetDirty(gallery);
            }
            EditorSceneManager.SaveOpenScenes();
        }
    }
}
