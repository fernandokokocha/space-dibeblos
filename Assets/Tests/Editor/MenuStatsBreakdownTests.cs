using NUnit.Framework;
using UnityEngine;

public class MenuStatsBreakdownTests
{
    [Test]
    public void MenuStatsUseBaseValuesAfterShopRemoval()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            MenuStatsSnapshot snapshot = MenuStatsBreakdown.Build(setup, "Welder", null);
            Assert.That(snapshot.Hero.HitPoints.Total, Is.EqualTo(Calibration.Current.player.hp));
            Assert.That(snapshot.Hero.MoveSpeed.Total, Is.EqualTo(Calibration.Current.player.movementSpeed));
            Assert.That(snapshot.Upgrades.Rerolls.Total, Is.EqualTo(3));
        }
        finally { Object.DestroyImmediate(setup); }
    }
}
