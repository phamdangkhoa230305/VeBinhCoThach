using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class RosterRuntimeRulesTests
 {
  private BattleSettings Config(int level)=>AssetDatabase.LoadAssetAtPath<BattleSettings>("Assets/_Project/ScriptableObjects/Gameplay/"+CampaignRules.SceneName(level)+".asset");
  [SetUp]public void Reset()=>CampaignLoadout.Reset();
  [TearDown]public void Clear()=>CampaignLoadout.Reset();
  [Test]public void EveryRosterStartsEmptyAndLockedHeroesCannotBeSelected()
  {for(int n=1;n<=4;n++){var m=new HeroSelectionModel(n,new CampaignProgress{highestUnlockedLevel=n});Assert.That(m.Mask,Is.Zero);Assert.That(m.CanEnter,Is.False);Assert.That(CampaignLoadout.Confirm(m),Is.False);for(int i=n;i<4;i++)Assert.That(m.Toggle(i),Is.False);Assert.That(m.Toggle(-1)||m.Toggle(4),Is.False);Assert.That(m.Toggle(n-1),Is.True);Assert.That(m.Mask,Is.EqualTo(1<<(n-1)));Assert.That(CampaignLoadout.Confirm(m),Is.True);Assert.That(CampaignLoadout.MaskFor(n),Is.EqualTo(m.Mask));Assert.That(m.Toggle(n-1),Is.True);Assert.That(m.Mask,Is.Zero);}}
  [Test]public void SelectionOrderTracksAddRemoveReselectAndBlockedActionsDoNotChangeIt()
  {var m=new HeroSelectionModel(4,new CampaignProgress{highestUnlockedLevel=4});Assert.That(m.SelectionOrder,Is.Empty);m.Toggle(2);m.Toggle(0);CollectionAssert.AreEqual(new[]{2,0},m.SelectionOrder);m.Toggle(2);CollectionAssert.AreEqual(new[]{0},m.SelectionOrder);m.Toggle(2);CollectionAssert.AreEqual(new[]{0,2},m.SelectionOrder);Assert.That(m.Toggle(-1),Is.False);Assert.That(m.Mask,Is.EqualTo(5));var locked=new HeroSelectionModel(1,new CampaignProgress());Assert.That(locked.Toggle(2),Is.False);Assert.That(locked.SelectionOrder,Is.Empty);}
  [Test]public void LockedLevelCannotEnterEvenWithUnlockedHero()
  {var m=new HeroSelectionModel(4,new CampaignProgress());Assert.That(m.Toggle(0),Is.False);Assert.That(m.CanEnter,Is.False);Assert.That(CampaignLoadout.Confirm(m),Is.False);}
  [Test]public void IntelIncludesExactlyTheEnemiesUsedByActualWavesAndSeparateFinalBoss()
  {for(int n=1;n<=4;n++){var c=Config(n);string before=JsonUtility.ToJson(c);var rows=EnemyIntel.For(c);Assert.That(rows.Count,Is.EqualTo(new[]{2,3,5,7}[n-1]));Assert.That(rows.All(r=>r.FirstWave>=1&&r.FirstWave<=c.Waves.Length),Is.True);Assert.That(JsonUtility.ToJson(c),Is.EqualTo(before));}var boss=EnemyIntel.For(Config(4)).Single(e=>e.Stats.IsBoss);Assert.That(boss.FirstWave,Is.EqualTo(12));Assert.That(boss.Stats.Health,Is.EqualTo(1200));Assert.That(boss.CounterMask&2,Is.EqualTo(2));}
  [Test]public void TacticalCountersReflectFlyingAndArmorWithoutAddingDamageModifiers()
  {var rows=EnemyIntel.For(Config(4));Assert.That(rows.Single(e=>e.Stats.IsFlying).CounterMask,Is.EqualTo(9));Assert.That(rows.Single(e=>e.Stats.Id=="tortoise").CounterMask,Is.EqualTo(6));}
  [Test]public void AllMapsUseTheWindPrefabAndFireOnlyCastSpeedOverride()
  {for(int n=1;n<=4;n++){var c=Config(n);Assert.That(c.SelectedDefenderPrefabs[0].GetComponent<ArcherWindWings>().WindSprite,Is.Not.Null);Assert.That(c.SelectedDefenderPrefabs[1].GetComponent<SelectedMageTower>().SkillPlaybackRate,Is.EqualTo(1.4f));foreach(int i in new[]{2,3})Assert.That(c.SelectedDefenderPrefabs[i].GetComponent<SelectedMageTower>().SkillPlaybackRate,Is.EqualTo(1));Assert.That(c.SelectedAnimations.Clip("hoatinh_skill").Duration,Is.EqualTo(3.1f).Within(.002f));Assert.That(c.SelectedAnimations.Clip("hoatinh_skill").EventTimes.Single()/1.4f,Is.EqualTo(1.22857f).Within(.002f));}}
  [Test]public void WindFadesOnlyDuringFlightAndUsesTheApprovedSpritePivot()
  {Assert.That(ArcherWindWings.Opacity(0),Is.Zero);Assert.That(ArcherWindWings.Opacity(1),Is.EqualTo(1));Assert.That(ArcherWindWings.Opacity(2.1f),Is.Zero);var s=Config(1).SelectedDefenderPrefabs[0].GetComponent<ArcherWindWings>().WindSprite;Assert.That(s.pivot.x/s.rect.width,Is.EqualTo(.834375f).Within(.001f));Assert.That(s.pivot.y/s.rect.height,Is.EqualTo(.2125f).Within(.001f));}
 }
}
