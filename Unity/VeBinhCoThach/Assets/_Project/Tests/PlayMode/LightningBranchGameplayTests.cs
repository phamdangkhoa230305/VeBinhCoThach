using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class LightningBranchGameplayTests
    {
        private BattleSession _battle;private DefenderTower _tower;private string _settings;
        private sealed class MemoryStore:ICampaignStore
        {public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};public void Save(CampaignProgress value){}}
        private IEnumerator Load(string scene="ForestBattle")
        {
            Time.timeScale=1;yield return SceneManager.LoadSceneAsync(scene);yield return null;
            _battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();_battle.UseProgressStore(new MemoryStore());_battle.Waves.enabled=false;_battle.Wallet.Credit(5000);
            _settings=JsonUtility.ToJson(_battle.Settings);_battle.SelectPad(3);Assert.That(_battle.ChooseDefender(DefenderKind.Lightning),Is.True);Assert.That(_battle.TryBuildSelected(),Is.True);_tower=_battle.SelectedTower;
        }
        [UnitySetUp]public IEnumerator Setup(){CampaignLoadout.Reset();yield return Load();}
        [UnityTearDown]public IEnumerator Cleanup(){Time.timeScale=1;CampaignLoadout.Reset();Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settings));yield return SceneManager.LoadSceneAsync("MainMenu");}
        private EnemyAgent Enemy(Vector3 offset,int kind=0)
        {var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[kind%_battle.Settings.Enemies.Length],1000);enemy.enabled=false;enemy.transform.position=_tower.transform.position+offset;return enemy;}
        private IEnumerator Until(Func<bool> condition,float seconds=12)
        {float end=Time.realtimeSinceStartup+seconds;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Assert.That(condition(),Is.True,"Timed out waiting for the actual skill.");}
        private IEnumerator Begin()
        {_battle.StartNextWave();Time.timeScale=4;yield return Until(()=>_tower.IsUsingSkill);Assert.That(_tower.NormalShotsFired,Is.GreaterThanOrEqualTo(3));}
        [UnityTest]public IEnumerator EveryMapUsesOneCloudOverCasterAndOneHitPerInRangeEnemy()
        {
            string[] scenes={"ForestBattle","IceBattle","SwampBattle","FortressBattle"};
            for(int map=0;map<scenes.Length;map++)
            {
                if(map>0)yield return Load(scenes[map]);
                var offsets=new[]{new Vector3(2,0),new Vector3(-2,0),new Vector3(1.5f,1.7f),new Vector3(-1.8f,-1.4f),new Vector3(3,1)};
                var targets=offsets.Select((offset,i)=>Enemy(offset,i)).ToArray();var outside=Enemy(Vector3.right*(_tower.Stats.Range+.2f));
                var position=_tower.transform.position;var scale=_tower.GetComponent<BattleActorView>().Renderer.transform.localScale;
                yield return Begin();int[] health=targets.Select(e=>e.Health).ToArray();int outsideHealth=outside.Health;
                var effect=_tower.GetComponent<LightningBranchEffect>();Assert.That(effect,Is.Not.Null);
                Assert.That(effect.CloudPosition.x,Is.EqualTo(position.x));Assert.That(effect.CloudPosition.y,Is.GreaterThan(position.y+2));
                yield return Until(()=>effect.HitCount==targets.Length);
                _battle.TogglePause();Canvas.ForceUpdateCanvases();
                Assert.That(effect.TargetCount,Is.EqualTo(5),"All in-range enemies, not an old four-target cap.");
                Assert.That(effect.BurstCount,Is.EqualTo(1));Assert.That(effect.VisualRoot.GetComponentsInChildren<MeshRenderer>().Length,Is.EqualTo(2));
                Assert.That(effect.VisualRoot.GetComponentsInChildren<MeshRenderer>().All(r=>r.sharedMaterial==_battle.Settings.LightningRibbonMaterial),Is.True);
                for(int i=0;i<targets.Length;i++)
                {
                    int damage=Mathf.Max(1,Mathf.RoundToInt(_tower.Stats.Damage*2*(1-targets[i].Stats.ArmorReduction)));
                    Assert.That(targets[i].Health,Is.EqualTo(health[i]-damage));
                    Assert.That(effect.BeamOrigin(i).y,Is.GreaterThan(position.y+2));
                    Assert.That(Vector3.Distance(effect.BeamEnd(i),targets[i].AimPoint),Is.LessThan(.001f));
                }
                if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    var capture=Type.GetType("VeBinhCoThach.Editor.DeepLearningIntegration, VeBinhCoThach.Editor").GetMethod("Capture");
                    capture.Invoke(null,new object[]{"lightning-branch-map-"+(map+1)});
                    var ribbons=effect.VisualRoot.GetComponentsInChildren<MeshRenderer>();var enabled=ribbons.Select(r=>r.enabled).ToArray();
                    foreach(var ribbon in ribbons)ribbon.enabled=false;
                    capture.Invoke(null,new object[]{"lightning-branch-map-"+(map+1)+"-without-beams"});
                    for(int i=0;i<ribbons.Length;i++)ribbons[i].enabled=enabled[i];
                }
                _battle.TogglePause();yield return Until(()=>!_tower.IsUsingSkill);
                Assert.That(_tower.SkillShotsFired,Is.EqualTo(1));Assert.That(_tower.SkillCooldownRemaining,Is.GreaterThan(11));
                Assert.That(outside.Health,Is.EqualTo(outsideHealth));Assert.That(_tower.transform.position,Is.EqualTo(position));
                Assert.That(_tower.GetComponent<BattleActorView>().Renderer.transform.localScale,Is.EqualTo(scale));
                Assert.That(effect.Visible,Is.False);Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settings));
            }
        }
        [UnityTest]public IEnumerator PauseFreezesCloudBeamsDamageAndAnimationClock()
        {
            var enemy=Enemy(Vector3.right*2);yield return Begin();Time.timeScale=1;var effect=_tower.GetComponent<LightningBranchEffect>();yield return Until(()=>effect.Released);
            _battle.TogglePause();float time=effect.Elapsed;Vector3 cloud=effect.CloudPosition;int health=enemy.Health;
            yield return new WaitForSecondsRealtime(.2f);Assert.That(effect.Elapsed,Is.EqualTo(time));Assert.That(effect.CloudPosition,Is.EqualTo(cloud));Assert.That(enemy.Health,Is.EqualTo(health));
            _battle.TogglePause();yield return Until(()=>effect.HitCount==1);
        }
        [UnityTest]public IEnumerator EnemyLeavingRangeBeforeImpactIsNotHit()
        {
            var enemy=Enemy(Vector3.right*2);yield return Begin();Time.timeScale=1;var effect=_tower.GetComponent<LightningBranchEffect>();yield return Until(()=>effect.Released);
            int health=enemy.Health;enemy.transform.position=_tower.transform.position+Vector3.right*(_tower.Stats.Range+1);
            yield return new WaitForSeconds(.25f);Assert.That(enemy.Health,Is.EqualTo(health));Assert.That(effect.HitCount,Is.Zero);
        }
        [UnityTest]public IEnumerator PooledReplacementCannotReceiveTheOldDischarge()
        {
            var enemy=Enemy(Vector3.right*2);yield return Begin();Time.timeScale=1;var effect=_tower.GetComponent<LightningBranchEffect>();yield return Until(()=>effect.Released);
            int version=enemy.SpawnVersion;enemy.DespawnSilently();var replacement=Enemy(Vector3.right*2);Assert.That(replacement,Is.SameAs(enemy));Assert.That(replacement.SpawnVersion,Is.GreaterThan(version));int health=replacement.Health;
            yield return new WaitForSeconds(.25f);Assert.That(replacement.Health,Is.EqualTo(health));Assert.That(effect.HitCount,Is.Zero);
        }
        [UnityTest]public IEnumerator SellingDuringChargeRemovesCloudAndNeverDealsDelayedDamage()
        {
            var enemy=Enemy(Vector3.right*2);yield return Begin();var effect=_tower.GetComponent<LightningBranchEffect>();var root=effect.VisualRoot;int health=enemy.Health;
            _battle.SelectPad(_tower.PadIndex);Assert.That(_battle.TrySellSelected(),Is.True);yield return null;yield return null;
            Assert.That(root==null,Is.True);yield return new WaitForSeconds(.5f);Assert.That(enemy.Health,Is.EqualTo(health));
        }
        [UnityTest]public IEnumerator EndingWaveClearsTheStormAndDoesNotCarryPendingDamage()
        {
            var enemy=Enemy(Vector3.right*2);yield return Begin();var effect=_tower.GetComponent<LightningBranchEffect>();int health=enemy.Health;
            _battle.CompleteWave(0);yield return null;Assert.That(effect.Visible,Is.False);yield return new WaitForSeconds(.2f);Assert.That(enemy.Health,Is.EqualTo(health));
        }
    }
}
