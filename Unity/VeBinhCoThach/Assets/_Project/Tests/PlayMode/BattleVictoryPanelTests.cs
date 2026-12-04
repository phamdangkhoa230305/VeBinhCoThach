using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.AR;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class BattleVictoryPanelTests
    {
        private BattleSession _battle;
        private BattleVictoryPanel _panel;
        private Store _store;
        private sealed class Store:ICampaignStore
        {
            public CampaignProgress Data=new(){highestUnlockedLevel=4};
            public bool FailSave;
            public int Saves;
            public CampaignProgress Load()=>Data;
            public void Save(CampaignProgress progress){if(FailSave)throw new IOException();Data=progress;Saves++;}
        }
        private IEnumerator Load(int level)
        {
            yield return SceneManager.LoadSceneAsync(CampaignRules.SceneName(level));yield return null;yield return null;
            _battle=Object.FindFirstObjectByType<BattleSession>();_store=new Store();_battle.UseProgressStore(_store);
            _battle.Waves.enabled=false;_panel=Object.FindFirstObjectByType<BattleVictoryPanel>();
        }
        private void Win()
        {for(int wave=0;wave<_battle.Settings.Waves.Length;wave++){_battle.StartNextWave();_battle.CompleteWave(0);}}
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center)),button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0));
            var target=ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Assert.That(target,Is.EqualTo(button.gameObject));ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Cleanup()
        {Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}

        [UnityTest]public IEnumerator FourMapsDisplayTheirRealRewardsInsideCenteredRoundFrames()
        {
            for(int level=1;level<=4;level++)
            {
                yield return Load(level);Assert.That(_panel.IsOpen,Is.False);Win();yield return null;
                Assert.That(_panel.IsOpen,Is.True);Assert.That(_store.Saves,Is.EqualTo(1));
                Assert.That(_panel.StageLabel.text,Is.EqualTo("Ải "+level+" · "+_battle.Settings.Level.DisplayName));
                Assert.That(_panel.RelicName.text,Is.EqualTo(RelicArInfo.Name(level-1)));
                Assert.That(_panel.RelicPortrait.sprite,Is.EqualTo(_battle.Settings.SelectedAnimations.Clip("relic_"+RelicArInfo.Id(level-1)).Frames[0]));
                Assert.That(_panel.RelicPortrait.GetComponentInParent<Mask>(),Is.Not.Null);
                var round=_panel.RelicPortrait.GetComponentInParent<BattleHudShape>();
                Assert.That(round.Radius,Is.EqualTo(round.rectTransform.rect.width*.5f));
                Assert.That(_panel.RelicName.alignment,Is.EqualTo(TextAnchor.MiddleCenter));
                Assert.That(_panel.NextButton.gameObject.activeSelf,Is.EqualTo(level<4));
                Assert.That(_panel.SaveRetryButton.gameObject.activeSelf,Is.False);
                Assert.That(_panel.Card.GetComponentsInChildren<Button>().Length,Is.EqualTo(level<4?3:2));
                if(level<4)
                {
                    Assert.That(_panel.HeroName.text,Is.EqualTo(DefenderRoster.Name((DefenderKind)level)));
                    Assert.That(_panel.HeroPortrait.sprite,Is.Not.Null);Assert.That(_panel.HeroName.alignment,Is.EqualTo(TextAnchor.MiddleCenter));
                }
                else Assert.That(_panel.HeroPortrait,Is.Null);
                foreach(var label in _panel.Card.GetComponentsInChildren<Text>())
                {
                    Assert.That(label.text.Contains("Mở khóa tướng")||label.text.Contains("Nhận cổ vật")||label.text.Contains("Mở ải"),Is.False);
                    Assert.That(label.preferredWidth,Is.LessThanOrEqualTo(label.rectTransform.rect.width+1),label.text);
                    Assert.That(label.preferredHeight,Is.LessThanOrEqualTo(label.rectTransform.rect.height+1),label.text);
                    label.font.RequestCharactersInTexture(label.text,label.fontSize,label.fontStyle);
                    foreach(char character in label.text)if(!char.IsWhiteSpace(character))Assert.That(label.font.HasCharacter(character),Is.True,"Missing glyph: "+character);
                }
            }
        }

        [UnityTest]public IEnumerator NextStageTouchOpensTheNextHeroSelection()
        {
            yield return Load(1);Win();yield return null;Click(_panel.NextButton);yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("HeroSelect"));
        }
        [UnityTest]public IEnumerator RetryTouchRestartsTheSameStage()
        {
            yield return Load(2);Win();yield return null;Click(_panel.RetryButton);yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("IceBattle"));
            Assert.That(Object.FindFirstObjectByType<BattleVictoryPanel>().IsOpen,Is.False);
        }
        [UnityTest]public IEnumerator ExitTouchReturnsToTheCampaignMap()
        {
            yield return Load(3);Win();yield return null;Click(_panel.ExitButton);yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("LevelSelect"));
        }
        [UnityTest]public IEnumerator SaveFailureCanBeRetriedOnFirstAndFinalStages()
        {
            foreach(int level in new[]{1,4})
            {
                yield return Load(level);_store.FailSave=true;
                LogAssert.Expect(LogType.Warning,"Campaign save failed: IOException");Win();yield return null;
                Assert.That(_battle.ProgressSaved,Is.False);Assert.That(_panel.SaveRetryButton.gameObject.activeInHierarchy,Is.True);
                Assert.That(_panel.NextButton.gameObject.activeInHierarchy,Is.False);
                _store.FailSave=false;Click(_panel.SaveRetryButton);yield return null;
                Assert.That(_battle.ProgressSaved,Is.True);Assert.That(_store.Saves,Is.EqualTo(1));
                Assert.That(_panel.SaveRetryButton.gameObject.activeSelf,Is.False);
                Assert.That(_panel.NextButton.gameObject.activeSelf,Is.EqualTo(level<4));
            }
        }
        [UnityTest]public IEnumerator VictoryFrameFitsLandscapeSafeAreas()
        {
            yield return Load(1);Win();yield return null;
            var safe=(RectTransform)_panel.Card.parent;safe.GetComponent<BattleSafeArea>().enabled=false;
            safe.anchorMin=safe.anchorMax=safe.pivot=new Vector2(.5f,.5f);safe.anchoredPosition=Vector2.zero;
            foreach(var size in new[]{new Vector2(1600,900),new Vector2(2100,900),new Vector2(960,540),new Vector2(520,320)})
            {
                safe.sizeDelta=size;yield return null;Canvas.ForceUpdateCanvases();
                foreach(var rect in _panel.Card.GetComponentsInChildren<RectTransform>())
                {
                    var corners=new Vector3[4];rect.GetWorldCorners(corners);
                    foreach(var corner in corners)
                    {
                        var local=safe.InverseTransformPoint(corner);
                        Assert.That(local.x,Is.InRange(safe.rect.xMin-1,safe.rect.xMax+1),rect.name);
                        Assert.That(local.y,Is.InRange(safe.rect.yMin-1,safe.rect.yMax+1),rect.name);
                    }
                }
            }
        }
    }
}
