using System;
using System.IO;
using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    [Serializable] public sealed class CampaignProgress
    {
        public int schema = 1;
        public int highestUnlockedLevel = 1;
        public bool forestCompleted;
        public bool forestRelic;
        public bool iceCompleted;
        public bool iceRelic;
        public bool swampCompleted,swampRelic;
        public bool fortressCompleted,fortressRelic;
        public bool LightningUnlocked => highestUnlockedLevel >= 4;
        public bool CampaignCompleted => fortressCompleted;
        public bool OwnsRelic(int index) => index==0?forestRelic:index==1?iceRelic:index==2?swampRelic:index==3&&fortressRelic;
        public bool Completed(int level) => level==1?forestCompleted:level==2?iceCompleted:level==3?swampCompleted:level==4&&fortressCompleted;
        public bool FrostUnlocked => highestUnlockedLevel >= 3;
        public bool CannonUnlocked => highestUnlockedLevel >= 2;
    }
    public interface ICampaignStore
    {
        CampaignProgress Load();
        void Save(CampaignProgress progress);
    }
    public sealed class LocalCampaignStore : ICampaignStore
    {
        private readonly string _path;
        public static string DefaultPath
        {
            get
            {
#if UNITY_EDITOR
                return Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.cache/game/campaign.json"));
#else
                return Path.Combine(Application.persistentDataPath,"campaign.json");
#endif
            }
        }
        public LocalCampaignStore(string path = null) { _path=path ?? DefaultPath; }
        public CampaignProgress Load()
        {
            if (!File.Exists(_path)) return new CampaignProgress();
            try { return Read(_path); }
            catch (Exception e) when(e is IOException || e is ArgumentException || e is InvalidDataException)
            {
                if(File.Exists(_path+".bak"))
                {
                    try { return Read(_path+".bak"); }
                    catch(Exception backupError) when(backupError is IOException || backupError is ArgumentException || backupError is InvalidDataException) { }
                }
                Debug.LogWarning("Không đọc được tiến trình; giữ nguyên file để phục hồi. " + e.GetType().Name);
                return new CampaignProgress();
            }
        }
        private static CampaignProgress Read(string path)
        {
            string json=File.ReadAllText(path);
            if(string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{")) throw new InvalidDataException("Invalid progress.");
            var data=JsonUtility.FromJson<CampaignProgress>(json);
            if(data==null || data.schema!=1 || data.highestUnlockedLevel<1 || data.highestUnlockedLevel>4) throw new InvalidDataException("Invalid progress schema.");
            return data;
        }
        public void Save(CampaignProgress progress)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            string temporary=_path+".tmp";
            File.WriteAllText(temporary,JsonUtility.ToJson(progress,true));
            if(File.Exists(_path)) File.Replace(temporary,_path,_path+".bak");
            else File.Move(temporary,_path);
        }
        public static void ApplyVictory(CampaignProgress progress,int level)
        {
            if(progress==null)throw new ArgumentNullException(nameof(progress));
            if(level<1 || level>CampaignRules.LevelCount)throw new ArgumentOutOfRangeException(nameof(level));
            ApplyForestVictory(progress);
            if(level>=2){progress.iceCompleted=true;progress.iceRelic=true;}
            if(level>=3){progress.swampCompleted=true;progress.swampRelic=true;}
            if(level>=4){progress.fortressCompleted=true;progress.fortressRelic=true;}
            progress.highestUnlockedLevel=Math.Max(progress.highestUnlockedLevel,Math.Min(4,level+1));
        }

        public static void ApplyForestVictory(CampaignProgress progress)
        {
            progress.forestCompleted=true; progress.forestRelic=true;
            progress.highestUnlockedLevel=Math.Max(2,progress.highestUnlockedLevel);
        }
    }
}
