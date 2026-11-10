using NUnit.Framework;

public class WeaponSpreadTests
{
    [TestCase(1, 1.5f)]
    [TestCase(3, 1.75f)]
    [TestCase(5, 2f)]
    public void DibeblosStandingStillSpeedGrowsWithHeroLevel(int level, float expected)
    {
        Assert.That(HeroLevels.PerkValue("Dibeblos", level), Is.EqualTo(expected));
    }

    [Test]
    public void OtherHeroesMirrorFanDoesNotUseDibeblosLevel()
    {
        Assert.That(Weapon.SpreadAngle(0, 2, 20f), Is.EqualTo(0f));
        Assert.That(Weapon.SpreadAngle(1, 2, 20f), Is.EqualTo(20f));
    }
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(7)]
    [TestCase(12)]
    public void MainProjectile_FliesStraightAtTheTarget(int count)
    {
        int main = Weapon.MainProjectileIndex(count);

        Assert.That(Weapon.SpreadAngle(main, count, 20f), Is.EqualTo(0f));
    }

    [Test]
    public void OddCounts_KeepTheirSymmetricFan()
    {
        Assert.That(Weapon.SpreadAngle(0, 3, 20f), Is.EqualTo(-20f));
        Assert.That(Weapon.SpreadAngle(2, 3, 20f), Is.EqualTo(20f));
    }

    [Test]
    public void LargeVolleys_BunchUpInsideTheMaximumSpread()
    {
        Assert.That(new[] { Weapon.SpreadAngle(0, 5, 20f, 60f),
                            Weapon.SpreadAngle(1, 5, 20f, 60f),
                            Weapon.SpreadAngle(2, 5, 20f, 60f),
                            Weapon.SpreadAngle(3, 5, 20f, 60f),
                            Weapon.SpreadAngle(4, 5, 20f, 60f) },
            Is.EqualTo(new[] { -30f, -15f, 0f, 15f, 30f }));
    }

    [Test]
    public void SmallVolleys_KeepTheFixedAngleAndAimTheMiddleAtTheTarget()
    {
        Assert.That(Weapon.SpreadAngle(0, 3, 20f, 60f), Is.EqualTo(-20f));
        Assert.That(Weapon.SpreadAngle(1, 3, 20f, 60f), Is.Zero);
        Assert.That(Weapon.SpreadAngle(2, 3, 20f, 60f), Is.EqualTo(20f));
    }

    [Test]
    public void EvenCounts_PutTheExtraProjectileOnOneSide()
    {
        Assert.That(new[] { Weapon.SpreadAngle(0, 4, 20f), Weapon.SpreadAngle(1, 4, 20f),
                            Weapon.SpreadAngle(2, 4, 20f), Weapon.SpreadAngle(3, 4, 20f) },
            Is.EqualTo(new[] { -20f, 0f, 20f, 40f }));
    }

    [Test]
    public void MagicMirror_ProjectilesFlyOppositeTheirOriginals()
    {
        Assert.That(Weapon.VolleyAngle(0, 3, false, 20f), Is.EqualTo(-20f));
        Assert.That(Weapon.VolleyAngle(1, 3, false, 20f), Is.EqualTo(0f));
        Assert.That(Weapon.VolleyAngle(2, 3, false, 20f), Is.EqualTo(20f));
        Assert.That(Weapon.VolleyAngle(3, 3, true, 20f), Is.EqualTo(160f));
        Assert.That(Weapon.VolleyAngle(4, 3, true, 20f), Is.EqualTo(180f));
        Assert.That(Weapon.VolleyAngle(5, 3, true, 20f), Is.EqualTo(200f));
    }
}
