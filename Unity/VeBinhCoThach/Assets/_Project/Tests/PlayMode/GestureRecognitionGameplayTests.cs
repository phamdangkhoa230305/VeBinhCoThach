using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Tests
{
    public sealed class GestureRecognitionGameplayTests
    {
        private BattleSession _battle;private GestureSpellPanel _panel;private SelectedPlayerSpells _spells;
        private readonly List<string> _requests=new List<string>();
        private sealed class MemoryStore:ICampaignStore
        {public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};public void Save(CampaignProgress value){Assert.Fail("Recognition must not write campaign progress.");}}
        private sealed class DelayedTestRecognizer:IGestureRecognizer
        {
            public string Label="barrier",Error;public float Confidence=.99f;public bool WrongId,Release=true;public int Calls;
            public Action<PredictionResponse> Callback;public string Request;
            public IEnumerator Recognize(byte[] png,string request,Action<PredictionResponse> success,Action<string> error)
            {
                Calls++;Request=request;Callback=success;yield return null;
                while(!Release)yield return null;
                if(Error!=null)error(Error);else success(Response());
            }
            public PredictionResponse Response()=>new PredictionResponse{requestId=WrongId?Guid.NewGuid().ToString():Request,label=Label,confidence=Confidence,accepted=Confidence>=.55f,confidenceThreshold=.55f,modelVersion="gesture-quickdraw-zigzag-3class-v1"};
            public void Cancel(){}public void Dispose(){}
        }
        private IEnumerator Load(string scene="ForestBattle")
        {
            yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;
            _battle=UnityEngine.Object.FindAnyObjectByType<BattleSession>();_battle.UseProgressStore(new MemoryStore());_battle.Waves.enabled=false;
            _panel=UnityEngine.Object.FindAnyObjectByType<BattleDeploymentDock>().GesturePanel;_spells=_battle.GetComponent<SelectedPlayerSpells>();
            Canvas.ForceUpdateCanvases();_battle.StartNextWave();
        }
        [UnitySetUp] public IEnumerator Setup(){Time.timeScale=1;CampaignLoadout.Reset();yield return Load();}
        [UnityTearDown] public IEnumerator Teardown(){Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;}
        private void Draw(string symbol)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)_panel.Drawing.transform;var points=new List<Vector2>();
            if(symbol=="triangle")points.AddRange(new[]{new Vector2(.25f,.22f),new Vector2(.5f,.8f),new Vector2(.75f,.22f),new Vector2(.25f,.22f)});
            else if(symbol=="zigzag")points.AddRange(new[]{new Vector2(.2f,.8f),new Vector2(.8f,.8f),new Vector2(.2f,.5f),new Vector2(.8f,.5f),new Vector2(.2f,.2f)});
            else for(int i=0;i<=64;i++){float a=i*Mathf.PI*2/64;points.Add(new Vector2(.5f+Mathf.Cos(a)*.22f,.5f+Mathf.Sin(a)*.22f*512/336));}
            var pointer=new PointerEventData(EventSystem.current){pointerId=7,button=PointerEventData.InputButton.Left};
            for(int i=0;i<points.Count;i++)
            {
                var p=points[i];pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(new Vector3(rect.rect.xMin+p.x*rect.rect.width,rect.rect.yMin+p.y*rect.rect.height,0)));
                if(i==0)_panel.Drawing.OnPointerDown(pointer);else _panel.Drawing.OnDrag(pointer);
            }
            _panel.Drawing.OnPointerUp(pointer);Assert.That(_panel.Drawing.StrokeCount,Is.EqualTo(1));
        }
        private IEnumerator WaitForResponse()
        {float until=Time.realtimeSinceStartup+16;while((_panel.Pending||_panel.RecognitionScheduled)&&Time.realtimeSinceStartup<until)yield return null;Assert.That(_panel.Pending||_panel.RecognitionScheduled,Is.False,"Automatic recognition timed out; service must be started for real integration tests.");}
        private IEnumerator WaitForRequestStarted(DelayedTestRecognizer fake,int calls)
        {float until=Time.realtimeSinceStartup+3;while(fake.Calls<calls&&Time.realtimeSinceStartup<until)yield return null;Assert.That(fake.Calls,Is.EqualTo(calls));}
        private PointerEventData Stroke(Vector2[] points,bool finish=true)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)_panel.Drawing.transform;
            var pointer=new PointerEventData(EventSystem.current){pointerId=7,button=PointerEventData.InputButton.Left};
            for(int i=0;i<points.Length;i++)
            {
                var p=points[i];pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(new Vector3(rect.rect.xMin+p.x*rect.rect.width,rect.rect.yMin+p.y*rect.rect.height,0)));
                if(i==0)_panel.Drawing.OnPointerDown(pointer);else _panel.Drawing.OnDrag(pointer);
            }
            if(finish)_panel.Drawing.OnPointerUp(pointer);return pointer;
        }
        private static void Capture(string name)
        {Type.GetType("VeBinhCoThach.Editor.DeepLearningIntegration, VeBinhCoThach.Editor").GetMethod("Capture").Invoke(null,new object[]{"auto-"+name});}
        [UnityTest] public IEnumerator RealModelCastsAllThreeSpellsAndRestoresSpeed()
        {
            _battle.ToggleSpeed();string[] symbols={"triangle","zigzag","circle"};
            for(int id=0;id<3;id++)
            {
                _battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);_panel.Open();Draw(symbols[id]);
                var rect=(RectTransform)_panel.Drawing.transform;Assert.That(rect.rect.width/rect.rect.height,Is.EqualTo(512f/336).Within(.001f));
                if(id==0){yield return null;Capture("gesture-drawing-ready");}
                yield return WaitForResponse();_requests.Add(_panel.LastRequestId);
                Assert.That(_panel.IsOpen,Is.False,_panel.StatusMessage);Assert.That(_panel.LastCastSpell,Is.EqualTo(id));
                Assert.That(_battle.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(2));Assert.That(_spells.Remaining(id),Is.GreaterThan(0));
                yield return new WaitForSeconds(.35f);Capture("gesture-cast-"+id);
            }
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../evidence/DeepLearning-2026-11-30"));
            File.WriteAllText(Path.Combine(folder,"auto-unity-real-request-ids.json"),"[\""+string.Join("\",\"",_requests)+"\"]");
        }
        [UnityTest] public IEnumerator RealModelWorksOnOtherThreeMaps()
        {
            foreach(string scene in new[]{"IceBattle","SwampBattle","FortressBattle"})
            {yield return Load(scene);_panel.Open();Draw("circle");yield return WaitForResponse();Assert.That(_panel.LastCastSpell,Is.EqualTo(2),scene+": "+_panel.StatusMessage);Assert.That(_spells.BarrierCharges,Is.EqualTo(2));}
        }
        [UnityTest] public IEnumerator FramedDrawingCloseIsReadableTouchableAndRestoresBattle()
        {
            _panel.Open();yield return null;Canvas.ForceUpdateCanvases();
            var close=GameObject.Find("Close drawing").GetComponent<Button>();
            Assert.That(close.targetGraphic,Is.TypeOf<BattleHudShape>());
            var plate=(BattleHudShape)close.targetGraphic;Assert.That(plate.Border.a,Is.GreaterThan(.9f));
            Assert.That(close.transform.Find("Drawing close cross").GetComponent<BattleHudShape>().Stroke,Is.GreaterThanOrEqualTo(2));
            var rect=(RectTransform)close.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0));Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(close.gameObject));
            ExecuteEvents.Execute(close.gameObject,pointer,ExecuteEvents.pointerClickHandler);yield return null;
            Assert.That(_panel.IsOpen,Is.False);Assert.That(_battle.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator BlankDrawingDoesNotSendOrConsumeCooldown()
        {
            var fake=new DelayedTestRecognizer();_panel.UseRecognizer(fake);_panel.Open();yield return new WaitForSecondsRealtime(.8f);
            Assert.That(fake.Calls,Is.Zero);Assert.That(_panel.StatusMessage,Does.Contain("Vẽ"));Assert.That(_panel.IsOpen,Is.True);Assert.That(_spells.Remaining(2),Is.Zero);
        }
        [UnityTest] public IEnumerator RealTransportUnavailableKeepsInkAndDoesNotCast()
        {
            _panel.UseRecognizer(new HttpGestureRecognizer("http://127.0.0.1:18802",true));
            _panel.Open();Draw("circle");int count=_panel.Drawing.PointCount;yield return WaitForResponse();
            Assert.That(_panel.StatusMessage,Does.Contain("Không kết nối"));Assert.That(_panel.IsOpen,Is.True);
            Assert.That(_panel.Drawing.PointCount,Is.EqualTo(count));Assert.That(_spells.Remaining(2),Is.Zero);Assert.That(_battle.Paused,Is.True);
        }
        [UnityTest] public IEnumerator PreparationDoesNotConsumeRecognizedSpell()
        {
            _battle.CompleteWave(0);Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Preparation));
            _panel.UseRecognizer(new DelayedTestRecognizer());_panel.Open();Draw("circle");yield return WaitForResponse();
            Assert.That(_panel.IsOpen,Is.True);Assert.That(_panel.StatusMessage,Does.Contain("đợt quái"));Assert.That(_spells.Remaining(2),Is.Zero);
        }
        [UnityTest] public IEnumerator RejectionNetworkFailureAndWrongRequestKeepInkAndPause()
        {
            foreach(string failure in new[]{"confidence","network","request"})
            {
                var fake=new DelayedTestRecognizer{Confidence=failure=="confidence"?.4f:.99f,Error=failure=="network"?"Không kết nối được dịch vụ nhận diện. Vui lòng thử lại.":null,WrongId=failure=="request"};
                _panel.UseRecognizer(fake);_panel.Open();Draw("circle");int count=_panel.Drawing.PointCount;yield return WaitForResponse();
                Assert.That(_panel.IsOpen,Is.True);Assert.That(_battle.Paused,Is.True);Assert.That(_panel.Drawing.PointCount,Is.EqualTo(count));Assert.That(_spells.Remaining(2),Is.Zero);
                if(failure=="confidence"){Assert.That(_panel.StatusMessage,Is.EqualTo(GesturePredictionPolicy.InvalidMessage));Capture("gesture-low-confidence");}
                _panel.Close();
            }
        }
        [UnityTest] public IEnumerator SingleAutomaticRequestAndLateResponsesCannotCastAfterClearOrClose()
        {
            var fake=new DelayedTestRecognizer{Release=false};_panel.UseRecognizer(fake);_panel.Open();Draw("circle");yield return WaitForRequestStarted(fake,1);yield return new WaitForSecondsRealtime(.8f);
            Assert.That(fake.Calls,Is.EqualTo(1));var callback=fake.Callback;var response=fake.Response();_panel.Clear();callback(response);yield return null;
            Assert.That(_panel.Pending,Is.False);Assert.That(_panel.Drawing.PointCount,Is.Zero);Assert.That(_spells.Remaining(2),Is.Zero);
            Draw("circle");yield return WaitForRequestStarted(fake,2);callback=fake.Callback;response=fake.Response();_panel.Close();callback(response);yield return null;
            Assert.That(_spells.Remaining(2),Is.Zero);Assert.That(_battle.Paused,Is.False);
        }
        [UnityTest] public IEnumerator CooldownAndMissingTargetDoNotConsumeOtherSpells()
        {
            var fake=new DelayedTestRecognizer();_panel.UseRecognizer(fake);_panel.Open();Draw("circle");yield return WaitForResponse();
            Assert.That(_spells.Remaining(2),Is.GreaterThan(0));_panel.Open();Draw("circle");float cooldown=_spells.Remaining(2);yield return WaitForResponse();
            Assert.That(_panel.IsOpen,Is.True);Assert.That(_panel.StatusMessage,Does.Contain("hồi chiêu"));Assert.That(_spells.Remaining(2),Is.EqualTo(cooldown).Within(.01f));_panel.Close();
            fake.Label="meteor";_panel.Open();Draw("triangle");yield return WaitForResponse();
            Assert.That(_panel.IsOpen,Is.True);Assert.That(_panel.StatusMessage,Does.Contain("Chưa có kẻ địch"));Assert.That(_spells.Remaining(0),Is.Zero);
        }
        [UnityTest] public IEnumerator EndBattleAndBackgroundCancelInFlightRecognition()
        {
            var fake=new DelayedTestRecognizer{Release=false};_panel.UseRecognizer(fake);_panel.Open();Draw("circle");yield return WaitForRequestStarted(fake,1);
            var callback=fake.Callback;var response=fake.Response();_panel.SendMessage("OnApplicationPause",true);callback(response);yield return null;
            Assert.That(_panel.Pending,Is.False);Assert.That(_spells.Remaining(2),Is.Zero);
            Draw("circle");yield return WaitForRequestStarted(fake,2);callback=fake.Callback;response=fake.Response();
            while(_battle.CastleHealth>0){var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);_battle.EnemyEscaped(enemy);enemy.DespawnSilently();}
            callback(response);yield return null;Assert.That(_panel.IsOpen,Is.False);Assert.That(_spells.Remaining(2),Is.Zero);Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));
        }
        [UnityTest] public IEnumerator NoRecognitionButtonAndHeldStrokeDoesNotCastUntilLifted()
        {
            var fake=new DelayedTestRecognizer();_panel.UseRecognizer(fake);_panel.Open();
            Assert.That(_panel.GetComponentsInChildren<Button>(true).Any(b=>b.name=="Recognize drawing"),Is.False);
            var pointer=Stroke(new[]{new Vector2(.2f,.2f),new Vector2(.8f,.8f)},false);
            yield return new WaitForSecondsRealtime(.9f);
            Assert.That(fake.Calls,Is.Zero);Assert.That(_panel.IsOpen,Is.True);Assert.That(_panel.Drawing.IsDrawing,Is.True);
            _panel.Drawing.OnPointerUp(pointer);yield return WaitForResponse();
            Assert.That(fake.Calls,Is.EqualTo(1));Assert.That(_panel.LastCastSpell,Is.EqualTo(2));Assert.That(_panel.IsOpen,Is.False);
        }
        [UnityTest] public IEnumerator RapidMultipleStrokesAreRecognizedOnceAsOneDrawing()
        {
            var fake=new DelayedTestRecognizer();_panel.UseRecognizer(fake);_panel.Open();
            Stroke(new[]{new Vector2(.2f,.2f),new Vector2(.5f,.8f)});yield return new WaitForSecondsRealtime(.15f);
            Stroke(new[]{new Vector2(.5f,.8f),new Vector2(.8f,.2f)});yield return new WaitForSecondsRealtime(.15f);
            Stroke(new[]{new Vector2(.8f,.2f),new Vector2(.2f,.2f)});
            Assert.That(fake.Calls,Is.Zero);Assert.That(_panel.Drawing.StrokeCount,Is.EqualTo(3));Assert.That(_panel.RecognitionScheduled,Is.True);
            yield return WaitForResponse();Assert.That(fake.Calls,Is.EqualTo(1),"status="+_panel.StatusMessage+"; open="+_panel.IsOpen+"; drawing="+_panel.Drawing.IsDrawing+"; phase="+_battle.Phase+"; focused="+Application.isFocused);Assert.That(_panel.LastCastSpell,Is.EqualTo(2));
        }
        [UnityTest] public IEnumerator InvalidAttemptWaitsForFreshDrawingThenAutomaticallyCasts()
        {
            var fake=new DelayedTestRecognizer{Confidence=.4f};_panel.UseRecognizer(fake);_panel.Open();Draw("triangle");yield return WaitForResponse();
            Assert.That(_panel.StatusMessage,Is.EqualTo(GesturePredictionPolicy.InvalidMessage));Assert.That(_panel.IsOpen,Is.True);
            yield return new WaitForSecondsRealtime(.8f);Assert.That(fake.Calls,Is.EqualTo(1),"No automatic retry loop on the rejected image.");
            fake.Confidence=.99f;Draw("zigzag");Assert.That(_panel.Drawing.PointCount,Is.EqualTo(5),"New attempt replaces the rejected ink.");
            yield return WaitForResponse();Assert.That(fake.Calls,Is.EqualTo(2));Assert.That(_panel.LastCastSpell,Is.EqualTo(2));Assert.That(_panel.IsOpen,Is.False);
        }
        [UnityTest] public IEnumerator ClearCloseAndBackgroundCancelQueuedRecognition()
        {
            var fake=new DelayedTestRecognizer();_panel.UseRecognizer(fake);_panel.Open();Draw("circle");_panel.Clear();
            yield return new WaitForSecondsRealtime(.8f);Assert.That(fake.Calls,Is.Zero);
            Draw("circle");_panel.Close();yield return new WaitForSecondsRealtime(.8f);Assert.That(fake.Calls,Is.Zero);
            _panel.Open();Draw("circle");_panel.SendMessage("OnApplicationPause",true);
            yield return new WaitForSecondsRealtime(.8f);Assert.That(fake.Calls,Is.Zero);Assert.That(_spells.Remaining(2),Is.Zero);
        }
        [UnityTest] public IEnumerator NewStrokeCancelsInFlightResultWithoutDiscardingUnfinishedInk()
        {
            _battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);
            var fake=new DelayedTestRecognizer{Label="meteor",Release=false};_panel.UseRecognizer(fake);_panel.Open();Draw("circle");yield return WaitForRequestStarted(fake,1);
            var oldCallback=fake.Callback;var oldResponse=fake.Response();
            var pointer=Stroke(new[]{new Vector2(.2f,.2f),new Vector2(.8f,.8f)},false);
            oldCallback(oldResponse);yield return new WaitForSecondsRealtime(.8f);
            Assert.That(_panel.Drawing.StrokeCount,Is.EqualTo(2));Assert.That(_panel.Pending,Is.False);Assert.That(_spells.Remaining(0),Is.Zero);
            fake.Label="barrier";_panel.Drawing.OnPointerUp(pointer);yield return WaitForRequestStarted(fake,2);
            fake.Release=true;yield return WaitForResponse();Assert.That(_panel.LastCastSpell,Is.EqualTo(2));Assert.That(_spells.Remaining(0),Is.Zero);
        }
    }
}
