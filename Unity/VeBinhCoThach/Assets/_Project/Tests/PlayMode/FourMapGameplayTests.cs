using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class FourMapGameplayTests
 {
  private BattleSession battle;private MemoryStore store;private string before;
  private sealed class MemoryStore:ICampaignStore
  {
   public CampaignProgress Data=new CampaignProgress();public int Saves;
   public CampaignProgress Load()=>Data;public void Save(CampaignProgress p){Data=p;Saves++;}
  }
  [Serializable] private sealed class Result{public int map,waves,castle,gold,investment,kills,skillCasts,highestUnlockedLevel,bossHealthAtEnd;public bool won,bossSeen,bossKilled,memoryStoreOnly;public string trace;}
  [UnityTearDown] public IEnumerator Cleanup(){CampaignLoadout.Reset();Time.timeScale=1;if(battle!=null)Assert.That(JsonUtility.ToJson(battle.Settings),Is.EqualTo(before),"Combat must not mutate shared settings.");yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
  private IEnumerator Load(int n)
  {
   CampaignLoadout.Reset();Time.timeScale=1;yield return SceneManager.LoadSceneAsync(CampaignRules.SceneName(n));yield return null;
   battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();Assert.That(battle,Is.Not.Null);
   store=new MemoryStore();if(n>1)LocalCampaignStore.ApplyVictory(store.Data,n-1);battle.UseProgressStore(store);before=JsonUtility.ToJson(battle.Settings);
  }
  [UnityTest] public IEnumerator SwampTenWavesWinWithEarnedGoldUnlockLightningAndContinueToFortress(){yield return Win(3);}
  [UnityTest] public IEnumerator FortressTwelveWavesWinDefeatBossAndCompleteAllRelics(){yield return Win(4);}
  private IEnumerator Win(int n)
  {
   yield return Load(n);
   int[] order=n==3?new[]{5,6,9,10,1,4,8,7,3,0,11,2}:new[]{8,7,9,6,12,3,13,2,5,10,4,0,11,1};
   int[] fire=n==3?new[]{5,10,8,1}:new[]{8,9,12,3,10,13};int[] frost=n==3?new[]{9,4,7}:new[]{5,2};int[] lightning=n==4?new[]{7,6,4}:Array.Empty<int>();
   float end=Time.realtimeSinceStartup+120,next=0;int wave=-1;bool bossSeen=false,bossKilled=false;EnemyAgent boss=null;int bossVersion=0;string trace="";var observed=new HashSet<string>();
   Time.timeScale=12;
   while(battle.Phase!=BattlePhase.Victory&&battle.Phase!=BattlePhase.Defeat&&Time.realtimeSinceStartup<end)
   {
    foreach(var enemy in battle.Spawner.ActiveEnemies){observed.Add(enemy.Stats.Id);if(enemy.Stats.IsBoss){bossSeen=true;boss=enemy;bossVersion=enemy.SpawnVersion;Assert.That(Mathf.Abs(enemy.transform.localScale.x),Is.EqualTo(enemy.Stats.VisualScale));Assert.That(enemy.transform.localScale.y,Is.EqualTo(enemy.Stats.VisualScale));}}
    if(bossSeen&&boss!=null&&!boss.Alive&&boss.SpawnVersion==bossVersion&&boss.Health==0)bossKilled=true;
    if(Time.time>=next){next=Time.time+.35f;
     if(wave!=battle.Waves.WaveNumber){wave=battle.Waves.WaveNumber;trace+=" | w"+wave+" hp"+battle.CastleHealth+" gold"+battle.Wallet.Gold;}
     foreach(int pad in order){battle.SelectPad(pad);if(battle.SelectedTower!=null)continue;var kind=fire.Contains(pad)?DefenderKind.Fire:frost.Contains(pad)?DefenderKind.Frost:lightning.Contains(pad)?DefenderKind.Lightning:DefenderKind.Archer;Assert.That(battle.ChooseDefender(kind),Is.True);if(battle.Wallet.Gold>=battle.Price(kind))Assert.That(battle.TryBuildSelected(),Is.True);else break;}
     if(battle.GetComponentsInChildren<DefenderTower>().Length==order.Length)
      foreach(int pad in fire.Concat(lightning).Concat(frost).Concat(order.Except(fire.Concat(lightning).Concat(frost)))){battle.SelectPad(pad);var t=battle.SelectedTower;if(t.Tier>=t.Tiers.Length-1)continue;if(battle.Wallet.Gold>=t.Stats.UpgradeCost)Assert.That(battle.TryUpgradeSelected(),Is.True);else break;}
     if(battle.Phase==BattlePhase.Preparation)battle.StartNextWave();
     else{var spells=battle.GetComponent<SelectedPlayerSpells>();if(battle.Spawner.ActiveCount>=6){spells.Cast(0);spells.Cast(1);}if(battle.Spawner.ActiveEnemies.Any(e=>e.Progress>.8f))spells.Cast(2);}
    }
    yield return null;
   }
   bossKilled=battle.BossesDefeated>0;
   var result=new Result{bossHealthAtEnd=boss==null?-1:boss.Health,kills=battle.EnemiesDefeated,map=n,waves=battle.Waves.WaveNumber,castle=battle.CastleHealth,gold=battle.Wallet.Gold,investment=battle.GetComponentsInChildren<DefenderTower>().Sum(t=>t.InvestedGold),skillCasts=battle.GetComponentsInChildren<DefenderTower>().Sum(t=>t.SkillCasts),highestUnlockedLevel=store.Data.highestUnlockedLevel,won=battle.Phase==BattlePhase.Victory,bossSeen=bossSeen,bossKilled=bossKilled,memoryStoreOnly=true,trace=trace};
#if UNITY_EDITOR
   string dir=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../../evidence/FourMapCampaign"));System.IO.Directory.CreateDirectory(dir);System.IO.File.WriteAllText(System.IO.Path.Combine(dir,"map-"+n+"-playtest.json"),JsonUtility.ToJson(result,true));
#endif
   Assert.That(battle.Phase,Is.EqualTo(BattlePhase.Victory),trace+" | final gold "+battle.Wallet.Gold);Assert.That(battle.Waves.WaveNumber,Is.EqualTo(n*2+4));Assert.That(battle.ProgressSaved,Is.True);Assert.That(store.Saves,Is.EqualTo(1));Assert.That(result.skillCasts,Is.GreaterThan(0));Assert.That(store.Data.Completed(n)&&store.Data.OwnsRelic(n-1),Is.True);
   Assert.That(observed.Contains("bat")&&observed.Contains("beetle"),Is.True);
   if(n==4){Assert.That(bossSeen&&bossKilled,Is.True,"The final boss must actually die, not merely escape.");Assert.That(store.Data.CampaignCompleted,Is.True);for(int i=0;i<4;i++)Assert.That(store.Data.OwnsRelic(i),Is.True);Assert.That(battle.ContinueCampaign(),Is.False);}
   else{
    Assert.That(store.Data.LightningUnlocked,Is.True);var button=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name=="Next campaign level");Assert.That(button.interactable,Is.True);button.onClick.Invoke();yield return null;yield return null;
    Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("HeroSelect"));var roster=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();roster.UseProgressStore(store);Assert.That(roster.SelectLevel(4),Is.True);for(int i=0;i<4;i++)roster.ToggleHero(i);Assert.That(roster.EnterBattle(),Is.True);yield return null;yield return null;Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("FortressBattle"));battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();before=JsonUtility.ToJson(battle.Settings);battle.UseProgressStore(store);Assert.That(battle.CanDeploy(DefenderKind.Lightning),Is.True);
   }
  }
  [UnityTest] public IEnumerator SwampWithoutDefenseLosesAndRetryKeepsTheSameMap(){yield return LoseAndRetry(3);}
  [UnityTest] public IEnumerator FortressWithoutDefenseLosesAndRetryKeepsTheSameMap(){yield return LoseAndRetry(4);}
  private IEnumerator LoseAndRetry(int n)
  {
   yield return Load(n);Time.timeScale=12;float end=Time.realtimeSinceStartup+45;
   while(battle.Phase!=BattlePhase.Defeat&&Time.realtimeSinceStartup<end){if(battle.Phase==BattlePhase.Preparation)battle.StartNextWave();yield return null;}
   Assert.That(battle.Phase,Is.EqualTo(BattlePhase.Defeat));Assert.That(store.Saves,Is.Zero);Assert.That(store.Data.Completed(n),Is.False);Assert.That(store.Data.OwnsRelic(n-1),Is.False);Assert.That(battle.ContinueCampaign(),Is.False);
   battle.Retry();yield return null;yield return null;Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo(CampaignRules.SceneName(n)));battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();before=JsonUtility.ToJson(battle.Settings);Assert.That(battle.Phase,Is.EqualTo(BattlePhase.Preparation));Assert.That(battle.CastleHealth,Is.EqualTo(battle.Settings.CastleHealth));
  }
  [UnityTest] public IEnumerator BarrierRepelsBossWithoutDeletingItOrAwardingVictory()
  {
   yield return Load(4);battle.Waves.enabled=false;battle.StartNextWave();
   var stats=battle.Settings.Enemies.Single(e=>e.IsBoss);var boss=battle.Spawner.Spawn(stats,3);
   typeof(EnemyAgent).GetField("_distance",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(boss,battle.Route.Length-.01f);
   int health=boss.Health,version=boss.SpawnVersion;var spells=battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(2),Is.True);
   float end=Time.realtimeSinceStartup+2;while(spells.BarrierCharges==2&&Time.realtimeSinceStartup<end)yield return null;
   Assert.That(spells.BarrierCharges,Is.EqualTo(1));Assert.That(boss.Alive,Is.True);Assert.That(boss.Frozen,Is.True);Assert.That(boss.SpawnVersion,Is.EqualTo(version));Assert.That(boss.Health,Is.EqualTo(health));Assert.That(boss.RemainingDistance,Is.GreaterThan(3.9f));Assert.That(battle.Spawner.ActiveCount,Is.EqualTo(1));Assert.That(battle.BossesDefeated,Is.Zero);Assert.That(battle.Phase,Is.EqualTo(BattlePhase.Fighting));
  }
  [UnityTest] public IEnumerator NewMapsHaveClickablePadsAllEntrancesAndCorrectRosterLocks()
  {
   for(int n=3;n<=4;n++){
    yield return Load(n);Assert.That(UnityEngine.Object.FindObjectsByType<PlacementPadButton>(FindObjectsSortMode.None).Length,Is.EqualTo(battle.Settings.Level.Pads.Length));
    Assert.That(battle.CanDeploy(DefenderKind.Frost),Is.True);Assert.That(battle.CanDeploy(DefenderKind.Lightning),Is.EqualTo(n==4));
    foreach(var pad in UnityEngine.Object.FindObjectsByType<PlacementPadButton>(FindObjectsSortMode.None)){
     UnityEngine.EventSystems.ExecuteEvents.Execute(pad.gameObject,new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current),UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);Assert.That(battle.SelectedPad,Is.InRange(0,battle.Settings.Level.Pads.Length-1));}
    battle.Waves.enabled=false;battle.StartNextWave();for(int r=0;r<3;r++){var e=battle.Spawner.Spawn(battle.Settings.Enemies[0],1,r);Assert.That(e.RouteIndex,Is.EqualTo(r));Assert.That(e.transform.position,Is.EqualTo(battle.Routes[r].PositionAt(0)));}
    var spells=battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(2),Is.True);var shield=UnityEngine.Object.FindObjectsByType<VeBinhCoThach.Core.SpriteAnimationPlayer>(FindObjectsSortMode.None).Single(p=>p.Clip!=null&&p.Clip.Id=="spell_barrier");Assert.That(Vector3.Distance(shield.transform.position,battle.Route.PositionAt(battle.Route.Length)),Is.LessThan(1.2f));
    Assert.That(JsonUtility.ToJson(battle.Settings),Is.EqualTo(before));
   }
  }
 }
}
