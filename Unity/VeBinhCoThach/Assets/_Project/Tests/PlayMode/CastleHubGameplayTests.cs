using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class CastleHubGameplayTests
    {
        private sealed class Store : ICampaignStore
        {
            public readonly CampaignProgress Data = new() { highestUnlockedLevel = 2, forestCompleted = true, forestRelic = true };
            public int Saves;
            public CampaignProgress Load() => Data;
            public void Save(CampaignProgress progress) => Saves++;
        }

        [UnitySetUp] public IEnumerator Setup()
        {
            CampaignLoadout.Reset();
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        [UnityTearDown] public IEnumerator Cleanup()
        {
            if (GameAudio.Current != null && GameAudio.Current.SettingsOpen)
                UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();
            CampaignLoadout.Reset();
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        private static void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        private static string Text(string name) => GameObject.Find(name).GetComponent<Text>().text;
        private static void Capture(string name)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Type.GetType("VeBinhCoThach.Editor.ApprovedDesignIntegration, VeBinhCoThach.Editor")
                .GetMethod("CaptureCastle").Invoke(null, new object[] { name });
        }

        [UnityTest] public IEnumerator CastleCollectionsReturnThroughHallAndNeverChangeProgress()
        {
            Assert.That(GameObject.Find("Nhân vật"), Is.Null);
            Assert.That(GameObject.Find("Cổ vật"), Is.Null);
            Capture("unity-main-menu");
            Click("BẮT ĐẦU");
            yield return null; yield return null;
            var store = new Store();
            string before = JsonUtility.ToJson(store.Data);
            var map = UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>();
            map.UseProgressStore(store);
            map.SelectLevel(4);
            Assert.That(map.CanEnter, Is.False);
            map.EnterLevel();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("LevelSelect"));
            map.SelectLevel(1);
            Capture("unity-campaign-map");
            Click("Open central castle");
            yield return null; yield return null;
            var hub = UnityEngine.Object.FindAnyObjectByType<CastleHubScreen>();
            hub.UseProgressStore(store);
            Assert.That(hub.Room, Is.EqualTo(CastleRoom.Hall));
            Assert.That(hub.Assets.HomeHeroes, Is.Not.Null);
            Capture("unity-castle-hall");
            Click("Open castle heroes");
            yield return null;
            Assert.That(hub.Room, Is.EqualTo(CastleRoom.Heroes));
            Assert.That(GameObject.Find("Open castle relics"), Is.Null);
            Assert.That(Text("Collection count"), Is.EqualTo("2/4 nhân vật đã mở"));
            Click("Inspect castle item 3");
            Assert.That(Text("Profile unlock"), Does.StartWith("Mở khóa khi vượt"));
            hub.SelectItem(0);
            Capture("unity-castle-heroes");
            Click("Back from castle");
            Assert.That(hub.Room, Is.EqualTo(CastleRoom.Hall));
            Click("Open castle relics");
            yield return null;
            Assert.That(hub.Room, Is.EqualTo(CastleRoom.Relics));
            Assert.That(Text("Profile unlock"), Is.EqualTo("Đã thu thập"));
            Capture("unity-castle-relics");
            hub.SelectItem(3);
            Assert.That(Text("Profile unlock"), Is.EqualTo("Chưa thu thập"));
            Assert.That(hub.SelectItem(-1), Is.False);
            Click("Back from castle");
            Click("Back from castle");
            yield return null; yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("LevelSelect"));
            Assert.That(UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>().SelectedLevel, Is.EqualTo(1));
            Assert.That(store.Saves, Is.Zero);
            Assert.That(JsonUtility.ToJson(store.Data), Is.EqualTo(before));
        }

        [UnityTest] public IEnumerator MissionSelectionStillOpensEmptyRosterAndPreservesSelectedRegionOnReturn()
        {
            yield return SceneManager.LoadSceneAsync("LevelSelect"); yield return null;
            var map = UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>();
            map.UseProgressStore(new Store());
            map.SelectLevel(2);
            Assert.That(map.CanEnter, Is.True);
            Click("Choose campaign mission");
            yield return null; yield return null;
            var roster = UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();
            Assert.That(roster, Is.Not.Null);
            Assert.That(roster.Model.Mask, Is.Zero);
            Assert.That(roster.EnterBattle(), Is.False);
            Click("Back to campaign");
            yield return null; yield return null;
            Assert.That(UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>().SelectedLevel, Is.EqualTo(2));
        }

        [UnityTest] public IEnumerator SettingsOverlayReturnsToSameCastleCollection()
        {
            yield return SceneManager.LoadSceneAsync("CastleHub"); yield return null; yield return null;
            var hub = UnityEngine.Object.FindAnyObjectByType<CastleHubScreen>();
            hub.OpenCollection(CastleRoom.Heroes);
            hub.SelectItem(2);
            var audio = GameAudio.Current;
            Click("Open audio settings"); yield return null;
            Assert.That(audio.SettingsOpen, Is.True);
            UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();
            Assert.That(hub.Room, Is.EqualTo(CastleRoom.Heroes));
            Assert.That(hub.SelectedIndex, Is.EqualTo(2));
            Assert.That(GameAudio.Current, Is.SameAs(audio));
        }
    }
}
