using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class AudioSettingsRulesTests
 {
  private const string Catalog="Assets/_Project/ScriptableObjects/Audio/GameAudioCatalog.asset";
  [Test]
  public void SelectedSoundtrackContainsFiveDifferentStreamingTracks()
  {
   var catalog = AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(Catalog);
   string[] expected = { "01-menu", "02-forest", "03-ice", "04-swamp", "05-fortress" };
   var selected = Enumerable.Range(0, 5).Select(catalog.MusicForLevel).ToArray();
   Assert.That(selected.Distinct().Count(), Is.EqualTo(5));
   for (int i = 0; i < selected.Length; i++)
   {
    Assert.That(selected[i], Is.Not.Null);
    Assert.That(selected[i].name, Is.EqualTo(expected[i]));
    Assert.That(selected[i].length, Is.GreaterThan(60));
    var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(selected[i]));
    Assert.That(importer.defaultSampleSettings.loadType, Is.EqualTo(AudioClipLoadType.Streaming));
    Assert.That(importer.defaultSampleSettings.preloadAudioData, Is.False);
   }
  }
  [Test]
  public void CampaignMusicSelectsTheTrackForEachSceneAndCanUseExistingMusicBeforeImport()
  {
   var catalog = ScriptableObject.CreateInstance<GameAudioCatalog>();
   var clips = Enumerable.Range(0, CampaignRules.LevelCount + 2)
       .Select(index => AudioClip.Create("Music fixture " + index, 800, 1, 8000, false)).ToArray();
   try
   {
    catalog.MenuMusic = clips[0];
    catalog.BattleMusic = clips[1];
    Assert.That(catalog.MusicForLevel(0), Is.SameAs(clips[0]));
    Assert.That(catalog.MusicForLevel(4), Is.SameAs(clips[1]));

    var tracks = new[] { clips[0], clips[2], clips[3], clips[4] };
    catalog.ConfigureCampaignMusic(clips[5], tracks);
    CampaignLoadout.IsBattleScene("HeroSelect", out int menu);
    Assert.That(catalog.MusicForLevel(menu), Is.SameAs(clips[5]));
    for (int level = 1; level <= CampaignRules.LevelCount; level++)
    {
     Assert.That(CampaignLoadout.IsBattleScene(CampaignRules.SceneName(level), out int sceneLevel), Is.True);
     Assert.That(catalog.MusicForLevel(sceneLevel), Is.SameAs(tracks[level - 1]));
    }
   }
   finally
   {
    foreach (var clip in clips) UnityEngine.Object.DestroyImmediate(clip);
    UnityEngine.Object.DestroyImmediate(catalog);
   }
  }
  [Test]public void CatalogHasTwoDifferentMusicLoopsAndEverySemanticEffectExactlyOnce()
  {
   var c=AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(Catalog);Assert.That(c,Is.Not.Null);Assert.That(c.InterfaceFont,Is.Not.Null);Assert.That(c.MenuMusic,Is.Not.EqualTo(c.BattleMusic));
   Assert.That(c.MenuMusic.length,Is.GreaterThan(40));Assert.That(c.BattleMusic.length,Is.GreaterThan(30));Assert.That(c.Effects.Length,Is.EqualTo(Enum.GetValues(typeof(SoundCue)).Length));
   Assert.That(c.Effects.Select(e=>e.Cue).Distinct().Count(),Is.EqualTo(c.Effects.Length));foreach(var e in c.Effects){Assert.That(e.Clip,Is.Not.Null,e.Cue.ToString());Assert.That(e.Clip.length,Is.InRange(.03f,5f));Assert.That(e.Clip.frequency,Is.EqualTo(44100));Assert.That(e.Gain,Is.InRange(0f,1f));Assert.That(e.MinimumInterval,Is.GreaterThan(0));}
  }
  [Test]public void MusicStreamsAndShortEffectsArePreloadedMono()
  {var c=AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(Catalog);foreach(var clip in new[]{c.MenuMusic,c.BattleMusic}){var i=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));Assert.That(i.defaultSampleSettings.loadType,Is.EqualTo(AudioClipLoadType.Streaming));Assert.That(i.defaultSampleSettings.preloadAudioData,Is.False);Assert.That(i.forceToMono,Is.False);}foreach(var effect in c.Effects){var i=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(effect.Clip));Assert.That(i.defaultSampleSettings.loadType,Is.EqualTo(AudioClipLoadType.DecompressOnLoad));Assert.That(i.forceToMono,Is.True);Assert.That(i.defaultSampleSettings.preloadAudioData,Is.True);}}
  [Test]public void SoundFilesContainAudibleSamplesAndFadedEnds()
  {var c=AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(Catalog);foreach(var e in c.Effects){var clip=e.Clip;clip.LoadAudioData();var samples=new float[clip.samples*clip.channels];Assert.That(clip.GetData(samples,0),Is.True);Assert.That(samples.Max(v=>Mathf.Abs(v)),Is.GreaterThan(.02f),e.Cue.ToString());Assert.That(Mathf.Abs(samples[0]),Is.LessThan(.04f));Assert.That(Mathf.Abs(samples[samples.Length-1]),Is.LessThan(.04f));}}
  [Test]public void SettingsNormalizeWithoutMutatingCallerAndRetainDisabledVolumes()
  {var source=new AudioSettingsData{master=-2,music=float.NaN,effects=3,musicEnabled=false,muted=true};var normalized=source.Normalized();Assert.That(normalized.master,Is.Zero);Assert.That(normalized.music,Is.EqualTo(.45f));Assert.That(normalized.effects,Is.EqualTo(1));Assert.That(source.master,Is.EqualTo(-2));Assert.That(normalized.musicEnabled,Is.False);Assert.That(normalized.muted,Is.True);Assert.That(normalized.schema,Is.EqualTo(1));}
  [Test]public void SettingsRoundTripAndAtomicReplacementDoNotTouchCampaignProgress()
  {string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/audio-tests/"+Guid.NewGuid().ToString("N")));Directory.CreateDirectory(folder);string path=Path.Combine(folder,"audio-settings.json");try{var store=new JsonAudioSettingsStore(path);var d=new AudioSettingsData{master=.37f,music=.21f,effects=.63f,muted=true,musicEnabled=false,quietInBackground=false};store.Save(d);var loaded=store.Load();Assert.That(JsonUtility.ToJson(loaded),Is.EqualTo(JsonUtility.ToJson(d)));d.muted=false;store.Save(d);Assert.That(store.Load().muted,Is.False);Assert.That(File.Exists(path+".tmp"),Is.False);Assert.That(Directory.GetFiles(folder).Length,Is.EqualTo(1));}finally{if(File.Exists(path))File.Delete(path);Directory.Delete(folder);}}
  [TestCase("invalid")][TestCase("{\"schema\":999,\"master\":0}")]
  public void InvalidSettingsLoadDefaultsAndPreserveTheInvalidFile(string content)
  {string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/audio-tests"));Directory.CreateDirectory(folder);string path=Path.Combine(folder,Guid.NewGuid().ToString("N")+".json");try{File.WriteAllText(path,content);var d=new JsonAudioSettingsStore(path).Load();Assert.That(d.master,Is.EqualTo(.85f));Assert.That(File.ReadAllText(path),Is.EqualTo(content));}finally{File.Delete(path);}}
  [Test]public void EveryBuildSceneHasAnAudioEntryAndMainMenuButtonOpensNativeSettings()
  {string guid=AssetDatabase.AssetPathToGUID("Assets/_Project/Scripts/Audio/AudioSceneEntry.cs");foreach(var scene in EditorBuildSettings.scenes.Where(s=>s.enabled))Assert.That(File.ReadAllText(scene.path),Does.Contain(guid),scene.path);string menu=File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");Assert.That(menu,Does.Contain("_openAudioSettings: 1"));}
 }
}
