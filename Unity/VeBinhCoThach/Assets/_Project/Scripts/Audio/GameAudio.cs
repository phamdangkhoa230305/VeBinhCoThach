using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Audio
{
    public sealed class GameAudio : MonoBehaviour
    {
        public const int VoiceLimit=12;
        public static GameAudio Current {get;private set;}
        [SerializeField] private GameAudioCatalog _catalog;
        private IAudioSettingsStore _store;
        [SerializeField] private AudioSettingsData _settings;
        private readonly AudioSource[] _music=new AudioSource[2],_voices=new AudioSource[VoiceLimit];
        private SoundDefinition[] _definitions;private double[] _lastCue;private int[] _played;
        private readonly double[] _voiceEnds=new double[VoiceLimit];private readonly int[] _voicePriority=new int[VoiceLimit];private readonly float[] _voiceGain=new float[VoiceLimit];private readonly bool[] _voiceCombat=new bool[VoiceLimit];
        private int _activeMusic=-1;private float _fade=1;private bool _battlePaused,_result,_backgroundFocus,_backgroundPause,_audioSuspended,_dirty;private float _saveAt;
        private AudioSettingsPanel _panel;
        public event Action Changed;
        public AudioSettingsData Settings=>_settings.Copy();
        public GameAudioCatalog Catalog=>_catalog;
        public string PersistenceError {get;private set;}
        public AudioClip CurrentMusic=>_activeMusic<0||_activeMusic>=_music.Length||_music[_activeMusic]==null?null:_music[_activeMusic].clip;
        public int MusicTransitions {get;private set;}
        public bool BattlePaused=>_battlePaused;
        public bool SettingsOpen=>_panel!=null&&_panel.IsOpen;
        public int ActiveVoices{get{int count=0;double now=AudioSettings.dspTime;for(int i=0;i<VoiceLimit;i++)if(_voiceEnds[i]>now)count++;return count;}}
        public float MusicGain=>_settings.muted||!_settings.musicEnabled||MutedInBackground?0:_settings.master*_settings.music*(_battlePaused?.35f:_result?.25f:1);
        public float EffectsGain=>_settings.muted||!_settings.effectsEnabled||MutedInBackground?0:_settings.master*_settings.effects;
        private bool MutedInBackground=>_settings.quietInBackground&&(_backgroundFocus||_backgroundPause);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]private static void ResetStatic()=>Current=null;
        public static GameAudio Ensure(GameAudioCatalog catalog)
        {
            if(Current!=null)return Current;
            var root=new GameObject("Game audio");var service=root.AddComponent<GameAudio>();service.Configure(catalog,new JsonAudioSettingsStore());return service;
        }
        private void Awake(){if(Current!=null&&Current!=this){Destroy(gameObject);return;}Current=this;DontDestroyOnLoad(gameObject);}
        private void OnEnable()
        {
            if(Current!=null&&Current!=this)return;
            Current=this;
            SceneManager.sceneLoaded-=SceneLoaded;
            SceneManager.sceneLoaded+=SceneLoaded;
            if(_catalog==null)return;
            InitializeRuntime();
            SceneLoaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }
        private void OnDisable()
        {
            SceneManager.sceneLoaded-=SceneLoaded;
            if(Current==this&&_store!=null)SaveNow();
        }
        private void Configure(GameAudioCatalog catalog,IAudioSettingsStore store)
        {
            _catalog=catalog;_store=store;_settings=store.Load().Normalized();InitializeRuntime();
            SceneLoaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }
        private void InitializeRuntime()
        {
            // Readonly runtime arrays and interface stores are not restored by a script reload.
            // Reuse the existing child sources so music/settings survive without duplicate voices.
            _store??=new JsonAudioSettingsStore();_settings??=_store.Load().Normalized();
            int count=Enum.GetValues(typeof(SoundCue)).Length;
            _definitions=new SoundDefinition[count];
            if(_lastCue==null||_lastCue.Length!=count){_lastCue=new double[count];for(int i=0;i<count;i++)_lastCue[i]=-100;}
            if(_played==null||_played.Length!=count)_played=new int[count];
            foreach(var entry in _catalog.Effects)_definitions[(int)entry.Cue]=entry;
            for(int i=0;i<2;i++){_music[i]=Source("Music "+i);_music[i].loop=true;_music[i].priority=0;}
            for(int i=0;i<VoiceLimit;i++){_voices[i]=Source("Effect voice "+i);_voices[i].Stop();_voiceEnds[i]=0;}
        }
        private AudioSource Source(string name){var child=transform.Find(name);if(child==null){child=new GameObject(name).transform;child.SetParent(transform,false);}var s=child.GetComponent<AudioSource>();if(s==null)s=child.gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;s.dopplerLevel=0;s.pitch=1;return s;}
        public void UseSettingsStore(IAudioSettingsStore store){_store=store??throw new ArgumentNullException(nameof(store));_settings=store.Load().Normalized();_dirty=false;PersistenceError=null;ApplyBackgroundState();ApplyVolumes();Changed?.Invoke();}
        public void ApplySettings(AudioSettingsData data)
        {
            _settings=data.Normalized();if(_settings.muted||!_settings.effectsEnabled||_settings.effects<=0||_settings.master<=0)StopEffects(false);
            _dirty=true;_saveAt=Time.unscaledTime+.25f;ApplyBackgroundState();ApplyVolumes();Changed?.Invoke();
        }
        public bool SaveNow()
        {
            if(!_dirty)return true;
            try{_store.Save(_settings.Copy());_dirty=false;PersistenceError=null;return true;}
            catch(Exception e)when(e is System.IO.IOException||e is UnauthorizedAccessException||e is NotSupportedException){if(PersistenceError==null)Debug.LogWarning("Không lưu được cài đặt âm thanh: "+e.GetType().Name);PersistenceError="Chưa lưu được cài đặt. Kiểm tra bộ nhớ thiết bị.";_saveAt=Time.unscaledTime+5;Changed?.Invoke();return false;}
        }
        public void RestoreDefaults(){ApplySettings(new AudioSettingsData());SaveNow();}
        public static bool Play(SoundCue cue,bool preview=false)=>Current!=null&&Current.PlayCue(cue,preview);
        public int PlayedCount(SoundCue cue)=>_played[(int)cue];
        private bool PlayCue(SoundCue cue,bool preview)
        {
            var entry=_definitions[(int)cue];if(entry==null||entry.Clip==null||EffectsGain<=0||!preview&&entry.Combat&&(_battlePaused||_result))return false;
            double now=AudioSettings.dspTime;if(now-_lastCue[(int)cue]<entry.MinimumInterval)return false;
            int slot=-1;for(int i=0;i<VoiceLimit;i++)if(_voiceEnds[i]<=now){slot=i;break;}
            if(slot<0){slot=0;for(int i=1;i<VoiceLimit;i++)if(_voicePriority[i]<_voicePriority[slot]||_voicePriority[i]==_voicePriority[slot]&&_voiceEnds[i]<_voiceEnds[slot])slot=i;if(entry.Priority<_voicePriority[slot])return false;}
            var source=_voices[slot];source.Stop();source.clip=entry.Clip;source.pitch=1;source.priority=Mathf.Clamp(180-entry.Priority*20,1,220);_voiceEnds[slot]=now+entry.Clip.length;_voicePriority[slot]=entry.Priority;_voiceGain[slot]=entry.Gain;_voiceCombat[slot]=entry.Combat&&!preview;_lastCue[(int)cue]=now;_played[(int)cue]++;ApplyVolumes();source.Play();return true;
        }
        public void SetBattlePaused(bool paused){_battlePaused=paused;if(paused)StopEffects(true);ApplyVolumes();}
        public void SetBattleResult(bool won){_result=true;_battlePaused=false;StopEffects(true);ApplyVolumes();Play(won?SoundCue.Victory:SoundCue.Defeat);}
        private void StopEffects(bool combatOnly){for(int i=0;i<VoiceLimit;i++)if(!combatOnly||_voiceCombat[i]){if(_voices[i]!=null)_voices[i].Stop();_voiceEnds[i]=0;}}
        private void RequestMusic(int level)
        {
            var clip=_catalog.MusicForLevel(level);if(CurrentMusic==clip)return;
            int next=_activeMusic<0?0:1-_activeMusic;_music[next].Stop();_music[next].clip=clip;_music[next].volume=0;_music[next].pitch=1;_music[next].Play();_activeMusic=next;_fade=0;MusicTransitions++;ApplyBackgroundState();
        }
        private void SceneLoaded(Scene scene,LoadSceneMode mode)
        {
            if (_catalog == null) return;
            if (_panel != null) _panel.Close(false);
            _battlePaused = _result = false;
            StopEffects(true);
            CampaignLoadout.IsBattleScene(scene.name, out int level);
            RequestMusic(level);
            StartCoroutine(BindButtons(scene));
        }
        private IEnumerator BindButtons(Scene scene){yield return null;if(!scene.IsValid()||!scene.isLoaded)yield break;foreach(var root in scene.GetRootGameObjects())foreach(var button in root.GetComponentsInChildren<Button>(true))if(button.GetComponent<UiAudioFeedback>()==null)button.gameObject.AddComponent<UiAudioFeedback>();}
        public static void ShowSettings()
        {
            if(Current==null)return;if(Current._panel==null){var root=new GameObject("Audio settings",typeof(RectTransform));root.transform.SetParent(Current.transform,false);Current._panel=root.AddComponent<AudioSettingsPanel>();Current._panel.Configure(Current);}
            Current._panel.Open();
        }
        private void Update(){if(_catalog==null)return;_fade=Mathf.Min(1,_fade+Time.unscaledDeltaTime/.65f);ApplyVolumes();if(_dirty&&Time.unscaledTime>=_saveAt)SaveNow();if(_fade>=1&&_activeMusic>=0){var other=_music[1-_activeMusic];if(other!=null&&other.isPlaying)other.Stop();}}
        private void ApplyVolumes()
        {
            if(_catalog==null)return;float music=MusicGain;
            for(int i=0;i<2;i++)if(_music[i]!=null)_music[i].volume=music*(_activeMusic==i?Mathf.Sin(_fade*Mathf.PI*.5f):Mathf.Cos(_fade*Mathf.PI*.5f));
            float effects=EffectsGain*.65f/Mathf.Sqrt(Mathf.Max(1,ActiveVoices));for(int i=0;i<VoiceLimit;i++)if(_voices[i]!=null)_voices[i].volume=effects*_voiceGain[i];
        }
        public void SetApplicationSuspended(bool focusLost,bool paused){_backgroundFocus=focusLost;_backgroundPause=paused;ApplyBackgroundState();ApplyVolumes();}
        private void ApplyBackgroundState()
        {
            bool suspended=MutedInBackground;if(suspended==_audioSuspended)return;_audioSuspended=suspended;
            if(suspended){foreach(var source in _music)if(source!=null)source.Pause();StopEffects(false);SaveNow();}
            else foreach(var source in _music)if(source!=null)source.UnPause();
        }
        private void OnApplicationFocus(bool focus){_backgroundFocus=!focus;if(_settings!=null){ApplyBackgroundState();ApplyVolumes();}}
        private void OnApplicationPause(bool paused){_backgroundPause=paused;if(_settings!=null){ApplyBackgroundState();ApplyVolumes();}}
        private void OnApplicationQuit()=>SaveNow();
        private void OnDestroy(){if(Current!=this)return;SceneManager.sceneLoaded-=SceneLoaded;if(_store!=null)SaveNow();Current=null;}
    }
}
