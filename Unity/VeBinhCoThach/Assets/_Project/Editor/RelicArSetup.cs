using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEditor;
using UnityEditor.SceneManagement;
using VeBinhCoThach.AR;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Editor
{
    public static class RelicArSetup
    {
        private const string Root="Assets/_Project";
        [MenuItem("Ve Binh/AR/Install relic presentation")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
            for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)
                if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save open scene changes before installing AR.");
            var assets=AssetDatabase.FindAssets("t:CastleUiAssets").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<CastleUiAssets>).FirstOrDefault();
            if(assets==null)throw new InvalidOperationException("Approved castle UI catalog missing.");
            var scene=EditorSceneManager.OpenScene(Root+"/Scenes/RelicAR.unity");
            var camera=UnityEngine.Object.FindAnyObjectByType<ARCameraManager>().GetComponent<Camera>();
            var session=UnityEngine.Object.FindAnyObjectByType<ARSession>();
            var input=session.GetComponent<ARInputManager>() ?? session.gameObject.AddComponent<ARInputManager>();
            input.enabled=false;
            var images=UnityEngine.Object.FindAnyObjectByType<ARTrackedImageManager>();
            var origin=images.GetComponent<XROrigin>();
            if(origin!=null){origin.CameraYOffset=0;origin.CameraFloorOffsetObject.transform.localPosition=Vector3.zero;}
            var ui=UnityEngine.Object.FindAnyObjectByType<UnityEngine.Canvas>();
            foreach(Transform child in ui.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
            var controller=ui.GetComponent<RelicArScreen>() ?? ui.gameObject.AddComponent<RelicArScreen>();
            camera.orthographic=false;camera.nearClipPlane=.01f;camera.farClipPlane=30;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.025f,.065f,.08f);
            camera.GetComponent<ARCameraManager>().enabled=false;images.enabled=false;session.enabled=false;session.attemptUpdate=true;
            var library=AssetDatabase.LoadAssetAtPath<UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary>(Root+"/ScriptableObjects/RelicMarkerLibrary.asset");
            if(library==null || library.count!=1 || library[0].name!="castle-marker")throw new InvalidOperationException("Expected one approved castle marker.");
            images.referenceLibrary=library;images.requestedMaxNumberOfMovingImages=1;
            const string rendererPath="Assets/Settings/RelicARRenderer.asset";
            var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if(renderer==null){renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,rendererPath);}
            if(!renderer.rendererFeatures.OfType<ARBackgroundRendererFeature>().Any())
            {
                var feature=ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();feature.name="AR Camera Background";feature.SetActive(true);
                AssetDatabase.AddObjectToAsset(feature,renderer);renderer.rendererFeatures.Add(feature);
            }
            EditorUtility.SetDirty(renderer);
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            var serialized=new SerializedObject(pipeline);var list=serialized.FindProperty("m_RendererDataList");
            int rendererIndex=-1;
            for(int i=0;i<list.arraySize;i++)if(list.GetArrayElementAtIndex(i).objectReferenceValue==renderer)rendererIndex=i;
            if(rendererIndex<0){rendererIndex=list.arraySize;list.InsertArrayElementAtIndex(rendererIndex);list.GetArrayElementAtIndex(rendererIndex).objectReferenceValue=renderer;}
            serialized.ApplyModifiedPropertiesWithoutUndo();
            // Only the AR camera selects this renderer. The game's default remains Renderer2D (index 0).
            camera.GetUniversalAdditionalCameraData().SetRenderer(rendererIndex);
            var pose=camera.GetComponent<TrackedPoseDriver>() ?? camera.gameObject.AddComponent<TrackedPoseDriver>();
            pose.trackingType=TrackedPoseDriver.TrackingType.RotationAndPosition;
            pose.updateType=TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
            var position=new InputAction("AR position",InputActionType.Value,expectedControlType:"Vector3");
            position.AddBinding("<XRHMD>/centerEyePosition");position.AddBinding("<HandheldARInputDevice>/devicePosition");
            var rotation=new InputAction("AR rotation",InputActionType.Value,expectedControlType:"Quaternion");
            rotation.AddBinding("<XRHMD>/centerEyeRotation");rotation.AddBinding("<HandheldARInputDevice>/deviceRotation");
            var tracking=new InputAction("AR tracking",InputActionType.Value,expectedControlType:"Integer");
            tracking.AddBinding("<XRHMD>/trackingState");tracking.AddBinding("<HandheldARInputDevice>/trackingState");
            pose.positionInput=new InputActionProperty(position);pose.rotationInput=new InputActionProperty(rotation);
            pose.trackingStateInput=new InputActionProperty(tracking);EditorUtility.SetDirty(pose);
            Directory.CreateDirectory(Root+"/Art/AR");
            const string materialPath=Root+"/Art/AR/RelicUnlit.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if(material==null)
            {
                var shader=Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if(shader==null)throw new InvalidOperationException("URP unlit sprite shader missing.");
                material=new Material(shader);AssetDatabase.CreateAsset(material,materialPath);
            }
            controller.Configure(assets,session,images,camera,material);
            EditorUtility.SetDirty(controller);EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Validate();
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            Debug.Log("RELIC_AR_INSTALLED: native owned-relic UI and tracked-image presenter; device verification pending.");
        }

        [MenuItem("Ve Binh/AR/Validate relic presentation")]
        public static void Validate()
        {
            var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/RelicARRenderer.asset");
            if(renderer==null || !renderer.rendererFeatures.OfType<ARBackgroundRendererFeature>().Any())throw new InvalidOperationException("AR camera-background renderer missing.");
            var pipeline=new SerializedObject(AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset"));
            if(pipeline.FindProperty("m_DefaultRendererIndex").intValue!=0)throw new InvalidOperationException("The game's 2D renderer must remain the default.");
            var library=AssetDatabase.LoadAssetAtPath<UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary>(Root+"/ScriptableObjects/RelicMarkerLibrary.asset");
            if(library.count!=1 || Mathf.Abs(library[0].size.x-.2f)>.0001f)throw new InvalidOperationException("Castle marker must have physical width 20 cm.");
        }

        public static void CaptureCurrent(string filename)
        {
            var camera=Camera.main;
            if(camera==null)throw new InvalidOperationException("No active camera.");
            var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)
                .Where(c=>c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
            var target=new RenderTexture(1600,900,24);
            var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;float oldAspect=camera.aspect;
            Texture2D image=null;
            try
            {
                camera.targetTexture=target;camera.aspect=16f/9;
                foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
                Canvas.ForceUpdateCanvases();
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;image=new Texture2D(1600,900,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();
                var path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/RelicAR-2026-11-28",filename+".png"));
                Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally
            {
                foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;}
                camera.targetTexture=oldTarget;camera.aspect=oldAspect;RenderTexture.active=oldActive;
                if(image!=null)UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(target);
            }
        }
    }
}
