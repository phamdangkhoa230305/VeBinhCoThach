using System;
using System.IO;
using UnityEngine;
namespace VeBinhCoThach.Audio
{
    [Serializable]public sealed class AudioSettingsData
    {
        public int schema=1;
        public float master=.85f,music=.45f,effects=.8f;
        public bool musicEnabled=true,effectsEnabled=true,muted,quietInBackground=true;
        public AudioSettingsData Copy()=>new AudioSettingsData{schema=schema,master=master,music=music,effects=effects,musicEnabled=musicEnabled,effectsEnabled=effectsEnabled,muted=muted,quietInBackground=quietInBackground};
        public AudioSettingsData Normalized(){var c=Copy();c.schema=1;c.master=Clamp(c.master,.85f);c.music=Clamp(c.music,.45f);c.effects=Clamp(c.effects,.8f);return c;}
        private static float Clamp(float x,float fallback)=>float.IsNaN(x)||float.IsInfinity(x)?fallback:Mathf.Clamp01(x);
    }
    public interface IAudioSettingsStore {AudioSettingsData Load();void Save(AudioSettingsData data);}
    public sealed class JsonAudioSettingsStore:IAudioSettingsStore
    {
        private readonly string _path;
        public static string DefaultPath
        {
            get{
#if UNITY_EDITOR
                return Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/game/audio-settings.json"));
#else
                return Path.Combine(Application.persistentDataPath,"audio-settings.json");
#endif
            }
        }
        public JsonAudioSettingsStore(string path=null){_path=path??DefaultPath;}
        public AudioSettingsData Load()
        {
            if(!File.Exists(_path))return new AudioSettingsData();
            try{var text=File.ReadAllText(_path);if(string.IsNullOrWhiteSpace(text)||!text.TrimStart().StartsWith("{"))return new AudioSettingsData();var data=JsonUtility.FromJson<AudioSettingsData>(text);return data==null||data.schema!=1?new AudioSettingsData():data.Normalized();}
            catch(Exception e)when(e is IOException||e is ArgumentException||e is UnauthorizedAccessException){return new AudioSettingsData();}
        }
        public void Save(AudioSettingsData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));string temp=_path+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(data.Normalized(),true));
            if(File.Exists(_path))File.Replace(temp,_path,null);else File.Move(temp,_path);
        }
    }
}
