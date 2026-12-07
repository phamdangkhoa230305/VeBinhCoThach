using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class AudioSettingsGameplayTests
 {
  private sealed class MemorySettings:IAudioSettingsStore{public AudioSettingsData Data=new AudioSettingsData{quietInBackground=false};public int Saves;public AudioSettingsData Load()=>Data.Copy();public void Save(AudioSettingsData d){Data=d.Copy();Saves++;}}
  private sealed class Progress:ICampaignStore{private CampaignProgress _data=new CampaignProgress{highestUnlockedLevel=4};public CampaignProgress Load()=>_data;public void Save(CampaignProgress p){_data=p;}}
  private MemorySettings _store;private GameAudio Audio=>GameAudio.Current;
  [UnitySetUp]public IEnumerator Setup(){CampaignLoadout.Reset();Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;_store=new MemorySettings();Assert.That(Audio,Is.Not.Null);Audio.UseSettingsStore(_store);Audio.SetApplicationSuspended(false,false);yield return new WaitForSecondsRealtime(.06f);}
  [UnityTearDown]public IEnumerator Cleanup(){if(Audio!=null&&Audio.SettingsOpen)UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;if(Audio!=null)Audio.UseSettingsStore(new JsonAudioSettingsStore());}
  private IEnumerator Battle(){yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.UseProgressStore(new Progress());b.Waves.enabled=false;yield return null;}
  private static Button Button(string name)=>GameObject.Find(name).GetComponent<Button>();
  [UnityTest] public IEnumerator ReenableRebindsReloadedAudioSourcesWithoutDuplicatesOrLostSettings()
  {
   var audio=Audio;var settings=audio.Settings;settings.music=.27f;audio.ApplySettings(settings);
   var clip=audio.CurrentMusic;
   audio.enabled=false;
   var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
   // Domain reload discards readonly array contents while retaining scene objects.
   foreach(string name in new[]{"_music","_voices"})
   {
    var sources=(AudioSource[])typeof(GameAudio).GetField(name,flags).GetValue(audio);
    Array.Clear(sources,0,sources.Length);
   }
   typeof(GameAudio).GetField("_definitions",flags).SetValue(audio,null);
   audio.enabled=true;
   yield return new WaitForSecondsRealtime(.8f);
   Assert.That(GameAudio.Current,Is.SameAs(audio));
   Assert.That(audio.CurrentMusic,Is.SameAs(clip));
   Assert.That(audio.Settings.music,Is.EqualTo(.27f));
   Assert.That(audio.GetComponentsInChildren<AudioSource>().Length,Is.EqualTo(GameAudio.VoiceLimit+2));
   Assert.That(GameAudio.Play(SoundCue.FrostHit,true),Is.True);
   yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;
   var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.Waves.enabled=false;
   Assert.That(audio.CurrentMusic,Is.SameAs(audio.Catalog.MusicForLevel(1)));
  }
  private static T Control<T>(string name)where T:Component=>GameObject.Find(name).GetComponent<T>();
  private static void SetOption(string name,bool value)
  {
   var toggle=Control<Toggle>(name);if(toggle.isOn==value)return;Canvas.ForceUpdateCanvases();
   var track=(RectTransform)toggle.transform.Find("Switch track");
   var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,track.TransformPoint(track.rect.center))};
   var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
   Assert.That(hits.Count,Is.GreaterThan(0),name);
   Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(toggle.gameObject),name);
   UnityEngine.EventSystems.ExecuteEvents.Execute(toggle.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);Assert.That(toggle.isOn,Is.EqualTo(value),name);
  }
  private static void Capture(string name){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;Type.GetType("VeBinhCoThach.Editor.AudioSettingsSetup, VeBinhCoThach.Editor").GetMethod("CaptureCurrent").Invoke(null,new object[]{name});}
  [UnityTest]
  public IEnumerator EveryMapUsesItsSelectedTrackAndReturningToMenuRestoresTheMenuTrack()
  {
   var instance = Audio;
   Assert.That(Audio.CurrentMusic.name, Is.EqualTo("01-menu"));
   int transitions = Audio.MusicTransitions;
   for (int level = 1; level <= CampaignRules.LevelCount; level++)
   {
    yield return SceneManager.LoadSceneAsync(CampaignRules.SceneName(level));
    yield return null;
    var battle = UnityEngine.Object.FindAnyObjectByType<BattleSession>();
    battle.UseProgressStore(new Progress());
    battle.Waves.enabled = false;
    Assert.That(Audio, Is.SameAs(instance));
    Assert.That(Audio.CurrentMusic, Is.SameAs(Audio.Catalog.MusicForLevel(level)));
    Assert.That(Audio.MusicTransitions, Is.EqualTo(transitions + level));
    yield return new WaitForSecondsRealtime(.75f);
    var sources = Audio.GetComponentsInChildren<AudioSource>();
    var active = sources.Single(source => source.clip == Audio.CurrentMusic);
    Assert.That(active.loop, Is.True);
    Assert.That(active.pitch, Is.EqualTo(1));
    Assert.That(sources.Count(source => source.name.StartsWith("Music ") && source.volume > .001f), Is.EqualTo(1));
    var settings = Audio.Settings;
    settings.music = .2f;
    Audio.ApplySettings(settings);
    Assert.That(active.volume, Is.EqualTo(settings.master * .2f).Within(.001f));
   }
   yield return SceneManager.LoadSceneAsync("MainMenu");
   yield return null;
   Assert.That(Audio.CurrentMusic.name, Is.EqualTo("01-menu"));
   Assert.That(Audio.MusicTransitions, Is.EqualTo(transitions + 5));
  }
  [UnityTest]public IEnumerator MainMenuSettingsButtonOpensLivePersistentNativeControls()
  {
   var link=UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Core.PanelLink>(FindObjectsSortMode.None).Single(p=>p.OpensAudioSettings);link.GetComponent<Button>().onClick.Invoke();yield return null;Assert.That(Audio.SettingsOpen,Is.True);
   Canvas.ForceUpdateCanvases();var slider=Control<Slider>("Master volume");var sr=(RectTransform)slider.transform;var point=sr.TransformPoint(new Vector3(sr.rect.xMin+sr.rect.width*.25f,sr.rect.center.y,0));var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,point)};slider.OnPointerDown(pointer);slider.OnPointerUp(pointer);Assert.That(Audio.Settings.master,Is.EqualTo(.25f).Within(.025f));
   Control<Slider>("Master volume").value=.62f;Control<Slider>("Music volume").value=.31f;Control<Slider>("Effects volume").value=.73f;Assert.That(Audio.Settings.master,Is.EqualTo(.62f));Assert.That(Audio.MusicGain,Is.EqualTo(.62f*.31f).Within(.001f));
   Capture("settings-menu");Button("Close audio settings").onClick.Invoke();Assert.That(Audio.SettingsOpen,Is.False);Assert.That(_store.Data.effects,Is.EqualTo(.73f));Assert.That(_store.Saves,Is.GreaterThan(0));GameAudio.ShowSettings();yield return null;Assert.That(Control<Slider>("Master volume").value,Is.EqualTo(.62f));
   Control<Toggle>("Mute all").isOn=true;Assert.That(Audio.MusicGain,Is.Zero);Assert.That(Audio.EffectsGain,Is.Zero);Control<Toggle>("Mute all").isOn=false;Assert.That(Audio.Settings.master,Is.EqualTo(.62f));Button("Reset audio defaults").onClick.Invoke();Assert.That(Control<Slider>("Music volume").value,Is.EqualTo(.45f));
  }
  private static void AssertGearBelongsToActiveScene(){var buttons=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Where(b=>b.name=="Open audio settings").ToArray();Assert.That(buttons.Length,Is.EqualTo(1));Assert.That(buttons[0].gameObject.scene,Is.EqualTo(SceneManager.GetActiveScene()));}
  [UnityTest]public IEnumerator EverySettingsEntrySharesAllAudioControlsAndPersistsAcrossScenes()
  {
   var settings=Audio.Settings;settings.master=.62f;settings.music=.31f;settings.effects=.73f;Audio.ApplySettings(settings);
   foreach(string scene in new[]{"MainMenu","LevelSelect","CastleHub","HeroSelect","ForestBattle","IceBattle","SwampBattle","FortressBattle"})
   {
    yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
    var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();if(battle!=null){battle.UseProgressStore(new Progress());battle.Waves.enabled=false;}
    if(scene=="MainMenu")UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Core.PanelLink>(FindObjectsSortMode.None).Single(p=>p.OpensAudioSettings).GetComponent<Button>().onClick.Invoke();
    else Button("Open audio settings").onClick.Invoke();
    yield return null;Canvas.ForceUpdateCanvases();Assert.That(Audio.SettingsOpen,Is.True,scene);
    var panel=UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>();
    Assert.That(panel.GetComponentsInChildren<Slider>().Length,Is.EqualTo(3),scene);Assert.That(panel.GetComponentsInChildren<Toggle>().Length,Is.EqualTo(3),scene);
    Assert.That(Control<Slider>("Master volume").value,Is.EqualTo(.62f));Assert.That(Control<Slider>("Music volume").value,Is.EqualTo(.31f));Assert.That(Control<Slider>("Effects volume").value,Is.EqualTo(.73f));
    SetOption("Enable music",false);Assert.That(Audio.MusicGain,Is.Zero);SetOption("Enable music",true);
    SetOption("Enable effects",false);Assert.That(Audio.EffectsGain,Is.Zero);SetOption("Enable effects",true);
    SetOption("Mute all",true);Assert.That(Audio.MusicGain,Is.Zero);Assert.That(Audio.EffectsGain,Is.Zero);SetOption("Mute all",false);
    Assert.That(GameObject.Find("Quiet in background"),Is.Null);Assert.That(GameObject.Find("Preview effect"),Is.Null);
    Button("Reset audio defaults").onClick.Invoke();Assert.That(Control<Slider>("Music volume").value,Is.EqualTo(.45f));Audio.ApplySettings(settings);
    Assert.That(panel.GetComponentsInChildren<Text>().Any(t=>t.text=="Xong"),Is.False);
    if(battle!=null)Assert.That(Button("Confirm audio settings").GetComponentInChildren<Text>().text,Is.EqualTo("Chơi tiếp"));else Assert.That(GameObject.Find("Confirm audio settings"),Is.Null);
    Assert.That(GameObject.Find("Leave battle")!=null,Is.EqualTo(battle!=null));Assert.That(GameObject.Find("Retry battle")!=null,Is.EqualTo(battle!=null));if(battle!=null)Assert.That(battle.Paused,Is.True);
    foreach(var label in panel.GetComponentsInChildren<Text>())Assert.That(label.preferredHeight,Is.LessThanOrEqualTo(label.rectTransform.rect.height+1),scene+": "+label.text);
    if((scene=="MainMenu"||scene=="ForestBattle")&&SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
    {
     string name="unified-settings-"+scene;Type.GetType("VeBinhCoThach.Editor.SelectedRuntimeUpdate, VeBinhCoThach.Editor").GetMethod("CaptureCurrent").Invoke(null,new object[]{name});
     string root=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../.."));string destination=System.IO.Path.Combine(root,"evidence/SimplifiedSettings-2026-12-03");System.IO.Directory.CreateDirectory(destination);
     System.IO.File.Copy(System.IO.Path.Combine(root,"evidence/RuntimeUpdate-2026-11-11",name+".png"),System.IO.Path.Combine(destination,name+".png"),true);
    }
    Button("Close audio settings").onClick.Invoke();Assert.That(Audio.SettingsOpen,Is.False);Assert.That(_store.Data.master,Is.EqualTo(.62f));Assert.That(_store.Data.music,Is.EqualTo(.31f));Assert.That(_store.Data.effects,Is.EqualTo(.73f));
    if(battle!=null)Assert.That(battle.Paused,Is.False);
   }
  }
  [UnityTest]public IEnumerator MenuScenesShareOneMusicInstanceAndBattleCrossfadesWithoutPitchChanges()
  {var instance=Audio;GameAudio.ShowSettings();UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();int changes=Audio.MusicTransitions;yield return SceneManager.LoadSceneAsync("LevelSelect");yield return null;yield return null;AssertGearBelongsToActiveScene();yield return SceneManager.LoadSceneAsync("HeroSelect");yield return null;yield return null;AssertGearBelongsToActiveScene();Capture("settings-entry-roster");Assert.That(Audio,Is.SameAs(instance));Assert.That(Audio.MusicTransitions,Is.EqualTo(changes));yield return Battle();Assert.That(Audio.CurrentMusic,Is.EqualTo(Audio.Catalog.MusicForLevel(1)));Assert.That(Audio.MusicTransitions,Is.EqualTo(changes+1));var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.ToggleSpeed();yield return null;Assert.That(Audio.GetComponentsInChildren<AudioSource>().All(s=>s.pitch==1),Is.True);Assert.That(UnityEngine.Object.FindObjectsByType<GameAudio>(FindObjectsSortMode.None).Length,Is.EqualTo(1));}
  [UnityTest]public IEnumerator BattleSettingsPauseAndRestoreExactSpeedWhilePreviouslyPausedStaysPaused()
  {yield return Battle();var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.ToggleSpeed();b.StartNextWave();Button("Open audio settings").onClick.Invoke();yield return null;Assert.That(b.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);Assert.That(Audio.BattlePaused,Is.True);Assert.That(GameAudio.Play(SoundCue.FireShot),Is.False);Assert.That(GameAudio.Play(SoundCue.FrostHit,true),Is.True);Capture("settings-battle");Button("Close audio settings").onClick.Invoke();Assert.That(b.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(2));b.TogglePause();GameAudio.ShowSettings();yield return null;Button("Confirm audio settings").onClick.Invoke();Assert.That(b.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);}
  [UnityTest]public IEnumerator RetrySettingsTouchResetsEachMapAndKeepsAudioPreferences()
  {
   var settings=Audio.Settings;settings.music=.28f;settings.effects=.64f;Audio.ApplySettings(settings);
   foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
   {
    yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
    var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new Progress());battle.Waves.enabled=false;
    battle.SelectPad(0);Assert.That(battle.TryBuildSelected(),Is.True);battle.StartNextWave();
    battle.EnemyEscaped(battle.Spawner.Spawn(battle.Settings.Enemies[0],1));battle.ToggleSpeed();
    Assert.That(battle.CastleHealth,Is.LessThan(battle.Settings.CastleHealth));Assert.That(battle.Wallet.Gold,Is.LessThan(battle.Settings.StartingGold));
    GameAudio.ShowSettings();yield return null;Canvas.ForceUpdateCanvases();
    var retry=Button("Retry battle");var leave=Button("Leave battle");
    Assert.That(retry.GetComponentInChildren<Text>().text,Is.EqualTo("Chơi lại"));
    Assert.That(retry.transform.localPosition.x,Is.LessThan(leave.transform.localPosition.x));
    Assert.That(retry.transform.localPosition.y,Is.EqualTo(leave.transform.localPosition.y));
    Assert.That(battle.Paused,Is.True);
    int health=battle.CastleHealth,gold=battle.Wallet.Gold;var tower=battle.SelectedTower;
    var rect=(RectTransform)retry.transform;
    var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
    var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
    Assert.That(hits.Count,Is.GreaterThan(0));
    Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(retry.gameObject));
    UnityEngine.EventSystems.ExecuteEvents.Execute(retry.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
    yield return null;
    Assert.That(UnityEngine.Object.FindAnyObjectByType<BattleSession>(),Is.SameAs(battle));
    Assert.That(GameObject.Find("Battle settings card"),Is.Null);
    var panel=UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>();
    Assert.That(panel.GetComponentsInChildren<Text>().Any(t=>t.text=="Chơi lại?"),Is.True);
    Assert.That(Button("Cancel retry battle").GetComponentInChildren<Text>().text,Is.EqualTo("Hủy"));
    Assert.That(Button("Confirm retry battle").GetComponentInChildren<Text>().text,Is.EqualTo("Xác nhận"));
    if(scene=="ForestBattle")Capture("settings-retry-confirmation");
    Button("Cancel retry battle").onClick.Invoke();yield return null;
    Assert.That(Audio.SettingsOpen,Is.True);Assert.That(battle.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);
    Assert.That(battle.CastleHealth,Is.EqualTo(health));Assert.That(battle.Wallet.Gold,Is.EqualTo(gold));Assert.That(battle.SelectedTower,Is.SameAs(tower));
    Assert.That(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject,Is.EqualTo(retry.gameObject));
    Button("Retry battle").onClick.Invoke();yield return null;Canvas.ForceUpdateCanvases();
    var confirm=Button("Confirm retry battle");rect=(RectTransform)confirm.transform;
    pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));hits.Clear();
    UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
    Assert.That(hits.Count,Is.GreaterThan(0));
    Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(confirm.gameObject));
    UnityEngine.EventSystems.ExecuteEvents.Execute(confirm.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
    yield return null;yield return null;
    var restarted=UnityEngine.Object.FindAnyObjectByType<BattleSession>();restarted.Waves.enabled=false;
    Assert.That(restarted,Is.Not.SameAs(battle));Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo(scene));
    Assert.That(restarted.CastleHealth,Is.EqualTo(restarted.Settings.CastleHealth));Assert.That(restarted.Wallet.Gold,Is.EqualTo(restarted.Settings.StartingGold));
    Assert.That(restarted.Waves.WaveNumber,Is.Zero);Assert.That(restarted.SelectedTower,Is.Null);Assert.That(restarted.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(1));
    Assert.That(Audio.SettingsOpen,Is.False);Assert.That(Audio.Settings.music,Is.EqualTo(.28f));Assert.That(Audio.Settings.effects,Is.EqualTo(.64f));
    Assert.That(_store.Data.music,Is.EqualTo(.28f));Assert.That(_store.Data.effects,Is.EqualTo(.64f));
   }
  }
  [UnityTest]public IEnumerator MuteTogglesBackgroundAndVoiceLimitsRespectUserVolumes()
  {var d=Audio.Settings;d.musicEnabled=false;Audio.ApplySettings(d);Assert.That(Audio.MusicGain,Is.Zero);Assert.That(Audio.EffectsGain,Is.GreaterThan(0));d.musicEnabled=true;d.effectsEnabled=false;Audio.ApplySettings(d);Assert.That(GameAudio.Play(SoundCue.UiClick),Is.False);d.effectsEnabled=true;d.quietInBackground=true;Audio.ApplySettings(d);Audio.SetApplicationSuspended(true,false);Assert.That(Audio.MusicGain,Is.Zero);Assert.That(GameAudio.Play(SoundCue.UiClick),Is.False);Audio.SetApplicationSuspended(false,false);Assert.That(Audio.MusicGain,Is.GreaterThan(0));foreach(SoundCue cue in Enum.GetValues(typeof(SoundCue)))GameAudio.Play(cue,true);Assert.That(Audio.ActiveVoices,Is.LessThanOrEqualTo(GameAudio.VoiceLimit));d.muted=true;Audio.ApplySettings(d);Assert.That(Audio.ActiveVoices,Is.Zero);Assert.That(d.music,Is.EqualTo(.45f));yield return null;}
  [UnityTest]public IEnumerator ConstructionCombatAndSpellsProduceTheirOwnAudioCues()
  {
   yield return Battle();var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();int built=Audio.PlayedCount(SoundCue.Build);b.SelectPad(0);Assert.That(b.TryBuildSelected(),Is.True);Assert.That(Audio.PlayedCount(SoundCue.Build),Is.EqualTo(built+1));var tower=b.SelectedTower;var enemy=b.Spawner.Spawn(b.Settings.Enemies[0],1000);enemy.transform.position=tower.transform.position+Vector3.right*1.5f;enemy.Freeze(100);int wave=Audio.PlayedCount(SoundCue.WaveStart);b.StartNextWave();Assert.That(Audio.PlayedCount(SoundCue.WaveStart),Is.EqualTo(wave+1));int shot=Audio.PlayedCount(SoundCue.ArrowShot);float end=Time.realtimeSinceStartup+4;while(Audio.PlayedCount(SoundCue.ArrowShot)==shot&&Time.realtimeSinceStartup<end)yield return null;Assert.That(Audio.PlayedCount(SoundCue.ArrowShot),Is.GreaterThan(shot));yield return new WaitForSeconds(.5f);Assert.That(Audio.PlayedCount(SoundCue.ArrowHit),Is.GreaterThan(0));
   var spells=b.GetComponent<SelectedPlayerSpells>();int meteor=Audio.PlayedCount(SoundCue.MeteorHit);Assert.That(spells.Cast(0),Is.True);yield return new WaitForSeconds(1.25f);Assert.That(Audio.PlayedCount(SoundCue.MeteorHit),Is.EqualTo(meteor+1));Assert.That(spells.Cast(1),Is.True);Assert.That(spells.Cast(2),Is.True);Assert.That(spells.TryBlock(),Is.True);Assert.That(Audio.PlayedCount(SoundCue.Wind),Is.GreaterThan(0));Assert.That(Audio.PlayedCount(SoundCue.BarrierBlock),Is.GreaterThan(0));
  }
  [UnityTest]public IEnumerator MageNormalAndSkillEventsHaveSynchronizedSounds()
  {yield return Battle();var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.SelectPad(0);b.ChooseDefender(DefenderKind.Fire);Assert.That(b.TryBuildSelected(),Is.True);var tower=b.SelectedTower;var target=b.Spawner.Spawn(b.Settings.Enemies[0],1000);target.transform.position=tower.transform.position+Vector3.right*1.5f;target.Freeze(100);b.StartNextWave();Time.timeScale=4;int fire=Audio.PlayedCount(SoundCue.FireShot),charge=Audio.PlayedCount(SoundCue.FireCharge);float end=Time.realtimeSinceStartup+12;while(tower.SkillShotsFired==0&&Time.realtimeSinceStartup<end)yield return null;Assert.That(tower.NormalShotsFired,Is.GreaterThanOrEqualTo(3));Assert.That(Audio.PlayedCount(SoundCue.FireShot),Is.GreaterThanOrEqualTo(fire+4));Assert.That(Audio.PlayedCount(SoundCue.FireCharge),Is.EqualTo(charge+1));}
  [UnityTest]public IEnumerator ResultsHaveDistinctCuesAndSuppressFurtherCombatSounds()
  {yield return Battle();Audio.SetBattleResult(true);int win=Audio.PlayedCount(SoundCue.Victory);Assert.That(win,Is.GreaterThan(0));Assert.That(GameAudio.Play(SoundCue.ArrowShot),Is.False);yield return new WaitForSecondsRealtime(.06f);Audio.SetBattleResult(false);Assert.That(Audio.PlayedCount(SoundCue.Defeat),Is.GreaterThan(0));Assert.That(GameAudio.Play(SoundCue.UiBack),Is.True);}
 }
}
