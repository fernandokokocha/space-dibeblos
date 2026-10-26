using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class PerkListTests
{
    [Test]
    public void FindPerkIndex_WhenRollEqualsTotalWeight_SelectsLastPerk()
    {
        GameObject statsObject = new GameObject("Stats");

        try
        {
            PerkList perkList = new PerkList(statsObject.AddComponent<Stats>());
            MethodInfo method = typeof(PerkList).GetMethod(
                "FindPerkIndex",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(method, Is.Not.Null, "Expected private method FindPerkIndex");
            Assert.That(method.Invoke(perkList, new object[] { 10f }), Is.EqualTo(9));
        }
        finally
        {
            Object.DestroyImmediate(statsObject);
        }
    }
}
