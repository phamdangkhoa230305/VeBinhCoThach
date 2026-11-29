using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Tests
{
    public sealed class ArcherSkillTests
    {
        private BattleSession _battle;
        private ArcherTower _tower;
        private string _settingsBefore;
        private sealed class MemoryCampaign : ICampaignStore
        {
            public CampaignProgress Load()=>new CampaignProgress();
            public void Save(CampaignProgress data) { }
        }
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;
            yield return SceneManager.LoadSceneAsync("ForestBattle");yield return null;
            _battle=UnityEngine.Object.FindFirstObjectByType<BattleSession>();
            _battle.UseProgressStore(new MemoryCampaign());
            _settingsBefore=JsonUtility.ToJson(_battle.Settings);
            _battle.Waves.enabled=false; // Isolate the real combat path from wave scheduling.
            _battle.SelectPad(1);Assert.That(_battle.TryBuildSelected(),Is.True);_tower=(ArcherTower)_battle.SelectedTower;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;
            Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settingsBefore),"A tower must not write cooldown/damage back into shared configuration.");
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
        }
        private EnemyAgent Target(float side=1,float multiplier=100)
        {
            var target=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],multiplier);
            target.enabled=false;target.transform.position=_tower.transform.position+Vector3.right*side*2;
            return target;
        }
        private IEnumerator Until(Func<bool> condition,float timeout=8)
        {
            float end=Time.realtimeSinceStartup+timeout;
            while(!condition() && Time.realtimeSinceStartup<end) yield return null;
            Assert.That(condition(),Is.True,"Timed out waiting for real gameplay.");
        }
        [UnityTest] public IEnumerator NormalAttackUsesTheApprovedWindEffectButFiresOnlyOneArrowAndOneHit()
        {
            _battle.StartNextWave();var target=Target();int health=target.Health;
            yield return Until(()=>_tower.NormalShotsFired==1);
            var arrows=UnityEngine.Object.FindObjectsByType<ArrowProjectile>(FindObjectsSortMode.None);
            Assert.That(arrows.Length,Is.EqualTo(1));Assert.That(arrows[0].IsSkillArrow,Is.False);
            Assert.That(arrows[0].GetComponentInChildren<SpriteRenderer>().sprite.name,Does.StartWith("vfx_archer_"));
            yield return Until(()=>target.Health<health);
            Assert.That(target.Health,Is.EqualTo(health-_tower.Stats.Damage));
            yield return new WaitForSeconds(.35f);
            Assert.That(_tower.NormalShotsFired,Is.EqualTo(1));Assert.That(_tower.SkillShotsFired,Is.Zero);
            Assert.That(target.Health,Is.EqualTo(health-_tower.Stats.Damage),"The shared impact animation must not add hits.");
        }
        [UnityTest] public IEnumerator ThreeWindArrowsDamageExactlyOnceAndNormalAttackResumes()
        {
            _battle.StartNextWave();var target=Target();Time.timeScale=4;
            yield return Until(()=>_tower.IsUsingSkill);
            int health=target.Health,normalShots=_tower.NormalShotsFired;
            yield return Until(()=>_tower.SkillShotsFired==1);
            Assert.That(_tower.GetComponent<BattleActorView>().SelectedPlayer.Clip.Id=="archer_skill",Is.True);
            var arrow=UnityEngine.Object.FindObjectsByType<ArrowProjectile>(FindObjectsSortMode.None).First(a=>a.IsSkillArrow);
            Assert.That(arrow.GetComponentInChildren<SpriteRenderer>().sprite.name,Does.StartWith("vfx_archer_"));
            yield return Until(()=>!_tower.IsUsingSkill);
            float endedAt=Time.time; // Measure the cooldown from cast completion, before the impact wait.
            yield return new WaitForSeconds(.28f);
            Assert.That(_tower.SkillCasts,Is.EqualTo(1));Assert.That(_tower.SkillShotsFired,Is.EqualTo(_battle.Settings.ArcherSkill.ReleaseTimes.Length));
            Assert.That(target.Health,Is.EqualTo(health-_battle.Settings.ArcherSkill.ReleaseTimes.Length*_tower.Stats.Damage),"Impact frames must not apply repeated damage.");
            Assert.That(_tower.NormalShotsFired,Is.EqualTo(normalShots),"Normal attack must not overlap the cast.");
            Assert.That(_tower.SkillCooldownRemaining,Is.GreaterThan(11));
            yield return Until(()=>_tower.NormalShotsFired>normalShots);
            yield return Until(()=>_tower.SkillCasts==2);
            Assert.That(Time.time-endedAt,Is.GreaterThanOrEqualTo(11.7f),"A second cast must wait for the full cooldown.");
            Assert.That(_tower.SkillShotsFired,Is.EqualTo(_battle.Settings.ArcherSkill.ReleaseTimes.Length),"The second windup must not emit arrows immediately.");

        }
        [UnityTest] public IEnumerator PauseAndSpeedPreserveSkillPoseReleaseCursorAndCooldown()
        {
            _battle.StartNextWave();var target=Target();Time.timeScale=4;
            yield return Until(()=>_tower.IsUsingSkill && _tower.SkillElapsed>.35f);
            _battle.TogglePause();yield return null;
            float elapsed=_tower.SkillElapsed,cooldown=_tower.SkillCooldownRemaining;
            int shots=_tower.SkillShotsFired,health=target.Health;
            var sprite=_tower.GetComponent<BattleActorView>().Renderer.sprite;
            var presentation=_tower.GetComponent<ArcherSkillPresentation>();
            var pose=presentation.Pose;var posePosition=pose.localPosition;var poseRotation=pose.localRotation;var poseScale=pose.localScale;
            var rootPosition=_tower.transform.position;
            Assert.That(poseScale.x,Is.EqualTo(1).Within(.001f),"Aerial lift belongs in the approved frames; the body must not be stretched.");
            _battle.ToggleSpeed();yield return new WaitForSecondsRealtime(.2f);
            Assert.That(Time.timeScale,Is.Zero);Assert.That(_tower.SkillElapsed,Is.EqualTo(elapsed));
            Assert.That(_tower.SkillCooldownRemaining,Is.EqualTo(cooldown));
            Assert.That(_tower.SkillShotsFired,Is.EqualTo(shots));Assert.That(target.Health,Is.EqualTo(health));
            Assert.That(_tower.GetComponent<BattleActorView>().Renderer.sprite,Is.SameAs(sprite));
            Assert.That(pose.localScale,Is.EqualTo(poseScale));Assert.That(pose.localPosition,Is.EqualTo(posePosition));
            Assert.That(pose.localRotation,Is.EqualTo(poseRotation));Assert.That(_tower.transform.position,Is.EqualTo(rootPosition));
            _battle.TogglePause();Assert.That(Time.timeScale,Is.EqualTo(2));
            yield return Until(()=>!_tower.IsUsingSkill);
            Assert.That(_tower.SkillShotsFired,Is.EqualTo(_battle.Settings.ArcherSkill.ReleaseTimes.Length));
            Assert.That(pose.localScale,Is.EqualTo(Vector3.one));Assert.That(pose.localPosition,Is.EqualTo(Vector3.zero));
            Assert.That(pose.localRotation,Is.EqualTo(Quaternion.identity));
        }
        [UnityTest] public IEnumerator OldWindArrowCannotHitRecycledSpawnAndRemainingShotsRetarget()
        {
            _battle.StartNextWave();var target=Target();Time.timeScale=1;
            yield return Until(()=>_tower.SkillShotsFired==1);
            int version=target.SpawnVersion;target.DespawnSilently();
            var replacement=Target(-1);
            Assert.That(replacement,Is.SameAs(target));Assert.That(replacement.SpawnVersion,Is.GreaterThan(version));
            int health=replacement.Health;
            yield return Until(()=>!_tower.IsUsingSkill);
            yield return new WaitForSeconds(.28f);
            Assert.That(_tower.SkillShotsFired,Is.EqualTo(_battle.Settings.ArcherSkill.ReleaseTimes.Length));
            Assert.That(replacement.Health,Is.EqualTo(health-(_battle.Settings.ArcherSkill.ReleaseTimes.Length-1)*_tower.Stats.Damage),"Old projectile must be rejected; later releases may select the new spawn.");
        }
        [UnityTest] public IEnumerator ReadySkillWaitsForTargetAndPreparationCannotRechargeOrLeakShots()
        {
            float initial=_tower.SkillCooldownRemaining;
            yield return new WaitForSeconds(.15f);
            Assert.That(_tower.SkillCooldownRemaining,Is.EqualTo(initial));
            _battle.StartNextWave();Time.timeScale=6;
            yield return Until(()=>_tower.SkillCooldownRemaining<=0);
            Assert.That(_tower.SkillCasts,Is.Zero);
            Assert.That(_tower.NormalShotsFired,Is.Zero);
            var target=Target();
            yield return Until(()=>_tower.IsUsingSkill && _tower.SkillElapsed>.35f);
            _battle.CompleteWave(0);yield return null;
            Assert.That(_tower.IsUsingSkill,Is.False);
            float cooldown=_tower.SkillCooldownRemaining;
            yield return new WaitForSeconds(.5f);
            Assert.That(_tower.SkillShotsFired,Is.Zero);Assert.That(_tower.SkillCooldownRemaining,Is.EqualTo(cooldown));
            _battle.StartNextWave();yield return new WaitForSeconds(.5f);
            Assert.That(_tower.SkillCasts,Is.EqualTo(1));Assert.That(_tower.SkillShotsFired,Is.Zero);
        }
        [UnityTest] public IEnumerator UpgradeKeepsCurrentVolleyDamageAndTowersHaveIndependentCooldowns()
        {
            _battle.StartNextWave();var target=Target();Time.timeScale=4;
            yield return Until(()=>_tower.IsUsingSkill);
            int originalDamage=_tower.Stats.Damage,health=target.Health;
            _battle.Wallet.Credit(200);Assert.That(_battle.TryUpgradeSelected(),Is.True);
            _battle.SelectPad(2);Assert.That(_battle.TryBuildSelected(),Is.True);var second=_battle.SelectedTower;second.transform.position=new Vector3(15,-6);
            Assert.That(second.SkillCooldownRemaining,Is.EqualTo(_battle.Settings.ArcherSkill.InitialCooldown));
            Assert.That(second.SkillCasts,Is.Zero);
            _battle.SelectPad(1);
            yield return Until(()=>!_tower.IsUsingSkill);
            yield return new WaitForSeconds(.28f);
            Assert.That(target.Health,Is.EqualTo(health-_battle.Settings.ArcherSkill.ReleaseTimes.Length*originalDamage),"Upgrading mid-cast must not change damage half way through a volley.");
            Assert.That(second.SkillCooldownRemaining,Is.LessThan(_tower.SkillCooldownRemaining));
            var status=UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t=>t.name=="Archer skill status");
            Assert.That(status.text,Does.Contain("Hồi"));
            float cooldown=_tower.SkillCooldownRemaining;
            Assert.That(_battle.TrySellSelected(),Is.True);yield return null;
            Assert.That(second,Is.Not.Null);Assert.That(second.SkillCooldownRemaining,Is.LessThan(cooldown));
        }
    }
}
