using NUnit.Framework;

public class WeaponSpreadTests
{
    [TestCase(1, 20f)]
    [TestCase(3, 17f)]
    [TestCase(5, 14f)]
    public void DibeblosFanNarrowsWithHeroLevel(int level, float expected)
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
    public void EvenCounts_PutTheExtraProjectileOnOneSide()
    {
        Assert.That(new[] { Weapon.SpreadAngle(0, 4, 20f), Weapon.SpreadAngle(1, 4, 20f),
                            Weapon.SpreadAngle(2, 4, 20f), Weapon.SpreadAngle(3, 4, 20f) },
            Is.EqualTo(new[] { -20f, 0f, 20f, 40f }));
    }
}
