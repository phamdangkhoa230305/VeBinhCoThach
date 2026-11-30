using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class SelectedIntegrationTests
 {
  private BattleSession battle;private string before;
  private sealed class MemoryProgress:ICampaignStore{public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};public void Save(CampaignProgress progress){}}
  [UnitySetUp] public IEnumerator Setup(){Time.timeScale=1;yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new MemoryProgress());battle.Waves.enabled=false;battle.Wallet.Credit(5000);before=JsonUtility.ToJson(battle.Settings);}
  [UnityTearDown] public IEnumerator Cleanup(){Time.timeScale=1;Assert.That(JsonUtility.ToJson(battle.Settings),Is.EqualTo(before));yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
  private DefenderTower Tower(DefenderKind kind){battle.SelectPad(1);Assert.That(battle.ChooseDefender(kind),Is.True);Assert.That(battle.TryBuildSelected(),Is.True);return battle.SelectedTower;}
  private EnemyAgent Target(DefenderTower tower){var enemy=battle.Spawner.Spawn(battle.Settings.Enemies[0],500);enemy.enabled=false;enemy.transform.position=tower.transform.position+new Vector3(2,.1f,0);return enemy;}
  private IEnumerator Until(Func<bool> condition,float timeout=12){float end=Time.realtimeSinceStartup+timeout;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Assert.That(condition(),Is.True,"Timed out in real combat.");}
  [UnityTest] public IEnumerator FireUsesNewPoseThenThrowsOneLargeFireballWithoutRootStretch()
  {
   var tower=Tower(DefenderKind.Fire);var enemy=Target(tower);Vector3 position=tower.transform.position;Time.timeScale=4;battle.StartNextWave();yield return Until(()=>tower.IsUsingSkill);Assert.That(tower.NormalShotsFired,Is.GreaterThanOrEqualTo(3));var view=tower.GetComponent<BattleActorView>();Assert.That(view.SelectedPlayer.Clip.Id,Is.EqualTo("hoatinh_skill"));yield return Until(()=>tower.SkillShotsFired==1);Assert.That(tower.transform.position,Is.EqualTo(position));Assert.That(Mathf.Abs(tower.transform.localScale.x),Is.EqualTo(1));Assert.That(view.Renderer.transform.localScale,Is.EqualTo(Vector3.one));yield return Until(()=>!tower.IsUsingSkill);Assert.That(tower.SkillCasts,Is.EqualTo(1));
  }
  [UnityTest] public IEnumerator FrostSkillFreezesItsActualTargetWithUnifiedFrozenClip()
  {
   var tower=Tower(DefenderKind.Frost);var enemy=Target(tower);Time.timeScale=4;battle.StartNextWave();yield return Until(()=>tower.IsUsingSkill);yield return Until(()=>enemy.Frozen);Assert.That(enemy.GetComponent<BattleActorView>().SelectedPlayer.Clip.Id,Does.EndWith("_frozen"));Assert.That(enemy.GetComponent<BattleActorView>().SelectedPlayer.Speed,Is.Zero);
  }
  [UnityTest] public IEnumerator LightningUsesOverheadCloudAndOneBranchingVolley()
  {
   var tower=Tower(DefenderKind.Lightning);Target(tower);Time.timeScale=4;battle.StartNextWave();yield return Until(()=>tower.IsUsingSkill);Assert.That(UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Core.SpriteAnimationPlayer>(FindObjectsSortMode.None).Any(p=>p.Clip!=null&&p.Clip.Id=="lightning_cloud"),Is.True);yield return Until(()=>tower.SkillShotsFired==1);yield return Until(()=>!tower.IsUsingSkill);Assert.That(tower.SkillCasts,Is.EqualTo(1));Assert.That(tower.SkillShotsFired,Is.EqualTo(1));
  }
  [UnityTest] public IEnumerator EnemyFreezePausesMovementThenResumesAndPoolingClearsFreeze()
  {
   battle.StartNextWave();var enemy=battle.Spawner.Spawn(battle.Settings.Enemies[0],20);enemy.Freeze(.22f);Vector3 point=enemy.transform.position;yield return new WaitForSeconds(.1f);Assert.That(enemy.transform.position,Is.EqualTo(point));yield return new WaitForSeconds(.25f);Assert.That(enemy.Frozen,Is.False);Assert.That(enemy.transform.position,Is.Not.EqualTo(point));enemy.Freeze(10);enemy.DespawnSilently();var reused=battle.Spawner.Spawn(battle.Settings.Enemies[0],20);Assert.That(reused.Frozen,Is.False);Assert.That(reused.GetComponent<BattleActorView>().SelectedPlayer.Speed,Is.GreaterThan(0));yield return null;
  }
  [UnityTest] public IEnumerator IceShieldEnclosesTheCastleInsteadOfTheRouteJunction()
  {
   yield return SceneManager.LoadSceneAsync("IceBattle");yield return null;battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();battle.UseProgressStore(new MemoryProgress());battle.Waves.enabled=false;before=JsonUtility.ToJson(battle.Settings);battle.StartNextWave();Assert.That(battle.GetComponent<SelectedPlayerSpells>().Cast(2),Is.True);
   var shield=UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Core.SpriteAnimationPlayer>(FindObjectsSortMode.None).Single(p=>p.Clip!=null&&p.Clip.Id=="spell_barrier");Vector3 castle=battle.Route.PositionAt(battle.Route.Length),junction=VeBinhCoThach.Data.LevelDefinition.MapToWorld(battle.Settings.Level.Routes[0].points.Last());Assert.That(Vector3.Distance(shield.transform.position,castle),Is.LessThan(1.2f));Assert.That(Vector3.Distance(shield.transform.position,junction),Is.GreaterThan(2));Vector3 position=shield.transform.position;yield return new WaitForSeconds(.6f);Assert.That(shield.transform.position,Is.EqualTo(position));
  }
  [UnityTest] public IEnumerator BarrierBlocksExactlyTwoEscapesAndCooldownSurvivesPause()
  {
   battle.StartNextWave();var spells=battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(2),Is.True);Assert.That(spells.Cast(2),Is.False);int health=battle.CastleHealth;for(int i=0;i<3;i++){var enemy=battle.Spawner.Spawn(battle.Settings.Enemies[0],1);battle.EnemyEscaped(enemy);enemy.DespawnSilently();Assert.That(battle.CastleHealth,Is.EqualTo(i<2?health:health-1));}Assert.That(spells.BarrierCharges,Is.Zero);battle.TogglePause();float remaining=spells.Remaining(2);yield return new WaitForSecondsRealtime(.1f);Assert.That(spells.Remaining(2),Is.EqualTo(remaining));battle.TogglePause();
  }
 }
}
