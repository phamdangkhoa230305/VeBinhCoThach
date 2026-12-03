using System;
using System.Collections;
using System.Collections.Generic;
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
    public sealed class BattleDeploymentGameplayTests
    {
        private BattleSession _battle;
        private BattleDeploymentDock _dock;
        private sealed class MemoryProgress:ICampaignStore
        {
            public CampaignProgress Data=new CampaignProgress{highestUnlockedLevel=4};
            public CampaignProgress Load()=>Data;
            public void Save(CampaignProgress progress)=>Data=progress;
        }
        private IEnumerator Load(string scene="ForestBattle")
        {
            yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
            _battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();_battle.UseProgressStore(new MemoryProgress());_battle.Waves.enabled=false;
            _dock=UnityEngine.Object.FindAnyObjectByType<BattleDeploymentDock>();Assert.That(_dock,Is.Not.Null);Canvas.ForceUpdateCanvases();_dock.RefreshLayout();
        }
        [UnitySetUp] public IEnumerator Setup(){Time.timeScale=1;CampaignLoadout.Reset();yield return Load();}
        [UnityTearDown] public IEnumerator Cleanup(){Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
        private static Vector2 Center(RectTransform rect)
        {return RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));}
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();
            Assert.That(button.IsInteractable(),Is.True,button.name);var pointer=new PointerEventData(EventSystem.current){position=Center((RectTransform)button.transform)};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits.Count,Is.GreaterThan(0));
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),"Actual topmost touch target must be the requested button.");
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        private void ClickPad(int index)
        {
            var pointer=new PointerEventData(EventSystem.current){position=Camera.main.WorldToScreenPoint(LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[index])+Vector3.up*.2f)};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits.Count,Is.GreaterThan(0));
            Assert.That(hits[0].gameObject.GetComponent<PlacementPadButton>(),Is.Not.Null,"Dock/modal must not obscure a free map pad.");
            ExecuteEvents.Execute(hits[0].gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        private static void Capture(string name)
        {Type.GetType("VeBinhCoThach.Editor.ApprovedDesignIntegration, VeBinhCoThach.Editor").GetMethod("CaptureBattleControls").Invoke(null,new object[]{name});}
        [UnityTest] public IEnumerator AllFourMapsUseApprovedArtOneActivationAndCenteredGold()
        {
            string[] scenes={"ForestBattle","IceBattle","SwampBattle","FortressBattle"};
            foreach(string scene in scenes)
            {
                if(scene!="ForestBattle")yield return Load(scene);
                var controls=_dock.Stage.Find("Deployment controls");var wheel=(RectTransform)controls.Find("Three spell sectors");var strip=(RectTransform)controls.Find("Hero strip");
                Assert.That(wheel.rect.height,Is.EqualTo(strip.rect.height));Assert.That(wheel.GetComponentsInChildren<Button>().Length,Is.EqualTo(1));
                Assert.That(wheel.GetComponent<Image>().sprite.name,Is.EqualTo("spell-wheel"));
                Assert.That(UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Any(b=>b.name=="Thiên Thạch"||b.name=="Bão Gió"||b.name=="Kết Giới"),Is.False);
                var badge=(RectTransform)controls.Find("Gold badge");Assert.That(badge.anchoredPosition.x+badge.rect.width/2,Is.EqualTo(strip.rect.width/2));
                Assert.That(badge.GetComponentInChildren<Text>().text,Is.EqualTo(_battle.Wallet.Gold.ToString()));
                Assert.That(badge.Find("Currency").GetComponent<BattleHudShape>().Kind,Is.EqualTo(BattleHudShape.Shape.Diamond));
                for(int i=0;i<4;i++)Assert.That(_dock.HeroButton((DefenderKind)i).transform.Find("Portrait").GetComponent<Image>().sprite.name,Is.EqualTo(DefenderRoster.Id((DefenderKind)i)+"-portrait"));
                var audio=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name=="Open audio settings");
                var corners=new Vector3[4];((RectTransform)audio.transform).GetWorldCorners(corners);Assert.That(RectTransformUtility.WorldToScreenPoint(null,corners[2]).x,Is.LessThanOrEqualTo(Screen.width));
                Capture("unity-"+_battle.Settings.Level.Id);
                for(int pad=0;pad<_battle.Settings.Level.Pads.Length;pad++)ClickPad(pad);
                yield return null;
            }
        }
        [UnityTest] public IEnumerator PortraitThenPadPlacesOnceAndUpgradeSellStillUseWallet()
        {
            int gold=_battle.Wallet.Gold;Click(_dock.HeroButton(DefenderKind.Archer));Assert.That(_battle.PlacementArmed,Is.True);yield return null;Capture("unity-placement");
            ClickPad(1);Assert.That(_battle.TowerAt(1),Is.Not.Null);Assert.That(_battle.Wallet.Gold,Is.EqualTo(gold-_battle.Price(DefenderKind.Archer)));Assert.That(_battle.PlacementArmed,Is.False);
            Click(_dock.HeroButton(DefenderKind.Archer));ClickPad(1);Assert.That(_battle.PlacementArmed,Is.False);Assert.That(_battle.Wallet.Gold,Is.EqualTo(gold-90));
            ClickPad(1);
            var selection=_dock.Stage.Find("Selected defender actions");Assert.That(selection.gameObject.activeSelf,Is.True);
            yield return null;
            var upgrade=_dock.UpgradeButton;Click(upgrade);
            Assert.That(_battle.SelectedTower.Tier,Is.EqualTo(1));Assert.That(_battle.Wallet.Gold,Is.EqualTo(40));
            yield return null;Capture("unity-upgrade");
            var sell=_dock.SellButton;Click(sell);
            Assert.That(_battle.TowerAt(1),Is.Null);Assert.That(_battle.Wallet.Gold,Is.EqualTo(180));Assert.That(selection.gameObject.activeSelf,Is.False);yield return null;
        }
        [UnityTest] public IEnumerator PortraitsHonorCampaignLoadoutLocksGoldAndPause()
        {
            _battle.UseProgressStore(new MemoryProgress{Data=new CampaignProgress{highestUnlockedLevel=1}});
            Assert.That(_dock.HeroButton(DefenderKind.Fire).gameObject.activeSelf,Is.False);
            Assert.That(_dock.HeroButton(DefenderKind.Fire).interactable,Is.False);Assert.That(_battle.BeginPlacement(DefenderKind.Fire),Is.False);
            _battle.TogglePause();Assert.That(_dock.HeroButton(DefenderKind.Archer).interactable,Is.False);Assert.That(_battle.BeginPlacement(DefenderKind.Archer),Is.False);_battle.TogglePause();
            Assert.That(_battle.Wallet.TrySpend(_battle.Wallet.Gold),Is.True);_battle.NotifyChanged();Assert.That(_dock.HeroButton(DefenderKind.Archer).interactable,Is.False);Assert.That(_battle.BeginPlacement(DefenderKind.Archer),Is.False);
            var model=new HeroSelectionModel(1,new CampaignProgress{highestUnlockedLevel=4});model.Toggle(2);Assert.That(CampaignLoadout.Confirm(model),Is.True);yield return Load();
            Assert.That(_dock.HeroButton(DefenderKind.Archer).interactable,Is.False);Assert.That(_dock.HeroButton(DefenderKind.Frost).interactable,Is.True);Assert.That(_battle.BeginPlacement(DefenderKind.Archer),Is.False);
            Assert.That(_dock.HeroButton(DefenderKind.Archer).gameObject.activeSelf,Is.False);
            Assert.That(_dock.HeroButton(DefenderKind.Frost).gameObject.activeSelf,Is.True);
        }
        [UnityTest] public IEnumerator SelectedSquadsCollapseAbsentSlotsAndCenterTheWholeDockOnEveryMap()
        {
            string[] scenes={"ForestBattle","IceBattle","SwampBattle","FortressBattle"};
            int[][] squads={new[]{3},new[]{0,2},new[]{0,1,3},new[]{0,1,2,3}};
            for(int level=1;level<=4;level++)foreach(var squad in squads)
            {
                var model=new HeroSelectionModel(level,new CampaignProgress{highestUnlockedLevel=4});
                foreach(int hero in squad)Assert.That(model.Toggle(hero),Is.True);
                Assert.That(CampaignLoadout.Confirm(model),Is.True);yield return Load(scenes[level-1]);
                var controls=(RectTransform)_dock.Stage.Find("Deployment controls");
                var strip=(RectTransform)controls.Find("Hero strip");var wheel=(RectTransform)controls.Find("Three spell sectors");
                var badge=(RectTransform)controls.Find("Gold badge");
                Assert.That(strip.GetComponentsInChildren<Button>().Length,Is.EqualTo(squad.Length));
                var selection=(RectTransform)_dock.SelectionPanel.transform;
                Assert.That((selection.anchoredPosition.x+controls.anchoredPosition.x+controls.rect.width)/2,Is.EqualTo(800).Within(.01f),"The reserved inspection panel and deployment dock form one centered group.");
                Assert.That(selection.anchoredPosition.x+selection.rect.width,Is.LessThan(controls.anchoredPosition.x));
                Assert.That(wheel.anchoredPosition.x-strip.rect.width,Is.EqualTo(21));
                Assert.That(badge.anchoredPosition.x+badge.rect.width/2,Is.EqualTo(strip.rect.width/2));
                Assert.That(wheel.rect.height,Is.EqualTo(strip.rect.height));
                for(int hero=0;hero<4;hero++)
                {
                    var button=_dock.HeroButton((DefenderKind)hero);int slot=Array.IndexOf(squad,hero);
                    Assert.That(button.gameObject.activeSelf,Is.EqualTo(slot>=0));
                    if(slot<0)continue;
                    Assert.That(((RectTransform)button.transform).anchoredPosition.x,Is.EqualTo(15+slot*225));
                    Click(button);
                }
                if(level==1&&SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                    Type.GetType("VeBinhCoThach.Editor.DeepLearningIntegration, VeBinhCoThach.Editor").GetMethod("Capture").Invoke(null,new object[]{"selected-dock-"+squad.Length});
            }
        }
        [UnityTest] public IEnumerator UnaffordableSelectedHeroesRemainVisibleAndPauseDoesNotResizeTheDock()
        {
            var model=new HeroSelectionModel(1,new CampaignProgress{highestUnlockedLevel=4});model.Toggle(0);model.Toggle(1);
            Assert.That(CampaignLoadout.Confirm(model),Is.True);yield return Load();
            var controls=(RectTransform)_dock.Stage.Find("Deployment controls");float width=controls.rect.width;
            Assert.That(_battle.Wallet.TrySpend(_battle.Wallet.Gold),Is.True);_battle.NotifyChanged();
            Assert.That(_dock.HeroButton(DefenderKind.Archer).gameObject.activeSelf,Is.True);
            Assert.That(_dock.HeroButton(DefenderKind.Fire).gameObject.activeSelf,Is.True);
            Assert.That(_dock.HeroButton(DefenderKind.Archer).interactable,Is.False);
            Assert.That(_dock.HeroButton(DefenderKind.Frost).gameObject.activeSelf,Is.False);
            Assert.That(controls.rect.width,Is.EqualTo(width));_battle.TogglePause();yield return null;
            Assert.That(controls.rect.width,Is.EqualTo(width));Assert.That(_dock.ActivateButton.interactable,Is.False);
            _battle.TogglePause();Assert.That(controls.rect.width,Is.EqualTo(width));
        }
        [UnityTest] public IEnumerator OnlyChosenHeroCanBeTouchedPlacedAndRestoredAfterRetry()
        {
            var model=new HeroSelectionModel(1,new CampaignProgress{highestUnlockedLevel=4});model.Toggle(2);
            Assert.That(CampaignLoadout.Confirm(model),Is.True);yield return Load();
            Click(_dock.HeroButton(DefenderKind.Frost));ClickPad(1);
            Assert.That(_battle.TowerAt(1).Kind,Is.EqualTo(DefenderKind.Frost));
            Assert.That(_battle.BeginPlacement(DefenderKind.Archer),Is.False);
            _battle.Retry();yield return null;yield return null;
            _battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();_battle.UseProgressStore(new MemoryProgress());
            _dock=UnityEngine.Object.FindAnyObjectByType<BattleDeploymentDock>();Canvas.ForceUpdateCanvases();
            Assert.That(_dock.HeroButton(DefenderKind.Frost).gameObject.activeInHierarchy,Is.True);
            foreach(var kind in new[]{DefenderKind.Archer,DefenderKind.Fire,DefenderKind.Lightning})
                Assert.That(_dock.HeroButton(kind).gameObject.activeInHierarchy,Is.False);
        }
        [UnityTest] public IEnumerator ActivationCapturesRealTouchInkWithoutInventingInferenceAndRestoresSpeed()
        {
            _battle.ToggleSpeed();int gold=_battle.Wallet.Gold;Click(_dock.HeroButton(DefenderKind.Archer));Click(_dock.ActivateButton);
            var panel=_dock.GesturePanel;Assert.That(panel.IsOpen,Is.True);Assert.That(_battle.PlacementArmed,Is.False);Assert.That(_battle.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);
            yield return null;Canvas.ForceUpdateCanvases();
            var rect=(RectTransform)panel.Drawing.transform;Vector2 center=Center(rect);var pointer=new PointerEventData(EventSystem.current){position=center-new Vector2(70,45),pointerId=11};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits.Count,Is.GreaterThan(0));Assert.That(hits[0].gameObject,Is.EqualTo(panel.Drawing.gameObject),"Drawing panel must intercept world touches.");
            ExecuteEvents.Execute(panel.Drawing.gameObject,pointer,ExecuteEvents.pointerDownHandler);pointer.position=center;ExecuteEvents.Execute(panel.Drawing.gameObject,pointer,ExecuteEvents.dragHandler);pointer.position=center+new Vector2(70,45);ExecuteEvents.Execute(panel.Drawing.gameObject,pointer,ExecuteEvents.dragHandler);ExecuteEvents.Execute(panel.Drawing.gameObject,pointer,ExecuteEvents.pointerUpHandler);
            Assert.That(panel.Drawing.StrokeCount,Is.EqualTo(1));Assert.That(panel.Drawing.PointCount,Is.EqualTo(3));
            var png=panel.Drawing.ExportBlackOnWhitePng();Assert.That(png.Length,Is.GreaterThan(100));var texture=new Texture2D(2,2);Assert.That(texture.LoadImage(png),Is.True);Assert.That(texture.width,Is.EqualTo(512));Assert.That(texture.height,Is.EqualTo(336));var pixels=texture.GetPixels32();Assert.That(pixels.Any(p=>p.r==0),Is.True);Assert.That(pixels.Any(p=>p.r==255),Is.True);UnityEngine.Object.Destroy(texture);
            yield return null;Capture("unity-gesture-drawing");
            for(int i=0;i<3;i++)Assert.That(_battle.GetComponent<SelectedPlayerSpells>().Remaining(i),Is.Zero);Assert.That(_battle.Wallet.Gold,Is.EqualTo(gold));
            Click(panel.GetComponentsInChildren<Button>().Single(b=>b.name=="Clear drawing"));Assert.That(panel.Drawing.PointCount,Is.Zero);Assert.That(panel.Drawing.ExportBlackOnWhitePng(),Is.Empty);
            Click(panel.GetComponentsInChildren<Button>().Single(b=>b.name=="Close drawing"));Assert.That(panel.IsOpen,Is.False);Assert.That(_battle.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(2));
            _battle.TogglePause();panel.Open();Assert.That(panel.IsOpen,Is.False);Assert.That(_battle.Paused,Is.True);panel.Close();Assert.That(Time.timeScale,Is.Zero);
        }
        [UnityTest] public IEnumerator ResultClosesDrawingWithoutResumingEndedBattle()
        {
            _battle.StartNextWave();_dock.GesturePanel.Open();Assert.That(_dock.GesturePanel.IsOpen,Is.True);
            while(_battle.CastleHealth>0){var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);_battle.EnemyEscaped(enemy);enemy.DespawnSilently();}
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));Assert.That(_dock.GesturePanel.IsOpen,Is.False);Assert.That(_battle.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(1));yield return null;
        }
    }
}
