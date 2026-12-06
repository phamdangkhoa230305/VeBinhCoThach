using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class WholeMapSpellsGameplayTests
    {
        private BattleSession _battle;
        private string _settings;
        private sealed class MemoryProgress:ICampaignStore
        {public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};public void Save(CampaignProgress progress){}}
        private IEnumerator Load(string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);yield return null;
            _battle=Object.FindAnyObjectByType<BattleSession>();_battle.UseProgressStore(new MemoryProgress());
            _battle.Waves.enabled=false;_settings=JsonUtility.ToJson(_battle.Settings);_battle.StartNextWave();
        }
        [UnitySetUp] public IEnumerator Setup(){Time.timeScale=1;yield return Load("ForestBattle");}
        [UnityTearDown] public IEnumerator Cleanup()
        {Time.timeScale=1;Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settings));yield return SceneManager.LoadSceneAsync("MainMenu");}
        private EnemyAgent Spawn(int index,float fraction=0,int route=0)
        {
            var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[index],100,route);
            float distance=_battle.Routes[route].Length*fraction;
            typeof(EnemyAgent).GetField("_distance",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(enemy,distance);
            enemy.transform.position=_battle.Routes[route].PositionAt(distance);return enemy;
        }
        private int Effects(string id)=>Object.FindObjectsByType<SpriteAnimationPlayer>(FindObjectsSortMode.None).Count(p=>p.Clip!=null&&p.Clip.Id==id);
        [UnityTest] public IEnumerator MeteorHitsEveryCurrentEnemyOnceAcrossAllFourMaps()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                if(scene!="ForestBattle")yield return Load(scene);
                var enemies=Enumerable.Range(0,12).Select(i=>Spawn(i%_battle.Settings.Enemies.Length,.05f+.55f*(i/2)/5f,i%_battle.Routes.Length)).ToArray();
                foreach(var enemy in enemies)enemy.Freeze(5);
                int[] health=enemies.Select(e=>e.Health).ToArray();
                var spells=_battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(0),Is.True);
                Assert.That(spells.LastCastTargetCount,Is.EqualTo(12));Assert.That(Effects("spell_meteor"),Is.EqualTo(12));
                var late=Spawn(0);late.Freeze(5);int lateHealth=late.Health;
                yield return new WaitForSeconds(1.25f);
                for(int i=0;i<enemies.Length;i++)
                {
                    int damage=Mathf.Max(1,Mathf.RoundToInt(160*(1-enemies[i].Stats.ArmorReduction*.7f)));
                    Assert.That(enemies[i].Health,Is.EqualTo(health[i]-damage),scene+" enemy "+i);
                }
                Assert.That(late.Health,Is.EqualTo(lateHealth));
                Assert.That(JsonUtility.ToJson(_battle.Settings),Is.EqualTo(_settings));
            }
        }
        [UnityTest] public IEnumerator WindLiftsAllTypesWithoutStretchingAndPauseStopsFlight()
        {
            var enemies=Enumerable.Range(0,_battle.Settings.Enemies.Length).Select(i=>Spawn(i,.1f+i*.06f)).ToArray();
            var positions=enemies.Select(e=>e.transform.position).ToArray();
            var scales=enemies.Select(e=>e.GetComponent<BattleActorView>().Renderer.transform.lossyScale).ToArray();
            var spells=_battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(1),Is.True);
            Assert.That(spells.LastCastTargetCount,Is.EqualTo(enemies.Length));Assert.That(Effects("spell_wind"),Is.EqualTo(enemies.Length));
            yield return new WaitForSeconds(.55f);
            for(int i=0;i<enemies.Length;i++)
            {
                Assert.That(enemies[i].Airborne,Is.True);Assert.That(enemies[i].AirborneHeight,Is.GreaterThan(.15f));
                Assert.That(enemies[i].transform.position,Is.EqualTo(positions[i]));
                Assert.That(enemies[i].GetComponent<BattleActorView>().Renderer.transform.lossyScale,Is.EqualTo(scales[i]));
            }
            float height=enemies[0].AirborneHeight;_battle.TogglePause();yield return new WaitForSecondsRealtime(.15f);
            Assert.That(enemies[0].AirborneHeight,Is.EqualTo(height));_battle.TogglePause();
            yield return new WaitForSeconds(1.15f);
            foreach(var enemy in enemies){Assert.That(enemy.Airborne,Is.False);Assert.That(enemy.AirborneHeight,Is.Zero);Assert.That(enemy.GetComponent<BattleActorView>().Renderer.transform.localPosition,Is.EqualTo(Vector3.zero));}
            Assert.That(enemies[0].transform.position,Is.Not.EqualTo(positions[0]));
        }
        [UnityTest] public IEnumerator KnockupCoexistsWithFreezeAndPoolReuseResetsVisuals()
        {
            var enemy=Spawn(0);enemy.Freeze(3);enemy.KnockUp(.5f,1);
            yield return new WaitForSeconds(.45f);Assert.That(enemy.AirborneHeight,Is.GreaterThan(.5f));
            yield return new WaitForSeconds(.4f);Assert.That(enemy.Frozen,Is.True);Assert.That(enemy.Airborne,Is.False);
            Assert.That(enemy.GetComponent<BattleActorView>().SelectedPlayer.Speed,Is.Zero);
            enemy.KnockUp(1,1);yield return new WaitForSeconds(.5f);enemy.DespawnSilently();
            var reused=Spawn(0);Assert.That(reused,Is.SameAs(enemy));Assert.That(reused.AirborneHeight,Is.Zero);Assert.That(reused.Frozen,Is.False);
            Assert.That(reused.GetComponent<BattleActorView>().Renderer.transform.localPosition,Is.EqualTo(Vector3.zero));
        }
        [UnityTest] public IEnumerator DelayedMeteorDoesNotHitARecycledEnemy()
        {
            var enemy=Spawn(0);var spells=_battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.Cast(0),Is.True);
            enemy.DespawnSilently();var reused=Spawn(0);Assert.That(reused,Is.SameAs(enemy));int health=reused.Health;
            yield return new WaitForSeconds(1.3f);Assert.That(reused.Health,Is.EqualTo(health));
        }
        [UnityTest] public IEnumerator EmptyMapRejectsOffensiveSpellsWithoutCooldownButAllowsBarrier()
        {
            var spells=_battle.GetComponent<SelectedPlayerSpells>();Assert.That(spells.HasTargets,Is.False);
            Assert.That(spells.Cast(0),Is.False);Assert.That(spells.Cast(1),Is.False);
            Assert.That(spells.Remaining(0),Is.Zero);Assert.That(spells.Remaining(1),Is.Zero);Assert.That(spells.Cast(2),Is.True);
            yield return null;
        }
        [UnityTest] public IEnumerator SpellWheelShowsIndependentCooldownsPausesAndClearsWhenReady()
        {
            var spells=_battle.GetComponent<SelectedPlayerSpells>();var dock=Object.FindAnyObjectByType<BattleDeploymentDock>();
            yield return null;
            for(int i=0;i<3;i++)Assert.That(dock.SpellCooldownLabel(i).transform.parent.gameObject.activeSelf,Is.False);
            Spawn(0).Freeze(120);
            for(int i=0;i<3;i++)Assert.That(spells.Cast(i),Is.True);
            yield return null;
            int[] expected={35,25,40};
            for(int i=0;i<3;i++)
            {
                var text=dock.SpellCooldownLabel(i);
                Assert.That(text.text,Is.EqualTo(expected[i]+"s"));
                Assert.That(text.transform.parent.gameObject.activeSelf,Is.True);
                Assert.That(text.raycastTarget,Is.False);Assert.That(text.preferredWidth,Is.LessThanOrEqualTo(text.rectTransform.rect.width+1));
                var badge=(RectTransform)text.transform.parent;var wheel=(RectTransform)badge.parent;var corners=new Vector3[4];badge.GetWorldCorners(corners);
                foreach(var corner in corners)Assert.That(Vector2.Distance(wheel.rect.center,wheel.InverseTransformPoint(corner)),Is.LessThanOrEqualTo(wheel.rect.width*.5f),"Timer outside wheel");
            }
            _battle.TogglePause();float remaining=spells.Remaining(2);string before=dock.SpellCooldownLabel(2).text;
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(spells.Remaining(2),Is.EqualTo(remaining).Within(.01f));Assert.That(dock.SpellCooldownLabel(2).text,Is.EqualTo(before));
            _battle.TogglePause();_battle.ToggleSpeed();
            yield return new WaitForSecondsRealtime(.65f);
            Assert.That(remaining-spells.Remaining(2),Is.GreaterThan(1));
            // Speed up the test's simulation; this does not change the configured 35/25/40 second cooldowns.
            Time.timeScale=50;yield return new WaitForSeconds(41);yield return null;
            for(int i=0;i<3;i++){Assert.That(spells.Remaining(i),Is.Zero);Assert.That(dock.SpellCooldownLabel(i).transform.parent.gameObject.activeSelf,Is.False);}
            Assert.That(spells.Cast(2),Is.True);yield return null;
            Assert.That(dock.SpellCooldownLabel(2).transform.parent.gameObject.activeSelf,Is.True,"Cooldown restarts on reuse");
        }
        [UnityTest] public IEnumerator SpellCooldownDisplayIsAvailableOnEveryMapWithoutStartingOnFailedCasts()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                if(scene!="ForestBattle")yield return Load(scene);yield return null;
                var spells=_battle.GetComponent<SelectedPlayerSpells>();var dock=Object.FindAnyObjectByType<BattleDeploymentDock>();
                Assert.That(spells.Cast(0),Is.False);Assert.That(spells.Cast(1),Is.False);Assert.That(spells.Cast(2),Is.True);yield return null;
                Assert.That(dock.SpellCooldownLabel(0).transform.parent.gameObject.activeSelf,Is.False);
                Assert.That(dock.SpellCooldownLabel(1).transform.parent.gameObject.activeSelf,Is.False);
                Assert.That(dock.SpellCooldownLabel(2).text,Is.EqualTo("40s"));
            }
        }
        [UnityTest] public IEnumerator DeathDuringFlightFallsAndNeverLeavesOffsetOnReuse()
        {
            var enemy=Spawn(0);enemy.KnockUp(1.3f,1.3f);yield return new WaitForSeconds(.7f);
            float height=enemy.AirborneHeight;Assert.That(height,Is.GreaterThan(.5f));enemy.TakeDamage(enemy.Health*3);
            yield return new WaitForSeconds(.15f);Assert.That(enemy.AirborneHeight,Is.LessThan(height));
            yield return new WaitForSeconds(.5f);Assert.That(enemy.gameObject.activeSelf,Is.False);
            var reused=Spawn(0);Assert.That(reused.AirborneHeight,Is.Zero);
        }
    }
}
