using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Management;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.ARSubsystems;
using UnityEditor.XR.ARCore;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Editor
{
    public static class SetupVerification
    {
        private const string Root="Assets/_Project";
        [MenuItem("Ve Binh/Setup/Configure Android AR")]
        public static void ConfigureAR()
        {
            const string settingsPath=Root+"/ScriptableObjects/XRSettings.asset";
            var settings=AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(settingsPath);
            if(settings==null){settings=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();AssetDatabase.CreateAsset(settings,settingsPath);}
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey,settings,true);
            if(!settings.HasSettingsForBuildTarget(BuildTargetGroup.Android))settings.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
            if(!settings.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))settings.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
            var android=settings.SettingsForBuildTarget(BuildTargetGroup.Android);android.InitManagerOnStart=true;
            if(!XRPackageMetadataStore.AssignLoader(android.Manager,"UnityEngine.XR.ARCore.ARCoreLoader",BuildTargetGroup.Android))throw new InvalidOperationException("Could not assign ARCore loader.");
            ARCoreSettings.GetOrCreateSettings().requirement=ARCoreSettings.Requirement.Optional;
            var path=Root+"/ScriptableObjects/RelicMarkerLibrary.asset";
            var library=AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(path);
            if(library==null)
            {
                library=ScriptableObject.CreateInstance<XRReferenceImageLibrary>();AssetDatabase.CreateAsset(library,path);
                var marker=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Art/giao-dien/assets/lau-dai-trang-chu.png");
                library.Add();library.SetName(0,"castle-marker");library.SetTexture(0,marker,false);library.SetSpecifySize(0,true);library.SetSize(0,new Vector2(.2f,.2f*marker.height/marker.width));
            }
            EditorUtility.SetDirty(library);EditorUtility.SetDirty(android);EditorUtility.SetDirty(settings);
            EditorSceneManager.OpenScene(Root+"/Scenes/RelicAR.unity");
            var manager=UnityEngine.Object.FindFirstObjectByType<ARTrackedImageManager>();manager.referenceLibrary=library;EditorUtility.SetDirty(manager);
            EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            Debug.Log("VE_BINH_AR_SETUP_OK: optional ARCore loader + reference image library; device tracking and relic presenter not yet validated/implemented.");
        }

        [MenuItem("Ve Binh/Verify/Foundation assets")]
        public static void Validate()
        {
            var catalog=AssetDatabase.LoadAssetAtPath<ProjectCatalog>(Root+"/ScriptableObjects/ProjectCatalog.asset");
            if(catalog==null||catalog.Units.Length!=10||catalog.Levels.Length!=4||catalog.Clips.Length!=65||catalog.Clips.Sum(c=>c.Frames.Length)!=2940)throw new InvalidOperationException("Catalog count mismatch.");
            foreach(var clip in catalog.Clips)
                if(clip.Frames.Any(s=>s==null)||clip.Durations.Length!=clip.Frames.Length||clip.Durations.Any(d=>d<=0))throw new InvalidOperationException("Invalid clip: "+clip.Id);
            int[] pads={8,10,12,14},gates={1,2,3,3};
            for(int i=0;i<4;i++)
            {
                var level=catalog.Levels[i];
                if(level.Pads.Length!=pads[i]||level.GateCount!=gates[i]||level.Routes.Length==0||level.Background==null)throw new InvalidOperationException("Invalid map: "+level.Id);
            }
            foreach(var scene in EditorBuildSettings.scenes)
            {
                EditorSceneManager.OpenScene(scene.path);
                foreach(var go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go)>0)throw new InvalidOperationException("Missing script in "+scene.path+" / "+go.name);
            }
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            Debug.Log("VE_BINH_FOUNDATION_VALIDATED: no missing scripts in eight scenes; all selected sprites, durations and map counts verified.");
        }

        public static void ConfigureAndValidate(){ConfigureAR();Validate();}

        [MenuItem("Ve Binh/Build/Android development APK")]
        public static void BuildAndroid()
        {
            Validate();Directory.CreateDirectory("../../builds/Android");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),target=BuildTarget.Android,locationPathName="../../builds/Android/VeBinhCoThach-setup.apk",options=BuildOptions.Development});
            if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Android build failed: "+report.summary.result);
            File.WriteAllText("../../evidence/Setup/android-build-result.json","{\"status\":\"pass\",\"scope\":\"foundation build, gameplay not implemented\",\"apkBytes\":"+new FileInfo("../../builds/Android/VeBinhCoThach-setup.apk").Length+",\"reportedBuildBytes\":"+report.summary.totalSize+"}");
        }

        [MenuItem("Ve Binh/Verify/Capture setup menu")]
        public static void CaptureMenu()
        {
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            var camera=Camera.main;camera.aspect=16f/9;
            var canvas=UnityEngine.Object.FindFirstObjectByType<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            Canvas.ForceUpdateCanvases();
            var target=new RenderTexture(1920,1080,24);target.Create();
            RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
            RenderTexture.active=target;var texture=new Texture2D(1920,1080,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1920,1080),0,0);texture.Apply();
            Directory.CreateDirectory("../../evidence/Setup");File.WriteAllBytes("../../evidence/Setup/unity-main-menu.png",texture.EncodeToPNG());
            RenderTexture.active=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(texture);
            // Do not persist the capture-only camera canvas configuration.
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
        }
    }
}
