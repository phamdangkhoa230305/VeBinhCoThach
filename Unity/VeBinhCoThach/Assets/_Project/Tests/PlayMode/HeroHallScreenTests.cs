using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Tests
{
    public sealed class HeroHallScreenTests
    {
        private CastleHubScreen _hub;
        private HeroHallScreen _hall;
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;yield return SceneManager.LoadSceneAsync("CastleHub");yield return null;yield return null;
            _hub=Object.FindAnyObjectByType<CastleHubScreen>();_hub.OpenCollection(CastleRoom.Heroes);
            _hall=Object.FindAnyObjectByType<HeroHallScreen>();yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(GameAudio.Current!=null&&GameAudio.Current.SettingsOpen)Object.FindAnyObjectByType<AudioSettingsPanel>().Close();
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
        }
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();
            var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0),name);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),name+" covered");
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTest] public IEnumerator EveryHeroAndRankUsesBattleStatsAndReadableVietnamese()
        {
            int[,] damage={{18,29,46},{88,141,211},{30,52,86},{44,66,100}};
            for(int hero=0;hero<4;hero++)
            {
                Click("Hall choose hero "+hero);
                for(int stars=1;stars<=3;stars++)
                {
                    Click("Hall stars "+stars);yield return null;
                    Assert.That(_hall.Arena.Tower.Tier,Is.EqualTo(stars-1));
                    Assert.That(GameObject.Find("Skill stat value 0").GetComponent<Text>().text,Does.StartWith(damage[hero,stars-1]+" /"));
                    Assert.That(_hall.Arena.Texture.width,Is.GreaterThanOrEqualTo(1200));
                    foreach(var text in _hall.GetComponentsInChildren<Text>())
                    {
                        foreach(char ch in text.text)if(!char.IsControl(ch))Assert.That(text.font.HasCharacter(ch),Is.True,text.name+" missing "+ch);
                        Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+2),text.name+" clips "+text.text);
                    }
                }
            }
        }
        private IEnumerator Cast(int hero)
        {
            string before=JsonUtility.ToJson(new LocalCampaignStore().Load());int loadout=CampaignLoadout.ConfirmedLevel;
            _hall.SelectHero(hero);_hall.SelectStars(3);Click("View hero skill");
            var tower=_hall.Arena.Tower;float deadline=Time.realtimeSinceStartup+10;
            while(_hall.Arena.Playing&&Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(_hall.Arena.Playing,Is.False,"Skill did not finish");
            Assert.That(tower.SkillCasts,Is.EqualTo(1));Assert.That(tower.SkillShotsFired,Is.GreaterThan(0));
            Assert.That(tower.NormalShotsFired,Is.Zero,"Gallery must not continue into ordinary combat");
            bool hit=false;foreach(var enemy in _hall.Arena.Sandbox.Spawner.ActiveEnemies)if(enemy.Health<enemy.MaximumHealth)hit=true;
            Assert.That(hit,Is.True,"Real skill must hit sandbox targets");
            if(hero==2)Assert.That(tower.GetComponentInChildren<FrostBlizzardEffect>(),Is.Not.Null);
            if(hero==3)Assert.That(tower.GetComponentInChildren<LightningBranchEffect>(),Is.Not.Null);
            Assert.That(JsonUtility.ToJson(new LocalCampaignStore().Load()),Is.EqualTo(before));Assert.That(CampaignLoadout.ConfirmedLevel,Is.EqualTo(loadout));
        }
        [UnityTest] public IEnumerator ArcherUsesActualSkillAndProjectiles(){yield return Cast(0);}
        [UnityTest] public IEnumerator FireUsesActualSkillAndProjectiles(){yield return Cast(1);}
        [UnityTest] public IEnumerator FrostUsesActualBlizzard(){yield return Cast(2);}
        [UnityTest] public IEnumerator LightningUsesActualBranchingCloud(){yield return Cast(3);}
        [UnityTest] public IEnumerator ChangingHeroClearsOldActorsAndSettingsStayOutsideBattle()
        {
            for(int i=0;i<12;i++){_hall.SelectHero(i%4);_hall.ToggleSkill();yield return null;}
            _hall.SelectHero(1);yield return null;
            Assert.That(Object.FindObjectsByType<DefenderTower>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            Assert.That(_hall.Arena.Tower.Kind,Is.EqualTo(DefenderKind.Fire));
            Click("Open audio settings");yield return null;
            Assert.That(GameAudio.Current.SettingsOpen,Is.True);
            Assert.That(GameObject.Find("Confirm audio settings"),Is.Null,"Hall settings must not offer battle navigation");
            Object.FindAnyObjectByType<AudioSettingsPanel>().Close();Assert.That(_hub.Room,Is.EqualTo(CastleRoom.Heroes));
            Click("Back from castle");yield return null;yield return null;
            Assert.That(_hub.Room,Is.EqualTo(CastleRoom.Hall));
            Assert.That(Object.FindAnyObjectByType<BattleSession>(),Is.Null);Assert.That(_hall.Arena.Texture,Is.Null);
        }
    }
}
