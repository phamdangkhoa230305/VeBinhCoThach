using System;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Integration
{
    public static class CampaignCloudMerge
    {
        private static readonly string[] Levels = { "forest", "ice", "swamp", "fortress" };
        public static string[] CompletedLevels(CampaignProgress progress)
        {
            int count = 0;
            while (count < 4 && progress.Completed(count + 1)) count++;
            var result = new string[count];
            Array.Copy(Levels, result, count);
            return result;
        }
        public static bool Valid(ProgressResponse response)
        {
            if (response == null || response.revision < 0 || response.completedLevels == null || response.completedLevels.Length > 4) return false;
            for (int i = 0; i < response.completedLevels.Length; i++)
                if (response.completedLevels[i] != Levels[i]) return false;
            return true;
        }
        public static bool Restore(CampaignProgress local, ProgressResponse remote)
        {
            if (!Valid(remote)) throw new ArgumentException("Invalid cloud progress.", nameof(remote));
            int count = remote.completedLevels.Length;
            if (count <= CompletedLevels(local).Length) return false;
            LocalCampaignStore.ApplyVictory(local, count);
            return true;
        }
    }
}
