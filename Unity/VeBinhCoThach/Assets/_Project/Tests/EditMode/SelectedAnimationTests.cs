using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
 public sealed class SelectedAnimationTests
 {
  private SelectedAnimationLibrary Library=>AssetDatabase.LoadAssetAtPath<SelectedAnimationLibrary>("Assets/_Project/ScriptableObjects/SelectedAnimations/Library.asset");
  [Test] public void EveryActiveClipUsesCurrentAtlasAndValidPositiveDurations()
  {
   Assert.That(Library.Revision,Is.EqualTo("consolidated-26-10-6.4"));Assert.That(Library.Clips,Has.Length.EqualTo(65));
   foreach(var clip in Library.Clips){Assert.That(clip.Frames.Length,Is.EqualTo(clip.Durations.Length),clip.Id);Assert.That(clip.Durations.All(d=>d>0),Is.True,clip.Id);foreach(var frame in clip.Frames){Assert.That(frame,Is.Not.Null);StringAssert.Contains("/Art/SelectedAnimations/",AssetDatabase.GetAssetPath(frame.texture));}}
   Assert.That(Library.Clips.Any(c=>c.Id.StartsWith("cannon")),Is.False);
  }
  [TestCase("archer",2.6f,5)] [TestCase("hoatinh",3.1f,1)] [TestCase("frost",4.9f,1)] [TestCase("lightning",4.1f,4)]
  public void HeroSkillsRetainSelectedTimingAndRegisteredGround(string id,float duration,int releases)
  {
   var skill=Library.Clip(id+"_skill");Assert.That(skill.Duration,Is.EqualTo(duration).Within(.001f));Assert.That(skill.EventTimes.Length,Is.EqualTo(releases));
   foreach(string state in new[]{"idle","attack","skill"}){var clip=Library.Clip(id+"_"+state);Assert.That(clip.Emitters.Length,Is.EqualTo(clip.Frames.Length));foreach(var frame in clip.Frames)Assert.That(frame.pivot,Is.EqualTo(new Vector2(160,32)),id+"/"+state);}
  }
  [TestCase("beetle")] [TestCase("wolf")] [TestCase("tortoise")] [TestCase("bat")] [TestCase("serpent")] [TestCase("slime")]
  public void EnemyMoveAndFreezeKeepSourceCycleAndSameFootRegistration(string id)
  {
   var move=Library.Clip(id+"_move");var freeze=Library.Clip(id+"_frozen");Assert.That(move.Duration,Is.EqualTo(16f/12).Within(.001f));Assert.That(freeze.Duration,Is.EqualTo(move.Duration).Within(.0001f));
   Assert.That(move.Frames.Length,Is.EqualTo(32));foreach(string state in new[]{"move","hit","death","frozen"})Assert.That(Library.Clip(id+"_"+state),Is.Not.Null);
   for(int i=0;i<move.Frames.Length;i++)Assert.That(move.Frames[i].pivot,Is.EqualTo(freeze.Frames[i].pivot));
  }
  [Test] public void SelectedPrefabRosterIsCompleteAndNoLongerUsesOldAnimatorControllers()
  {
   foreach(string guid in AssetDatabase.FindAssets("t:BattleSettings")){
    var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>(AssetDatabase.GUIDToAssetPath(guid));Assert.That(settings.SelectedDefenderPrefabs,Has.Length.EqualTo(4));
    for(int i=0;i<4;i++){var prefab=settings.SelectedDefenderPrefabs[i];Assert.That(prefab,Is.Not.Null);Assert.That((int)prefab.Kind,Is.EqualTo(i));var actor=prefab.GetComponent<ActorVisual>();Assert.That(actor.Animator.runtimeAnimatorController,Is.Null);Assert.That(actor.Animator.enabled,Is.False);Assert.That(actor.Renderer.sortingLayerName,Is.EqualTo("Characters"));Assert.That(prefab.GetComponent<BattleActorView>().UsesSelectedAnimation,Is.True);Assert.That(prefab.GetComponents<BattleActorView>().Length,Is.EqualTo(1),prefab.name);Assert.That(prefab.GetComponent<BattleActorView>().SelectedPlayer.enabled,Is.True,prefab.name);}
    foreach(var enemy in settings.Enemies){var prefab=enemy.Prefab;Assert.That(prefab.GetComponents<BattleActorView>().Length,Is.EqualTo(1),enemy.Id);Assert.That(prefab.GetComponentsInChildren<SpriteAnimationPlayer>(true).Length,Is.EqualTo(1),enemy.Id);Assert.That(prefab.GetComponent<BattleActorView>().SelectedPlayer.enabled,Is.True,enemy.Id);}
    Assert.That(settings.CannonPrefab,Is.Null);Assert.That(settings.CannonballPrefab,Is.Null);
   }
  }
  [Test] public void CelPlayerEmitsOnceForLargeDeltaWithoutMovingRootOrMutatingSharedClip()
  {
   var root=new GameObject("animation test");try{var visual=new GameObject("Visual",typeof(SpriteRenderer),typeof(SpriteAnimationPlayer));visual.transform.SetParent(root.transform,false);var player=visual.GetComponent<SpriteAnimationPlayer>();var clip=Library.Clip("hoatinh_attack");var frames=clip.Frames.ToArray();int emitted=0,completed=0;player.Configure(visual.GetComponent<SpriteRenderer>(),clip);player.Released+=i=>emitted++;player.Completed+=()=>completed++;player.Advance(.46f);Assert.That(emitted,Is.EqualTo(1));player.Advance(1);player.Advance(1);Assert.That(emitted,Is.EqualTo(1));Assert.That(completed,Is.EqualTo(1));Assert.That(root.transform.position,Is.EqualTo(Vector3.zero));Assert.That(visual.transform.localScale,Is.EqualTo(Vector3.one));CollectionAssert.AreEqual(frames,clip.Frames);}
   finally{Object.DestroyImmediate(root);}
  }
  [Test] public void SpellsAndRelicsKeepCompleteSelectedPlaybackData()
  {foreach(string id in new[]{"spell_meteor","spell_wind","spell_barrier","lightning_cloud","lightning_bolt","vfx_fireball"})Assert.That(Library.Clip(id),Is.Not.Null,id);var relics=Library.Clips.Where(c=>c.Id.StartsWith("relic_")).ToArray();Assert.That(relics,Has.Length.EqualTo(4));Assert.That(relics.All(c=>c.Loop&&Mathf.Abs(c.Duration-6)<.001f),Is.True);}
  [Test] public void AllFourBattlesKeepAnExplicitVertexColorMaterialForLightningRibbons()
  {
   var ids=AssetDatabase.FindAssets("t:BattleSettings",new[]{"Assets/_Project/ScriptableObjects/Gameplay"});Assert.That(ids.Length,Is.EqualTo(4));
   foreach(var id in ids){var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>(AssetDatabase.GUIDToAssetPath(id));Assert.That(settings.LightningRibbonMaterial,Is.Not.Null);Assert.That(settings.LightningRibbonMaterial.shader.name,Is.EqualTo("VeBinh/BlizzardUnlit"));}
  }
 }
}
