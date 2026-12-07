using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class EnemyLocomotionGameplayTests
    {
        private BattleSession _battle;
        private string _settingsBefore;
        private sealed class MemoryProgress : ICampaignStore
        {
            public CampaignProgress Load() => new CampaignProgress { highestUnlockedLevel = 4 };
            public void Save(CampaignProgress progress) { }
        }

        [UnitySetUp]
        public IEnumerator Setup()
        {
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("ForestBattle");
            yield return null;
            _battle = Object.FindAnyObjectByType<BattleSession>();
            _battle.UseProgressStore(new MemoryProgress());
            _battle.Waves.enabled = false;
            _settingsBefore = JsonUtility.ToJson(_battle.Settings);
            _battle.StartNextWave();
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1;
            Assert.That(JsonUtility.ToJson(_battle.Settings), Is.EqualTo(_settingsBefore));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        [UnityTest]
        public IEnumerator RapidDamageStillAllowsWalkingFramesAndDealsEveryHit()
        {
            var enemy = _battle.Spawner.Spawn(_battle.Settings.Enemies[0], 1000);
            var player = enemy.GetComponent<BattleActorView>().SelectedPlayer;
            var walkingFrames = new HashSet<int>();
            int health = enemy.Health, hits = 0;
            float startProgress = enemy.Progress, until = Time.time + 1.1f;
            while (Time.time < until)
            {
                Assert.That(enemy.TakeDamage(1), Is.True);
                hits++;
                yield return null;
                if (player.Clip.Id.EndsWith("_move")) walkingFrames.Add(player.Frame);
            }
            Assert.That(walkingFrames.Count, Is.GreaterThanOrEqualTo(3), "Rapid projectiles must not pin the hit pose.");
            Assert.That(enemy.Health, Is.EqualTo(health - hits));
            Assert.That(enemy.Progress, Is.GreaterThan(startProgress));
        }

        [UnityTest]
        public IEnumerator SlowingReducesBothGaitAndTravelThenRestoresThem()
        {
            var enemy = _battle.Spawner.Spawn(_battle.Settings.Enemies[0], 1000);
            var player = enemy.GetComponent<BattleActorView>().SelectedPlayer;
            float normalRate = player.Speed;
            enemy.Slow(.25f, .7f);
            yield return null;
            Assert.That(player.Speed, Is.EqualTo(normalRate * .25f).Within(.001f));
            float start = Time.time;
            Vector3 point = enemy.transform.position;
            yield return new WaitForSeconds(.2f);
            float expected = enemy.Stats.Speed * .25f * (Time.time - start);
            Assert.That(Vector3.Distance(point, enemy.transform.position), Is.EqualTo(expected).Within(.03f));
            yield return new WaitForSeconds(.65f);
            Assert.That(player.Speed, Is.EqualTo(normalRate).Within(.001f));
        }

        [UnityTest]
        public IEnumerator VerySlowLeftwardTravelFacesTheRoadWithoutChangingProportions()
        {
            var source = _battle.Settings.Enemies[0];
            var enemy = _battle.Spawner.Spawn(source, 1000);
            var route = new BattleRoute(new[] { new Vector2(.8f, .5f), new Vector2(.2f, .5f) });
            enemy.Spawn(_battle, source, route, 1000);
            enemy.Slow(.1f, 1);
            Assert.That(route.DirectionAt(0).x, Is.LessThan(-.99f));
            Assert.That(enemy.transform.localScale.x, Is.LessThan(0));
            yield return new WaitForSeconds(.15f);
            Assert.That(enemy.transform.localScale.x, Is.LessThan(0));
            Assert.That(Mathf.Abs(enemy.transform.localScale.x), Is.EqualTo(enemy.transform.localScale.y));
            Assert.That(enemy.GetComponent<BattleActorView>().Renderer.transform.localScale, Is.EqualTo(Vector3.one));
        }

        [UnityTest]
        public IEnumerator FreezeAndKnockUpResumeTheGaitInsteadOfItsFirstPose()
        {
            var enemy = _battle.Spawner.Spawn(_battle.Settings.Enemies[0], 1000);
            var player = enemy.GetComponent<BattleActorView>().SelectedPlayer;
            yield return new WaitForSeconds(.36f);
            float phase = player.Elapsed;
            Assert.That(phase, Is.GreaterThan(.1f), "The approved gait player must advance independently.");
            enemy.Freeze(.2f);
            Vector3 point = enemy.transform.position;
            yield return new WaitForSeconds(.1f);
            Assert.That(enemy.transform.position, Is.EqualTo(point));
            Assert.That(player.Speed, Is.Zero);
            while (enemy.Frozen) yield return null;
            Assert.That(player.Clip.Id, Does.EndWith("_move"));
            Assert.That(player.Elapsed, Is.EqualTo(phase).Within(.15f));
            phase = player.Elapsed;
            enemy.KnockUp(.2f, .5f);
            while (enemy.Airborne) yield return null;
            Assert.That(player.Elapsed, Is.EqualTo(phase).Within(.15f));
            Assert.That(enemy.AirborneHeight, Is.Zero);
            Assert.That(player.Speed, Is.GreaterThan(0));
        }

        [UnityTest]
        public IEnumerator EveryEnemyActuallyAnimatesWithOnlyOneController()
        {
            yield return SceneManager.LoadSceneAsync("FortressBattle");
            yield return null;
            _battle = Object.FindAnyObjectByType<BattleSession>();
            _battle.UseProgressStore(new MemoryProgress());
            _battle.Waves.enabled = false;
            _settingsBefore = JsonUtility.ToJson(_battle.Settings);
            _battle.StartNextWave();
            var enemies = new List<EnemyAgent>();
            var ids = new HashSet<string>();
            foreach (var stats in _battle.Settings.Enemies)
            {
                if (!ids.Add(stats.Id)) continue;
                var enemy = _battle.Spawner.Spawn(stats, 1000);
                enemies.Add(enemy);
                Assert.That(enemy.GetComponents<BattleActorView>().Length, Is.EqualTo(1), stats.Id);
                Assert.That(enemy.GetComponent<BattleActorView>().SelectedPlayer.isActiveAndEnabled, Is.True, stats.Id);
            }
            Assert.That(ids.Count, Is.EqualTo(6));
            yield return new WaitForSeconds(.25f);
            foreach (var enemy in enemies)
            {
                var player = enemy.GetComponent<BattleActorView>().SelectedPlayer;
                Assert.That(player.Elapsed, Is.GreaterThan(.1f), enemy.Stats.Id);
                Assert.That(player.Frame, Is.GreaterThan(0), enemy.Stats.Id);
                Assert.That(enemy.Progress, Is.GreaterThan(0), enemy.Stats.Id);
            }
        }
    }
}
