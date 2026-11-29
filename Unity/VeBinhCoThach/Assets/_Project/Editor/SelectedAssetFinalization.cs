using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
 public static class SelectedAssetFinalization
 {
  [MenuItem("Ve Binh/Animation/Finalize current scene references")]
  public static void Apply()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop play mode first.");
   var library=AssetDatabase.LoadAssetAtPath<SelectedAnimationLibrary>(SelectedAnimationIntegration.LibraryPath);
   foreach(var entry in EditorBuildSettings.scenes.Where(s=>s.enabled))
   {
    var scene=EditorSceneManager.OpenScene(entry.path);bool changed=false;
    foreach(var image in UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Include,FindObjectsSortMode.None))
    {
     if(image.sprite==null)continue;
     string source=AssetDatabase.GetAssetPath(image.sprite);
     if(!source.StartsWith("Assets/_Project/ScriptableObjects/Clips/"))continue;
     string oldId=Path.GetFileNameWithoutExtension(source);
     string id=oldId.EndsWith("_idle",StringComparison.Ordinal)?oldId.Replace("cannon","hoatinh").Replace("_idle","_portrait"):oldId.EndsWith("_relic",StringComparison.Ordinal)?"relic_"+oldId.Replace("_relic",""):null;
     string replacement="Assets/_Project/ScriptableObjects/SelectedAnimations/"+id+".asset";
     var clip=id==null?null:AssetDatabase.LoadAssetAtPath<SpriteClipDefinition>(replacement);if(clip==null)throw new InvalidOperationException("No replacement for "+source+" -> "+replacement);

     image.sprite=clip.Frames[0];image.preserveAspect=true;
     if(image.GetComponentInParent<CampaignGallery>(true)!=null)
     {
      var item=image.GetComponent<AnimatedGalleryItem>()??image.gameObject.AddComponent<AnimatedGalleryItem>();item.Configure(clip);EditorUtility.SetDirty(item);
     }
     EditorUtility.SetDirty(image);changed=true;
    }
    if(changed){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}
   }
   AssetDatabase.SaveAssets();Audit();EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
  }
  [MenuItem("Ve Binh/Animation/Audit active dependencies")]
  public static void Audit()
  {
   var roots=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).Concat(new[]{"Assets/_Project/ScriptableObjects/ProjectCatalog.asset"}).ToArray();
   var paths=AssetDatabase.GetDependencies(roots,true);
   Directory.CreateDirectory("../../evidence/AnimationIntegration");File.WriteAllText("../../evidence/AnimationIntegration/build-dependencies.json","[\n"+string.Join(",\n",paths.Select(p=>"\""+p+"\""))+"\n]");
   var stale=paths.Where(p=>p.StartsWith("Assets/_Project/Animation/")||p.StartsWith("Assets/_Project/Art/animation/")||p.StartsWith("Assets/_Project/ScriptableObjects/Clips/")||p.StartsWith("Assets/_Project/ScriptableObjects/Units/")||p.EndsWith("/cannon.prefab")||p.EndsWith("/CannonTower.prefab")||p.EndsWith("/CannonballProjectile.prefab")).ToArray();
   if(stale.Length>0)throw new InvalidOperationException("Old assets still referenced: "+string.Join(", ",stale));
   Debug.Log("CURRENT_ASSET_DEPENDENCIES_CLEAN: "+paths.Length+" active dependencies; zero retired animation references.");
  }
 }
}
