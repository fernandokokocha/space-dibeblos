using System.Linq;
using NUnit.Framework;

public class WeaponPicturesTests
{
    [Test]
    public void EveryWeaponHasAPicture()
    {
        WeaponPictures pictures = WeaponPictures.Load();
        foreach (WeaponCalibration weapon in Calibration.Current.weapons)
            Assert.That(pictures.For(weapon.name)?.sprite, Is.Not.Null, weapon.name);
    }

    [Test]
    public void PicturesMatchTheWeaponPrefabs()
    {
        var expected = WeaponPictures.FromPrefabs()
            .Select(value => (value.weapon, value.sprite, value.tint));
        WeaponPictures pictures = WeaponPictures.Load();
        var actual = pictures.pictures.Select(value => pictures.For(value.weapon))
            .Select(value => (value.weapon, value.sprite, value.tint));

        CollectionAssert.AreEqual(expected, actual,
            "Run Space Dibeblos → Rebuild weapon pictures after changing a weapon's projectile.");
    }
}
