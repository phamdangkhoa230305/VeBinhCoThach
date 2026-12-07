using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
    public static class IceBattleSetup
    {
        private const string Root="Assets/_Project/";
        [MenuItem("Ve Binh/Gameplay/Install ice and cannon")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)
                if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before installing.");
            if(AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/IceBattle.asset")!=null)
                throw new InvalidOperationException("Ice already installed; edit configuration explicitly.");
            var forest=AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/ForestBattle.asset");
            var cannon=Variant<CannonTower>("cannon","CannonTower");
            var tortoise=Variant<EnemyAgent>("tortoise","Enemy_tortoise");
            var shellObject=new GameObject("CannonballProjectile");
            shellObject.AddComponent<CannonballProjectile>().Configure(forest.SpriteMaterial);
            var shell=PrefabUtility.SaveAsPrefabAsset(shellObject,Root+"Prefabs/Gameplay/CannonballProjectile.prefab").GetComponent<CannonballProjectile>();
            UnityEngine.Object.DestroyImmediate(shellObject);
            ConfigureCannon(forest,cannon,shell);
            var ice=UnityEngine.Object.Instantiate(forest);ice.name="IceBattle";
            ice.Level=ice.Catalog.Levels.Single(l=>l.Id=="ice");ice.CampaignLevel=2;
            // Imported gate coordinates describe the gate artwork. Spawn at the mouth,
            // preserving the approved road, image and pad positions.
            Undo.RecordObject(ice.Level,"Align ice entrance spawns");
            ice.Level.Routes[0].points[0]=new Vector2(.37f,.155f);
            ice.Level.Routes[1].points[0]=new Vector2(.125f,.758f);
            EditorUtility.SetDirty(ice.Level);
            ice.StartingGold=480;ice.CastleHealth=24;
            ice.Enemies=new[]{
                new EnemyStats{Id="slime",Prefab=forest.Enemies[0].Prefab,Health=60,Speed=1.5f,Bounty=14},
                new EnemyStats{Id="wolf",Prefab=forest.Enemies[1].Prefab,Health=75,Speed=2.6f,Bounty=18},
                new EnemyStats{Id="tortoise",Prefab=tortoise,Health=140,Speed=1.05f,Bounty=28,CastleDamage=2,ArmorReduction=.6f}};
            ice.Waves=new[]{
                Wave("Đợt 1 • Hai cổng đang mở",1,40,Group(0,6,1),Group(1,4,1)),
                Wave("Đợt 2 • Rùa Đá Giáp — dùng Pháo thủ",1.1f,45,Group(2,4,1.2f),Group(0,6,.8f)),
                Wave("Đợt 3 • Bầy sói ở hai tuyến",1.25f,50,Group(1,8,.85f),Group(0,4,.75f)),
                Wave("Đợt 4 • Giáp đá và nanh vuốt",1.4f,55,Group(2,6,1),Group(1,6,.8f)),
                Wave("Đợt 5 • Phòng thủ điểm giao nhau",1.6f,60,Group(2,8,.9f),Group(0,6,.65f)),
                Wave("Đợt 6 • Áp lực từ hai hướng",1.85f,65,Group(1,10,.7f),Group(2,6,.85f)),
                Wave("Đợt 7 • Đoàn quân thiết giáp",2.1f,70,Group(2,8,.8f),Group(1,8,.65f)),
                Wave("Đợt cuối • Giữ Thung Lũng Băng",2.4f,80,Group(2,10,.75f),Group(1,10,.6f),Group(0,8,.6f))};
            AssetDatabase.CreateAsset(ice,Root+"ScriptableObjects/Gameplay/IceBattle.asset");
            EditorUtility.SetDirty(forest);AssetDatabase.SaveAssets();
            var forestScene=EditorSceneManager.OpenScene(Root+"Scenes/ForestBattle.unity");
            ConfigureRoster(UnityEngine.Object.FindFirstObjectByType<BattleHud>());
            EditorSceneManager.MarkSceneDirty(forestScene);EditorSceneManager.SaveScene(forestScene);
            var scene=EditorSceneManager.OpenScene(Root+"Scenes/IceBattle.unity");
            if(UnityEngine.Object.FindFirstObjectByType<BattleSession>()!=null)
                throw new InvalidOperationException("Existing ice gameplay must not be overwritten.");
            var oldUI=GameObject.Find("UI");if(oldUI!=null)UnityEngine.Object.DestroyImmediate(oldUI);
            if(Camera.main.GetComponent<BattleCameraFit>()==null)Camera.main.gameObject.AddComponent<BattleCameraFit>();
            var root=new GameObject("Ice Battle");
            var battle=root.AddComponent<BattleSession>();
            var spawner=root.AddComponent<BattleSpawner>();var waves=root.AddComponent<WaveDirector>();
            var selection=new GameObject("Selection").AddComponent<BattleSelection>();
            selection.transform.SetParent(root.transform,false);selection.Configure(ice.SpriteMaterial);
            var hud=ForestBattleBuilder.CreateHud(ice);
            ArcherSkillSetup.ConfigureHud(hud);ConfigureRoster(hud);
            battle.Configure(ice,spawner,waves,hud,selection);
            ForestBattleBuilder.CreatePadTargets(battle,ice);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("VE_BINH_ICE_INSTALLED: two complete entrance routes, 10 pads, 8 waves, armored tortoise, cannon and real campaign unlocks.");
        }
        private static T Variant<T>(string source,string name) where T:Component
        {
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+source+".prefab"));
            instance.name=name;
            if(instance.GetComponent<BattleActorView>()==null)instance.AddComponent<BattleActorView>();
            instance.AddComponent<T>();
            var asset=PrefabUtility.SaveAsPrefabAsset(instance,Root+"Prefabs/Gameplay/"+name+".prefab");
            UnityEngine.Object.DestroyImmediate(instance);return asset.GetComponent<T>();
        }
        private static void ConfigureCannon(BattleSettings settings,CannonTower cannon,CannonballProjectile shell)
        {
            Undo.RecordObject(settings,"Add cannon configuration");
            settings.CannonPrefab=cannon;settings.CannonballPrefab=shell;settings.CannonPrice=150;
            settings.CannonTiers=new[]{
                new DefenderTier{Damage=40,Range=5.5f,AttackPeriod=2.2f,UpgradeCost=140,BlastRadius=1.35f,ArmorPenetration=.55f},
                new DefenderTier{Damage=64,Range=6,AttackPeriod=2,UpgradeCost=200,BlastRadius=1.55f,ArmorPenetration=.65f},
                new DefenderTier{Damage=96,Range=6.6f,AttackPeriod=1.8f,UpgradeCost=0,BlastRadius=1.8f,ArmorPenetration=.75f}};
            settings.CannonSkill=new CannonSkillSettings{
                Animation=settings.Catalog.Clips.Single(c=>c.Id=="cannon_skill"),
                Vfx=settings.Catalog.Clips.Single(c=>c.Id=="cannon_vfx")};
        }
        private static SpawnGroup Group(int enemy,int count,float interval)
        {return new SpawnGroup{EnemyIndex=enemy,Count=count,Interval=interval,RouteIndex=-1};}
        private static BattleWave Wave(string title,float health,int bonus,params SpawnGroup[] groups)
        {return new BattleWave{Title=title,HealthMultiplier=health,ClearBonus=bonus,Groups=groups};}
        private static void ConfigureRoster(BattleHud hud)
        {
            var parent=hud.transform.Find("Safe area");
            if(parent.Find("Defender roster")!=null)throw new InvalidOperationException("Roster already configured.");
            var roster=new GameObject("Defender roster",typeof(RectTransform));
            roster.transform.SetParent(parent,false);var rect=(RectTransform)roster.transform;
            rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.one;rect.anchoredPosition=new Vector2(-16,-105);rect.sizeDelta=new Vector2(570,70);
            var row=roster.AddComponent<HorizontalLayoutGroup>();row.spacing=10;
            row.childControlWidth=row.childControlHeight=true;row.childForceExpandWidth=row.childForceExpandHeight=true;
            var archer=Choice(roster.transform,"Choose Archer","CUNG THỦ • 90 VÀNG");
            var cannon=Choice(roster.transform,"Choose Cannon","PHÁO THỦ • VƯỢT ẢI RỪNG");
            var portrait=hud.GetComponentsInChildren<Image>(true).Single(i=>i.name=="Archer portrait");
            hud.ConfigureRoster(roster,archer,cannon,cannon.GetComponentInChildren<Text>(),portrait);EditorUtility.SetDirty(hud);
        }
        private static Button Choice(Transform parent,string name,string title)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));obj.transform.SetParent(parent,false);
            obj.GetComponent<Image>().color=new Color(.1f,.22f,.24f,.97f);
            var border=obj.AddComponent<Outline>();border.effectColor=new Color(.74f,.64f,.4f);border.effectDistance=new Vector2(1,-1);
            var label=new GameObject("Label",typeof(RectTransform),typeof(Text));label.transform.SetParent(obj.transform,false);
            var rect=(RectTransform)label.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=new Vector2(7,3);rect.offsetMax=new Vector2(-7,-3);
            var text=label.GetComponent<Text>();text.font=AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/Fonts/Campaign/Lora-SemiBold.ttf");text.text=title;
            text.fontSize=21;text.fontStyle=FontStyle.Normal;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.96f,.9f,.74f);text.raycastTarget=false;
            text.resizeTextForBestFit=true;text.resizeTextMinSize=16;text.resizeTextMaxSize=21;
            return obj.GetComponent<Button>();
        }
    }
}
