using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class BattleCommandHudTests
    {
        private BattleSession _battle;
        private BattleCommandHud _hud;
        private sealed class Progress:ICampaignStore
        {public CampaignProgress Load()=>new CampaignProgress{highestUnlockedLevel=4};public void Save(CampaignProgress p){} }
        private sealed class AudioStore:IAudioSettingsStore
        {public AudioSettingsData Data=new AudioSettingsData();public AudioSettingsData Load()=>Data.Copy();public void Save(AudioSettingsData s)=>Data=s.Copy();}
        private AudioStore _audio;
        private IEnumerator Load(string scene="ForestBattle")
        {yield return SceneManager.LoadSceneAsync(scene);yield return null;yield return null;_battle=Object.FindFirstObjectByType<BattleSession>();_battle.UseProgressStore(new Progress());_hud=Object.FindFirstObjectByType<BattleCommandHud>();Canvas.ForceUpdateCanvases();}
        [UnitySetUp]public IEnumerator Setup(){Time.timeScale=1;CampaignLoadout.Reset();yield return Load();_audio=new AudioStore();GameAudio.Current.UseSettingsStore(_audio);}
        [UnityTearDown]public IEnumerator Cleanup(){if(GameAudio.Current.SettingsOpen)Object.FindFirstObjectByType<AudioSettingsPanel>().Close();Time.timeScale=1;CampaignLoadout.Reset();yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;GameAudio.Current.UseSettingsStore(new JsonAudioSettingsStore());}
        private static T Control<T>(string name)where T:Component=>GameObject.Find(name).GetComponent<T>();
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center)),button=PointerEventData.InputButton.Left};
            var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.Count,Is.GreaterThan(0),button.name);
            Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(button.gameObject),"The intended control must receive the actual pointer.");
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTest]public IEnumerator AllFourMapsHaveOneFloatingHudAndContainedHealthBadge()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                if(scene!="ForestBattle")yield return Load(scene);
                Assert.That(_hud,Is.Not.Null);Assert.That(_hud.WaveLabel.text,Is.EqualTo("0 / "+_battle.Settings.Waves.Length));
                int maximum=_battle.Settings.CastleHealth;Assert.That(_hud.HealthLabel.text,Is.EqualTo(maximum+"/"+maximum));
                Assert.That(_hud.transform.Find("Safe area/Top bar").gameObject.activeSelf,Is.False);
                Assert.That(Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Count(b=>b.name=="Open audio settings"),Is.EqualTo(1));
                Assert.That(_hud.Plaque.Find("Wave flag").localPosition.x,Is.LessThan(_hud.Plaque.Find("Castle health badge").localPosition.x));
                var badge=(RectTransform)_hud.HealthLabel.transform.parent;var corners=new Vector3[4];((RectTransform)_hud.HealthLabel.transform).GetWorldCorners(corners);
                foreach(var corner in corners)Assert.That(badge.rect.Contains(badge.InverseTransformPoint(corner)),Is.True,"HP text must stay within the badge.");
                Assert.That(_hud.Plaque.GetComponent<CanvasRenderer>(),Is.Not.Null,"Custom shapes must have a renderer.");
                var frame=_hud.MapFrame;Assert.That(frame,Is.Not.Null);Assert.That(frame.raycastTarget,Is.False,"The surround must not intercept touches on placement pads.");
                frame.RefreshGeometry();var speedBounds=InFrame((RectTransform)_hud.SpeedButton.transform,frame.rectTransform);var settingsBounds=InFrame((RectTransform)_hud.SettingsButton.transform,frame.rectTransform);
                Assert.That(speedBounds.yMin,Is.GreaterThanOrEqualTo(frame.MapRect.yMax+3));Assert.That(settingsBounds.yMin,Is.GreaterThanOrEqualTo(frame.MapRect.yMax+3));
                float leftGap=speedBounds.xMin-frame.rectTransform.rect.xMin,rightGap=frame.rectTransform.rect.xMax-settingsBounds.xMax;
                Assert.That(leftGap,Is.EqualTo(rightGap).Within(.1f));Assert.That(leftGap,Is.LessThan(frame.rectTransform.rect.width*.025f));
                var heading=_hud.Plaque.Find("Stage title").GetComponent<Text>();
                Assert.That(heading.text.IsNormalized(System.Text.NormalizationForm.FormC),Is.True);Assert.That(heading.preferredHeight,Is.LessThanOrEqualTo(heading.rectTransform.rect.height));
                heading.font.RequestCharactersInTexture(heading.text,heading.fontSize,heading.fontStyle);foreach(char ch in heading.text)Assert.That(heading.font.HasCharacter(ch),Is.True,"Missing title glyph: "+ch);
                Click(_hud.SpeedButton);Assert.That(_battle.Speed,Is.EqualTo(2));Click(_hud.SpeedButton);
                var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);_battle.EnemyEscaped(enemy);enemy.DespawnSilently();
                Assert.That(_hud.HealthLabel.text,Is.EqualTo(_battle.CastleHealth+"/"+maximum));
                Assert.That(_hud.Plaque.Find("Castle health badge/Castle health ring").GetComponent<BattleHudShape>().Progress,Is.EqualTo((float)_battle.CastleHealth/maximum));
            }
        }
        private static Rect InFrame(RectTransform rect,RectTransform frame)
        {var corners=new Vector3[4];rect.GetWorldCorners(corners);Vector3 a=frame.InverseTransformPoint(corners[0]),b=frame.InverseTransformPoint(corners[2]);return Rect.MinMaxRect(a.x,a.y,b.x,b.y);}
        [UnityTest]public IEnumerator GoldenSettingsKeepButtonsTouchableAndRemoveTheMutedNoticeOnEveryMap()
        {
            foreach(string scene in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
            {
                if(scene!="ForestBattle")yield return Load(scene);
                _battle.Waves.enabled=false;
                var settings=GameAudio.Current.Settings;settings.muted=true;settings.music=.45f;settings.effects=.8f;GameAudio.Current.ApplySettings(settings);
                Click(_hud.SettingsButton);yield return null;Canvas.ForceUpdateCanvases();
                var card=GameObject.Find("Battle settings card").GetComponent<RectTransform>();
                Assert.That(card.Find("Battle audio status"),Is.Null);
                Assert.That(card.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("Âm thanh tổng đang tắt")),Is.False);
                Assert.That(card.GetComponent<BattleHudShape>().Gradient,Is.True);
                var resume=Control<Button>("Confirm audio settings");var exit=Control<Button>("Leave battle");
                Assert.That(resume.targetGraphic,Is.TypeOf<BattleHudShape>());Assert.That(((BattleHudShape)resume.targetGraphic).Gradient,Is.True);
                Assert.That(resume.transform.Find("Action icon"),Is.Null,"The approved text-only resume button must not regain its removed play icon.");
                foreach(var button in new[]{resume,exit,Control<Button>("Close audio settings")})
                {
                    var bounds=InFrame((RectTransform)button.transform,card);Assert.That(card.rect.Contains(bounds.min)&&card.rect.Contains(bounds.max),Is.True,button.name);
                }
                foreach(var label in card.GetComponentsInChildren<Text>())
                {
                    Assert.That(label.preferredHeight,Is.LessThanOrEqualTo(label.rectTransform.rect.height+1),label.text);
                    label.font.RequestCharactersInTexture(label.text,label.fontSize,label.fontStyle);
                    foreach(char ch in label.text)if(!char.IsWhiteSpace(ch))Assert.That(label.font.HasCharacter(ch),Is.True,"Missing glyph: "+ch);
                }
                if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    string name="golden-settings-"+scene;
                    System.Type.GetType("VeBinhCoThach.Editor.SelectedRuntimeUpdate, VeBinhCoThach.Editor").GetMethod("CaptureCurrent").Invoke(null,new object[]{name});
                    string root=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../.."));string destination=System.IO.Path.Combine(root,"evidence/GoldenSettings-2026-12-03");System.IO.Directory.CreateDirectory(destination);
                    System.IO.File.Copy(System.IO.Path.Combine(root,"evidence/RuntimeUpdate-2026-11-11",name+".png"),System.IO.Path.Combine(destination,name+".png"),true);
                }
                Click(exit);yield return null;Click(Control<Button>("Stay in battle"));yield return null;
                Assert.That(_battle.Paused,Is.True);Assert.That(GameAudio.Current.Settings.muted,Is.True,"Removing a notice must not alter the user's audio settings.");
                Click(resume);Assert.That(_battle.Paused,Is.False);Assert.That(GameAudio.Current.SettingsOpen,Is.False);
            }
        }
        [UnityTest]public IEnumerator SettingsPauseResumeAtExactSpeedAndPersistBothVolumes()
        {
            Click(_hud.SpeedButton);Click(_hud.SettingsButton);yield return null;
            Assert.That(_battle.Paused,Is.True);Assert.That(Time.timeScale,Is.Zero);
            var resume=(RectTransform)Control<Button>("Confirm audio settings").transform;
            var music=(RectTransform)Control<Slider>("Music volume").transform;
            var effects=(RectTransform)Control<Slider>("Effects volume").transform;
            var exit=(RectTransform)Control<Button>("Leave battle").transform;
            var card=GameObject.Find("Battle settings card").GetComponent<RectTransform>();
            Assert.That(InFrame(resume,card).center.y,Is.GreaterThan(InFrame(music,card).center.y));Assert.That(InFrame(music,card).center.y,Is.GreaterThan(InFrame(effects,card).center.y));Assert.That(InFrame(effects,card).center.y,Is.GreaterThan(InFrame(exit,card).center.y));
            var slider=Control<Slider>("Music volume");var r=(RectTransform)slider.transform;
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(new Vector3(r.rect.xMin+r.rect.width*.3f,r.rect.center.y)))};
            slider.OnPointerDown(pointer);slider.OnPointerUp(pointer);Assert.That(GameAudio.Current.Settings.music,Is.EqualTo(.3f).Within(.03f));
            foreach(float endpoint in new[]{0f,1f})
            {
                pointer.position=RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(new Vector3(Mathf.Lerp(r.rect.xMin,r.rect.xMax,endpoint),r.rect.center.y)));
                slider.OnPointerDown(pointer);slider.OnPointerUp(pointer);Canvas.ForceUpdateCanvases();
                Assert.That(GameAudio.Current.Settings.music,Is.EqualTo(endpoint).Within(.001f));
                var handleBounds=InFrame(slider.handleRect,r);
                Assert.That(handleBounds.xMin,Is.GreaterThanOrEqualTo(r.rect.xMin-.1f));Assert.That(handleBounds.xMax,Is.LessThanOrEqualTo(r.rect.xMax+.1f));
                Assert.That(handleBounds.yMin,Is.GreaterThanOrEqualTo(r.rect.yMin-.1f));Assert.That(handleBounds.yMax,Is.LessThanOrEqualTo(r.rect.yMax+.1f));
            }
            Control<Slider>("Effects volume").value=.61f;
            Click(Control<Button>("Confirm audio settings"));Assert.That(_battle.Paused,Is.False);Assert.That(Time.timeScale,Is.EqualTo(2));Assert.That(_audio.Data.effects,Is.EqualTo(.61f));
            Click(_hud.SettingsButton);yield return null;Assert.That(Control<Slider>("Effects volume").value,Is.EqualTo(.61f));
            Click(Control<Button>("Close audio settings"));_battle.TogglePause();GameAudio.ShowSettings();yield return null;Click(Control<Button>("Confirm audio settings"));Assert.That(_battle.Paused,Is.True,"A previously paused battle must remain paused.");
        }
        [UnityTest]public IEnumerator ExitConfirmationCanCancelThenReturnToLevelSelection()
        {
            Click(_hud.SettingsButton);yield return null;
            Click(Control<Button>("Retry battle"));yield return null;
            Click(Control<Button>("Cancel retry battle"));yield return null;
            Click(Control<Button>("Leave battle"));yield return null;Assert.That(_battle.Paused,Is.True);
            Click(Control<Button>("Stay in battle"));yield return null;Assert.That(GameAudio.Current.SettingsOpen,Is.True);
            Click(Control<Button>("Leave battle"));yield return null;Click(Control<Button>("Confirm leave battle"));yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("LevelSelect"));Assert.That(Time.timeScale,Is.EqualTo(1));Assert.That(GameAudio.Current.SettingsOpen,Is.False);
        }
        [UnityTest]public IEnumerator FirstWaveStartsAutomaticallyButItsDelayStopsWhileSettingsAreOpen()
        {
            Click(_hud.SettingsButton);yield return null;yield return new WaitForSecondsRealtime(.3f);Assert.That(_battle.Waves.WaveNumber,Is.Zero);
            Click(Control<Button>("Confirm audio settings"));Time.timeScale=8;
            float end=Time.realtimeSinceStartup+3;while(_battle.Waves.WaveNumber==0&&Time.realtimeSinceStartup<end)yield return null;
            Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(1));Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Fighting));
            Assert.That(_hud.WaveLabel.text,Is.EqualTo("1 / "+_battle.Settings.Waves.Length));
        }
        [UnityTest]public IEnumerator SubsequentWaveWaitsItsIntervalAndDoesNotRestartAfterDefeat()
        {
            _battle.StartNextWave();Time.timeScale=12;float end=Time.realtimeSinceStartup+12;
            while(_battle.Phase==BattlePhase.Fighting&&Time.realtimeSinceStartup<end){foreach(var enemy in _battle.Spawner.ActiveEnemies.ToArray())if(enemy.Alive)enemy.TakeDamage(1000000);yield return null;}
            Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Preparation));float cleared=Time.time;
            yield return new WaitForSeconds(_battle.Settings.WaveInterval*.5f);Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(1));
            while(_battle.Waves.WaveNumber==1&&Time.realtimeSinceStartup<end)yield return null;
            Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(2));Assert.That(Time.time-cleared,Is.GreaterThanOrEqualTo(_battle.Settings.WaveInterval-.3f));
            while(_battle.CastleHealth>0){var enemy=_battle.Spawner.Spawn(_battle.Settings.Enemies[0],1);_battle.EnemyEscaped(enemy);enemy.DespawnSilently();}
            int wave=_battle.Waves.WaveNumber;yield return new WaitForSecondsRealtime(.3f);Assert.That(_battle.Phase,Is.EqualTo(BattlePhase.Defeat));Assert.That(_battle.Waves.WaveNumber,Is.EqualTo(wave));
        }
    }
}
