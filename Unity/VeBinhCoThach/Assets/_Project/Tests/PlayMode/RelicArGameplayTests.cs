using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using VeBinhCoThach.Audio;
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
        {Time.timeScale=1;if(GameAudio.Current!=null&&GameAudio.Current.SettingsOpen)Object.FindAnyObjectByType<AudioSettingsPanel>().Close();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}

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
        [UnityTest] public IEnumerator ApprovedArLayoutHasOneSettingsEntryAndCentredScanBelowRelics()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            var store=new MemoryStore{Data=new CampaignProgress{forestRelic=true,iceRelic=true,swampRelic=true,fortressRelic=true}};
            screen.UseProgressStore(store);screen.SendMessage("OnApplicationFocus",true);yield return null;
            Canvas.ForceUpdateCanvases();
            int settings=0;foreach(var b in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))if(b.name=="Open audio settings")settings++;
            Assert.That(settings,Is.EqualTo(1),"Duplicate legacy settings access");
            foreach(string name in new[]{"Return from relic AR","Open audio settings","Retry relic AR"})
                Assert.That(GameObject.Find(name).GetComponent<Button>().targetGraphic,Is.TypeOf<BattleHudShape>());
            Assert.That(GameObject.Find("Retry label").GetComponent<Text>().text,Is.EqualTo("Quét"));
            var scan=(RectTransform)GameObject.Find("Retry relic AR").transform;
            var dock=(RectTransform)GameObject.Find("AR relic dock").transform;
            var corners=new Vector3[4];dock.GetWorldCorners(corners);
            Vector3 scanCentre=scan.TransformPoint(scan.rect.center),dockCentre=dock.TransformPoint(dock.rect.center);
            Assert.That(Mathf.Abs(scanCentre.x-dockCentre.x),Is.LessThan(.01f));
            var scanCorners=new Vector3[4];scan.GetWorldCorners(scanCorners);
            Assert.That(scanCorners[1].y,Is.LessThan(corners[0].y),"Scan must sit below the list");
            for(int i=0;i<4;i++)
            {
                Click("Select AR relic "+i);
                Assert.That(screen.Model.Selected,Is.EqualTo(i));
                Assert.That(GameObject.Find("AR relic title").GetComponent<Text>().text,Is.EqualTo(RelicArInfo.Name(i)));
                foreach(var label in screen.GetComponentsInChildren<Text>())
                {
                    foreach(char c in label.text)if(!char.IsControl(c))Assert.That(label.font.HasCharacter(c),Is.True,label.name+" missing "+c);
                    Assert.That(label.preferredHeight,Is.LessThanOrEqualTo(label.rectTransform.rect.height+2),label.name+" clips");
                }
            }
            Click("Retry relic AR");yield return null;
            Assert.That(screen.Model.Mode,Is.EqualTo(RelicArMode.EditorUnavailable));
            Assert.That(screen.Visual.Visible,Is.False);Assert.That(store.Writes,Is.Zero);
        }
        [UnityTest] public IEnumerator ArSettingsUsesTheSharedAudioControlsAndReturnsToSameRelic()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            screen.UseProgressStore(new MemoryStore{Data=new CampaignProgress{forestRelic=true,iceRelic=true}});
            screen.SendMessage("OnApplicationFocus",true);screen.SelectRelic(1);yield return null;
            Click("Open audio settings");yield return null;
            var panel=Object.FindAnyObjectByType<AudioSettingsPanel>();
            Assert.That(panel.IsOpen,Is.True);Assert.That(panel.GetComponentsInChildren<Slider>().Length,Is.EqualTo(3));
            Assert.That(panel.GetComponentsInChildren<Toggle>().Length,Is.EqualTo(3));
            panel.Close();yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("RelicAR"));
            Assert.That(screen.Model.Selected,Is.EqualTo(1));Click("Select AR relic 0");
            Assert.That(screen.Model.Selected,Is.Zero);
        }
        [UnityTest] public IEnumerator GalleryFallbackDoesNotCoverCameraOrClaimTrackingAndEmptyCollectionCannotScan()
        {
            yield return SceneManager.LoadSceneAsync("RelicAR");yield return null;
            var screen=Object.FindAnyObjectByType<RelicArScreen>();
            screen.UseProgressStore(new MemoryStore{Data=new CampaignProgress{forestRelic=true}});
            screen.SendMessage("OnApplicationFocus",true);yield return null;
            var fallback=GameObject.Find("AR gallery fallback");var backdrop=GameObject.Find("AR hall backdrop");
            Assert.That(fallback.activeInHierarchy,Is.True);
            Assert.That(GameObject.Find("AR status").GetComponent<Text>().text,Does.Contain("Editor"));
            // Synthetic model state tests UI visibility only, not device tracking.
            screen.Model.SetMode(RelicArMode.Scanning);
            Assert.That(fallback.activeInHierarchy,Is.False);Assert.That(backdrop.activeInHierarchy,Is.False);
            Assert.That(GameObject.Find("Marker scan reticle"),Is.Not.Null);
            Assert.That(screen.Visual.Visible,Is.False);
            screen.Model.SetMode(RelicArMode.PermissionDenied);
            Assert.That(backdrop.activeInHierarchy,Is.True);
            screen.UseProgressStore(new MemoryStore());yield return null;
            Assert.That(fallback.activeInHierarchy,Is.False);
            Assert.That(GameObject.Find("Retry relic AR").GetComponent<Button>().interactable,Is.False);
        }
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();
            Assert.That(button.interactable,Is.True,name+" disabled");var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0),name+" no hit");
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),name+" covered");
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        private static void Capture(string name)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            System.Type.GetType("VeBinhCoThach.Editor.RelicArSetup, VeBinhCoThach.Editor")
                .GetMethod("CaptureCurrent").Invoke(null,new object[]{name});
        }
    }
}
