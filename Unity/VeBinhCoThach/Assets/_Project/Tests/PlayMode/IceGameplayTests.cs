using System;
using System.Collections;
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
    public sealed class IceGameplayTests
    {
        private BattleSession _battle;
        private MemoryCampaign _store;
        private string _settingsBefore;
        [Serializable] private sealed class IcePlaytestEvidence
        {
            public string phase,trace;
            public int wave,castle,gold,investment,highestUnlockedLevel;
            public bool memoryStoreOnly;
        }
        private sealed class MemoryCampaign : ICampaignStore
        {
            public CampaignProgress Data=new CampaignProgress{highestUnlockedLevel=2,forestCompleted=true,forestRelic=true};
            public int Saves;
            public CampaignProgress Load()=>Data;
            public void Save(CampaignProgress data){Data=data;Saves++;}
        }
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;yield return SceneManager.LoadSceneAsync("IceBattle");yield return null;
            _battle=UnityEngine.Object.FindFirstObjectByType<BattleSession>();Assert.That(_battle,Is.Not.Null);
            _store=new MemoryCampaign();_battle.UseProgressStore(_store);
            _settingsBefore=JsonUtility.ToJson(_battle.Settings);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settingsBefore),"Runtime state must not mutate the shared battle configuration.");
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
        }
        private static string EvidencePath(string name)
        {
            string directory=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../../evidence/Gameplay/ice-cannon"));
            System.IO.Directory.CreateDirectory(directory);
            return System.IO.Path.Combine(directory,name);
        }
        private IEnumerator Until(Func<bool> predicate,float timeout=10)
        {
            float end=Time.realtimeSinceStartup+timeout;
            while(!predicate() && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(predicate(),Is.True,"Timed out waiting for actual gameplay.");
        }
        private SelectedMageTower Cannon()
        {
            _battle.SelectPad(3);Assert.That(_battle.ChooseDefender(DefenderKind.Cannon),Is.True);
            Assert.That(_battle.TryBuildSelected(),Is.True);return (SelectedMageTower)_battle.SelectedTower;
        }
        private EnemyAgent Target(SelectedMageTower tower,Vector3 offset,int type=2)
        {
            var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[type],20);
            enemy.enabled=false;enemy.transform.position=tower.transform.position+offset;return enemy;
        }
        [UnityTest] public IEnumerator RosterRespectsUnlocksAndUsesDifferentPricesUpgradesAndSales()
        {
            _store.Data=new CampaignProgress();_battle.UseProgressStore(_store);
            var choice=UnityEngine.Object.FindAnyObjectByType<BattleDeploymentDock>().HeroButton(DefenderKind.Fire);
            Assert.That(choice.interactable,Is.False);Assert.That(_battle.ChooseDefender(DefenderKind.Cannon),Is.False);
            _store.Data=new CampaignProgress{highestUnlockedLevel=2};_battle.UseProgressStore(_store);
            var pointer=new PointerEventData(EventSystem.current);
            ExecuteEvents.Execute(choice.gameObject,pointer,ExecuteEvents.pointerClickHandler);
            Assert.That(_battle.SelectedKind,Is.EqualTo(DefenderKind.Cannon));
            Assert.That(_battle.TryBuildSelected(),Is.False,"No pad selected.");
            _battle.SelectPad(3);
            yield return null;
#if UNITY_EDITOR
            ScreenCapture.CaptureScreenshot(EvidencePath("ice-roster.png"));yield return null;
#endif
            Assert.That(_battle.TowerAt(3),Is.Not.Null,"Portrait then pad must place immediately without a second Build action.");
            _battle.SelectPad(3);
            Assert.That(_battle.SelectedTower,Is.TypeOf<SelectedMageTower>());Assert.That(_battle.Wallet.Gold,Is.EqualTo(330));
            Assert.That(_battle.TryBuildSelected(),Is.False);
            Assert.That(_battle.TryUpgradeSelected(),Is.True);Assert.That(_battle.Wallet.Gold,Is.EqualTo(190));
            Assert.That(_battle.TryUpgradeSelected(),Is.False);Assert.That(_battle.SelectedSellValue,Is.EqualTo(203));
            Assert.That(_battle.TrySellSelected(),Is.True);Assert.That(_battle.Wallet.Gold,Is.EqualTo(393));
            Assert.That(_battle.BeginPlacement(DefenderKind.Archer),Is.True);
            Assert.That(_battle.SelectedPad,Is.EqualTo(-1),"Selling the last tower clears its pad selection.");
            _battle.SelectPad(3);
            Assert.That(_battle.TowerAt(3),Is.TypeOf<ArcherTower>(),"Portrait then pad places the new guardian.");
            Assert.That(_battle.SelectedTower,Is.TypeOf<ArcherTower>());Assert.That(_battle.Wallet.Gold,Is.EqualTo(303));
            yield return null;
        }
        [UnityTest] public IEnumerator AllTenPadsRemainReachableThroughTheRealEventSystem()
        {
            for(int i=0;i<_battle.Settings.Level.Pads.Length;i++)
            {
                var pointer=new PointerEventData(EventSystem.current);
                pointer.position=Camera.main.WorldToScreenPoint(VeBinhCoThach.Data.LevelDefinition.MapToWorld(_battle.Settings.Level.Pads[i])+Vector3.up*.2f);
                var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
                var hit=hits.FirstOrDefault(h=>h.gameObject.GetComponent<PlacementPadButton>()!=null);
                Assert.That(hit.gameObject,Is.Not.Null,"Pad "+i+" is blocked or lacks a touch target.");
                ExecuteEvents.Execute(hit.gameObject,pointer,ExecuteEvents.pointerClickHandler);
                Assert.That(_battle.SelectedPad,Is.EqualTo(i));
            }
            yield return null;
        }
        [UnityTest] public IEnumerator RealWaveSpawnsAtBothEntrancesAndContinuesPastTheirJunction()
        {
            _battle.StartNextWave();Time.timeScale=6;
            yield return Until(()=>_battle.Spawner.ActiveCount>=2);
            Assert.That(_battle.Spawner.ActiveEnemies.Select(e=>e.RouteIndex).Distinct().Count(),Is.EqualTo(2));
            var enemy=_battle.Spawner.ActiveEnemies.First(e=>e.RouteIndex==0);
            var junction=VeBinhCoThach.Data.LevelDefinition.MapToWorld(_battle.Settings.Level.Routes[0].points.Last());
            yield return Until(()=>enemy.Alive && enemy.transform.position.x>junction.x+1);
            Assert.That(_battle.CastleHealth,Is.EqualTo(24),"Reaching the junction must not count as entering the castle.");
        }
        [UnityTest] public IEnumerator NormalShellLeavesMirroredMuzzleAndDamagesOnlyItsBlastAreaOnce()
        {
            _battle.Waves.enabled=false;var tower=Cannon();_battle.StartNextWave();
            EnemyAgent first=Target(tower,Vector3.left*2),second=Target(tower,Vector3.left*2.5f),outside=Target(tower,Vector3.left*4.5f);
            int health=first.Health;Time.timeScale=3;
            yield return Until(()=>tower.NormalShotsFired==1);
            var shell=UnityEngine.Object.FindFirstObjectByType<SelectedCombatEffect>();
            Assert.That(shell.IsSkillShot,Is.False);Assert.That(shell.LaunchOrigin.x,Is.LessThan(tower.transform.position.x));
            Assert.That(Vector3.Distance(shell.LaunchOrigin,tower.Muzzle),Is.LessThan(.15f));
            yield return Until(()=>shell.Impacted);
            int expected=Mathf.RoundToInt(tower.Stats.Damage*(1-first.Stats.ArmorReduction*(1-tower.Stats.ArmorPenetration)));
            Assert.That(first.Health,Is.EqualTo(health-expected));Assert.That(second.Health,Is.EqualTo(health-expected));
            Assert.That(outside.Health,Is.EqualTo(health));Assert.That(shell.HitCount,Is.EqualTo(2));
            yield return new WaitForSeconds(.4f);
            Assert.That(first.Health,Is.EqualTo(health-expected),"Impact VFX frames cannot deal damage again.");
        }
        [UnityTest] public IEnumerator ArmorPiercingSkillUsesOneRealShellAndPausesWithItsPoseAndCooldown()
        {
            _battle.Waves.enabled=false;var tower=Cannon();_battle.StartNextWave();var target=Target(tower,Vector3.right*2);
            Time.timeScale=4;yield return Until(()=>tower.IsUsingSkill && tower.SkillElapsed>.2f);
            int health=target.Health,normal=tower.NormalShotsFired;
            _battle.TogglePause();yield return null;float elapsed=tower.SkillElapsed;
            var sprite=tower.GetComponent<BattleActorView>().Renderer.sprite;
            _battle.ToggleSpeed();yield return new WaitForSecondsRealtime(.15f);
            Assert.That(tower.SkillElapsed,Is.EqualTo(elapsed));Assert.That(tower.SkillShotsFired,Is.Zero);
            Assert.That(tower.GetComponent<BattleActorView>().Renderer.sprite,Is.SameAs(sprite));
            _battle.TogglePause();yield return Until(()=>tower.SkillShotsFired==1);
            var shell=UnityEngine.Object.FindObjectsByType<SelectedCombatEffect>(FindObjectsSortMode.None).Single(s=>s.IsSkillShot);
            Assert.That(shell.ArmorPenetration,Is.EqualTo(1));Assert.That(shell.Damage,Is.EqualTo(88));
            Assert.That(Vector3.Distance(shell.LaunchOrigin,tower.Muzzle),Is.LessThan(.15f));
            yield return Until(()=>!tower.IsUsingSkill);yield return new WaitForSeconds(.2f);
            Assert.That(target.Health,Is.EqualTo(health-88));Assert.That(tower.NormalShotsFired,Is.EqualTo(normal));
            Assert.That(tower.SkillCasts,Is.EqualTo(1));Assert.That(tower.SkillShotsFired,Is.EqualTo(1));
            Assert.That(tower.NormalAttacksTowardSkill,Is.Zero);
            var dock=UnityEngine.Object.FindAnyObjectByType<BattleDeploymentDock>();
            Assert.That(dock.SelectionPanel.activeSelf,Is.True);
            Assert.That(dock.SelectionPanel.GetComponentsInChildren<Text>().Any(t=>t.text==tower.DisplayName),Is.True);
        }
        [UnityTest] public IEnumerator ShellDoesNotFollowARecycledTargetToANewPosition()
        {
            _battle.Waves.enabled=false;var tower=Cannon();tower.enabled=false;_battle.StartNextWave();
            var old=Target(tower,Vector3.right*4);var original=old.AimPoint;int version=old.SpawnVersion;
            SelectedCombatEffects.For(_battle).Shot("vfx_fireball","vfx_fire-impact_impact",tower.Muzzle,old,100,1,1,1,false);
            var shell=UnityEngine.Object.FindFirstObjectByType<SelectedCombatEffect>();
            old.DespawnSilently();var replacement=Target(tower,Vector3.left*8);
            Assert.That(replacement,Is.SameAs(old));Assert.That(replacement.SpawnVersion,Is.GreaterThan(version));int health=replacement.Health;
            yield return Until(()=>shell.Impacted);
            Assert.That(shell.ImpactPoint,Is.EqualTo(original));Assert.That(shell.HitCount,Is.Zero);Assert.That(replacement.Health,Is.EqualTo(health));
        }
        [UnityTest] public IEnumerator SellingDuringWindupCancelsTheUnreleasedShot()
        {
            _battle.Waves.enabled=false;var tower=Cannon();_battle.StartNextWave();var target=Target(tower,Vector3.right*2);int health=target.Health;
            yield return null;Assert.That(_battle.TrySellSelected(),Is.True);
            yield return new WaitForSeconds(1.5f);Assert.That(target.Health,Is.EqualTo(health));
            Assert.That(UnityEngine.Object.FindObjectsByType<SelectedCombatEffect>(FindObjectsSortMode.None).Length,Is.Zero);
        }
        [UnityTest] public IEnumerator IceWithoutDefendersLosesAndCannotUnlockFrost()
        {
            Time.timeScale=12;float end=Time.realtimeSinceStartup+30;
            while(_battle.Phase!=BattlePhase.Defeat && Time.realtimeSinceStartup<end)
            {if(_battle.Phase==BattlePhase.Preparation)_battle.StartNextWave();yield return null;}
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));Assert.That(_store.Saves,Is.Zero);
            Assert.That(_store.Data.FrostUnlocked,Is.False);Assert.That(_store.Data.iceRelic,Is.False);
        }
        [UnityTest] public IEnumerator EightWavesAreWinnableWithMixedDefendersAndEarnedGoldAndUnlockFrost()
        {
            int[] order={3,1,5,7,4,6,2,8,9,0};int[] cannonPads={3,7,4,8};
            float end=Time.realtimeSinceStartup+65,next=0;Time.timeScale=12;
            string trace="";int observedWave=-1;bool captured=false;
            while(_battle.Phase!=BattlePhase.Victory && _battle.Phase!=BattlePhase.Defeat && Time.realtimeSinceStartup<end)
            {
                if(Time.time>=next)
                {
                    next=Time.time+.35f;
                    if(observedWave!=_battle.Waves.WaveNumber){observedWave=_battle.Waves.WaveNumber;trace+=" | wave "+observedWave+" hp "+_battle.CastleHealth+" gold "+_battle.Wallet.Gold+" towers "+string.Join(",",_battle.GetComponentsInChildren<DefenderTower>().Select(t=>t.Kind+"@"+t.PadIndex+"L"+t.Tier));}
                    foreach(int pad in order)
                    {
                        if(_battle.TowerAt(pad)!=null)continue;
                        var kind=cannonPads.Contains(pad)?DefenderKind.Cannon:DefenderKind.Archer;
                        if(_battle.Wallet.Gold>=_battle.Price(kind))
                        {
                            _battle.BeginPlacement(kind);_battle.SelectPad(pad);
                            Assert.That(_battle.TowerAt(pad),Is.Not.Null,"Portrait then pad must build at strategic position "+pad);
                        }
                        else break; // Save for the next strategic position; do not drain funds on cheaper later pads.
                    }
                    if(_battle.GetComponentsInChildren<DefenderTower>().Length==order.Length)
                        foreach(int pad in cannonPads.Concat(order.Where(p=>!cannonPads.Contains(p))))
                        {
                            _battle.SelectPad(pad);var tower=_battle.SelectedTower;
                            if(tower==null || tower.Tier>=tower.Tiers.Length-1)continue;
                            if(_battle.Wallet.Gold>=tower.Stats.UpgradeCost)_battle.TryUpgradeSelected();else break;
                        }
                    if(_battle.Phase==BattlePhase.Preparation)_battle.StartNextWave();
                }
#if UNITY_EDITOR
                if(!captured && _battle.Waves.WaveNumber>=2)
                {
                    var caster=_battle.GetComponentsInChildren<SelectedMageTower>().FirstOrDefault(t=>t.IsUsingSkill && t.SkillElapsed>=1.2f);
                    if(caster!=null && UnityEngine.Object.FindObjectsByType<SelectedCombatEffect>(FindObjectsSortMode.None).Any(p=>p.IsSkillShot && p.Impacted))
                    {
                        _battle.SelectPad(caster.PadIndex);captured=true;
                        ScreenCapture.CaptureScreenshot(EvidencePath("ice-skill.png"));
                    }
                }
#endif
                yield return null;
            }
#if UNITY_EDITOR
            var result=new IcePlaytestEvidence{
                phase=_battle.Phase.ToString(),wave=_battle.Waves.WaveNumber,castle=_battle.CastleHealth,gold=_battle.Wallet.Gold,
                investment=_battle.GetComponentsInChildren<DefenderTower>().Sum(t=>t.InvestedGold),
                highestUnlockedLevel=_store.Data.highestUnlockedLevel,memoryStoreOnly=true,trace=trace};
            System.IO.File.WriteAllText(EvidencePath("campaign-playtest.json"),JsonUtility.ToJson(result,true));
#endif
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Victory),"Mixed defense must win using only starting and genuinely earned gold. "+trace+" | final wave "+_battle.Waves.WaveNumber+" gold "+_battle.Wallet.Gold);
            Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(8));Assert.That(_battle.CastleHealth,Is.GreaterThan(0));
            Assert.That(_store.Saves,Is.GreaterThan(0));Assert.That(_store.Data.highestUnlockedLevel,Is.EqualTo(3));
            Assert.That(_store.Data.FrostUnlocked && _store.Data.iceCompleted && _store.Data.iceRelic,Is.True);
        }
    }
}
