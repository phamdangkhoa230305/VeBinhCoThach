using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class SceneSmokeTests
    {
        [UnityTest] public IEnumerator MenuSelectionAndForestSceneLoadWithoutMissingReferences()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
            Assert.That(Object.FindObjectsByType<SceneLink>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            foreach(var name in new[]{"BẮT ĐẦU","Cốt truyện","Cách chơi","Cài đặt","Thoát"})
            {
                var button=GameObject.Find(name).GetComponent<Button>();
                Assert.That((button.targetGraphic as Image)?.sprite,Is.Not.Null,name);
            }
            if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                System.Type.GetType("VeBinhCoThach.Editor.ApprovedDesignIntegration, VeBinhCoThach.Editor")
                    .GetMethod("CaptureCurrent").Invoke(null,new object[]{"unity-main-menu"});
            yield return SceneManager.LoadSceneAsync("LevelSelect");yield return null;
            Assert.That(Object.FindAnyObjectByType<CampaignMapScreen>(),Is.Not.Null);
            Assert.That(GameObject.Find("Open central castle").GetComponent<Button>().interactable,Is.True);
            yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;
            var map=Object.FindFirstObjectByType<MapAuthoring>();Assert.That(map,Is.Not.Null);
            Assert.That(map.Level.Id,Is.EqualTo("forest"));Assert.That(map.Level.Pads.Length,Is.EqualTo(8));Assert.That(Camera.main,Is.Not.Null);
        }
    }
}
