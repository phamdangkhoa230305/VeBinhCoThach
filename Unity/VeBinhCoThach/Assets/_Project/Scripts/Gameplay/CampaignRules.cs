using System;
namespace VeBinhCoThach.Gameplay
{
    public static class CampaignRules
    {
        public const int LevelCount=4;
        public static string SceneName(int level)
        {
            switch(level){case 1:return "ForestBattle";case 2:return "IceBattle";case 3:return "SwampBattle";case 4:return "FortressBattle";default:throw new ArgumentOutOfRangeException(nameof(level));}
        }
        public static string RewardText(int level)
        {
            switch(level){
                case 1:return "MỞ KHÓA HỎA TINH\nMỞ ẢI THUNG LŨNG BĂNG\nNHẬN CỔ VẬT ẤN PHONG LÂM";
                case 2:return "MỞ KHÓA BĂNG LAM\nMỞ ẢI ĐẦM LẦY\nNHẬN CỔ VẬT LÕI HỎA THÀNH";
                case 3:return "MỞ KHÓA LÔI VŨ\nMỞ ẢI PHÁO ĐÀI HẮC ÁM\nNHẬN CỔ VẬT TINH HOA BĂNG";
                case 4:return "ĐÃ HOÀN THÀNH CẢ BỐN ẢI!\nNHẬN CỔ VẬT TÂM LÔI CỔ\nBạn có thể chơi lại các ải với toàn bộ đội hình.";
                default:throw new ArgumentOutOfRangeException(nameof(level));
            }
        }
    }
}
