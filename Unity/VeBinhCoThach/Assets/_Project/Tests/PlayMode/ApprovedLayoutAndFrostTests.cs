using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class ApprovedLayoutAndFrostTests
 {
  private sealed class Progress:ICampaignStore{public CampaignProgress Data=new CampaignProgress{highestUnlockedLevel=4};public CampaignProgress Load()=>Data;public void Save(CampaignProgress p){Data=p;}}
  [SetUp]public void Reset(){Time.timeScale=1;CampaignLoadout.Reset();}
  [UnityTearDown]public IEnumerator Cleanup(){Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
  private IEnumerator Roster(){yield return SceneManager.LoadSceneAsync("HeroSelect");yield return null;var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();ui.UseProgressStore(new Progress());Assert.That(ui.SelectLevel(4),Is.True);yield return null;}
  private static void Click(string name)=>GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
  private static void Capture(string name){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;Type.GetType("VeBinhCoThach.Editor.ApprovedDesignIntegration, VeBinhCoThach.Editor").GetMethod("CaptureCurrent").Invoke(null,new object[]{name});}
  [UnityTest] public IEnumerator TwoColumnRosterStartsWithFourEmptySlotsAndOnlyChosenHeroesCanEnter()
  {
   yield return Roster();
   var ui = UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
   var mission = GameObject.Find("Mission panel").GetComponent<RectTransform>();
   var team = GameObject.Find("Chosen squad").GetComponent<RectTransform>();
   var enemies = GameObject.Find("Enemy scouting").GetComponent<RectTransform>();
   var roster = GameObject.Find("Guardian roster").GetComponent<RectTransform>();
   Assert.That(mission.position.x, Is.LessThan(team.position.x));
   Assert.That(team.position.y, Is.GreaterThan(enemies.position.y));
   Assert.That(enemies.position.y, Is.GreaterThan(roster.position.y));
   Assert.That(roster.position.x, Is.EqualTo(team.position.x).Within(1f));
   Assert.That(roster.rect.width, Is.EqualTo(team.rect.width).Within(1f));
   Assert.That(GameObject.Find("Hero profile"), Is.Null);

   for (int i = 0; i < 4; i++)
   {
    var slot = GameObject.Find("Team slot " + i);
    var slotText = slot.GetComponentsInChildren<Text>().Where(t => !string.IsNullOrEmpty(t.text));
    CollectionAssert.AreEqual(new[] { "+" }, slotText.Select(t => t.text).ToArray());
    var choose = GameObject.Find("Toggle hero " + i).GetComponent<Button>();
    Assert.That(choose.transform.IsChildOf(roster), Is.True);
    Assert.That(choose.GetComponentInChildren<Text>().text, Is.EqualTo("Chọn"));
   }
   var enter = GameObject.Find("Enter battle").GetComponent<Button>();
   Assert.That(enter.interactable, Is.False);
   Assert.That(enter.transform.Find("Action arrow"), Is.Null);
   Assert.That(ui.Model.Mask, Is.Zero);
   Capture("unity-roster-empty-new");
   Click("Inspect 2");
   Assert.That(ui.FocusedHero, Is.EqualTo(2));
   Click("Enemy boss");
   Assert.That(ui.EnemyDetailsVisible, Is.True);
   Assert.That(ui.Enemies[ui.FocusedEnemy].Stats.IsBoss, Is.True);
   Assert.That(ui.Model.Mask, Is.Zero);
   Click("Close enemy info");
   Click("Toggle hero 2");
   Assert.That(enter.interactable, Is.True);
   CollectionAssert.AreEqual(new[] { 2 }, ui.Model.SelectionOrder);
  }
  [UnityTest]public IEnumerator ChoosingMovesHeroesUpInOrderAndRemovingReturnsThemBelow()
  {
   yield return Roster();
   var ui = UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
   var frost = GameObject.Find("Hero frost");
   var archer = GameObject.Find("Hero archer");
   Click("Toggle hero 2");
   Click("Toggle hero 0");
   yield return null;
   Assert.That(frost.activeSelf, Is.False);
   Assert.That(archer.activeSelf, Is.False);
   CollectionAssert.AreEqual(new[] { 2, 0 }, ui.Model.SelectionOrder);
   Assert.That(GameObject.Find("Team slot 0").GetComponentsInChildren<Text>().Any(t => t.text == "Băng Lam"), Is.True);
   Assert.That(GameObject.Find("Team slot 1").GetComponentsInChildren<Text>().Any(t => t.text == "Cung thủ Gió"), Is.True);
   Capture("unity-roster-selected-new");
   Click("Remove hero 0");
   Assert.That(frost.activeSelf, Is.True);
   CollectionAssert.AreEqual(new[] { 0 }, ui.Model.SelectionOrder);
   Click("Toggle hero 2");
   CollectionAssert.AreEqual(new[] { 0, 2 }, ui.Model.SelectionOrder);
   Click("Toggle hero 1");
   Click("Toggle hero 3");
   for (int i = 0; i < 4; i++)
   {
    Assert.That(GameObject.Find("Toggle hero " + i), Is.Null);
    Assert.That(GameObject.Find("Roster space " + i), Is.Not.Null);
   }
   for (int i = 0; i < 4; i++) Assert.That(ui.ToggleHero(i), Is.True);
   Assert.That(ui.Model.Mask, Is.Zero);
   Assert.That(GameObject.Find("Enter battle").GetComponent<Button>().interactable, Is.False);
  }
  [UnityTest]public IEnumerator NewRosterKeepsLocksAndPassesOnlyChosenHeroesIntoTheBattle()
  {
   yield return Roster();
   var ui=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
   for(int unlocked=1;unlocked<=4;unlocked++)
   {
    ui.UseProgressStore(new Progress{Data=new CampaignProgress{highestUnlockedLevel=unlocked}});
    Assert.That(ui.SelectLevel(1),Is.True);
    for(int hero=0;hero<4;hero++)
    {
     bool visible=GameObject.Find("Hero "+DefenderRoster.Id((DefenderKind)hero))!=null;
     Assert.That(visible,Is.EqualTo(hero<unlocked),"Unlocked count "+unlocked+", hero "+hero);
     if(hero>=unlocked)Assert.That(ui.ToggleHero(hero),Is.False);
    }
    Click("Toggle hero 0");
    Assert.That(GameObject.Find("Hero archer"),Is.Null);
    Click("Remove hero 0");
    Assert.That(GameObject.Find("Hero archer"),Is.Not.Null);
    Assert.That(ui.Model.Mask,Is.Zero);
   }
   ui.SelectLevel(4);
   Click("Toggle hero 2");Click("Toggle hero 0");Click("Enter battle");
   yield return null;yield return null;
   var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();
   battle.UseProgressStore(new Progress());
   Assert.That(battle.LoadoutMask,Is.EqualTo(5));
   Assert.That(battle.CanDeploy(DefenderKind.Frost),Is.True);
   Assert.That(battle.CanDeploy(DefenderKind.Fire),Is.False);
   battle.SelectPad(0);battle.ChooseDefender(DefenderKind.Frost);
   Assert.That(battle.TryBuildSelected(),Is.True);
   Assert.That(battle.SelectedTower.Kind,Is.EqualTo(DefenderKind.Frost));
   battle.Retry();yield return null;yield return null;
   Assert.That(UnityEngine.Object.FindAnyObjectByType<BattleSession>().LoadoutMask,Is.EqualTo(5));
  }
  [UnityTest]public IEnumerator BlizzardFreezesEveryEnemyTypeOnAllSidesButNotOutsideTheRadius()
  {
   yield return SceneManager.LoadSceneAsync("FortressBattle");yield return null;var battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new Progress());battle.Waves.enabled=false;battle.Wallet.Credit(5000);battle.SelectPad(8);battle.ChooseDefender(DefenderKind.Frost);Assert.That(battle.TryBuildSelected(),Is.True);var tower=battle.SelectedTower;var all=battle.Settings.Enemies.Where(e=>!e.IsBoss).GroupBy(e=>e.Id).Select(g=>g.First()).ToArray();Assert.That(all.Length,Is.EqualTo(6));var enemies=new EnemyAgent[6];for(int i=0;i<6;i++){enemies[i]=battle.Spawner.Spawn(all[i],1000);enemies[i].enabled=false;float a=i*Mathf.PI/3;enemies[i].transform.position=tower.transform.position+new Vector3(Mathf.Cos(a),Mathf.Sin(a))*2.2f;}var outside=battle.Spawner.Spawn(all[0],1000);outside.enabled=false;outside.transform.position=tower.transform.position+Vector3.left*(tower.Stats.Range+.7f);int outsideHealth=outside.Health;
   battle.StartNextWave();Time.timeScale=3;float end=Time.realtimeSinceStartup+12;while(!enemies.All(e=>e.Frozen)&&Time.realtimeSinceStartup<end)yield return null;Assert.That(enemies.All(e=>e.Frozen),Is.True);Assert.That(outside.Frozen,Is.False);Assert.That(outside.Health,Is.EqualTo(outsideHealth));Assert.That(tower.SkillShotsFired,Is.EqualTo(1));var effect=tower.GetComponentInChildren<FrostBlizzardEffect>();Assert.That(effect.Visible&&effect.Released,Is.True);Assert.That(effect.Radius,Is.EqualTo(tower.Stats.Range));Assert.That(tower.GetComponentsInChildren<VeBinhCoThach.Core.SpriteAnimationPlayer>().Any(p=>p.Clip!=null&&p.Clip.Id=="frost_skill_effect"),Is.False);foreach(var enemy in enemies)Assert.That(enemy.GetComponent<BattleActorView>().SelectedPlayer.Clip.Id,Does.EndWith("_frozen"));while(effect.Elapsed<2.85f)yield return null;foreach(var enemy in enemies){Assert.That(enemy.Frozen,Is.True);var view=enemy.GetComponent<BattleActorView>();Assert.That(view.SelectedPlayer.Clip.Id,Does.EndWith("_frozen"));Assert.That(view.Renderer.sprite.texture.name,Does.Contain("_frozen"),enemy.Stats.Id);Assert.That(view.Animator.enabled,Is.False,enemy.Stats.Id);}battle.TogglePause();float clock=effect.Elapsed;var positions=effect.GetComponentsInChildren<MeshFilter>().SelectMany(f=>f.sharedMesh.vertices).ToArray();yield return new WaitForSecondsRealtime(.15f);Assert.That(effect.Elapsed,Is.EqualTo(clock));CollectionAssert.AreEqual(positions,effect.GetComponentsInChildren<MeshFilter>().SelectMany(f=>f.sharedMesh.vertices).ToArray());Capture("unity-frost-radial-map");var camera=Camera.main;Vector3 oldPosition=camera.transform.position;float oldSize=camera.orthographicSize;camera.transform.position=tower.transform.position+new Vector3(0,.4f,-10);camera.orthographicSize=6.2f;var canvases=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var c in canvases)c.enabled=false;Capture("unity-frost-radial-close");foreach(var c in canvases)c.enabled=true;camera.transform.position=oldPosition;camera.orthographicSize=oldSize;battle.TogglePause();end=Time.realtimeSinceStartup+5;while(effect.Visible&&Time.realtimeSinceStartup<end)yield return null;Assert.That(effect.Visible,Is.False);outside.DespawnSilently();foreach(var enemy in enemies)enemy.DespawnSilently();
  }
 }
}
