using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class FourMapRulesTests
 {
  private BattleSettings Config(int level)=>AssetDatabase.LoadAssetAtPath<BattleSettings>("Assets/_Project/ScriptableObjects/Gameplay/"+CampaignRules.SceneName(level)+".asset");
  [Test] public void EveryMapHasCompleteRoutesIncreasingWavesAndValidSpawnReferences()
  {
   int total=0;
   for(int n=1;n<=4;n++){
    var c=Config(n);Assert.That(c,Is.Not.Null);Assert.That(c.CampaignLevel,Is.EqualTo(n));Assert.That(c.Waves.Length,Is.EqualTo(4+n*2));
    Assert.That(c.Level.GateCount,Is.EqualTo(Math.Min(3,n)));Assert.That(c.Level.Pads.Length,Is.EqualTo(6+n*2));
    var routes=BattleRoute.FromLevel(c.Level);var castle=routes[0].PositionAt(routes[0].Length);
    foreach(var r in routes){Assert.That(r.Length,Is.GreaterThan(18));Assert.That(Vector3.Distance(r.PositionAt(r.Length),castle),Is.LessThan(.001f));
     Assert.That(Vector3.Distance(r.PositionAt(0),castle),Is.GreaterThan(8));
     for(float d=.05f;d<r.Length;d+=.05f)Assert.That(Vector3.Distance(r.PositionAt(d-.05f),r.PositionAt(d)),Is.LessThanOrEqualTo(.0502f));}
    int count=c.Waves.Sum(w=>w.Groups.Sum(g=>g.Count));Assert.That(count,Is.GreaterThan(total));total=count;
    foreach(var wave in c.Waves)foreach(var g in wave.Groups){Assert.That(g.EnemyIndex,Is.InRange(0,c.Enemies.Length-1));Assert.That(g.Count,Is.Positive);Assert.That(g.Interval,Is.Positive);Assert.That(g.RouteIndex,Is.InRange(-1,routes.Length-1));}
    foreach(var e in c.Enemies){Assert.That(e.Prefab,Is.Not.Null);Assert.That(e.Prefab.GetComponent<BattleActorView>().UsesSelectedAnimation,Is.True);Assert.That(e.Health,Is.Positive);Assert.That(e.Speed,Is.Positive);}
    Assert.That(File.ReadAllText("Assets/_Project/Scenes/"+CampaignRules.SceneName(n)+".unity"),Does.Contain(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(c))));
   }
  }
  [Test] public void CampaignRewardsRoundTripAllFourWinsWithoutBreakingOldSaveOrReplays()
  {
   string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/game-tests/"+Guid.NewGuid()+".json"));Directory.CreateDirectory(Path.GetDirectoryName(path));
   try{
    File.WriteAllText(path,"{\"schema\":1,\"highestUnlockedLevel\":2,\"forestCompleted\":true,\"forestRelic\":true}");
    var store=new LocalCampaignStore(path);var p=store.Load();Assert.That(p.swampRelic||p.fortressRelic,Is.False);
    for(int n=2;n<=4;n++){LocalCampaignStore.ApplyVictory(p,n);store.Save(p);p=store.Load();Assert.That(p.Completed(n),Is.True);Assert.That(p.OwnsRelic(n-1),Is.True);Assert.That(p.highestUnlockedLevel,Is.EqualTo(Math.Min(4,n+1)));}
    Assert.That(p.LightningUnlocked&&p.CampaignCompleted,Is.True);for(int i=0;i<4;i++)Assert.That(p.OwnsRelic(i),Is.True);
    LocalCampaignStore.ApplyVictory(p,1);store.Save(p);Assert.That(store.Load().CampaignCompleted,Is.True);Assert.That(store.Load().highestUnlockedLevel,Is.EqualTo(4));
    Assert.Throws<ArgumentOutOfRangeException>(()=>LocalCampaignStore.ApplyVictory(p,5));
   }finally{foreach(var suffix in new[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
  }
  [Test] public void NewEnemiesAndBossUseApprovedArtAndDoNotReplaceEarlierMapBalance()
  {
   var swamp=Config(3);var final=Config(4);
   Assert.That(swamp.Enemies.Any(e=>e.IsFlying),Is.True);Assert.That(final.Enemies.Select(e=>e.Id).Distinct().Count(),Is.EqualTo(6));
   var boss=final.Enemies.Single(e=>e.IsBoss);Assert.That(boss.Id,Is.EqualTo("serpent"));Assert.That(boss.VisualScale,Is.GreaterThan(1));Assert.That(boss.CastleDamage,Is.GreaterThanOrEqualTo(8));
   Assert.That(final.Waves.Take(11).All(w=>w.Groups.All(g=>!final.Enemies[g.EnemyIndex].IsBoss)),Is.True);
   Assert.That(final.Waves.Last().Groups.Where(g=>final.Enemies[g.EnemyIndex].IsBoss).Sum(g=>g.Count),Is.EqualTo(1));
   Assert.That(Config(1).StartingGold,Is.EqualTo(240));Assert.That(Config(2).StartingGold,Is.EqualTo(480));
  }
 }
}
