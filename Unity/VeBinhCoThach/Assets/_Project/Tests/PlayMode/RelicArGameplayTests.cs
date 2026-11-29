using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.AR;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class RelicArGameplayTests
    {
        private sealed class MemoryStore : ICampaignStore
        {
            public CampaignProgress Data=new CampaignProgress();
            public int Writes;
            public CampaignProgress Load()=>Data;
            public void Save(CampaignProgress progress){Writes++;Data=progress;}
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {Time.timeScale=1;yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}

        [UnityTest] public IEnumerator CastleRelicEntryRespectsOwnershipAndHeroRoomHidesArAction()
        {
            yield return SceneManager.LoadSceneAsync("CastleHub");yield return null;
            var hub=Object.FindAnyObjectByType<CastleHubScreen>();
            var store=new MemoryStore();hub.UseProgressStore(store);hub.OpenCollection(CastleRoom.Relics);
            var action=GameObject.Find("Open relic AR").GetComponent<Button>();
            Assert.That(action.interactable,Is.False);
            store.Data.forestRelic=true;hub.UseProgressStore(store);hub.SelectItem(0);
            Assert.That(action.interactable,Is.True);
            Capture("castle-relic-ar");
            hub.OpenCollection(CastleRoom.Heroes);
            Assert.That(action.gameObject.activeInHierarchy,Is.False);Assert.That(store.Writes,Is.Zero);
        }
        [UnityTest] public IEnumerator ArSceneShowsOwnedChoicesAndExplicitEditorLimitationWithoutWritingSave()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            Assert.That(screen,Is.Not.Null);
            var store=new MemoryStore{Data=new CampaignProgress{forestRelic=true,swampRelic=true}};
            screen.UseProgressStore(store);yield return null;
            Assert.That(screen.Model.Mode,Is.EqualTo(RelicArMode.EditorUnavailable));
            var input=GameObject.Find("AR Session").GetComponent("ARInputManager") as Behaviour;
            Assert.That(input,Is.Not.Null);Assert.That(input.enabled,Is.False);
            Assert.That(GameObject.Find("AR Camera").GetComponent("TrackedPoseDriver"),Is.Not.Null);
            Assert.That(screen.Visual.Visible,Is.False);
            Assert.That(GameObject.Find("Select AR relic 0").GetComponent<Button>().interactable,Is.True);
            Assert.That(GameObject.Find("Select AR relic 1").GetComponent<Button>().interactable,Is.False);
            Assert.That(screen.SelectRelic(2),Is.True);Assert.That(screen.SelectRelic(3),Is.False);
            Assert.That(store.Writes,Is.Zero);Assert.That(screen.Model.Selected,Is.EqualTo(2));
            Capture("ar-editor-owned-choices");
        }
        [UnityTest] public IEnumerator PresentationUsesApprovedClipFollowsAnchorAndHidesImmediatelyWithoutAnchor()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            var store=new MemoryStore{Data=new CampaignProgress{forestRelic=true,iceRelic=true,swampRelic=true,fortressRelic=true}};
            screen.UseProgressStore(store);yield return null;
            var anchor=new GameObject("Test pose - not device tracking");
            anchor.transform.position=new Vector3(.2f,.1f,.7f);
            for(int i=0;i<4;i++)
            {
                screen.SelectRelic(i);
                var expected=screen.Assets.Maps[0].SelectedAnimations.Clip("relic_"+RelicArInfo.Id(i));
                Assert.That(screen.Visual.CurrentClip,Is.SameAs(expected));
                screen.Visual.SetMarker(anchor.transform,true);
                Assert.That(screen.Visual.Visible,Is.True);
                Assert.That(Vector3.Distance(screen.Visual.transform.Find("Tracked relic display").position,anchor.transform.position),Is.LessThan(.00001f));
                screen.Visual.SetMarker(anchor.transform,false);Assert.That(screen.Visual.Visible,Is.False);
            }
            Object.Destroy(anchor);yield return null;
            Assert.That(store.Writes,Is.Zero);
        }
        [UnityTest] public IEnumerator PermissionDenialDoesNotAutomaticallyRequestAgainOnFocusReturn()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            screen.UseProgressStore(new MemoryStore{Data=new CampaignProgress{forestRelic=true}});
            screen.Model.SetMode(RelicArMode.PermissionDenied);
            screen.SendMessage("OnApplicationFocus",false);
            screen.SendMessage("OnApplicationFocus",true);yield return null;
            Assert.That(screen.Model.Mode,Is.EqualTo(RelicArMode.PermissionDenied));
            Assert.That(screen.Visual.Visible,Is.False);
        }
        [UnityTest] public IEnumerator ReturnFromArRestoresRelicCollectionAndSelection()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            screen.UseProgressStore(new MemoryStore{Data=new CampaignProgress{forestRelic=true,iceRelic=true}});
            screen.SelectRelic(1);screen.Return();yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("CastleHub"));
            var hub=Object.FindAnyObjectByType<CastleHubScreen>();
            Assert.That(hub.Room,Is.EqualTo(CastleRoom.Relics));Assert.That(hub.SelectedIndex,Is.EqualTo(1));
        }
        private static void Capture(string name)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            System.Type.GetType("VeBinhCoThach.Editor.RelicArSetup, VeBinhCoThach.Editor")
                .GetMethod("CaptureCurrent").Invoke(null,new object[]{name});
        }
    }
}
