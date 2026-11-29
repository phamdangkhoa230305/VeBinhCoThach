using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace VeBinhCoThach.Editor
{
 public static class ApprovedDesignIntegration
 {
  private static string Evidence=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/VisualPolish-2026-11-11"));
  public static void CaptureCurrent(string name)
  {
   CaptureTo(Evidence,name);
  }
  public static void CaptureCastle(string name)
  {
   CaptureTo(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/CastleHub-2026-11-14")),name);
  }
  public static void CaptureMenuStory(string name)
  {
   CaptureTo(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/MenuStoryExit-2026-11-14")),name);
  }
  public static void CaptureMapPalette(string name)
  {
   CaptureTo(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/MapPalette-2026-11-15")),name);
  }
  public static void CaptureBattleControls(string name)
  {
   CaptureTo(Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/BattleControls-2026-11-15")),name);
  }
  private static void CaptureTo(string directory,string name)
  {
   var camera=Camera.main;if(camera==null)throw new InvalidOperationException("No capture camera.");var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);var modes=canvases.Select(c=>c.renderMode).ToArray();var cameras=canvases.Select(c=>c.worldCamera).ToArray();var planes=canvases.Select(c=>c.planeDistance).ToArray();var previousTarget=camera.targetTexture;var previousActive=RenderTexture.active;float aspect=camera.aspect;
   var scalers=canvases.Select(c=>c.GetComponent<CanvasScaler>()).ToArray();
   var scalerEnabled=scalers.Select(s=>s!=null&&s.enabled).ToArray();
   var scaleFactors=canvases.Select(c=>c.scaleFactor).ToArray();
   var rt=new RenderTexture(1600,900,24);rt.Create();Texture2D texture=null;
   try
   {
    camera.targetTexture=rt;camera.aspect=16f/9;
    for(int i=0;i<canvases.Length;i++)
    {
     var c=canvases[i];if(!c.isRootCanvas||modes[i]!=RenderMode.ScreenSpaceOverlay)continue;
     c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=camera;c.planeDistance=1;
     var scaler=scalers[i];
     if(scaler!=null&&scaler.uiScaleMode==CanvasScaler.ScaleMode.ScaleWithScreenSize)
     {
      scaler.enabled=false;
      c.scaleFactor=Mathf.Min(1600/scaler.referenceResolution.x,900/scaler.referenceResolution.y);
     }
    }
    foreach(var label in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))label.SetAllDirty();
    FitCastleLayout();
    RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});
    RenderTexture.active=rt;texture=new Texture2D(1600,900,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1600,900),0,0);texture.Apply();Directory.CreateDirectory(directory);File.WriteAllBytes(Path.Combine(directory,name+".png"),texture.EncodeToPNG());
   }
   finally
   {
    for(int i=0;i<canvases.Length;i++)
    {
     canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=planes[i];
     canvases[i].scaleFactor=scaleFactors[i];if(scalers[i]!=null)scalers[i].enabled=scalerEnabled[i];
    }
    camera.targetTexture=previousTarget;camera.aspect=aspect;FitCastleLayout();RenderTexture.active=previousActive;rt.Release();UnityEngine.Object.DestroyImmediate(rt);if(texture!=null)UnityEngine.Object.DestroyImmediate(texture);
   }
  }
  private static void FitCastleLayout()
  {
   Canvas.ForceUpdateCanvases();
   foreach(var screen in UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Gameplay.CastleHubScreen>(FindObjectsSortMode.None))screen.SendMessage("LateUpdate");
   foreach(var screen in UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Gameplay.CampaignMapScreen>(FindObjectsSortMode.None))screen.SendMessage("LateUpdate");
   foreach(var screen in UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Gameplay.MainMenuPanels>(FindObjectsSortMode.None))screen.SendMessage("LateUpdate");
   foreach(var screen in UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Gameplay.BattleDeploymentDock>(FindObjectsSortMode.None))screen.RefreshLayout();
   Canvas.ForceUpdateCanvases();
  }
 }
}
