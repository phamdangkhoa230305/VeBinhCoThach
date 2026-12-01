using NUnit.Framework;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Tests
{
    public sealed class CampaignCloudMergeTests
    {
        [Test] public void RestoringCloudProgressUnlocksMatchingHeroesAndRelics()
        {
            var local = new CampaignProgress();
            Assert.IsTrue(CampaignCloudMerge.Restore(local, new ProgressResponse { revision = 3, completedLevels = new[] { "forest", "ice", "swamp" } }));
            Assert.AreEqual(4, local.highestUnlockedLevel);
            Assert.IsTrue(local.LightningUnlocked && local.forestRelic && local.iceRelic && local.swampRelic);
            Assert.IsFalse(local.fortressCompleted || local.fortressRelic);
        }
        [Test] public void OlderCloudProgressCannotRemoveLocalVictories()
        {
            var local = new CampaignProgress();
            LocalCampaignStore.ApplyVictory(local, 4);
            Assert.IsFalse(CampaignCloudMerge.Restore(local, new ProgressResponse { revision = 100, completedLevels = new[] { "forest" } }));
            Assert.IsTrue(local.CampaignCompleted && local.fortressRelic);
        }
        [Test] public void MalformedOrOutOfOrderCloudDataCannotUnlockCampaign()
        {
            Assert.IsFalse(CampaignCloudMerge.Valid(new ProgressResponse { revision = 1, completedLevels = new[] { "ice" } }));
            Assert.IsFalse(CampaignCloudMerge.Valid(new ProgressResponse { revision = -1, completedLevels = new string[0] }));
            Assert.IsFalse(CampaignCloudMerge.Valid(new ProgressResponse()));
            Assert.Throws<System.ArgumentException>(() => CampaignCloudMerge.Restore(new CampaignProgress(), null));
        }
    }
}
