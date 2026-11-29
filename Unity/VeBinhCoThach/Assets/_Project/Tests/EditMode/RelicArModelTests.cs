using NUnit.Framework;
using VeBinhCoThach.AR;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class RelicArModelTests
    {
        [Test] public void EmptyCollectionNeverEnablesDisplayOrSelectsLockedRelic()
        {
            var progress=new CampaignProgress();
            var model=new RelicArModel(progress,3);
            model.SetMode(RelicArMode.Scanning);model.SetTracked(true);
            Assert.That(model.OwnedCount,Is.Zero);Assert.That(model.Selected,Is.EqualTo(-1));
            for(int i=0;i<4;i++)Assert.That(model.Select(i),Is.False);
            Assert.That(model.CanDisplay,Is.False);Assert.That(progress.highestUnlockedLevel,Is.EqualTo(1));
        }
        [Test] public void RequestedOwnedRelicWinsAndLockedRequestFallsBackToFirstOwned()
        {
            var p=new CampaignProgress{forestRelic=true,swampRelic=true};
            var selected=new RelicArModel(p,2);
            Assert.That(selected.Selected,Is.EqualTo(2));
            Assert.That(selected.Select(1),Is.False);Assert.That(selected.Selected,Is.EqualTo(2));
            Assert.That(new RelicArModel(p,3).Selected,Is.Zero);
            // Copy ownership; mutable save data is not a shared runtime state.
            p.forestRelic=false;Assert.That(selected.Owns(0),Is.True);
        }
        [Test] public void LimitedOrRemovedMarkerHidesAndReacquisitionRestoresTheOwnedSelection()
        {
            var m=new RelicArModel(new CampaignProgress{forestRelic=true,iceRelic=true});
            m.Select(1);m.SetMode(RelicArMode.Scanning);m.SetTracked(true);Assert.That(m.CanDisplay,Is.True);
            m.SetTracked(false);Assert.That(m.CanDisplay,Is.False);Assert.That(m.Selected,Is.EqualTo(1));
            m.SetTracked(true);Assert.That(m.CanDisplay,Is.True);
        }
        [Test] public void BackgroundRequiresFreshTrackingAndCannotGrantOwnership()
        {
            var m=new RelicArModel(new CampaignProgress{forestRelic=true});
            m.SetMode(RelicArMode.Scanning);m.SetTracked(true);m.SetSuspended(true);
            Assert.That(m.CanDisplay,Is.False);
            m.SetSuspended(false);Assert.That(m.CanDisplay,Is.False);
            m.SetTracked(true);Assert.That(m.CanDisplay,Is.True);Assert.That(m.OwnedCount,Is.EqualTo(1));
        }
        [TestCase(RelicArMode.Unsupported)]
        [TestCase(RelicArMode.PermissionDenied)]
        [TestCase(RelicArMode.InstallRequired)]
        [TestCase(RelicArMode.EditorUnavailable)]
        [TestCase(RelicArMode.ConfigurationError)]
        public void NonTrackingStatesFailClosedWithReadableStatus(RelicArMode mode)
        {
            var m=new RelicArModel(new CampaignProgress{forestRelic=true});
            m.SetMode(RelicArMode.Scanning);m.SetTracked(true);m.SetMode(mode);
            Assert.That(m.CanDisplay,Is.False);Assert.That(m.Tracked,Is.False);Assert.That(m.Status,Is.Not.Empty);
        }
    }
}
