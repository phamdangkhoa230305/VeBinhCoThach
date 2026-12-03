using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class BattleUpgradePanelTests
    {
        private BattleSession _battle;
        private BattleDeploymentDock _dock;
        private sealed class Progress:ICampaignStore
        {
            public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};
            public void Save(CampaignProgress progress)=>Assert.Fail("UI tests must not write player progress.");
        }
        private IEnumerator Load(string scene="ForestBattle")
        {
            yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
            _battle=UnityEngine.Object.FindFirstObjectByType<BattleSession>();_battle.UseProgressStore(new Progress());_battle.Waves.enabled=false;
            _dock=UnityEngine.Object.FindFirstObjectByType<BattleDeploymentDock>();Canvas.ForceUpdateCanvases();_dock.RefreshLayout();
        }
        [UnitySetUp]public IEnumerator Setup(){CampaignLoadout.Reset();Time.timeScale=1;yield return Load();}
        [UnityTearDown]public IEnumerator Cleanup(){CampaignLoadout.Reset();Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
            ClickAt(RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center)),button.gameObject);
        }
        private static void ClickAt(Vector2 point,GameObject expected=null)
        {
            var pointer=new PointerEventData(EventSystem.current){position=point,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0));
            var target=ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            if(expected!=null)Assert.That(target,Is.EqualTo(expected),"Topmost touch target must receive the click.");
            ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        private void Pad(int index,float height=.2f)=>ClickAt(Camera.main.WorldToScreenPoint(LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[index])+Vector3.up*height));
        private void Deploy(DefenderKind kind,int pad){Click(_dock.HeroButton(kind));Pad(pad);Assert.That(_battle.TowerAt(pad),Is.Not.Null);}
        [UnityTest]public IEnumerator NewPlacementAutomaticallyInspectsAndOtherActionsKeepItUntilAnotherTowerIsTouched()
        {
            Assert.That(_dock.SelectionPanel.activeSelf,Is.False);
            Deploy(DefenderKind.Archer,1);var first=_battle.TowerAt(1);
            Assert.That(_battle.SelectedTower,Is.SameAs(first));Assert.That(_dock.SelectionPanel.activeSelf,Is.True);
            Click(_dock.HeroButton(DefenderKind.Fire));Assert.That(_battle.SelectedTower,Is.SameAs(first));Assert.That(_dock.SelectionPanel.activeSelf,Is.True);
            _battle.CancelPlacement();Assert.That(_battle.SelectedTower,Is.SameAs(first));
            Deploy(DefenderKind.Fire,2);var second=_battle.TowerAt(2);Assert.That(_battle.SelectedTower,Is.SameAs(second));
            Pad(0);Assert.That(_battle.SelectedTower,Is.SameAs(second),"An empty pad must not dismiss the inspected defender.");
            Pad(1,.6f);Assert.That(_battle.SelectedTower,Is.SameAs(first),"Touching a defender's body must inspect it.");
            _battle.TogglePause();yield return null;Assert.That(_dock.SelectionPanel.activeSelf,Is.True);_battle.TogglePause();
            Assert.That(_dock.SelectionPanel.GetComponentsInChildren<Button>(true).Length,Is.EqualTo(2),"Only upgrade and sell; no close button.");
        }
        [UnityTest]public IEnumerator CompactActionsUseOneCurrencyArtworkAndRanksFollowRealWalletTransactions()
        {
            Deploy(DefenderKind.Archer,1);yield return null;Assert.That(_dock.RankStarsAt(1).StarCount,Is.EqualTo(1));
            Click(_dock.UpgradeButton);Assert.That(_battle.SelectedTower.Tier,Is.EqualTo(1));Assert.That(_battle.Wallet.Gold,Is.EqualTo(40));
            Assert.That(_dock.RankStarsAt(1).StarCount,Is.EqualTo(2));Assert.That(_dock.UpgradeButton.interactable,Is.False);
            var labels=_dock.SelectionPanel.GetComponentsInChildren<Text>();
            Assert.That(labels.Any(t=>t.text.Contains("CẤP")||t.text.Contains("Sát thương")),Is.False);
            foreach(var button in new[]{_dock.UpgradeButton,_dock.SellButton})
            {
                var label=button.GetComponentsInChildren<Text>().First(t=>t.name!="Currency amount");var amount=button.transform.Find("Currency amount").GetComponent<Text>();
                Assert.That(label.rectTransform.anchoredPosition.y,Is.GreaterThan(amount.rectTransform.anchoredPosition.y));
                Assert.That(button.transform.Find("Currency").GetComponent<BattleHudShape>().Kind,Is.EqualTo(BattleHudShape.Shape.Diamond));
            }
            Assert.That(_dock.SelectionPanel.GetComponentsInChildren<BattleHudShape>().Where(s=>s.Kind==BattleHudShape.Shape.Stars).Single(s=>s.name=="Selected rank stars").StarCount,Is.EqualTo(2));
            Click(_dock.SellButton);Assert.That(_battle.TowerAt(1),Is.Null);Assert.That(_battle.Wallet.Gold,Is.EqualTo(180));Assert.That(_dock.SelectionPanel.activeSelf,Is.False);
            yield return null;
        }
        [UnityTest]public IEnumerator RanksAreIndependentForAllFourHeroesAndFreezeTheirUpgradePulseOnPause()
        {
            _battle.Wallet.Credit(3000);_battle.NotifyChanged();
            for(int i=0;i<4;i++)
            {
                Deploy((DefenderKind)i,i);yield return null;Assert.That(_dock.RankStarsAt(i).StarCount,Is.EqualTo(1));
                Click(_dock.UpgradeButton);Click(_dock.UpgradeButton);
                Assert.That(_dock.RankStarsAt(i).StarCount,Is.EqualTo(3));Assert.That(_dock.UpgradeButton.interactable,Is.False);
                Assert.That(_dock.UpgradeButton.GetComponentsInChildren<Text>().First(t=>t.name!="Currency amount").text,Is.EqualTo("Tối đa"));
            }
            yield return null;_battle.TogglePause();var pulse=_dock.RankStarsAt(3).transform.parent.parent.Find("Upgrade pulse");var before=pulse.localScale;
            yield return new WaitForSecondsRealtime(.1f);Assert.That(pulse.localScale,Is.EqualTo(before));_battle.TogglePause();
            Pad(1);Click(_dock.SellButton);Assert.That(_dock.RankStarsAt(1).transform.parent.parent.gameObject.activeSelf,Is.False);
            Assert.That(_battle.SelectedTower,Is.Not.Null);Assert.That(_dock.SelectionPanel.activeSelf,Is.True);
        }
        [UnityTest]public IEnumerator AllMapsKeepThePanelBesideDeploymentControlsAndVietnameseLabelsFit()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                if(scene!="ForestBattle")yield return Load(scene);
                _battle.Wallet.Credit(600);_battle.NotifyChanged();Deploy(DefenderKind.Fire,1);yield return null;Click(_dock.UpgradeButton);
                yield return null;Canvas.ForceUpdateCanvases();
                var panel=(RectTransform)_dock.SelectionPanel.transform;var controls=(RectTransform)_dock.Stage.Find("Deployment controls");
                Assert.That(panel.rect.width,Is.LessThanOrEqualTo(260));Assert.That(panel.rect.height,Is.LessThanOrEqualTo(132));
                Assert.That(panel.anchoredPosition.x+panel.rect.width,Is.LessThan(controls.anchoredPosition.x));
                Assert.That(panel.anchoredPosition.y,Is.LessThan(-740));
                foreach(var text in panel.GetComponentsInChildren<Text>())
                {
                    Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+1),text.text);
                    text.font.RequestCharactersInTexture(text.text,text.fontSize,text.fontStyle);
                    foreach(char ch in text.text)if(!char.IsWhiteSpace(ch))Assert.That(text.font.HasCharacter(ch),Is.True,"Missing glyph: "+ch);
                }
                if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    string name="upgrade-"+scene;Type.GetType("VeBinhCoThach.Editor.SelectedRuntimeUpdate, VeBinhCoThach.Editor").GetMethod("CaptureCurrent").Invoke(null,new object[]{name});
                    string root=Path.GetFullPath(Path.Combine(Application.dataPath,"../../.."));string dest=Path.Combine(root,"evidence/BattleUpgrade-2026-12-03");Directory.CreateDirectory(dest);
                    File.Copy(Path.Combine(root,"evidence/RuntimeUpdate-2026-11-11",name+".png"),Path.Combine(dest,name+".png"),true);
                }
            }
        }
    }
}
