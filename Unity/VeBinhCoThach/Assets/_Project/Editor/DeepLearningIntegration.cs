using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Editor
{
    public static class DeepLearningIntegration
    {
        [MenuItem("Ve Binh/Deep Learning/Configure approved three-class model")]
        public static void Configure()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode before configuring.");
            var catalog=AssetDatabase.LoadAssetAtPath<ProjectCatalog>("Assets/_Project/ScriptableObjects/ProjectCatalog.asset");
            if(catalog==null)throw new InvalidOperationException("Missing catalog.");
            var serialized=new SerializedObject(catalog);
            serialized.FindProperty("_gestureModelVersion").stringValue="gesture-quickdraw-zigzag-3class-v1";
            serialized.FindProperty("_gestureConfidenceThreshold").floatValue=.55f;
            serialized.ApplyModifiedProperties();EditorUtility.SetDirty(catalog);
            // Existing localhost endpoint is retained. Public HTTP is never enabled.
            PlayerSettings.insecureHttpOption=InsecureHttpOption.DevelopmentOnly;
            AssetDatabase.SaveAssets();
        }
        public static void Capture(string filename)
        {
            if(string.IsNullOrEmpty(filename)||filename.Any(c=>!char.IsLetterOrDigit(c)&&c!='-'))throw new ArgumentException("Use a simple evidence filename.");
            var camera=Camera.main;if(camera==null)throw new InvalidOperationException("No active camera.");
            var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c=>c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
            var cameras=canvases.Select(c=>c.worldCamera).ToArray();var distances=canvases.Select(c=>c.planeDistance).ToArray();
            var target=new RenderTexture(1600,900,24);var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;float aspect=camera.aspect;
            Texture2D image=null;
            try
            {
                camera.targetTexture=target;camera.aspect=16f/9;
                foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
                Canvas.ForceUpdateCanvases();
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();
                var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/DeepLearning-2026-11-30"));
                Directory.CreateDirectory(folder);File.WriteAllBytes(Path.Combine(folder,filename+".png"),image.EncodeToPNG());
            }
            finally
            {
                for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=RenderMode.ScreenSpaceOverlay;canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];}
                camera.targetTexture=oldTarget;camera.aspect=aspect;RenderTexture.active=oldActive;
                if(image!=null)UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(target);
            }
        }
    }
}
