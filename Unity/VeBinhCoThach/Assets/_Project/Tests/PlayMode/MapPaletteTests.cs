using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Core;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class MapPaletteTests
    {
        [UnityTearDown] public IEnumerator Cleanup()
        {
            CampaignLoadout.Reset(); Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu"); yield return null;
        }

        [UnityTest] public IEnumerator AllFourMapsRenderWithLessChromaWithoutDarkeningOrTintingCharacters()
        {
            string[] scenes = { "ForestBattle", "IceBattle", "SwampBattle", "FortressBattle" };
            var editor = Type.GetType("VeBinhCoThach.Editor.MapPaletteSetup, VeBinhCoThach.Editor");
            foreach (string scene in scenes)
            {
                yield return SceneManager.LoadSceneAsync(scene); yield return null;
                var layout = UnityEngine.Object.FindAnyObjectByType<MapAuthoring>();
                var level = layout.Level;
                var map = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude).Single(renderer => renderer.sprite == level.Background);
                Assert.That(map.sharedMaterial, Is.SameAs(level.MapSpriteMaterial));
                Assert.That(level.MapUiMaterial, Is.Not.Null);
                Assert.That(map.sharedMaterial.shader.isSupported, Is.True);
                foreach (var renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude).Where(renderer => renderer != map))
                    Assert.That(renderer.sharedMaterial, Is.Not.SameAs(level.MapSpriteMaterial));
                var measured = (double[])editor.GetMethod("Measure").Invoke(null, new object[] { map });
                Assert.That(measured[2], Is.LessThan(measured[0] * .85), scene + " colour should be less intense");
                Assert.That(measured[3], Is.GreaterThanOrEqualTo(measured[1] * .95), scene + " should remain readable");
                editor.GetMethod("Capture").Invoke(null, new object[] { "unity-" + level.Id });
            }
        }
    }
}
