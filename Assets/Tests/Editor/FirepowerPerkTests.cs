using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FirepowerPerkTests
{
    [Test]
    public void FirepowerSchool_ContainsDamageAndRangeOnly()
    {
        var player = new GameObject("Stats");
        try
        {
            var list = new PerkList(player.AddComponent<Stats>());
            var offer = list.RollShrinePerks(PerkSchool.Firepower, new System.Random(1));

            CollectionAssert.AreEquivalent(new[] { typeof(DamagePerk), typeof(AttackRangePerk) },
                offer.Select(perk => perk.GetType()));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }
}
