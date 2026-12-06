using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Core;
namespace VeBinhCoThach.Editor
{
 public static class AudioSettingsSetup
 {
  public const string CatalogPath="Assets/_Project/ScriptableObjects/Audio/GameAudioCatalog.asset";
  private const string Root="Assets/_Project/";
  [MenuItem("Ve Binh/Audio/Install audio and settings")]
  public static void Install()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before installing.");
   for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits first.");
   string folder=Root+"ScriptableObjects/Audio";Directory.CreateDirectory(folder);AssetDatabase.Refresh();
   foreach(string path in Directory.GetFiles(Root+"Audio","*.wav",SearchOption.AllDirectories))
   {
    var importer=(AudioImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));bool music=path.Replace('\\','/').Contains("/Music/");
    var settings=importer.defaultSampleSettings;settings.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=music?.6f:.75f;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
    settings.preloadAudioData=!music;importer.defaultSampleSettings=settings;importer.forceToMono=!music;importer.loadInBackground=music;importer.SaveAndReimport();
   }
   var catalog=AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(CatalogPath);if(catalog==null){catalog=ScriptableObject.CreateInstance<GameAudioCatalog>();AssetDatabase.CreateAsset(catalog,CatalogPath);}
   var menu=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/Campaign/01-menu.mp3");
   var tracks=new[]{"02-forest","03-ice","04-swamp","05-fortress"}.Select(name=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/Campaign/"+name+".mp3")).ToArray();
   catalog.ConfigureCampaignMusic(menu,tracks);
   catalog.MenuMusic=menu;catalog.BattleMusic=tracks[0];catalog.InterfaceFont=AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/Fonts/Campaign/Lora-SemiBold.ttf");
   catalog.HeadingFont=AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/Fonts/Campaign/Lora-SemiBold.ttf");
   catalog.Effects=Enum.GetValues(typeof(SoundCue)).Cast<SoundCue>().Select(c=>
   {
    string name=Regex.Replace(c.ToString(),"(?<!^)([A-Z])","-$1").ToLowerInvariant();
    bool ui=c==SoundCue.UiClick||c==SoundCue.UiBack||c==SoundCue.UiDeny||c==SoundCue.Build||c==SoundCue.Sell||c==SoundCue.Upgrade;
    bool result=c==SoundCue.Victory||c==SoundCue.Defeat;
    int priority=result?6:ui?5:c==SoundCue.BossArrival||c==SoundCue.BossDeath?4:c.ToString().Contains("Skill")||c==SoundCue.Meteor||c==SoundCue.Barrier?3:1;
    return new SoundDefinition{Cue=c,Clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Sfx/"+name+".wav"),Combat=!ui&&!result&&c!=SoundCue.CastleHit&&c!=SoundCue.BossDeath,Gain=ui?.65f:result?.8f:.65f,Priority=priority,MinimumInterval=result?.5f:c==SoundCue.EnemyDeath?.1f:.045f};
   }).ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
   foreach(var entry in EditorBuildSettings.scenes.Where(s=>s.enabled))
   {
    var scene=EditorSceneManager.OpenScene(entry.path);var all=scene.GetRootGameObjects();var host=all.FirstOrDefault(o=>o.GetComponent<AudioSceneEntry>()!=null)??new GameObject("Audio scene entry");var audio=host.GetComponent<AudioSceneEntry>()??host.AddComponent<AudioSceneEntry>();audio.Configure(catalog);if(host.GetComponent<AudioSettingsAccess>()==null)host.AddComponent<AudioSettingsAccess>();
    if(scene.name=="MainMenu")
    {
     var settings=UnityEngine.Object.FindObjectsByType<PanelLink>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(p=>p.GetComponentsInChildren<Text>(true).Any(t=>t.text.Trim().Equals("Cài đặt",StringComparison.OrdinalIgnoreCase)));
     settings.ConfigureAudioSettings();
     foreach(var t in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(t.text.Contains("sẽ được nối"))t.text="Điều chỉnh nhạc nền và hiệu ứng bằng nút Cài đặt. Lựa chọn được lưu trên thiết bị.";
    }
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
   }
   EditorSceneManager.OpenScene(Root+"Scenes/MainMenu.unity");Validate();Debug.Log("AUDIO_SETTINGS_INSTALLED: 5 approved campaign tracks, 31 effects, configured scenes.");
  }
  public static void Validate()
  {
   var c=AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(CatalogPath);if(c==null||c.MenuMusic==null||c.BattleMusic==null||c.InterfaceFont==null||c.Effects.Length!=31||c.Effects.Any(x=>x.Clip==null)||c.Effects.Select(x=>x.Cue).Distinct().Count()!=31)throw new InvalidOperationException("Audio catalog incomplete.");
   foreach(var scene in EditorBuildSettings.scenes.Where(s=>s.enabled))if(!File.ReadAllText(scene.path).Contains(AssetDatabase.AssetPathToGUID(Root+"Scripts/Audio/AudioSceneEntry.cs")))throw new InvalidOperationException("Missing scene audio entry: "+scene.path);
  }
  public static void CaptureCurrent(string name)
  {
   SelectedRuntimeUpdate.CaptureCurrent("audio-"+name);string source=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/RuntimeUpdate-2026-11-11/audio-"+name+".png"));string target=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/AudioSettings-2026-11-11/"+name+".png"));Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(source,target,true);File.Delete(source);
  }
 }
}
