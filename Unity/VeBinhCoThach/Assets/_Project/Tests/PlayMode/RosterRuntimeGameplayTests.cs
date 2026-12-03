using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Audio;
namespace VeBinhCoThach.Tests
{
 public sealed class RosterRuntimeGameplayTests
 {
  private sealed class Store:ICampaignStore{public CampaignProgress Data=new CampaignProgress{highestUnlockedLevel=4};public CampaignProgress Load()=>Data;public void Save(CampaignProgress p){Assert.Fail("Roster tests must never save real progress.");}}
  [SetUp]public void Reset(){CampaignLoadout.Reset();Time.timeScale=1;}
  [UnityTearDown]public IEnumerator Cleanup(){CampaignLoadout.Reset();Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
  private IEnumerator Selection(){yield return SceneManager.LoadSceneAsync("HeroSelect");yield return null;var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();ui.UseProgressStore(new Store());Assert.That(ui.SelectLevel(4),Is.True);yield return null;}
  private static void Capture(string name){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;var type=Type.GetType("VeBinhCoThach.Editor.SelectedRuntimeUpdate, VeBinhCoThach.Editor");type.GetMethod("CaptureCurrent").Invoke(null,new object[]{name});}
  private static void CaptureReadable(HeroSelectionScreen ui,string name)
  {
   // The capture target is 1600 x 900; ignore the Editor Game view's temporary scale.
   var frame=ui.transform.Find("Safe area/Selection stage");var scale=frame.localScale;
   try{frame.localScale=Vector3.one;Capture(name);}finally{frame.localScale=scale;}
  }
  private static void AssertReadable(HeroSelectionScreen ui)
  {
   Canvas.ForceUpdateCanvases();
   foreach(var text in ui.GetComponentsInChildren<Text>())
   {
    if(string.IsNullOrEmpty(text.text))continue;
    Assert.That(text.fontSize,Is.GreaterThanOrEqualTo(14),text.name);
    Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+1),text.name+": "+text.text);
    text.font.RequestCharactersInTexture(text.text,text.fontSize,text.fontStyle);
    foreach(char character in text.text)if(char.IsLetterOrDigit(character))Assert.That(text.font.HasCharacter(character),Is.True,"Missing Vietnamese glyph: "+character);
   }
  }
  [UnityTest]public IEnumerator LargerSelectionStepsAndReadableCopyFitAllMapsAndHeroProfiles()
  {
   yield return Selection();var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
   var steps=ui.transform.Find("Safe area/Selection stage/Selection steps");Assert.That(steps,Is.Not.Null);
   foreach(string name in new[]{"Choose stage","Choose squad","Defend castle"})Assert.That(steps.Find(name).GetComponent<Text>().fontSize,Is.GreaterThanOrEqualTo(22));
   for(int level=1;level<=4;level++)
   {
    Assert.That(ui.SelectLevel(level),Is.True);yield return null;AssertReadable(ui);
    for(int hero=0;hero<4;hero++){ui.FocusHero(hero);yield return null;AssertReadable(ui);}
    for(int enemy=0;enemy<ui.Enemies.Count;enemy++)
    {
     ui.FocusEnemy(enemy);yield return null;AssertReadable(ui);
     ui.OpenEnemyInfo();yield return null;AssertReadable(ui);ui.CloseEnemyInfo();
    }
   }
   ui.SelectLevel(1);yield return null;CaptureReadable(ui,"readable-roster-empty");
   ui.ToggleHero(0);ui.ToggleHero(1);yield return null;AssertReadable(ui);CaptureReadable(ui,"readable-roster-selected");
   if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
   {
    string root=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../.."));string destination=System.IO.Path.Combine(root,"evidence/RosterReadability-2026-12-03");System.IO.Directory.CreateDirectory(destination);
    foreach(string name in new[]{"readable-roster-empty","readable-roster-selected"})System.IO.File.Copy(System.IO.Path.Combine(root,"evidence/RuntimeUpdate-2026-11-11",name+".png"),System.IO.Path.Combine(destination,name+".png"),true);
   }
  }
  [UnityTest] public IEnumerator RosterUsesStandardCornerControlsWithoutRemovedCopy()
  {
   yield return Selection();
   var ui = UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
   foreach (string removed in new[] { "Brand", "Eyebrow", "Title", "Subtitle", "Selection instruction", "Selection controls" })
    Assert.That(ui.transform.Find("Safe area/Selection stage/" + removed), Is.Null, removed);
   var back = GameObject.Find("Back to campaign").GetComponent<Button>();
   var settings = GameObject.Find("Open audio settings").GetComponent<Button>();
   Assert.That(UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Count(b => b.name == "Open audio settings"), Is.EqualTo(1));
   foreach (var button in new[] { back, settings })
   {
    Assert.That(((RectTransform)button.transform).sizeDelta, Is.EqualTo(new Vector2(54,54)));
    Assert.That(button.targetGraphic, Is.TypeOf<BattleHudShape>());
   }
   Assert.That(back.GetComponentInChildren<Text>().text, Is.EqualTo("←"));
   Assert.That(settings.GetComponentInChildren<BattleHudShape>().Kind, Is.EqualTo(BattleHudShape.Shape.Plate));
   ui.ToggleHero(0);
   int mask = ui.Model.Mask;
   settings.onClick.Invoke();
   yield return null;
   Assert.That(GameAudio.Current.SettingsOpen, Is.True);
   GameObject.Find("Close audio settings").GetComponent<Button>().onClick.Invoke();
   yield return null;
   Assert.That(ui.Model.Mask, Is.EqualTo(mask));
   back.onClick.Invoke();
   yield return null;
   yield return null;
   Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("LevelSelect"));
  }
  [UnityTest]public IEnumerator CampaignGateRoutesThroughEmptyPrebattleRoster()
  {yield return SceneManager.LoadSceneAsync("LevelSelect");yield return null;var map=UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>();Assert.That(map.SelectLevel(1),Is.True);GameObject.Find("Select campaign region 0").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("HeroSelect"));var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();Assert.That(ui.Model.Mask,Is.Zero);Assert.That(ui.Enemies.Count,Is.EqualTo(2));Assert.That(ui.EnterBattle(),Is.False);Assert.That(GameObject.Find("Enter battle").GetComponent<Button>().interactable,Is.False);}
  [UnityTest]public IEnumerator ScoutingAndHeroProfilesDoNotAutoSelectAndBossInfoMatchesWave()
  {yield return Selection();var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();Assert.That(ui.Enemies.Count,Is.EqualTo(7));ui.FocusHero(2);ui.FocusEnemy(ui.Enemies.ToList().FindIndex(e=>e.Stats.IsBoss));ui.OpenEnemyInfo();Assert.That(ui.EnemyDetailsVisible,Is.True);Assert.That(ui.Model.Mask,Is.Zero);Capture("unity-enemy-intel");ui.CloseEnemyInfo();Assert.That(ui.Model.Mask,Is.Zero);Assert.That(ui.ToggleHero(1),Is.True);Assert.That(ui.Model.Mask,Is.EqualTo(2));ui.ToggleHero(1);Assert.That(ui.Model.Mask,Is.Zero);Capture("unity-roster-empty");ui.ToggleHero(0);ui.ToggleHero(1);Capture("unity-roster-selected");}
  [UnityTest]public IEnumerator ChosenSquadRestrictsActualPlacementAndSurvivesRetry()
  {yield return Selection();var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();ui.ToggleHero(2);Assert.That(ui.EnterBattle(),Is.True);yield return null;yield return null;var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new Store());Assert.That(battle.LoadoutMask,Is.EqualTo(4));Assert.That(battle.CanDeploy(DefenderKind.Frost),Is.True);foreach(var kind in new[]{DefenderKind.Archer,DefenderKind.Fire,DefenderKind.Lightning}){Assert.That(battle.CanDeploy(kind),Is.False);Assert.That(battle.ChooseDefender(kind),Is.False);}battle.SelectPad(0);Assert.That(battle.TryBuildSelected(),Is.True);Assert.That(battle.SelectedTower.Kind,Is.EqualTo(DefenderKind.Frost));battle.Retry();yield return null;yield return null;battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new Store());Assert.That(battle.LoadoutMask,Is.EqualTo(4));Assert.That(battle.CanDeploy(DefenderKind.Archer),Is.False);}
  private IEnumerator LoadCombat(DefenderKind kind)
  {yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new Store());battle.Waves.enabled=false;battle.SelectPad(0);Assert.That(battle.ChooseDefender(kind),Is.True);Assert.That(battle.TryBuildSelected(),Is.True);var tower=battle.SelectedTower;var enemy=battle.Spawner.Spawn(battle.Settings.Enemies[0],1000);enemy.transform.position=tower.transform.position+Vector3.right*1.5f;enemy.Freeze(100);battle.StartNextWave();Time.timeScale=4;}
  private IEnumerator Until(Func<bool> condition){float end=Time.realtimeSinceStartup+15;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Assert.That(condition(),Is.True);}
  [UnityTest]public IEnumerator FireCastIsFasterAndReleaseUsesTheSameAnimationClock()
  {yield return LoadCombat(DefenderKind.Fire);var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();var tower=battle.SelectedTower;Vector3 root=tower.transform.position;yield return Until(()=>tower.IsUsingSkill);Assert.That(tower.NormalShotsFired,Is.GreaterThanOrEqualTo(3));Assert.That(tower.SkillDuration,Is.EqualTo(3.1f/1.4f).Within(.005f));float start=Time.time-tower.SkillElapsed;yield return Until(()=>tower.SkillShotsFired>0);Assert.That(Time.time-start,Is.EqualTo(1.72f/1.4f).Within(.23f));battle.TogglePause();float clock=tower.SkillElapsed;yield return new WaitForSecondsRealtime(.12f);Assert.That(tower.SkillElapsed,Is.EqualTo(clock));battle.TogglePause();yield return Until(()=>!tower.IsUsingSkill);Assert.That(Time.time-start,Is.EqualTo(3.1f/1.4f).Within(.25f));Assert.That(tower.transform.position,Is.EqualTo(root));}
  [UnityTest]public IEnumerator WindWingsFollowFlightFreezeOnPauseAndDisappearAfterLanding()
  {yield return LoadCombat(DefenderKind.Archer);var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();var tower=battle.SelectedTower;var wings=tower.GetComponent<ArcherWindWings>();Vector3 root=tower.transform.position;yield return Until(()=>tower.IsUsingSkill&&tower.SkillElapsed>.65f);Assert.That(wings.Visible,Is.True);var renderers=tower.GetComponentsInChildren<SpriteRenderer>().Where(r=>r.gameObject.name.StartsWith("VFX/Wind")).ToArray();Assert.That(renderers.Length,Is.EqualTo(2));Assert.That(renderers.All(r=>r.sortingOrder<tower.GetComponent<BattleActorView>().Renderer.sortingOrder),Is.True);battle.TogglePause();var pos=renderers[0].transform.localPosition;yield return new WaitForSecondsRealtime(.1f);Assert.That(renderers[0].transform.localPosition,Is.EqualTo(pos));Capture("unity-archer-wind-full-map");var camera=Camera.main;var oldPos=camera.transform.position;float size=camera.orthographicSize;camera.transform.position=tower.transform.position+new Vector3(1.2f,1.35f,-10);camera.orthographicSize=2.4f;var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var canvas in canvases)canvas.enabled=false;Capture("unity-archer-wind");foreach(var canvas in canvases)canvas.enabled=true;camera.transform.position=oldPos;camera.orthographicSize=size;battle.TogglePause();yield return Until(()=>!tower.IsUsingSkill);yield return null;Assert.That(wings.Visible,Is.False);Assert.That(tower.transform.position,Is.EqualTo(root));}
 }
}
