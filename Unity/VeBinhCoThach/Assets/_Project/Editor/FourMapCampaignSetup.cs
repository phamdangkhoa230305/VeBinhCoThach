using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
    public static class FourMapCampaignSetup
    {
        private const string Root="Assets/_Project/";
        [MenuItem("Ve Binh/Gameplay/Complete four-map campaign")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before installing.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits first.");
            var source=AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/IceBattle.asset");
            if(source==null || source.SelectedAnimations==null)throw new InvalidOperationException("Selected animation integration is required.");
            var beetle=Enemy("beetle");var bat=Enemy("bat");var serpent=Enemy("serpent");
            var swamp=Settings(source,3,"swamp");var fortress=Settings(source,4,"fortress");
            swamp.StartingGold=600;swamp.CastleHealth=26;
            swamp.Enemies=new[]{
                Stats(source,"slime",75,1.55f,15),Stats(source,"wolf",95,2.65f,19),Stats(source,"tortoise",175,1.1f,30,.6f,2),
                new EnemyStats{Id="beetle",DisplayName="Bọ Hung Gai",Prefab=beetle,Health=115,Speed=1.85f,Bounty=22,ArmorReduction=.25f},
                new EnemyStats{Id="bat",DisplayName="Dơi Bóng Đêm",Prefab=bat,Health=85,Speed=2.8f,Bounty=20,IsFlying=true}};
            swamp.Waves=new[]{
                Wave("Đợt 1 • Ba cổng đầm lầy",1,45,Group(0,6,1),Group(1,6,1)),
                Wave("Đợt 2 • Giáp gai — Hỏa Tinh phá giáp",1.1f,50,Group(3,6,1),Group(0,6,.8f)),
                Wave("Đợt 3 • Dơi xuất hiện — giữ Cung thủ ở điểm giao",1.2f,55,Group(4,6,.9f),Group(3,6,.8f)),
                Wave("Đợt 4 • Băng Lam giữ chân bầy sói",1.35f,60,Group(1,9,.7f),Group(2,5,1.2f)),
                Wave("Đợt 5 • Kẹp giữa ba hướng",1.5f,65,Group(3,8,.8f),Group(4,6,.75f),Group(0,4,.7f)),
                Wave("Đợt 6 • Giáp đá giữa bầy dơi",1.7f,70,Group(2,7,1),Group(4,9,.65f)),
                Wave("Đợt 7 • Sóng quái dồn dập",1.9f,75,Group(1,10,.65f),Group(3,8,.7f)),
                Wave("Đợt 8 • Củng cố tuyến chung",2.1f,80,Group(3,8,.65f),Group(2,7,.9f),Group(4,6,.7f)),
                Wave("Đợt 9 • Phong tỏa bầu trời",2.35f,85,Group(4,12,.6f),Group(1,8,.65f),Group(2,5,.95f)),
                Wave("Đợt cuối • Giải phóng Đầm Lầy U Ám",2.6f,100,Group(2,8,.85f),Group(3,10,.6f),Group(4,10,.6f))};
            fortress.StartingGold=720;fortress.CastleHealth=30;
            fortress.Enemies=new[]{
                Stats(source,"slime",90,1.65f,16),Stats(source,"wolf",115,2.75f,21),Stats(source,"tortoise",220,1.15f,32,.65f,2),
                new EnemyStats{Id="beetle",DisplayName="Bọ Hung Gai",Prefab=beetle,Health=150,Speed=1.95f,Bounty=24,ArmorReduction=.3f},
                new EnemyStats{Id="bat",DisplayName="Dơi Bóng Đêm",Prefab=bat,Health=105,Speed=2.9f,Bounty=23,IsFlying=true},
                new EnemyStats{Id="serpent",DisplayName="Rắn Hắc Ám",Prefab=serpent,Health=300,Speed=1.3f,Bounty=40,CastleDamage=3,ArmorReduction=.3f},
                new EnemyStats{Id="serpent",DisplayName="Xà Vương Hắc Ám",Prefab=serpent,Health=1200,Speed=.85f,Bounty=200,CastleDamage=30,ArmorReduction=.4f,IsBoss=true,VisualScale=1.55f}};
            fortress.Waves=new[]{
                Wave("Đợt 1 • Tiến vào Pháo Đài Hắc Ám",1.15f,55,Group(3,6,.9f),Group(1,6,.8f)),
                Wave("Đợt 2 • Lôi Vũ đón bầy dơi",1.25f,60,Group(4,8,.7f),Group(2,5,1)),
                Wave("Đợt 3 • Rắn hắc ám tràn ra",1.35f,65,Group(5,3,1.5f),Group(3,8,.7f)),
                Wave("Đợt 4 • Ba hướng tiến công",1.5f,70,Group(1,8,.6f),Group(4,8,.6f),Group(0,6,.6f)),
                Wave("Đợt 5 • Bức tường giáp đá",1.65f,75,Group(2,8,.9f),Group(5,4,1.2f)),
                Wave("Đợt 6 • Mây giông trên pháo đài",1.8f,80,Group(4,12,.55f),Group(3,10,.65f)),
                Wave("Đợt 7 • Nanh độc và giáp gai",2,85,Group(5,6,1),Group(3,10,.6f),Group(1,6,.6f)),
                Wave("Đợt 8 • Giữ cả ba tuyến",2.2f,90,Group(2,8,.8f),Group(4,10,.55f),Group(1,8,.6f)),
                Wave("Đợt 9 • Đoàn quân hắc ám",2.4f,95,Group(5,7,.9f),Group(3,12,.55f)),
                Wave("Đợt 10 • Bão cánh đêm",2.6f,100,Group(4,14,.5f),Group(2,9,.8f),Group(1,6,.55f)),
                Wave("Đợt 11 • Hộ vệ của Xà Vương",2.8f,110,Group(5,8,.85f),Group(3,12,.55f),Group(4,8,.55f)),
                Wave("Đợt cuối • XÀ VƯƠNG HẮC ÁM",3,150,Group(3,8,.7f),new SpawnGroup{EnemyIndex=6,Count=1,Interval=2,RouteIndex=0},Group(2,6,.9f),Group(4,10,.6f),Group(5,6,1))};
            EditorUtility.SetDirty(swamp);EditorUtility.SetDirty(fortress);AssetDatabase.SaveAssets();
            BuildScene(swamp);BuildScene(fortress);Validate();
            EditorSceneManager.OpenScene(Root+"Scenes/MainMenu.unity");
            Debug.Log("FOUR_MAP_CAMPAIGN_INSTALLED: 6/8/10/12 waves, 1/2/3/3 gates, approved art, progressive roster and four relic rewards.");
        }
        private static BattleSettings Settings(BattleSettings source,int number,string id)
        {
            string path=Root+"ScriptableObjects/Gameplay/"+CampaignRules.SceneName(number)+".asset";
            var config=AssetDatabase.LoadAssetAtPath<BattleSettings>(path);
            if(config==null){config=UnityEngine.Object.Instantiate(source);config.name=CampaignRules.SceneName(number);AssetDatabase.CreateAsset(config,path);}
            config.CampaignLevel=number;config.Level=source.Catalog.Levels.Single(l=>l.Id==id);return config;
        }
        private static EnemyStats Stats(BattleSettings source,string id,int hp,float speed,int bounty,float armor=0,int damage=1)
        {return new EnemyStats{Id=id,Prefab=source.Enemies.Single(e=>e.Id==id).Prefab,Health=hp,Speed=speed,Bounty=bounty,ArmorReduction=armor,CastleDamage=damage};}
        private static EnemyAgent Enemy(string id)
        {
            string path=Root+"Prefabs/Gameplay/Enemy_"+id+".prefab";var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(asset!=null)return asset.GetComponent<EnemyAgent>();
            var original=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+id+".prefab");
            if(original==null)throw new InvalidOperationException("Missing approved enemy "+id);
            var root=(GameObject)PrefabUtility.InstantiatePrefab(original);root.name="Enemy_"+id;
            if(root.GetComponent<BattleActorView>()==null || !root.GetComponent<BattleActorView>().UsesSelectedAnimation)throw new InvalidOperationException("Enemy has no selected animation: "+id);
            root.AddComponent<EnemyAgent>();var saved=PrefabUtility.SaveAsPrefabAsset(root,path);UnityEngine.Object.DestroyImmediate(root);return saved.GetComponent<EnemyAgent>();
        }
        private static void BuildScene(BattleSettings config)
        {
            var template=EditorSceneManager.OpenScene(Root+"Scenes/IceBattle.unity");
            var original=UnityEngine.Object.FindFirstObjectByType<BattleHud>();
            var scene=EditorSceneManager.OpenScene(Root+"Scenes/"+CampaignRules.SceneName(config.CampaignLevel)+".unity",OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            if(scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<BattleSession>(true)).Any())
            {EditorSceneManager.CloseScene(template,true);return;}
            foreach(var go in scene.GetRootGameObjects().Where(r=>r.name=="UI").ToArray())UnityEngine.Object.DestroyImmediate(go);
            var camera=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Single(c=>c.CompareTag("MainCamera"));
            if(camera.GetComponent<BattleCameraFit>()==null)camera.gameObject.AddComponent<BattleCameraFit>();
            var root=new GameObject(config.Level.DisplayName+" Battle");
            var battle=root.AddComponent<BattleSession>();var spawner=root.AddComponent<BattleSpawner>();var waves=root.AddComponent<WaveDirector>();
            var selection=new GameObject("Selection").AddComponent<BattleSelection>();selection.transform.SetParent(root.transform,false);selection.Configure(config.SpriteMaterial);
            var hud=UnityEngine.Object.Instantiate(original);hud.name="Battle HUD";SceneManager.MoveGameObjectToScene(hud.gameObject,scene);
            var header=hud.transform.Find("Safe area/Top bar");
            foreach(var label in header.GetComponentsInChildren<Text>())if(label.text=="THUNG LŨNG BĂNG")label.text=config.Level.DisplayName.ToUpperInvariant();
            battle.Configure(config,spawner,waves,hud,selection);
            // The shared pad authoring helper uses Camera.main: close the template
            // first so every world-space target belongs to this scene's camera.
            EditorSceneManager.CloseScene(template,true);ForestBattleBuilder.CreatePadTargets(battle,config);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        }
        private static SpawnGroup Group(int enemy,int count,float interval)=>new SpawnGroup{EnemyIndex=enemy,Count=count,Interval=interval,RouteIndex=-1};
        private static BattleWave Wave(string name,float hp,int bonus,params SpawnGroup[] groups)=>new BattleWave{Title=name,HealthMultiplier=hp,ClearBonus=bonus,Groups=groups};
        [MenuItem("Ve Binh/Gameplay/Validate four-map campaign")]
        public static void Validate()
        {
            var configs=Enumerable.Range(1,4).Select(n=>AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/"+CampaignRules.SceneName(n)+".asset")).ToArray();
            for(int i=0;i<configs.Length;i++)
            {
                var c=configs[i];if(c==null||c.CampaignLevel!=i+1||c.Waves.Length!=6+2*i)throw new InvalidOperationException("Incomplete map "+(i+1));
                var routes=BattleRoute.FromLevel(c.Level);Vector3 castle=routes[0].PositionAt(routes[0].Length);
                foreach(var r in routes)if(r.Length<15||Vector3.Distance(r.PositionAt(r.Length),castle)>.01f)throw new InvalidOperationException("Disconnected route "+c.Level.Id);
                if(c.SelectedDefenderPrefabs.Length!=4||c.SelectedDefenderPrefabs.Any(p=>p==null))throw new InvalidOperationException("Incomplete roster.");
                foreach(var wave in c.Waves)foreach(var group in wave.Groups)
                    if(group.Count<1||group.Interval<=0||group.EnemyIndex<0||group.EnemyIndex>=c.Enemies.Length||group.RouteIndex>=routes.Length)throw new InvalidOperationException("Invalid wave "+c.Level.Id);
                if(c.Enemies.Any(e=>e.Prefab==null))throw new InvalidOperationException("Missing enemy prefab.");
                string text=File.ReadAllText(Root+"Scenes/"+CampaignRules.SceneName(i+1)+".unity");
                if(!text.Contains(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(c))))throw new InvalidOperationException("Scene missing battle settings.");
            }
            Debug.Log("FOUR_MAP_CAMPAIGN_VALIDATED: all entrances reach castle, waves/prefabs/scenes complete.");
        }
    }
}
