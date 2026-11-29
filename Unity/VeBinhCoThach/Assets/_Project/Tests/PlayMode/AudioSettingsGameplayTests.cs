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
  private static T Control<T>(string name)where T:Component=>GameObject.Find(name).GetComponent<T>();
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
   int count=Audio.PlayedCount(SoundCue.FrostHit);Button("Preview effect").onClick.Invoke();Assert.That(Audio.PlayedCount(SoundCue.FrostHit),Is.EqualTo(count+1));
   Capture("settings-menu");Button("Confirm audio settings").onClick.Invoke();Assert.That(Audio.SettingsOpen,Is.False);Assert.That(_store.Data.effects,Is.EqualTo(.73f));Assert.That(_store.Saves,Is.GreaterThan(0));GameAudio.ShowSettings();yield return null;Assert.That(Control<Slider>("Master volume").value,Is.EqualTo(.62f));
   Control<Toggle>("Mute all").isOn=true;Assert.That(Audio.MusicGain,Is.Zero);Assert.That(Audio.EffectsGain,Is.Zero);Assert.That(Button("Preview effect").interactable,Is.False);Control<Toggle>("Mute all").isOn=false;Assert.That(Audio.Settings.master,Is.EqualTo(.62f));Button("Reset audio defaults").onClick.Invoke();Assert.That(Control<Slider>("Music volume").value,Is.EqualTo(.45f));
  }
  private static void AssertGearBelongsToActiveScene(){var buttons=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Where(b=>b.name=="Open audio settings").ToArray();Assert.That(buttons.Length,Is.EqualTo(1));Assert.That(buttons[0].gameObject.scene,Is.EqualTo(SceneManager.GetActiveScene()));}
  [UnityTest]public IEnumerator MenuScenesShareOneMusicInstanceAndBattleCrossfadesWithoutPitchChanges()
  {var instance=Audio;GameAudio.ShowSettings();UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();int changes=Audio.MusicTransitions;yield return SceneManager.LoadSceneAsync("LevelSelect");yield return null;yield return null;AssertGearBelongsToActiveScene();yield return SceneManager.LoadSceneAsync("HeroSelect");yield return null;yield return null;AssertGearBelongsToActiveScene();Capture("settings-entry-roster");Assert.That(Audio,Is.SameAs(instance));Assert.That(Audio.MusicTransitions,Is.EqualTo(changes));yield return Battle();Assert.That(Audio.CurrentMusic,Is.EqualTo(Audio.Catalog.MusicForLevel(1)));Assert.That(Audio.MusicTransitions,Is.EqualTo(changes+1));var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.ToggleSpeed();yield return null;Assert.That(Audio.GetComponentsInChildren<AudioSource>().All(s=>s.pitch==1),Is.True);Assert.That(UnityEngine.Object.FindObjectsByType<GameAudio>(FindObjectsSortMode.None).Length,Is.EqualTo(1));}
  [UnityTest]public IEnumerator BattleSettingsPauseAndRestoreExactSpeedWhilePreviouslyPausedStaysPaused()
  {yield return Battle();var b=UnityEngine.Object.FindAnyObjectByType<BattleSession>();b.ToggleSpeed();b.StartNextWave();Button("Open audio settings").onClick.Invoke();yield return null;Assert.That(b.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);Assert.That(Audio.BattlePaused,Is.True);Assert.That(GameAudio.Play(SoundCue.FireShot),Is.False);Assert.That(GameAudio.Play(SoundCue.FrostHit,true),Is.True);Capture("settings-battle");Button("Close audio settings").onClick.Invoke();Assert.That(b.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(2));b.TogglePause();GameAudio.ShowSettings();yield return null;Button("Confirm audio settings").onClick.Invoke();Assert.That(b.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);}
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
