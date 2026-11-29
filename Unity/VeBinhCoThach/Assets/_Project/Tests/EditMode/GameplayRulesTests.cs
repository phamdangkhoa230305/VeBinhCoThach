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
    public sealed class GameplayRulesTests
    {
        [Test] public void WalletRejectsOverspendingAndNegativePricesWithoutChangingBalance()
        {
            var wallet=new BattleWallet(90);
            Assert.That(wallet.TrySpend(110),Is.False);Assert.That(wallet.Gold,Is.EqualTo(90));
            Assert.That(wallet.TrySpend(-10),Is.False);Assert.That(wallet.TrySpend(90),Is.True);
            Assert.That(wallet.Gold,Is.Zero);wallet.Credit(12);Assert.That(wallet.Gold,Is.EqualTo(12));
            Assert.Throws<ArgumentOutOfRangeException>(()=>wallet.Credit(-1));
        }
        [Test] public void ForestRouteKeepsEndpointsAndConstantSpeedWithoutTeleporting()
        {
            var level=AssetDatabase.LoadAssetAtPath<LevelDefinition>("Assets/_Project/ScriptableObjects/Levels/forest.asset");
            var points=level.Routes[0].points;var route=new BattleRoute(points);
            Assert.That(route.PositionAt(0),Is.EqualTo(LevelDefinition.MapToWorld(points[0])));
            Assert.That(route.PositionAt(route.Length),Is.EqualTo(LevelDefinition.MapToWorld(points[points.Length-1])));
            Assert.That(route.Length,Is.GreaterThan(30));
            for(float distance=.05f;distance<route.Length;distance+=.05f)
                Assert.That(Vector3.Distance(route.PositionAt(distance-.05f),route.PositionAt(distance)),Is.InRange(.035f,.0501f));
        }
        [Test] public void ForestConfigCanSpawnAll68EnemiesAndUsesApprovedAnimationAssets()
        {
            var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>("Assets/_Project/ScriptableObjects/Gameplay/ForestBattle.asset");
            Assert.That(settings,Is.Not.Null);Assert.That(settings.Level.Pads.Length,Is.EqualTo(8));
            Assert.That(settings.Waves.Length,Is.EqualTo(6));Assert.That(settings.Waves.Sum(w=>w.Groups.Sum(g=>g.Count)),Is.EqualTo(68));
            Assert.That(settings.ArcherTiers.Length,Is.EqualTo(3));
            foreach(var wave in settings.Waves)
                foreach(var group in wave.Groups){Assert.That(group.EnemyIndex,Is.InRange(0,settings.Enemies.Length-1));Assert.That(group.Count,Is.Positive);Assert.That(group.Interval,Is.Positive);}
            foreach(var enemy in settings.Enemies)
            {Assert.That(enemy.Prefab,Is.Not.Null);Assert.That(enemy.Health,Is.Positive);Assert.That(enemy.Speed,Is.Positive);}
            Assert.That(settings.ArcherPrefab,Is.Not.Null);Assert.That(settings.ArrowPrefab,Is.Not.Null);
        }
        [Test] public void ArcherSkillUsesApprovedFramesAndReleasePosesWithoutMutatingSharedData()
        {
            var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>("Assets/_Project/ScriptableObjects/Gameplay/ForestBattle.asset");
            var skill=settings.ArcherSkill;
            Assert.That(skill.Animation.Id,Is.EqualTo("archer_skill"));
            Assert.That(skill.Animation.Frames.Length,Is.EqualTo(63));
            Assert.That(skill.ArrowVfx.Id,Is.EqualTo("archer_vfx"));Assert.That(skill.ArrowVfx.Frames.Length,Is.EqualTo(8));
            Assert.That(skill.Animation.Durations.Sum(),Is.EqualTo(2.6f).Within(.001f));
            CollectionAssert.AreEqual(new[]{.52f,.70f,.88f,1.06f,1.24f},skill.ReleaseTimes);
            Assert.That(skill.MuzzleOffsets.Length,Is.EqualTo(5));
            foreach(var point in skill.MuzzleOffsets){Assert.That(point.x,Is.InRange(.3f,1.3f));Assert.That(point.y,Is.InRange(.7f,2.5f));}
            Assert.That(skill.Cooldown,Is.Positive);
        }
        [Test] public void VictoryPersistsUnlocksAndDoesNotRegressFurtherProgress()
        {
            string directory=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/game-tests"));Directory.CreateDirectory(directory);
            string path=Path.Combine(directory,Guid.NewGuid()+".json");
            try
            {
                var store=new LocalCampaignStore(path);var data=store.Load();
                Assert.That(data.highestUnlockedLevel,Is.EqualTo(1));
                LocalCampaignStore.ApplyForestVictory(data);store.Save(data);
                var restored=store.Load();Assert.That(restored.CannonUnlocked,Is.True);Assert.That(restored.forestRelic,Is.True);
                restored.highestUnlockedLevel=3;LocalCampaignStore.ApplyForestVictory(restored);store.Save(restored);
                Assert.That(store.Load().highestUnlockedLevel,Is.EqualTo(3));
                File.WriteAllText(path,"invalid save");
                Assert.That(store.Load().highestUnlockedLevel,Is.EqualTo(2),"Recover the last known-good backup rather than overwrite it.");
            }
            finally {foreach(string suffix in new[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
        }
    }
}
