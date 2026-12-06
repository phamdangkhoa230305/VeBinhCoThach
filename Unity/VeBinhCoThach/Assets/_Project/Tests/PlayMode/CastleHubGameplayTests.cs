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
            public CampaignProgress Data = new() { highestUnlockedLevel = 2, forestCompleted = true, forestRelic = true };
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
        private static void NotifyCloudRestore()
        {
            var field=typeof(VeBinhCoThach.Integration.CloudCampaignSync).GetField("ProgressRestored",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
            ((Action)field.GetValue(null))?.Invoke();
        }

        [UnityTest] public IEnumerator CloudRestoreRefreshesOpenCollectionsAndPreservesSquadOrder()
        {
            var store=new Store();
            yield return SceneManager.LoadSceneAsync("CastleHub");yield return null;
            var hub=UnityEngine.Object.FindAnyObjectByType<CastleHubScreen>();hub.UseProgressStore(store);
            hub.OpenCollection(CastleRoom.Relics);hub.SelectItem(1);
            Assert.That(Text("Profile unlock"),Is.EqualTo("Chưa thu thập"));
            store.Data=new CampaignProgress{highestUnlockedLevel=3,forestCompleted=true,iceCompleted=true,forestRelic=true,iceRelic=true};
            NotifyCloudRestore();
            Assert.That(hub.SelectedIndex,Is.EqualTo(1));
            Assert.That(Text("Profile unlock"),Is.EqualTo("Đã thu thập"));
            Assert.That(GameObject.Find("Open relic AR").GetComponent<Button>().interactable,Is.True);

            yield return SceneManager.LoadSceneAsync("HeroSelect");yield return null;
            var roster=UnityEngine.Object.FindAnyObjectByType<HeroSelectionScreen>();roster.UseProgressStore(store);
            roster.ToggleHero(1);roster.ToggleHero(0);roster.FocusEnemy(1);
            var model=roster.Model;
            Assert.That(model.Unlocked(3),Is.False);
            store.Data=new CampaignProgress{highestUnlockedLevel=4};NotifyCloudRestore();
            Assert.That(roster.Model,Is.SameAs(model));
            Assert.That(model.SelectionOrder,Is.EqualTo(new[]{1,0}));
            Assert.That(model.Unlocked(3),Is.True);
            Assert.That(GameObject.Find("Hero lightning"),Is.Not.Null);
            Assert.That(roster.FocusedEnemy,Is.EqualTo(1));
            Assert.That(store.Saves,Is.Zero,"Refreshing a view must not write progress.");
        }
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
            Assert.That(GameObject.Find("Hall bottom roster"), Is.Not.Null);
            Assert.That(GameObject.Find("Collection count"), Is.Null);
            Click("Hall choose hero 3");
            Assert.That(Text("Hall hero name"), Is.EqualTo("Lôi Vũ"));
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
            Click("Select campaign region 1");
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

        [UnityTest] public IEnumerator CampaignBackReturnsHomeWithoutChangingProgress()
        {
            yield return SceneManager.LoadSceneAsync("LevelSelect"); yield return null;
            var store = new Store();
            var map = UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>();
            map.UseProgressStore(store);
            map.SelectLevel(2);
            string before = JsonUtility.ToJson(store.Data);
            var back = GameObject.Find("Back to campaign home").GetComponent<Button>();
            var settings = GameObject.Find("Open audio settings").GetComponent<Button>();
            var backPlate = (BattleHudShape)back.targetGraphic;
            var settingsPlate = (BattleHudShape)settings.targetGraphic;
            Assert.That(back.GetComponent<RectTransform>().rect.size, Is.EqualTo(settings.GetComponent<RectTransform>().rect.size));
            Assert.That(backPlate.color, Is.EqualTo(settingsPlate.color));
            Assert.That(backPlate.Border, Is.EqualTo(settingsPlate.Border));
            Assert.That(backPlate.Radius, Is.EqualTo(settingsPlate.Radius));
            Assert.That(back.transform.Find("Campaign back arrow").GetComponent<UnityEngine.UI.Text>().text, Is.EqualTo("←"));
            foreach (var border in map.GetComponentsInChildren<CampaignPanelBorder>())
            {
                Assert.That(border.raycastTarget, Is.False);
                Assert.That(border.color.a, Is.EqualTo(1));
            }
            Click("Back to campaign home");
            yield return null; yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("MainMenu"));
            Assert.That(CampaignMapScreen.LastSelectedLevel, Is.EqualTo(2));
            Assert.That(store.Saves, Is.Zero);
            Assert.That(JsonUtility.ToJson(store.Data), Is.EqualTo(before));
            Click("BẮT ĐẦU");
            yield return null; yield return null;
            Assert.That(UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>().SelectedLevel, Is.EqualTo(2));
        }

        [UnityTest] public IEnumerator CampaignLabelsFitAndLockedRegionsCannotBypassProgression()
        {
            yield return SceneManager.LoadSceneAsync("LevelSelect");
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            var map = UnityEngine.Object.FindAnyObjectByType<CampaignMapScreen>();
            var store = new Store();
            map.UseProgressStore(store);
            foreach (string obsolete in new[] { "Brand", "Campaign subtitle", "Campaign title", "Campaign progress", "Campaign mission panel", "Choose campaign mission" })
                Assert.That(GameObject.Find(obsolete), Is.Null, obsolete);
            var caption = GameObject.Find("Castle caption").GetComponent<UnityEngine.UI.Text>();
            Assert.That(caption.text, Is.EqualTo("Thành Cổ Thạch"));
            Assert.That(GameObject.Find("Castle caption frame").GetComponent<Image>().sprite, Is.SameAs(map.Assets.RegionNormal));
            Assert.That(GameObject.Find("Castle caption frame").GetComponent<Image>().color.a, Is.EqualTo(.76f).Within(.001f));
            for (int i = 0; i < 4; i++)
            {
                var row = GameObject.Find("Select campaign region " + i).transform.Find("Centered region heading").GetComponent<RectTransform>();
                var number = row.Find("Region number").GetComponent<UnityEngine.UI.Text>();
                var name = row.Find("Region name").GetComponent<UnityEngine.UI.Text>();
                Assert.That(number.text, Is.EqualTo((i + 1).ToString("00")));
                foreach (var label in new[] { number, name, caption })
                {
                    Assert.That(label.preferredHeight, Is.LessThanOrEqualTo(label.rectTransform.rect.height), label.text);
                    Assert.That(label.font, Is.SameAs(map.Assets.CampaignHeadingFont));
                    foreach (char glyph in label.text) Assert.That(label.font.HasCharacter(glyph), Is.True, label.text);
                }
                float left = number.rectTransform.anchoredPosition.x;
                float right = name.rectTransform.anchoredPosition.x + name.rectTransform.rect.width;
                Assert.That((left + right) / 2, Is.EqualTo(row.rect.width / 2).Within(.5f), name.text);
            }
            Click("Select campaign region 3");
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("LevelSelect"));
            Assert.That(map.CanEnter, Is.False);
            Assert.That(store.Saves, Is.Zero);
            Click("Open audio settings");
            yield return null;
            Assert.That(GameAudio.Current.SettingsOpen, Is.True);
            UnityEngine.Object.FindAnyObjectByType<AudioSettingsPanel>().Close();
            Assert.That(map.SelectedLevel, Is.EqualTo(4));
        }
    }
}
