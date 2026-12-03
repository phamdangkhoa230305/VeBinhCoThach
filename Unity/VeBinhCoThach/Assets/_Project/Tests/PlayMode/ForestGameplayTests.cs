using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
    public sealed class ForestGameplayTests
    {
        private BattleSession _battle;
        private MemoryCampaign _store;
        private sealed class MemoryCampaign : ICampaignStore
        {
            public CampaignProgress Data=new CampaignProgress();
            public int Saves;
            public CampaignProgress Load()=>Data;
            public void Save(CampaignProgress progress){Data=progress;Saves++;}
        }
        [UnitySetUp] public IEnumerator LoadForest()
        {
            Time.timeScale=1;
            yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;
            _battle=Object.FindFirstObjectByType<BattleSession>();Assert.That(_battle,Is.Not.Null);
            _store=new MemoryCampaign();_battle.UseProgressStore(_store);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
        [UnityTest] public IEnumerator PadPointerClickBuildUpgradeAndSellUseRealWallet()
        {
            var pointer=new PointerEventData(EventSystem.current);
            pointer.position=Camera.main.WorldToScreenPoint(LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[1])+Vector3.up*.2f);
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            var pad=hits.Find(h=>h.gameObject.GetComponent<PlacementPadButton>()!=null);
            Assert.That(pad.gameObject,Is.Not.Null,"Touch hit target must be reachable through the actual EventSystem.");
            ExecuteEvents.Execute(pad.gameObject,pointer,ExecuteEvents.pointerClickHandler);
            Assert.That(_battle.SelectedPad,Is.EqualTo(1));
            Assert.That(_battle.TryBuildSelected(),Is.True);Assert.That(_battle.Wallet.Gold,Is.EqualTo(150));
            Assert.That(_battle.TryBuildSelected(),Is.False);Assert.That(_battle.Wallet.Gold,Is.EqualTo(150));
            Assert.That(_battle.TryUpgradeSelected(),Is.True);Assert.That(_battle.SelectedTower.Tier,Is.EqualTo(1));Assert.That(_battle.Wallet.Gold,Is.EqualTo(40));
            Assert.That(_battle.TryUpgradeSelected(),Is.False);Assert.That(_battle.TrySellSelected(),Is.True);
            Assert.That(_battle.Wallet.Gold,Is.EqualTo(180));Assert.That(_battle.TrySellSelected(),Is.False);yield return null;
        }
        [UnityTest] public IEnumerator PauseFreezesMovementAndSpeedDoesNotResumeIt()
        {
            _battle.StartNextWave();var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);
            yield return null;var before=enemy.transform.position;
            _battle.TogglePause();_battle.ToggleSpeed();yield return new WaitForSecondsRealtime(.15f);
            Assert.That(enemy.transform.position,Is.EqualTo(before));Assert.That(Time.timeScale,Is.Zero);
            _battle.TogglePause();Assert.That(Time.timeScale,Is.EqualTo(2));yield return new WaitForSeconds(.1f);
            Assert.That(enemy.transform.position,Is.Not.EqualTo(before));
        }
        [UnityTest] public IEnumerator KillingAnEnemyPaysBountyExactlyOnce()
        {
            _battle.StartNextWave();var stats=_battle.Settings.Enemies[0];var enemy=_battle.Spawner.Spawn(stats,1);
            int gold=_battle.Wallet.Gold;Assert.That(enemy.TakeDamage(1000),Is.True);Assert.That(enemy.TakeDamage(1000),Is.False);
            Assert.That(_battle.Wallet.Gold,Is.EqualTo(gold+stats.Bounty));Assert.That(_battle.Spawner.ActiveCount,Is.Zero);
            yield return new WaitForSeconds(.6f);Assert.That(enemy.gameObject.activeSelf,Is.False);
        }
        [UnityTest] public IEnumerator OldArrowCannotDamageTheNextPooledEnemyInstance()
        {
            _battle.SelectPad(1);_battle.TryBuildSelected();var tower=_battle.SelectedTower;
            _battle.StartNextWave();var stats=_battle.Settings.Enemies[0];var old=_battle.Spawner.Spawn(stats,1);int version=old.SpawnVersion;
            _battle.FireArrow(tower,old,1000,1);old.DespawnSilently();var next=_battle.Spawner.Spawn(stats,1);
            Assert.That(next,Is.SameAs(old));Assert.That(next.SpawnVersion,Is.GreaterThan(version));
            yield return new WaitForSeconds(.25f);Assert.That(next.Health,Is.EqualTo(stats.Health));
        }
        [UnityTest] public IEnumerator RealArcherAttackLaunchesArrowAndKillsAQuai()
        {
            _battle.SelectPad(1);_battle.TryBuildSelected();_battle.SelectPad(2);_battle.TryBuildSelected();
            _battle.StartNextWave();Time.timeScale=6;
            float deadline=Time.realtimeSinceStartup+12;
            while(_battle.Wallet.Gold==60 && Time.realtimeSinceStartup<deadline) yield return null;
            Assert.That(_battle.Wallet.Gold,Is.GreaterThan(60),"Real tower/arrow/damage/death flow must reward a kill.");
            Assert.That(_battle.CastleHealth,Is.EqualTo(_battle.Settings.CastleHealth));
        }
        [UnityTest] public IEnumerator NoDefendersEventuallyLoseWithoutSavingUnlocks()
        {
            Time.timeScale=12;float deadline=Time.realtimeSinceStartup+25;
            while(_battle.Phase!=BattlePhase.Defeat && Time.realtimeSinceStartup<deadline)
            {if(_battle.Phase==BattlePhase.Preparation)_battle.StartNextWave();yield return null;}
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));Assert.That(_battle.CastleHealth,Is.Zero);Assert.That(_store.Saves,Is.Zero);
        }
        [UnityTest] public IEnumerator SixWavesAreWinnableWithEarnedGoldAndPersistRealUnlocks()
        {
            int[] order={1,2,5,3,6,4,7,0};float deadline=Time.realtimeSinceStartup+50;float nextAction=0;
            Time.timeScale=12;
            while(_battle.Phase!=BattlePhase.Victory && _battle.Phase!=BattlePhase.Defeat && Time.realtimeSinceStartup<deadline)
            {
                if(Time.time>=nextAction)
                {
                    nextAction=Time.time+.35f;
                    for(int i=0;i<order.Length;i++)
                    {
                        _battle.SelectPad(order[i]);
                        if(_battle.TowerAt(order[i])==null && _battle.Wallet.Gold>=90)_battle.TryBuildSelected();
                    }
                    for(int i=0;i<order.Length;i++)
                    {_battle.SelectPad(order[i]);if(_battle.SelectedTower!=null)_battle.TryUpgradeSelected();}
                    if(_battle.Phase==BattlePhase.Preparation)_battle.StartNextWave();
                }
                yield return null;
            }
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Victory),"The six waves must be beatable with starting and legitimately earned gold.");
            Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(6));Assert.That(_battle.CastleHealth,Is.GreaterThan(0));
            Assert.That(_battle.ProgressSaved,Is.True);Assert.That(_store.Data.CannonUnlocked,Is.True);Assert.That(_store.Data.forestRelic,Is.True);Assert.That(_store.Data.highestUnlockedLevel,Is.EqualTo(2));
        }
    }
}
