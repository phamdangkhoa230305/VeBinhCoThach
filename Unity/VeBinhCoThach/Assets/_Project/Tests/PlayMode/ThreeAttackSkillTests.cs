using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class ThreeAttackSkillTests
    {
        private sealed class Store : ICampaignStore
        {
            public CampaignProgress Load() => new CampaignProgress { highestUnlockedLevel = 4 };
            public void Save(CampaignProgress progress) { }
        }

        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale = 1;
            CampaignLoadout.Reset();
            yield return SceneManager.LoadSceneAsync("MainMenu");
        }

        private static IEnumerator Until(Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 12;
            while (!condition() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(condition(), Is.True, "Timed out waiting for attack cycle.");
        }

        [UnityTest] public IEnumerator EveryHeroCastsAfterExactlyThreeShotsAcrossTwoCycles()
        {
            foreach (var kind in new[] { DefenderKind.Archer, DefenderKind.Fire, DefenderKind.Frost, DefenderKind.Lightning })
            {
                CampaignLoadout.Reset();
                Time.timeScale = 1;
                yield return SceneManager.LoadSceneAsync("ForestBattle");
                yield return null;
                var battle = UnityEngine.Object.FindAnyObjectByType<BattleSession>();
                battle.UseProgressStore(new Store());
                battle.Waves.enabled = false;
                battle.Wallet.Credit(5000);
                battle.SelectPad(0);
                Assert.That(battle.ChooseDefender(kind) && battle.TryBuildSelected(), Is.True);
                var tower = battle.SelectedTower;
                battle.StartNextWave();
                Time.timeScale = 6;
                yield return new WaitForSeconds(.6f);
                Assert.That(tower.NormalAttacksTowardSkill, Is.Zero, kind.ToString());
                Assert.That(tower.SkillCasts, Is.Zero);
                var enemy = battle.Spawner.Spawn(battle.Settings.Enemies[0], 10000);
                enemy.enabled = false;
                enemy.transform.position = tower.transform.position + Vector3.right * 1.5f;
                yield return Until(() => tower.NormalShotsFired == 3);
                Assert.That(tower.SkillCasts, Is.Zero, "Finish the third normal animation before starting the skill.");
                Assert.That(tower.NormalAttacksTowardSkill, Is.EqualTo(3));
                battle.TogglePause();
                Assert.That(battle.TryUpgradeSelected(), Is.False);
                yield return new WaitForSecondsRealtime(.1f);
                Assert.That(tower.NormalAttacksTowardSkill, Is.EqualTo(3));
                enemy.DespawnSilently();
                battle.TogglePause();
                Assert.That(battle.TryUpgradeSelected(), Is.True);
                Assert.That(tower.SkillReady, Is.True, "Upgrade preserves earned charge.");
                yield return new WaitForSeconds(.7f);
                Assert.That(tower.SkillCasts, Is.Zero, "Retain charge while no enemy is in range.");
                enemy = battle.Spawner.Spawn(battle.Settings.Enemies[0], 10000);
                enemy.enabled = false;
                enemy.transform.position = tower.transform.position + Vector3.right * 1.5f;
                yield return Until(() => tower.SkillCasts == 1);
                Assert.That(tower.NormalShotsFired, Is.EqualTo(3));
                Assert.That(tower.NormalAttacksTowardSkill, Is.Zero);
                yield return Until(() => !tower.IsUsingSkill);
                Assert.That(tower.SkillShotsFired, Is.GreaterThan(0));
                yield return Until(() => tower.SkillCasts == 2);
                Assert.That(tower.NormalShotsFired, Is.EqualTo(6), kind.ToString());
                Assert.That(tower.NormalAttacksTowardSkill, Is.Zero);
            }
        }
    }
}
