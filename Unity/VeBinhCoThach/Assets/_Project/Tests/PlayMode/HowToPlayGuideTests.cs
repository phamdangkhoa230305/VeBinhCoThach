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
    public sealed class HowToPlayGuideTests
    {
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
            GameObject.Find("Cách chơi").GetComponent<Button>().onClick.Invoke();yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup(){yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();
            Assert.That(button.interactable,Is.True,name);
            var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,
                position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0),name);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),name+" is covered");
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTest] public IEnumerator FiveTopicsUseVietnameseFontsWithoutClippedCopy()
        {
            var guide=Object.FindAnyObjectByType<HowToPlayGuide>();Assert.That(guide.SectionCount,Is.EqualTo(5));
            for(int i=0;i<5;i++)
            {
                Click("Guide topic "+i);yield return null;Canvas.ForceUpdateCanvases();Assert.That(guide.CurrentSection,Is.EqualTo(i));
                Assert.That(GameObject.Find("Guide note number").GetComponent<Text>().text,Is.EqualTo((i+1).ToString("00")));
                foreach(var text in guide.GetComponentsInChildren<Text>())
                {
                    Assert.That(text.font,Is.Not.Null,text.name);
                    foreach(char ch in text.text)if(!char.IsControl(ch))Assert.That(text.font.HasCharacter(ch),Is.True,text.name+" missing "+ch);
                    Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+2),text.name+" clips: "+text.text);
                }
            }
            Assert.That(guide.ShowSection(-1)||guide.ShowSection(5),Is.False);
            var card=(RectTransform)GameObject.Find("Guide card").transform;
            var title=(RectTransform)GameObject.Find("Guide title").transform;
            var gamepad=(RectTransform)GameObject.Find("Guide gamepad").transform;
            Assert.That((gamepad.anchoredPosition.x+title.anchoredPosition.x+title.rect.width)/2,Is.EqualTo(card.rect.width/2).Within(2));
        }
        [UnityTest] public IEnumerator PracticePlacementUpgradeSaleAndResetNeverChangeCampaign()
        {
            var guide=Object.FindAnyObjectByType<HowToPlayGuide>();var store=new LocalCampaignStore();
            string before=JsonUtility.ToJson(store.Load());int loadout=CampaignLoadout.ConfirmedLevel;
            Assert.That(guide.Gold,Is.EqualTo(240));Click("Guide pad 2");Assert.That(guide.UnitCount,Is.Zero);
            Click("Guide choose hero 0");Click("Guide pad 2");yield return null;
            Assert.That(guide.Gold,Is.EqualTo(150));Assert.That(guide.TierAt(2),Is.EqualTo(1));Assert.That(guide.SelectedPad,Is.EqualTo(2));
            Click("Guide upgrade unit");yield return null;Assert.That(guide.Gold,Is.EqualTo(40));Assert.That(guide.TierAt(2),Is.EqualTo(2));
            Assert.That(GameObject.Find("Guide upgrade unit").GetComponent<Button>().interactable,Is.False);
            Click("Guide sell unit");Assert.That(guide.UnitCount,Is.Zero);Assert.That(guide.Gold,Is.EqualTo(180));
            Click("Restart guide practice");Assert.That(guide.Gold,Is.EqualTo(240));Assert.That(guide.CurrentSection,Is.Zero);
            Assert.That(JsonUtility.ToJson(store.Load()),Is.EqualTo(before));Assert.That(CampaignLoadout.ConfirmedLevel,Is.EqualTo(loadout));
            Assert.That(Object.FindAnyObjectByType<BattleSession>(),Is.Null);
        }
        [UnityTest] public IEnumerator DrawingRetainsInkWithoutRecognitionOrCastingAndBlocksMapClicks()
        {
            var guide=Object.FindAnyObjectByType<HowToPlayGuide>();Click("Guide activate spell");yield return null;
            Assert.That(guide.SpellVisible,Is.True);Assert.That(guide.GetComponentsInChildren<GuideGestureGraphic>().Length,Is.EqualTo(3));
            Assert.That(Object.FindAnyObjectByType<GestureSpellPanel>(),Is.Null);
            Assert.That(GameObject.Find("Guide note hint"),Is.Null,"Removed practice disclaimer must stay hidden");
            Assert.That(GameObject.Find("Clear guide drawing").GetComponent<Button>().targetGraphic,Is.TypeOf<Image>());
            foreach(var text in guide.GetComponentsInChildren<Text>())
                Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+2),text.name+" clips");

            var drawing=guide.Drawing;var rect=(RectTransform)drawing.transform;
            var pointer=new PointerEventData(EventSystem.current){pointerId=7,button=PointerEventData.InputButton.Left,
                position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits[0].gameObject,Is.EqualTo(drawing.gameObject));
            drawing.OnPointerDown(pointer);pointer.position+=Vector2.right*35;drawing.OnDrag(pointer);drawing.OnPointerUp(pointer);yield return null;
            Assert.That(drawing.PointCount,Is.GreaterThan(1));Assert.That(guide.SpellVisible,Is.True);
            Assert.That(GameObject.Find("Guide drawing feedback").GetComponent<Text>().text,Is.EqualTo("Đã ghi nét vẽ."));
            Click("Clear guide drawing");Assert.That(drawing.PointCount,Is.Zero);
            Assert.That(guide.HandleBack(),Is.True);Assert.That(guide.SpellVisible,Is.False);
            Assert.That(Object.FindAnyObjectByType<MainMenuPanels>().GuideVisible,Is.True);
            Click("Guide activate spell");Click("Close guide drawing");Assert.That(guide.SpellVisible,Is.False);
        }
        [UnityTest] public IEnumerator EveryHeroHasArtworkAndUsesIndependentPracticeState()
        {
            var guide=Object.FindAnyObjectByType<HowToPlayGuide>();int[] costs={90,150,140,160};
            for(int hero=0;hero<4;hero++)
            {
                Click("Restart guide practice");Click("Guide choose hero "+hero);Click("Guide pad 0");yield return null;
                Assert.That(guide.Gold,Is.EqualTo(240-costs[hero]));Assert.That(guide.UnitCount,Is.EqualTo(1));
                var art=GameObject.Find("Guide pad 0").transform.Find("Guide placed hero").GetComponent<Image>();
                Assert.That(art.sprite,Is.Not.Null);Assert.That(art.enabled,Is.True);Assert.That(art.raycastTarget,Is.True);
                var portrait=GameObject.Find("Guide choose hero "+hero).transform.Find("Guide hero portrait").GetComponent<Image>();
                Assert.That(portrait.sprite,Is.Not.Null);Assert.That(portrait.sprite.texture.width,Is.GreaterThan(20));
            }
        }
        [UnityTest] public IEnumerator CloseReturnsFocusAndReopeningStartsFresh()
        {
            var guide=Object.FindAnyObjectByType<HowToPlayGuide>();Click("Guide choose hero 0");Click("Guide pad 0");
            Click("Close detailed guide");Assert.That(Object.FindAnyObjectByType<MainMenuPanels>().GuideVisible,Is.False);
            Assert.That(EventSystem.current.currentSelectedGameObject.name,Is.EqualTo("Cách chơi"));
            GameObject.Find("Cách chơi").GetComponent<Button>().onClick.Invoke();yield return null;
            Assert.That(guide.Gold,Is.EqualTo(240));Assert.That(guide.UnitCount,Is.Zero);Assert.That(guide.CurrentSection,Is.Zero);
            Assert.That(Object.FindObjectsByType<HowToPlayGuide>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length,Is.EqualTo(1));
            Assert.That(EventSystem.current.currentSelectedGameObject,Is.EqualTo(guide.CloseButton.gameObject));
        }
    }
}
