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
    public sealed class IceRulesTests
    {
        private BattleSettings Settings => AssetDatabase.LoadAssetAtPath<BattleSettings>("Assets/_Project/ScriptableObjects/Gameplay/IceBattle.asset");
        [Test] public void BothIceEntrancesReachTheActualCastleThroughTheSharedSegment()
        {
            var settings=Settings;var level=settings.Level;var routes=BattleRoute.FromLevel(level);
            Assert.That(level.Pads.Length,Is.EqualTo(10));Assert.That(routes.Length,Is.EqualTo(2));
            Vector3 castle=LevelDefinition.MapToWorld(level.Routes[2].points.Last());
            for(int i=0;i<2;i++)
            {
                Assert.That(routes[i].PositionAt(0),Is.EqualTo(LevelDefinition.MapToWorld(level.Routes[i].points[0])));
                Assert.That(routes[i].PositionAt(routes[i].Length),Is.EqualTo(castle));
                Assert.That(routes[i].Length,Is.GreaterThan(20));
                for(float d=.08f;d<routes[i].Length;d+=.08f)
                    Assert.That(Vector3.Distance(routes[i].PositionAt(d),routes[i].PositionAt(d-.08f)),Is.InRange(.04f,.0801f));
            }
            Assert.That(routes[0].PositionAt(0),Is.Not.EqualTo(routes[1].PositionAt(0)));
            Assert.That(settings.Waves.Length,Is.EqualTo(8));
            Assert.That(settings.Waves.Sum(w=>w.Groups.Sum(g=>g.Count)),Is.EqualTo(118));
            Assert.That(settings.Waves.SelectMany(w=>w.Groups).All(g=>g.RouteIndex==-1),Is.True);
            Assert.That(settings.Enemies.Single(e=>e.Id=="tortoise").ArmorReduction,Is.EqualTo(.6f));
        }
        [Test] public void CannonUsesApprovedSkillRecoilFrameAndConfiguredMuzzleAndPrefabs()
        {
            Assert.That(Settings.SelectedDefenderPrefabs,Has.Length.EqualTo(4));
            Assert.That(Settings.SelectedDefenderPrefabs[1],Is.TypeOf<SelectedMageTower>());
            Assert.That(Settings.SelectedDefenderPrefabs[1].Kind,Is.EqualTo(DefenderKind.Fire));
            Assert.That(Settings.CannonPrefab,Is.Null);Assert.That(Settings.CannonballPrefab,Is.Null);
            var skill=Settings.SelectedAnimations.Clip("hoatinh_skill");
            Assert.That(skill.Duration,Is.EqualTo(3.1f).Within(.001f));CollectionAssert.AreEqual(new[]{1.72f},skill.EventTimes);
            Assert.That(Settings.CannonTiers.All(t=>t.BlastRadius>0&&t.ArmorPenetration>0),Is.True);
        }
        [Test] public void OldSaveLoadsAndIceVictoryPersistsOnlyTheNewLegitimateUnlocks()
        {
            string directory=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/game-tests"));
            Directory.CreateDirectory(directory);string path=Path.Combine(directory,Guid.NewGuid()+".json");
            try
            {
                File.WriteAllText(path,"{\"schema\":1,\"highestUnlockedLevel\":2,\"forestCompleted\":true,\"forestRelic\":true}");
                var store=new LocalCampaignStore(path);var progress=store.Load();
                Assert.That(progress.CannonUnlocked,Is.True);Assert.That(progress.FrostUnlocked,Is.False);Assert.That(progress.iceRelic,Is.False);
                LocalCampaignStore.ApplyVictory(progress,2);store.Save(progress);progress=store.Load();
                Assert.That(progress.FrostUnlocked,Is.True);Assert.That(progress.iceCompleted && progress.iceRelic,Is.True);
                Assert.That(progress.forestCompleted && progress.forestRelic,Is.True);
                Assert.That(progress.highestUnlockedLevel,Is.EqualTo(3));
                progress.highestUnlockedLevel=4;LocalCampaignStore.ApplyVictory(progress,2);
                Assert.That(progress.highestUnlockedLevel,Is.EqualTo(4));
            }
            finally{foreach(string suffix in new[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
        }
    }
}
