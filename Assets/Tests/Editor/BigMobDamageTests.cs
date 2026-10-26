using NUnit.Framework;

public class BigMobDamageTests
{
    [TestCase("Brute", false, 11.5f)]
    [TestCase("Charger", false, 11.5f)]
    [TestCase("Solbebid", true, 11.5f)]
    [TestCase("Blob", false, 10f)]
    [TestCase("Rogue", false, 10f)]
    public void DamageAgainst_AppliesBonusOnlyToBigMobsAndBoss(string mobName, bool isBoss, float expected)
    {
        Assert.That(Stats.DamageAgainst(10f, .15f, mobName, isBoss),
            Is.EqualTo(expected).Within(.0001f));
    }
}
