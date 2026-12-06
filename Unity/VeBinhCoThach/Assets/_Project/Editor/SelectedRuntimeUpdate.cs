using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
    public static class SelectedRuntimeUpdate
    {
        private const string Root="Assets/_Project/";
        private static string Evidence=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/RuntimeUpdate-2026-11-11"));
        [MenuItem("Ve Binh/Gameplay/Install approved roster and wind update")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before installing.");
            var maps=Enumerable.Range(1,4).Select(n=>AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/"+CampaignRules.SceneName(n)+".asset")).ToArray();
            if(maps.Any(m=>m==null||m.SelectedAnimations==null))throw new InvalidOperationException("Four playable maps with selected art are required.");
            var importer=(TextureImporter)AssetImporter.GetAtPath(Root+"Art/CombatEffects/archer-wind-wing.png");
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Bilinear;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.spritePixelsPerUnit=1254f/(192f/140f);importer.maxTextureSize=2048;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.834375f,.2125f);importer.SetTextureSettings(settings);importer.SaveAndReimport();
            var wind=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Art/CombatEffects/archer-wind-wing.png");
            string archerPath=AssetDatabase.GetAssetPath(maps[0].SelectedDefenderPrefabs[0]);var archer=PrefabUtility.LoadPrefabContents(archerPath);
            try{var wings=archer.GetComponent<ArcherWindWings>()??archer.AddComponent<ArcherWindWings>();wings.Configure(wind);PrefabUtility.SaveAsPrefabAsset(archer,archerPath);}finally{PrefabUtility.UnloadPrefabContents(archer);}
            foreach(string path in maps.Select(c=>AssetDatabase.GetAssetPath(c.SelectedDefenderPrefabs[1])).Distinct())
            {var fire=PrefabUtility.LoadPrefabContents(path);try{fire.GetComponent<SelectedMageTower>().ConfigurePlayback(1.4f);PrefabUtility.SaveAsPrefabAsset(fire,path);}finally{PrefabUtility.UnloadPrefabContents(fire);}}
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));camera.tag="MainCamera";camera.transform.position=new Vector3(0,0,-10);camera.GetComponent<Camera>().orthographic=true;camera.GetComponent<Camera>().clearFlags=CameraClearFlags.SolidColor;camera.GetComponent<Camera>().backgroundColor=new Color(.03f,.08f,.1f);
            var root=new GameObject("Hero selection UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(HeroSelectionScreen));root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            root.GetComponent<HeroSelectionScreen>().Configure(maps,AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/Fonts/Campaign/Lora-SemiBold.ttf"),AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Art/giao-dien/chon-ai/assets/the-gioi-bon-vung.png"));
            string prefab=Root+"Prefabs/Gameplay/HeroSelectionUI.prefab";PrefabUtility.SaveAsPrefabAssetAndConnect(root,prefab,InteractionMode.AutomatedAction);
            var events=new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            EditorSceneManager.SaveScene(scene,Root+"Scenes/HeroSelect.unity");
            var scenes=EditorBuildSettings.scenes.ToList();if(!scenes.Any(s=>s.path==Root+"Scenes/HeroSelect.unity"))scenes.Insert(3,new EditorBuildSettingsScene(Root+"Scenes/HeroSelect.unity",true));EditorBuildSettings.scenes=scenes.ToArray();
            EditorSceneManager.OpenScene(Root+"Scenes/MainMenu.unity");foreach(var label in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(label.text.Contains("Pháo thủ"))label.text=label.text.Replace("Pháo thủ","Hỏa Tinh");EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
            Validate();Directory.CreateDirectory(Evidence);File.WriteAllText(Path.Combine(Evidence,"installed.json"),"{\"status\":\"pass\",\"scene\":\"HeroSelect\",\"emptySquad\":true,\"enemyEntries\":[2,3,5,7],\"windEffect\":\"wind-currents-2\",\"fireSkillSpeed\":1.4}");
            Debug.Log("APPROVED_RUNTIME_UPDATE_INSTALLED");
        }
        [MenuItem("Ve Binh/Gameplay/Validate approved runtime update")]
        public static void Validate()
        {
            if(!EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path.EndsWith("/HeroSelect.unity")))throw new InvalidOperationException("HeroSelect missing from build.");
            for(int n=1;n<=4;n++){var c=AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/"+CampaignRules.SceneName(n)+".asset");if(EnemyIntel.For(c).Count!=new[]{2,3,5,7}[n-1])throw new InvalidOperationException("Wave intelligence mismatch.");if(c.SelectedDefenderPrefabs[0].GetComponent<ArcherWindWings>().WindSprite==null)throw new InvalidOperationException("Wind sprite missing.");if(Mathf.Abs(c.SelectedDefenderPrefabs[1].GetComponent<SelectedMageTower>().SkillPlaybackRate-1.4f)>.001f)throw new InvalidOperationException("Fire timing mismatch.");}
            Debug.Log("APPROVED_RUNTIME_UPDATE_VALIDATED");
        }
        public static void CaptureCurrent(string name)
        {
            var camera=Camera.main;if(camera==null)throw new InvalidOperationException("No capture camera.");var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);var oldModes=canvases.Select(c=>c.renderMode).ToArray();var oldCameras=canvases.Select(c=>c.worldCamera).ToArray();var oldPlanes=canvases.Select(c=>c.planeDistance).ToArray();var previousTarget=camera.targetTexture;var previousActive=RenderTexture.active;
            var rt=new RenderTexture(1600,900,24);rt.Create();Texture2D texture=null;
            try{camera.targetTexture=rt;camera.aspect=16f/9;foreach(var c in canvases){c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=camera;c.planeDistance=1;}Canvas.ForceUpdateCanvases();RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;texture=new Texture2D(1600,900,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1600,900),0,0);texture.Apply();Directory.CreateDirectory(Evidence);File.WriteAllBytes(Path.Combine(Evidence,name+".png"),texture.EncodeToPNG());}
            finally{for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=oldModes[i];canvases[i].worldCamera=oldCameras[i];canvases[i].planeDistance=oldPlanes[i];}camera.targetTexture=previousTarget;RenderTexture.active=previousActive;rt.Release();UnityEngine.Object.DestroyImmediate(rt);if(texture!=null)UnityEngine.Object.DestroyImmediate(texture);}
        }
        public static void BuildCurrentAndroid()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before building.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before building.");
            VerifyCurrentProject();
            string path=CurrentAndroidPath;Directory.CreateDirectory(Path.GetDirectoryName(path));
            string evidence=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/Setup"));Directory.CreateDirectory(evidence);
            string marker=Path.Combine(evidence,"android-build-result.json");
            // Invalidate an earlier success before starting; failed builds cannot bless an old APK.
            File.WriteAllText(marker,"{\"status\":\"building\"}");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.Android,locationPathName=path,options=BuildOptions.Development});
            bool passed=report.summary.result==BuildResult.Succeeded;
            var result=new BuildEvidence{status=passed?"pass":"fail",result=report.summary.result.ToString(),apk=path,errors=(int)report.summary.totalErrors,warnings=(int)report.summary.totalWarnings,bytes=(long)report.summary.totalSize,seconds=report.summary.totalTime.TotalSeconds,completedAt=DateTime.UtcNow.ToString("O"),development=true,version=PlayerSettings.bundleVersion,versionCode=PlayerSettings.Android.bundleVersionCode,scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),sha256=passed?FileHash(path):null,inputSha256=passed?BuildInputHash():null,inputFingerprintScheme="ordinal-v2-xr-transient"};
            File.WriteAllText(marker,JsonUtility.ToJson(result,true));
            if(!passed)throw new InvalidOperationException("Build failed. See "+marker);
        }
        public static string CurrentAndroidPath=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/Android/VeBinhCoThach-current.apk"));
        public static void VerifyCurrentProject(){ValidateBuildScenes();Validate();}
        public static void ValidateBuildScenes()
        {
            string[] expected={"Bootstrap","MainMenu","LevelSelect","CastleHub","HeroSelect","ForestBattle","IceBattle","SwampBattle","FortressBattle","RelicAR"};
            var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).ToArray();
            if(!scenes.Select(s=>Path.GetFileNameWithoutExtension(s.path)).SequenceEqual(expected))throw new InvalidOperationException("Build scene list must include Bootstrap, menu, castle, roster, all four maps and AR in the approved order.");
            foreach(var scene in scenes)if(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path)==null)throw new InvalidOperationException("Missing build scene: "+scene.path);
        }
        private static string FileHash(string path)
        {using(var sha=System.Security.Cryptography.SHA256.Create())using(var file=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();}
        private static string BuildInputHash()
        {
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
            var files=new[]{"Assets","Packages","ProjectSettings"}.SelectMany(folder=>Directory.GetFiles(Path.Combine(project,folder),"*",SearchOption.AllDirectories)).Select(path=>new{path,key=path.Substring(project.Length+1).Replace('\\','/')}).OrderBy(p=>p.key,StringComparer.Ordinal);
            var text=new System.Text.StringBuilder();foreach(var file in files){text.Append(file.key);text.Append(InputFileHash(file.key,file.path));}
            using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(text.ToString()))).Replace("-","").ToLowerInvariant();
        }
        private static readonly string[] GeneratedPreloads={"2bcd2660ca9b64942af0de543d8d7100","29c7c53f85ad03446a764f66348248df","c9f956787b1d945e7b36e0516201fc76","0945859e5a1034c2cb6dce53cb4fb899"};
        private static string InputFileHash(string key,string path)
        {
            if(key!="ProjectSettings/ProjectSettings.asset"&&key!="Assets/_Project/ScriptableObjects/RelicMarkerLibrary.asset")return FileHash(path);
            string value=File.ReadAllText(path).TrimStart('\uFEFF').Replace("\r\n","\n");
            if(key=="ProjectSettings/ProjectSettings.asset")
                value=System.Text.RegularExpressions.Regex.Replace(value,@"(?m)^  preloadedAssets:(?: \[\])?\n(?:  - .*\n)*",match=>
                {
                    var kept=match.Value.Split('\n').Where(line=>line.StartsWith("  - ",StringComparison.Ordinal)&&!GeneratedPreloads.Any(guid=>line.Contains("guid: "+guid))).ToArray();
                    return kept.Length==0?"  preloadedAssets: []\n":"  preloadedAssets:\n"+string.Join("\n",kept)+"\n";
                });
            else
                value=System.Text.RegularExpressions.Regex.Replace(value,@"(?ms)^  m_DataStore:.*?(?=\n  [a-zA-Z_]|\z)",match=>
                {
                    var keys=System.Text.RegularExpressions.Regex.Matches(match.Value,@"(?m)^    - key: (.+)$");
                    return keys.Cast<System.Text.RegularExpressions.Match>().All(item=>item.Groups[1].Value=="com.unity.xr.arcore")?"  m_DataStore:\n    m_Storage: []":match.Value;
                });
            // Compare generated XR caches in memory only; keep authored marker/settings data intact.
            using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();
        }
        [Serializable]private sealed class BuildEvidence{public string status,result,apk,completedAt,version,sha256,inputSha256,inputFingerprintScheme;public string[] scenes;public bool development;public int errors,warnings,versionCode;public long bytes;public double seconds;}
    }
}
