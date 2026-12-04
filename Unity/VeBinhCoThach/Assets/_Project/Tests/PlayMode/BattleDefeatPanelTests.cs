using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class BattleDefeatPanelTests
    {
        private BattleSession _battle;
        private BattleDefeatPanel _panel;
        private Store _store;
        private sealed class Store : ICampaignStore
        {
            private readonly CampaignProgress _progress=new(){highestUnlockedLevel=4};
            public int Saves;
            public CampaignProgress Load()=>_progress;
            public void Save(CampaignProgress progress){Saves++;}
        }

        private IEnumerator Load(string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
            _battle=Object.FindFirstObjectByType<BattleSession>();_store=new Store();_battle.UseProgressStore(_store);
            _battle.Waves.enabled=false;_panel=Object.FindFirstObjectByType<BattleDefeatPanel>();
        }
        private void Lose()
        {
            _battle.StartNextWave();
            int attempts=_battle.Settings.CastleHealth;
            while(_battle.Phase!=BattlePhase.Defeat&&attempts-->0)
                _battle.EnemyEscaped(_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1));
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));
        }
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center)),button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0));
            var target=ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Assert.That(target,Is.EqualTo(button.gameObject),"The visible button must receive the touch.");
            ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}

        [UnityTest] public IEnumerator FourMapsShowTheirOwnStageAndWaveWithLegibleVietnameseAndTwoActions()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                yield return Load(scene);Assert.That(_panel.IsOpen,Is.False);Lose();yield return null;
                Assert.That(_panel.IsOpen,Is.True);
                Assert.That(_panel.StageLabel.text,Is.EqualTo("Ải "+_battle.Settings.CampaignLevel+" · "+_battle.Settings.Level.DisplayName));
                Assert.That(_panel.WaveLabel.text,Is.EqualTo("Đợt  1 / "+_battle.Settings.Waves.Length));
                Assert.That(_panel.Card.GetComponentsInChildren<Button>().Length,Is.EqualTo(2));
                Assert.That(_panel.RetryButton.GetComponentInChildren<Text>().text,Is.EqualTo("Chơi lại"));
                Assert.That(_panel.ExitButton.GetComponentInChildren<Text>().text,Is.EqualTo("Thoát"));
                Assert.That(_panel.RetryButton.transform.localPosition.x,Is.LessThan(_panel.ExitButton.transform.localPosition.x));
                Assert.That(_panel.transform.Find("Safe area/Battle outcome").gameObject.activeSelf,Is.False);
                foreach(var text in _panel.Card.GetComponentsInChildren<Text>())
                {
                    Assert.That(text.text.Contains("thất thủ"),Is.False);
                    Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+1),text.text);
                    Assert.That(text.preferredWidth,Is.LessThanOrEqualTo(text.rectTransform.rect.width+1),text.text);
                    text.font.RequestCharactersInTexture(text.text,text.fontSize,text.fontStyle);
                    foreach(char character in text.text)
                        if(!char.IsWhiteSpace(character))Assert.That(text.font.HasCharacter(character),Is.True,"Missing Vietnamese glyph: "+character);
                }
                Assert.That(_store.Saves,Is.Zero);
            }
        }

        [UnityTest] public IEnumerator RetryTouchRestartsTheSameMapWithFullHealth()
        {
            yield return Load("IceBattle");Lose();yield return null;Click(_panel.RetryButton);
            yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("IceBattle"));
            var restarted=Object.FindFirstObjectByType<BattleSession>();
            Assert.That(restarted.CastleHealth,Is.EqualTo(restarted.Settings.CastleHealth));
            Assert.That(Object.FindFirstObjectByType<BattleDefeatPanel>().IsOpen,Is.False);
            Assert.That(_store.Saves,Is.Zero);
        }

        [UnityTest] public IEnumerator DialogAndMedallionFitNarrowAndWideLandscapeSafeAreas()
        {
            yield return Load("ForestBattle");Lose();yield return null;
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

        [UnityTest] public IEnumerator ExitTouchReturnsToLevelSelection()
        {
            yield return Load("SwampBattle");Lose();yield return null;Click(_panel.ExitButton);
            yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("LevelSelect"));
            Assert.That(_store.Saves,Is.Zero);
        }

        [UnityTest] public IEnumerator WinningShowsVictoryAndPreservesCampaignContinue()
        {
            yield return Load("ForestBattle");
            for(int wave=0;wave<_battle.Settings.Waves.Length;wave++){_battle.StartNextWave();_battle.CompleteWave(0);}
            yield return null;
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Victory));
            Assert.That(_panel.IsOpen,Is.False);
            var result=Object.FindFirstObjectByType<BattleVictoryPanel>();
            Assert.That(result.IsOpen,Is.True);
            Assert.That(result.Card.GetComponentsInChildren<Button>().Any(button=>button.name=="Next campaign level"),Is.True);
            Assert.That(_battle.ProgressSaved,Is.True);Assert.That(_store.Saves,Is.EqualTo(1));
        }

        [UnityTest] public IEnumerator PlacedHeroRanksNeverCoverVictoryOrDefeatOnAnyMap()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                foreach(bool win in new[]{true,false})
                {
                    yield return Load(scene);_battle.Wallet.Credit(2000);
                    _battle.SelectPad(1);Assert.That(_battle.TryBuildSelected(),Is.True);
                    Assert.That(_battle.TryUpgradeSelected(),Is.True);yield return null;
                    var dock=Object.FindFirstObjectByType<BattleDeploymentDock>();
                    Assert.That(dock.RankStarsAt(1).gameObject.activeInHierarchy,Is.True);
                    if(win)
                    {
                        for(int wave=0;wave<_battle.Settings.Waves.Length;wave++){_battle.StartNextWave();_battle.CompleteWave(0);}
                        var result=Object.FindFirstObjectByType<BattleVictoryPanel>().Card.parent.parent;
                        Assert.That(result.gameObject.activeInHierarchy,Is.True);
                        Assert.That(result.GetSiblingIndex(),Is.EqualTo(result.parent.childCount-1),"The result overlay must render above every combat HUD sibling.");
                    }
                    else {Lose();Assert.That(_panel.IsOpen,Is.True);}
                    yield return null;
                    Assert.That(dock.RankStarsAt(1).gameObject.activeInHierarchy,Is.False,"Rank stars must be hidden once the battle ends.");
                    Assert.That(dock.RankStarsAt(1).transform.parent.parent.Find("Upgrade pulse").gameObject.activeInHierarchy,Is.False);
                }
            }
        }
    }
}
