using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Tests
{
    public sealed class FoundationTests
    {
        private ProjectCatalog Catalog=>AssetDatabase.LoadAssetAtPath<ProjectCatalog>("Assets/_Project/ScriptableObjects/ProjectCatalog.asset");
        [Test] public void CurrentSelectionUsesOnlyCurrentAnimationLibrary()
        {
            Assert.That(Catalog,Is.Not.Null);Assert.That(Catalog.Units.Length,Is.EqualTo(10));
            Assert.That(Catalog.Clips.Length,Is.EqualTo(65));Assert.That(Catalog.Clips.Sum(c=>c.Frames.Length),Is.EqualTo(2940));
            foreach(var c in Catalog.Clips){Assert.That(c.Frames.All(s=>s!=null),Is.True,c.Id);Assert.That(c.Durations.Length,Is.EqualTo(c.Frames.Length));Assert.That(c.Durations.All(t=>t>0),Is.True);}
        }
        [Test] public void FourMapsKeepApprovedGateAndPadCounts()
        {
            CollectionAssert.AreEqual(new[]{1,2,3,3},Catalog.Levels.Select(l=>l.GateCount).ToArray());
            CollectionAssert.AreEqual(new[]{8,10,12,14},Catalog.Levels.Select(l=>l.Pads.Length).ToArray());
            foreach(var level in Catalog.Levels)
            {Assert.That(level.Background,Is.Not.Null);foreach(var route in level.Routes){Assert.That(route.points.Length,Is.GreaterThan(1));Assert.That(route.points.All(p=>p.x>=0&&p.x<=1&&p.y>=0&&p.y<=1),Is.True);}}
        }
        [Test] public void LatestLightningAndFrostSourcesAreSelected()
        {
            var lightning=Catalog.Clips.Single(c=>c.Id=="lightning_attack");var frost=Catalog.Clips.Single(c=>c.Id=="frost_skill");
            StringAssert.Contains("SelectedAnimations/lightning_attack",AssetDatabase.GetAssetPath(lightning.Frames[0].texture));
            StringAssert.Contains("SelectedAnimations/frost_skill",AssetDatabase.GetAssetPath(frost.Frames[0].texture));
        }
        [Test] public void NormalizedMapCoordinatesConvertToExpectedWorldCorners()
        {Assert.That(LevelDefinition.MapToWorld(Vector2.zero),Is.EqualTo(new Vector3(-16,8,0)));Assert.That(LevelDefinition.MapToWorld(Vector2.one),Is.EqualTo(new Vector3(16,-8,0)));}
        [Test] public void AirborneWolfPosesRiseAboveVirtualGroundInsteadOfSinking()
        {
            var clip=Catalog.Clips.Single(c=>c.Id=="wolf_move");
            Assert.That(clip.Duration,Is.EqualTo(16f/12).Within(.001f));
            foreach(var sprite in clip.Frames)Assert.That(sprite.pivot,Is.EqualTo(new Vector2(160,40)));
        }
    }
}
