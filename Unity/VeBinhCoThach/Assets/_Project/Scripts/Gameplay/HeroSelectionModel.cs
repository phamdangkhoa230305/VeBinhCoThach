using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace VeBinhCoThach.Gameplay
{
    public sealed class HeroSelectionModel
    {
        private readonly List<int> _order=new List<int>(4);
        public IReadOnlyList<int> SelectionOrder { get; private set; }
        public int Level { get; private set; }
        public int Mask { get; private set; }
        public CampaignProgress Progress { get; private set; }
        public bool CanEnter => Mask!=0 && Level>=1 && Level<=Progress.highestUnlockedLevel;
        public HeroSelectionModel(int level,CampaignProgress progress)
        {Progress=progress??throw new ArgumentNullException(nameof(progress));if(level<1||level>4)throw new ArgumentOutOfRangeException(nameof(level));Level=level;SelectionOrder=_order.AsReadOnly();}
        public bool Unlocked(int hero)=>hero>=0&&hero<4&&hero<Progress.highestUnlockedLevel;
        public void RefreshProgress(CampaignProgress progress)
        {
            Progress=progress??throw new ArgumentNullException(nameof(progress));
            _order.RemoveAll(hero=>!Unlocked(hero));
            Mask=0;foreach(int hero in _order)Mask|=1<<hero;
        }
        public bool Selected(int hero)=>hero>=0&&hero<4&&(Mask&(1<<hero))!=0;
        public bool Toggle(int hero){if(!Unlocked(hero)||Level>Progress.highestUnlockedLevel)return false;if(Selected(hero))_order.Remove(hero);else _order.Add(hero);Mask^=1<<hero;return true;}
    }
    public static class CampaignLoadout
    {
        public const string SelectionScene="HeroSelect";
        public static int RequestedLevel { get; private set; }=1;
        public static int ConfirmedLevel { get; private set; }
        public static int ConfirmedMask { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset(){RequestedLevel=1;ConfirmedLevel=ConfirmedMask=0;}
        public static void Open(int level)
        {if(level<1||level>4)throw new ArgumentOutOfRangeException(nameof(level));RequestedLevel=level;ConfirmedLevel=ConfirmedMask=0;Time.timeScale=1;SceneManager.LoadScene(SelectionScene);}
        public static bool Confirm(HeroSelectionModel model)
        {if(model==null||!model.CanEnter)return false;int available=(1<<Mathf.Clamp(model.Progress.highestUnlockedLevel,1,4))-1;if((model.Mask&~available)!=0)return false;ConfirmedLevel=model.Level;ConfirmedMask=model.Mask;return true;}
        // Directly opening a battle in the Editor remains useful for isolated tests.
        // Campaign navigation always goes through the explicit selection scene.
        public static int MaskFor(int level)=>ConfirmedLevel==level?ConfirmedMask:15;
        public static bool IsBattleScene(string name,out int level)
        {for(int n=1;n<=4;n++)if(CampaignRules.SceneName(n)==name){level=n;return true;}level=0;return false;}
    }
    public sealed class EnemyIntel
    {
        public EnemyStats Stats;public int FirstWave;public string Name,Trait,Advice;public int CounterMask;
        public static List<EnemyIntel> For(BattleSettings config)
        {
            var list=new List<EnemyIntel>();var seen=new HashSet<int>();
            for(int wave=0;wave<config.Waves.Length;wave++)foreach(var g in config.Waves[wave].Groups)
            {
                if(g.Count<1||g.EnemyIndex<0||g.EnemyIndex>=config.Enemies.Length||!seen.Add(g.EnemyIndex))continue;
                var e=config.Enemies[g.EnemyIndex];var row=new EnemyIntel{Stats=e,FirstWave=wave+1};
                row.Name=!string.IsNullOrEmpty(e.DisplayName)?e.DisplayName:e.Id=="slime"?"Slime xanh ngọc":e.Id=="wolf"?"Sói":e.Id=="tortoise"?"Rùa Đá Giáp":e.Id=="bat"?"Dơi Bóng Đêm":e.Id=="beetle"?"Bọ Hung Gai":"Rắn Hắc Ám";
                if(e.IsBoss){row.Trait="BOSS CUỐI ẢI";row.CounterMask=7;row.Advice="Máu cao và có giáp. Phối hợp Hỏa Tinh xuyên giáp, Băng Lam giữ chân và Cung thủ tập trung hỏa lực. Đừng để boss tới thành.";}
                else if(e.IsFlying){row.Trait="BAY · RẤT NHANH";row.CounterMask=9;row.Advice="Ưu tiên Cung thủ bắn liên tục. Lôi Vũ phối hợp Lôi Vân để xử lý nhiều mục tiêu bay khi đã mở khóa.";}
                else if(e.ArmorReduction>=.5f){row.Trait="GIÁP DÀY";row.CounterMask=6;row.Advice="Giáp làm giảm mạnh sát thương thường. Ưu tiên Hỏa Tinh xuyên giáp, phối hợp Băng Lam giữ chúng trong vùng tấn công.";}
                else if(e.ArmorReduction>0){row.Trait=e.Id=="serpent"?"MÁU CAO · CÓ GIÁP":"CÓ GIÁP";row.CounterMask=6;row.Advice="Hỏa Tinh xử lý giáp và cụm quái. Băng Lam giữ chân tại khúc cua để đồng đội tiếp tục gây sát thương.";}
                else if(e.Speed>=2.3f){row.Trait="DI CHUYỂN NHANH";row.CounterMask=5;row.Advice="Tốc độ cao dễ lọt qua đoạn đường ngắn. Dùng Cung thủ gây sát thương liên tục và Băng Lam khống chế khi đã mở.";}
                else{row.Trait="MỀM · CHẬM";row.CounterMask=3;row.Advice="Không có giáp. Cung thủ phù hợp với mục tiêu đơn; Hỏa Tinh gây sát thương vùng khi nhiều con dồn cùng tuyến.";}
                list.Add(row);
            }
            return list;
        }
    }
}
