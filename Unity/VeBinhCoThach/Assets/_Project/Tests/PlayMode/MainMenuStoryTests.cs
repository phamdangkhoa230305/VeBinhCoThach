using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class MainMenuStoryTests
    {
        [UnitySetUp] public IEnumerator Setup()
        {
            CampaignLoadout.Reset(); Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu"); yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu"); yield return null;
        }
        private static void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        [UnityTest] public IEnumerator GuideControllerIconIsVisibleAndDoesNotDuplicateAfterRefresh()
        {
            var panels=UnityEngine.Object.FindAnyObjectByType<MainMenuPanels>();
            var guide=GameObject.Find("Cách chơi").GetComponent<Button>();
            var story=GameObject.Find("Cốt truyện").GetComponent<Button>();
            panels.ApplyMenuPresentation();panels.ApplyMenuPresentation();
            var icons=guide.GetComponentsInChildren<BattleHudShape>();
            int controllers=0;foreach(var icon in icons)if(icon.Kind==BattleHudShape.Shape.Gamepad)controllers++;
            Assert.That(controllers,Is.EqualTo(1));
            Assert.That(icons.Length,Is.EqualTo(2),"One cover plate and one controller; no stacked duplicate emblems.");
            foreach(var icon in story.GetComponentsInChildren<BattleHudShape>())Assert.That(icon.Kind,Is.Not.EqualTo(BattleHudShape.Shape.Gamepad));
            ClickPointer("Cách chơi");yield return null;
            Assert.That(panels.GuideVisible,Is.True);
            Assert.That(GameObject.Find("Close detailed guide"),Is.Not.Null);
        }
        private static void ClickPointer(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits.Count,Is.GreaterThan(0),name);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),name);
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        private static void Capture(string name)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Type.GetType("VeBinhCoThach.Editor.ApprovedDesignIntegration, VeBinhCoThach.Editor")
                .GetMethod("CaptureMenuStory").Invoke(null, new object[] { name });
        }

        [UnityTest] public IEnumerator GuideCoversTheHomeButtonsAndCloseReturnsToTheMenu()
        {
            var panels = UnityEngine.Object.FindAnyObjectByType<MainMenuPanels>();
            var home = new[] { "BẮT ĐẦU", "Cốt truyện", "Cách chơi", "Cài đặt", "Thoát" };
            Canvas.ForceUpdateCanvases();
            var buttonPositions = new Dictionary<string, Vector2>();
            foreach (string name in home)
            {
                var rect = (RectTransform)GameObject.Find(name).transform;
                buttonPositions.Add(name, RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)));
            }

            Click("Cách chơi");
            yield return null;
            Assert.That(panels.GuideVisible, Is.True);
            var overlay = GameObject.Find("Guide overlay").transform;
            var close = overlay.GetComponentInChildren<Button>();
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.SameAs(close.gameObject));
            Canvas.ForceUpdateCanvases();
            foreach (var position in buttonPositions.Values)
            {
                var pointer = new PointerEventData(EventSystem.current) { position = position };
                var hits = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointer, hits);
                Assert.That(hits.Count, Is.GreaterThan(0));
                var hit = hits[0].gameObject.transform;
                Assert.That(hit == overlay || hit.IsChildOf(overlay), Is.True, hit.name);
            }
            panels.OpenStory();
            panels.OpenExit();
            Assert.That(panels.StoryVisible || panels.ExitVisible, Is.False);
            close.onClick.Invoke();
            Assert.That(panels.GuideVisible, Is.False);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Cách chơi"));
            Click("Cốt truyện");
            Assert.That(panels.StoryVisible, Is.True);
        }

        [UnityTest] public IEnumerator AllChaptersAreReadableAndDoNotUnlockOrSelectAnything()
        {
            var panels = UnityEngine.Object.FindAnyObjectByType<MainMenuPanels>();
            var progress = new LocalCampaignStore();
            string before = JsonUtility.ToJson(progress.Load());
            foreach (string name in new[] { "BẮT ĐẦU", "Cốt truyện", "Cách chơi", "Cài đặt", "Thoát" })
                Assert.That((GameObject.Find(name).GetComponent<Button>().targetGraphic as Image)?.sprite, Is.Not.Null, name);
            Capture("unity-main-menu");
            Click("Cốt truyện"); yield return null;
            Assert.That(panels.StoryVisible, Is.True);
            Assert.That(panels.ExitVisible, Is.False);
            for (int i = 0; i < 4; i++)
            {
                ClickPointer("Read story chapter " + i); yield return null;
                Assert.That(panels.CurrentChapter, Is.EqualTo(i));
                Canvas.ForceUpdateCanvases();
                Assert.That(GameObject.Find("Story chapter kicker").GetComponent<Text>().text, Does.StartWith("CHƯƠNG "+(i+1).ToString("00")+" ·"));
                Assert.That(GameObject.Find("Story chapter counter").GetComponent<Text>().text, Is.EqualTo("Chương "+(i+1).ToString("00")+" / 04"));
                Assert.That(GameObject.Find("Read story chapter "+i).transform.Find("Chapter number").GetComponent<Text>().text,Is.EqualTo((i+1).ToString("00")));
                foreach(var text in GameObject.Find("Story reader").GetComponentsInChildren<Text>())
                    Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+1),"Chapter "+(i+1)+": "+text.name);
                Assert.That(GameObject.Find("Story body").GetComponent<Text>().text, Does.Contain(i == 3 ? "Xà Vương" : i == 2 ? "Băng Lam" : i == 1 ? "Lửa" : "Cung thủ Gió"));
                Assert.That(GameObject.Find("Story map").GetComponent<Image>().sprite, Is.Not.Null);
                Capture("unity-story-chapter-" + (i + 1));
            }
            Assert.That(panels.SelectChapter(4), Is.False);
            Click("Next story chapter");
            Assert.That(panels.StoryVisible, Is.False);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Cốt truyện"));
            Click("Cốt truyện");
            Assert.That(panels.CurrentChapter, Is.Zero);
            Assert.That(GameObject.Find("Close story reader"),Is.Null);
            for(int i=0;i<4;i++)
            {
                Assert.That(GameObject.Find("Next story chapter").GetComponentInChildren<Text>().text,Is.EqualTo(i==3?"Thoát":"Chương tiếp"));
                ClickPointer("Next story chapter");yield return null;
            }
            Assert.That(panels.StoryVisible,Is.False);
            Assert.That(panels.QuitRequested,Is.False);
            Assert.That(CampaignLoadout.ConfirmedLevel, Is.Zero);
            Assert.That(JsonUtility.ToJson(progress.Load()), Is.EqualTo(before));
        }

        [UnityTest] public IEnumerator ExitRequiresConfirmationCancelRestoresFocusAndConfirmOnlyRequestsOnce()
        {
            var panels = UnityEngine.Object.FindAnyObjectByType<MainMenuPanels>();
            int quits = 0;
            panels.SetQuitHandler(() => quits++);
            panels.ConfirmExit();
            Assert.That(quits, Is.Zero);
            Click("Thoát"); yield return null;
            Assert.That(panels.ExitVisible, Is.True);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Cancel game exit"));
            Canvas.ForceUpdateCanvases();
            foreach(var text in GameObject.Find("Exit card").GetComponentsInChildren<Text>())
            {
                Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+1),text.name);
                text.font.RequestCharactersInTexture(text.text,text.fontSize,text.fontStyle);
                foreach(char character in text.text)if(char.IsLetterOrDigit(character))Assert.That(text.font.HasCharacter(character),Is.True,"Missing glyph: "+character);
            }
            Capture("unity-exit-confirmation");
            ClickPointer("Cancel game exit");
            Assert.That(panels.ExitVisible, Is.False);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Thoát"));
            Assert.That(quits, Is.Zero);
            Click("Thoát");
            ClickPointer("Confirm game exit");
            panels.ConfirmExit();
            Assert.That(quits, Is.EqualTo(1));
            Assert.That(panels.QuitRequested, Is.True);
        }

        [UnityTest] public IEnumerator OpenReaderAndExitDialogBlockClicksToTheMenuBehindThem()
        {
            var panels = UnityEngine.Object.FindAnyObjectByType<MainMenuPanels>();
            foreach (bool exit in new[] { false, true })
            {
                if (exit) panels.OpenExit(); else panels.OpenStory();
                yield return null;
                Canvas.ForceUpdateCanvases();
                var button = (RectTransform)GameObject.Find("BẮT ĐẦU").transform;
                var pointer = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, button.TransformPoint(button.rect.center)) };
                var results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointer, results);
                Assert.That(results.Count, Is.GreaterThan(0));
                var overlay = GameObject.Find(exit ? "Exit confirmation" : "Story reader").transform;
                Assert.That(results[0].gameObject.transform == overlay || results[0].gameObject.transform.IsChildOf(overlay), Is.True);
                if (exit) panels.CancelExit(); else panels.CloseStory();
            }
        }
    }
}
